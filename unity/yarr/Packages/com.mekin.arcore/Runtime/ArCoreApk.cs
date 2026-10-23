using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AOT;
using Mekin.ArCore.Interop;
using UnityEngine;
using UnityEngine.Android;
using static Mekin.ArCore.Interop.PInvoke;

namespace Mekin.ArCore {
  public static partial class ArCoreApk {
    public static ArAvailability CheckAvailability() {
      unsafe {
        CheckAvailability(Unsafe.GetJavaEnv().ToPointer(), Unsafe.GetJavaContext().ToPointer(), out var outAvailability);
        return outAvailability;
      }
    }

    public static ArStatus RequestInstall(bool userRequestedInstall, out ArInstallStatus installStatus) {
      unsafe {
        return RequestInstall(Unsafe.GetJavaEnv().ToPointer(), Unsafe.GetJavaActivity().ToPointer(),
          userRequestedInstall ? 1 : 0, out installStatus);
      }
    }

    public static ArStatus RequestInstallCustom(bool userRequestedInstall, ArInstallBehavior installBehavior,
      ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus) {
      unsafe {
        return ArCoreApk_requestInstallCustom(Unsafe.GetJavaEnv().ToPointer(), Unsafe.GetJavaActivity().ToPointer(),
          userRequestedInstall ? 1 : 0, installBehavior, messageType, out outInstallStatus);
      }
    }

    public static Task<ArAvailability> CheckAvailabilityAsync() {
      var currentActivity = AndroidApplication.currentActivity;
      if (currentActivity == null)
        return Task.FromResult(ArAvailability.UnsupportedDeviceNotCapable);

      var tcs = new TaskCompletionSource<ArAvailability>();
      var handle = GCHandle.Alloc(tcs, GCHandleType.Normal);

      using var applicatonContext = currentActivity.Call<AndroidJavaObject>("getApplicationContext");
      var globalApplicationContext = AndroidJNI.NewGlobalRef(applicatonContext.GetRawObject());

      unsafe {
        var env = Unsafe.GetJavaEnv();
        ArCoreApk_checkAvailabilityAsync(
          env: env.ToPointer(),
          applicationContext: globalApplicationContext.ToPointer(),
          callbackContext: GCHandle.ToIntPtr(handle).ToPointer(),
          callback: _availabilityCallback);
      }

      AndroidJNI.DeleteGlobalRef(globalApplicationContext);
      return tcs.Task;
    }

    [MonoPInvokeCallback(typeof(ArAvailabilityCallback))]
    static unsafe void AvailabilityCallback(void* callbackContext, ArAvailability availability) {
      var handle = GCHandle.FromIntPtr(new(callbackContext));
      try {
        ((TaskCompletionSource<ArAvailability>)handle.Target).SetResult(availability);
      } finally {
        handle.Free();
      }
    }

    static unsafe ArAvailabilityCallback _availabilityCallback = AvailabilityCallback;
  }
}
