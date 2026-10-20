using System;
using UnityEngine;

namespace ArCore {

  public readonly partial struct ArCameraConfigList {
    readonly nint _self;
    public nint ToIntPtr() => _self;
    public static implicit operator bool(ArCameraConfigList list) => list._self != 0;
  }

  public record ArSession {
    readonly nint _self;
    ArSession(nint self) => _self = self;
    public static readonly ArSession Null = new(0);
    public nint ToIntPtr() => _self;
    public static ArSession FromIntPtr(nint ptr) => new(ptr);
  }

  public static class Test {
    public static void Foo() {
      ArSession session = ArSession.Null;
    }
  }

}
