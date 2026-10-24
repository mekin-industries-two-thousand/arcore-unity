using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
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

    class ArManager {
      public ArSession Session;
      public ArFrame Frame;
      public ArTrackableList TrackableList;
    }

    ArManager _arManager;

    static ArSession s_session;
    static ArFrame s_frame;
    static object _mutex = new();

    delegate void RenderPluginCallback(int eventId);
    delegate void RenderPluginAndDataCallback(int eventId, nint data);

    [MonoPInvokeCallback(typeof(RenderPluginCallback))]
    static void OnRenderEvent(int eventId) {
      Profiler.BeginSample("ARCore Update");

      Profiler.BeginSample("acquire mutex");
      lock (_mutex) {
        Profiler.EndSample();
        if (!s_session.IsNull) {
          var status = s_session.Update(s_frame);
          if (status != ArStatus.Success) {
            Debug.LogError($"ArSession_update => {status}");
          }
        }
      }

      Profiler.EndSample();
    }

    static RenderPluginCallback s_onRenderEvent = OnRenderEvent;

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
      if (_arManager != null) {
        _arManager.Session.Pause();
        _arManager.TrackableList.Dispose();
        _arManager.Session.Dispose();
        _arManager.Frame.Dispose();
      }
    }

    void Update() {
      if (_arManager != null) {
        // Ask to be called back on the render thread
        GL.IssuePluginEvent(Marshal.GetFunctionPointerForDelegate(s_onRenderEvent), Time.frameCount);

        Profiler.BeginSample("acquire mutex");
        lock (_mutex) {
          Profiler.EndSample();
          s_session = _arManager.Session;
          s_frame = _arManager.Frame;

          var (session, list) = (_arManager.Session, _arManager.TrackableList);
          Profiler.BeginSample("SetDisplayGeometry");
          session.SetDisplayGeometry(Screen.orientation, Screen.width, Screen.height);
          Profiler.EndSample();

          if (_renderFeature) {
            Profiler.BeginSample("Render Params");

            var cameraName = s_frame.GetCameraTextureName(session);
            if (cameraName != 0) {
              var displayTransform = Util.ComputeDisplayTransform(session, s_frame);

              using var camera = s_frame.AcquireCamera(session);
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

            using var arCamera = s_frame.AcquireCamera(session);

            arCamera.GetDisplayOrientedPose(session, arPose);
            var cameraPose = arPose.GetPose(session);
            _camera.transform.SetLocalPositionAndRotation(cameraPose.position, cameraPose.rotation);

            var matrix = arCamera.GetProjectionMatrix(session, _camera.nearClipPlane, _camera.farClipPlane);
            // todo(tim): fix projection matrix
            // _camera.projectionMatrix = GL.GetGPUProjectionMatrix(matrix, renderIntoTexture: false);

            Profiler.EndSample();
          }

          // See if we detected any planes
          Profiler.BeginSample("Update Planes");
          s_frame.GetUpdatedTrackables<ArPlane>(session, list);
          foreach (var plane in list.ToEnumerable<ArPlane>(session)) {
            // The enumerator acquires a strong reference to each plane
            using (plane) {
              plane.GetCenterPose(session, arPose);
              var pose = arPose.GetPose(session);
              var extents = new Vector2(plane.GetExtentX(session), plane.GetExtentZ(session));
              var polygon = plane.GetPolygon(session);
              var type = plane.GetType(session);

              if (_planes.Add(plane)) {
                Debug.Log($"New plane: {plane.ToIntPtr()}: {type}, {pose}, {extents}, [{string.Join(", ", polygon)}]");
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
              s_frame.HitTestRay(session, _camera.ScreenPointToRay(touch.position.ReadValue()), rayHitList);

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

          if (_hitTestObject) {
            _hitTestObject.gameObject.SetActive(hitSomething);
          }
        }
      }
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

            if (status == ArStatus.Success) {
              status = session.Resume();
              Debug.Log($"ArSession_resume: {status}");

              if (status == ArStatus.Success) {
                _arManager = new() {
                  Session = session,
                  TrackableList = new ArTrackableList(session),
                  Frame = new ArFrame(session)
                };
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
