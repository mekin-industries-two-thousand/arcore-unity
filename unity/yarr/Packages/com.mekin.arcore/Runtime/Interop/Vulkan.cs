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

  public class VulkanCameraTexture : IDisposable {
    bool _disposed;

    /// <summary>
    /// The native texture generation. When this changes, it means the native vulkan texture was recreated.
    /// </summary>
    public virtual int Generation { get; protected set; } = -1;

    /// <summary>
    /// A native texture pointer than can be passed to `Texture2D.CreateExternalTexture`.
    /// </summary>
    /// <remarks>
    /// Will be `IntPtr.Zero` until it is valid. When non-zero, <see cref="NativeTex"/> is a pointer to a
    /// [vkImage](https://docs.vulkan.org/refpages/latest/refpages/source/VkImage.html) handle.
    /// </remarks>
    public virtual IntPtr NativeTex { get; protected set; }

    /// <summary>
    /// The texture width.
    /// </summary>
    public virtual int Width { get; protected set; }

    /// <summary>
    /// The texture height.
    /// </summary>
    public virtual int Height { get; protected set; }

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

    /// <summary>Call on the main thread right after a successful ArSession_update.</summary>
    public void ImportHardwareBuffer(AHardwareBuffer hardwareBuffer) {
      if (IsAvailable) {
        // ARCore only guarantees the buffer until the next ArSession_update, and
        // the render thread runs later. The plugin releases the reference.
        hardwareBuffer.Acquire();

        _cmd ??= new() {name = "ARCore Ycbcr to Rgb"};
        _cmd.Clear();
        _cmd.IssuePluginEventAndData(Mekin_GetRenderEventFunc(), EventConvert, hardwareBuffer.ToIntPtr());
        Graphics.ExecuteCommandBuffer(_cmd);

        if (Mekin_GetOutput(out var image, out var width, out var height, out var generation)) {
          Generation = generation;
          Marshal.StructureToPtr(image, _vkImageMemory, fDeleteOld: false);

          NativeTex = _vkImageMemory;
          Width = width;
          Height = height;
        }
      }
    }

    public void Dispose() {
      Dispose(disposing: true);
      GC.SuppressFinalize(this);
    }

    ~VulkanCameraTexture() => Dispose(disposing: false);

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
