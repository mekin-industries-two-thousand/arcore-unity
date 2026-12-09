using System;
using UnityEngine;

namespace MekinARCoreSamples {
  public static class Polyfill {
#if !UNITY_6000_6_OR_NEWER
    /// <summary>
    /// Polyfill for Unity 6's Awaitable.LogExceptionsAndForget
    /// </summary>
    /// <param name="awaitable"></param>
    public static async void LogExceptionsAndForget(this Awaitable awaitable) {
      try {
        await awaitable;
      } catch (Exception e) {
        Debug.LogException(e);
      }
    }

    public static async void LogExceptionsAndForget<T>(this Awaitable<T> awaitable) {
      try {
        _ = await awaitable;
      }
      catch (Exception e) {
        Debug.LogException(e);
      }
    }
#endif
  }
}
