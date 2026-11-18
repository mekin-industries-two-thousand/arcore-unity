using System;
using static Mekin.ArCore.Interop.PInvoke;

namespace Mekin.ArCore {
  public readonly struct AHardwareBuffer : IDisposable, IEquatable<AHardwareBuffer> {
    readonly nint _self;
    AHardwareBuffer(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static AHardwareBuffer FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is AHardwareBuffer other && this == other;
    public static implicit operator bool(AHardwareBuffer value) => value._self != 0;
    public static readonly AHardwareBuffer Null = new(0);
    public bool Equals(AHardwareBuffer other) => _self == other._self;
    public static bool operator ==(AHardwareBuffer lhs, AHardwareBuffer rhs) => lhs._self == rhs._self;
    public static bool operator !=(AHardwareBuffer lhs, AHardwareBuffer rhs) => lhs._self != rhs._self;
    public void Acquire() => AHardwareBuffer_acquire(this);
    public void Release() => AHardwareBuffer_release(this);

    void IDisposable.Dispose() {
      if (!IsNull) {
        Release();
      }
    }
  }

  partial class Emulator {
    public virtual void AHardwareBuffer_acquire(AHardwareBuffer buffer) { }

    public virtual void AHardwareBuffer_release(AHardwareBuffer buffer) { }
  }
}
