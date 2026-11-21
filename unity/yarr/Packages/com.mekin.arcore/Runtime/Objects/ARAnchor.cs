using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public class ARAnchor : ARObject<ArAnchor, ARAnchor> {
    public ref ArAnchor ArAnchor => ref _object;

    ArPose _pose;
    
    public Pose Pose {
      get {
        _object.GetPose(_session, _pose);
        return _pose.GetPose(_session);
      }
    }

    public ArTrackingState TrackingState => _object.GetTrackingState(_session);

    protected override void Update() {
      if (TrackingState != ArTrackingState.Stopped) {
        var pose = Pose;
        transform.SetLocalPositionAndRotation(pose.position, pose.rotation);
      }
    }

    protected override void OnInstantiate(ArSession session, ArAnchor anchor) {
      base.OnInstantiate(session, anchor);
      _pose = new ArPose(session);
    }

    protected override void OnDestroy() {
      _pose.Dispose();
      base.OnDestroy();
    }
  }
}
