using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public interface IARTrackable {
    public ARAnchor CreateAnchor(Pose pose);
    public ARAnchor[] GetAnchors();
  }

  public class ARTrackable<TBehaviour> : ARObject<ArTrackable, TBehaviour>, IARTrackable
    where TBehaviour : ARObject<ArTrackable, TBehaviour> {
    public ref ArTrackable Trackable => ref UnsafeUtility.As<ArTrackable, ArTrackable>(ref _object);

    public ArTrackingState TrackingState => _object.GetTrackingState(_session);

    public ARAnchor CreateAnchor(Pose pose) {
      using var arPose = new ArPose(_session, pose);
      ArTrackable.AcquireNewAnchor(_session, arPose, out var anchor)
        .OrThrow("Anchor creation failed: {0}");

      return ARAnchor.GetOrInstantiate(_session, anchor, transform.parent);
    }

    public ARAnchor[] GetAnchors() {
      using var anchorList = new ArAnchorList(_session);
      ArTrackable.GetAnchors(_session, anchorList);

      var anchors = new ARAnchor[anchorList.GetSize(_session)];
      for (var i = 0; i < anchors.Length; i++) {
        anchors[i] = ARAnchor.GetOrInstantiate(_session, anchorList.AcquireItem(_session, i), transform.parent);
      }

      return anchors;
    }
  }
}
