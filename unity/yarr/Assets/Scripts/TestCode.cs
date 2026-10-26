using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using AOT;
using Mekin.ArCore;
using Mekin.ArCore.Interop;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ArCore {
  public class TestCode : MonoBehaviour {
    [SerializeField] Camera _camera;

    [SerializeField] Transform _hitTestObject;

    [SerializeField] ScriptableRendererData _rendererData;

    ARCoreRenderFeature _renderFeature;

    readonly HashSet<ArPlane> _planes = new();

    class ARCoreManager : IDisposable {
      public readonly ArSession Session;
      public readonly object Mutex = new();
      public bool UpdatePending => !_frame.IsNull;

      ArFrame _frame;
      GCHandle _gcHandle;
      AwaitableCompletionSource<ArStatus> _acs = new();
      readonly CommandBuffer _commandBuffer = new();

      public ARCoreManager(ArSession session) {
        Session = session;
        _gcHandle = GCHandle.Alloc(this);
        _commandBuffer.name = "ARCore Update";
      }

      public void Dispose() {
        lock (Mutex) {
          _gcHandle.Free();
          Session.Pause();
          Session.Dispose();
          _commandBuffer.Dispose();
        }
      }

      void EnqueueUpdate() {
        _commandBuffer.Clear();
        _commandBuffer.IssuePluginEventAndData(
          Marshal.GetFunctionPointerForDelegate(s_onRenderEvent),
          Time.frameCount,
          GCHandle.ToIntPtr(_gcHandle));
        Graphics.ExecuteCommandBuffer(_commandBuffer);
      }

      public Awaitable<ArStatus> UpdateAsync(ArFrame frame) {
        if (frame.IsNull) {
          throw new ArgumentException($"The ArFrame must not be null.", nameof(frame));
        }

        if (UpdatePending) {
          throw new InvalidOperationException("There is already an update pending.");
        }

        _acs.Reset();
        _frame = frame;
        EnqueueUpdate();
        return _acs.Awaitable;
      }

      delegate void RenderPluginCallback(int eventId);
      delegate void RenderPluginAndDataCallback(int eventId, nint data);

      // This must be called on the render thread
      void UpdateARCore() {
        Profiler.BeginSample("Acquire mutex");
        lock (Mutex) {
          Profiler.EndSample();
          try {
            Profiler.BeginSample("ArSession_update");
            var status = Session.Update(_frame);
            Profiler.EndSample();

            _acs.SetResult(status);
          } finally {
            _frame = ArFrame.Null;
          }
        }
      }

      [MonoPInvokeCallback(typeof(RenderPluginAndDataCallback))]
      static void OnRenderEvent(int eventId, nint data) {
        ((ARCoreManager)GCHandle.FromIntPtr(data).Target).UpdateARCore();
      }

      static RenderPluginAndDataCallback s_onRenderEvent = OnRenderEvent;
    }

    ARCoreManager _arCoreManager;

    void Start() {
      if (_hitTestObject) {
        _hitTestObject.gameObject.SetActive(false);
      }

      if (_rendererData) {
        if (_rendererData.TryGetRendererFeature(out _renderFeature)) {
          Debug.Log($"Got reference to {nameof(ARCoreRenderFeature)}");
        } else {
          Debug.LogError($"Unable to get render feature of type {nameof(ARCoreRenderFeature)}");
        }
      }

      StartArCore();
    }

    void OnDestroy() {
      if (_arCoreManager != null) {
        _arCoreManager.Dispose();
      }
    }

    ArFrame _frame;

    void OnEndContextRendering(ScriptableRenderContext context, List<Camera> cameras) {
      StartNextARCoreFrame();
    }

    async Task StartNextARCoreFrame() {
      if (_arCoreManager != null) {
        if (_frame.IsNull) {
          _frame = new ArFrame(_arCoreManager.Session);
        }

        lock (_arCoreManager.Mutex) {
          // Make sure we aren't in the middle of a frame update
        }

        // Call update on the render thread and wait for the result
        var status = await _arCoreManager.UpdateAsync(_frame);
        if (status != ArStatus.Success) {
          Debug.LogError($"ARCore update => {status}");
        }
      }
    }

    void Update() {
      var frameCount = Time.frameCount;
      if (_arCoreManager != null) {
        // if (_arCoreManager.UpdatePending) {
        //   Debug.Log($"{frameCount} Skiping ARCore update because an updating is pending");
        //   return;
        // }

        var session = _arCoreManager.Session;
        var frame = _frame;

        /*if (status != ArStatus.Success) {
          Debug.LogError($"ARCore update => {status}");
        } else*/ {
          Profiler.BeginSample("Acquire Mutex");
          lock (_arCoreManager.Mutex) {
            Profiler.EndSample();

            Profiler.BeginSample("SetDisplayGeometry");
            session.SetDisplayGeometry(Screen.orientation, Screen.width, Screen.height);
            Profiler.EndSample();

            if (_renderFeature) {
              Profiler.BeginSample("Render Params");

              var cameraName = frame.GetCameraTextureName(session);
              if (cameraName != 0) {
                var displayTransform = Util.ComputeDisplayTransform(session, frame);

                using var camera = frame.AcquireCamera(session);
                using var intrinsics = new ArCameraIntrinsics(session);
                camera.GetTextureIntrinsics(session, intrinsics);
                intrinsics.GetImageDimensions(session, out var width, out var height);

                _renderFeature.UpdateTextureParameters(width, height, cameraName, displayTransform);
              } else {
                Debug.LogWarning($"camera texture is 0 -- skipping camera render");
              }

              Profiler.EndSample();
            }

            // Get a temporary pose object to be reused a few times below
            using var arPose = new ArPose(session, Pose.identity);

            // Update camera properties
            if (_camera) {
              Profiler.BeginSample("Camera Params");

              using var arCamera = frame.AcquireCamera(session);

              arCamera.GetDisplayOrientedPose(session, arPose);
              var cameraPose = arPose.GetPose(session);
              _camera.transform.SetLocalPositionAndRotation(cameraPose.position, cameraPose.rotation);

              _camera.projectionMatrix =
                arCamera.GetProjectionMatrix(session, _camera.nearClipPlane, _camera.farClipPlane);

              Profiler.EndSample();
            }

            // See if we detected any planes
            Profiler.BeginSample("Update Planes");
            using (var list = new ArTrackableList(session)) {
              frame.GetUpdatedTrackables<ArPlane>(session, list);
              foreach (var plane in list.ToEnumerable<ArPlane>(session)) {
                // The enumerator acquires a strong reference to each plane
                using (plane) {
                  plane.GetCenterPose(session, arPose);
                  var pose = arPose.GetPose(session);
                  var extents = new Vector2(plane.GetExtentX(session), plane.GetExtentZ(session));
                  var polygon = plane.GetPolygon(session);
                  var type = plane.GetType(session);

                  if (_planes.Add(plane)) {
                    Debug.Log(
                      $"New plane: {plane.ToIntPtr()}: {type}, {pose}, {extents}, [{string.Join(", ", polygon)}]");
                  }
                }
              }
            }

            Profiler.EndSample();

            // Do a raycast
            var hitSomething = false;
            if (Touchscreen.current != null) {
              var touch = Touchscreen.current.primaryTouch;
              if (touch is {isInProgress: true}) {
                Profiler.BeginSample("Raycast");

                using var rayHitList = new ArHitResultList(session);
                frame.HitTestRay(session, _camera.ScreenPointToRay(touch.position.ReadValue()), rayHitList);

                hitSomething = rayHitList.GetSize(session) > 0;

                foreach (var hit in rayHitList.ToEnumerable(session)) {
                  hit.GetHitPose(session, arPose);
                  var hitPose = arPose.GetPose(session);
                  if (_hitTestObject) {
                    _hitTestObject.SetLocalPositionAndRotation(hitPose.position, hitPose.rotation);
                  }
                }

                Profiler.EndSample();
              }
            }

            if (_hitTestObject && hitSomething) {
              _hitTestObject.gameObject.SetActive(true);
            }
          }
        }
      }

      // var startTime = Time.realtimeSinceStartup;
      // while ((Time.realtimeSinceStartup - startTime) * 1000f < 30f) {
      //   Thread.Yield();
      // }
    }

    async void StartArCore() {
      try {
        var availability = await ArCoreApk.CheckAvailabilityAsync();
        Debug.Log($"ARCore availability: {availability}");

        if (availability == ArAvailability.SupportedInstalled) {
          const string cameraPermission = "android.permission.CAMERA";
          if (!Permission.HasUserAuthorizedPermission(cameraPermission)) {
            Debug.Log($"Requesting camera permission");

            var permissionManager = new PermissionManager();
            var permissionStatus = await permissionManager.RequestPermissionAsync("android.permission.CAMERA");
            Debug.Log($"Camera permission {permissionStatus}");

            if (permissionStatus != PermissionStatus.Granted) {
              Debug.Log($"Camera permisison not granted; stop trying to make AR a thing.");
              return;
            }
          }

          var status = ArSession.Create(out var session);
          Debug.Log($"Create session: {status}, {session.ToIntPtr()}");

          if (status == ArStatus.Success) {
            using var config = new ArConfig(session);

            config.SetPlaneFindingMode(session, ArPlaneFindingMode.HorizontalAndVertical);
            config.SetFocusMode(session, ArFocusMode.Auto);
            config.SetUpdateMode(session, ArUpdateMode.Blocking);

            Debug.Log($"graphicsDeviceType={SystemInfo.graphicsDeviceType}");

            switch (SystemInfo.graphicsDeviceType) {
              case GraphicsDeviceType.OpenGLES3: {
                // Use OpenGL
                config.SetTextureUpdateMode(session, ArTextureUpdateMode.BindToTextureExternalOes);

                // Create textures for ARCore to use. Multithreaded requires at least 2.
                Debug.Log("Waiting for textures to be created on the render thread");
                var textures = await OpenGL.GenTexturesAsync(SystemInfo.graphicsMultiThreaded ? 2 : 1);
                Debug.Log($"{textures.Length} textures created: [{string.Join(", ", textures)}]");

                session.SetCameraTextureNames(textures);
            } break;
              case GraphicsDeviceType.Vulkan: {
                config.SetTextureUpdateMode(session, ArTextureUpdateMode.ExposeHardwareBuffer);
              } break;
              default: {
                Debug.LogError($"{SystemInfo.graphicsDeviceType} is not supported.");
              } break;
            }

            status = session.Configure(config);
            Debug.Log($"ArSession_configure => {status}");

            using (var cameraConfigList = new ArCameraConfigList(session)) {
              using var filter = new ArCameraConfigFilter(session);
              // filter.SetFacingDirection(session, ArCameraConfigFacingDirection.Back);
              // filter.SetTargetFps(session, (uint)ArCameraConfigTargetFps.Fps60);
              session.GetSupportedCameraConfigsWithFilter(filter, cameraConfigList);
              Debug.Log($"Camera configs: {cameraConfigList.GetSize(session)}");
              foreach (var cameraConfig in cameraConfigList.ToEnumerable(session)) {
                cameraConfig.GetFpsRange(session, out var minFps, out var maxFps);
                cameraConfig.GetImageDimensions(session, out var width, out var height);

                Debug.Log(
                  $"cameraId={cameraConfig.GetCameraIdString(session)}, " +
                  $"fps range=({minFps}, " +
                  $"{maxFps}), " +
                  $"size=({width} x {height}), " +
                  $"facing={cameraConfig.GetFacingDirection(session)}, " +
                  $"depth_usage={cameraConfig.GetDepthSensorUsage(session)}");

                if (maxFps >= 60) {
                  Debug.Log($"Setting config with maxfps {maxFps}");
                  session.SetCameraConfig(cameraConfig);
                }
              }
            }

            if (status == ArStatus.Success) {
              status = session.Resume();
              Debug.Log($"ArSession_resume: {status}");

              if (status == ArStatus.Success) {
                _arCoreManager = new(session);

                RenderPipelineManager.endContextRendering += OnEndContextRendering;
              }
            }
          }
        }
      } catch (Exception e) {
        Debug.LogException(e);
      }
    }
  }
}
