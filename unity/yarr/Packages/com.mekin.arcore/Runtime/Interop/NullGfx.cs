using System;

namespace Mekin.ArCore.Interop {
  public class NullCameraTextureManager : ICameraTextureManager {
    bool ICameraTextureManager.TryGetTextureParameters(ArSession session, ArFrame frame, out int width, out int height, out nint nativeTex) {
      width = height = default;
      nativeTex = default;
      return false;
    }

    void ICameraTextureManager.OnResume(ArSession session) { }

    void IDisposable.Dispose() { }
  }
}
