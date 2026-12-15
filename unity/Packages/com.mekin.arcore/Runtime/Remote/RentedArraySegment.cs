using System;
using System.Buffers;

namespace Mekin.ArCore {
  public struct RentedArraySegment<T> : IDisposable {
    public readonly ArraySegment<T> ArraySegment;
    public RentedArraySegment(ArraySegment<T> arraySegment) => ArraySegment = arraySegment;
    public RentedArraySegment(int count) => ArraySegment = ArrayPool<T>.Shared.Rent(count);
    public void Dispose() {
      if (ArraySegment.Array != null) {
        ArrayPool<T>.Shared.Return(ArraySegment.Array);
      }
    }

    public static implicit operator RentedArraySegment<T>(ArraySegment<T> segment) => new(segment);
    public static implicit operator RentedArraySegment<T>(T[] array) => new(new ArraySegment<T>(array));

    public static implicit operator ArraySegment<T>(RentedArraySegment<T> rentedArraySegment) =>
      rentedArraySegment.ArraySegment;

    public static implicit operator ReadOnlyMemory<T>(RentedArraySegment<T> rentedArraySegment) =>
      rentedArraySegment.ArraySegment;

    public static implicit operator ReadOnlySpan<T>(RentedArraySegment<T> rentedArraySegment) =>
      rentedArraySegment.ArraySegment;
  }
}
