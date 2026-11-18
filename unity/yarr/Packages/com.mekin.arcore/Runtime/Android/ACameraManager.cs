using System;
using System.IO;
using Mekin.ArCore.Interop;
using static Mekin.ArCore.Interop.PInvoke;

namespace Mekin.ArCore {
  public enum CameraStatus : int {
    Ok = 0,
    ErrorBase = -10000,
    ErrorUnknown = ErrorBase,
    ErrorInvalidParameter = ErrorBase - 1,
    ErrorCameraDisconnected = ErrorBase - 2,
    ErrorNotEnoughMemory = ErrorBase - 3,
    ErrorMetadataNotFound = ErrorBase - 4,
    ErrorCameraDevice = ErrorBase - 5,
    ErrorCameraService = ErrorBase - 6,
    ErrorSessionClosed = ErrorBase - 7,
    ErrorInvalidOperation = ErrorBase - 8,
    ErrorStreamConfigureFail = ErrorBase - 9,
    ErrorCameraInUse = ErrorBase - 10,
    ErrorMaxCameraInUse = ErrorBase - 11,
    ErrorCameraDisabled = ErrorBase - 12,
    ErrorPermissionDenied = ErrorBase - 13,
    ErrorUnsupportedOperation = ErrorBase - 14,
  }

  public readonly struct ACameraManager : IDisposable {
    readonly nint _self;
    ACameraManager(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ACameraManager FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ACameraManager other && this == other;
    public static implicit operator bool(ACameraManager value) => value._self != 0;
    public static readonly ACameraManager Null = new(0);
    public bool Equals(ACameraManager other) => _self == other._self;
    public static bool operator ==(ACameraManager lhs, ACameraManager rhs) => lhs._self == rhs._self;
    public static bool operator !=(ACameraManager lhs, ACameraManager rhs) => lhs._self != rhs._self;
    public static ACameraManager Create() => ACameraManager_create();
    public void Dispose() => ACameraManager_delete(this);

    /// <summary>
    /// Gets the camera hardware sensor orientation as mounted onto the physical device.
    /// </summary>
    /// <remarks>
    /// This value will never change for a given <paramref name="config"/>. It is typically
    /// different between the front and back cameras.
    /// </remarks>
    /// <param name="session"></param>
    /// <param name="config"></param>
    /// <returns>Returns the sensor orientation, in degrees.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    /// <exception cref="InvalidDataException"></exception>
    public unsafe int GetSensorOrientation(ArSession session, ArCameraConfig config) {
      using ArString.Scope cameraId = config.GetCameraId(session);
      var result = GetCameraCharacteristics(cameraId, out var cameraCharacteristics);

      if (result != CameraStatus.Ok) {
        throw new InvalidOperationException(
          $"Unable to get camera characteristics: {result}");
      }

      using (cameraCharacteristics) {
        const uint ACAMERA_SENSOR_ORIENTATION = 0xe000e;
        result = GetConstEntry(cameraCharacteristics, ACAMERA_SENSOR_ORIENTATION, out var entry);

        if (result != CameraStatus.Ok) {
          throw new InvalidOperationException(
            $"Unable to get ACAMERA_SENSOR_ORIENTATION from camera characteristics: {result}");
        }

        if (entry is {Type: ArImageMetadata_const_entry.DataType.Int32, Count: > 0}) {
          return *(int*) entry.Data;
        }

        throw new InvalidDataException(
          $"Invalid format for ACAMERA_SENSOR_ORIENTATION. type={entry.Type}, count={entry.Count}");
      }
    }

    public unsafe CameraStatus GetCameraCharacteristics(ArSession session, out ArImageMetadata metadata) {
      using var config = new ArCameraConfig(session);
      session.GetCameraConfig(config);
      using ArString.Scope cameraId = config.GetCameraId(session);
      return GetCameraCharacteristics(cameraId, out metadata);
    }

    public unsafe CameraStatus GetCameraCharacteristics(sbyte* cameraId, out ArImageMetadata metadata) =>
      ACameraManager_getCameraCharacteristics(this, cameraId, out metadata);

    public unsafe CameraStatus GetCameraCharacteristics(string cameraId, out ArImageMetadata metadata) {
      using (var str = new Unsafe.UnmanagedUTF8String(cameraId)) {
        return ACameraManager_getCameraCharacteristics(this, str.ToPointer(), out metadata);
      }
    }

    public static CameraStatus GetConstEntry(ArImageMetadata metadata, uint tag, out ArImageMetadata_const_entry entry)
      => ACameraMetadata_getConstEntry(metadata, tag, out entry);

    public void Free(ArImageMetadata metadata) => ACameraMetadata_free(metadata);
  }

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

    public virtual void ACameraMetadata_free(ArImageMetadata meta) { }
  }
}
