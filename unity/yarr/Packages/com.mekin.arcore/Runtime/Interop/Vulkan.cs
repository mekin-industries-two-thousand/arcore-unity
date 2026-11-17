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
    static extern void Mekin_SetCameraBuffer(AHardwareBuffer hardwareBuffer);

    [DllImport(libName)]
    static extern IntPtr Mekin_GetRenderEventFunc();

    [DllImport(libName)]
    [return: MarshalAs(UnmanagedType.U1)]
    static extern bool Mekin_GetOutput(out ulong image, out int width, out int height, out int generation);

    int _generation = -1;

    NativeArray<ulong> _vkImage;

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
      // The bridge takes its own reference: ARCore only guarantees the buffer
      // until the next ArSession_update, and the render thread runs later.
      Mekin_SetCameraBuffer(hardwareBuffer);
      GL.IssuePluginEvent(Mekin_GetRenderEventFunc(), EventConvert);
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
      try {
        Mekin_SetCameraBuffer(AHardwareBuffer.Null);
      } catch (DllNotFoundException) { }

      if (_vkImage.IsCreated) {
        _vkImage.Dispose();
        _vkImage = default;
      }

      _generation = -1;
    }
  }
}
