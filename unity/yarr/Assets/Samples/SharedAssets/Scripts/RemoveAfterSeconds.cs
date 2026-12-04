using UnityEngine;

namespace MekinARCoreSamples {
  public class RemoveAfterSeconds : MonoBehaviour {
    public float Duration;

    float _startTime;

    void Start() {
      _startTime = Time.time;
    }

    void Update() {
      if (Time.time - _startTime > Duration) {
        Destroy(gameObject);
      }
    }
  }
}
