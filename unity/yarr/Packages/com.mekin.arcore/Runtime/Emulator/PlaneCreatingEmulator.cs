using UnityEngine;
using Random = UnityEngine.Random;

namespace Mekin.ArCore {
  [CreateAssetMenu]
  public class PlaneCreatingEmulator : EmulatorScriptableObject {
    public int MaxPlaneCount = 10;

    [Range(4, 20)] public int MinVertexCount = 10;

    [Range(4, 20)] public int MaxVertexCount = 20;

    void OnValidate() {
      if (MinVertexCount > MaxVertexCount) {
        MinVertexCount = MaxVertexCount;
      }
    }

    protected override Emulator CreateEmulator() => new MyEmulator();

    protected int _nextPlaneDetectedFrame;

    void OnEnable() {
      if (Emulator.Instance is MyEmulator e) {
        e.MinVertexCount = MinVertexCount;
        e.MaxVertexCount = MaxVertexCount;
        e.MaxPlaneCount = MaxPlaneCount;
        _nextPlaneDetectedFrame = Time.frameCount + Random.Range(100, 200);
      }
    }

    public override void Update() {
      if (Emulator.Instance is MyEmulator emulator) {
        if (Time.frameCount >= _nextPlaneDetectedFrame) {
          emulator.EnqueuePlaneCreation();
          _nextPlaneDetectedFrame = Time.frameCount + Random.Range(100, 200);
        }
      }
    }

    protected class MyEmulator : Emulator {
      public int MaxPlaneCount;
      public int MinVertexCount;
      public int MaxVertexCount;
      public int PendingPlanes = 0;

      public MyEmulator() {
        Availability = ArAvailability.SupportedInstalled;
      }

      public void EnqueuePlaneCreation() {
        PendingPlanes++;
      }

      static void CreateRandomPlane(Session session, int minVertexCount, int maxVertexCount) {
        var plane = new Plane {
          Pose = new() {
            position = Random.insideUnitSphere * 10,
            rotation = Random.rotationUniform,
          },
        };

        switch (session.Config.PlaneFindingMode) {
          case ArPlaneFindingMode.Horizontal:
            plane.PlaneType = ArPlaneType.HorizontalUpwardFacing;
            break;
          case ArPlaneFindingMode.Vertical:
            plane.PlaneType = ArPlaneType.Vertical;
            break;
          case ArPlaneFindingMode.HorizontalAndVertical: {
            plane.PlaneType = Random.value switch {
              < .2f => ArPlaneType.Vertical,
              < .5f => ArPlaneType.HorizontalDownwardFacing,
              _ => ArPlaneType.HorizontalUpwardFacing
            };
          } break;
        }

        switch (plane.PlaneType) {
          case ArPlaneType.HorizontalUpwardFacing: {
            plane.Pose.rotation = Quaternion.AngleAxis(Random.Range(0, 360), Vector3.up);
          } break;
          case ArPlaneType.HorizontalDownwardFacing: {
            plane.Pose.rotation = Quaternion.AngleAxis(Random.Range(0, 360), Vector3.down);
          } break;
          case ArPlaneType.Vertical: {
            var normal = Quaternion.AngleAxis(Random.Range(0, 360), Vector3.up) * Vector3.forward;
            plane.Pose.rotation = Quaternion.LookRotation(forward: Vector3.up, upwards: normal);
          } break;
        }

        var vertexCount = Random.Range(minVertexCount, maxVertexCount);
        for (var i = 0; i < vertexCount; i++) {
          var angle = Mathf.PI * 2 * i / vertexCount;
          var vertex = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(.25f, 2f);
          plane.Polygon.Add(vertex);
        }

        session.Trackables.Add(plane);
      }
    }
  }
}
