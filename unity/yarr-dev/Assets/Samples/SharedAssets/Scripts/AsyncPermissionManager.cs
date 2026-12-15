using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Android;

namespace MekinARCoreSamples {
  public enum PermissionStatus {
    None,
    Granted,
    Denied,
    RequestDismissed,
  }

  /// <summary>
  /// This utility turns Unity's <see cref="PermissionCallbacks"/> object into an async / await API.
  /// </summary>
  /// <remarks>
  /// This utility is provided for convenience for the samples. You should generally handle all callbacks by a
  /// centralized system rather than relying on multiple third-party plugins to manage them for you.
  ///
  /// This is because Android only allows a single in-flight permission request; if an app makes multiple permission
  /// requests in rapid succession, some may be ignored entirely, and will never invoke the relevant callback.
  /// </remarks>
  public class AsyncPermissionManager {
    PermissionCallbacks _callbacks = new(); // Unity's mechanism for providing the result of the permission request
    TaskCompletionSource<PermissionStatus> _tcs;

    void SetResult(PermissionStatus status) {
      var tcs = _tcs;
      _tcs = null;
      tcs.SetResult(status);
    }

    void PermissionDenied(string permission) => SetResult(PermissionStatus.Denied);
    void PermissionGranted(string permission) => SetResult(PermissionStatus.Granted);
    void PermissionRequestDismissed(string permission) => SetResult(PermissionStatus.RequestDismissed);

    public AsyncPermissionManager() {
      _callbacks.PermissionGranted += PermissionGranted;
      _callbacks.PermissionDenied += PermissionDenied;
      _callbacks.PermissionRequestDismissed += PermissionRequestDismissed;
    }

    public Task<PermissionStatus> RequestPermissionAsync(string permission) {
      if (_tcs != null)
        throw new InvalidOperationException($"A request is already pending.");

      _tcs = new();
      Permission.RequestUserPermission(permission, _callbacks);
      return _tcs.Task;
    }

    public static void OpenAppSettings() {
      using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
      using var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
      var packageName = activity.Call<string>("getPackageName");

      using var uriClass = new AndroidJavaClass("android.net.Uri");
      using var uri = uriClass.CallStatic<AndroidJavaObject>("parse", "package:" + packageName);
      using var intent = new AndroidJavaObject("android.content.Intent",
        "android.settings.APPLICATION_DETAILS_SETTINGS", uri);

      activity.Call("startActivity", intent);
    }
  }
}
