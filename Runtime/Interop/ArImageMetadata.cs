using System;
using static Unity.Collections.LowLevel.Unsafe.UnsafeUtility;

namespace Mekin.ArCore.Interop {
  public readonly struct ArImageMetadata_rational {
    /// Numerator in the rational data type of this metadata entry.
    public readonly int Numerator;

    /// Denominator in the rational data type of this metadata entry.
    public readonly int Denominator;
  }

  /// Defines a single read-only image metadata entry.
  ///
  /// Struct matches @c ACameraMetadata_const_entry in Android NDK r21.
  public readonly struct ArImageMetadata_const_entry {
    /// <summary>
    /// Represents the type of data stored in a <see cref="ArImageMetadata_const_entry"/>.
    /// </summary>
    public enum DataType : byte {
      /// <summary>
      /// Data is a sequence of bytes.
      /// </summary>
      Byte = 0,

      /// <summary>
      /// Data is a sequence of 32-bit signed integers.
      /// </summary>
      Int32 = 1,

      /// <summary>
      /// Data is a sequence of 32-bit floats.
      /// </summary>
      Float = 2,

      /// <summary>
      /// Data is a sequence of 64-bit signed integers.
      /// </summary>
      Int64 = 3,

      /// <summary>
      /// Data is a sequence of 64-bit doubles.
      /// </summary>
      Double = 4,

      /// <summary>
      /// Data is a sequence of <see cref="ArImageMetadata_rational"/>.
      /// </summary>
      Rational = 5,
    }

    /// The tag identifying the entry.
    public readonly uint Tag;

    /// The data type of this metadata entry. Determines which data pointer in the
    /// @c union below is valid.
    public readonly DataType Type;

    /// Count of elements (NOT count of bytes) in this metadata entry.
    public readonly uint Count;

    /// Pointers to the data held in this metadata entry.
    ///
    /// The field @c type defines which union member pointer is valid.
    public readonly unsafe void* Data;

    /// <summary>
    /// Gets the <see cref="Data"/> as the requested <typeparamref name="T"/>.
    /// </summary>
    /// <remarks>
    /// Use <see cref="Type"/> to determine how to interpret the data. If you retrieve the
    /// data as something other than is specified by <see cref="Type"/>, the behavior is
    /// undefined.
    /// </remarks>
    /// <typeparam name="T">The type to interpret the <see cref="Data"/> buffer as.</typeparam>
    /// <returns>A `Span` over the <see cref="Data"/> interpreted as <typeparamref name="T"/>.</returns>
    public ReadOnlySpan<T> AsSpan<T>() where T : unmanaged {
      unsafe {
        ThrowIfUnsafeCast<T>();
        return new(Data, (int)Count);
      }
    }

    void ThrowIfUnsafeCast<T>() where T : unmanaged {
      var expectedSize = Type switch {
        DataType.Byte => sizeof(byte),
        DataType.Int32 => sizeof(int),
        DataType.Float => sizeof(float),
        DataType.Int64 => sizeof(long),
        DataType.Double => sizeof(double),
        DataType.Rational => SizeOf<ArImageMetadata_rational>(),
        _ => throw new NotSupportedException($"Unsupported data type '{Type}'"),
      };

      if (SizeOf<T>() != expectedSize) {
        throw new InvalidOperationException($"Generic type parameter {typeof(T)} must be exactly {expectedSize} bytes.");
      }
    }
  }
}
