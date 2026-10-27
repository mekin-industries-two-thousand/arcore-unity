using System;
using UnityEngine;

namespace Mekin.ArCore {
  public abstract class EmulatorScriptableObject : ScriptableObject {
    public virtual void Update() {
      if (Emulator.Instance is Emulator e && Camera.main) {
        e.UnityCameraParams.SetFrom(Camera.main);
      }
    }

    public virtual void OnEnable() {
      Emulator.Instance = CreateEmulator();
    }

    protected abstract Emulator CreateEmulator();
  }
}
