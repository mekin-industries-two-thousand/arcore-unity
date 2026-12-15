using System;
using System.Collections.Generic;
using Mekin.ArCore.Interop;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Mekin.ArCore {
  public interface IARTrackable {
    public ARAnchor CreateAnchor(Pose pose);
    public ARAnchor[] GetAnchors();
  }

  public static class ARTrackable {
    public static readonly Dictionary<Type, ArTrackableType> TrackableTypes = new() {
      { typeof(ARPlane), ArTrackableType.Plane },
    };
  }

  public class ARTrackable<TBehaviour> : ARObject<ArTrackable, TBehaviour>, IARTrackable
    where TBehaviour : ARObject<ArTrackable, TBehaviour> {
    public ref ArTrackable Trackable => ref UnsafeUtility.As<ArTrackable, ArTrackable>(ref _object);
    public ArTrackingState TrackingState => Trackable.GetTrackingState(_session);

    public ARAnchor CreateAnchor(Pose pose) {
      using var arPose = new ArPose(_session, pose);
      Trackable.AcquireNewAnchor(_session, arPose, out var anchor)
        .OrThrow("Anchor creation failed");

      return ARAnchor.GetOrInstantiate(_session, anchor, transform.parent);
    }

    public ARAnchor[] GetAnchors() {
      using var anchorList = new ArAnchorList(_session);
      Trackable.GetAnchors(_session, anchorList);

      var anchors = new ARAnchor[anchorList.GetSize(_session)];
      for (var i = 0; i < anchors.Length; i++) {
        anchors[i] = ARAnchor.GetOrInstantiate(_session, anchorList.AcquireItem(_session, i), transform.parent);
      }

      return anchors;
    }
  }
}
