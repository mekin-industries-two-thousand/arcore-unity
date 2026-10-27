using UnityEngine;

namespace Mekin.ArCore {
  public abstract class EmulatorScriptableObject : ScriptableObject {
    protected virtual void OnEnable() {
      Interop.PInvoke.Emulator = CreateEmulator();
    }

    public virtual void Update() { }

    protected abstract Emulator CreateEmulator();
  }
}
