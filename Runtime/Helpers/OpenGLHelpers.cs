using System;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using Mekin.ArCore.Interop;
using UnityEngine;
using UnityEngine.Rendering;

namespace Mekin.ArCore {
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
    protected readonly uint[] _textures;

    public static async Awaitable<OpenGLCameraTextureManager> CreateAsync(int textureCount) =>
      new(await OpenGL.GenTexturesAsync(textureCount));

    protected OpenGLCameraTextureManager(uint[] textures) {
      _textures = textures;
    }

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

    public void Dispose() {
      Dispose(disposing: true);
      GC.SuppressFinalize(this);
    }

    ~OpenGLCameraTextureManager() => Dispose(disposing: false);

    protected virtual void Dispose(bool disposing) {
      if (disposing) {
        if (_textures == null) return;
        OpenGL.ExecuteOnRenderThread(_ => {
          unsafe {
            fixed (uint* ptr = _textures) {
              OpenGL.glDeleteTextures(_textures.Length, ptr);
              OpenGL.LogErrors("glDeleteTextures");
            }
          }

          Debug.Log($"Deleted textures: [{string.Join(", ", _textures)}]");
        }, 0);
      } else {
        Debug.LogError($"{nameof(OpenGLCameraTextureManager)} not disposed. Leaked {_textures?.Length ?? 0} textures.");
      }
    }
  }
}
