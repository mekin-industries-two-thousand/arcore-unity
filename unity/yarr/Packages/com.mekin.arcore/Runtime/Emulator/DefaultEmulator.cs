namespace Mekin.ArCore {
  public class DefaultEmulator : Emulator {
    public override unsafe void
      ArCoreApk_checkAvailability(void* env, void* context, out ArAvailability outAvailability) {
      outAvailability = ArAvailability.UnsupportedDeviceNotCapable;
    }

    public override unsafe ArStatus ArSession_create(void* env, void* context, out ArSession outSessionPointer) {
      outSessionPointer = default;
      return ArStatus.ErrorFatal;
    }
  }
}
