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
    static extern bool ARCVK_IsSupported();

    [DllImport(libName)]
    static extern void ARCVK_SetCameraBuffer(AHardwareBuffer hardwareBuffer);

    [DllImport(libName)]
    static extern IntPtr ARCVK_GetRenderEventFunc();

    [DllImport(libName)]
    [return: MarshalAs(UnmanagedType.U1)]
    static extern bool ARCVK_GetOutput(out ulong image, out int width, out int height, out int generation);

    [DllImport(libName)]
    static extern void ARCVK_SetDebugMode(int mode);

    int _generation = -1;

    NativeArray<ulong> _vkImage;

    public IntPtr NativeTex { get; private set; }

    public int Width, Height;

    /// <summary>
    /// Bisecting aid. 0 = normal. 1 = output image only, no GPU work. 2 = magenta fill, no ARCore
    /// import or compute. 3 = import and queue-family transfers only (no dispatch, no copy).
    /// </summary>
    public static void SetDebugMode(int mode) => ARCVK_SetDebugMode(mode);

    /// <summary>True when Unity is running Vulkan and the bridge could enable hardware buffer import.</summary>
    public static bool IsAvailable {
      get {
        if (Application.platform != RuntimePlatform.Android)
          return false;

        if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Vulkan)
          return false;

        try {
          return ARCVK_IsSupported();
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
      ARCVK_SetCameraBuffer(hardwareBuffer);
      GL.IssuePluginEvent(ARCVK_GetRenderEventFunc(), EventConvert);
      RefreshTexture();
    }

    unsafe void RefreshTexture() {
      if (!ARCVK_GetOutput(out var image, out var width, out var height, out var generation)) {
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

      Debug.Log($"Create vkImage: image=0x{image:x} {width}x{height} generation={generation}");

      NativeTex = new(_vkImage.GetUnsafeReadOnlyPtr());
      Width = width;
      Height = height;
    }

    public void Dispose() {
      try {
        ARCVK_SetCameraBuffer(AHardwareBuffer.Null);
      } catch (DllNotFoundException) { }

      if (_vkImage.IsCreated) {
        _vkImage.Dispose();
        _vkImage = default;
      }

      _generation = -1;
    }
  }
}
