using UnityEngine;

namespace Mekin.ArCore {
  public abstract class EmulatorScriptableObject : ScriptableObject {
    protected Emulator _emulator;

    protected virtual void OnEnable() {
      Interop.PInvoke.Emulator = _emulator = CreateEmulator();
    }

    public virtual void Update() { }

    protected abstract Emulator CreateEmulator();
  }
}
