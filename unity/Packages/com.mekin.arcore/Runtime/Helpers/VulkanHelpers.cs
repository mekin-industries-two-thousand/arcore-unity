using System;
using System.Runtime.InteropServices;
using Mekin.ArCore.Interop;
using UnityEngine;
using UnityEngine.Rendering;

namespace Mekin.ArCore {
  public class MainThreadUpdater : ISessionUpdater {
    void IDisposable.Dispose() { }
    public ArStatus UpdateAndWaitForCompletion(ArSession session, ArFrame frame) => session.Update(frame);
  }

  public class VulkanCameraTextureManager : ICameraTextureManager {
    bool _disposed;

    /// <summary>
    /// The native texture generation. When this changes, it means the native vulkan texture was recreated.
    /// </summary>
    public virtual int Generation { get; protected set; } = -1;

    // Unity's CreateExternalTexture expects a pointer to the vkImage handle, so we need
    // a persistent place to store it.
    protected IntPtr _vkImageMemory = Marshal.AllocHGlobal(8);

    /// <summary>
    /// Command buffer used to issue plugin events (call native functions on the render thread).
    /// </summary>
    protected CommandBuffer _cmd = new();

    void ICameraTextureManager.OnResume(ArSession session) { }

    public bool TryGetTextureParameters(ArSession session, ArFrame frame, out int width, out int height, out nint nativeTex) {
      if (GfxPluginMekin.IsAvailable && frame.GetHardwareBuffer(session, out AHardwareBuffer buffer).Success()) {
        // ARCore only guarantees the buffer until the next ArSession_update, and
        // the render thread runs later. The native plugin releases the reference.
        buffer.Acquire();

        _cmd ??= new() {
          name = "ARCore Ycbcr to Rgb"
        };
        _cmd.Clear();
        _cmd.IssuePluginEventAndData(GfxPluginMekin.Mekin_GetRenderEventFunc(), GfxPluginMekin.EventConvert, buffer.ToIntPtr());
        Graphics.ExecuteCommandBuffer(_cmd);

        if (GfxPluginMekin.Mekin_GetOutput(out var image, out width, out height, out var generation)) {
          Generation = generation;

          // nativeTex is a pointer to the vkImage handle (not the vkImage handle itself)
          unsafe {
            *(vkImage*)_vkImageMemory = image;
          }
          nativeTex = _vkImageMemory;
          return true;
        }
      }

      width = height = default;
      nativeTex = default;
      return false;
    }

    ~VulkanCameraTextureManager() => Dispose(disposing: false);

    public void Dispose() {
      Dispose(disposing: true);
      GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing) {
      if (!_disposed) {
        if (disposing) {
          _cmd.Release();
          _cmd = null;
          Generation = -1;
        }

        Marshal.FreeHGlobal(_vkImageMemory);
        _vkImageMemory = default;
        _disposed = true;
      }
    }
  }
}
