using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using AOT;
using UnityEngine;
using UnityEngine.Android;

namespace Mekin.ArCore.Interop {
  public class ArException<T> : Exception where T : unmanaged, Enum {
    public readonly T Error;
    readonly string _message;

    public ArException(T error, string message = null) {
      Error = error;
      _message = message;
    }

    public override string Message => string.IsNullOrEmpty(_message) ? Error.ToString() : $"{_message}: {Error}";
  }

  public static partial class Extensions {
    public static ArStatus OrThrow(this ArStatus status, string message = null)
      => status.Error()
        ? throw new ArOperationFailedException(status, message)
        : status;

    public static ArCloudAnchorState OrThrow(this ArCloudAnchorState cloudAnchorState, string message = "")
      => cloudAnchorState != ArCloudAnchorState.Success
        ? throw new ArCloudAnchorException(cloudAnchorState, message)
        : cloudAnchorState;
  }

  public class ArOperationFailedException : ArException<ArStatus> {
    public ArOperationFailedException(ArStatus error, string message = null) : base(error, message) { }
  }

  public class ArCloudAnchorException : ArException<ArCloudAnchorState> {
    public ArCloudAnchorException(ArCloudAnchorState error, string message = null) : base(error, message) { }
  }

  public class ArTerrainAnchorException : ArException<ArTerrainAnchorState> {
    public ArTerrainAnchorException(ArTerrainAnchorState error, string message = null) : base(error, message) { }
  }

  public class ArRooftopAnchorException : ArException<ArRooftopAnchorState> {
    public ArRooftopAnchorException(ArRooftopAnchorState error, string message = null) : base(error, message) { }
  }

  partial struct ArFuture {
    public async Task<ArFutureState> WhenNotPendingAsync(ArSession session, CancellationToken cancellationToken = default) {
      var futureState = GetState(session);
      while (futureState == ArFutureState.Pending) {
        if (cancellationToken.IsCancellationRequested && Cancel(session)) {
          throw new OperationCanceledException();
        }

        await Awaitable.NextFrameAsync();
        futureState = GetState(session);
      }

      return futureState;
    }
  }

  partial struct ArSession {
    public Task<ArAnchor> ResolveAndAcquireCloudAnchorAsync(string cloudAnchorId, CancellationToken cancellationToken) {
      if (cancellationToken.IsCancellationRequested) {
        return Task.FromCanceled<ArAnchor>(cancellationToken);
      }

      unsafe {
        var status = ResolveCloudAnchorAsync(cloudAnchorId, null, null, out var future);
        if (status != ArStatus.Success) {
          return Task.FromException<ArAnchor>(new ArOperationFailedException(status,
            "Failed to resolve cloud anchor."));
        }

        return ResolveCloudAnchorAsync(future, cancellationToken);
      }
    }

    [MonoPInvokeCallback(typeof(ArResolveCloudAnchorCallback))]
    static unsafe void ResolveCloudAnchorCallback(void* context, ArAnchor anchor, ArCloudAnchorState cloudAnchorState) {
      var handle = GCHandle.FromIntPtr(new(context));
      try {
        var tcs = (TaskCompletionSource<ArAnchor>)handle.Target;
        if (cloudAnchorState != ArCloudAnchorState.Success) {
          tcs.SetException(new ArCloudAnchorException(cloudAnchorState, "Failed to resolve cloud anchor."));
        } else {
          tcs.SetResult(anchor);
        }
      } finally {
        handle.Free();
      }
    }

    static readonly unsafe ArResolveCloudAnchorCallback _resolveCloudAnchorCallback = ResolveCloudAnchorCallback;

    public Task<ArAnchor> ResolveAndAcquireCloudAnchorAsync(string cloudAnchorId) {
      unsafe {
        var tcs = new TaskCompletionSource<ArAnchor>();
        var handle = GCHandle.Alloc(tcs, GCHandleType.Normal);
        var status = ResolveCloudAnchorAsync(cloudAnchorId, GCHandle.ToIntPtr(handle).ToPointer(),
          _resolveCloudAnchorCallback, out _);

        if (status != ArStatus.Success) {
          handle.Free();
          return Task.FromException<ArAnchor>(new ArOperationFailedException(status, "Failed to resolve cloud anchor."));
        }

        return tcs.Task;
      }
    }

