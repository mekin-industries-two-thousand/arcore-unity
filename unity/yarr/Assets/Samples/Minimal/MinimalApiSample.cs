using System;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using Mekin.ArCore;
using Mekin.ArCore.Interop;
using MekinARCoreSamples;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MinimalApiSample : MonoBehaviour {
  [SerializeField] ScriptableRendererData _rendererData;
  [SerializeField] Camera _camera;

  ArSession _session;
  ArFrame _frame;
  ICameraTextureManager _cameraTextureManager;
  ARCoreCameraPassthroughRendererFeature _rendererFeature;

  // For render-thread updates
  SemaphoreSlim _semaphore = new(0, 1);
  CommandBuffer _cmdBuffer;
  ArStatus _status;

  async Awaitable Start() {
    if (_rendererData) {
      _rendererData.TryGetRendererFeature(out _rendererFeature);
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
      Debug.Log($"Camera permission {permissionStatus}");

      if (permissionStatus != PermissionStatus.Granted) {
        Debug.LogWarning($"Camera permisison not granted; cannot start ARCore.");
        return;
      }
    }

    // Create the ArSession. An ArSession acts like a "context" object; most functions take an ArSession as a parameter.
    if (!ArSession.Create(out _session)
          .OrLogErrorFormat("Unable to create ArSession")
          .Success()) {
      return;
    }

    // Create a config object, set its properties, then call ArSession.Configure
    using (var config = new ArConfig(_session)) {
      // Enable plane finding so we can do something interesting during the update
      config.SetPlaneFindingMode(_session, ArPlaneFindingMode.HorizontalAndVertical);

      // Prefer blocking to synchronize Unity and ARCore frames
      config.SetUpdateMode(_session, ArUpdateMode.Blocking);

      config.SetTextureUpdateMode(_session, SystemInfo.graphicsDeviceType switch {
        GraphicsDeviceType.OpenGLES3 => ArTextureUpdateMode.BindToTextureExternalOes,
        GraphicsDeviceType.Vulkan => ArTextureUpdateMode.ExposeHardwareBuffer,
        _ => throw new NotSupportedException($"Unsupported graphics device {SystemInfo.graphicsDeviceType}"),
      });

      if (!_session.Configure(config)
            .OrLogErrorFormat("Unable to configure ArSession")
            .Success()) return;

      if (!_session.Resume()
            .OrLogErrorFormat("Unable to resume ArSession")
            .Success()) return;

      _frame = new ArFrame(_session);

      _cameraTextureManager = await ARCoreManager.CreateTextureManagerAsync();

      // For OpenGL, ARCore requires that we provide the camera textures before the first call to ArSession.Update.
      _cameraTextureManager.OnResume(_session);

      if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3) {
        var gcHandle = GCHandle.Alloc(this, GCHandleType.Weak);
        _cmdBuffer = new() {
          name = "ARCore Update",
        };
        _cmdBuffer.IssuePluginEventAndData(Marshal.GetFunctionPointerForDelegate(s_OnRenderEvent), 0,
          GCHandle.ToIntPtr(gcHandle));
      }
    }
  }

  delegate void RenderPluginAndDataCallback(int eventId, nint data);
  static RenderPluginAndDataCallback s_OnRenderEvent = OnRenderEvent;

  [MonoPInvokeCallback(typeof(RenderPluginAndDataCallback))]
  static void OnRenderEvent(int eventId, nint data) {
    // Interpret the input data ptr as a GCHandle to ourselves
    if (GCHandle.FromIntPtr(data).Target is MinimalApiSample self) {
      self._status = self._session.Update(self._frame);
      self._semaphore.Release();
    }
  }

  ArStatus UpdateARCore() {
    switch (SystemInfo.graphicsDeviceType) {
      case GraphicsDeviceType.Vulkan:
        // Vulkan can be updated synchronously
        return _session.Update(_frame);

      case GraphicsDeviceType.OpenGLES3: {
        Graphics.ExecuteCommandBuffer(_cmdBuffer);
        _semaphore.Wait();
        return _status;
      }
    }

    return ArStatus.ErrorSessionUnsupported;
  }

  void Update() {
    if (_cameraTextureManager == null) return;
    if (!UpdateARCore().OrLogErrorFormat("ArSession update failed").Success()) return;

    // Display geometry affects how ARCore transforms UV coordinates (used by Util.ComputeDisplayTransform)
    _session.SetDisplayGeometry(Screen.orientation, Screen.width, Screen.height);

    // Update passthrough camera renderer
    if (_rendererFeature && _cameraTextureManager != null && _cameraTextureManager.TryGetTextureParameters(
          _session, _frame, out var width, out var height, out var nativeTex)) {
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

          Debug.Log($"Plane 0x{(ulong)plane.ToIntPtr():x}: tracking_state={trackingState}, type={type}, extents={extents}, center_pose={centerPose}");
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

    _cmdBuffer?.Dispose();
    _cameraTextureManager?.Dispose();
    _frame.Dispose();
  }
}
