using System.Threading.Tasks;
using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public class ARSession : MonoBehaviour {
    ArSession _session;

    [SerializeField] ArPlaneFindingMode _planeFindingMode;

    public ARConfig GetConfig() {
      var config = new ArConfig(_session);
      _session.GetConfig(config);
      return new(_session, config);
    }

    public ArPlaneFindingMode PlaneFindingMode {
      get => _planeFindingMode;
      set => _planeFindingMode = value;
    }

    public T[] GetAllTrackables<T>() where T : ARTrackable<T> {
      using var list = new ArTrackableList(_session);
      _session.GetAllTrackables(ARTrackable.TrackableTypes[typeof(T)], list);
      var trackables = new T[list.GetSize(_session)];
      for (var i = 0; i < trackables.Length; i++) {
        trackables[i] = ARTrackable<T>.GetOrInstantiate(_session, list.AcquireItem(_session, i), transform);
      }

      return trackables;
    }

    void Update() {
      SyncConfig();

      using var frame = new ArFrame(_session);

    }

    void SyncConfig() {
      using var config = new ArConfig(_session);
      _session.GetConfig(config);
      var configChanged = false;

      if (config.GetPlaneFindingMode(_session) != _planeFindingMode) {
        config.SetPlaneFindingMode(_session, _planeFindingMode);
        configChanged = true;
      }

      if (configChanged) {
        _session.Configure(config);
      }
    }

    void OnDestroy() {
      _session.Pause();
      Task.Run(() => _session.Dispose());
    }
  }
}
