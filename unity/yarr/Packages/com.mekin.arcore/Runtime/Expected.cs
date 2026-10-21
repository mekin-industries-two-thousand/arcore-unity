using System;

namespace Mekin.ArCore {
  public static class Expected {
    public static Expected<TValue, TError> FromValue<TValue, TError>(TValue value) =>
      Expected<TValue, TError>.FromValue(value);

    public static Expected<TValue, TError> FromError<TValue, TError>(TError error) =>
      Expected<TValue, TError>.FromError(error);
  }

  public readonly struct Expected<TValue, TError> {
    readonly bool _hasValue;
    readonly TValue _value;
    readonly TError _error;

    public bool HasValue => _hasValue;

    public TValue Value {
      get {
        if (!_hasValue) {
          throw new InvalidOperationException($"Does not have a value.");
        }

        return _value;
      }
    }

    public TError Error {
      get {
        if (_hasValue) {
          throw new InvalidOperationException("Does not have an error.");
        }

        return _error;
      }
    }

    Expected(bool hasValue, TValue value, TError error) {
      _hasValue = hasValue;
      _value = value;
      _error = error;
    }

    public TValue GetValueOrDefault(TValue defaultValue = default) => _hasValue ? _value : defaultValue;
    public static explicit operator TValue(Expected<TValue, TError> expected) => expected.Value;
    public static implicit operator Expected<TValue, TError>(TValue value) => FromValue(value);
    public static implicit operator Expected<TValue, TError>(TError error) => FromError(error);
    public static Expected<TValue, TError> FromValue(TValue value) => new(true, value, default);
    public static Expected<TValue, TError> FromError(TError error) => new(false, default, error);
  }
}
