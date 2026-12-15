using System;
using System.Collections.Generic;
using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public static class ARObject {
    public static bool TryGet<TNative, TBehaviour>(ArSession session, TNative nativeObject, out TBehaviour behaviour)
      where TNative : struct, ILongLived
      where TBehaviour : ARObject<TNative, TBehaviour> =>
      ARObject<TNative, TBehaviour>.GetOrCreateMap(session).TryGetValue(nativeObject, out behaviour);

    public static TBehaviour GetOrInstantiate<TNative, TBehaviour>(ArSession session, TNative nativeObject,
      Transform parent = null)
      where TNative : struct, ILongLived
      where TBehaviour : ARObject<TNative, TBehaviour> =>
      ARObject<TNative, TBehaviour>.GetOrInstantiate(session, nativeObject, parent);
  }

  public abstract class ARObject<TNative, TBehaviour> : MonoBehaviour
    where TNative : struct, ILongLived
    where TBehaviour : ARObject<TNative, TBehaviour> {
    static readonly Dictionary<ArSession, Dictionary<TNative, TBehaviour>> _map = new();

    protected ArSession _session;

    protected TNative _object;

    protected virtual void OnInstantiate(ArSession session, TNative nativeObject) {
      _session = session;
      _object = nativeObject;
    }

    internal static Dictionary<TNative, TBehaviour> GetOrCreateMap(ArSession session) {
      if (!_map.TryGetValue(session, out var map)) {
        map = new();
        _map.Add(session, map);
      }

      return map;
    }

    public static bool TryGet(ArSession session, TNative nativeObject, out TBehaviour behaviour) =>
      GetOrCreateMap(session).TryGetValue(nativeObject, out behaviour);

    public static TBehaviour GetOrInstantiate(ArSession session, TNative nativeObject, Transform parent) {
      if (session.IsNull)
        throw new ArgumentNullException(nameof(session));

      if (nativeObject.IsNull)
        throw new ArgumentNullException(nameof(nativeObject));

      var map = GetOrCreateMap(session);
      if (map.TryGetValue(nativeObject, out var behaviour)) {
        // We already have an active reference
        nativeObject.Release();
        return behaviour;
      }

      // Doesn't exist so instantiate
      var gameObject = new GameObject($"{typeof(TNative).Name} {nativeObject.ToIntPtr()}");

      // Set inactive to prevent Awake from running until we've had a chance to call OnInstantiate
      gameObject.SetActive(false);

      if (parent) {
        gameObject.transform.SetParent(parent, worldPositionStays: false);
      }

      behaviour = gameObject.AddComponent<TBehaviour>();
      map.Add(nativeObject, behaviour);
      behaviour.OnInstantiate(session, nativeObject);

      // All setup; now we can activate
      gameObject.SetActive(true);
      return behaviour;
    }

    protected virtual void Awake() { }
    protected virtual void Start() { }
    protected virtual void OnEnable() { }
    protected virtual void OnDisable() { }
    protected virtual void Update() { }

    protected virtual void OnDestroy() {
      _object.Release();
      if (_map.TryGetValue(_session, out var dict)) {
        dict.Remove(_object);
      }
    }
  }
}
