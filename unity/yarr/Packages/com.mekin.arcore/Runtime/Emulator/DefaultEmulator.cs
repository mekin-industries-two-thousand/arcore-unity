using System;
using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public class DefaultEmulator : Emulator {
    protected ArAvailability Availability = ArAvailability.UnsupportedDeviceNotCapable;

    public override unsafe void
      ArCoreApk_checkAvailability(void* env, void* context, out ArAvailability outAvailability) {
      outAvailability = Availability;
    }

    public override unsafe void ArCoreApk_checkAvailabilityAsync(void* env, void* applicationContext,
      void* callbackContext,
      ArAvailabilityCallback callback) {
      ArCoreApk_checkAvailabilityAsync((nint) callbackContext, callback);
    }

    protected async void ArCoreApk_checkAvailabilityAsync(nint callbackContext, ArAvailabilityCallback callback) {
      try {
        // Wait a frame so that we can simulate the actual checking
        await Awaitable.NextFrameAsync();
        unsafe {
          callback((void*) callbackContext, Availability);
        }
      }
      catch (Exception e) {
        Debug.LogException(e);
      }
    }

    public override unsafe ArStatus ArSession_create(void* env, void* context, out ArSession outSessionPointer) {
      outSessionPointer = default;
      return ArStatus.ErrorFatal;
    }
  }
}
