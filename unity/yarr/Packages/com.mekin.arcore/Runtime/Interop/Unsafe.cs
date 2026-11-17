using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Android;
using static Mekin.ArCore.Interop.PInvoke;

namespace Mekin.ArCore.Interop {
  public static unsafe class Unsafe {
    public static IntPtr GetJavaContext() => AndroidApplication.currentContext?.GetRawObject() ?? IntPtr.Zero;
    public static IntPtr GetJavaActivity() => AndroidApplication.currentActivity?.GetRawObject() ?? IntPtr.Zero;

    public enum JniResult : int {
      Ok = 0,
      EDetatched = -2,
    }

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    delegate JniResult GetEnvDelegate(nint vm, out nint env, int version);

    public static IntPtr GetJavaEnv() {
      const int version_1_6 = 0x00010006;

      var javaVM = AndroidJNI.GetJavaVM();
      if (javaVM != IntPtr.Zero) {
        var vtable = Marshal.ReadIntPtr(javaVM);
        var getEnvIndex = 6;
        var getEnvFunctionPtr = Marshal.ReadIntPtr(vtable, getEnvIndex * IntPtr.Size);
        var getEnv = Marshal.GetDelegateForFunctionPointer<GetEnvDelegate>(getEnvFunctionPtr);
        var result = getEnv(javaVM, out var envPtr, version_1_6);

        if (result == JniResult.Ok) {
          return envPtr;
        } else if (result == JniResult.EDetatched) {
          // Attach and try again
          AndroidJNI.AttachCurrentThread();
          if (getEnv(javaVM, out envPtr, version_1_6) == JniResult.Ok) {
            return envPtr;
          }
        }
      }

      return IntPtr.Zero;
    }

    public static NativeArray<T> ToNativeArrayAndReleaseUnmanagedMemory<T>(byte* bytes, long size, Allocator allocator)
      where T : unmanaged {
      var array = new NativeArray<T>((int) size / UnsafeUtility.SizeOf<T>(), allocator, NativeArrayOptions.UninitializedMemory);
      UnsafeUtility.MemCpy(array.GetUnsafePtr(), bytes, size);
      ArByteArray_release(bytes);
      return array;
    }

    public static void ReleaseByteArray(Span<byte> memory) {
      fixed (byte* ptr = memory) {
        ArByteArray_release(ptr);
      }
    }

    public readonly struct UnmanagedUTF8String : IDisposable {
      struct DisposeJob : IJob {
        public UnmanagedUTF8String Str;
        public void Execute() => Str.Dispose();
      }

      readonly nint _unmanagedString;
      public UnmanagedUTF8String(string str) => _unmanagedString = Marshal.StringToCoTaskMemUTF8(str);
      public sbyte* ToPointer() => (sbyte*) _unmanagedString;
      public void Dispose() => Marshal.FreeCoTaskMem(_unmanagedString);
      public UnmanagedUTF8String Copy() => new(ToString());

      public override string ToString() => _unmanagedString == 0 ? null : Marshal.PtrToStringUTF8(_unmanagedString);

      public JobHandle Dispose(JobHandle dep) => new DisposeJob {
        Str = this,
      }.Schedule(dep);
    }

    public static string PtrToStringUTF8AndReleaseUnmanagedMemory(sbyte* unmanagedString) {
      var str = Marshal.PtrToStringUTF8((nint)unmanagedString);
      ArString_release(unmanagedString);
      return str;
    }

    public static NativeSlice<T> AsNativeSlice<T>(this ReadOnlySpan<T> span) where T : unmanaged {
      fixed (T* ptr = span) {
        var slice = NativeSliceUnsafeUtility.ConvertExistingDataToNativeSlice<T>(ptr, sizeof(T), span.Length);

#if ENABLE_UNITY_COLLECTIONS_CHECKS
        NativeSliceUnsafeUtility.SetAtomicSafetyHandle(ref slice, AtomicSafetyHandle.Create());
#endif

        return slice;
      }
    }
  }
}
