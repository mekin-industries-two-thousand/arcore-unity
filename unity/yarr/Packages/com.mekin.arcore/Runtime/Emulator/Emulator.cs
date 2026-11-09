using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Mekin.ArCore.Interop;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Mekin.ArCore {
  public partial class Emulator : EmulatorBase {
    public static EmulatorBase Instance { get; set; } = new Emulator();

    public ArAvailability Availability { get; set; } = ArAvailability.UnsupportedDeviceNotCapable;

    public Emulator() {
      if (UnityEngine.Camera.main) {
        UnityCameraParams.SetFrom(UnityEngine.Camera.main);
      }
    }

    public class UnityCamera {
      public Matrix4x4 ProjectionMatrix;
      public float Near;
      public float Far;

      public void SetFrom(UnityEngine.Camera camera) {
        ProjectionMatrix = camera.projectionMatrix;
        Near = camera.nearClipPlane;
        Far = camera.farClipPlane;
      }
    }

    public UnityCamera UnityCameraParams = new();

    public static TDevice Create<TEmulated, TDevice>()
      where TEmulated : class, new()
      where TDevice : struct, IObject<TDevice>
      => default(TDevice).InstanceStaticFromIntPtr(GCAlloc(new TEmulated()));

    public static TDevice CreateList<TEmulated, TDevice>()
      where TEmulated : class
      where TDevice : struct, IObject<TDevice>
      => default(TDevice).InstanceStaticFromIntPtr(Create<List<TEmulated>>());

    public static nint Create<T>() where T : class, new() => GCAlloc(new T());

    public static nint GCAlloc<T>(T obj) where T : class => GCHandle.ToIntPtr(GCHandle.Alloc(obj));

    public static void FreeGChandle<T>(IntPtr ptr) {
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

    public static void Release<T>(IntPtr ptr) where T : ReferenceType {
      if (ptr == IntPtr.Zero) return;
      GetAs<T>(ptr).Release();
    }

    public static void Destroy<T>(IntPtr ptr) where T : ValueType => FreeGChandle<T>(ptr);

    public static T GetAs<T>(IntPtr ptr) where T : class {
      var handle = GCHandle.FromIntPtr(ptr);
      if (handle.Target is T t) {
        return t;
      } else {
        throw new InvalidOperationException(
          $"Trying to release or destroy an object which must be for type {typeof(T)} but was {handle.Target?.GetType()}");
      }
    }

    /// <summary>
    /// Reinterprets an ARCore object's native pointer as a GCHandle to an emulated object.
    /// </summary>
    /// <typeparam name="TDevice">The ARCore type (e.g., <see cref="ArSession"/>)</typeparam>
    public readonly struct Helper<TDevice>
      where TDevice : struct, IObject<TDevice> {
      readonly TDevice _obj;
      public Helper(TDevice obj) => _obj = obj;
      public TEmulated As<TEmulated>() where TEmulated : class => GetAs<TEmulated, TDevice>(_obj);
      public void Destroy<T>() where T : ValueType => Emulator.Destroy<T>(_obj.ToIntPtr());
      public void Release<T>() where T : ReferenceType => As<T>().Release();
    }

    public static Helper<TARCore> Get<TARCore>(TARCore obj) where TARCore : struct, IObject<TARCore> => new(obj);

    static TEmulated GetAs<TEmulated, TDevice>(TDevice arcoreObj)
      where TEmulated : class
      where TDevice : IObject<TDevice> {
      var handle = GCHandle.FromIntPtr(arcoreObj.ToIntPtr());
      if (handle.Target is TEmulated t) {
        return t;
      }

      throw new InvalidOperationException(
        $"Trying to release or destroy an object which must be for type {typeof(TEmulated)} but was {handle.Target?.GetType()}");
    }

    public abstract class Object {
      protected GCHandle _gcHandle;
      public IntPtr ToIntPtr() => GCHandle.ToIntPtr(_gcHandle);
      public Object() => _gcHandle = GCHandle.Alloc(this);
    }

    public class ValueType : Object { }

    public class ValueType<TEmulated, TDevice> : ValueType
      where TEmulated : class
      where TDevice : struct, IObject<TDevice>, IValueType {
      public readonly TDevice ArObject;
      public ValueType() => ArObject = default(TDevice).InstanceStaticFromIntPtr(ToIntPtr());

      public static TEmulated From(TDevice obj) => Get(obj).As<TEmulated>();
      public static implicit operator TDevice(ValueType<TEmulated, TDevice> self) => self.ArObject;
    }

    public class ReferenceType : Object {
      protected int _referenceCount = 1;

      public void AddReference() => _referenceCount++;
      public void RemoveReference() => _referenceCount--;
      public virtual void Release() => RemoveReference();
    }

    public class ReferenceType<TEmulated, TDevice> : ReferenceType
      where TEmulated : class
      where TDevice : struct, IObject<TDevice>, IReferenceType {
      public TDevice Acquire() {
        AddReference();
        return default(TDevice).InstanceStaticFromIntPtr(ToIntPtr());
      }

      public static TEmulated From(TDevice obj) => Get(obj).As<TEmulated>();
    }

    public struct Vec3 {
      public float x, y, z;

      public static implicit operator Vec3(Vector3 v) => new() {
        x = +v.x,
        y = +v.y,
        z = -v.z,
      };

      public static implicit operator Vector3(Vec3 v) => new(v.x, v.y, -v.z);
    }

    public struct Quat {
      public float x, y, z, w;
      public static readonly Quat Identity = new() {w = 1};
      public static implicit operator Quat(Quaternion q) => new() {
        x = +q.x,
        y = +q.y,
        z = -q.z,
        w = -q.w
      };

      public static implicit operator Quaternion(Quat q) => new(q.x, q.y, -q.z, -q.w);
    }

    public struct DisplayGeometry {
      public ASurfaceRotation Rotation;
      public int Width;
      public int Height;
    }

    partial class GeospatialPose {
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

    partial class Earth {
      public ArEarthState EarthState;

      public GeospatialPose CameraGeospatialPose = new();

      public virtual ArStatus GetGeospatialPose(ArPose pose, ArGeospatialPose outGeospatialPose) {
        return ArStatus.ErrorNotYetAvailable;
      }

      public virtual ArStatus GetPose(double latitude, double longitude, double altitude, in Quat eusQuaternion4,
        ArPose outPose) {
        return ArStatus.ErrorNotYetAvailable;
      }

      public virtual ArStatus AcquireNewAnchor(double latitude, double longitude, double altitude,
        in Quat eusQuaternion4,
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

    partial class Session {
      public Earth Earth;
      public readonly List<Trackable> Trackables = new();
      public readonly List<Anchor> Anchors = new();
      public Config Config = new();
      public CameraConfig CameraConfig = new();
      public List<CameraConfig> SupportedCameraConfigs = new();
      public Camera Camera = new();
      public DisplayGeometry DisplayGeometry;
      public uint[] TextureNames = Array.Empty<uint>();

      public virtual bool IsDepthModeSupported(ArDepthMode depthMode) => true;
      public virtual bool IsGeospatialModeSupported(ArGeospatialMode geospatialMode) => true;
      public virtual bool IsImageStabilizationModeSupported(ArImageStabilizationMode imageStabilizationMode) => true;
      public virtual bool IsSemanticModeSupported(ArSemanticMode semanticMode) => true;

      public virtual ArStatus Pause() => ArStatus.Success;
      public virtual ArStatus Resume() => ArStatus.Success;

      public virtual ArStatus Update(Emulator emulator, Frame frame) {
        // Update camera
        Camera.ProjectionMatrix = emulator.UnityCameraParams.ProjectionMatrix;

        frame.AllTrackables = Trackables.ToArray();
        frame.UpdatedTrackables = Trackables.Where(t => {
          var wasUpdated = t.WasUpdated;
          t.WasUpdated = false;
          return wasUpdated;
        }).ToArray();
        frame.Anchors = Anchors.ToArray();
        frame.Camera = Camera;
        return ArStatus.Success;
      }
    }

    partial class AugmentedImageDatabase {
      public byte[] Bytes = Array.Empty<byte>();

      public void Set(AugmentedImageDatabase other) => Bytes = other.Bytes.ToArray();

      public static AugmentedImageDatabase Deserialize(ReadOnlySpan<byte> databaseBytes) => new() {
        Bytes = databaseBytes.ToArray()
      };

      public Span<byte> Serialize() => Bytes;
    }

    partial class Config {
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

    partial class CameraConfig {
      public Vector2Int ImageDimensions;
      public Vector2Int TextureDimensions;
      public Vector2Int FpsRange;
      public ArCameraConfigDepthSensorUsage DepthSensorUsage;
      public Unsafe.UnmanagedUTF8String CameraId;
      public ArCameraConfigFacingDirection FacingDirection;
      public ArCameraConfigStereoCameraUsage StereoCameraUsage;

      ~CameraConfig() => CameraId.Dispose();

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

    partial class CameraConfigFilter {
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

    abstract partial class Trackable {
      public abstract ArTrackableType TrackableType { get; }
      public ArTrackingState TrackingState;
      public List<Anchor> Anchors = new();
      public bool WasUpdated = true;
    }

    public abstract class Trackable<TEmulated, TDevice> : Trackable
      where TEmulated : class
      where TDevice : struct, IObject<TDevice>, IReferenceType {
      public new TDevice Acquire() {
        AddReference();
        return default(TDevice).InstanceStaticFromIntPtr(ToIntPtr());
      }

      public static TEmulated From(TDevice obj) => Get(obj).As<TEmulated>();
    }

    partial class Plane {
      public ArPlaneType PlaneType;

      public UnityEngine.Pose Pose = UnityEngine.Pose.identity;

      public Plane SubsumedBy;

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
    }

    partial class Anchor {
      public UnityEngine.Pose Pose;
      public ArTerrainAnchorState TerrainAnchorState;
      public ArTrackingState TrackingState;
      public Unsafe.UnmanagedUTF8String CloudAnchorId;
      public ArCloudAnchorState CloudAnchorState;

      public virtual void Detach() {
        throw new NotImplementedException();
      }

      ~Anchor() => CloudAnchorId.Dispose();
    }

    partial class HitResult {
      public float Distance;
      public UnityEngine.Pose Pose;
      public Trackable Trackable;
    }

    partial class CameraIntrinsics {
      public Vector2 FocalLength;
      public Vector2 PrinicpalPoint;
      public Vector2Int ImageDimensions;

      public void Set(CameraIntrinsics other) {
        FocalLength = other.FocalLength;
        PrinicpalPoint = other.PrinicpalPoint;
        ImageDimensions = other.ImageDimensions;
      }
    }

    partial class Camera {
      public UnityEngine.Pose Pose = UnityEngine.Pose.identity;
      public Matrix4x4 ProjectionMatrix;
      public Matrix4x4 ViewMatrix;
      public CameraIntrinsics CameraIntrinsics;
      public CameraIntrinsics TextureIntrinsics;
      public ArTrackingFailureReason TrackingFailureReason;
      public ArTrackingState TrackingState;
    }

    public struct NativePose {
      public Quat Rotation;
      public Vec3 Position;
    }

    partial class PointCloud {
      public long Timestamp;
      public Vec3[] Data = Array.Empty<Vec3>();
      public int[] Ids = Array.Empty<int>();
    }

    partial class Frame {
      public long Timestamp;
      public NativePose AndroidSensorPose;
      public ArStatus PointCloudState;
      public PointCloud PointCloud = new();
      public Anchor[] Anchors = Array.Empty<Anchor>();
      public Trackable[] AllTrackables = Array.Empty<Trackable>();
      public Trackable[] UpdatedTrackables = Array.Empty<Trackable>();
      public Camera Camera;
    }

    partial class Pose {
      public Quat Rotation = Quat.Identity;
      public Vec3 Position;

      public unsafe Pose(float* poseRaw) {
        SetPoseRaw(poseRaw);
      }

      public unsafe void SetPoseRaw(float* poseRaw) {
        // The order of the values is : qx, qy, qz, qw, tx, ty, tz.
        Rotation = new() {
          x = poseRaw[0],
          y = poseRaw[1],
          z = poseRaw[2],
          w = poseRaw[3],
        };

        Position = new() {
          x = poseRaw[4],
          y = poseRaw[5],
          z = poseRaw[6],
        };
      }

      public unsafe void GetPoseRaw(float* outPoseRaw7) {
        // The order of the values is : qx, qy, qz, qw, tx, ty, tz.
        outPoseRaw7[0] = Rotation.x;
        outPoseRaw7[1] = Rotation.y;
        outPoseRaw7[2] = Rotation.z;
        outPoseRaw7[3] = Rotation.w;
        outPoseRaw7[4] = Position.x;
        outPoseRaw7[5] = Position.y;
        outPoseRaw7[6] = Position.z;
      }

      public Pose Set(UnityEngine.Pose pose) {
        Rotation = pose.rotation;
        Position = pose.position;
        return this;
      }
    }

    partial class Future {
      public ArFutureState State;
    }

    public abstract class Future<TEmulated, TDevice> : Future
      where TEmulated : class
      where TDevice : struct, IObject<TDevice>, IFuture, IReferenceType {
      public static TEmulated From(TDevice obj) => Get(obj).As<TEmulated>();
    }

    public void ValidateSessionOrThrow(ArSession session) {
      _ = Get(session).As<Session>();
    }

    public override unsafe void ArCoreApk_checkAvailability(void* env, void* context,
      out ArAvailability outAvailability) {
      outAvailability = Availability;
    }

    public override unsafe void ArCoreApk_checkAvailabilityAsync(void* env, void* applicationContext,
      void* callbackContext,
      ArAvailabilityCallback callback) {
      CheckAvailabilityAsync((nint) callbackContext, callback);
    }

    public override unsafe ArStatus ArCoreApk_requestInstall(void* env, void* applicationActivity, int userRequestedInstall,
      out ArInstallStatus outInstallStatus) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArCoreApk_requestInstallCustom(void* env, void* applicationActivity, int userRequestedInstall,
      ArInstallBehavior installBehavior, ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus) {
      throw new NotImplementedException();
    }

    protected virtual async void CheckAvailabilityAsync(nint callbackContext, ArAvailabilityCallback callback) {
      try {
        // Wait a frame so that we can simulate the actual checking
        await Awaitable.NextFrameAsync();
        unsafe {
          callback((void*) callbackContext, Availability);
        }
      }
      catch (Exception e) {
        Debug.LogException(e);
      }
    }

    public override unsafe ArStatus ArSession_create(void* env, void* context, out ArSession outSessionPointer) {
      if (Availability == ArAvailability.SupportedInstalled) {
        outSessionPointer = new Session();
        return ArStatus.Success;
      }

      outSessionPointer = default;
      return Availability switch {
        ArAvailability.UnsupportedDeviceNotCapable => ArStatus.UnavailableDeviceNotCompatible,
        ArAvailability.SupportedApkTooOld => ArStatus.UnavailableApkTooOld,
        ArAvailability.SupportedNotInstalled => ArStatus.UnavailableArcoreNotInstalled,
        _ => ArStatus.ErrorFatal
      };
    }

    public override unsafe ArStatus ArSession_createWithFeatures(void* env, void* context, ArSessionFeature* features,
      out ArSession outSessionPointer) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.2.0. Please see function documentation")]
    public override ArStatus ArSession_checkSupported(ArSession session, ArConfig config) {
      throw new NotImplementedException();
    }

    public override ArStatus ArSession_configure(ArSession session, ArConfig config) {
      Get(session).As<Session>().Config = Get(config).As<Config>();
      return ArStatus.Success;
    }

    public override void ArFuture_release(ArFuture future) {
      throw new NotImplementedException();
    }

    public override void ArConfig_create(ArSession session, out ArConfig outConfig) {
      ValidateSessionOrThrow(session);
      outConfig = new Config();
    }

    public override void ArConfig_destroy(ArConfig config) {
      Get(config).Destroy<Config>();
    }

    public override void ArConfig_getAugmentedFaceMode(ArSession session, ArConfig config,
      out ArAugmentedFaceMode augmentedFaceMode) {
      ValidateSessionOrThrow(session);
      augmentedFaceMode = Get(config).As<Config>().AugmentedFaceMode;
    }

    public override void ArConfig_setAugmentedFaceMode(ArSession session, ArConfig config,
      ArAugmentedFaceMode augmentedFaceMode) {
      ValidateSessionOrThrow(session);
      Get(config).As<Config>().AugmentedFaceMode = augmentedFaceMode;
    }

    public override void ArConfig_getAugmentedImageDatabase(ArSession session, ArConfig config,
      ArAugmentedImageDatabase outAugmentedImageDatabase) {
      ValidateSessionOrThrow(session);
      Get(outAugmentedImageDatabase).As<AugmentedImageDatabase>().Set(Get(config).As<Config>().AugmentedImageDatabase);
    }

    public override void ArConfig_getCloudAnchorMode(ArSession session, ArConfig config,
      out ArCloudAnchorMode outCloudAnchorMode) {
      ValidateSessionOrThrow(session);
      outCloudAnchorMode = Get(config).As<Config>().CloudAnchorMode;
    }

    public override void ArConfig_setCloudAnchorMode(ArSession session, ArConfig config,
      ArCloudAnchorMode cloudAnchorMode) {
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

    public override void ArConfig_getGeospatialMode(ArSession session, ArConfig config,
      out ArGeospatialMode outGeospatialMode) {
      ValidateSessionOrThrow(session);
      outGeospatialMode = Get(config).As<Config>().GeospatialMode;
    }

    public override void
      ArConfig_setGeospatialMode(ArSession session, ArConfig config, ArGeospatialMode geospatialMode) {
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

    public override void ArConfig_setInstantPlacementMode(ArSession session, ArConfig config,
      ArInstantPlacementMode instantPlacementMode) {
      ValidateSessionOrThrow(session);
      Get(config).As<Config>().InstantPlacementMode = instantPlacementMode;
    }

    public override void ArConfig_getLightEstimationMode(ArSession session, ArConfig config,
      out ArLightEstimationMode lightEstimationMode) {
      ValidateSessionOrThrow(session);
      lightEstimationMode = Get(config).As<Config>().LightEstimationMode;
    }

    public override void ArConfig_setLightEstimationMode(ArSession session, ArConfig config,
      ArLightEstimationMode lightEstimationMode) {
      ValidateSessionOrThrow(session);
      Get(config).As<Config>().LightEstimationMode = lightEstimationMode;
    }

    public override void ArConfig_getSemanticMode(ArSession session, ArConfig config,
      out ArSemanticMode outSemanticMode) {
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

    public override void ArConfig_getTextureUpdateMode(ArSession session, ArConfig config,
      out ArTextureUpdateMode outTextureUpdateMode) {
      ValidateSessionOrThrow(session);
      outTextureUpdateMode = Get(config).As<Config>().TextureUpdateMode;
    }

    public override void ArConfig_setTextureUpdateMode(ArSession session, ArConfig config,
      ArTextureUpdateMode textureUpdateMode) {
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

    public override void ArConfig_setPlaneFindingMode(ArSession session, ArConfig config,
      ArPlaneFindingMode planeFindingMode) {
      ValidateSessionOrThrow(session);
      Get(config).As<Config>().PlaneFindingMode = planeFindingMode;
    }

    public override void ArConfig_getPlaneFindingMode(ArSession session, ArConfig config,
      out ArPlaneFindingMode planeFindingMode) {
      ValidateSessionOrThrow(session);
      planeFindingMode = Get(config).As<Config>().PlaneFindingMode;
    }

    public override void ArCameraConfig_create(ArSession session, out ArCameraConfig outCameraConfig) {
      ValidateSessionOrThrow(session);
      outCameraConfig = new ArCameraConfig();
    }

    public override void ArCameraConfig_destroy(ArCameraConfig cameraConfig) {
      Get(cameraConfig).Destroy<CameraConfig>();
    }

    public override unsafe void ArCameraConfig_getCameraId(ArSession session, ArCameraConfig cameraConfig,
      out sbyte* outCameraId) {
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

    public override void ArCameraConfig_getFpsRange(ArSession session, ArCameraConfig cameraConfig, out int outMinFps,
      out int outMaxFps) {
      ValidateSessionOrThrow(session);
      var range = Get(cameraConfig).As<CameraConfig>().FpsRange;
      (outMinFps, outMaxFps) = (range.x, range.y);
    }

    public override void ArCameraConfig_getImageDimensions(ArSession session, ArCameraConfig cameraConfig,
      out int outWidth,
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

    public override void ArCameraConfig_getTextureDimensions(ArSession session, ArCameraConfig cameraConfig,
      out int outWidth,
      out int outHeight) {
      ValidateSessionOrThrow(session);
      var dimensions = Get(cameraConfig).As<CameraConfig>().TextureDimensions;
      (outWidth, outHeight) = (dimensions.x, dimensions.y);
    }

    public override void ArCameraConfigFilter_create(ArSession session, out ArCameraConfigFilter outFilter) {
      ValidateSessionOrThrow(session);
      outFilter = new CameraConfigFilter();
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

    public override void ArRecordingConfig_create(ArSession session, out ArRecordingConfig outConfig) {
      throw new NotImplementedException();
    }
    public override void ArRecordingConfig_destroy(ArRecordingConfig config) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public override unsafe void ArRecordingConfig_getMp4DatasetFilePath(ArSession session, ArRecordingConfig config,
      out sbyte* outMp4DatasetFilePath) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public override unsafe void ArRecordingConfig_setMp4DatasetFilePath(ArSession session, ArRecordingConfig config,
      sbyte* mp4DatasetFilePath) {
      throw new NotImplementedException();
    }

    public override unsafe void ArRecordingConfig_getMp4DatasetUri(ArSession session, ArRecordingConfig config,
      out sbyte* outMp4DatasetUri) {
      throw new NotImplementedException();
    }

    public override unsafe void ArRecordingConfig_setMp4DatasetUri(ArSession session, ArRecordingConfig config, sbyte* mp4DatasetUri) {
      throw new NotImplementedException();
    }
    public override void ArRecordingConfig_getAutoStopOnPause(ArSession session, ArRecordingConfig config, out int outConfigEnabled) {
      throw new NotImplementedException();
    }
    public override void ArRecordingConfig_setAutoStopOnPause(ArSession session, ArRecordingConfig config, int configEnabled) {
      throw new NotImplementedException();
    }
    public override void ArRecordingConfig_getRecordingRotation(ArSession session, ArRecordingConfig config, out int outRecordingRotation) {
      throw new NotImplementedException();
    }
    public override void ArRecordingConfig_setRecordingRotation(ArSession session, ArRecordingConfig config, int recordingRotation) {
      throw new NotImplementedException();
    }
    public override void ArRecordingConfig_addTrack(ArSession session, ArRecordingConfig config, ArTrack track) {
      throw new NotImplementedException();
    }
    public override void ArTrack_create(ArSession session, out ArTrack outTrack) {
      throw new NotImplementedException();
    }
    public override void ArTrack_setId(ArSession session, ArTrack track, in Guid trackIdUuid16) {
      throw new NotImplementedException();
    }

    public override unsafe void ArTrack_setMetadata(ArSession session, ArTrack track, byte* trackMetadataBuffer,
      ulong trackMetadataBufferSize) {
      throw new NotImplementedException();
    }

    public override unsafe void ArTrack_setMimeType(ArSession session, ArTrack track, sbyte* mimeType) {
      throw new NotImplementedException();
    }
    public override void ArTrack_destroy(ArTrack track) {
      throw new NotImplementedException();
    }

    public override unsafe void ArHostCloudAnchorFuture_acquireResultCloudAnchorId(ArSession session, ArHostCloudAnchorFuture future,
      out sbyte* outCloudAnchorId) {
      throw new NotImplementedException();
    }

    public override void ArHostCloudAnchorFuture_getResultCloudAnchorState(ArSession session, ArHostCloudAnchorFuture future,
      out ArCloudAnchorState outCloudAnchorState) {
      throw new NotImplementedException();
    }

    public override void ArResolveCloudAnchorFuture_acquireResultAnchor(ArSession session, ArResolveCloudAnchorFuture future,
      out ArAnchor outAnchor) {
      throw new NotImplementedException();
    }

    public override void ArResolveCloudAnchorFuture_getResultCloudAnchorState(ArSession session, ArResolveCloudAnchorFuture future,
      out ArCloudAnchorState outCloudAnchorState) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArFrame_recordTrackData(ArSession session, ArFrame frame, in Guid trackIdUuid16, void* payload,
      ulong payloadSize) {
      throw new NotImplementedException();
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

    public override void ArCameraConfigList_getItem(ArSession session, ArCameraConfigList list, int index,
      ArCameraConfig outCameraConfig) {
      ValidateSessionOrThrow(session);
      Get(outCameraConfig).As<CameraConfig>().Set(Get(list).As<List<CameraConfig>>()[index]);
    }

    public override void ArCameraConfigList_getSize(ArSession session, ArCameraConfigList list, out int outSize) {
      ValidateSessionOrThrow(session);
      outSize = Get(list).As<List<CameraConfig>>().Count;
    }

    public override ArStatus ArSession_setCameraConfig(ArSession session, ArCameraConfig cameraConfig) {
      throw new NotImplementedException();
    }

    public override void ArSession_getCameraConfig(ArSession session, ArCameraConfig outCameraConfig) =>
      Get(outCameraConfig).As<CameraConfig>().Set(Get(session).As<Session>().CameraConfig);

    public override void ArSession_destroy(ArSession session) => Get(session).Destroy<Session>();

    public override ArStatus ArSession_acquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      throw new NotImplementedException();
    }

    public override void ArSession_getAllAnchors(ArSession session, ArAnchorList outAnchorList) {
      var list = Get(outAnchorList).As<List<Anchor>>();
      list.Clear();
      list.AddRange(Get(session).As<Session>().Anchors);
    }

    public override void ArSession_getConfig(ArSession session, ArConfig outConfig) {
      Get(outConfig).As<Config>().Set(Get(session).As<Session>().Config);
    }

    public override ArStatus ArSession_resume(ArSession session) {
      return ((Session)session).Resume();
    }

    public override ArStatus ArSession_pause(ArSession session) {
      return ((Session)session).Pause();
    }

    public override void ArFrame_create(ArSession session, out ArFrame outFrame) {
      ValidateSessionOrThrow(session);
      outFrame = new Frame();
    }

    public override void ArFrame_destroy(ArFrame frame) => Get(frame).Destroy<Frame>();
    public override void ArFrame_getDisplayGeometryChanged(ArSession session, ArFrame frame, out int outGeometryChanged) {
      throw new NotImplementedException();
    }
    public override void ArFrame_getTimestamp(ArSession session, ArFrame frame, out long outTimestampNs) {
      throw new NotImplementedException();
    }
    public override void ArFrame_getAndroidSensorPose(ArSession session, ArFrame frame, ArPose outPose) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.7.0. Please see function documentation.")]
    public override unsafe void ArFrame_transformDisplayUvCoords(ArSession session, ArFrame frame, int numElements, float* uvsIn,
      float* uvsOut) {
      throw new NotImplementedException();
    }

    public override unsafe void ArFrame_transformCoordinates2d(ArSession session, ArFrame frame, ArCoordinates2dType inputCoordinates,
      int numberOfVertices, float* vertices2d, ArCoordinates2dType outputCoordinates, float* outVertices2d) {
      throw new NotImplementedException();
    }

    public override unsafe void ArFrame_transformCoordinates3d(ArSession session, ArFrame frame, ArCoordinates2dType inputCoordinates,
      int numberOfVertices, float* vertices2d, ArCoordinates3dType outputCoordinates, float* outVertices3d) {
      throw new NotImplementedException();
    }

    public override void ArFrame_hitTest(ArSession session, ArFrame frame, float pixelX, float pixelY, ArHitResultList hitResultList) {
      throw new NotImplementedException();
    }

    public override void ArFrame_hitTestInstantPlacement(ArSession session, ArFrame frame, float pixelX, float pixelY,
      float approximateDistanceMeters, ArHitResultList hitResultList) {
      throw new NotImplementedException();
    }

    public override unsafe void ArFrame_hitTestRay(ArSession session, ArFrame frame, float* rayOrigin3, float* rayDirection3,
      ArHitResultList hitResultList) {
      throw new NotImplementedException();
    }

    public override void ArFrame_getLightEstimate(ArSession session, ArFrame frame, ArLightEstimate outLightEstimate) {
      throw new NotImplementedException();
    }
    public override ArStatus ArFrame_acquirePointCloud(ArSession session, ArFrame frame, out ArPointCloud outPointCloud) {
      throw new NotImplementedException();
    }

    public override ArStatus ArSession_update(ArSession session, ArFrame frame) {
      var status = Get(session).As<Session>().Update(this, Get(frame).As<Frame>());
      return status;
    }

    public override void ArTrackableList_create(ArSession session, out ArTrackableList outTrackableList) {
      ValidateSessionOrThrow(session);
      outTrackableList = CreateList<Trackable, ArTrackableList>();
    }

    public override void ArTrackable_getType(ArSession session, ArTrackable trackable,
      out ArTrackableType outTrackableType) {
      ValidateSessionOrThrow(session);
      outTrackableType = Get(trackable).As<Trackable>().TrackableType;
    }

    public override void ArTrackable_getTrackingState(ArSession session, ArTrackable trackable,
      out ArTrackingState outTrackingState) {
      ValidateSessionOrThrow(session);
      outTrackingState = Get(trackable).As<Trackable>().TrackingState;
    }

    public override ArStatus ArTrackable_acquireNewAnchor(ArSession session, ArTrackable trackable, ArPose pose, out ArAnchor outAnchor) {
      throw new NotImplementedException();
    }

    public override void ArTrackable_getAnchors(ArSession session, ArTrackable trackable, ArAnchorList outAnchorList) {
      ValidateSessionOrThrow(session);
      var list = Get(outAnchorList).As<List<Anchor>>();
      list.Clear();
      list.AddRange(Get(trackable).As<Trackable>().Anchors);
    }

    public override void ArTrackable_release(ArTrackable trackable) => Release<Trackable>(trackable.ToIntPtr());

    public override void ArLightEstimate_acquireEnvironmentalHdrCubemap(ArSession session, ArLightEstimate lightEstimate,
      out ArImageCubemap outTextures6) {
      throw new NotImplementedException();
    }

    public override void ArAnchorList_create(ArSession session, out ArAnchorList outAnchorList) {
      ValidateSessionOrThrow(session);
      outAnchorList = CreateList<Anchor, ArAnchorList>();
    }

    public override void ArAnchorList_getSize(ArSession session, ArAnchorList anchorList, out int outSize) {
      ValidateSessionOrThrow(session);
      outSize = Get(anchorList).As<List<Anchor>>().Count;
    }

    public override void ArAnchorList_acquireItem(ArSession session, ArAnchorList anchorList, int index,
      out ArAnchor outAnchor) {
      ValidateSessionOrThrow(session);
      outAnchor = Get(anchorList).As<List<Anchor>>()[index].Acquire();
    }

    public override void ArAnchorList_destroy(ArAnchorList anchorList) =>
      FreeGChandle<List<Trackable>>(anchorList.ToIntPtr());

    public override void ArAnchor_getPose(ArSession session, ArAnchor anchor, ArPose outPose) {
      ValidateSessionOrThrow(session);
      Get(outPose).As<Pose>().Set(Get(anchor).As<Anchor>().Pose);
    }

    [Obsolete("For anchors resolved using async terrain anchor APIs, the state can be obtained from the callback or future object.")]
    public override void ArAnchor_getTerrainAnchorState(ArSession session, ArAnchor anchor,
      out ArTerrainAnchorState outState) {
      ValidateSessionOrThrow(session);
      outState = Get(anchor).As<Anchor>().TerrainAnchorState;
    }

    public override void ArAnchor_getTrackingState(ArSession session, ArAnchor anchor,
      out ArTrackingState outTrackingState) {
      ValidateSessionOrThrow(session);
      outTrackingState = Get(anchor).As<Anchor>().TrackingState;
    }

    public override void ArAnchor_release(ArAnchor anchor) => Get(anchor).Release<Anchor>();

    [Obsolete("For anchors hosted using ArSession_hostCloudAnchorAsync, the cloud anchor ID can be obtained from the callback or future object. This function will always return the empty string except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public override unsafe void ArAnchor_acquireCloudAnchorId(ArSession session, ArAnchor anchor,
      out sbyte* outCloudAnchorId) {
      ValidateSessionOrThrow(session);
      outCloudAnchorId = Get(anchor).As<Anchor>().CloudAnchorId.ToPointer();
    }

    [Obsolete("For anchors hosted or resolved using async cloud anchor APIs, the state can be obtained from the callback or future object. This function will always return AR_CLOUD_ANCHOR_STATE_NONE except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public override void ArAnchor_getCloudAnchorState(ArSession session, ArAnchor anchor,
      out ArCloudAnchorState outState) {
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

    public override void ArFrame_getUpdatedAnchors(ArSession session, ArFrame frame, ArAnchorList outAnchorList) {
      throw new NotImplementedException();
    }

    public override void ArFrame_getUpdatedTrackables(ArSession session, ArFrame frame, ArTrackableType filterType,
      ArTrackableList outTrackableList) {
      ValidateSessionOrThrow(session);

      var list = GetAs<List<Trackable>>(outTrackableList.ToIntPtr());
      list.Clear();
      list.AddRange(
        Get(frame).As<Frame>().AllTrackables.Where(t => t.TrackableType == filterType));
    }

    public override void ArFrame_getUpdatedTrackData(ArSession session, ArFrame frame, in Guid trackIdUuid16,
      ArTrackDataList outTrackDataList) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public override ArStatus ArFrame_acquireDepthImage(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      throw new NotImplementedException();
    }
    public override ArStatus ArFrame_acquireDepthImage16Bits(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      throw new NotImplementedException();
    }
    public override ArStatus ArFrame_acquireDepthImageMeters(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireRawDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireRawDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public override ArStatus ArFrame_acquireRawDepthImage(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      throw new NotImplementedException();
    }
    public override ArStatus ArFrame_acquireRawDepthImage16Bits(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      throw new NotImplementedException();
    }
    public override ArStatus ArFrame_acquireRawDepthImageMeters(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      throw new NotImplementedException();
    }
    public override ArStatus ArFrame_acquireRawDepthConfidenceImage(ArSession session, ArFrame frame, out ArImage outConfidenceImage) {
      throw new NotImplementedException();
    }
    public override ArStatus ArFrame_acquireSemanticImage(ArSession session, ArFrame frame, out ArImage outSemanticImage) {
      throw new NotImplementedException();
    }

    public override ArStatus ArFrame_acquireSemanticConfidenceImage(ArSession session, ArFrame frame,
      out ArImage outSemanticConfidenceImage) {
      throw new NotImplementedException();
    }

    public override ArStatus ArFrame_getSemanticLabelFraction(ArSession session, ArFrame frame, ArSemanticLabel queryLabel,
      out float outFraction) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArFrame_getHardwareBuffer(ArSession session, ArFrame frame, out void* outHardwareBuffer) {
      throw new NotImplementedException();
    }

    public override void ArFrame_getCameraTextureName(ArSession session, ArFrame frame, out uint outTextureId) {
      base.ArFrame_getCameraTextureName(session, frame, out outTextureId);
    }

    public override void ArSession_getAllTrackables(ArSession session, ArTrackableType filterType,
      ArTrackableList outTrackableList) {
      var list = GetAs<List<Trackable>>(outTrackableList.ToIntPtr());
      list.Clear();
      list.AddRange(Get(session).As<Session>().Trackables.Where(t => t.TrackableType == filterType));
    }

    public override ArStatus ArSession_estimateFeatureMapQualityForHosting(ArSession session, ArPose pose,
      out ArFeatureMapQuality outFeatureMapQuality) {
      throw new NotImplementedException();
    }

    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public override ArStatus ArSession_hostAndAcquireNewCloudAnchor(ArSession session, ArAnchor anchor, out ArAnchor outCloudAnchor) {
      throw new NotImplementedException();
    }

    [Obsolete("Use @c ::ArSession_resolveCloudAnchorAsync instead.")]
    public override unsafe ArStatus ArSession_resolveAndAcquireNewCloudAnchor(ArSession session, sbyte* cloudAnchorId,
      out ArAnchor outCloudAnchor) {
      throw new NotImplementedException();
    }

    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public override ArStatus ArSession_hostAndAcquireNewCloudAnchorWithTtl(ArSession session, ArAnchor anchor, int ttlDays,
      out ArAnchor outCloudAnchor) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArSession_hostCloudAnchorAsync(ArSession session, ArAnchor anchor, int ttlDays, void* context,
      ArHostCloudAnchorCallback callback, out ArHostCloudAnchorFuture outFuture) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArSession_resolveCloudAnchorAsync(ArSession session, sbyte* cloudAnchorId, void* context,
      ArResolveCloudAnchorCallback callback, out ArResolveCloudAnchorFuture outFuture) {
      throw new NotImplementedException();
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

    public override void ArPlane_isPoseInExtents(ArSession session, ArPlane plane, ArPose pose, out int outPoseInExtents) {
      throw new NotImplementedException();
    }
    public override void ArPlane_isPoseInPolygon(ArSession session, ArPlane plane, ArPose pose, out int outPoseInPolygon) {
      throw new NotImplementedException();
    }
    public override void ArPoint_getPose(ArSession session, ArPoint point, ArPose outPose) {
      throw new NotImplementedException();
    }
    public override void ArPoint_getOrientationMode(ArSession session, ArPoint point, out ArPointOrientationMode outOrientationMode) {
      throw new NotImplementedException();
    }
    public override void ArInstantPlacementPoint_getPose(ArSession session, ArInstantPlacementPoint instantPlacementPoint, ArPose outPose) {
      throw new NotImplementedException();
    }

    public override void ArInstantPlacementPoint_getTrackingMethod(ArSession session, ArInstantPlacementPoint instantPlacementPoint,
      out ArInstantPlacementPointTrackingMethod outTrackingMethod) {
      throw new NotImplementedException();
    }

    public override void ArAugmentedImage_getCenterPose(ArSession session, ArAugmentedImage augmentedImage, ArPose outPose) {
      throw new NotImplementedException();
    }
    public override void ArAugmentedImage_getExtentX(ArSession session, ArAugmentedImage augmentedImage, out float outExtentX) {
      throw new NotImplementedException();
    }
    public override void ArAugmentedImage_getExtentZ(ArSession session, ArAugmentedImage augmentedImage, out float outExtentZ) {
      throw new NotImplementedException();
    }
    public override void ArAugmentedImage_getIndex(ArSession session, ArAugmentedImage augmentedImage, out int outIndex) {
      throw new NotImplementedException();
    }

    public override unsafe void ArAugmentedImage_acquireName(ArSession session, ArAugmentedImage augmentedImage,
      out sbyte* outAugmentedImageName) {
      throw new NotImplementedException();
    }

    public override void ArAugmentedImage_getTrackingMethod(ArSession session, ArAugmentedImage image,
      out ArAugmentedImageTrackingMethod outTrackingMethod) {
      throw new NotImplementedException();
    }

    public override unsafe void ArAugmentedFace_getMeshVertices(ArSession session, ArAugmentedFace face, out float* outVertices,
      out int outNumberOfVertices) {
      throw new NotImplementedException();
    }

    public override unsafe void ArAugmentedFace_getMeshNormals(ArSession session, ArAugmentedFace face, out float* outNormals,
      out int outNumberOfNormals) {
      throw new NotImplementedException();
    }

    public override unsafe void ArAugmentedFace_getMeshTextureCoordinates(ArSession session, ArAugmentedFace face,
      out float* outTextureCoordinates, out int outNumberOfTextureCoordinates) {
      throw new NotImplementedException();
    }

    public override unsafe void ArAugmentedFace_getMeshTriangleIndices(ArSession session, ArAugmentedFace face,
      out ushort* outTriangleIndices, out int outNumberOfTriangles) {
      throw new NotImplementedException();
    }

    public override void ArAugmentedFace_getRegionPose(ArSession session, ArAugmentedFace face, ArAugmentedFaceRegionType regionType,
      ArPose outPose) {
      throw new NotImplementedException();
    }

    public override void ArAugmentedFace_getCenterPose(ArSession session, ArAugmentedFace face, ArPose outPose) {
      throw new NotImplementedException();
    }
    public override void ArAugmentedImageDatabase_create(ArSession session, out ArAugmentedImageDatabase outAugmentedImageDatabase) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArAugmentedImageDatabase_deserialize(ArSession session, byte* databaseRawBytes,
      long databaseRawBytesSize, out ArAugmentedImageDatabase outAugmentedImageDatabase) {
      throw new NotImplementedException();
    }

    public override unsafe void ArAugmentedImageDatabase_serialize(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase,
      out byte* outImageDatabaseRawBytes, out long outImageDatabaseRawBytesSize) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArAugmentedImageDatabase_addImage(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase,
      sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels,
      int imageStrideInPixels, out int outIndex) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArAugmentedImageDatabase_addImageWithPhysicalSize(ArSession session,
      ArAugmentedImageDatabase augmentedImageDatabase, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels,
      int imageHeightInPixels, int imageStrideInPixels, float imageWidthInMeters, out int outIndex) {
      throw new NotImplementedException();
    }

    public override void ArAugmentedImageDatabase_getNumImages(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase,
      out int outNumberOfImages) {
      throw new NotImplementedException();
    }

    public override void ArAugmentedImageDatabase_destroy(ArAugmentedImageDatabase augmentedImageDatabase) {
      throw new NotImplementedException();
    }
    public override void ArHitResultList_create(ArSession session, out ArHitResultList outHitResultList) {
      throw new NotImplementedException();
    }
    public override void ArHitResultList_destroy(ArHitResultList hitResultList) {
      throw new NotImplementedException();
    }
    public override void ArHitResultList_getSize(ArSession session, ArHitResultList hitResultList, out int outSize) {
      throw new NotImplementedException();
    }
    public override void ArHitResultList_getItem(ArSession session, ArHitResultList hitResultList, int index, ArHitResult outHitResult) {
      throw new NotImplementedException();
    }
    public override void ArHitResult_create(ArSession session, out ArHitResult outHitResult) {
      throw new NotImplementedException();
    }
    public override void ArHitResult_destroy(ArHitResult hitResult) {
      throw new NotImplementedException();
    }
    public override void ArHitResult_getDistance(ArSession session, ArHitResult hitResult, out float outDistance) {
      throw new NotImplementedException();
    }
    public override void ArHitResult_getHitPose(ArSession session, ArHitResult hitResult, ArPose outPose) {
      throw new NotImplementedException();
    }
    public override void ArHitResult_acquireTrackable(ArSession session, ArHitResult hitResult, out ArTrackable outTrackable) {
      throw new NotImplementedException();
    }
    public override ArStatus ArHitResult_acquireNewAnchor(ArSession session, ArHitResult hitResult, out ArAnchor outAnchor) {
      throw new NotImplementedException();
    }
    public override unsafe void ArString_release(sbyte* str) {
      throw new NotImplementedException();
    }
    public override unsafe void ArByteArray_release(byte* byteArray) {
      throw new NotImplementedException();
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
      outPose = new Pose(poseRaw);
    }

    public override void ArPose_destroy(ArPose pose) => Get(pose).Destroy<Pose>();

    public override unsafe void ArPose_getPoseRaw(ArSession session, ArPose pose, float* outPoseRaw7) {
      ValidateSessionOrThrow(session);
      ((Pose)pose).GetPoseRaw(outPoseRaw7);
    }

    public override unsafe void ArPose_getMatrix(ArSession session, ArPose pose, float* outMatrixColMajor4x4) {
      throw new NotImplementedException();
    }

    public override void ArFrame_acquireCamera(ArSession session, ArFrame frame, out ArCamera outCamera) {
      ValidateSessionOrThrow(session);
      outCamera = ((Frame) frame).Camera.Acquire();
    }

    public override ArStatus ArFrame_acquireImageMetadata(ArSession session, ArFrame frame, out ArImageMetadata outMetadata) {
      throw new NotImplementedException();
    }
    public override ArStatus ArFrame_acquireCameraImage(ArSession session, ArFrame frame, out ArImage outImage) {
      throw new NotImplementedException();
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

    public override void ArCamera_getImageIntrinsics(ArSession session, ArCamera camera,
      ArCameraIntrinsics outCameraIntrinsics) {
      ValidateSessionOrThrow(session);
      Get(outCameraIntrinsics).As<CameraIntrinsics>().Set(Get(camera).As<Camera>().CameraIntrinsics);
    }

    public override void ArCamera_getPose(ArSession session, ArCamera camera, ArPose outPose) {
      ValidateSessionOrThrow(session);
      Get(outPose).As<Pose>().Set(Get(camera).As<Camera>().Pose);
    }

    public override void ArCamera_getTextureIntrinsics(ArSession session, ArCamera camera,
      ArCameraIntrinsics outCameraIntrinsics) {
      ValidateSessionOrThrow(session);
      Get(outCameraIntrinsics).As<CameraIntrinsics>().Set(Get(camera).As<Camera>().TextureIntrinsics);
    }

    public override void ArCamera_getTrackingFailureReason(ArSession session, ArCamera camera,
      out ArTrackingFailureReason outTrackingFailureReason) {
      ValidateSessionOrThrow(session);
      outTrackingFailureReason = Get(camera).As<Camera>().TrackingFailureReason;
    }

    public override void ArCamera_getTrackingState(ArSession session, ArCamera camera,
      out ArTrackingState outTrackingState) {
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
      outCameraIntrinsics = new CameraIntrinsics();
    }

    public override void ArCameraIntrinsics_destroy(ArCameraIntrinsics cameraIntrinsics) =>
      Get(cameraIntrinsics).Destroy<CameraIntrinsics>();

    public override void ArTrackData_getFrameTimestamp(ArSession session, ArTrackData trackData, out long outTimestampNs) {
      throw new NotImplementedException();
    }
    public override unsafe void ArTrackData_getData(ArSession session, ArTrackData trackData, out byte* outData, out int outSize) {
      throw new NotImplementedException();
    }
    public override void ArTrackData_release(ArTrackData trackData) {
      throw new NotImplementedException();
    }
    public override void ArTrackDataList_create(ArSession session, out ArTrackDataList outTrackDataList) {
      throw new NotImplementedException();
    }
    public override void ArTrackDataList_destroy(ArTrackDataList trackDataList) {
      throw new NotImplementedException();
    }
    public override void ArTrackDataList_getSize(ArSession session, ArTrackDataList trackDataList, out int outSize) {
      throw new NotImplementedException();
    }

    public override void ArTrackDataList_acquireItem(ArSession session, ArTrackDataList trackDataList, int index,
      out ArTrackData outTrackData) {
      throw new NotImplementedException();
    }

    public override void ArMesh_release(ArMesh mesh) {
      throw new NotImplementedException();
    }
    public override void ArMesh_getVertexListSize(ArSession session, ArMesh mesh, out int outNumVertices) {
      throw new NotImplementedException();
    }
    public override unsafe void ArMesh_getVertexList(ArSession session, ArMesh mesh, out float* outVertexPositionsXyz) {
      throw new NotImplementedException();
    }
    public override void ArMesh_getIndexListSize(ArSession session, ArMesh mesh, out int outNumIndices) {
      throw new NotImplementedException();
    }
    public override unsafe void ArMesh_getIndexList(ArSession session, ArMesh mesh, out uint* outIndices) {
      throw new NotImplementedException();
    }
    public override void ArPointCloud_getNumberOfPoints(ArSession session, ArPointCloud pointCloud, out int outNumberOfPoints) {
      throw new NotImplementedException();
    }
    public override unsafe void ArPointCloud_getData(ArSession session, ArPointCloud pointCloud, out float* outPointCloudData) {
      throw new NotImplementedException();
    }
    public override unsafe void ArPointCloud_getPointIds(ArSession session, ArPointCloud pointCloud, out int* outPointIds) {
      throw new NotImplementedException();
    }
    public override void ArPointCloud_getTimestamp(ArSession session, ArPointCloud pointCloud, out long outTimestampNs) {
      throw new NotImplementedException();
    }
    public override void ArPointCloud_release(ArPointCloud pointCloud) {
      throw new NotImplementedException();
    }
    public override void ArImageMetadata_release(ArImageMetadata metadata) {
      throw new NotImplementedException();
    }

    public override unsafe void ArImageMetadata_getAllKeys(ArSession session, ArImageMetadata imageMetadata, out int outNumberOfTags,
      out uint* outTags) {
      throw new NotImplementedException();
    }

    public override ArStatus ArImageMetadata_getConstEntry(ArSession session, ArImageMetadata imageMetadata, uint tag,
      out ArImageMetadata_const_entry outMetadataEntry) {
      throw new NotImplementedException();
    }

    public override void ArImage_getWidth(ArSession session, ArImage image, out int outWidth) {
      throw new NotImplementedException();
    }
    public override void ArImage_getHeight(ArSession session, ArImage image, out int outHeight) {
      throw new NotImplementedException();
    }
    public override void ArImage_getTimestamp(ArSession session, ArImage image, out long outTimestampNs) {
      throw new NotImplementedException();
    }
    public override void ArImage_getFormat(ArSession session, ArImage image, out ArImageFormat outFormat) {
      throw new NotImplementedException();
    }
    public override void ArImage_getNumberOfPlanes(ArSession session, ArImage image, out int outNumPlanes) {
      throw new NotImplementedException();
    }
    public override void ArImage_getPlanePixelStride(ArSession session, ArImage image, int planeIndex, out int outPixelStride) {
      throw new NotImplementedException();
    }
    public override void ArImage_getPlaneRowStride(ArSession session, ArImage image, int planeIndex, out int outRowStride) {
      throw new NotImplementedException();
    }

    public override unsafe void ArImage_getPlaneData(ArSession session, ArImage image, int planeIndex, out byte* outData,
      out int outDataLength) {
      throw new NotImplementedException();
    }

    public override void ArImage_release(ArImage image) {
      throw new NotImplementedException();
    }
    public override void ArLightEstimate_create(ArSession session, out ArLightEstimate outLightEstimate) {
      throw new NotImplementedException();
    }
    public override void ArLightEstimate_destroy(ArLightEstimate lightEstimate) {
      throw new NotImplementedException();
    }

    public override void ArLightEstimate_getState(ArSession session, ArLightEstimate lightEstimate,
      out ArLightEstimateState outLightEstimateState) {
      throw new NotImplementedException();
    }

    public override void ArLightEstimate_getPixelIntensity(ArSession session, ArLightEstimate lightEstimate, out float outPixelIntensity) {
      throw new NotImplementedException();
    }

    public override unsafe void ArLightEstimate_getColorCorrection(ArSession session, ArLightEstimate lightEstimate,
      float* outColorCorrection4) {
      throw new NotImplementedException();
    }

    public override void ArLightEstimate_getTimestamp(ArSession session, ArLightEstimate lightEstimate, out long outTimestampNs) {
      throw new NotImplementedException();
    }

    public override unsafe void ArLightEstimate_getEnvironmentalHdrMainLightDirection(ArSession session, ArLightEstimate lightEstimate,
      float* outDirection3) {
      throw new NotImplementedException();
    }

    public override unsafe void ArLightEstimate_getEnvironmentalHdrMainLightIntensity(ArSession session, ArLightEstimate lightEstimate,
      float* outIntensity3) {
      throw new NotImplementedException();
    }

    public override unsafe void ArLightEstimate_getEnvironmentalHdrAmbientSphericalHarmonics(ArSession session,
      ArLightEstimate lightEstimate, float* outCoefficients27) {
      throw new NotImplementedException();
    }

    public override void ArCameraIntrinsics_getFocalLength(ArSession session, ArCameraIntrinsics intrinsics,
      out float outFx,
      out float outFy) {
      ValidateSessionOrThrow(session);
      var focalLength = Get(intrinsics).As<CameraIntrinsics>().FocalLength;
      (outFx, outFy) = (focalLength.x, focalLength.y);
    }

    public override void ArCameraIntrinsics_getImageDimensions(ArSession session, ArCameraIntrinsics intrinsics,
      out int outWidth,
      out int outHeight) {
      ValidateSessionOrThrow(session);
      var dimensions = Get(intrinsics).As<CameraIntrinsics>().ImageDimensions;
      (outWidth, outHeight) = (dimensions.x, dimensions.y);
    }

    public override void ArCameraIntrinsics_getPrincipalPoint(ArSession session, ArCameraIntrinsics intrinsics,
      out float outCx,
      out float outCy) {
      ValidateSessionOrThrow(session);
      var point = Get(intrinsics).As<CameraIntrinsics>().PrinicpalPoint;
      (outCx, outCy) = (point.x, point.y);
    }

    public override void ArSession_getRecordingStatus(ArSession session, out ArRecordingStatus outRecordingStatus) {
      throw new NotImplementedException();
    }

    public override void ArSession_isDepthModeSupported(ArSession session, ArDepthMode depthMode,
      out int outIsSupported) =>
      outIsSupported = Get(session).As<Session>().IsDepthModeSupported(depthMode) ? 1 : 0;

    public override void ArSession_isGeospatialModeSupported(ArSession session, ArGeospatialMode geospatialMode,
      out int outIsSupported) =>
      outIsSupported = Get(session).As<Session>().IsGeospatialModeSupported(geospatialMode) ? 1 : 0;

    public override unsafe ArStatus ArSession_checkVpsAvailabilityAsync(ArSession session, double latitudeDegrees, double longitudeDegrees,
      void* context, ArVpsAvailabilityCallback callback, out ArVpsAvailabilityFuture outFuture) {
      throw new NotImplementedException();
    }

    public override void ArFuture_getState(ArSession session, ArFuture future, out ArFutureState outState) {
      ValidateSessionOrThrow(session);
      outState = Get(future).As<Future>().State;
    }

    public override void ArFuture_cancel(ArSession session, ArFuture future, out int outWasCancelled) {
      throw new NotImplementedException();
    }

    public override void ArSession_isImageStabilizationModeSupported(ArSession session,
      ArImageStabilizationMode imageStabilizationMode,
      out int outIsSupported) =>
      outIsSupported = Get(session).As<Session>().IsImageStabilizationModeSupported(imageStabilizationMode) ? 1 : 0;

    public override void ArSession_isSemanticModeSupported(ArSession session, ArSemanticMode semanticMode,
      out int outIsSupported) =>
      outIsSupported = Get(session).As<Session>().IsSemanticModeSupported(semanticMode) ? 1 : 0;

    public override void ArSession_setDisplayGeometry(ArSession session, ASurfaceRotation rotation, int width,
      int height) =>
      Get(session).As<Session>().DisplayGeometry = new() {
        Rotation = rotation,
        Width = width,
        Height = height,
      };

    public override void ArSession_setCameraTextureName(ArSession session, uint textureId) =>
      Get(session).As<Session>().TextureNames = new[] {textureId};

    public override unsafe void ArSession_setCameraTextureNames(ArSession session, int numberOfTextures,
      uint* textureIds) {
      var names = new uint[numberOfTextures];
      for (var i = 0; i < numberOfTextures; i++) {
        names[i] = textureIds[i];
      }

      Get(session).As<Session>().TextureNames = names;
    }

    [Obsolete("Deprecated in release 1.11.0. Please see function documentation.")]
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

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public override unsafe ArStatus ArSession_setPlaybackDataset(ArSession session, sbyte* mp4DatasetFilePath) {
      throw new NotImplementedException();
    }
    public override unsafe ArStatus ArSession_setPlaybackDatasetUri(ArSession session, sbyte* mp4DatasetUri) {
      throw new NotImplementedException();
    }
    public override void ArSession_getPlaybackStatus(ArSession session, out ArPlaybackStatus outPlaybackStatus) {
      throw new NotImplementedException();
    }
    public override ArStatus ArSession_startRecording(ArSession session, ArRecordingConfig recordingConfig) {
      throw new NotImplementedException();
    }
    public override ArStatus ArSession_stopRecording(ArSession session) {
      throw new NotImplementedException();
    }

    public override void ArEarth_getEarthState(ArSession session, ArEarth earth, out ArEarthState outState) {
      ValidateSessionOrThrow(session);
      outState = Get(earth).As<Earth>().EarthState;
    }

    public override void ArEarth_getCameraGeospatialPose(ArSession session, ArEarth earth,
      ArGeospatialPose outCameraGeospatialPose) {
      ValidateSessionOrThrow(session);
      Get(outCameraGeospatialPose).As<GeospatialPose>().Set(Get(earth).As<Earth>().CameraGeospatialPose);
    }

    public override ArStatus ArEarth_getGeospatialPose(ArSession session, ArEarth earth, ArPose pose, ArGeospatialPose outGeospatialPose) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArEarth_getPose(ArSession session, ArEarth earth, double latitude, double longitude, double altitude,
      float* eusQuaternion4, ArPose outPose) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArEarth_acquireNewAnchor(ArSession session, ArEarth earth, double latitude, double longitude,
      double altitude, float* eusQuaternion4, out ArAnchor outAnchor) {
      throw new NotImplementedException();
    }

    [Obsolete("Use ArEarth_resolveAnchorOnTerrainAsync instead.")]
    public override unsafe ArStatus ArEarth_resolveAndAcquireNewAnchorOnTerrain(ArSession session, ArEarth earth, double latitude,
      double longitude, double altitudeAboveTerrain, float* eusQuaternion4, out ArAnchor outAnchor) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArEarth_resolveAnchorOnTerrainAsync(ArSession session, ArEarth earth, double latitude, double longitude,
      double altitudeAboveTerrain, in float eusQuaternion4, void* context, ArResolveAnchorOnTerrainCallback callback,
      out ArResolveAnchorOnTerrainFuture outFuture) {
      throw new NotImplementedException();
    }

    public override unsafe ArStatus ArEarth_resolveAnchorOnRooftopAsync(ArSession session, ArEarth earth, double latitude, double longitude,
      double altitudeAboveRooftop, float* eusQuaternion4, void* context, ArResolveAnchorOnRooftopCallback callback,
      out ArResolveAnchorOnRooftopFuture outFuture) {
      throw new NotImplementedException();
    }

    public override void ArResolveAnchorOnTerrainFuture_acquireResultAnchor(ArSession session, ArResolveAnchorOnTerrainFuture future,
      out ArAnchor outAnchor) {
      throw new NotImplementedException();
    }

    public override void ArResolveAnchorOnTerrainFuture_getResultTerrainAnchorState(ArSession session,
      ArResolveAnchorOnTerrainFuture future, out ArTerrainAnchorState outTerrainAnchorState) {
      throw new NotImplementedException();
    }

    public override void ArResolveAnchorOnRooftopFuture_acquireResultAnchor(ArSession session, ArResolveAnchorOnRooftopFuture future,
      out ArAnchor outAnchor) {
      throw new NotImplementedException();
    }

    public override void ArResolveAnchorOnRooftopFuture_getResultRooftopAnchorState(ArSession session,
      ArResolveAnchorOnRooftopFuture future, out ArRooftopAnchorState outRooftopAnchorState) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.37. Use ArFuture_getState instead.")]
    public override void ArVpsAvailabilityFuture_getState(ArSession session, ArVpsAvailabilityFuture future, out ArFutureState outState) {
      throw new NotImplementedException();
    }

    public override void ArVpsAvailabilityFuture_getResult(ArSession session, ArVpsAvailabilityFuture future,
      out ArVpsAvailability outResultAvailability) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.37. Use ArFuture_cancel instead.")]
    public override void ArVpsAvailabilityFuture_cancel(ArSession session, ArVpsAvailabilityFuture future, out int outWasCancelled) {
      throw new NotImplementedException();
    }

    [Obsolete("Deprecated in release 1.37. Use ArFuture_release instead.")]
    public override void ArVpsAvailabilityFuture_release(ArVpsAvailabilityFuture future) {
      throw new NotImplementedException();
    }

    public override void ArGeospatialPose_create(ArSession session, out ArGeospatialPose outPose) {
      ValidateSessionOrThrow(session);
      outPose = new GeospatialPose();
    }

    public override void ArGeospatialPose_destroy(ArGeospatialPose pose) => Get(pose).Destroy<GeospatialPose>();

    public override void ArGeospatialPose_getLatitudeLongitude(ArSession session, ArGeospatialPose geospatialPose,
      out double outLatitudeDegrees, out double outLongitudeDegrees) {
      ValidateSessionOrThrow(session);
      var pose = Get(geospatialPose).As<GeospatialPose>();
      outLatitudeDegrees = pose.Latitude;
      outLongitudeDegrees = pose.Longitude;
    }

    public override void ArGeospatialPose_getHorizontalAccuracy(ArSession session, ArGeospatialPose geospatialPose,
      out double outHorizontalAccuracyMeters) {
      ValidateSessionOrThrow(session);
      outHorizontalAccuracyMeters = Get(geospatialPose).As<GeospatialPose>().HorizontalAccuracy;
    }

    public override void ArGeospatialPose_getAltitude(ArSession session, ArGeospatialPose geospatialPose,
      out double outAltitudeMeters) {
      ValidateSessionOrThrow(session);
      outAltitudeMeters = Get(geospatialPose).As<GeospatialPose>().Altitude;
    }

    public override void ArGeospatialPose_getVerticalAccuracy(ArSession session, ArGeospatialPose geospatialPose,
      out double outVerticalAccuracyMeters) {
      ValidateSessionOrThrow(session);
      outVerticalAccuracyMeters = Get(geospatialPose).As<GeospatialPose>().VerticalAccuracy;
    }

    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getEastUpSouthQuaternion instead.")]
    public override void ArGeospatialPose_getHeading(ArSession session, ArGeospatialPose geospatialPose,
      out double outHeadingDegrees) {
      ValidateSessionOrThrow(session);
      outHeadingDegrees = Get(geospatialPose).As<GeospatialPose>().Heading;
    }

    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getOrientationYawAccuracy instead.")]
    public override void ArGeospatialPose_getHeadingAccuracy(ArSession session, ArGeospatialPose geospatialPose,
      out double outHeadingAccuracyDegrees) {
      ValidateSessionOrThrow(session);
      outHeadingAccuracyDegrees = Get(geospatialPose).As<GeospatialPose>().HeadingAccuracy;
    }

    public override unsafe void ArGeospatialPose_getEastUpSouthQuaternion(ArSession session,
      ArGeospatialPose geospatialPose, float* outQuaternion4) {
      ValidateSessionOrThrow(session);
      var quat = Get(geospatialPose).As<GeospatialPose>().EastUpSouthQuaternion;
      outQuaternion4[0] = quat.x;
      outQuaternion4[1] = quat.y;
      outQuaternion4[2] = quat.z;
      outQuaternion4[3] = quat.w;
    }

    public override void ArGeospatialPose_getOrientationYawAccuracy(ArSession session, ArGeospatialPose geospatialPose,
      out double outOrientationYawAccuracyDegrees) {
      ValidateSessionOrThrow(session);
      outOrientationYawAccuracyDegrees = Get(geospatialPose).As<GeospatialPose>().OrientationYawAccuracy;
    }

    public override void ArStreetscapeGeometry_getMeshPose(ArSession session, ArStreetscapeGeometry streetscapeGeometry, ArPose outPose) {
      throw new NotImplementedException();
    }

    public override void ArStreetscapeGeometry_getType(ArSession session, ArStreetscapeGeometry streetscapeGeometry,
      out ArStreetscapeGeometryType outType) {
      throw new NotImplementedException();
    }

    public override void ArStreetscapeGeometry_getQuality(ArSession session, ArStreetscapeGeometry streetscapeGeometry,
      out ArStreetscapeGeometryQuality outQuality) {
      throw new NotImplementedException();
    }

    public override void ArStreetscapeGeometry_acquireMesh(ArSession session, ArStreetscapeGeometry streetscapeGeometry,
      out ArMesh outMesh) {
      throw new NotImplementedException();
    }
  }
}
