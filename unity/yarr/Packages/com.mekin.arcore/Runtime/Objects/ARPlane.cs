using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public class ARPlane : ARTrackable<ARPlane> {
    public ArPlane ArPlane => (ArPlane)_object;

    public ArPlaneType PlaneType => ArPlane.GetType(_session);

    public Vector2 Extents => new(ArPlane.GetExtentX(_session), ArPlane.GetExtentZ(_session));

    public Vector2[] Polygon => ArPlane.GetPolygon(_session);

    protected override void Update() {
      base.Update();

      using (var pose = new ArPose(_session)) {
        ArPlane.GetCenterPose(_session, pose);
        var p = pose.GetPose(_session);
        transform.SetLocalPositionAndRotation(p.position, p.rotation);
      }
    }
  }
}
