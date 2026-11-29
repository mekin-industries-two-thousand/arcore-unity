using System.Threading.Tasks;
using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  [CreateAssetMenu(menuName = "Mekin/ARCore/Config")]
  public class SessionConfig : ScriptableObject {
    [Header("Hardware")]
    public ArCameraConfigFacingDirection CameraFacingDirection;
    public ArFocusMode FocusMode;
    public ArFlashMode FlashMode;
    public ArImageStabilizationMode ImageStabilizationMode;

    [Header("Sensing")]
    public ArLightEstimationMode LightEstimationMode;
    public ArGeospatialMode GeospatialMode;
    public ArStreetscapeGeometryMode StreetscapeGeometryMode;
    public ArSemanticMode SemanticMode;
    public ArDepthMode DepthMode;

    [Header("Anchors")]
    public ArCloudAnchorMode CloudAnchorMode;

    [Header("Trackables")]
    public AugmentedImageDatabase AugmentedImageDatabase;
    public ArAugmentedFaceMode AugmentedFaceMode;
    public ArPlaneFindingMode PlaneFindingMode;
    public ArInstantPlacementMode InstantPlacementMode;

    public async Awaitable<ArConfig> ToArConfigAsync(ArSession session) {
      // Get the current config so that any future properties are not overwritten
      var config = new ArConfig(session);
      session.GetConfig(config);

      if (AugmentedImageDatabase) {
        await Task.Run(() => {
          if (ArAugmentedImageDatabase.Deserialize(session, AugmentedImageDatabase.DatabaseRawBytes,
                out var imageDatabase)
              .OrLogErrorFormat("Failed to deserialize image database: {0}")
              .Success()) {
            using (imageDatabase) {
              config.SetAugmentedImageDatabase(session, imageDatabase);
            }
          }
        });
      } else {
        config.SetAugmentedImageDatabase(session, ArAugmentedImageDatabase.Null);
      }

      config.SetAugmentedFaceMode(session, AugmentedFaceMode);
      config.SetCloudAnchorMode(session, CloudAnchorMode);
      config.SetDepthMode(session, DepthMode);
      config.SetFlashMode(session, FlashMode);
      config.SetFocusMode(session, FocusMode);
      config.SetGeospatialMode(session, GeospatialMode);
      config.SetImageStabilizationMode(session, ImageStabilizationMode);
      config.SetInstantPlacementMode(session, InstantPlacementMode);
      config.SetLightEstimationMode(session, LightEstimationMode);
      config.SetPlaneFindingMode(session, PlaneFindingMode);
      config.SetSemanticMode(session, SemanticMode);
      config.SetStreetscapeGeometryMode(session, StreetscapeGeometryMode);

      return config;
    }
  }
}
