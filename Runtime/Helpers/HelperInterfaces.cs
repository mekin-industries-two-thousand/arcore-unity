using System;
using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public interface ICameraTextureManager : IDisposable {
    void OnResume(ArSession session);
    bool TryGetTextureParameters(ArSession session, ArFrame frame, out int width, out int height, out nint nativeTex);
  }

  public interface ISessionUpdater : IDisposable {
    ArStatus UpdateAndWaitForCompletion(ArSession session, ArFrame frame);
  }

  public interface IPassthroughRenderer : IDisposable {
    void UpdateTextureParameters(int width, int height, IntPtr nativeTex, in Matrix4x4 displayTransform);
  }

  public class NullUpdater : ISessionUpdater {
    void IDisposable.Dispose() { }

    ArStatus ISessionUpdater.UpdateAndWaitForCompletion(ArSession session, ArFrame frame) =>
      ArStatus.ErrorSessionUnsupported;
  }

  public class NullCameraTextureManager : ICameraTextureManager {
    bool ICameraTextureManager.TryGetTextureParameters(ArSession session, ArFrame frame, out int width, out int height,
      out nint nativeTex) {
      width = height = default;
      nativeTex = default;
      return false;
    }

    void ICameraTextureManager.OnResume(ArSession session) { }

    void IDisposable.Dispose() { }
  }
}
