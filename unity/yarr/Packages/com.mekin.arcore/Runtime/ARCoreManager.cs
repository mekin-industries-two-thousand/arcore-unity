using System;
using System.Runtime.InteropServices;
using AOT;
using Mekin.ArCore.Interop;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

namespace Mekin.ArCore {
  // todo(tim): ARCore manager should probably manage the entire lifecycle, including
  // - checking for availability and requesting install
  // - vulkan and opengl texture management
  public class ARCoreManager : IDisposable {
    public readonly ArSession Session;
    public readonly object Mutex = new();
    public bool IsUpdatePending => !_frame.IsNull;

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

      if (IsUpdatePending) {
        throw new InvalidOperationException("There is already an update pending.");
      }

      _acs.Reset();

      if (!_gcHandle.IsAllocated) {
        throw new InvalidOperationException("GCHandle has been deallocated. Likely shutting down.");
      }

      _frame = frame;
      EnqueueUpdate();
      return _acs.Awaitable;
    }

    delegate void RenderPluginAndDataCallback(int eventId, nint data);

    // This must be called on the render thread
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
  }
}
