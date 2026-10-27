using UnityEngine;

namespace Mekin.ArCore {
  public class EmulatorBehaviour : MonoBehaviour {
    [SerializeField] EmulatorScriptableObject _scriptableEmulator;

    void Update() {
      if (_scriptableEmulator) {
        _scriptableEmulator.Update();
      }
    }
  }
}
