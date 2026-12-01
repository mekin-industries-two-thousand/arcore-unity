using System;

namespace Mekin.ArCore.Interop {
  public interface IObject : IDisposable {
    IntPtr ToIntPtr();
    bool IsNull { get; }
  }

  public interface IObject<T> : IObject, IEquatable<T> {
    /// <summary>
    /// Constructs an <typeparamref name="T"/> from an `IntPtr`, as an instance method.
    /// </summary>
    /// <remarks>
    /// This function does not depend on this specific instance; it behaves as if a static method.
    ///
    /// Useful if you need to construct a <typeparamref name="T"/> from an `IntPtr` in a generic function:
    /// <![CDATA[
    ///   var someT = default(T).InstanceStaticFromIntPtr(ptr);
    /// ]]>
    /// </remarks>
    /// <param name="ptr">The pointer from which to construct the `IObject`.</param>
    /// <returns>Returns an instance of <typeparamref name="T"/> with underlying pointer <paramref name="ptr"/>.</returns>
    T InstanceStaticFromIntPtr(nint ptr);
  }

  /// <summary>
  ///   Value types are owned by application. They are created using a non-parameterless constructor and
  ///   destroyed using `Dispose`. They are opaque objects whose data is populated by
  ///   ARCore using functions with "Get" in the method name.
  /// </summary>
  public interface IValueType : IObject {
    void Destroy();
  }

  public interface IConstructibleValueType<T> : IValueType, IObject<T> {
    T Create(ArSession session);
  }

  /// <summary>
  ///   Reference types are owned by ARCore. A reference is acquired by an
  ///   `Acquire` function. The application must call `Dispose` on
  ///   each acquired object to release its reference.
  /// </summary>
  public interface IReferenceType : IObject {
    void Release();
  }

  /// <summary>
  ///   These objects persist across frames, possibly
  ///   for the life span of the application or session. Acquire may fail if
  ///   ARCore is in an incorrect state, e.g. not tracking. Acquiring from
  ///   a list always succeeds, as the object already exists.
  /// </summary>
  public interface ILongLived : IReferenceType { }

  /// <summary>
  ///   These objects are usually acquired per-frame
  ///   and are a limited resource. The `Acquire` call may fail if the resource
  ///   is exhausted (too many are currently held), deadline exceeded (the target
  ///   of the acquire was already released), or the resource is not yet
  ///   available.
  /// </summary>
  public interface ITransientLargeData : IReferenceType { }

  public interface ITrackable : IReferenceType {
    /// <summary>
    /// This property is the same for every instance, as if a static property.
    /// </summary>
    ArTrackableType InstanceStaticTrackableType { get; }

    ArTrackingState GetTrackingState(ArSession session);
    void GetAnchors(ArSession session, ArAnchorList anchorList);
  }

  public interface IList {
    int GetSize(ArSession session);
  }

  public interface IReferenceList<T> : IList where T : IReferenceType, IObject<T> {
    T AcquireItem(ArSession session, int index);
  }

  public interface IValueList<T> : IList where T : IValueType, IObject<T> {
    void GetItem(ArSession session, int index, T value);
  }

  public interface IFuture : ILongLived {
    ArFutureState GetState(ArSession session);
    bool Cancel(ArSession session);
  }

  public interface ICameraTextureManager : IDisposable {
    void OnResume(ArSession session);
    bool TryGetTextureParameters(ArSession session, ArFrame frame, out int width, out int height, out nint nativeTex);
  }

  public interface ISessionUpdater : IDisposable {
    ArStatus UpdateAndWaitForCompletion(ArSession session, ArFrame frame);
  }
}
