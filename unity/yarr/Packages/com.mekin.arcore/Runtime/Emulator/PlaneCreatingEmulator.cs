using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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
      _nextPlaneDetectedFrame = Time.frameCount + Random.Range(100, 200);
    }

    public override void Update() {
      if (Interop.PInvoke.Emulator is MyEmulator emulator) {
        if (emulator.PlaneCount < MaxPlaneCount && Time.frameCount >= _nextPlaneDetectedFrame) {
          emulator.CreateRandomPlane(MinVertexCount, MaxVertexCount);
          _nextPlaneDetectedFrame = Time.frameCount + Random.Range(100, 200);
        }
      }
    }

    protected class MyEmulator : SupportedEmulator {
      Config _config;
      List<Trackable> _trackables = new();
      List<Anchor> _anchors = new();
      Camera _camera = new();

      public int PlaneCount => _trackables.OfType<Plane>().Count();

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

      static void Release<T>(IntPtr ptr) where T : ReferenceCounted {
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

      void ValidateSessionOrThrow(ArSession session) {
        if (GetAs<MyEmulator>(session.ToIntPtr()) != this) {
          throw new InvalidOperationException($"Invalid session {session.ToIntPtr()}");
        }
      }

      class ValueType {

      }

      class ReferenceCounted {
        int _referenceCount = 1;

        GCHandle _gcHandle;

        public ReferenceCounted() {
          _gcHandle = GCHandle.Alloc(this);
        }

        public IntPtr ToIntPtr() => GCHandle.ToIntPtr(_gcHandle);
        public void AddReference() => _referenceCount++;
        public void RemoveReference() => _referenceCount--;

        public virtual void Release() {
          RemoveReference();
        }
      }

      class Session : ValueType {
        public static ArSession Create() => ArSession.FromIntPtr(Create<Session>());

        public readonly List<Trackable> Trackables = new();
        public readonly List<Anchor> Anchors = new();
        public Config Config;

        public void Update() {
          // todo
        }
      }

      class Config : ValueType {
        public static void Destroy(ArConfig config) => Destroy<Config>(config.ToIntPtr());

        public ArPlaneFindingMode PlaneFindingMode;
      }

      abstract class Trackable : ReferenceCounted {
        public ArTrackable Acquire() {
          AddReference();
          return ArTrackable.FromIntPtr(ToIntPtr());
        }

        public abstract ArTrackableType TrackableType { get; }
      }

      class Plane : Trackable {
        public ArPlaneType PlaneType;

        public bool WasUpdated = true;

        public UnityEngine.Pose Pose = UnityEngine.Pose.identity;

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

      public void CreateRandomPlane(int minVertexCount, int maxVertexCount) {
        if (_config == null || _config.PlaneFindingMode == ArPlaneFindingMode.Disabled) return;

        var plane = new Plane {
          Pose = new() {
            position = Random.insideUnitSphere * 10,
            rotation = Random.rotationUniform,
          },
        };

        switch (_config.PlaneFindingMode) {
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

        _trackables.Add(plane);
      }

      class Anchor : ReferenceCounted {
        public ArAnchor Acquire() {
          AddReference();
          return ArAnchor.FromIntPtr(ToIntPtr());
        }
      }

      class Camera : ReferenceCounted {
        public UnityEngine.Pose Pose {
          get {
            if (UnityCamera) {
              var t = UnityCamera.transform;
              return new() {
                position = t.localPosition,
                rotation = t.localRotation,
              };
            } else {
              return UnityEngine.Pose.identity;
            }
          }
        }

        public UnityEngine.Camera UnityCamera;
        public ArCamera Acquire() {
          AddReference();
          return ArCamera.FromIntPtr(ToIntPtr());
        }
      }

      class Frame : ValueType {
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

      class Pose {
        public Quat Rotation = Quat.Identity;
        public Vec3 Position;
      }

      public override ArStatus ArSession_configure(ArSession session, ArConfig config) {
        ValidateSessionOrThrow(session);

        // todo(tim): GetAs<Session>(session.ToIntPtr()).Config = GetAs<Config>(config.ToIntPtr());
        _config = GetAs<Config>(config.ToIntPtr());
        return ArStatus.Success;
      }

      public override void ArConfig_create(ArSession session, out ArConfig outConfig) {
        ValidateSessionOrThrow(session);
        outConfig = ArConfig.FromIntPtr(Create<Config>());
      }

      public override void ArConfig_destroy(ArConfig config) {
        Destroy<Config>(config.ToIntPtr());
      }

      public override void ArConfig_setPlaneFindingMode(ArSession session, ArConfig config, ArPlaneFindingMode planeFindingMode) {
        ValidateSessionOrThrow(session);
        GetAs<Config>(config.ToIntPtr()).PlaneFindingMode = planeFindingMode;
      }

      public override void ArConfig_getPlaneFindingMode(ArSession session, ArConfig config, out ArPlaneFindingMode planeFindingMode) {
        ValidateSessionOrThrow(session);
        planeFindingMode = GetAs<Config>(config.ToIntPtr()).PlaneFindingMode;
      }

      public override void ArFrame_create(ArSession session, out ArFrame outFrame) {
        ValidateSessionOrThrow(session);
        outFrame = ArFrame.FromIntPtr(Create<Frame>());
      }

      public override void ArFrame_destroy(ArFrame frame) {
        Destroy<Frame>(frame.ToIntPtr());
      }

      public override ArStatus ArSession_update(ArSession session, ArFrame frame) {
        ValidateSessionOrThrow(session);
        var frameObj = GetAs<Frame>(frame.ToIntPtr());
        frameObj.Trackables = _trackables.Cast<Trackable>().ToArray();
        frameObj.Anchors = _anchors.ToArray();
        frameObj.Camera = _camera;

        return ArStatus.Success;
      }

      public override void ArTrackableList_create(ArSession session, out ArTrackableList outTrackableList) {
        ValidateSessionOrThrow(session);
        outTrackableList = ArTrackableList.FromIntPtr(Create<List<Trackable>>());
      }

      public override void ArTrackable_release(ArTrackable trackable) => Release<Trackable>(trackable.ToIntPtr());

      public override void ArTrackableList_destroy(ArTrackableList trackableList) =>
        FreeGChandle<List<Trackable>>(trackableList.ToIntPtr());

      public override void ArTrackableList_getSize(ArSession session, ArTrackableList trackableList, out int outSize) {
        ValidateSessionOrThrow(session);
        outSize = GetAs<List<Trackable>>(trackableList.ToIntPtr()).Count;
      }

      public override void ArTrackableList_acquireItem(ArSession session, ArTrackableList trackableList, int index,
        out ArTrackable outTrackable) {
        ValidateSessionOrThrow(session);
        outTrackable = GetAs<List<Trackable>>(trackableList.ToIntPtr())[index].Acquire();
      }

      public override void ArFrame_getUpdatedTrackables(ArSession session, ArFrame frame, ArTrackableType filterType,
        ArTrackableList outTrackableList) {
        ValidateSessionOrThrow(session);

        var list = GetAs<List<Trackable>>(outTrackableList.ToIntPtr());
        list.Clear();
        list.AddRange(
          GetAs<Frame>(frame.ToIntPtr()).Trackables.Where(t => t.TrackableType == filterType));
      }

      public override void ArSession_getAllTrackables(ArSession session, ArTrackableType filterType, ArTrackableList outTrackableList) {
        ValidateSessionOrThrow(session);

        var list = GetAs<List<Trackable>>(outTrackableList.ToIntPtr());
        list.Clear();
        list.AddRange( _trackables.Where(t => t.TrackableType == filterType));
      }

      public override void ArPlane_getCenterPose(ArSession session, ArPlane plane, ArPose outPose) {
        ValidateSessionOrThrow(session);
        var planeObj = GetAs<Plane>(plane.ToIntPtr());
        var poseObj = GetAs<Pose>(outPose.ToIntPtr());
        poseObj.Position = planeObj.Pose.position;
        poseObj.Rotation = planeObj.Pose.rotation;
      }

      public override void ArPlane_getExtentX(ArSession session, ArPlane plane, out float outExtentX) {
        ValidateSessionOrThrow(session);
        outExtentX = GetAs<Plane>(plane.ToIntPtr()).ExtentsX;
      }

      public override void ArPlane_getExtentZ(ArSession session, ArPlane plane, out float outExtentZ) {
        ValidateSessionOrThrow(session);
        outExtentZ = GetAs<Plane>(plane.ToIntPtr()).ExtentsZ;
      }

      public override void ArPlane_getPolygonSize(ArSession session, ArPlane plane, out int outPolygonSize) {
        ValidateSessionOrThrow(session);
        outPolygonSize = GetAs<Plane>(plane.ToIntPtr()).Polygon.Count * 2;
      }

      public override unsafe void ArPlane_getPolygon(ArSession session, ArPlane plane, float* outPolygonXz) {
        ValidateSessionOrThrow(session);
        var index = 0;
        foreach (var vertex in GetAs<Plane>(plane.ToIntPtr()).Polygon) {
          outPolygonXz[index++] = vertex.x;
          outPolygonXz[index++] = -vertex.y;
        }
      }

      public override void ArPlane_getType(ArSession session, ArPlane plane, out ArPlaneType outPlaneType) {
        ValidateSessionOrThrow(session);
        outPlaneType = GetAs<Plane>(plane.ToIntPtr()).PlaneType;
      }

      public override unsafe void ArPose_create(ArSession session, float* poseRaw, out ArPose outPose) {
        ValidateSessionOrThrow(session);
        var pose = new Pose();
        pose.Rotation = new() {
          x = poseRaw[0],
          y = poseRaw[1],
          z = poseRaw[2],
          w = poseRaw[3],
        };

        pose.Position = new() {
          x = poseRaw[4],
          y = poseRaw[5],
          z = poseRaw[6],
        };

        outPose = ArPose.FromIntPtr(GCAlloc(pose));
      }

      public override unsafe void ArPose_getPoseRaw(ArSession session, ArPose pose, float* outPoseRaw7) {
        ValidateSessionOrThrow(session);

        var poseObj = GetAs<Pose>(pose.ToIntPtr());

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

        var frameObj = GetAs<Frame>(frame.ToIntPtr());
        outCamera = frameObj.Camera.Acquire();
      }

      public override void ArCamera_release(ArCamera camera) => Release<Camera>(camera.ToIntPtr());

      public override void ArCamera_getDisplayOrientedPose(ArSession session, ArCamera camera, ArPose outPose) {
        ValidateSessionOrThrow(session);
        var cameraObj = GetAs<Camera>(camera.ToIntPtr());

        // We should do this in ArSession_update but we can't access the main camera on the render thread
        cameraObj.UnityCamera = UnityEngine.Camera.main;

        var poseObj = GetAs<Pose>(outPose.ToIntPtr());
        poseObj.Position = cameraObj.Pose.position;
        poseObj.Rotation = cameraObj.Pose.rotation;
      }

      public override unsafe void ArCamera_getProjectionMatrix(ArSession session, ArCamera camera, float near, float far,
        float* destColMajor4x4) {
        ValidateSessionOrThrow(session);
        var cameraObj = GetAs<Camera>(camera.ToIntPtr());

        cameraObj.UnityCamera = UnityEngine.Camera.main;
        var matrix = cameraObj.UnityCamera.projectionMatrix;
        UnsafeUtility.MemCpy(destColMajor4x4, &matrix, sizeof(Matrix4x4));
      }
    }
  }
}
