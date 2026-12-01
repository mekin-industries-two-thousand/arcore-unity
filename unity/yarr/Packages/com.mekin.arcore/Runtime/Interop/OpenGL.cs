using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using AOT;
using UnityEngine;
using UnityEngine.Rendering;

namespace Mekin.ArCore.Interop {
  public class RenderThreadUpdater : ISessionUpdater {
    readonly SemaphoreSlim _semaphore = new(0, 1);
    readonly CommandBuffer _cmdBuffer;
    readonly RenderPluginAndDataCallback _callback = OnRenderEvent;

    // Inputs to render thread work
    ArSession _session;
    ArFrame _frame;

    // Ouptut
    ArStatus _status;

    delegate void RenderPluginAndDataCallback(int eventId, nint data);

    [MonoPInvokeCallback(typeof(RenderPluginAndDataCallback))]
    static void OnRenderEvent(int eventId, nint data) {
      // Interpret the input data ptr as a GCHandle to ourselves
      if (GCHandle.FromIntPtr(data).Target is RenderThreadUpdater self) {
        self.Update();
      }
    }

    void Update() {
      _status = _session.Update(_frame);
      _semaphore.Release();
    }

    public RenderThreadUpdater() {
      _cmdBuffer = new() {
        name = "ARCore Update"
      };

      _cmdBuffer.IssuePluginEventAndData(
        callback: Marshal.GetFunctionPointerForDelegate(_callback),
        eventID: 0, // not used
        data: GCHandle.ToIntPtr(GCHandle.Alloc(this, GCHandleType.Weak)));
    }

    public ArStatus UpdateAndWaitForCompletion(ArSession session, ArFrame frame) {
      // setup
      _session = session;
      _frame = frame;

      // Enqueue update
      Graphics.ExecuteCommandBuffer(_cmdBuffer);

      // Wait for completion
      _semaphore.Wait();

      // Return result
      return _status;
    }

    public void Dispose() {
      _semaphore.Dispose();
      _cmdBuffer.Dispose();
    }
  }

  public class OpenGLCameraTextureManager : ICameraTextureManager {
    public static async Awaitable<OpenGLCameraTextureManager> CreateAsync(int textureCount) =>
      new(await OpenGL.GenTexturesAsync(textureCount));

    protected OpenGLCameraTextureManager(uint[] textures) {
      _textures = textures;
    }

    protected readonly uint[] _textures;

    public void OnResume(ArSession session) {
      session.SetCameraTextureNames(_textures);
    }

    public bool TryGetTextureParameters(ArSession session, ArFrame frame, out int width, out int height, out nint nativeTex) {
      var cameraName = frame.GetCameraTextureName(session);
      if (cameraName != 0) {
        using var camera = frame.AcquireCamera(session);
        using var intrinsics = new ArCameraIntrinsics(session);
        camera.GetTextureIntrinsics(session, intrinsics);
        intrinsics.GetImageDimensions(session, out width, out height);
        nativeTex = (nint)cameraName;

        return true;
      }

      width = height = default;
      nativeTex = default;
      return false;
    }

    ~OpenGLCameraTextureManager() => Dispose(disposing: false);

    public void Dispose() {
      Dispose(disposing: true);
      GC.SuppressFinalize(this);
    }

    protected void Dispose(bool disposing) {
      // todo(tim): glDeleteTextures
    }
  }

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

      var handle = GCHandle.FromIntPtr(ptr);
      try {
        var textures = new uint[count];

        unsafe {
          fixed (uint* arrayMemory = textures) {
            glGenTextures(count, arrayMemory); LogErrors("glGenTextures");
          }
        }

        ((TaskCompletionSource<uint[]>)handle.Target).SetResult(textures);
      } finally {
        handle.Free();
      }
    }

    static RenderCallbackWithData s_GenTexturesCallback = GenTexturesCallback;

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
