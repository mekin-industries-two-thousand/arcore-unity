using Mekin.ArCore.Interop;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Mekin.ArCore {
  public class ARPlane : ARTrackable<ARPlane> {
    public ref ArPlane Plane => ref UnsafeUtility.As<ArTrackable, ArPlane>(ref Trackable);

    public ArPlaneType PlaneType => Plane.GetType(_session);

    public Vector2 Extents => new(Plane.GetExtentX(_session), Plane.GetExtentZ(_session));

    public Vector2[] Polygon => Plane.GetPolygon(_session);

    protected override void Update() {
      base.Update();

      using (var pose = new ArPose(_session)) {
        Plane.GetCenterPose(_session, pose);
        var p = pose.GetPose(_session);
        transform.SetLocalPositionAndRotation(p.position, p.rotation);
      }
    }
  }
}
