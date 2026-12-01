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

  public static class GfxPluginMekin {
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

    public const string libName = "GfxPluginMekin";

    // Must match the eventId handled by the native OnRenderEvent.
    public const int EventConvert = 1;

    [DllImport(libName)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static extern bool Mekin_IsVulkanSupported();

    [DllImport(libName)]
    public static extern IntPtr Mekin_GetRenderEventFunc();

    [DllImport(libName)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static extern bool Mekin_GetOutput(out vkImage image, out int width, out int height, out int generation);
  }
}
