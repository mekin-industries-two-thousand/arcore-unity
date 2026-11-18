using System.Runtime.InteropServices;

namespace Mekin.ArCore.Interop {
  partial class PInvoke {
#if UNITY_ANDROID && !UNITY_EDITOR
    [DllImport("camera2ndk")]
    public static extern ACameraManager ACameraManager_create();

    [DllImport("camera2ndk")]
    public static extern void ACameraManager_delete(ACameraManager mgr);

    [DllImport("camera2ndk")]
    public static unsafe extern CameraStatus ACameraManager_getCameraCharacteristics(ACameraManager mgr, sbyte* cameraId,
      out ArImageMetadata meta);

    [DllImport("camera2ndk")]
    public static extern CameraStatus ACameraMetadata_getConstEntry(ArImageMetadata meta, uint tag,
      out ArImageMetadata_const_entry entry);

    [DllImport("camera2ndk")]
    public static extern void ACameraMetadata_free(ArImageMetadata meta);

    [DllImport("android")]
    public static extern void AHardwareBuffer_acquire(AHardwareBuffer buffer);

    [DllImport("android")]
    public static extern void AHardwareBuffer_release(AHardwareBuffer buffer);
#else
    public static ACameraManager ACameraManager_create() => Emulator.Instance.ACameraManager_create();

    public static void ACameraManager_delete(ACameraManager mgr) => Emulator.Instance.ACameraManager_delete(mgr);

    public static unsafe CameraStatus ACameraManager_getCameraCharacteristics(ACameraManager mgr, sbyte* cameraId, out ArImageMetadata meta) => Emulator.Instance.ACameraManager_getCameraCharacteristics(mgr, cameraId, out meta);

    public static CameraStatus ACameraMetadata_getConstEntry(ArImageMetadata meta, uint tag, out ArImageMetadata_const_entry entry) => Emulator.Instance.ACameraMetadata_getConstEntry(meta, tag, out entry);

    public static void ACameraMetadata_free(ArImageMetadata meta) => Emulator.Instance.ACameraMetadata_free(meta);

    public static void AHardwareBuffer_acquire(AHardwareBuffer buffer) => Emulator.Instance.AHardwareBuffer_acquire(buffer);

    public static void AHardwareBuffer_release(AHardwareBuffer buffer) => Emulator.Instance.AHardwareBuffer_release(buffer);
#endif
  }
}
