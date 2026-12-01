using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AOT;
using UnityEngine;
using UnityEngine.Android;
using static Mekin.ArCore.Interop.Api;

namespace Mekin.ArCore.Interop {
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

    public static async Awaitable<ArStatus> RequestInstallAsync() {
      var status = RequestInstall(userRequestedInstall: true, out var installStatus);

      while (status.Success() && installStatus == ArInstallStatus.InstallRequested) {
        await Awaitable.NextFrameAsync();
        status = RequestInstall(userRequestedInstall: false, out installStatus);
      }

      return status;
    }

    public static ArStatus RequestInstallCustom(bool userRequestedInstall, ArInstallBehavior installBehavior,
      ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus) {
      unsafe {
        return ArCoreApk_requestInstallCustom(Unsafe.GetJavaEnv().ToPointer(), Unsafe.GetJavaActivity().ToPointer(),
          userRequestedInstall ? 1 : 0, installBehavior, messageType, out outInstallStatus);
      }
    }

    public static async Awaitable<ArStatus> RequestInstallAsync(ArInstallBehavior installBehavior,
      ArInstallUserMessageType messageType) {
      var status = RequestInstallCustom(userRequestedInstall: true, installBehavior, messageType, out var installStatus);

      while (status.Success() && installStatus == ArInstallStatus.InstallRequested) {
        await Awaitable.NextFrameAsync();
        status = RequestInstallCustom(userRequestedInstall: false, installBehavior, messageType, out installStatus);
      }

      return status;
    }

    public static Task<ArAvailability> CheckAvailabilityAsync() {
      var tcs = new TaskCompletionSource<ArAvailability>();
      var handle = GCHandle.Alloc(tcs, GCHandleType.Normal);

      var globalApplicationContext = IntPtr.Zero;

      unsafe {
        var env = Unsafe.GetJavaEnv().ToPointer();
        void* applicationContext = null;

        var currentActivity = AndroidApplication.currentActivity;
        if (currentActivity != null) {
          using var javaAppContext = currentActivity.Call<AndroidJavaObject>("getApplicationContext");
          globalApplicationContext = AndroidJNI.NewGlobalRef(javaAppContext.GetRawObject());
          applicationContext = globalApplicationContext.ToPointer();
        }

        CheckAvailabilityAsync(
          env: env,
          applicationContext: applicationContext,
          callbackContext: GCHandle.ToIntPtr(handle).ToPointer(),
          callback: _availabilityCallback);
      }

      if (globalApplicationContext != IntPtr.Zero) {
        AndroidJNI.DeleteGlobalRef(globalApplicationContext);
      }

      return tcs.Task;
    }

    [MonoPInvokeCallback(typeof(ArAvailabilityCallback))]
    static unsafe void AvailabilityCallback(void* callbackContext, ArAvailability availability) {
      var handle = GCHandle.FromIntPtr(new(callbackContext));
      var tcs = (TaskCompletionSource<ArAvailability>)handle.Target;
      handle.Free();
      tcs.SetResult(availability);
    }

    static unsafe ArAvailabilityCallback _availabilityCallback = AvailabilityCallback;
  }
}
