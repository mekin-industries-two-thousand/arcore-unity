using System;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using UnityEngine;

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
    public async Awaitable<ArFutureState> WhenNotPendingAsync(ArSession session, CancellationToken cancellationToken = default) {
      var futureState = GetState(session);
      while (futureState == ArFutureState.Pending) {
        if (cancellationToken.IsCancellationRequested && Cancel(session)) {
          throw new OperationCanceledException(cancellationToken);
        }

        await Awaitable.NextFrameAsync();
        futureState = GetState(session);
      }

      return futureState;
    }
  }

  partial struct ArSession {
    public Awaitable<ArAnchor> ResolveAndAcquireCloudAnchorAsync(string cloudAnchorId, CancellationToken cancellationToken) {
      var acs = new AwaitableCompletionSource<ArAnchor>();
      if (cancellationToken.IsCancellationRequested) {
        acs.SetException(new OperationCanceledException(cancellationToken));
        return acs.Awaitable;
      }

      unsafe {
        var status = ResolveCloudAnchorAsync(cloudAnchorId, null, null, out var future);
        if (status != ArStatus.Success) {
          acs.SetException(new ArOperationFailedException(status, "Failed to resolve cloud anchor."));
          return acs.Awaitable;
        }

        return ResolveCloudAnchorAsync(future, cancellationToken);
      }
    }

    [MonoPInvokeCallback(typeof(ArResolveCloudAnchorCallback))]
    static unsafe void ResolveCloudAnchorCallback(void* context, ArAnchor anchor, ArCloudAnchorState cloudAnchorState) {
      var handle = GCHandle.FromIntPtr(new(context));
      try {
        var acs = (AwaitableCompletionSource<ArAnchor>)handle.Target;
        if (cloudAnchorState != ArCloudAnchorState.Success) {
          acs.SetException(new ArCloudAnchorException(cloudAnchorState, "Failed to resolve cloud anchor."));
        } else {
          acs.SetResult(anchor);
        }
      } finally {
        handle.Free();
      }
    }

    static readonly unsafe ArResolveCloudAnchorCallback _resolveCloudAnchorCallback = ResolveCloudAnchorCallback;

    public Awaitable<ArAnchor> ResolveAndAcquireCloudAnchorAsync(string cloudAnchorId) {
      unsafe {
        var acs = new AwaitableCompletionSource<ArAnchor>();
        var handle = GCHandle.Alloc(acs, GCHandleType.Normal);
        var status = ResolveCloudAnchorAsync(cloudAnchorId, GCHandle.ToIntPtr(handle).ToPointer(),
          _resolveCloudAnchorCallback, out _);

        if (status != ArStatus.Success) {
          handle.Free();
          acs.SetException(new ArOperationFailedException(status, "Failed to resolve cloud anchor."));
        }

        return acs.Awaitable;
      }
    }

    async Awaitable<ArAnchor> ResolveCloudAnchorAsync(ArResolveCloudAnchorFuture future, CancellationToken cancellationToken) {
      await ((ArFuture) future).WhenNotPendingAsync(this, cancellationToken);

      future.GetResultCloudAnchorState(this)
        .OrThrow("Failed to resolve cloud anchor.");

      return future.AcquireResultAnchor(this);
    }

    public Awaitable<string> HostCloudAnchorAsync(ArAnchor anchor, int ttlDays) {
      unsafe {
        var acs = new AwaitableCompletionSource<string>();
        var handle = GCHandle.Alloc(acs, GCHandleType.Normal);
        var status = HostCloudAnchorAsync(anchor, ttlDays, GCHandle.ToIntPtr(handle).ToPointer(),
          _hostCloudAnchorCallback, out _);

        if (status != ArStatus.Success) {
          handle.Free();
          acs.SetException(new ArOperationFailedException(status, "Failed to host cloud anchor."));
        }

        return acs.Awaitable;
      }
    }

    [MonoPInvokeCallback(typeof(ArHostCloudAnchorCallback))]
    static unsafe void HostCloudAnchorCallback(void* context, sbyte* cloudAnchorId, ArCloudAnchorState cloudAnchorState) {
      var handle = GCHandle.FromIntPtr(new(context));
      try {
        var acs = (AwaitableCompletionSource<string>)handle.Target;
        if (cloudAnchorState != ArCloudAnchorState.Success) {
          acs.SetException(new ArCloudAnchorException(cloudAnchorState, "Failed to resolve cloud anchor."));
        } else {
          acs.SetResult(Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(cloudAnchorId));
        }
      } finally {
        handle.Free();
      }
    }

    static unsafe ArHostCloudAnchorCallback _hostCloudAnchorCallback = HostCloudAnchorCallback;

    public Awaitable<string> HostCloudAnchorAsync(ArAnchor anchor, int ttlDays, CancellationToken cancellationToken) {
      var acs = new AwaitableCompletionSource<string>();
      if (cancellationToken.IsCancellationRequested) {
        acs.SetException(new OperationCanceledException(cancellationToken));
        return acs.Awaitable;
      }

      unsafe {
        var status = HostCloudAnchorAsync(anchor, ttlDays, null, null, out var future);
        if (status != ArStatus.Success) {
          acs.SetException(new ArOperationFailedException(status, "Failed to host cloud anchor."));
          return acs.Awaitable;
        }

        return HostCloudAnchorAsync(future, cancellationToken);
      }
    }

    async Awaitable<string> HostCloudAnchorAsync(ArHostCloudAnchorFuture future, CancellationToken cancellationToken) {
      await ((ArFuture) future).WhenNotPendingAsync(this, cancellationToken);

      future.GetResultCloudAnchorState(this)
        .OrThrow("Failed to resolve cloud anchor.");

      unsafe {
        return Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(future.AcquireResultCloudAnchorId(this));
      }
    }
  }
}
