using UnityEngine;

namespace MekinARCoreSamples {
  public class Rotator : MonoBehaviour {
    public float Speed = 10;

    void Update() {
      transform.rotation *= Quaternion.AngleAxis(Speed * Time.deltaTime, Vector3.one);
    }
  }
}
