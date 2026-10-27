using System;
using System.Runtime.InteropServices;
using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public class SupportedEmulator : DefaultEmulator {
    protected static SupportedEmulator FromArSession(ArSession session) {
      return GCHandle.FromIntPtr(session.ToIntPtr()).Target as SupportedEmulator;
    }

    public SupportedEmulator() {
      Availability = ArAvailability.SupportedInstalled;
    }

    public override unsafe ArStatus ArSession_create(void* env, void* context, out ArSession outSessionPointer) {
      outSessionPointer = ArSession.FromIntPtr(GCHandle.ToIntPtr(GCHandle.Alloc(this)));
      return ArStatus.Success;
    }
  }
}
