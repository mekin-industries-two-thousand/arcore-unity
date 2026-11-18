using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Mekin.ArCore.Interop;
using static Mekin.ArCore.Interop.PInvoke;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Mekin.ArCore {
  /// <summary>
  /// Android surface rotations.
  /// </summary>
  /// <remarks>
  /// These are the values accepted by <see cref="ArSession.SetDisplayGeometry"/> and can be mapped to
  /// <see cref="UnityEngine.ScreenOrientation"/>.
  ///
  /// See also
  /// https://developer.android.com/reference/android/view/Surface#ROTATION_0
  /// </remarks>
  /// <seealso cref="Extensions.ToASurfaceRotation"/>
  public enum ASurfaceRotation : int {
    Rotation0 = 0,
    Rotation90 = 1,
    Rotation180 = 2,
    Rotation270 = 3,
  }

  static partial class Extensions {
    /// <summary>
    /// Maps <see cref="UnityEngine.ScreenOrientation"/> to Android's Surface rotation constants. Use in conjunction
    /// with <see cref="ArSession.SetDisplayGeometry(ASurfaceRotation,int,int)"/>.
    /// </summary>
    /// <param name="screenOrientation">The screen orientation available from <see cref="Screen.orientation"/>.</param>
    /// <returns>Returns the <paramref name="screenOrientation"/> as an Android surface rotation.</returns>
    public static ASurfaceRotation ToASurfaceRotation(this ScreenOrientation screenOrientation) => screenOrientation switch {
      ScreenOrientation.Portrait => ASurfaceRotation.Rotation0,
      ScreenOrientation.PortraitUpsideDown => ASurfaceRotation.Rotation180,
      ScreenOrientation.LandscapeLeft => ASurfaceRotation.Rotation90,
      ScreenOrientation.LandscapeRight => ASurfaceRotation.Rotation270,
      _ => ASurfaceRotation.Rotation0,
    };

    public static bool Success(this ArStatus value) => value == ArStatus.Success;

    public static bool Error(this ArStatus value) => value < 0;

    public static bool Unavailable(this ArStatus value) => value <= ArStatus.UnavailableArcoreNotInstalled;

    public static ArStatus OrLogErrorFormat(this ArStatus value, string format) {
      if (value.Error()) {
        Debug.LogErrorFormat(format, value);
      }

      return value;
    }
  }

  partial struct ArSession {
    public void SetDisplayGeometry(ScreenOrientation screenOrientation, int width, int height) =>
      SetDisplayGeometry(screenOrientation.ToASurfaceRotation(), width, height);

    public static ArStatus Create(out ArSession session) {
      unsafe {
        return Create(Unsafe.GetJavaEnv().ToPointer(), Unsafe.GetJavaContext().ToPointer(), out session);
      }
    }

    public static ArStatus CreateWithFeatures(ReadOnlySpan<ArSessionFeature> features, out ArSession session) {
      unsafe {
        return CreateWithFeatures(
          Unsafe.GetJavaEnv().ToPointer(),
          Unsafe.GetJavaContext().ToPointer(),
          features, out session);
      }
    }

    public static unsafe ArStatus CreateWithFeatures(void* env, void* context, ReadOnlySpan<ArSessionFeature> features, out ArSession session) {
      if (features.Length == 0 || features[^1] != ArSessionFeature.EndOfList)
        throw new ArgumentException($"{nameof(features)} must end with {ArSessionFeature.EndOfList}", nameof(features));

      fixed (ArSessionFeature* ptr = features) {
        return CreateWithFeatures(env, context, ptr, out session);
      }
    }

    public void GetAllTrackables<T>(ArTrackableList outTrackableList) where T : struct, ITrackable
      => GetAllTrackables(default(T).InstanceStaticTrackableType, outTrackableList);

    public void SetCameraTextureNames(ReadOnlySpan<uint> textureIds) {
      unsafe {
        fixed (uint* ptr = textureIds) {
          SetCameraTextureNames(textureIds.Length, ptr);
        }
      }
    }

    public void SetCameraTextures(Texture2D[] textures) {
      unsafe {
        var names = stackalloc uint[textures.Length];
        for (var i = 0; i < textures.Length; i++) {
          names[i] = (uint)textures[i].GetNativeTexturePtr();
          Debug.Log($"SetCameraTexture: {names[i]}");
        }

        SetCameraTextureNames(textures.Length, names);
      }
    }

    public unsafe ArStatus ResolveCloudAnchorAsync(string cloudAnchorId, void* context,
      ArResolveCloudAnchorCallback callback, out ArResolveCloudAnchorFuture future) {
      using var str = new Unsafe.UnmanagedUTF8String(cloudAnchorId);
      return ResolveCloudAnchorAsync(str.ToPointer(), context, callback, out future);
    }

    [Obsolete]
    public ArStatus SetPlaybackDataset(string mp4DatasetFilePath) {
      unsafe {
        using var str = new Unsafe.UnmanagedUTF8String(mp4DatasetFilePath);
        return SetPlaybackDataset(str.ToPointer());
      }
    }

    public ArStatus SetPlaybackDatasetUri(string mp4DatasetUri) {
      unsafe {
        using var str = new Unsafe.UnmanagedUTF8String(mp4DatasetUri);
        return SetPlaybackDatasetUri(str.ToPointer());
      }
    }
  }

  partial struct ArPose {
    public ArPose(ArSession session, Pose pose) {
      unsafe {
        // The order of the values is : qx, qy, qz, qw, tx, ty, tz.
        var poseRaw = stackalloc float[7];
        poseRaw[0] = +pose.rotation.x;
        poseRaw[1] = +pose.rotation.y;
        poseRaw[2] = -pose.rotation.z;
        poseRaw[3] = -pose.rotation.w;
        poseRaw[4] = +pose.position.x;
        poseRaw[5] = +pose.position.y;
        poseRaw[6] = -pose.position.z;

        this = new(session, poseRaw);
      }
    }

    public Pose GetPose(ArSession session) {
      unsafe {
        // The order of the values is : qx, qy, qz, qw, tx, ty, tz.
        var pose = stackalloc float[7];
        GetPoseRaw(session, pose);

        return new Pose {
          rotation = new(pose[0], pose[1], -pose[2], -pose[3]),
          position = new(pose[4], pose[5], -pose[6]),
        };
      }
    }

    public Matrix4x4 GetMatrix(ArSession session) {
      unsafe {
        var m = stackalloc float[16];
        GetMatrix(session, m);

        return new Matrix4x4(new(+m[0 ], +m[1 ], -m[2 ], +m[3 ]),
                             new(+m[4 ], +m[5 ], -m[6 ], +m[7 ]),
                             new(-m[8 ], -m[9 ], +m[10], -m[11]),
                             new(+m[12], +m[13], -m[14], +m[15]));
      }
    }
  }

  partial struct ArFrame {
    public unsafe ArStatus GetHardwareBuffer(ArSession session, out AHardwareBuffer outHardwareBuffer) {
      var status = ArFrame_getHardwareBuffer(session, this, out var ptr);
      outHardwareBuffer = AHardwareBuffer.FromIntPtr((nint)ptr);
      return status;
    }

    public ArStatus RecordTrackData(ArSession session, in Guid trackId, Span<byte> payload) {
      unsafe {
        fixed (byte* ptr = payload) {
          return RecordTrackData(session, in trackId, ptr, (ulong)payload.Length);
        }
      }
    }

    public void HitTestRay(ArSession session, Ray ray, ArHitResultList hitResultList) {
      unsafe {
        var origin = stackalloc float[3];
        origin[0] = +ray.origin.x;
        origin[1] = +ray.origin.y;
        origin[2] = -ray.origin.z;

        var direction = stackalloc float[3];
        direction[0] = +ray.direction.x;
        direction[1] = +ray.direction.y;
        direction[2] = -ray.direction.z;

        HitTestRay(session, origin, direction, hitResultList);
      }
    }

    public void GetUpdatedTrackables<T>(ArSession session, ArTrackableList trackableList) where T : struct, ITrackable {
      GetUpdatedTrackables(session, default(T).InstanceStaticTrackableType, trackableList);
    }

    public void TransformCoordinates2d(ArSession session, ArCoordinates2dType inputCoordinates,
      ReadOnlySpan<Vector2> verticesIn, ArCoordinates2dType outputCoordinates, Span<Vector2> verticesOut) {
      if (verticesIn.Length > verticesOut.Length)
        throw new ArgumentException($"{nameof(verticesOut)} must be at least the same length as {nameof(verticesIn)}");

      unsafe {
        fixed (Vector2* vin = verticesIn) {
          fixed (Vector2* vout = verticesOut) {
            TransformCoordinates2d(session, inputCoordinates, verticesIn.Length, (float*) vin, outputCoordinates,
              (float*) vout);
          }
        }
      }
    }
  }

  partial struct ArCameraConfig : IConstructibleValueType<ArCameraConfig> {
    public string GetCameraIdString(ArSession session) {
      unsafe {
        return Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(GetCameraId(session));
      }
    }

    ArCameraConfig IConstructibleValueType<ArCameraConfig>.Create(ArSession session) => new(session);
  }

  partial struct ArCamera {
    public Matrix4x4 GetViewMatrix(ArSession session) {
      unsafe {
        var m = stackalloc float[16];
        GetViewMatrix(session, m);

        return new Matrix4x4(
          new(m[0], m[1], m[2], m[3]),
          new(m[4], m[5], m[6], m[7]),
          new(m[8], m[9], m[10], m[11]),
          new(m[12], m[13], m[14], m[15])
        );
      }
    }

    public Matrix4x4 GetProjectionMatrix(ArSession session, float near, float far) {
      unsafe {
        var m = stackalloc float[16];
        GetProjectionMatrix(session, near, far, m);
        return new Matrix4x4(
          new(m[0 ], m[1 ], m[2 ], m[3 ]),
          new(m[4 ], m[5 ], m[6 ], m[7 ]),
          new(m[8 ], m[9 ], m[10], m[11]),
          new(m[12], m[13], m[14], m[15])
        );
      }
    }
  }

  partial struct ArAugmentedImage {
    public string GetName(ArSession session) {
      unsafe {
        return Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(AcquireName(session));
      }
    }
  }

  partial struct ArAugmentedImageDatabase {
    public ArStatus AddImage(ArSession session, string imageName, ReadOnlySpan<byte> imageGrayscalePixels,
      int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, out int outIndex) {
      unsafe {
        using var unmanagedImageName = new Unsafe.UnmanagedUTF8String(imageName);
        fixed (byte* pixels = imageGrayscalePixels) {
          return AddImage(session, unmanagedImageName.ToPointer(), pixels, imageWidthInPixels, imageHeightInPixels,
            imageStrideInPixels, out outIndex);
        }
      }
    }

    public ArStatus AddImageWithPhysicalSize(ArSession session, string imageName, ReadOnlySpan<byte> imageGrayscalePixels,
      int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, float imageWidthInMeters,
      out int outIndex) {
      unsafe {
        using var unmanagedImageName = new Unsafe.UnmanagedUTF8String(imageName);
        fixed (byte* pixels = imageGrayscalePixels) {
          return AddImageWithPhysicalSize(session, unmanagedImageName.ToPointer(), pixels, imageWidthInPixels,
            imageHeightInPixels, imageStrideInPixels, imageWidthInMeters, out outIndex);
        }
      }
    }

    public static ArStatus Deserialize(ArSession session, ReadOnlySpan<byte> databaseRawBytes, out ArAugmentedImageDatabase imageDatabase) {
      unsafe {
        fixed (byte* ptr = databaseRawBytes) {
          return Deserialize(session, ptr, databaseRawBytes.Length, out imageDatabase);
        }
      }
    }

    public NativeArray<byte> Serialize(ArSession session, Allocator allocator) {
      unsafe {
        Serialize(session, out var bytes, out var size);
        return Unsafe.ToNativeArrayAndReleaseUnmanagedMemory<byte>(bytes, size, allocator);
      }
    }

    /// <summary>
    /// Serializes the image database to an array of bytes.
    /// </summary>
    /// <param name="session">The <see cref="ArSession"/></param>
    /// <returns>Returns a newly allocated span of bytes. You must free this memory using <see cref="Unsafe.ReleaseByteArray"/></returns>
    public Span<byte> Serialize(ArSession session) {
      unsafe {
        Serialize(session, out var outImageDatabaseRawBytes, out var outImageDatabaseRawBytesSize);
        return new(outImageDatabaseRawBytes, (int)outImageDatabaseRawBytesSize);
      }
    }
  }

  partial struct ArTrackable {
    public T As<T>() where T : struct, ITrackable, IObject<T> {
      return default(T).InstanceStaticFromIntPtr(_self);
    }
  }

  public readonly struct ReferenceListEnumerable<TElement, TList> : IReadOnlyCollection<TElement>
    where TElement : unmanaged, IReferenceType
    where TList : unmanaged, IReferenceList<TElement> {
    readonly ArSession _session;
    readonly TList _list;

    public ReferenceListEnumerable(ArSession session, TList list) {
      _session = session;
      _list = list;
    }

    public Enumerator GetEnumerator() => new(this);
    IEnumerator<TElement> IEnumerable<TElement>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public int Count => _list.GetSize(_session);

    public struct Enumerator : IEnumerator<TElement> {
      readonly ArSession _session;
      readonly TList _list;
      readonly int _count;
      int _index;

      public Enumerator(ReferenceListEnumerable<TElement, TList> enumerable) {
        _session = enumerable._session;
        _list = enumerable._list;
        _count = enumerable.Count;
        _index = -1;
      }

      void IDisposable.Dispose() { }
      public bool MoveNext() => ++_index < _count;
      public void Reset() => _index = -1;
      public TElement Current => _list.AcquireItem(_session, _index);
      object IEnumerator.Current => Current;
    }
  }

  /// <summary>
  /// Represents an enumerable list of value types. Used by ArXXXList collections that contain <see cref="IValueType"/>s.
  /// </summary>
  /// <typeparam name="TElement">The type of the element contained in the list.</typeparam>
  /// <typeparam name="TList">The type of the containing list.</typeparam>
  public readonly struct ValueListEnumerable<TElement, TList> : IReadOnlyCollection<TElement>
    where TElement : unmanaged, IConstructibleValueType<TElement>
    where TList : unmanaged, IValueList<TElement> {
    readonly ArSession _session;
    readonly TList _list;

    public ValueListEnumerable(ArSession session, TList list) {
      _session = session;
      _list = list;
    }

    public Enumerator GetEnumerator() => new(this);
    IEnumerator<TElement> IEnumerable<TElement>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public int Count => _list.GetSize(_session);

    public struct Enumerator : IEnumerator<TElement> {
      readonly ArSession _session;
      readonly TList _list;
      readonly TElement _element;
      readonly int _count;
      int _index;

      public Enumerator(ValueListEnumerable<TElement, TList> enumerable) {
        _session = enumerable._session;
        _list = enumerable._list;
        _element = default(TElement).Create(_session);
        _count = enumerable.Count;
        _index = -1;
      }

      public void Dispose() => _element.Dispose();
      public bool MoveNext() => ++_index < _count;
      public void Reset() => _index = -1;

      public TElement Current {
        get {
          _list.GetItem(_session, _index, _element);
          return _element;
        }
      }

      object IEnumerator.Current => Current;
    }
  }

  partial struct ArAnchorList : IReferenceList<ArAnchor> {
    public ReferenceListEnumerable<ArAnchor, ArAnchorList> ToEnumerable(ArSession session) => new(session, this);
  }

  partial struct ArTrackableList {
    public Enumerable<T> ToEnumerable<T>(ArSession session) where T : struct, ITrackable, IObject<T>
      => new(session, this);

    public readonly struct Enumerable<T> : IReadOnlyCollection<T> where T : struct, ITrackable, IObject<T> {
      readonly ArSession _session;
      readonly ArTrackableList _list;

      public Enumerable(ArSession session, ArTrackableList list) {
        _session = session;
        _list = list;
      }

      public Enumerator GetEnumerator() => new(this);
      IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();
      IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

      public int Count => _list.GetSize(_session);

      public struct Enumerator : IEnumerator<T> {
        readonly ArSession _session;
        readonly ArTrackableList _list;
        readonly int _count;
        int _index;

        public Enumerator(Enumerable<T> enumerable) {
          _session = enumerable._session;
          _list = enumerable._list;
          _count = enumerable.Count;
          _index = -1;
        }

        void IDisposable.Dispose() { }
        public bool MoveNext() => ++_index < _count;
        public void Reset() => _index = -1;
        public T Current => _list.AcquireItem(_session, _index).As<T>();
        object IEnumerator.Current => Current;
      }
    }
  }

  partial struct ArRecordingConfig {
    [Obsolete]
    public string GetMp4DatasetFilePathString(ArSession session) {
      unsafe {
        return Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(GetMp4DatasetFilePath(session));
      }
    }

    public string GetMp4DatasetUriString(ArSession session) {
      unsafe {
        return Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(GetMp4DatasetUri(session));
      }
    }

    [Obsolete]
    public void SetMp4DatasetFilePath(ArSession session, string mp4DatasetFilePath) {
      unsafe {
        using var str = new Unsafe.UnmanagedUTF8String(mp4DatasetFilePath);
        SetMp4DatasetFilePath(session, str.ToPointer());
      }
    }

    public void SetMp4DatasetUri(ArSession session, string mp4DatasetUri) {
      unsafe {
        using var str = new Unsafe.UnmanagedUTF8String(mp4DatasetUri);
        SetMp4DatasetUri(session, str.ToPointer());
      }
    }
  }

  partial struct ArTrack {
    public void SetMetadata(ArSession session, ReadOnlySpan<byte> trackMetadataBuffer) {
      unsafe {
        fixed (byte* ptr = trackMetadataBuffer) {
          SetMetadata(session, ptr, (ulong)trackMetadataBuffer.Length);
        }
      }
    }

    public void SetMimeType(ArSession session, string mimeType) {
      unsafe {
        using var str = new Unsafe.UnmanagedUTF8String(mimeType);
        SetMimeType(session, str.ToPointer());
      }
    }
  }

  partial struct ArLightEstimate {
    public Vector3 GetEnvironmentalHdrMainLightDirection(ArSession session) {
      unsafe {
        var outDirection3 = stackalloc float[3];
        ArLightEstimate_getEnvironmentalHdrMainLightDirection(session, this, outDirection3);
        return new(outDirection3[0], outDirection3[1], -outDirection3[2]);
      }
    }

    public Color GetEnvironmentalHdrMainLightIntensity(ArSession session) {
      unsafe {
        var outIntensity3 = stackalloc float[3];
        ArLightEstimate_getEnvironmentalHdrMainLightIntensity(session, this, outIntensity3);
        return new(outIntensity3[0], outIntensity3[1], outIntensity3[2]);
      }
    }

    public void GetEnvironmentalHdrAmbientSphericalHarmonics(ArSession session, Span<float> outCoefficients27) {
      if (outCoefficients27.Length != 27)
        throw new ArgumentException($"Length of {nameof(outCoefficients27)} must be 27", nameof(outCoefficients27));

      unsafe {
        fixed (float* ptr = outCoefficients27) {
          ArLightEstimate_getEnvironmentalHdrAmbientSphericalHarmonics(session, this, ptr);
        }
      }
    }
  }

  partial struct ArImage {
    public unsafe ReadOnlySpan<byte> GetPlaneData(ArSession session, int planeIndex) {
      GetPlaneData(session, planeIndex, out var data, out var length);
      return new(data, length);
    }
  }

  partial struct ArImageCubemap {
    public Enumerator GetEnumerator() => new(this);
    IEnumerator<ArImage> IEnumerable<ArImage>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public struct Enumerator : IEnumerator<ArImage> {
      readonly ArImageCubemap _cubemap;
      int _index;

      public Enumerator(ArImageCubemap cubemap) {
        _cubemap = cubemap;
        _index = -1;
      }

      void IDisposable.Dispose() { }
      public bool MoveNext() => ++_index < _cubemap.Count;
      public void Reset() => _index = -1;
      public ArImage Current => _cubemap[_index];
      object IEnumerator.Current => Current;
    }
  }

  partial struct ArHitResult : IConstructibleValueType<ArHitResult> {
    ArHitResult IConstructibleValueType<ArHitResult>.Create(ArSession session) => new(session);
  }

  partial struct ArHitResultList : IValueList<ArHitResult> {
    public ValueListEnumerable<ArHitResult, ArHitResultList> ToEnumerable(ArSession session) => new(session, this);
  }

  partial struct ArCameraConfigList : IValueList<ArCameraConfig> {
    public ValueListEnumerable<ArCameraConfig, ArCameraConfigList> ToEnumerable(ArSession session) => new(session, this);
  }

  partial struct ArTrackDataList : IReferenceList<ArTrackData> {
    public ReferenceListEnumerable<ArTrackData, ArTrackDataList> ToEnumerable(ArSession session) => new(session, this);
  }

  partial struct ArPointCloud {
    public ReadOnlySpan<float> GetDataSpan(ArSession session) {
      unsafe {
        return new(GetData(session), GetNumberOfPoints(session));
      }
    }

    public ReadOnlySpan<int> GetPointIdsSpan(ArSession session) {
      unsafe {
        return new(GetPointIds(session), GetNumberOfPoints(session));
      }
    }
  }

  partial struct ArImageMetadata {
    public ReadOnlySpan<uint> GetAllKeys(ArSession session) {
      unsafe {
        GetAllKeys(session, out var length, out var tags);
        return new(tags, length);
      }
    }
  }

  partial struct ArAugmentedFace {
    /// <summary>
    /// Gets a readonly "view" on the untransformed (right-handed) mesh vertices.
    /// </summary>
    /// <remarks>
    /// The memory is owned by ARCore, so the returned span is only valid until the next session update, or the
    /// reference to this <see cref="ArAugmentedFace"/> is released (see <see cref="Release"/>).
    /// Copy the vertices if you need them to persist beyond the local scope in which they are obtained.
    ///
    /// To transform these vertices into Unity's left-handed coordinate system, you must negate the Z value of each
    /// vertex. See <see cref="GetUnityMeshVertices"/> if you want an already-transformed set of vertices.
    /// </remarks>
    /// <param name="session"></param>
    /// <returns></returns>
    public ReadOnlySpan<Vector3> GetMeshVertices(ArSession session) {
      unsafe {
        GetMeshVertices(session, out var vertices, out var length);
        return new((Vector3*)vertices, length);
      }
    }

    public Vector3[] GetUnityMeshVertices(ArSession session) {
      var rawVertices = GetMeshVertices(session);
      var transformedVertices = new Vector3[rawVertices.Length];

      for (int i = 0; i < transformedVertices.Length; i++) {
        var v = rawVertices[i];
        transformedVertices[i] = new(v.x, v.y, -v.z);
      }

      return transformedVertices;
    }

    public ReadOnlySpan<Vector3> GetMeshNormals(ArSession session) {
      unsafe {
        GetMeshNormals(session, out var normals, out var length);
        return new((Vector3*)normals, length);
      }
    }

    public ReadOnlySpan<Vector2> GetMeshTextureCoordinates(ArSession session) {
      unsafe {
        GetMeshTextureCoordinates(session, out var coords, out var length);
        return new((Vector2*)coords, length);
      }
    }

    public ReadOnlySpan<ushort> GetMeshTriangleIndices(ArSession session) {
      unsafe {
        GetMeshTriangleIndices(session, out var indices, out var length);
        return new(indices, length * 3);
      }
    }
  }

  partial struct ArPlane {
    public Vector2[] GetPolygon(ArSession session) {
      var numberOfFloats = GetPolygonSize(session);
      var polygon = new Vector2[numberOfFloats / 2];

      unsafe {
        fixed (Vector2* ptr = polygon) {
          GetPolygon(session, (float*) ptr);
        }
      }

      // Flip "z" (2d boundary is defined in the xz plane)
      for (int i = 0; i < polygon.Length; i++) {
        polygon[i].y = -polygon[i].y;
      }

      return polygon;
    }

    public void GetPolygon(ArSession session, NativeArray<Vector2> polygon, int start = 0) {
      var numberOfVertices = GetPolygonSize(session) / 2;
      if (polygon.Length < start + numberOfVertices) {
        throw new ArgumentException($"Input array must be large enough to hold all vertices. " +
                                    $"Expected {start + numberOfVertices}, got {polygon.Length}. " +
                                    $"Use {nameof(GetPolygonSize)} / 2 to determine required length.", nameof(polygon));
      }

      unsafe {
        GetPolygon(session, (float*) ((Vector2*) polygon.GetUnsafePtr() + start));
      }

      // Flip "z" (2d boundary is defined in the xz plane)
      var end = start + numberOfVertices;
      for (int i = start; i < end; i++) {
        polygon[i] = new(polygon[i].x, -polygon[i].y);
      }
    }

    public NativeArray<Vector2> GetPolygon(ArSession session, Allocator allocator) {
      var numberOfFloats = GetPolygonSize(session);
      var polygon = new NativeArray<Vector2>(numberOfFloats / 2, allocator, NativeArrayOptions.UninitializedMemory);

      unsafe {
        GetPolygon(session, (float*)polygon.GetUnsafePtr());
      }

      // Flip "z" (2d boundary is defined in the xz plane)
      for (int i = 0; i < polygon.Length; i++) {
        polygon[i] = new(polygon[i].x, -polygon[i].y);
      }

      return polygon;
    }
  }

  partial class ArString {
    public readonly unsafe struct Scope : IDisposable {
      readonly sbyte* _string;
      public sbyte* Bytes => _string;
      public Scope(sbyte* bytes) => _string = bytes;
      public override string ToString() => Marshal.PtrToStringUTF8((nint)_string);
      public void Dispose() => Release(_string);
      public static implicit operator Scope(sbyte* bytes) => new(bytes);
      public static implicit operator sbyte*(Scope str) => str._string;
    }
  }

  public readonly struct AHardwareBuffer : IDisposable, IEquatable<AHardwareBuffer> {
    readonly nint _self;
    AHardwareBuffer(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static AHardwareBuffer FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is AHardwareBuffer other && this == other;
    public static implicit operator bool(AHardwareBuffer value) => value._self != 0;
    public static readonly AHardwareBuffer Null = new(0);
    public bool Equals(AHardwareBuffer other) => _self == other._self;
    public static bool operator ==(AHardwareBuffer lhs, AHardwareBuffer rhs) => lhs._self == rhs._self;
    public static bool operator !=(AHardwareBuffer lhs, AHardwareBuffer rhs) => lhs._self != rhs._self;
    public void Acquire() => AHardwareBuffer_acquire(this);
    public void Release() => AHardwareBuffer_release(this);

    void IDisposable.Dispose() {
      if (!IsNull) {
        Release();
      }
    }

    [DllImport("android")]
    static extern void AHardwareBuffer_acquire(AHardwareBuffer buffer);

    [DllImport("android")]
    static extern void AHardwareBuffer_release(AHardwareBuffer buffer);
  }

  public enum CameraStatus : int {
    /**
     * Camera operation has succeeded.
     */
    ACAMERA_OK = 0,

    ACAMERA_ERROR_BASE = -10000,

    /**
     * Camera operation has failed due to an unspecified cause.
     */
    ACAMERA_ERROR_UNKNOWN = ACAMERA_ERROR_BASE,

    /**
     * Camera operation has failed due to an invalid parameter being passed to the method.
     */
    ACAMERA_ERROR_INVALID_PARAMETER = ACAMERA_ERROR_BASE - 1,

    /**
     * Camera operation has failed because the camera device has been closed, possibly because a
     * higher-priority client has taken ownership of the camera device.
     */
    ACAMERA_ERROR_CAMERA_DISCONNECTED = ACAMERA_ERROR_BASE - 2,

    /**
     * Camera operation has failed due to insufficient memory.
     */
    ACAMERA_ERROR_NOT_ENOUGH_MEMORY = ACAMERA_ERROR_BASE - 3,

    /**
     * Camera operation has failed due to the requested metadata tag cannot be found in input
     * {@link ACameraMetadata} or {@link ACaptureRequest}.
     */
    ACAMERA_ERROR_METADATA_NOT_FOUND = ACAMERA_ERROR_BASE - 4,

    /**
     * Camera operation has failed and the camera device has encountered a fatal error and needs to
     * be re-opened before it can be used again.
     */
    ACAMERA_ERROR_CAMERA_DEVICE = ACAMERA_ERROR_BASE - 5,

    /**
     * Camera operation has failed and the camera service has encountered a fatal error.
     *
     * <p>The Android device may need to be shut down and restarted to restore
     * camera function, or there may be a persistent hardware problem.</p>
     *
     * <p>An attempt at recovery may be possible by closing the
     * ACameraDevice and the ACameraManager, and trying to acquire all resources
     * again from scratch.</p>
     */
    ACAMERA_ERROR_CAMERA_SERVICE = ACAMERA_ERROR_BASE - 6,

    /**
     * The {@link ACameraCaptureSession} has been closed and cannot perform any operation other
     * than {@link ACameraCaptureSession_close}.
     */
    ACAMERA_ERROR_SESSION_CLOSED = ACAMERA_ERROR_BASE - 7,

    /**
     * Camera operation has failed due to an invalid internal operation. Usually this is due to a
     * low-level problem that may resolve itself on retry
     */
    ACAMERA_ERROR_INVALID_OPERATION = ACAMERA_ERROR_BASE - 8,

    /**
     * Camera device does not support the stream configuration provided by application in
     * {@link ACameraDevice_createCaptureSession} or {@link
     * ACameraDevice_isSessionConfigurationSupported}.
     */
    ACAMERA_ERROR_STREAM_CONFIGURE_FAIL = ACAMERA_ERROR_BASE - 9,

    /**
     * Camera device is being used by another higher priority camera API client.
     */
    ACAMERA_ERROR_CAMERA_IN_USE = ACAMERA_ERROR_BASE - 10,

    /**
     * The system-wide limit for number of open cameras or camera resources has been reached, and
     * more camera devices cannot be opened until previous instances are closed.
     */
    ACAMERA_ERROR_MAX_CAMERA_IN_USE = ACAMERA_ERROR_BASE - 11,

    /**
     * The camera is disabled due to a device policy, and cannot be opened.
     */
    ACAMERA_ERROR_CAMERA_DISABLED = ACAMERA_ERROR_BASE - 12,

    /**
     * The application does not have permission to open camera.
     */
    ACAMERA_ERROR_PERMISSION_DENIED = ACAMERA_ERROR_BASE - 13,

    /**
     * The operation is not supported by the camera device.
     */
    ACAMERA_ERROR_UNSUPPORTED_OPERATION = ACAMERA_ERROR_BASE - 14,
  }

  public readonly struct ACameraManager : IDisposable {
    readonly nint _self;
    ACameraManager(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ACameraManager FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ACameraManager other && this == other;
    public static implicit operator bool(ACameraManager value) => value._self != 0;
    public static readonly ACameraManager Null = new(0);
    public bool Equals(ACameraManager other) => _self == other._self;
    public static bool operator ==(ACameraManager lhs, ACameraManager rhs) => lhs._self == rhs._self;
    public static bool operator !=(ACameraManager lhs, ACameraManager rhs) => lhs._self != rhs._self;
    public static ACameraManager Create() => ACameraManager_create();
    public void Dispose() => ACameraManager_delete(this);

    /// <summary>
    /// Gets the camera hardware sensor orientation as mounted onto the physical device.
    /// </summary>
    /// <remarks>
    /// This value will never change for a given <paramref name="config"/>. It is typically
    /// different between the front and back cameras.
    /// </remarks>
    /// <param name="session"></param>
    /// <param name="config"></param>
    /// <returns>Returns the sensor orientation, in degrees.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    /// <exception cref="InvalidDataException"></exception>
    public unsafe int GetSensorOrientation(ArSession session, ArCameraConfig config) {
      using ArString.Scope cameraId = config.GetCameraId(session);
      var result = GetCameraCharacteristics(cameraId, out var cameraCharacteristics);

      if (result != CameraStatus.ACAMERA_OK) {
        throw new InvalidOperationException(
          $"Unable to get camera characteristics: {result}");
      }

      using (cameraCharacteristics) {
        const uint ACAMERA_SENSOR_ORIENTATION = 0xe000e;
        result = GetConstEntry(cameraCharacteristics, ACAMERA_SENSOR_ORIENTATION, out var entry);

        if (result != CameraStatus.ACAMERA_OK) {
          throw new InvalidOperationException(
            $"Unable to get ACAMERA_SENSOR_ORIENTATION from camera characteristics: {result}");
        }

        if (entry is {Type: ArImageMetadata_const_entry.DataType.Int32, Count: > 0}) {
          return *(int*) entry.Data;
        }

        throw new InvalidDataException(
          $"Invalid format for ACAMERA_SENSOR_ORIENTATION. type={entry.Type}, count={entry.Count}");
      }
    }

    public unsafe CameraStatus GetCameraCharacteristics(ArSession session, out ArImageMetadata metadata) {
      using var config = new ArCameraConfig(session);
      session.GetCameraConfig(config);
      using ArString.Scope cameraId = config.GetCameraId(session);
      return GetCameraCharacteristics(cameraId, out metadata);
    }

    public unsafe CameraStatus GetCameraCharacteristics(sbyte* cameraId, out ArImageMetadata metadata) =>
      ACameraManager_getCameraCharacteristics(this, cameraId, out metadata);

    public unsafe CameraStatus GetCameraCharacteristics(string cameraId, out ArImageMetadata metadata) {
      using (var str = new Unsafe.UnmanagedUTF8String(cameraId)) {
        return ACameraManager_getCameraCharacteristics(this, str.ToPointer(), out metadata);
      }
    }

    public static CameraStatus GetConstEntry(ArImageMetadata metadata, uint tag, out ArImageMetadata_const_entry entry)
      => ACameraMetadata_getConstEntry(metadata, tag, out entry);

    public void Free(ArImageMetadata metadata) => ACameraMetadata_free(metadata);

    // todo(tim): Move this to the PInvoke class and allow overrides
    [DllImport("camera2ndk")]
    static extern ACameraManager ACameraManager_create();

    [DllImport("camera2ndk")]
    static extern void ACameraManager_delete(ACameraManager mgr);

    [DllImport("camera2ndk")]
    static unsafe extern CameraStatus ACameraManager_getCameraCharacteristics(ACameraManager mgr, sbyte* cameraId, out ArImageMetadata meta);

    [DllImport("camera2ndk")]
    static extern CameraStatus ACameraMetadata_getConstEntry(ArImageMetadata meta, uint tag, out ArImageMetadata_const_entry entry);

    [DllImport("camera2ndk")]
    static extern void ACameraMetadata_free(ArImageMetadata meta);
  }
}
