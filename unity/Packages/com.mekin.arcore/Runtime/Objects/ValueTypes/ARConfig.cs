using System;
using System.Runtime.InteropServices;
using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  public readonly struct ARConfig : IDisposable {
    readonly ArSession _session;

    readonly ArConfig _config;

    internal ARConfig(ArSession session, ArConfig config) {
      _session = session;
      _config = config;
    }

    public ARConfig(ArSession session) {
      _session = session;
      _config = new ArConfig(session);
    }

    public ArLightEstimationMode LightEstimationMode {
      get => _config.GetLightEstimationMode(_session);
      set => _config.SetLightEstimationMode(_session, value);
    }

    public ArPlaneFindingMode PlaneFindingMode {
      get => _config.GetPlaneFindingMode(_session);
      set => _config.SetPlaneFindingMode(_session, value);
    }

    public ArUpdateMode UpdateMode {
      get => _config.GetUpdateMode(_session);
      set => _config.SetUpdateMode(_session, value);
    }

    public ArCloudAnchorMode CloudAnchorMode {
      get => _config.GetCloudAnchorMode(_session);
      set => _config.SetCloudAnchorMode(_session, value);
    }

    public AugmentedImageDatabase AugmentedImageDatabase {
      get {
        using var nativeDb = new ArAugmentedImageDatabase(_session);
        _config.GetAugmentedImageDatabase(_session, nativeDb);

        var managedDb = ScriptableObject.CreateInstance<AugmentedImageDatabase>();
        unsafe {
          nativeDb.Serialize(_session, out var ptr, out var size);
          managedDb.DatabaseRawBytes = new byte[size];
          Marshal.Copy(new IntPtr(ptr), managedDb.DatabaseRawBytes, 0, (int)size);
        }

        return managedDb;
      }

      set {
        ArAugmentedImageDatabase.Deserialize(_session, value.DatabaseRawBytes, out var db)
          .OrThrow("Failed to deserialize image database");

        using (db) {
          _config.SetAugmentedImageDatabase(_session, db);
        }
      }
    }

    public ArTextureUpdateMode TextureUpdateMode {
      get => _config.GetTextureUpdateMode(_session);
      set => _config.SetTextureUpdateMode(_session, value);
    }

    public ArAugmentedFaceMode AugmentedFaceMode {
      get => _config.GetAugmentedFaceMode(_session);
      set => _config.SetAugmentedFaceMode(_session, value);
    }

    public ArFocusMode FocusMode {
      get => _config.GetFocusMode(_session);
      set => _config.SetFocusMode(_session, value);
    }

    public ArFlashMode FlashMode {
      get => _config.GetFlashMode(_session);
      set => _config.SetFlashMode(_session, value);
    }

    public ArImageStabilizationMode ImageStabilizationMode {
      get => _config.GetImageStabilizationMode(_session);
      set => _config.SetImageStabilizationMode(_session, value);
    }

    public ArGeospatialMode GeospatialMode {
      get => _config.GetGeospatialMode(_session);
      set => _config.SetGeospatialMode(_session, value);
    }

    public ArStreetscapeGeometryMode StreetscapeGeometryMode {
      get => _config.GetStreetscapeGeometryMode(_session);
      set => _config.SetStreetscapeGeometryMode(_session, value);
    }

    public ArDepthMode DepthMode {
      get => _config.GetDepthMode(_session);
      set => _config.SetDepthMode(_session, value);
    }

    public ArSemanticMode SemanticMode {
      get => _config.GetSemanticMode(_session);
      set => _config.SetSemanticMode(_session, value);
    }

    public ArInstantPlacementMode InstantPlacementMode {
      get => _config.GetInstantPlacementMode(_session);
      set => _config.SetInstantPlacementMode(_session, value);
    }

    public void Dispose() => _config.Dispose();
  }
}
