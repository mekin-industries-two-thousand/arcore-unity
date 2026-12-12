using System;
using Mekin.ArCore;
using Mekin.ArCore.Interop;
using Mekin.ArCore.Urp;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Rendering;

namespace MekinARCoreSamples {
  public class MinimalApiSample : MonoBehaviour {
    [SerializeField] Camera _camera;

    ArSession _session;
    ArFrame _frame;
    ICameraTextureManager _cameraTextureManager;
    ISessionUpdater _sessionUpdater;
    ARCoreCameraPassthroughRendererFeature _rendererFeature;

    void Start() => StartAsync().LogExceptionsAndForget();

    async Awaitable StartAsync() {
      if (!SampleUtil.TryGetRendererFeature(out _rendererFeature)) {
        Debug.LogWarning($"Unable to get passthrough renderer feature; passthrough will not be rendered.");
      }

      // ARCore requires either OpenGLES3 or Vulkan
      if (SystemInfo.graphicsDeviceType is not (GraphicsDeviceType.OpenGLES3 or GraphicsDeviceType.Vulkan)) {
        Debug.LogError($"{SystemInfo.graphicsDeviceType} is not supported. ARCore requries OpenGLES3 or Vulkan.");
        return;
      }

      // Check ARCore availability on the current device
      var availability = await ArCoreApk.CheckAvailabilityAsync();

      // See if ARCore needs to be installed or updated
      if (availability is ArAvailability.SupportedNotInstalled or ArAvailability.SupportedApkTooOld) {
        var status = (await ArCoreApk.RequestInstallAsync(
          installBehavior: ArInstallBehavior.Required, // Whether the 'cancel' button is included in the system prompt
          messageType: ArInstallUserMessageType.Application
        )).OrLogErrorFormat("ARCore installation failed: {0}");

        if (status.Success()) {
          // Success means ARCore is now installed. Anything else means it failed in some way,
          // or the user declined (ArStatus.UnavailableUserDeclinedInstallation).
          availability = ArAvailability.SupportedInstalled;
        }
      }

      if (availability != ArAvailability.SupportedInstalled) {
        Debug.LogError($"Unable to start ARCore: {availability}");
        return;
      }

      // See if we have permission to use the camera (required by ARCore)
      const string cameraPermission = "android.permission.CAMERA";
      if (!Permission.HasUserAuthorizedPermission(cameraPermission)) {
        var permissionManager = new AsyncPermissionManager();
        var permissionStatus = await permissionManager.RequestPermissionAsync(cameraPermission);
        if (permissionStatus != PermissionStatus.Granted) {
          Debug.LogWarning($"Camera permisison {permissionStatus}; cannot start ARCore.");
          AsyncPermissionManager.OpenAppSettings();
          return;
        }
      }

      // Create the ArSession. An ArSession acts like a "context" object; most functions take an ArSession as a parameter.
      if (!ArSession.Create(out _session)
            .OrLogErrorFormat("Unable to create ArSession: {0}")
            .Success()) {
        return;
      }

      // Create a config object, set its properties, then call ArSession.Configure
      using (var config = new ArConfig(_session)) {
        // Prefer blocking to synchronize Unity and ARCore frames
        config.SetUpdateMode(_session, ArUpdateMode.Blocking);

        // Texture update mode depends on OpenGL vs Vulkan backend
        config.SetTextureUpdateMode(_session, SystemInfo.graphicsDeviceType switch {
          GraphicsDeviceType.OpenGLES3 => ArTextureUpdateMode.BindToTextureExternalOes,
          GraphicsDeviceType.Vulkan => ArTextureUpdateMode.ExposeHardwareBuffer,
          _ => throw new NotSupportedException($"Unsupported graphics device {SystemInfo.graphicsDeviceType}"),
        });

        SetConfigurationOptions(config);

        if (!_session.Configure(config)
              .OrLogErrorFormat("Unable to configure ArSession: {0}")
              .Success()) return;

        if (!_session.Resume()
              .OrLogErrorFormat("Unable to resume ArSession: {0}")
              .Success()) return;

        _frame = new ArFrame(_session);

        // Even if you don't intend to render passthrough, ARCore requires that we create OpenGL textures for it to use.
        // If using Vulkan and you do not intend to render passthrough, you can safely skip this.
        _cameraTextureManager = SystemInfo.graphicsDeviceType switch {
          GraphicsDeviceType.OpenGLES3 => await OpenGLCameraTextureManager.CreateAsync(SystemInfo.graphicsMultiThreaded ? 2 : 1),
          GraphicsDeviceType.Vulkan => new VulkanCameraTextureManager(),
          _ => new NullCameraTextureManager(),
        };

        // OpenGL must be updated on the render thread. Vulkan can be on any thread.
        //
        // Note that ARCore is only thread-safe in the sense that it generally won't crash, but if you try to
        // access session data while an update is running on another thread, it will likely block until completion.
        // There is generally no performance benefit to updating ARCore on a background thread.
        _sessionUpdater = SystemInfo.graphicsDeviceType switch {
          GraphicsDeviceType.OpenGLES3 => new RenderThreadUpdater(),
          GraphicsDeviceType.Vulkan => new MainThreadUpdater(),
          _ => new NullUpdater(),
        };

        // For OpenGL, ARCore requires that we provide the camera textures before the first call to ArSession.Update.
        _cameraTextureManager.OnResume(_session);
      }
    }

