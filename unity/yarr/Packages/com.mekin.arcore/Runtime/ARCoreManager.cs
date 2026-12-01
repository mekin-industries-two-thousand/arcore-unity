using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using AOT;
using Mekin.ArCore.Interop;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

namespace Mekin.ArCore {
  public enum UpdateMode {
    MainThreadBlocking,
    RenderThread,
  }

  public class ARCoreManager : IDisposable, IAsyncDisposable {
    class SharedData {
      public ArSession Session;
      public ArFrame Frame;
      public ArStatus Status;
      public SemaphoreSlim Semaphore;
    }

    public readonly ArSession Session;
    public UpdateMode UpdateMode = UpdateMode.RenderThread;
    public readonly ICameraTextureManager TextureManager;

    GCHandle _gcHandle;
    readonly CommandBuffer _commandBuffer = new();
    readonly SemaphoreSlim _semaphore = new(0, 1);
    readonly SharedData _sharedData = new();

    public ARCoreManager(ArSession session, ICameraTextureManager textureManager) {
      Session = session;
      TextureManager = textureManager;
      _gcHandle = GCHandle.Alloc(_sharedData);

      _commandBuffer.name = "ARCore Update";
      _commandBuffer.IssuePluginEventAndData(
        Marshal.GetFunctionPointerForDelegate(s_onRenderEvent),
        Time.frameCount,
        GCHandle.ToIntPtr(_gcHandle));
    }

    public static async Awaitable<ICameraTextureManager> CreateTextureManagerAsync() => SystemInfo.graphicsDeviceType switch {
      GraphicsDeviceType.OpenGLES3 => await OpenGLCameraTextureManager.CreateAsync(SystemInfo.graphicsMultiThreaded ? 2 : 1),
      GraphicsDeviceType.Vulkan => new VulkanCameraTextureManager(),
      _ => new NullCameraTextureManager(),
    };

    public static async Awaitable<ARCoreManager> CreateAsync(ArSession session, ArConfig config) {
      // This manager uses the "blocking" mode to synchronize Unity and AR frames.
      config.SetUpdateMode(session, ArUpdateMode.Blocking);

      switch (SystemInfo.graphicsDeviceType) {
        case GraphicsDeviceType.OpenGLES3:
          // Note: Unlike the Vulkan texture update mode, the OpenGL update mode requires the app to supply
          // OpenGL textures (this is done by the OpenGLCameraTextureManager).
          // Even if you do not plan to render the camera texture, you must still create the textures for ARCore to use.
          config.SetTextureUpdateMode(session, ArTextureUpdateMode.BindToTextureExternalOes);
          break;
        case GraphicsDeviceType.Vulkan:
          config.SetTextureUpdateMode(session, ArTextureUpdateMode.ExposeHardwareBuffer);
          break;
        default:
          Debug.LogError($"{SystemInfo.graphicsDeviceType} is not supported by ARCore.");
          break;
      }

      // Configure the session after we pick a camera config, otherwise the configuration may fail
      var status = session.Configure(config);
      if (!status.Success())
        throw new ArOperationFailedException(status, "Failed to configure ArSession");

      status = session.Resume();
      if (!status.Success())
        throw new ArOperationFailedException(status, "Failed to start ArSession");

      var textureManager = await CreateTextureManagerAsync();
      textureManager.OnResume(session);
      return new(session, textureManager);
    }

    /// <summary>
    /// Pauses and then destroys the session and associated objects.
    /// </summary>
    /// <remarks>
    /// Session destruction can take several seconds. Consider using <see cref="DisposeAsync"/> instead.
    /// </remarks>
    public void Dispose() {
      _gcHandle.Free();
      _commandBuffer.Dispose();
      Session.Pause();
      TextureManager?.Dispose();
      _semaphore.Dispose();

      // From the ARCore docs:
      // This function will take several seconds to complete. To prevent blocking the main thread, call
      // ArSession_pause on the main thread, and then call ArSession_destroy on a background thread.
      Session.Dispose();
    }

    /// <summary>
    /// Pauses and then destroys the session and associated objects.
    /// </summary>
    /// <remarks>
    /// May take several seconds to complete. ARCore supports multiple sessions (only one can be active) so it is
    /// safe to create and start a new session before this method completes.
    /// </remarks>
    public async ValueTask DisposeAsync() {
      _gcHandle.Free();
      _commandBuffer.Dispose();
      Session.Pause();
      TextureManager?.Dispose();
      _semaphore.Dispose();

      // From the ARCore docs:
      // This function will take several seconds to complete. To prevent blocking the main thread, call
      // ArSession_pause on the main thread, and then call ArSession_destroy on a background thread.
      await Session.DisposeAsync();
    }

