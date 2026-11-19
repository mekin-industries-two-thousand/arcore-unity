using System.Collections.Generic;
using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public abstract class ARObject<TInterop, TBehaviour> : MonoBehaviour
    where TInterop : struct, ILongLived
    where TBehaviour : ARObject<TInterop, TBehaviour> {
    static readonly Dictionary<ArSession, Dictionary<TInterop, TBehaviour>> _map = new();

    protected ArSession _session;
    protected TInterop _object;

    protected virtual void OnInstantiate(ArSession session, TInterop nativeObject) {
      _session = session;
      _object = nativeObject;
    }

    static Dictionary<TInterop, TBehaviour> GetOrCreateMap(ArSession session) {
      if (!_map.TryGetValue(session, out var map)) {
        map = new();
        _map.Add(session, map);
      }

      return map;
    }

    public static bool TryGet(ArSession session, TInterop nativeObject, out TBehaviour behaviour) =>
      GetOrCreateMap(session).TryGetValue(nativeObject, out behaviour);

    public static TBehaviour GetOrInstantiate(ArSession session, TInterop nativeObject, out TBehaviour behaviour, 
      Transform parent = null) {
      var map = GetOrCreateMap(session);
      if (map.TryGetValue(nativeObject, out behaviour)) {
        // We already have an active reference
        nativeObject.Release();
        return behaviour;
      }

      // Doesn't exist so instantiate
      var gameObject = new GameObject($"{typeof(TInterop).Name} {nativeObject.ToIntPtr()}");
      if (parent) {
        gameObject.transform.SetParent(parent, worldPositionStays: false);
      }
      
      // Set inactive to prevent Awake from running until we've had a chance to call OnInstantiate
      gameObject.SetActive(false);
      behaviour = gameObject.AddComponent<TBehaviour>();
      map.Add(nativeObject, behaviour);
      behaviour.OnInstantiate(session, nativeObject);
      
      // All setup; now we can activate
      gameObject.SetActive(true);
      return behaviour;
    }

    protected virtual void OnDestroy() {
      _object.Release();
      if (_map.TryGetValue(_session, out var dict)) {
        dict.Remove(_object);
      }
    }
  }
  
  public class ARAnchor : ARObject<ArAnchor, ARAnchor> {
    ArPose _pose;
    
    public Pose Pose {
      get {
        _object.GetPose(_session, _pose);
        return _pose.GetPose(_session);
      }
    }

    public ArTrackingState TrackingState => _object.GetTrackingState(_session);

    protected override void OnInstantiate(ArSession session, ArAnchor nativeObject) {
      base.OnInstantiate(session, nativeObject);
      _pose = new ArPose(session);
    }

    protected override void OnDestroy() {
      _pose.Dispose();
      base.OnDestroy();
    }
  }
}
