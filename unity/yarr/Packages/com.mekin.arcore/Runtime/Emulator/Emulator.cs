using Mekin.ArCore.Interop;

namespace Mekin.ArCore {
  partial class Emulator {
    public virtual ACameraManager ACameraManager_create() => new();

    public virtual void ACameraManager_delete(ACameraManager mgr) { }

    public virtual unsafe CameraStatus ACameraManager_getCameraCharacteristics(ACameraManager mgr,
      sbyte* cameraId,
      out ArImageMetadata meta) {
      meta = default;
      return default;
    }

    public virtual CameraStatus ACameraMetadata_getConstEntry(ArImageMetadata meta, uint tag,
      out ArImageMetadata_const_entry entry) {
      entry = default;
      return default;
    }

    public virtual void AHardwareBuffer_acquire(AHardwareBuffer buffer) { }

    public virtual void AHardwareBuffer_release(AHardwareBuffer buffer) { }
  }
}
