using System;
using System.Runtime.InteropServices;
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

  // todo(tim): ARCore manager should probably manage the entire lifecycle, including
  // - vulkan and opengl texture management
  public class ARCoreManager : IDisposable, IAsyncDisposable {

    public readonly ArSession Session;
    public readonly object Mutex = new();
    public bool IsUpdatePending => !_frame.IsNull;

    public UpdateMode UpdateMode = UpdateMode.RenderThread;

    ArFrame _frame;
    GCHandle _gcHandle;
    AwaitableCompletionSource<ArStatus> _acs = new();
    readonly CommandBuffer _commandBuffer = new();

    public ARCoreManager(ArSession session) {
      Session = session;
      _gcHandle = GCHandle.Alloc(this);
      _commandBuffer.name = "ARCore Update";
    }

    /// <summary>
    /// Pauses and then destroys the session and associated objects.
    /// </summary>
    /// <remarks>
    /// Session destruction can take several seconds. Consider using <see cref="DisposeAsync"/> instead.
    /// </remarks>
    public void Dispose() {
      lock (Mutex) {
        _gcHandle.Free();
        _commandBuffer.Dispose();

        Session.Pause();

        // From the ARCore docs:
        // This function will take several seconds to complete. To prevent blocking the main thread, call
        // ArSession_pause on the main thread, and then call ArSession_destroy on a background thread.
        Session.Dispose();
      }
    }

    /// <summary>
    /// Pauses and then destroys the session and associated objects.
    /// </summary>
    /// <remarks>
    /// May take several seconds to complete. ARCore supports multiple sessions (only one can be active) so it is
    /// safe to create and start a new session before this method completes.
    /// </remarks>
    public async ValueTask DisposeAsync() {
      lock (Mutex) {
        _gcHandle.Free();
        _commandBuffer.Dispose();
        Session.Pause();
      }

      // From the ARCore docs:
      // This function will take several seconds to complete. To prevent blocking the main thread, call
      // ArSession_pause on the main thread, and then call ArSession_destroy on a background thread.
      await Session.DisposeAsync();
    }

    void EnqueueUpdateOnRenderThread() {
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

      if (IsUpdatePending) {
        throw new InvalidOperationException("There is already an update pending.");
      }

      _acs.Reset();

      switch (UpdateMode) {
        case UpdateMode.MainThreadBlocking: {
          _frame = frame;
          UpdateArSession();
        } break;
        case UpdateMode.RenderThread: {
          if (!_gcHandle.IsAllocated) {
            throw new InvalidOperationException("GCHandle has been deallocated. Likely shutting down.");
          }

          _frame = frame;
          EnqueueUpdateOnRenderThread();
        } break;
      }

      return _acs.Awaitable;
    }

    delegate void RenderPluginAndDataCallback(int eventId, nint data);

    // For OpenGL updates, this must be called on the render thread
    // We use CommandBuffer.IssuePluginEventAndData to accomplish this
    void UpdateArSession() {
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
      // Interpret the input data ptr as a GCHandle to ourself and invoke our UpdateARCore mehtod
      ((ARCoreManager)GCHandle.FromIntPtr(data).Target).UpdateArSession();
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
