using UnityEngine;

namespace Mekin.ArCore {
  public class EmulatorBehaviour : MonoBehaviour {
    [SerializeField] EmulatorScriptableObject _scriptableEmulator;

    void OnEnable() {
      if (_scriptableEmulator) {
        _scriptableEmulator.OnEnable();
      }
    }

    void Update() {
      if (_scriptableEmulator) {
        _scriptableEmulator.Update();
      }
    }
  }
}
