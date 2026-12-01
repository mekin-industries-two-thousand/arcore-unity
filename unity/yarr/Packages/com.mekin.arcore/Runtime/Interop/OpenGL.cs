using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AOT;
using UnityEngine;
using UnityEngine.Rendering;

namespace Mekin.ArCore.Interop {
  public static class OpenGL {
    public const int GL_TEXTURE_EXTERNAL_OES = 0x8D65;
    public const int GL_TEXTURE_MIN_FILTER = 0x2801;
    public const int GL_LINEAR = 0x2601;
    public const int GL_TEXTURE_MAG_FILTER = 0x2800;
    public const int GL_TEXTURE_WRAP_S = 0x2802;
    public const int GL_TEXTURE_WRAP_T = 0x2803;
    public const int GL_CLAMP_TO_EDGE = 0x812F;

    public delegate void RenderCallback(int eventId);
    public delegate void RenderCallbackWithData(int eventId, IntPtr ptr);

    [MonoPInvokeCallback(typeof(RenderCallbackWithData))]
    static void GenTexturesCallback(int count, IntPtr ptr) {
      LogErrors("clear last error");

      if (eglGetCurrentContext() == IntPtr.Zero) {
        // GL context is null; try again later.
        return;
      }

      var handle = GCHandle.FromIntPtr(ptr);
      var tcs = (TaskCompletionSource<uint[]>) handle.Target;

      if (tcs.Task.IsCompleted) {
        Debug.LogWarning($"glGenTextures task already completed. Ignoring.");
        return;
      }

      try {
        var textures = new uint[count];

        unsafe {
          fixed (uint* arrayMemory = textures) {
            glGenTextures(count, arrayMemory);
            LogErrors("glGenTextures");
          }
        }

        Debug.Log($"Created {count} OpenGL textures: [{string.Join(", ", textures)}]");

        tcs.SetResult(textures);
      } catch (Exception e) {
        tcs.SetException(e);
      }
    }

    static RenderCallbackWithData s_GenTexturesCallback = GenTexturesCallback;

    public static async Task<uint[]> GenTexturesAsync(int count) {
      if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES3) {
        throw new InvalidOperationException(
          $"This method requires the OpenGLES3 graphics backend. {SystemInfo.graphicsDeviceType} is not supported.");
      }

      var tcs = new TaskCompletionSource<uint[]>();
      var handle = GCHandle.Alloc(tcs, GCHandleType.Normal);
      var task = tcs.Task;

      using var cmd = new CommandBuffer();
      cmd.name = "Generate textures";

      cmd.IssuePluginEventAndData(
        Marshal.GetFunctionPointerForDelegate(s_GenTexturesCallback),
        count,
        GCHandle.ToIntPtr(handle));

      while (!task.IsCompleted) {
        // We call glGenTextures on the render thread, but this will fail if the gl context is null.
        // The context may be null for a frame or two when resuming the app from the Android Permissions dialog, and
        // it's common to call this method immediately after obtaining camera permission.
        Graphics.ExecuteCommandBuffer(cmd);
        await Awaitable.NextFrameAsync();
      }

      handle.Free();

      return await task;
    }

    public static void LogErrors(object context) {
      uint error;
      while ((error = glGetError()) != 0) {
        Debug.LogError($"glError ({context}): {error}");
      }
    }

    [DllImport("GLESv2", EntryPoint = "glGenTextures")]
    public static unsafe extern void glGenTextures(int textureUnit, uint* textures);

    [DllImport("GLESv3", EntryPoint = "glActiveTexture")]
    public static extern void glActiveTexture(int textureUnit);

    [DllImport("GLESv3", EntryPoint = "glBindTexture")]
    public static extern void glBindTexture(int target, uint texture);

    [DllImport("GLESv2", EntryPoint = "glGetError")]
    public static extern uint glGetError();

    [DllImport("GLESv3", EntryPoint = "glGetError")]
    public static extern void glTexParameteri(uint target, uint pname, int param);

    [DllImport("EGL")]
    public static extern IntPtr eglGetCurrentContext();
  }
}
