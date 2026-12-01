using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Mekin.ArCore.Interop {
  public readonly struct vkImage : IEquatable<vkImage> {
    readonly ulong _self;
    vkImage(ulong value) => _self = value;
    public bool IsNull => _self == 0;
    public ulong ToULong() => _self;
    public static vkImage FromULong(ulong value) => new(value);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is vkImage other && this == other;
    public static implicit operator bool(vkImage value) => value._self != 0;
    public static readonly vkImage Null = new(0);
    public bool Equals(vkImage other) => _self == other._self;
    public static bool operator ==(vkImage lhs, vkImage rhs) => lhs._self == rhs._self;
    public static bool operator !=(vkImage lhs, vkImage rhs) => lhs._self != rhs._self;
  }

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

    /// <summary>
    /// True when Unity is running Vulkan and the bridge could enable hardware buffer import.
    /// </summary>
    public static bool IsAvailable {
      get {
        if (Application.platform != RuntimePlatform.Android)
          return false;

        if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Vulkan)
          return false;

        try {
          return Mekin_IsVulkanSupported();
        } catch (DllNotFoundException) {
          return false;
        } catch (EntryPointNotFoundException) {
          return false;
        }
      }
    }

    void ICameraTextureManager.OnResume(ArSession session) { }

    public bool TryGetTextureParameters(ArSession session, ArFrame frame, out int width, out int height, out nint nativeTex) {
      if (IsAvailable && frame.GetHardwareBuffer(session, out AHardwareBuffer buffer).Success()) {
        // ARCore only guarantees the buffer until the next ArSession_update, and
        // the render thread runs later. The native plugin releases the reference.
        buffer.Acquire();

        _cmd ??= new() {
          name = "ARCore Ycbcr to Rgb"
        };
        _cmd.Clear();
        _cmd.IssuePluginEventAndData(Mekin_GetRenderEventFunc(), EventConvert, buffer.ToIntPtr());
        Graphics.ExecuteCommandBuffer(_cmd);

        if (Mekin_GetOutput(out var image, out width, out height, out var generation)) {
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

    protected const string libName = "GfxPluginMekin";

    // Must match the eventId handled by the native OnRenderEvent.
    protected const int EventConvert = 1;

    [DllImport(libName)]
    [return: MarshalAs(UnmanagedType.U1)]
    protected static extern bool Mekin_IsVulkanSupported();

    [DllImport(libName)]
    protected static extern IntPtr Mekin_GetRenderEventFunc();

    [DllImport(libName)]
    [return: MarshalAs(UnmanagedType.U1)]
    protected static extern bool Mekin_GetOutput(out vkImage image, out int width, out int height, out int generation);
  }
}
