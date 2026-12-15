using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public abstract class EmulatorScriptableObject : ScriptableObject {
    public virtual void Update() {
      if (Api.Instance is WorldEmulator e && Camera.main) {
        e.UnityCameraParams.SetFrom(Camera.main);
      }
    }

    public virtual void OnEnable() {
      Api.Instance = CreateEmulator();
    }

    protected abstract Emulator CreateEmulator();
  }
}