    public ArStatus Update(ArFrame frame, ARCoreCameraPassthroughRendererFeature rendererFeature) {
      if (frame.IsNull) {
        throw new ArgumentException($"The ArFrame must not be null.", nameof(frame));
      }

      if (!_gcHandle.IsAllocated) {
        throw new ObjectDisposedException("GCHandle has been deallocated. Likely shutting down.");
      }

      _sharedData.Session = Session;
      _sharedData.Frame = frame;
      _sharedData.Semaphore = _semaphore;

      switch (UpdateMode) {
        case UpdateMode.MainThreadBlocking: {
          UpdateSession(_sharedData);
        } break;
        case UpdateMode.RenderThread: {
          // Call UpdateSession from the render thread
          Graphics.ExecuteCommandBuffer(_commandBuffer);
          _semaphore.Wait();
        } break;
      }

      if (_sharedData.Status.Success()) {
        Session.SetDisplayGeometry(Screen.orientation, Screen.width, Screen.height);

        if (rendererFeature && TextureManager != null && TextureManager.TryGetTextureParameters(
              Session, frame, out var width, out var height, out var nativeTex)) {
          Profiler.BeginSample("Render Params");
          rendererFeature.UpdateTextureParameters(width, height, nativeTex, Util.ComputeDisplayTransform(Session, frame));
          Profiler.EndSample();
        }
      }

      return _sharedData.Status;
    }

    delegate void RenderPluginAndDataCallback(int eventId, nint data);

    // For OpenGL updates, this must be called on the render thread
    // We use CommandBuffer.IssuePluginEventAndData to accomplish this
    static void UpdateSession(SharedData sharedData) {
      try {
        Profiler.BeginSample("ArSession_update");
        sharedData.Status = sharedData.Session
          .Update(sharedData.Frame)
          .OrLogErrorFormat("ARCore update => {0}");
      } finally {
        Profiler.EndSample();
        sharedData.Semaphore.Release();
      }
    }

    [MonoPInvokeCallback(typeof(RenderPluginAndDataCallback))]
    static void OnRenderEvent(int eventId, nint data) {
      // Interpret the input data ptr as a GCHandle to the thread data and invoke our UpdateARCore method
      UpdateSession((SharedData)GCHandle.FromIntPtr(data).Target);
    }

    static RenderPluginAndDataCallback s_onRenderEvent = OnRenderEvent;

    /// <summary>
    /// Checks for availability and prompts the user to install ARCore if necessary.
    /// </summary>
    /// <param name="installBehavior">Whether ARCore is required or optional for the app to function. This governs
    /// whether a 'cancel' button is presented to the user.</param>
    /// <param name="messageType">The type of message to show to the user. Usually something like
    /// "This application requires ARCore..."</param>
    /// <returns>Returns the availability. If the device is not supported, this may return
    /// <see cref="ArAvailability.UnsupportedDeviceNotCapable"/>. If the device is supported but not yet installed, the
    /// result depends on the user's behavior (e.g., whether they accepted or rejected the install).
    ///
    /// Note: If ARCore is listed as "required" in the AndroidManifest, then the availability check always returns
    /// <see cref="ArAvailability.SupportedInstalled"/>, regardless of device support or ARCore install status.
    /// </returns>
    public static async Task<ArAvailability> InstallARCoreIfNecessary(
      ArInstallBehavior installBehavior = ArInstallBehavior.Optional,
      ArInstallUserMessageType messageType = ArInstallUserMessageType.Application) {
      var availability = await ArCoreApk.CheckAvailabilityAsync();

      // See if ARCore needs to be installed or updated
      // Generally, SupportedNotInstalled and SupportedApkTooOld should be handled the same way. You may want to
      // distinguish these cases for telemetry / metrics.
      if (availability is ArAvailability.SupportedNotInstalled or ArAvailability.SupportedApkTooOld) {
        var status = (await ArCoreApk.RequestInstallAsync(
          installBehavior: installBehavior, // Whether the 'cancel' button is included in the system prompt
          messageType: messageType
        )).OrLogErrorFormat("ARCore installation failed: {0}");

        if (status.Success()) {
          // Success means ARCore is now installed. Anything else means it failed in some way,
          // or the user declined (ArStatus.UnavailableUserDeclinedInstallation).
          availability = ArAvailability.SupportedInstalled;
        }
      }

      return availability;
    }
  }
}
