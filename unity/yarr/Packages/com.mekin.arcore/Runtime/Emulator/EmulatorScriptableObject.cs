using UnityEngine;

namespace Mekin.ArCore {
  public abstract class EmulatorScriptableObject : ScriptableObject {
    public virtual void Update() { }

    protected abstract Emulator CreateEmulator();
  }
}
