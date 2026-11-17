using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

namespace Mekin.ArCore.Interop {
  public sealed class VulkanCameraImage {
    const string libName = "GfxPluginMekin";

    // Must match the eventId handled by the native OnRenderEvent.
    const int EventConvert = 1;

    [DllImport(libName)]
    [return: MarshalAs(UnmanagedType.U1)]
    static extern bool Mekin_IsVulkanSupported();

    [DllImport(libName)]
    static extern IntPtr Mekin_GetRenderEventFunc();

    [DllImport(libName)]
    [return: MarshalAs(UnmanagedType.U1)]
    static extern bool Mekin_GetOutput(out ulong image, out int width, out int height, out int generation);

    int _generation = -1;

    NativeArray<ulong> _vkImage;

    CommandBuffer _cmd;

    public IntPtr NativeTex { get; private set; }

    public int Width, Height;

    /// <summary>True when Unity is running Vulkan and the bridge could enable hardware buffer import.</summary>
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
      // ARCore only guarantees the buffer until the next ArSession_update, and
      // the render thread runs later. The plugin releases the reference.
      hardwareBuffer.Acquire();

      _cmd ??= new() { name = "ARCore Ycbcr to Rgb" };
      _cmd.Clear();
      _cmd.IssuePluginEventAndData(Mekin_GetRenderEventFunc(), EventConvert, hardwareBuffer.ToIntPtr());
      Graphics.ExecuteCommandBuffer(_cmd);

      RefreshTexture();
    }

    unsafe void RefreshTexture() {
      if (!Mekin_GetOutput(out var image, out var width, out var height, out var generation)) {
        return;
      }

      if (generation == _generation) {
        // We reuse the same vkImage every frame unless it must be recreated
        return;
      }

      _generation = generation;

      if (!_vkImage.IsCreated) {
        // Unity's CreateExternalTexture expects a pointer to the vkImage handle, so we need
        // a persistent place to store it.
        _vkImage = new NativeArray<ulong>(1, Allocator.Persistent);
      }

      _vkImage[0] = image;

      Debug.Log($"vkImage created: 0x{image:x} {width}x{height} generation={generation}");

      NativeTex = new(_vkImage.GetUnsafeReadOnlyPtr());
      Width = width;
      Height = height;
    }

    public void Dispose() {
      _cmd.Release();

      if (_vkImage.IsCreated) {
        _vkImage.Dispose();
        _vkImage = default;
      }

      _generation = -1;
    }
  }
}
