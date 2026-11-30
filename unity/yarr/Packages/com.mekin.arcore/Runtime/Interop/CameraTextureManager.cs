using System;

namespace Mekin.ArCore.Interop {
  public interface ICameraTextureManager : IDisposable {
    void OnResume(ArSession session);
    bool TryGetTextureParameters(ArSession session, ArFrame frame, out int width, out int height, out nint nativeTex);
  }
}
