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
    static void CallbackWrapper(int eventId, IntPtr ptr) {
      var handle = GCHandle.FromIntPtr(ptr);
      var callback = handle.Target as Action<int>;
      try {
        callback(eventId);
      } finally {
        handle.Free();
      }
    }

    [MonoPInvokeCallback(typeof(RenderCallbackWithData))]
    static void GenTexturesCallback(int count, IntPtr ptr) {
      LogErrors("clear last error");

      var handle = GCHandle.FromIntPtr(ptr);
      try {
        var tcs = handle.Target as TaskCompletionSource<uint[]>;
        var textures = new uint[count];

        unsafe {
          fixed (uint* arrayMemory = textures) {
            glGenTextures(count, arrayMemory); LogErrors("glGenTextures");
          }
        }

        // todo(tim): is this necessary?
        foreach (var texture in textures) {
          // Set up initial OES filtering states immediately while we have the context
          glBindTexture(target: GL_TEXTURE_EXTERNAL_OES, texture); LogErrors("glBindTexture (texture)");
          glTexParameteri(target: GL_TEXTURE_EXTERNAL_OES, pname: GL_TEXTURE_MIN_FILTER, param: GL_LINEAR); LogErrors("glTexParameteri (GL_TEXTURE_MIN_FILTER)");
          glTexParameteri(target: GL_TEXTURE_EXTERNAL_OES, pname: GL_TEXTURE_MAG_FILTER, param: GL_LINEAR); LogErrors("glTexParameteri (GL_TEXTURE_MAG_FILTER)");
          glTexParameteri(target: GL_TEXTURE_EXTERNAL_OES, pname: GL_TEXTURE_WRAP_S, param: GL_CLAMP_TO_EDGE); LogErrors("glTexParameteri (GL_TEXTURE_WRAP_S)");
          glTexParameteri(target: GL_TEXTURE_EXTERNAL_OES, pname: GL_TEXTURE_WRAP_T, param: GL_CLAMP_TO_EDGE); LogErrors("glTexParameteri (GL_TEXTURE_WRAP_T)");
          glBindTexture(target: GL_TEXTURE_EXTERNAL_OES, texture: 0); LogErrors("glBindTexture(0)");
        }

        tcs.SetResult(textures);
      } finally {
        handle.Free();
      }
    }

    static RenderCallbackWithData s_GenTexturesCallback = GenTexturesCallback;
    static RenderCallbackWithData s_CallbackWrapper = CallbackWrapper;

    public static void EnqueueOnRenderThread(Action<int> callback, int eventId) {
      var handle = GCHandle.Alloc(callback);
      using var cmd = new CommandBuffer();
      cmd.IssuePluginEventAndData(
        Marshal.GetFunctionPointerForDelegate(s_CallbackWrapper),
        eventId,
        GCHandle.ToIntPtr(handle));
      Graphics.ExecuteCommandBuffer(cmd);
    }

    public static Task<uint[]> GenTexturesAsync(int count) {
      var tcs = new TaskCompletionSource<uint[]>();
      var handle = GCHandle.Alloc(tcs);

      using (var cmd = new CommandBuffer()) {
        cmd.IssuePluginEventAndData(
          Marshal.GetFunctionPointerForDelegate(s_GenTexturesCallback),
          count,
          GCHandle.ToIntPtr(handle));
        Graphics.ExecuteCommandBuffer(cmd);
      }

      return tcs.Task;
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
  }
}
