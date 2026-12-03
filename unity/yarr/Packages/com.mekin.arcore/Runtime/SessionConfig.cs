using Mekin.ArCore.Interop;
using UnityEngine;

namespace Mekin.ArCore {
  [CreateAssetMenu(menuName = "Mekin/ARCore/Config")]
  [Icon("Packages/com.mekin.arcore/Editor/Icons/ARCoreSessionConfig@4x.png")]
  public class SessionConfig : ScriptableObject {
    [Header("Hardware")]
    public ArCameraConfigFacingDirection CameraFacingDirection; // todo(tim): Camera facing direction is part of the camera config, not the session config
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
      var config = new ArConfig(session);

      // Get the current config so that any future properties are not overwritten
      session.GetConfig(config);

      if (AugmentedImageDatabase) {
        config.SetAugmentedImageDatabase(session, await AugmentedImageDatabase.DeserializeAsync(session));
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
