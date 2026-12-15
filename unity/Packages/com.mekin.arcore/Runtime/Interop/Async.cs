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
    public async Awaitable<ArFutureState> WaitForCompletionAsync(ArSession session, CancellationToken cancellationToken = default) {
      var futureState = GetState(session);
      while (futureState == ArFutureState.Pending) {
        if (cancellationToken.IsCancellationRequested && Cancel(session)) {
          throw new OperationCanceledException(cancellationToken);
        }

        // ReSharper disable once MethodSupportsCancellation
        await Awaitable.NextFrameAsync(); // don't use cancellationToken here; we want to cancel the operation, not the
                                          // wait for the next frame.
        futureState = GetState(session);
      }

      return futureState;
    }
  }

  partial struct ArSession {
    public Awaitable<ArAnchor> ResolveAndAcquireCloudAnchorAsync(string cloudAnchorId, CancellationToken cancellationToken) {
      var acs = new AwaitableCompletionSource<ArAnchor>();
      if (cancellationToken.IsCancellationRequested) {
        throw new OperationCanceledException(cancellationToken);
      }

      unsafe {
        var status = ResolveCloudAnchorAsync(cloudAnchorId, null, null, out var future);
        if (status != ArStatus.Success) {
          throw new ArOperationFailedException(status, "Failed to resolve cloud anchor.");
        }

        return ResolveCloudAnchorAsync(future, cancellationToken);
      }
    }

    [MonoPInvokeCallback(typeof(ArResolveCloudAnchorCallback))]
    static unsafe void ResolveCloudAnchorCallback(void* context, ArAnchor anchor, ArCloudAnchorState cloudAnchorState) {
      var handle = GCHandle.FromIntPtr(new(context));
      var acs = (AwaitableCompletionSource<ArAnchor>)handle.Target;

      if (cloudAnchorState != ArCloudAnchorState.Success) {
        acs.SetException(new ArCloudAnchorException(cloudAnchorState, "Failed to resolve cloud anchor"));
      } else {
        acs.SetResult(anchor);
      }
    }

    static readonly unsafe ArResolveCloudAnchorCallback _resolveCloudAnchorCallback = ResolveCloudAnchorCallback;

    public async Awaitable<ArAnchor> ResolveAndAcquireCloudAnchorAsync(string cloudAnchorId) {
      var acs = new AwaitableCompletionSource<ArAnchor>();
      var handle = GCHandle.Alloc(acs, GCHandleType.Normal);

      try {
        ArStatus status;
        unsafe {
          status = ResolveCloudAnchorAsync(cloudAnchorId, GCHandle.ToIntPtr(handle).ToPointer(),
            _resolveCloudAnchorCallback, out _);
        }

        if (status != ArStatus.Success) {
          throw new ArOperationFailedException(status, "Failed to resolve cloud anchor");
        }

        return await acs.Awaitable;
      } finally {
        handle.Free();
      }
    }

    async Awaitable<ArAnchor> ResolveCloudAnchorAsync(ArResolveCloudAnchorFuture future, CancellationToken cancellationToken) {
      await ((ArFuture) future).WaitForCompletionAsync(this, cancellationToken);

      future.GetResultCloudAnchorState(this)
        .OrThrow("Failed to resolve cloud anchor.");

      return future.AcquireResultAnchor(this);
    }

    public async Awaitable<string> HostCloudAnchorAsync(ArAnchor anchor, int ttlDays) {
      var acs = new AwaitableCompletionSource<string>();
      var handle = GCHandle.Alloc(acs, GCHandleType.Normal);

      try {
        ArStatus status;
        unsafe {
          status = HostCloudAnchorAsync(anchor, ttlDays, GCHandle.ToIntPtr(handle).ToPointer(),
            _hostCloudAnchorCallback, null);
        }

        if (status != ArStatus.Success) {
          throw new ArOperationFailedException(status, "Failed to host cloud anchor");
        }

        return await acs.Awaitable;
      } finally {
        handle.Free();
      }
    }

    [MonoPInvokeCallback(typeof(ArHostCloudAnchorCallback))]
    static unsafe void HostCloudAnchorCallback(void* context, sbyte* cloudAnchorId, ArCloudAnchorState cloudAnchorState) {
      var handle = GCHandle.FromIntPtr(new(context));
      var acs = (AwaitableCompletionSource<string>)handle.Target;

      if (cloudAnchorState != ArCloudAnchorState.Success) {
        acs.SetException(new ArCloudAnchorException(cloudAnchorState, "Failed to resolve cloud anchor"));
      } else {
        acs.SetResult(Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(cloudAnchorId));
      }
    }

    static unsafe ArHostCloudAnchorCallback _hostCloudAnchorCallback = HostCloudAnchorCallback;

    public Awaitable<string> HostCloudAnchorAsync(ArAnchor anchor, int ttlDays, CancellationToken cancellationToken) {
      if (cancellationToken.IsCancellationRequested) {
        throw new OperationCanceledException(cancellationToken);
      }

      unsafe {
        ArHostCloudAnchorFuture future;
        var status = HostCloudAnchorAsync(anchor, ttlDays, null, null, &future);
        if (status != ArStatus.Success) {
          throw new ArOperationFailedException(status, "Failed to host cloud anchor");
        }

        return HostCloudAnchorAsync(future, cancellationToken);
      }
    }

    async Awaitable<string> HostCloudAnchorAsync(ArHostCloudAnchorFuture future, CancellationToken cancellationToken) {
      await ((ArFuture) future).WaitForCompletionAsync(this, cancellationToken);

      future.GetResultCloudAnchorState(this)
        .OrThrow("Failed to resolve cloud anchor");

      unsafe {
        return Unsafe.PtrToStringUTF8AndReleaseUnmanagedMemory(future.AcquireResultCloudAnchorId(this));
      }
    }
  }
}
