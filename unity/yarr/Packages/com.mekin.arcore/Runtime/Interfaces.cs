using System;

namespace Mekin.ArCore {

  /// <summary>
  ///   Value types are owned by application. They are created and
  ///   destroyed using the @c create / @c destroy methods, and are populated by
  ///   ARCore using functions with "Get" in the method name.
  /// </summary>
  public interface IValueType : IDisposable {
    void Destroy();
  }

  public interface IConstructibleValueType<T> : IValueType where T : unmanaged {
    T Create(ArSession session);
  }

  /// <summary>
  ///   Reference types are owned by ARCore. A reference is acquired by one
  ///   of the `Acquire` functions. The application must call `Dispose` on
  ///   each acquired object to release its reference.
  /// </summary>
  public interface IReferenceType : IDisposable {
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

  public interface IArTrackable : IReferenceType {
    internal ArTrackableType TrackableTypeInternal { get; }
  }

  public interface IReferenceList<T> where T : unmanaged, IReferenceType {
    int GetSize(ArSession session);
    T AcquireItem(ArSession session, int index);
  }

  public interface IValueList<T> where T : unmanaged, IValueType {
    int GetSize(ArSession session);
    void GetItem(ArSession session, int index, T value);
  }
}
