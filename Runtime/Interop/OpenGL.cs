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

    public delegate void RenderCallbackWithData(int eventId, IntPtr ptr);

    [MonoPInvokeCallback(typeof(RenderCallbackWithData))]
    static void GenTexturesCallback(int count, IntPtr ptr) {
      LogErrors("clear last error");

      if (eglGetCurrentContext() == IntPtr.Zero) {
        // GL context is null; try again later.
        return;
      }

      var handle = GCHandle.FromIntPtr(ptr);
      if (handle.Target is TaskCompletionSource<uint[]> tcs) {
        if (tcs.Task.IsCompleted) {
          // Can happen in normal operation if this call was scheduled before the previous completed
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
      } else {
        Debug.LogError($"Expected handle type TaskCompletionSource<uint[]> but was {(handle.Target != null ? handle.Target.GetType() : "(null)")}");
      }
    }

    [MonoPInvokeCallback(typeof(RenderCallbackWithData))]
    static void DeleteTexturesCallback(int eventId, IntPtr ptr) {
      var handle = GCHandle.FromIntPtr(ptr);
      try {
        if (handle.Target is uint[] textures) {
          unsafe {
            fixed (uint* texturesPtr = textures) {
              glDeleteTextures(textures.Length, texturesPtr);
              LogErrors("glDeleteTextures");
            }
          }

          Debug.Log($"Deleted textures: [{string.Join(", ", textures)}]");
        }
      } catch (Exception e) {
        Debug.LogException(e);
      } finally {
        handle.Free();
      }
    }

    static RenderCallbackWithData s_GenTexturesCallback = GenTexturesCallback;

    [MonoPInvokeCallback(typeof(RenderCallbackWithData))]
    static void RenderThreadCallback(int eventId, IntPtr ptr) {
      var handle = GCHandle.FromIntPtr(ptr);
      try {
        if (handle.Target is Action<int> action) {
          action(eventId);
        } else {
          Debug.LogError(
            $"Expected handle of type Action<int> but was {(handle.Target != null ? handle.Target.GetType() : "(null)")}");
        }
      } catch (Exception e) {
        Debug.LogException(e);
      } finally {
        handle.Free();
      }
    }

    static RenderCallbackWithData s_RenderThreadCallback = RenderThreadCallback;

    public static async Task<uint[]> GenTexturesAsync(int count) {
      if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES3) {
        throw new InvalidOperationException(
          $"This method requires the OpenGLES3 graphics API. {SystemInfo.graphicsDeviceType} is not supported.");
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

    static RenderCallbackWithData s_DeleteTexturesCallback = DeleteTexturesCallback;

    public static void DeleteTextures(uint[] textures) {
      using var cmd = new CommandBuffer();
      cmd.name = "Delete textures";

      // Fire and forget
      cmd.IssuePluginEventAndData(
        Marshal.GetFunctionPointerForDelegate(s_DeleteTexturesCallback),
        0,
        GCHandle.ToIntPtr(GCHandle.Alloc(textures, GCHandleType.Normal)));
      Graphics.ExecuteCommandBuffer(cmd);
    }

    public static void ExecuteOnRenderThread(Action<int> callback, int eventId) {
      using var cmd = new CommandBuffer();
      cmd.name = "Mekin";

      // Fire and forget
      cmd.IssuePluginEventAndData(
        Marshal.GetFunctionPointerForDelegate(s_RenderThreadCallback),
        eventId,
        GCHandle.ToIntPtr(GCHandle.Alloc(callback, GCHandleType.Normal)));
      Graphics.ExecuteCommandBuffer(cmd);
    }

    public static void LogErrors(object context) {
      uint error;
      while ((error = glGetError()) != 0) {
        Debug.LogError($"glError ({context}): {error}");
      }
    }

    [DllImport("GLESv2")]
    public static unsafe extern void glGenTextures(int n, uint* textures);

    [DllImport("GLESv2")]
    public static unsafe extern void glDeleteTextures(int n, uint* textures);

    [DllImport("GLESv3")]
    public static extern void glActiveTexture(uint texture);

    [DllImport("GLESv3")]
    public static extern void glBindTexture(uint target, uint texture);

    [DllImport("GLESv2")]
    public static extern uint glGetError();

    [DllImport("GLESv3")]
    public static extern void glTexParameteri(uint target, uint pname, int param);

    [DllImport("EGL")]
    public static extern IntPtr eglGetCurrentContext();
  }
}
