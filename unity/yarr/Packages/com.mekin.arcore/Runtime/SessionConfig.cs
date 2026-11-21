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
  }
}
