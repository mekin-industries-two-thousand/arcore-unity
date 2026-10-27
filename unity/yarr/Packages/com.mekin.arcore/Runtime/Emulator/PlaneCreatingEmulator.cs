using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Mekin.ArCore.Interop;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Mekin.ArCore {
  [CreateAssetMenu]
  public class PlaneCreatingEmulator : EmulatorScriptableObject {
    public int MaxPlaneCount = 10;

    [Range(4, 20)] public int MinVertexCount = 10;

    [Range(4, 20)] public int MaxVertexCount = 20;

    void OnValidate() {
      if (MinVertexCount > MaxVertexCount) {
        MinVertexCount = MaxVertexCount;
      }
    }

    protected override Emulator CreateEmulator() => new MyEmulator();

    protected int _nextPlaneDetectedFrame;

    protected override void OnEnable() {
      base.OnEnable();
      var e = (MyEmulator) _emulator;
      e.MinVertexCount = MinVertexCount;
      e.MaxVertexCount = MaxVertexCount;
      e.MaxPlaneCount = MaxPlaneCount;

      _nextPlaneDetectedFrame = Time.frameCount + Random.Range(100, 200);
    }

    public override void Update() {
      if (PInvoke.Emulator is MyEmulator emulator) {
        if (Time.frameCount >= _nextPlaneDetectedFrame) {
          emulator.EnqueuePlaneCreation();
          _nextPlaneDetectedFrame = Time.frameCount + Random.Range(100, 200);
        }
      }
    }

    protected class MyEmulator : SupportedEmulator {
      public int MaxPlaneCount;
      public int MinVertexCount;
      public int MaxVertexCount;

      public int PendingPlanes = 0;

      static TARCore Create<T, TARCore>()
        where T : class, new()
        where TARCore : struct, IObject<TARCore>
        => default(TARCore).InstanceFromIntPtr(GCAlloc(new T()));

      static TARCore CreateList<T, TARCore>()
        where T : class
        where TARCore : struct, IObject<TARCore>
        => default(TARCore).InstanceFromIntPtr(Create<List<T>>());

      static nint Create<T>() where T : class, new() => GCAlloc(new T());

      static nint GCAlloc<T>(T obj) where T : class => GCHandle.ToIntPtr(GCHandle.Alloc(obj));

      static void FreeGChandle<T>(IntPtr ptr) {
        // ARCore says releasing or destroying a null pointer is allowed and does nothing
        if (ptr == IntPtr.Zero) return;

        var handle = GCHandle.FromIntPtr(ptr);
        if (handle.Target is T) {
          handle.Free();
        } else {
          throw new InvalidOperationException(
            $"Trying to release or destroy an object which must be for type {typeof(T)} but was {handle.Target?.GetType()}");
        }
      }

      static void Release<T>(IntPtr ptr) where T : ReferenceType {
        if (ptr == IntPtr.Zero) return;
        GetAs<T>(ptr).Release();
      }

      static void Destroy<T>(IntPtr ptr) where T : ValueType {
        FreeGChandle<T>(ptr);
      }

      static T GetAs<T>(IntPtr ptr) where T : class {
        var handle = GCHandle.FromIntPtr(ptr);
        if (handle.Target is T t) {
          return t;
        } else {
          throw new InvalidOperationException(
            $"Trying to release or destroy an object which must be for type {typeof(T)} but was {handle.Target?.GetType()}");
        }
      }

      readonly struct Helper<TARCore> where TARCore : struct, IObject<TARCore> {
        readonly TARCore _obj;
        public Helper(TARCore obj) => _obj = obj;
        public T As<T>() where T : class => GetAs<T, TARCore>(_obj);
        public void Destroy<T>() where T : ValueType => MyEmulator.Destroy<T>(_obj.ToIntPtr());
        public void Release<T>() where T : ReferenceType => As<T>().Release();
      }

      static Helper<TARCore> Get<TARCore>(TARCore obj) where TARCore : struct, IObject<TARCore> => new(obj);

      static T GetAs<T, TARCore>(TARCore arcoreObj) where T : class where TARCore : IObject<TARCore> {
        var handle = GCHandle.FromIntPtr(arcoreObj.ToIntPtr());
        if (handle.Target is T t) {
          return t;
        } else {
          throw new InvalidOperationException(
            $"Trying to release or destroy an object which must be for type {typeof(T)} but was {handle.Target?.GetType()}");
        }
      }

      void ValidateSessionOrThrow(ArSession session) {
        _ = Get(session).As<Session>();
      }

      class ValueType { }

      class ValueType<T> : ValueType where T : struct, IObject<T>, IValueType {
        public T ARCoreObject { get; }
        public ValueType() => ARCoreObject = default(T).InstanceFromIntPtr(GCAlloc(this));
      }

      class ReferenceType {
        protected int _referenceCount = 1;
        GCHandle _gcHandle;

        public ReferenceType() => _gcHandle = GCHandle.Alloc(this);
        public IntPtr ToIntPtr() => GCHandle.ToIntPtr(_gcHandle);
        public void AddReference() => _referenceCount++;
        public void RemoveReference() => _referenceCount--;
        public virtual void Release() => RemoveReference();
      }

      class ReferenceType<T> : ReferenceType where T : struct, IObject<T>, IReferenceType  {
        public T Acquire() {
          AddReference();
          return default(T).InstanceFromIntPtr(ToIntPtr());
        }
      }

      struct DisplayGeometry {
        public ASurfaceRotation Rotation;
        public int Width;
        public int Height;
      }

      class GeospatialPose : ValueType<ArGeospatialPose> {
        public static ArGeospatialPose Create() => Create<GeospatialPose, ArGeospatialPose>();

        public double Latitude;
        public double Longitude;
        public double HorizontalAccuracy;
        public double Altitude;
        public double VerticalAccuracy;
        public Quat EastUpSouthQuaternion;
        public double OrientationYawAccuracy;
        public double Heading;
        public double HeadingAccuracy;

        public void Set(GeospatialPose other) {
          Latitude = other.Latitude;
          Longitude = other.Longitude;
          HorizontalAccuracy = other.HorizontalAccuracy;
          Altitude = other.Altitude;
          VerticalAccuracy = other.VerticalAccuracy;
          EastUpSouthQuaternion = other.EastUpSouthQuaternion;
          OrientationYawAccuracy = other.OrientationYawAccuracy;
          Heading = other.Heading;
          HeadingAccuracy = other.HeadingAccuracy;
        }
      }

      class Earth : Trackable {
        public override ArTrackableType TrackableType => ArTrackableType.Earth;

        public new ArEarth Acquire() {
          _ = base.Acquire();
          return ArEarth.FromIntPtr(ToIntPtr());
        }

        public ArEarthState EarthState;

        public GeospatialPose CameraGeospatialPose = new();

        public virtual ArStatus GetGeospatialPose(ArPose pose, ArGeospatialPose outGeospatialPose) {
          return ArStatus.ErrorNotYetAvailable;
        }

        public virtual ArStatus GetPose(double latitude, double longitude, double altitude, in Quat eusQuaternion4, ArPose outPose) {
          return ArStatus.ErrorNotYetAvailable;
        }

        public virtual ArStatus AcquireNewAnchor(double latitude, double longitude, double altitude, in Quat eusQuaternion4,
          out ArAnchor outAnchor) {
          outAnchor = default;
          return ArStatus.ErrorNotYetAvailable;
        }

        public virtual unsafe ArStatus ResolveAnchorOnTerrainAsync(double latitude, double longitude,
          double altitudeAboveTerrain, in Quat eusQuaternion4, void* context,
          ArResolveAnchorOnTerrainCallback callback, out ArResolveAnchorOnTerrainFuture outFuture) {
          outFuture = default;
          return ArStatus.ErrorNotYetAvailable;
        }

        public virtual unsafe ArStatus ResolveAnchorOnRooftopAsync(ArSession session, double latitude, double longitude,
          double altitudeAboveRooftop, in Quat eusQuaternion4, void* context, ArResolveAnchorOnRooftopCallback callback,
          out ArResolveAnchorOnRooftopFuture outFuture) {
          outFuture = default;
          return ArStatus.ErrorNotYetAvailable;
        }
      }

      class Session : ValueType<ArSession> {
        public static ArSession Create() => Create<Session, ArSession>();

        public Earth Earth;
        public readonly List<Trackable> Trackables = new();
        public readonly List<Anchor> Anchors = new();
        public Config Config = new();
        public CameraConfig CameraConfig = new();
        public List<CameraConfig> SupportedCameraConfigs = new();
        public Camera Camera;
        public DisplayGeometry DisplayGeometry;
        public uint[] TextureNames = Array.Empty<uint>();

        public virtual bool IsDepthModeSupported(ArDepthMode depthMode) => true;
        public virtual bool IsGeospatialModeSupported(ArGeospatialMode geospatialMode) => true;
        public virtual bool IsImageStabilizationModeSupported(ArImageStabilizationMode imageStabilizationMode) => true;
        public virtual bool IsSemanticModeSupported(ArSemanticMode semanticMode) => true;

        public virtual ArStatus Update(Frame frame) {
          frame.Trackables = Trackables.ToArray();
          frame.Anchors = Anchors.ToArray();
          frame.Camera = Camera;
          return ArStatus.Success;
        }
      }

      class AugmentedImageDatabase : ValueType<ArAugmentedImageDatabase> {
        public static ArAugmentedImageDatabase Create() => Create<AugmentedImageDatabase, ArAugmentedImageDatabase>();
        public byte[] Bytes = Array.Empty<byte>();

        public void Set(AugmentedImageDatabase other) => Bytes = other.Bytes.ToArray();

        public static AugmentedImageDatabase Deserialize(ReadOnlySpan<byte> databaseBytes) => new() {
          Bytes = databaseBytes.ToArray()
        };

        public Span<byte> Serialize() => Bytes;
      }

      class Config : ValueType<ArConfig> {
        public static ArConfig Create() => Create<Config, ArConfig>();
        public ArPlaneFindingMode PlaneFindingMode;
        public ArLightEstimationMode LightEstimationMode;
        public ArUpdateMode UpdateMode;
        public ArCloudAnchorMode CloudAnchorMode;
        public AugmentedImageDatabase AugmentedImageDatabase;
        public ArTextureUpdateMode TextureUpdateMode;
        public ArAugmentedFaceMode AugmentedFaceMode;
        public ArFocusMode FocusMode;
        public ArFlashMode FlashMode;
        public ArImageStabilizationMode ImageStabilizationMode;
        public ArGeospatialMode GeospatialMode;
        public ArStreetscapeGeometryMode StreetscapeGeometryMode;
        public ArSemanticMode SemanticMode;
        public ArDepthMode DepthMode;
        public ArInstantPlacementMode InstantPlacementMode;

        public void Set(Config other) {
          PlaneFindingMode = other.PlaneFindingMode;
          LightEstimationMode = other.LightEstimationMode;
          UpdateMode = other.UpdateMode;
          CloudAnchorMode = other.CloudAnchorMode;
          AugmentedImageDatabase = other.AugmentedImageDatabase;
          TextureUpdateMode = other.TextureUpdateMode;
          AugmentedFaceMode = other.AugmentedFaceMode;
          FocusMode = other.FocusMode;
          FlashMode = other.FlashMode;
          ImageStabilizationMode = other.ImageStabilizationMode;
          GeospatialMode = other.GeospatialMode;
          StreetscapeGeometryMode = other.StreetscapeGeometryMode;
          SemanticMode = other.SemanticMode;
          DepthMode = other.DepthMode;
          InstantPlacementMode = other.InstantPlacementMode;
        }
      }

      class CameraConfig : ValueType<ArCameraConfig> {
        public static ArCameraConfig Create() => Create<CameraConfig, ArCameraConfig>();

        public Vector2Int ImageDimensions;
        public Vector2Int TextureDimensions;
        public Vector2Int FpsRange;
        public ArCameraConfigDepthSensorUsage DepthSensorUsage;
        public Unsafe.UnmanagedUTF8String CameraId;
        public ArCameraConfigFacingDirection FacingDirection;
        public ArCameraConfigStereoCameraUsage StereoCameraUsage;

        public void Set(CameraConfig other) {
          ImageDimensions = other.ImageDimensions;
          TextureDimensions = other.TextureDimensions;
          FpsRange = other.FpsRange;
          DepthSensorUsage = other.DepthSensorUsage;
          CameraId.Dispose();
          CameraId = other.CameraId.Copy();
          FacingDirection = other.FacingDirection;
          StereoCameraUsage = other.StereoCameraUsage;
        }
      }

      class CameraConfigFilter : ValueType<ArCameraConfigFilter> {
        public static ArCameraConfigFilter Create() => Create<CameraConfigFilter, ArCameraConfigFilter>();
        public ArCameraConfigTargetFps TargetFps;
        public ArCameraConfigDepthSensorUsage DepthSensorUsage;
        public ArCameraConfigStereoCameraUsage StereoCameraUsage;
        public ArCameraConfigFacingDirection FacingDirection;

        public virtual bool Supports(CameraConfig config) {
          if ((TargetFps & ArCameraConfigTargetFps.Fps30) != 0) {
            if (config.FpsRange.y < 30) return false;
          }

          if ((TargetFps & ArCameraConfigTargetFps.Fps60) != 0) {
            if (config.FpsRange.y < 60) return false;
          }

          if ((DepthSensorUsage & config.DepthSensorUsage) == 0) {
            return false;
          }

          if ((StereoCameraUsage & config.StereoCameraUsage) == 0) {
            return false;
          }

          if (FacingDirection != config.FacingDirection) {
            return false;
          }

          return true;
        }
      }

      abstract class Trackable : ReferenceType<ArTrackable> {
        public abstract ArTrackableType TrackableType { get; }
        public ArTrackingState TrackingState;
        public List<Anchor> Anchors = new();
      }

      class Plane : Trackable {
        public ArPlaneType PlaneType;

        public bool WasUpdated = true;

        public UnityEngine.Pose Pose = UnityEngine.Pose.identity;

        public Plane SubsumedBy;

        public new ArPlane Acquire() {
          _ = base.Acquire();
          return ArPlane.FromIntPtr(ToIntPtr());
        }

        public float ExtentsX {
          get {
            var min = float.PositiveInfinity;
            var max = float.NegativeInfinity;

            foreach (var vertex in Polygon) {
              min = Mathf.Min(min, vertex.x);
              max = Mathf.Max(max, vertex.x);
            }

            return max - min;
          }
        }

        public float ExtentsZ {
          get {
            var min = float.PositiveInfinity;
            var max = float.NegativeInfinity;

            foreach (var vertex in Polygon) {
              min = Mathf.Min(min, vertex.y);
              max = Mathf.Max(max, vertex.y);
            }

            return max - min;
          }
        }

        public List<Vector2> Polygon = new();

        public override ArTrackableType TrackableType => ArTrackableType.Plane;
      }

      public void EnqueuePlaneCreation() {
        PendingPlanes++;
      }

      static void CreateRandomPlane(Session session, int minVertexCount, int maxVertexCount) {
        var plane = new Plane {
          Pose = new() {
            position = Random.insideUnitSphere * 10,
            rotation = Random.rotationUniform,
          },
        };

        switch (session.Config.PlaneFindingMode) {
          case ArPlaneFindingMode.Horizontal:
            plane.PlaneType = ArPlaneType.HorizontalUpwardFacing;
            break;
          case ArPlaneFindingMode.Vertical:
            plane.PlaneType = ArPlaneType.Vertical;
            break;
          case ArPlaneFindingMode.HorizontalAndVertical: {
            plane.PlaneType = Random.value switch {
              < .2f => ArPlaneType.Vertical,
              < .5f => ArPlaneType.HorizontalDownwardFacing,
              _ => ArPlaneType.HorizontalUpwardFacing
            };
          } break;
        }

        switch (plane.PlaneType) {
          case ArPlaneType.HorizontalUpwardFacing: {
            plane.Pose.rotation = Quaternion.AngleAxis(Random.Range(0, 360), Vector3.up);
          } break;
          case ArPlaneType.HorizontalDownwardFacing: {
            plane.Pose.rotation = Quaternion.AngleAxis(Random.Range(0, 360), Vector3.down);
          } break;
          case ArPlaneType.Vertical: {
            var normal = Quaternion.AngleAxis(Random.Range(0, 360), Vector3.up) * Vector3.forward;
            plane.Pose.rotation = Quaternion.LookRotation(forward: Vector3.up, upwards: normal);
          } break;
        }

        var vertexCount = Random.Range(minVertexCount, maxVertexCount);
        for (var i = 0; i < vertexCount; i++) {
          var angle = Mathf.PI * 2 * i / vertexCount;
          var vertex = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(.25f, 2f);
          plane.Polygon.Add(vertex);
        }

        session.Trackables.Add(plane);
      }

      class Anchor : ReferenceType<ArAnchor> {
        public UnityEngine.Pose Pose;
        public ArTerrainAnchorState TerrainAnchorState;
        public ArTrackingState TrackingState;
        public Unsafe.UnmanagedUTF8String CloudAnchorId;
        public ArCloudAnchorState CloudAnchorState;

        public virtual void Detach() {

        }
      }

      class CameraIntrinsics : ValueType<ArCameraIntrinsics> {
        public static ArCameraIntrinsics Create() => Create<CameraIntrinsics, ArCameraIntrinsics>();
        public Vector2 FocalLength;
        public Vector2 PrinicpalPoint;
        public Vector2Int ImageDimensions;
        public void Set(CameraIntrinsics other) {

        }
      }

      class Camera : ReferenceType<ArCamera> {
        public UnityEngine.Pose Pose;
        public Matrix4x4 ProjectionMatrix;
        public Matrix4x4 ViewMatrix;
        public CameraIntrinsics CameraIntrinsics;
        public CameraIntrinsics TextureIntrinsics;
        public ArTrackingFailureReason TrackingFailureReason;
        public ArTrackingState TrackingState;

        public void CopyFromUnityCamera(UnityEngine.Camera camera) {
          var t = camera.transform;
          Pose = new() {
            position = t.localPosition,
            rotation = t.localRotation,
          };

          ProjectionMatrix = camera.projectionMatrix;
        }
      }

      class Frame : ValueType<ArFrame> {
        public static ArFrame Create() => Create<Frame, ArFrame>();
        public Anchor[] Anchors = Array.Empty<Anchor>();
        public Trackable[] Trackables = Array.Empty<Trackable>();
        public Camera Camera;
      }

      struct Vec3 {
        public float x, y, z;

        public static implicit operator Vec3(Vector3 v) => new() {
          x = v.x,
          y = v.y,
          z = -v.z,
        };

        public static implicit operator Vector3(Vec3 v) => new(v.x, v.y, -v.z);
      }

      struct Quat {
        public float x, y, z, w;

        public static readonly Quat Identity = new() {w = 1};

        public static implicit operator Quat(Quaternion q) => new() {
          x = q.x,
          y = q.y,
          z = -q.z,
          w = -q.w
        };

        public static implicit operator Quaternion(Quat q) => new(q.x, q.y, -q.z, -q.w);
      }

      class Pose : ValueType<ArPose> {
        public Quat Rotation = Quat.Identity;
        public Vec3 Position;

        public static unsafe ArPose Create(float* poseRaw) => ArPose.FromIntPtr(GCAlloc(new Pose {
          Rotation = new() {
            x = poseRaw[0],
            y = poseRaw[1],
            z = poseRaw[2],
            w = poseRaw[3],
          },
          Position = new() {
            x = poseRaw[4],
            y = poseRaw[5],
            z = poseRaw[6],
          }}));

        public void Set(UnityEngine.Pose pose) {
          Rotation = pose.rotation;
          Position = pose.position;
        }
      }

      public override ArStatus ArSession_configure(ArSession session, ArConfig config) {
        Get(session).As<Session>().Config = Get(config).As<Config>();
        return ArStatus.Success;
      }

      public override void ArConfig_create(ArSession session, out ArConfig outConfig) {
        ValidateSessionOrThrow(session);
        outConfig = Config.Create();
      }

      public override void ArConfig_destroy(ArConfig config) {
        Get(config).Destroy<Config>();
      }

      public override void ArConfig_getAugmentedFaceMode(ArSession session, ArConfig config, out ArAugmentedFaceMode augmentedFaceMode) {
        ValidateSessionOrThrow(session);
        augmentedFaceMode = Get(config).As<Config>().AugmentedFaceMode;
      }

      public override void ArConfig_setAugmentedFaceMode(ArSession session, ArConfig config, ArAugmentedFaceMode augmentedFaceMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().AugmentedFaceMode = augmentedFaceMode;
      }

      public override void ArConfig_getAugmentedImageDatabase(ArSession session, ArConfig config,
        ArAugmentedImageDatabase outAugmentedImageDatabase) {
        ValidateSessionOrThrow(session);
        Get(outAugmentedImageDatabase).As<AugmentedImageDatabase>().Set(Get(config).As<Config>().AugmentedImageDatabase);
      }

      public override void ArConfig_getCloudAnchorMode(ArSession session, ArConfig config, out ArCloudAnchorMode outCloudAnchorMode) {
        ValidateSessionOrThrow(session);
        outCloudAnchorMode = Get(config).As<Config>().CloudAnchorMode;
      }

      public override void ArConfig_setCloudAnchorMode(ArSession session, ArConfig config, ArCloudAnchorMode cloudAnchorMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().CloudAnchorMode = cloudAnchorMode;
      }

      public override void ArConfig_getDepthMode(ArSession session, ArConfig config, out ArDepthMode outDepthMode) {
        ValidateSessionOrThrow(session);
        outDepthMode = Get(config).As<Config>().DepthMode;
      }

      public override void ArConfig_setDepthMode(ArSession session, ArConfig config, ArDepthMode mode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().DepthMode = mode;
      }

      public override void ArConfig_getFlashMode(ArSession session, ArConfig config, out ArFlashMode outFlashMode) {
        ValidateSessionOrThrow(session);
        outFlashMode = Get(config).As<Config>().FlashMode;
      }

      public override void ArConfig_setFlashMode(ArSession session, ArConfig config, ArFlashMode flashMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().FlashMode = flashMode;
      }

      public override void ArConfig_getFocusMode(ArSession session, ArConfig config, out ArFocusMode focusMode) {
        ValidateSessionOrThrow(session);
        focusMode = Get(config).As<Config>().FocusMode;
      }

      public override void ArConfig_setFocusMode(ArSession session, ArConfig config, ArFocusMode focusMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().FocusMode = focusMode;
      }

      public override void ArConfig_getGeospatialMode(ArSession session, ArConfig config, out ArGeospatialMode outGeospatialMode) {
        ValidateSessionOrThrow(session);
        outGeospatialMode = Get(config).As<Config>().GeospatialMode;
      }

      public override void ArConfig_setGeospatialMode(ArSession session, ArConfig config, ArGeospatialMode geospatialMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().GeospatialMode = geospatialMode;
      }

      public override void ArConfig_getImageStabilizationMode(ArSession session, ArConfig config,
        out ArImageStabilizationMode outImageStabilizationMode) {
        ValidateSessionOrThrow(session);
        outImageStabilizationMode = Get(config).As<Config>().ImageStabilizationMode;
      }

      public override void ArConfig_setImageStabilizationMode(ArSession session, ArConfig config,
        ArImageStabilizationMode imageStabilizationMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().ImageStabilizationMode = imageStabilizationMode;
      }

      public override void ArConfig_getInstantPlacementMode(ArSession session, ArConfig config,
        out ArInstantPlacementMode instantPlacementMode) {
        ValidateSessionOrThrow(session);
        instantPlacementMode = Get(config).As<Config>().InstantPlacementMode;
      }

      public override void ArConfig_setInstantPlacementMode(ArSession session, ArConfig config, ArInstantPlacementMode instantPlacementMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().InstantPlacementMode = instantPlacementMode;
      }

      public override void ArConfig_getLightEstimationMode(ArSession session, ArConfig config, out ArLightEstimationMode lightEstimationMode) {
        ValidateSessionOrThrow(session);
        lightEstimationMode = Get(config).As<Config>().LightEstimationMode;
      }

      public override void ArConfig_setLightEstimationMode(ArSession session, ArConfig config, ArLightEstimationMode lightEstimationMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().LightEstimationMode = lightEstimationMode;
      }

      public override void ArConfig_getSemanticMode(ArSession session, ArConfig config, out ArSemanticMode outSemanticMode) {
        ValidateSessionOrThrow(session);
        outSemanticMode = Get(config).As<Config>().SemanticMode;
      }

      public override void ArConfig_setSemanticMode(ArSession session, ArConfig config, ArSemanticMode semanticMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().SemanticMode = semanticMode;
      }

      public override void ArConfig_getStreetscapeGeometryMode(ArSession session, ArConfig config,
        out ArStreetscapeGeometryMode outStreetscapeGeometryMode) {
        ValidateSessionOrThrow(session);
        outStreetscapeGeometryMode = Get(config).As<Config>().StreetscapeGeometryMode;
      }

      public override void ArConfig_setStreetscapeGeometryMode(ArSession session, ArConfig config,
        ArStreetscapeGeometryMode streetscapeGeometryMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().StreetscapeGeometryMode = streetscapeGeometryMode;
      }

      public override void ArConfig_getTextureUpdateMode(ArSession session, ArConfig config, out ArTextureUpdateMode outTextureUpdateMode) {
        ValidateSessionOrThrow(session);
        outTextureUpdateMode = Get(config).As<Config>().TextureUpdateMode;
      }

      public override void ArConfig_setTextureUpdateMode(ArSession session, ArConfig config, ArTextureUpdateMode textureUpdateMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().TextureUpdateMode = textureUpdateMode;
      }

      public override void ArConfig_getUpdateMode(ArSession session, ArConfig config, out ArUpdateMode updateMode) {
        ValidateSessionOrThrow(session);
        updateMode = Get(config).As<Config>().UpdateMode;
      }

      public override void ArConfig_setUpdateMode(ArSession session, ArConfig config, ArUpdateMode updateMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().UpdateMode = updateMode;
      }

      public override void ArConfig_setAugmentedImageDatabase(ArSession session, ArConfig config,
        ArAugmentedImageDatabase augmentedImageDatabase) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().AugmentedImageDatabase.Set(Get(augmentedImageDatabase).As<AugmentedImageDatabase>());
      }

      public override void ArConfig_setPlaneFindingMode(ArSession session, ArConfig config, ArPlaneFindingMode planeFindingMode) {
        ValidateSessionOrThrow(session);
        Get(config).As<Config>().PlaneFindingMode = planeFindingMode;
      }

      public override void ArConfig_getPlaneFindingMode(ArSession session, ArConfig config, out ArPlaneFindingMode planeFindingMode) {
        ValidateSessionOrThrow(session);
        planeFindingMode = Get(config).As<Config>().PlaneFindingMode;
      }

      public override void ArCameraConfig_create(ArSession session, out ArCameraConfig outCameraConfig) {
        ValidateSessionOrThrow(session);
        outCameraConfig = CameraConfig.Create();
      }

      public override void ArCameraConfig_destroy(ArCameraConfig cameraConfig) {
        Get(cameraConfig).Destroy<CameraConfig>();
      }

      public override unsafe void ArCameraConfig_getCameraId(ArSession session, ArCameraConfig cameraConfig, out sbyte* outCameraId) {
        ValidateSessionOrThrow(session);
        outCameraId = Get(cameraConfig).As<CameraConfig>().CameraId.ToPointer();
      }

      public override void ArCameraConfig_getDepthSensorUsage(ArSession session, ArCameraConfig cameraConfig,
        out ArCameraConfigDepthSensorUsage outDepthSensorUsage) {
        ValidateSessionOrThrow(session);
        outDepthSensorUsage = Get(cameraConfig).As<CameraConfig>().DepthSensorUsage;
      }

      public override void ArCameraConfig_getFacingDirection(ArSession session, ArCameraConfig cameraConfig,
        out ArCameraConfigFacingDirection outFacing) {
        ValidateSessionOrThrow(session);
        outFacing = Get(cameraConfig).As<CameraConfig>().FacingDirection;
      }

      public override void ArCameraConfig_getFpsRange(ArSession session, ArCameraConfig cameraConfig, out int outMinFps, out int outMaxFps) {
        ValidateSessionOrThrow(session);
        var range = Get(cameraConfig).As<CameraConfig>().FpsRange;
        (outMinFps, outMaxFps) = (range.x, range.y);
      }

      public override void ArCameraConfig_getImageDimensions(ArSession session, ArCameraConfig cameraConfig, out int outWidth,
        out int outHeight) {
        ValidateSessionOrThrow(session);
        var dimensions = Get(cameraConfig).As<CameraConfig>().ImageDimensions;
        (outWidth, outHeight) = (dimensions.x, dimensions.y);
      }

      public override void ArCameraConfig_getStereoCameraUsage(ArSession session, ArCameraConfig cameraConfig,
        out ArCameraConfigStereoCameraUsage outStereoCameraUsage) {
        ValidateSessionOrThrow(session);
        outStereoCameraUsage = Get(cameraConfig).As<CameraConfig>().StereoCameraUsage;
      }

      public override void ArCameraConfig_getTextureDimensions(ArSession session, ArCameraConfig cameraConfig, out int outWidth,
        out int outHeight) {
        ValidateSessionOrThrow(session);
        var dimensions = Get(cameraConfig).As<CameraConfig>().TextureDimensions;
        (outWidth, outHeight) = (dimensions.x, dimensions.y);
      }

      public override void ArCameraConfigFilter_create(ArSession session, out ArCameraConfigFilter outFilter) {
        ValidateSessionOrThrow(session);
        outFilter = CameraConfigFilter.Create();
      }

      public override void ArCameraConfigFilter_destroy(ArCameraConfigFilter filter) {
        Get(filter).Destroy<CameraConfigFilter>();
      }

      public override void ArCameraConfigFilter_getDepthSensorUsage(ArSession session, ArCameraConfigFilter filter,
        out ArCameraConfigDepthSensorUsage outDepthSensorUsage) {
        ValidateSessionOrThrow(session);
        outDepthSensorUsage = Get(filter).As<CameraConfigFilter>().DepthSensorUsage;
      }

      public override void ArCameraConfigFilter_getFacingDirection(ArSession session, ArCameraConfigFilter filter,
        out ArCameraConfigFacingDirection outFacingDirectionFilter) {
        ValidateSessionOrThrow(session);
        outFacingDirectionFilter = Get(filter).As<CameraConfigFilter>().FacingDirection;
      }

      public override void ArCameraConfigFilter_getStereoCameraUsage(ArSession session, ArCameraConfigFilter filter,
        out ArCameraConfigStereoCameraUsage outStereoCameraUsage) {
        ValidateSessionOrThrow(session);
        outStereoCameraUsage = Get(filter).As<CameraConfigFilter>().StereoCameraUsage;
      }

      public override void ArCameraConfigFilter_getTargetFps(ArSession session, ArCameraConfigFilter filter,
        out ArCameraConfigTargetFps outFpsFilters) {
        ValidateSessionOrThrow(session);
        outFpsFilters = Get(filter).As<CameraConfigFilter>().TargetFps;
      }

      public override void ArCameraConfigFilter_setDepthSensorUsage(ArSession session, ArCameraConfigFilter filter,
        ArCameraConfigDepthSensorUsage depthSensorUsageFilters) {
        ValidateSessionOrThrow(session);
        Get(filter).As<CameraConfigFilter>().DepthSensorUsage = depthSensorUsageFilters;
      }

      public override void ArCameraConfigFilter_setFacingDirection(ArSession session, ArCameraConfigFilter filter,
        ArCameraConfigFacingDirection facingDirectionFilter) {
        ValidateSessionOrThrow(session);
        Get(filter).As<CameraConfigFilter>().FacingDirection = facingDirectionFilter;
      }

      public override void ArCameraConfigFilter_setStereoCameraUsage(ArSession session, ArCameraConfigFilter filter,
        ArCameraConfigStereoCameraUsage stereoCameraUsageFilters) {
        ValidateSessionOrThrow(session);
        Get(filter).As<CameraConfigFilter>().StereoCameraUsage = stereoCameraUsageFilters;
      }

      public override void ArCameraConfigFilter_setTargetFps(ArSession session, ArCameraConfigFilter filter,
        ArCameraConfigTargetFps fpsFilters) {
        ValidateSessionOrThrow(session);
        Get(filter).As<CameraConfigFilter>().TargetFps = fpsFilters;
      }

      public override void ArCameraConfigList_create(ArSession session, out ArCameraConfigList outList) {
        ValidateSessionOrThrow(session);
        outList = CreateList<CameraConfig, ArCameraConfigList>();
      }

      public override void ArCameraConfigList_destroy(ArCameraConfigList list) =>
        FreeGChandle<List<CameraConfig>>(list.ToIntPtr());

      public override void ArCameraConfigList_getItem(ArSession session, ArCameraConfigList list, int index, ArCameraConfig outCameraConfig) {
        ValidateSessionOrThrow(session);
        Get(outCameraConfig).As<CameraConfig>().Set(Get(list).As<List<CameraConfig>>()[index]);
      }

      public override void ArCameraConfigList_getSize(ArSession session, ArCameraConfigList list, out int outSize) {
        ValidateSessionOrThrow(session);
        outSize = Get(list).As<List<CameraConfig>>().Count;
      }

      public override void ArSession_getCameraConfig(ArSession session, ArCameraConfig outCameraConfig) =>
        Get(outCameraConfig).As<CameraConfig>().Set(Get(session).As<Session>().CameraConfig);

      public override void ArSession_destroy(ArSession session) => Get(session).Destroy<Session>();

      public override void ArSession_getAllAnchors(ArSession session, ArAnchorList outAnchorList) {
        var list = Get(outAnchorList).As<List<Anchor>>();
        list.Clear();
        list.AddRange(Get(session).As<Session>().Anchors);
      }

      public override void ArSession_getConfig(ArSession session, ArConfig outConfig) {
        Get(outConfig).As<Config>().Set(Get(session).As<Session>().Config);
      }

      public override void ArFrame_create(ArSession session, out ArFrame outFrame) {
        ValidateSessionOrThrow(session);
        outFrame = Frame.Create();
      }

      public override void ArFrame_destroy(ArFrame frame) => Get(frame).Destroy<Frame>();

      public override ArStatus ArSession_update(ArSession session, ArFrame frame) {
        var sessionObj = Get(session).As<Session>();
        while (sessionObj.Trackables.OfType<Plane>().Count() < MaxPlaneCount && PendingPlanes > 0) {
          CreateRandomPlane(sessionObj, MinVertexCount, MaxVertexCount);
          PendingPlanes--;
        }
        return sessionObj.Update(Get(frame).As<Frame>());
      }

      public override void ArTrackableList_create(ArSession session, out ArTrackableList outTrackableList) {
        ValidateSessionOrThrow(session);
        outTrackableList = CreateList<Trackable, ArTrackableList>();
      }

      public override void ArTrackable_getType(ArSession session, ArTrackable trackable, out ArTrackableType outTrackableType) {
        ValidateSessionOrThrow(session);
        outTrackableType = Get(trackable).As<Trackable>().TrackableType;
      }

      public override void ArTrackable_getTrackingState(ArSession session, ArTrackable trackable, out ArTrackingState outTrackingState) {
        ValidateSessionOrThrow(session);
        outTrackingState = Get(trackable).As<Trackable>().TrackingState;
      }

      public override void ArTrackable_getAnchors(ArSession session, ArTrackable trackable, ArAnchorList outAnchorList) {
        ValidateSessionOrThrow(session);
        var list = Get(outAnchorList).As<List<Anchor>>();
        list.Clear();
        list.AddRange(Get(trackable).As<Trackable>().Anchors);
      }

      public override void ArTrackable_release(ArTrackable trackable) => Release<Trackable>(trackable.ToIntPtr());

      public override void ArAnchorList_create(ArSession session, out ArAnchorList outAnchorList) {
        ValidateSessionOrThrow(session);
        outAnchorList = CreateList<Anchor, ArAnchorList>();
      }

      public override void ArAnchorList_getSize(ArSession session, ArAnchorList anchorList, out int outSize) {
        ValidateSessionOrThrow(session);
        outSize = Get(anchorList).As<List<Anchor>>().Count;
      }

      public override void ArAnchorList_acquireItem(ArSession session, ArAnchorList anchorList, int index, out ArAnchor outAnchor) {
        ValidateSessionOrThrow(session);
        outAnchor = Get(anchorList).As<List<Anchor>>()[index].Acquire();
      }

      public override void ArAnchorList_destroy(ArAnchorList anchorList) =>
        FreeGChandle<List<Trackable>>(anchorList.ToIntPtr());

      public override void ArAnchor_getPose(ArSession session, ArAnchor anchor, ArPose outPose) {
        ValidateSessionOrThrow(session);
        Get(outPose).As<Pose>().Set(Get(anchor).As<Anchor>().Pose);
      }

      public override void ArAnchor_getTerrainAnchorState(ArSession session, ArAnchor anchor, out ArTerrainAnchorState outState) {
        ValidateSessionOrThrow(session);
        outState = Get(anchor).As<Anchor>().TerrainAnchorState;
      }

      public override void ArAnchor_getTrackingState(ArSession session, ArAnchor anchor, out ArTrackingState outTrackingState) {
        ValidateSessionOrThrow(session);
        outTrackingState = Get(anchor).As<Anchor>().TrackingState;
      }

      public override void ArAnchor_release(ArAnchor anchor) => Get(anchor).Release<Anchor>();

      public override unsafe void ArAnchor_acquireCloudAnchorId(ArSession session, ArAnchor anchor, out sbyte* outCloudAnchorId) {
        ValidateSessionOrThrow(session);
        outCloudAnchorId = Get(anchor).As<Anchor>().CloudAnchorId.ToPointer();
      }

      public override void ArAnchor_getCloudAnchorState(ArSession session, ArAnchor anchor, out ArCloudAnchorState outState) {
        ValidateSessionOrThrow(session);
        outState = Get(anchor).As<Anchor>().CloudAnchorState;
      }

      public override void ArAnchor_detach(ArSession session, ArAnchor anchor) {
        ValidateSessionOrThrow(session);
        Get(anchor).As<Anchor>().Detach();
      }

      public override void ArTrackableList_destroy(ArTrackableList trackableList) =>
        FreeGChandle<List<Trackable>>(trackableList.ToIntPtr());

      public override void ArTrackableList_getSize(ArSession session, ArTrackableList trackableList, out int outSize) {
        ValidateSessionOrThrow(session);
        outSize = Get(trackableList).As<List<Trackable>>().Count;
      }

      public override void ArTrackableList_acquireItem(ArSession session, ArTrackableList trackableList, int index,
        out ArTrackable outTrackable) {
        ValidateSessionOrThrow(session);
        outTrackable = Get(trackableList).As<List<Trackable>>()[index].Acquire();
      }

      public override void ArFrame_getUpdatedTrackables(ArSession session, ArFrame frame, ArTrackableType filterType,
        ArTrackableList outTrackableList) {
        ValidateSessionOrThrow(session);

        var list = GetAs<List<Trackable>>(outTrackableList.ToIntPtr());
        list.Clear();
        list.AddRange(
          Get(frame).As<Frame>().Trackables.Where(t => t.TrackableType == filterType));
      }

      public override void ArSession_getAllTrackables(ArSession session, ArTrackableType filterType, ArTrackableList outTrackableList) {
        var list = GetAs<List<Trackable>>(outTrackableList.ToIntPtr());
        list.Clear();
        list.AddRange( Get(session).As<Session>().Trackables.Where(t => t.TrackableType == filterType));
      }

      public override void ArPlane_getCenterPose(ArSession session, ArPlane plane, ArPose outPose) {
        ValidateSessionOrThrow(session);
        var planeObj = Get(plane).As<Plane>();
        var poseObj = Get(outPose).As<Pose>();
        poseObj.Position = planeObj.Pose.position;
        poseObj.Rotation = planeObj.Pose.rotation;
      }

      public override void ArPlane_getExtentX(ArSession session, ArPlane plane, out float outExtentX) {
        ValidateSessionOrThrow(session);
        outExtentX = Get(plane).As<Plane>().ExtentsX;
      }

      public override void ArPlane_getExtentZ(ArSession session, ArPlane plane, out float outExtentZ) {
        ValidateSessionOrThrow(session);
        outExtentZ = Get(plane).As<Plane>().ExtentsZ;
      }

      public override void ArPlane_getPolygonSize(ArSession session, ArPlane plane, out int outPolygonSize) {
        ValidateSessionOrThrow(session);
        outPolygonSize = Get(plane).As<Plane>().Polygon.Count * 2;
      }

      public override unsafe void ArPlane_getPolygon(ArSession session, ArPlane plane, float* outPolygonXz) {
        ValidateSessionOrThrow(session);
        var index = 0;
        foreach (var vertex in Get(plane).As<Plane>().Polygon) {
          outPolygonXz[index++] = +vertex.x;
          outPolygonXz[index++] = -vertex.y;
        }
      }

      public override void ArPlane_getType(ArSession session, ArPlane plane, out ArPlaneType outPlaneType) {
        ValidateSessionOrThrow(session);
        outPlaneType = Get(plane).As<Plane>().PlaneType;
      }

      public override void ArPlane_acquireSubsumedBy(ArSession session, ArPlane plane, out ArPlane outSubsumedBy) {
        ValidateSessionOrThrow(session);
        outSubsumedBy = Get(plane).As<Plane>().SubsumedBy?.Acquire() ?? default;
      }

      public override unsafe void ArPose_create(ArSession session, float* poseRaw, out ArPose outPose) {
        ValidateSessionOrThrow(session);
        outPose = Pose.Create(poseRaw);
      }

      public override unsafe void ArPose_getPoseRaw(ArSession session, ArPose pose, float* outPoseRaw7) {
        ValidateSessionOrThrow(session);
        var poseObj = Get(pose).As<Pose>();

        // The order of the values is : qx, qy, qz, qw, tx, ty, tz.
        outPoseRaw7[0] = poseObj.Rotation.x;
        outPoseRaw7[1] = poseObj.Rotation.y;
        outPoseRaw7[2] = poseObj.Rotation.z;
        outPoseRaw7[3] = poseObj.Rotation.w;
        outPoseRaw7[4] = poseObj.Position.x;
        outPoseRaw7[5] = poseObj.Position.y;
        outPoseRaw7[6] = poseObj.Position.z;
      }

      public override void ArFrame_acquireCamera(ArSession session, ArFrame frame, out ArCamera outCamera) {
        ValidateSessionOrThrow(session);
        outCamera = Get(frame).As<Frame>().Camera.Acquire();
      }

      public override void ArCamera_release(ArCamera camera) => Release<Camera>(camera.ToIntPtr());

      public override void ArCamera_getDisplayOrientedPose(ArSession session, ArCamera camera, ArPose outPose) {
        ValidateSessionOrThrow(session);
        var cameraObj = Get(camera).As<Camera>();
        var poseObj = Get(outPose).As<Pose>();
        poseObj.Position = cameraObj.Pose.position;
        poseObj.Rotation = cameraObj.Pose.rotation;
      }

      public override unsafe void ArCamera_getProjectionMatrix(ArSession session, ArCamera camera, float near, float far,
        float* destColMajor4x4) {
        ValidateSessionOrThrow(session);
        var matrix = Get(camera).As<Camera>().ProjectionMatrix;
        UnsafeUtility.MemCpy(destColMajor4x4, &matrix, sizeof(Matrix4x4));
      }

      public override void ArCamera_getImageIntrinsics(ArSession session, ArCamera camera, ArCameraIntrinsics outCameraIntrinsics) {
        ValidateSessionOrThrow(session);
        Get(outCameraIntrinsics).As<CameraIntrinsics>().Set(Get(camera).As<Camera>().CameraIntrinsics);
      }

      public override void ArCamera_getPose(ArSession session, ArCamera camera, ArPose outPose) {
        ValidateSessionOrThrow(session);
        Get(outPose).As<Pose>().Set(Get(camera).As<Camera>().Pose);
      }

      public override void ArCamera_getTextureIntrinsics(ArSession session, ArCamera camera, ArCameraIntrinsics outCameraIntrinsics) {
        ValidateSessionOrThrow(session);
        Get(outCameraIntrinsics).As<CameraIntrinsics>().Set(Get(camera).As<Camera>().TextureIntrinsics);
      }

      public override void ArCamera_getTrackingFailureReason(ArSession session, ArCamera camera,
        out ArTrackingFailureReason outTrackingFailureReason) {
        ValidateSessionOrThrow(session);
        outTrackingFailureReason = Get(camera).As<Camera>().TrackingFailureReason;
      }

      public override void ArCamera_getTrackingState(ArSession session, ArCamera camera, out ArTrackingState outTrackingState) {
        ValidateSessionOrThrow(session);
        outTrackingState = Get(camera).As<Camera>().TrackingState;
      }

      public override unsafe void ArCamera_getViewMatrix(ArSession session, ArCamera camera, float* outColMajor4x4) {
        ValidateSessionOrThrow(session);
        var matrix = Get(camera).As<Camera>().ViewMatrix;
        UnsafeUtility.MemCpy(outColMajor4x4, &matrix, sizeof(Matrix4x4));
      }

      public override void ArCameraIntrinsics_create(ArSession session, out ArCameraIntrinsics outCameraIntrinsics) {
        ValidateSessionOrThrow(session);
        outCameraIntrinsics = CameraIntrinsics.Create();
      }

      public override void ArCameraIntrinsics_destroy(ArCameraIntrinsics cameraIntrinsics) =>
        Get(cameraIntrinsics).Destroy<CameraIntrinsics>();

      public override void ArCameraIntrinsics_getFocalLength(ArSession session, ArCameraIntrinsics intrinsics, out float outFx,
        out float outFy) {
        ValidateSessionOrThrow(session);
        var focalLength = Get(intrinsics).As<CameraIntrinsics>().FocalLength;
        (outFx, outFy) = (focalLength.x, focalLength.y);
      }

      public override void ArCameraIntrinsics_getImageDimensions(ArSession session, ArCameraIntrinsics intrinsics, out int outWidth,
        out int outHeight) {
        ValidateSessionOrThrow(session);
        var dimensions = Get(intrinsics).As<CameraIntrinsics>().ImageDimensions;
        (outWidth, outHeight) = (dimensions.x, dimensions.y);
      }

      public override void ArCameraIntrinsics_getPrincipalPoint(ArSession session, ArCameraIntrinsics intrinsics, out float outCx,
        out float outCy) {
        ValidateSessionOrThrow(session);
        var point = Get(intrinsics).As<CameraIntrinsics>().PrinicpalPoint;
        (outCx, outCy) = (point.x, point.y);
      }

      public override void ArSession_isDepthModeSupported(ArSession session, ArDepthMode depthMode, out int outIsSupported) =>
        outIsSupported = Get(session).As<Session>().IsDepthModeSupported(depthMode) ? 1 : 0;

      public override void ArSession_isGeospatialModeSupported(ArSession session, ArGeospatialMode geospatialMode, out int outIsSupported) =>
        outIsSupported = Get(session).As<Session>().IsGeospatialModeSupported(geospatialMode) ? 1 : 0;

      public override void ArSession_isImageStabilizationModeSupported(ArSession session, ArImageStabilizationMode imageStabilizationMode,
        out int outIsSupported) =>
        outIsSupported = Get(session).As<Session>().IsImageStabilizationModeSupported(imageStabilizationMode) ? 1 : 0;

      public override void ArSession_isSemanticModeSupported(ArSession session, ArSemanticMode semanticMode, out int outIsSupported) =>
        outIsSupported = Get(session).As<Session>().IsSemanticModeSupported(semanticMode) ? 1 : 0;

      public override void ArSession_setDisplayGeometry(ArSession session, ASurfaceRotation rotation, int width, int height) =>
        Get(session).As<Session>().DisplayGeometry = new() {
          Rotation = rotation,
          Width = width,
          Height = height,
        };

      public override void ArSession_setCameraTextureName(ArSession session, uint textureId) =>
        Get(session).As<Session>().TextureNames = new[] {textureId};

      public override unsafe void ArSession_setCameraTextureNames(ArSession session, int numberOfTextures, uint* textureIds) {
        var names = new uint[numberOfTextures];
        for (var i = 0; i < numberOfTextures; i++) {
          names[i] = textureIds[i];
        }

        Get(session).As<Session>().TextureNames = names;
      }

      public override void ArSession_getSupportedCameraConfigs(ArSession session, ArCameraConfigList list) {
        var configList = Get(list).As<List<CameraConfig>>();
        configList.Clear();
        configList.AddRange(Get(session).As<Session>().SupportedCameraConfigs);
      }

      public override void ArSession_getSupportedCameraConfigsWithFilter(ArSession session, ArCameraConfigFilter filter,
        ArCameraConfigList list) {
        var configList = Get(list).As<List<CameraConfig>>();
        var configFilter = Get(filter).As<CameraConfigFilter>();

        configList.Clear();
        configList.AddRange(Get(session).As<Session>().SupportedCameraConfigs.Where(configFilter.Supports));
      }

      public override void ArSession_acquireEarth(ArSession session, out ArEarth outEarth) {
        var sessionObj = Get(session).As<Session>();
        if (sessionObj.Config.GeospatialMode == ArGeospatialMode.Disabled) {
          outEarth = default;
        } else {
          outEarth = Get(session).As<Session>().Earth?.Acquire() ?? default;
        }
      }

      public override void ArEarth_getEarthState(ArSession session, ArEarth earth, out ArEarthState outState) {
        ValidateSessionOrThrow(session);
        outState = Get(earth).As<Earth>().EarthState;
      }

      public override void ArEarth_getCameraGeospatialPose(ArSession session, ArEarth earth, ArGeospatialPose outCameraGeospatialPose) {
        ValidateSessionOrThrow(session);
        Get(outCameraGeospatialPose).As<GeospatialPose>().Set(Get(earth).As<Earth>().CameraGeospatialPose);
      }

      public override void ArGeospatialPose_create(ArSession session, out ArGeospatialPose outPose) {
        ValidateSessionOrThrow(session);
        outPose = GeospatialPose.Create();
      }

      public override void ArGeospatialPose_destroy(ArGeospatialPose pose) => Get(pose).Destroy<GeospatialPose>();

      public override void ArGeospatialPose_getLatitudeLongitude(ArSession session, ArGeospatialPose geospatialPose, out double outLatitudeDegrees, out double outLongitudeDegrees) {
        ValidateSessionOrThrow(session);
        var pose = Get(geospatialPose).As<GeospatialPose>();
        outLatitudeDegrees = pose.Latitude;
        outLongitudeDegrees = pose.Longitude;
      }

      public override void ArGeospatialPose_getHorizontalAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outHorizontalAccuracyMeters) {
        ValidateSessionOrThrow(session);
        outHorizontalAccuracyMeters = Get(geospatialPose).As<GeospatialPose>().HorizontalAccuracy;
      }

      public override void ArGeospatialPose_getAltitude(ArSession session, ArGeospatialPose geospatialPose, out double outAltitudeMeters) {
        ValidateSessionOrThrow(session);
        outAltitudeMeters = Get(geospatialPose).As<GeospatialPose>().Altitude;
      }

      public override void ArGeospatialPose_getVerticalAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outVerticalAccuracyMeters) {
        ValidateSessionOrThrow(session);
        outVerticalAccuracyMeters = Get(geospatialPose).As<GeospatialPose>().VerticalAccuracy;
      }

      public override void ArGeospatialPose_getHeading(ArSession session, ArGeospatialPose geospatialPose, out double outHeadingDegrees) {
        ValidateSessionOrThrow(session);
        outHeadingDegrees = Get(geospatialPose).As<GeospatialPose>().Heading;
      }

      public override void ArGeospatialPose_getHeadingAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outHeadingAccuracyDegrees) {
        ValidateSessionOrThrow(session);
        outHeadingAccuracyDegrees = Get(geospatialPose).As<GeospatialPose>().HeadingAccuracy;
      }

      public override unsafe void ArGeospatialPose_getEastUpSouthQuaternion(ArSession session, ArGeospatialPose geospatialPose, float* outQuaternion4) {
        ValidateSessionOrThrow(session);
        var quat = Get(geospatialPose).As<GeospatialPose>().EastUpSouthQuaternion;
        outQuaternion4[0] = quat.x;
        outQuaternion4[1] = quat.y;
        outQuaternion4[2] = quat.z;
        outQuaternion4[3] = quat.w;
      }

      public override void ArGeospatialPose_getOrientationYawAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outOrientationYawAccuracyDegrees) {
        ValidateSessionOrThrow(session);
        outOrientationYawAccuracyDegrees = Get(geospatialPose).As<GeospatialPose>().OrientationYawAccuracy;
      }
    }
  }
}
