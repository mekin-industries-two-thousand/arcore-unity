using System.Runtime.InteropServices;
using UnityEngine;

namespace Mekin.ArCore.Interop {
  partial class PInvoke {
    [DllImport("camera2ndk")]
    public static extern ACameraManager ACameraManager_create();

    [DllImport("camera2ndk")]
    public static extern void ACameraManager_delete(ACameraManager mgr);

    [DllImport("camera2ndk")]
    public static unsafe extern CameraStatus ACameraManager_getCameraCharacteristics(ACameraManager mgr, sbyte* cameraId, out ArImageMetadata meta);

    [DllImport("camera2ndk")]
    public static extern CameraStatus ACameraMetadata_getConstEntry(ArImageMetadata meta, uint tag, out ArImageMetadata_const_entry entry);

    [DllImport("android")]
    public static extern void AHardwareBuffer_acquire(AHardwareBuffer buffer);

    [DllImport("android")]
    public static extern void AHardwareBuffer_release(AHardwareBuffer buffer);
  }

  partial interface IApi {
    ACameraManager ACameraManager_create();
    void ACameraManager_delete(ACameraManager mgr);
    unsafe CameraStatus ACameraManager_getCameraCharacteristics(ACameraManager mgr, sbyte* cameraId, out ArImageMetadata meta);
    CameraStatus ACameraMetadata_getConstEntry(ArImageMetadata meta, uint tag, out ArImageMetadata_const_entry entry);
    void AHardwareBuffer_acquire(AHardwareBuffer buffer);
    void AHardwareBuffer_release(AHardwareBuffer buffer);
  }

  partial class Native {
    public ACameraManager ACameraManager_create() => PInvoke.ACameraManager_create();
    public void ACameraManager_delete(ACameraManager mgr) => PInvoke.ACameraManager_delete(mgr);
    public unsafe CameraStatus ACameraManager_getCameraCharacteristics(ACameraManager mgr, sbyte* cameraId, out ArImageMetadata meta) => PInvoke.ACameraManager_getCameraCharacteristics(mgr, cameraId, out meta);
    public CameraStatus ACameraMetadata_getConstEntry(ArImageMetadata meta, uint tag, out ArImageMetadata_const_entry entry) => PInvoke.ACameraMetadata_getConstEntry(meta, tag, out entry);
    public void AHardwareBuffer_acquire(AHardwareBuffer buffer) => PInvoke.AHardwareBuffer_acquire(buffer);
    public void AHardwareBuffer_release(AHardwareBuffer buffer) => PInvoke.AHardwareBuffer_release(buffer);
  }

  partial class Api {
    public static IApi CreateDefaultInstance() => Application.platform == RuntimePlatform.Android
        ? new Native()
        : new Emulator();

    public static ACameraManager ACameraManager_create() => Instance.ACameraManager_create();
    public static void ACameraManager_delete(ACameraManager mgr) => Instance.ACameraManager_delete(mgr);
    public static unsafe CameraStatus ACameraManager_getCameraCharacteristics(ACameraManager mgr, sbyte* cameraId, out ArImageMetadata meta) => Instance.ACameraManager_getCameraCharacteristics(mgr, cameraId, out meta);
    public static CameraStatus ACameraMetadata_getConstEntry(ArImageMetadata meta, uint tag, out ArImageMetadata_const_entry entry) => Instance.ACameraMetadata_getConstEntry(meta, tag, out entry);
    public static void AHardwareBuffer_acquire(AHardwareBuffer buffer) => Instance.AHardwareBuffer_acquire(buffer);
    public static void AHardwareBuffer_release(AHardwareBuffer buffer) => Instance.AHardwareBuffer_release(buffer);
  }
}