    void SetConfigurationOptions(ArConfig config) {
      // Enable plane finding so we can do something interesting during the update
      config.SetPlaneFindingMode(_session, ArPlaneFindingMode.HorizontalAndVertical);

      // ... set other configuration options here ...
    }

    void OnApplicationPause(bool pauseStatus) {
      if (_session.IsNull) return;

      if (pauseStatus) {
        _session.Pause().OrLogErrorFormat("Failed to pause session: {0}");
      } else {
        _session.Resume().OrLogErrorFormat("Failed to resume session: {0}");
        // If resume fails, you may need to retry at a later time.
        // For simplicity that isn't handled in this minimal sample.
      }
    }

    void Update() {
      if (_sessionUpdater == null || !_sessionUpdater.UpdateAndWaitForCompletion(_session, _frame)
            .OrLogErrorFormat("ArSession update failed: {0}")
            .Success()) {
        return;
      }

      // Set target framerate
      using (var cameraConfig = new ArCameraConfig(_session)) {
        _session.GetCameraConfig(cameraConfig);
        cameraConfig.GetFpsRange(_session, out _, out var maxFps);
        Application.targetFrameRate = maxFps;
        QualitySettings.vSyncCount = 0; // must set to zero or targetFrameRate is ignored
      }


      // Display geometry affects how ARCore transforms UV coordinates (used by Util.ComputeDisplayTransform)
      _session.SetDisplayGeometry(Screen.orientation, Screen.width, Screen.height);

      // Render passthrough
      if (_rendererFeature &&
          _cameraTextureManager != null &&
          _cameraTextureManager.TryGetTextureParameters(_session, _frame, out var width, out var height, out var nativeTex)) {
        _rendererFeature.UpdateTextureParameters(width, height, nativeTex, Util.ComputeDisplayTransform(_session, _frame));
      }

      using var pose = new ArPose(_session);

      // Update the Unity camera transform and projection matrix
      using (var camera = _frame.AcquireCamera(_session)) {
        camera.GetDisplayOrientedPose(_session, pose);
        var cameraPose = pose.GetPose(_session);

        if (_camera) {
          _camera.transform.SetLocalPositionAndRotation(cameraPose.position, cameraPose.rotation);
          _camera.projectionMatrix = camera.GetProjectionMatrix(_session, _camera.nearClipPlane, _camera.farClipPlane);
        }
      }

      // Report detected planes
      using (var trackableList = new ArTrackableList(_session)) {
        _frame.GetUpdatedTrackables<ArPlane>(_session, trackableList);
        foreach (var plane in trackableList.ToEnumerable<ArPlane>(_session)) {
          using (plane) {
            plane.GetCenterPose(_session, pose);
            var centerPose = pose.GetPose(_session);
            var trackingState = plane.GetTrackingState(_session);
            var type = plane.GetType(_session);
            var extents = new Vector2(plane.GetExtentX(_session), plane.GetExtentZ(_session));

            Debug.Log(
              $"Plane 0x{(ulong) plane.ToIntPtr():x}: tracking_state={trackingState}, type={type}, extents={extents}, center_pose={centerPose}");
          }
        }
      }
    }

    void OnDestroy() {
      if (_session != ArSession.Null) {
        _session.Pause();
        _ = _session.DisposeAsync();
        _session = ArSession.Null;
      }

      _sessionUpdater?.Dispose();
      _cameraTextureManager?.Dispose();
      if (!_frame.IsNull) _frame.Dispose();
    }
  }
}