    async Task<ArAnchor> ResolveCloudAnchorAsync(ArResolveCloudAnchorFuture future, CancellationToken cancellationToken) {
      await ((ArFuture) future).WhenNotPendingAsync(this, cancellationToken);

      future.GetResultCloudAnchorState(this)
        .OrThrow("Failed to resolve cloud anchor.");

      return future.AcquireResultAnchor(this);
    }

    public Task<string> HostCloudAnchorAsync(ArAnchor anchor, int ttlDays) {
      unsafe {
        var tcs = new TaskCompletionSource<string>();
        var handle = GCHandle.Alloc(tcs, GCHandleType.Normal);
        var status = HostCloudAnchorAsync(anchor, ttlDays, GCHandle.ToIntPtr(handle).ToPointer(),
          _hostCloudAnchorCallback, out _);

        if (status != ArStatus.Success) {
          handle.Free();
          return Task.FromException<string>(new ArOperationFailedException(status,
            "Failed to host cloud anchor."));
        }

        return tcs.Task;
      }
    }

    [MonoPInvokeCallback(typeof(ArHostCloudAnchorCallback))]
    static unsafe void HostCloudAnchorCallback(void* context, sbyte* cloudAnchorId, ArCloudAnchorState cloudAnchorState) {
      var handle = GCHandle.FromIntPtr(new(context));
      try {
        var tcs = (TaskCompletionSource<string>)handle.Target;
        if (cloudAnchorState != ArCloudAnchorState.Success) {
          tcs.SetException(new ArCloudAnchorException(cloudAnchorState, "Failed to resolve cloud anchor."));
        } else {
          tcs.SetResult(Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(cloudAnchorId));
        }
      } finally {
        handle.Free();
      }
    }

    static unsafe ArHostCloudAnchorCallback _hostCloudAnchorCallback = HostCloudAnchorCallback;

    public Task<string> HostCloudAnchorAsync(ArAnchor anchor, int ttlDays, CancellationToken cancellationToken) {
      if (cancellationToken.IsCancellationRequested) {
        return Task.FromCanceled<string>(cancellationToken);
      }

      unsafe {
        var status = HostCloudAnchorAsync(anchor, ttlDays, null, null, out var future);
        if (status != ArStatus.Success) {
          return Task.FromException<string>(new ArOperationFailedException(status, "Failed to host cloud anchor."));
        }

        return HostCloudAnchorAsync(future, cancellationToken);
      }
    }

    async Task<string> HostCloudAnchorAsync(ArHostCloudAnchorFuture future, CancellationToken cancellationToken) {
      await ((ArFuture) future).WhenNotPendingAsync(this, cancellationToken);

      future.GetResultCloudAnchorState(this)
        .OrThrow("Failed to resolve cloud anchor.");

      unsafe {
        return Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(future.AcquireResultCloudAnchorId(this));
      }
    }
  }

  public enum PermissionStatus {
    None,
    Granted,
    Denied,
    RequestDismissed,
  }

  /// <summary>
  /// This permission manager turns Unity's <see cref="PermissionCallbacks"/> object into an async/await API.
  /// </summary>
  /// <remarks>
  /// This utility is provided for convenience. Note that you should generally handle all callbacks by a centralized
  /// system rather than relying on multiple third-party plugins to manage them for you. This is because Android only
  /// allows a single in-flight permission request; if an app makes multiple permission requests in rapid succession,
  /// some may be ignored entirely, and will never invoke the relevant callback.
  /// </remarks>
  public class AsyncPermissionManager {
    // This is Unity's mechanism for providing the result of the permission request
    PermissionCallbacks _callbacks = new();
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

      _tcs = new TaskCompletionSource<PermissionStatus>();
      Permission.RequestUserPermission(permission, _callbacks);
      return _tcs.Task;
    }
  }
}
