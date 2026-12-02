// Copyright (c) 2026 Mekin Enterprises, LLC
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS-IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using Mekin.ArCore;
using System;
using System.Collections.Generic;
using UnityEngine.Profiling;

using static Mekin.ArCore.Interop.Api;

namespace Mekin.ArCore.Interop {
  public enum ArTrackableType : int {
    BaseTrackable = 1095893248,
    Plane = 1095893249,
    Point = 1095893250,
    AugmentedImage = 1095893252,
    Face = 1095893253,
    StreetscapeGeometry = 1095893251,
    Earth = 1095893257,
    DepthPoint = 1095893265,
    InstantPlacementPoint = 1095893266,
    NotValid = 0,
  }

  public enum ArSessionFeature : int {
    EndOfList = 0,
    [Obsolete("To create a session using the front-facing (selfie) camera, use @c ::ArSession_setCameraConfig with the desired config retrieved from @c ::ArSession_getSupportedCameraConfigsWithFilter.")]
    FrontCamera = 1,
  }

  public enum ArStatus : int {
    Success = 0,
    ErrorInvalidArgument = -1,
    ErrorFatal = -2,
    ErrorSessionPaused = -3,
    ErrorSessionNotPaused = -4,
    ErrorNotTracking = -5,
    ErrorTextureNotSet = -6,
    ErrorMissingGlContext = -7,
    ErrorUnsupportedConfiguration = -8,
    ErrorCameraPermissionNotGranted = -9,
    ErrorDeadlineExceeded = -10,
    ErrorResourceExhausted = -11,
    ErrorNotYetAvailable = -12,
    ErrorCameraNotAvailable = -13,
    ErrorCloudAnchorsNotConfigured = -14,
    ErrorInternetPermissionNotGranted = -15,
    ErrorAnchorNotSupportedForHosting = -16,
    ErrorImageInsufficientQuality = -17,
    ErrorDataInvalidFormat = -18,
    ErrorDataUnsupportedVersion = -19,
    ErrorIllegalState = -20,
    ErrorFineLocationPermissionNotGranted = -21,
    ErrorGooglePlayServicesLocationLibraryNotLinked = -22,
    ErrorRecordingFailed = -23,
    ErrorPlaybackFailed = -24,
    ErrorSessionUnsupported = -25,
    ErrorMetadataNotFound = -26,
    UnavailableArcoreNotInstalled = -100,
    UnavailableDeviceNotCompatible = -101,
    UnavailableApkTooOld = -103,
    UnavailableSdkTooOld = -104,
    UnavailableUserDeclinedInstallation = -105,
  }

  public enum ArTrackingState : int {
    Tracking = 0,
    Paused = 1,
    Stopped = 2,
  }

  public enum ArTrackingFailureReason : int {
    None = 0,
    BadState = 1,
    InsufficientLight = 2,
    ExcessiveMotion = 3,
    InsufficientFeatures = 4,
    CameraUnavailable = 5,
  }

  public enum ArCloudAnchorState : int {
    None = 0,
    [Obsolete("Not returned by async cloud anchor APIs - replaced by AR_FUTURE_STATE_PENDING.")]
    TaskInProgress = 1,
    Success = 2,
    ErrorInternal = -1,
    ErrorNotAuthorized = -2,
    [Obsolete("AR_CLOUD_ANCHOR_STATE_ERROR_SERVICE_UNAVAILABLE is deprecated in ARCore SDK 1.12. See release notes to learn more.")]
    ErrorServiceUnavailable = -3,
    ErrorResourceExhausted = -4,
    ErrorHostingDatasetProcessingFailed = -5,
    ErrorCloudIdNotFound = -6,
    [Obsolete("AR_CLOUD_ANCHOR_STATE_ERROR_RESOLVING_LOCALIZATION_NO_MATCH is deprecated in ARCore SDK 1.12. See release notes to learn more.")]
    ErrorResolvingLocalizationNoMatch = -7,
    ErrorResolvingSdkVersionTooOld = -8,
    ErrorResolvingSdkVersionTooNew = -9,
    ErrorHostingServiceUnavailable = -10,
  }

  public enum ArAvailability : int {
    UnknownError = 0,
    UnknownChecking = 1,
    UnknownTimedOut = 2,
    UnsupportedDeviceNotCapable = 100,
    SupportedNotInstalled = 201,
    SupportedApkTooOld = 202,
    SupportedInstalled = 203,
  }

  public enum ArInstallStatus : int {
    Installed = 0,
    InstallRequested = 1,
  }

  public enum ArInstallBehavior : int {
    Required = 0,
    Optional = 1,
  }

  public enum ArInstallUserMessageType : int {
    Application = 0,
    Feature = 1,
    UserAlreadyInformed = 2,
  }

  public enum ArLightEstimationMode : int {
    Disabled = 0,
    AmbientIntensity = 1,
    EnvironmentalHdr = 2,
  }

  public enum ArPlaneFindingMode : int {
    Disabled = 0,
    Horizontal = 1,
    Vertical = 2,
    HorizontalAndVertical = 3,
  }

  public enum ArRecordingStatus : int {
    None = 0,
    Ok = 1,
    IoError = 2,
  }

  public enum ArUpdateMode : int {
    Blocking = 0,
    LatestCameraImage = 1,
  }

  public enum ArAugmentedFaceMode : int {
    Disabled = 0,
    Mesh3d = 2,
  }

  public enum ArAugmentedImageTrackingMethod : int {
    NotTracking = 0,
    FullTracking = 1,
    LastKnownPose = 2,
  }

  public enum ArAugmentedFaceRegionType : int {
    NoseTip = 0,
    ForeheadLeft = 1,
    ForeheadRight = 2,
  }

  public enum ArFocusMode : int {
    Fixed = 0,
    Auto = 1,
  }

  public enum ArFlashMode : int {
    Off = 0,
    Torch = 2,
  }

  public enum ArImageStabilizationMode : int {
    Off = 0,
    Eis = 1,
  }

  public enum ArDepthMode : int {
    Disabled = 0,
    Automatic = 1,
    RawDepthOnly = 3,
  }

  public enum ArTextureUpdateMode : int {
    BindToTextureExternalOes = 0,
    ExposeHardwareBuffer = 1,
  }

  public enum ArSemanticMode : int {
    Disabled = 0,
    Enabled = 1,
  }

  public enum ArSemanticLabel : int {
    Unlabeled = 0,
    Sky = 1,
    Building = 2,
    Tree = 3,
    Road = 4,
    Sidewalk = 5,
    Terrain = 6,
    Structure = 7,
    Object = 8,
    Vehicle = 9,
    Person = 10,
    Water = 11,
  }

  public enum ArPlaneType : int {
    HorizontalUpwardFacing = 0,
    HorizontalDownwardFacing = 1,
    Vertical = 2,
  }

  public enum ArLightEstimateState : int {
    NotValid = 0,
    Valid = 1,
  }

  public enum ArPointOrientationMode : int {
    InitializedToIdentity = 0,
    EstimatedSurfaceNormal = 1,
  }

  public enum ArInstantPlacementPointTrackingMethod : int {
    NotTracking = 0,
    ScreenspaceWithApproximateDistance = 1,
    FullTracking = 2,
  }

  public enum ArCloudAnchorMode : int {
    Disabled = 0,
    Enabled = 1,
  }

  public enum ArGeospatialMode : int {
    Disabled = 0,
    Enabled = 2,
    Inertial = 3,
  }

  public enum ArStreetscapeGeometryMode : int {
    Disabled = 0,
    Enabled = 1,
  }

  public enum ArStreetscapeGeometryType : int {
    Terrain = 0,
    Building = 1,
  }

  public enum ArStreetscapeGeometryQuality : int {
    None = 0,
    BuildingLod1 = 1,
    BuildingLod2 = 2,
  }

  public enum ArInstantPlacementMode : int {
    Disabled = 0,
    LocalYUp = 2,
  }

  public enum ArCoordinates2dType : int {
    TextureTexels = 0,
    TextureNormalized = 1,
    ImagePixels = 2,
    ImageNormalized = 3,
    OpenglNormalizedDeviceCoordinates = 6,
    View = 7,
    ViewNormalized = 8,
  }

  public enum ArCoordinates3dType : int {
    EisTextureNormalized = 0,
    EisNormalizedDeviceCoordinates = 1,
  }

  public enum ArCameraConfigFacingDirection : int {
    Back = 0,
    Front = 1,
  }

  public enum ArFutureState : int {
    Pending = 0,
    Cancelled = 1,
    Done = 2,
  }

  public enum ArGeospatialAnchorType : int {
    Unknown = 0,
    Wgs84 = 1,
    Terrain = 2,
    Rooftop = 3,
  }

  public enum ArGeospatialCreatorPlatform : int {
    Unknown = 0,
    Disabled = 1,
    Other = 2,
    ArcoreExtensionsUnity = 3,
    AdobeAero = 4,
  }

  [Flags]
  public enum ArCameraConfigTargetFps : uint {
    Fps30 = 1,
    Fps60 = 2,
  }

  [Flags]
  public enum ArCameraConfigDepthSensorUsage : uint {
    RequireAndUse = 1,
    DoNotUse = 2,
  }

  [Flags]
  public enum ArCameraConfigStereoCameraUsage : uint {
    RequireAndUse = 1,
    DoNotUse = 2,
  }

  public enum ArFeatureMapQuality : int {
    Insufficient = 0,
    Sufficient = 1,
    Good = 2,
  }

  public enum ArPlaybackStatus : int {
    None = 0,
    Ok = 1,
    IoError = 2,
    Finished = 3,
  }

  public enum ArImageFormat : int {
    Invalid = 0,
    Yuv420888 = 35,
    Depth16 = 1144402265,
    D16 = 48,
    DFp32 = 51,
    Y8 = 538982489,
    RgbaFp16 = 22,
  }

  public enum ArEarthState : int {
    Enabled = 0,
    ErrorInternal = -1,
    ErrorGeospatialModeDisabled = -2,
    ErrorNotAuthorized = -3,
    ErrorResourceExhausted = -4,
    ErrorApkVersionTooOld = -5,
  }

  public enum ArTerrainAnchorState : int {
    None = 0,
    [Obsolete("Not returned by async APIs - replaced by AR_FUTURE_STATE_PENDING.")]
    TaskInProgress = 1,
    Success = 2,
    ErrorInternal = -1,
    ErrorNotAuthorized = -2,
    ErrorUnsupportedLocation = -3,
  }

  public enum ArRooftopAnchorState : int {
    None = 0,
    Success = 1,
    ErrorInternal = -1,
    ErrorNotAuthorized = -2,
    ErrorUnsupportedLocation = -3,
  }

  public enum ArVpsAvailability : int {
    Unknown = 0,
    Available = 1,
    Unavailable = 2,
    ErrorInternal = -1,
    ErrorNetworkConnection = -2,
    ErrorNotAuthorized = -3,
    ErrorResourceExhausted = -4,
  }

  public readonly partial struct ArConfig : IEquatable<ArConfig>, IObject<ArConfig>, IValueType, IDisposable {
    readonly nint _self;
    ArConfig(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArConfig FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArConfig other && this == other;
    public static implicit operator bool(ArConfig value) => value._self != 0;
    public static readonly ArConfig Null = new(0);
    public bool Equals(ArConfig other) => _self == other._self;
    public static bool operator ==(ArConfig lhs, ArConfig rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArConfig lhs, ArConfig rhs) => lhs._self != rhs._self;
    ArConfig IObject<ArConfig>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArConfig(ArSession session) {
      Profiler.BeginSample("ArConfig_create");
      ArConfig_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArConfig_destroy");
      ArConfig_destroy(this);
      Profiler.EndSample();
    }
    public ArLightEstimationMode GetLightEstimationMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getLightEstimationMode");
      ArConfig_getLightEstimationMode(session, this, out var lightEstimationMode);
      Profiler.EndSample();
      return lightEstimationMode;
    }
    public void SetLightEstimationMode(ArSession session, ArLightEstimationMode lightEstimationMode) {
      Profiler.BeginSample("ArConfig_setLightEstimationMode");
      ArConfig_setLightEstimationMode(session, this, lightEstimationMode);
      Profiler.EndSample();
    }
    public ArPlaneFindingMode GetPlaneFindingMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getPlaneFindingMode");
      ArConfig_getPlaneFindingMode(session, this, out var planeFindingMode);
      Profiler.EndSample();
      return planeFindingMode;
    }
    public void SetPlaneFindingMode(ArSession session, ArPlaneFindingMode planeFindingMode) {
      Profiler.BeginSample("ArConfig_setPlaneFindingMode");
      ArConfig_setPlaneFindingMode(session, this, planeFindingMode);
      Profiler.EndSample();
    }
    public ArUpdateMode GetUpdateMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getUpdateMode");
      ArConfig_getUpdateMode(session, this, out var updateMode);
      Profiler.EndSample();
      return updateMode;
    }
    public void SetUpdateMode(ArSession session, ArUpdateMode updateMode) {
      Profiler.BeginSample("ArConfig_setUpdateMode");
      ArConfig_setUpdateMode(session, this, updateMode);
      Profiler.EndSample();
    }
    public ArCloudAnchorMode GetCloudAnchorMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getCloudAnchorMode");
      ArConfig_getCloudAnchorMode(session, this, out var outCloudAnchorMode);
      Profiler.EndSample();
      return outCloudAnchorMode;
    }
    public void SetCloudAnchorMode(ArSession session, ArCloudAnchorMode cloudAnchorMode) {
      Profiler.BeginSample("ArConfig_setCloudAnchorMode");
      ArConfig_setCloudAnchorMode(session, this, cloudAnchorMode);
      Profiler.EndSample();
    }
    public void SetAugmentedImageDatabase(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase) {
      Profiler.BeginSample("ArConfig_setAugmentedImageDatabase");
      ArConfig_setAugmentedImageDatabase(session, this, augmentedImageDatabase);
      Profiler.EndSample();
    }
    public void GetAugmentedImageDatabase(ArSession session, ArAugmentedImageDatabase outAugmentedImageDatabase) {
      Profiler.BeginSample("ArConfig_getAugmentedImageDatabase");
      ArConfig_getAugmentedImageDatabase(session, this, outAugmentedImageDatabase);
      Profiler.EndSample();
    }
    public ArTextureUpdateMode GetTextureUpdateMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getTextureUpdateMode");
      ArConfig_getTextureUpdateMode(session, this, out var outTextureUpdateMode);
      Profiler.EndSample();
      return outTextureUpdateMode;
    }
    public void SetTextureUpdateMode(ArSession session, ArTextureUpdateMode textureUpdateMode) {
      Profiler.BeginSample("ArConfig_setTextureUpdateMode");
      ArConfig_setTextureUpdateMode(session, this, textureUpdateMode);
      Profiler.EndSample();
    }
    public ArAugmentedFaceMode GetAugmentedFaceMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getAugmentedFaceMode");
      ArConfig_getAugmentedFaceMode(session, this, out var augmentedFaceMode);
      Profiler.EndSample();
      return augmentedFaceMode;
    }
    public void SetAugmentedFaceMode(ArSession session, ArAugmentedFaceMode augmentedFaceMode) {
      Profiler.BeginSample("ArConfig_setAugmentedFaceMode");
      ArConfig_setAugmentedFaceMode(session, this, augmentedFaceMode);
      Profiler.EndSample();
    }
    public void SetFocusMode(ArSession session, ArFocusMode focusMode) {
      Profiler.BeginSample("ArConfig_setFocusMode");
      ArConfig_setFocusMode(session, this, focusMode);
      Profiler.EndSample();
    }
    public ArFocusMode GetFocusMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getFocusMode");
      ArConfig_getFocusMode(session, this, out var focusMode);
      Profiler.EndSample();
      return focusMode;
    }
    public ArFlashMode GetFlashMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getFlashMode");
      ArConfig_getFlashMode(session, this, out var outFlashMode);
      Profiler.EndSample();
      return outFlashMode;
    }
    public void SetFlashMode(ArSession session, ArFlashMode flashMode) {
      Profiler.BeginSample("ArConfig_setFlashMode");
      ArConfig_setFlashMode(session, this, flashMode);
      Profiler.EndSample();
    }
    public ArImageStabilizationMode GetImageStabilizationMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getImageStabilizationMode");
      ArConfig_getImageStabilizationMode(session, this, out var outImageStabilizationMode);
      Profiler.EndSample();
      return outImageStabilizationMode;
    }
    public void SetImageStabilizationMode(ArSession session, ArImageStabilizationMode imageStabilizationMode) {
      Profiler.BeginSample("ArConfig_setImageStabilizationMode");
      ArConfig_setImageStabilizationMode(session, this, imageStabilizationMode);
      Profiler.EndSample();
    }
    public void SetGeospatialMode(ArSession session, ArGeospatialMode geospatialMode) {
      Profiler.BeginSample("ArConfig_setGeospatialMode");
      ArConfig_setGeospatialMode(session, this, geospatialMode);
      Profiler.EndSample();
    }
    public ArGeospatialMode GetGeospatialMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getGeospatialMode");
      ArConfig_getGeospatialMode(session, this, out var outGeospatialMode);
      Profiler.EndSample();
      return outGeospatialMode;
    }
    public void SetStreetscapeGeometryMode(ArSession session, ArStreetscapeGeometryMode streetscapeGeometryMode) {
      Profiler.BeginSample("ArConfig_setStreetscapeGeometryMode");
      ArConfig_setStreetscapeGeometryMode(session, this, streetscapeGeometryMode);
      Profiler.EndSample();
    }
    public ArStreetscapeGeometryMode GetStreetscapeGeometryMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getStreetscapeGeometryMode");
      ArConfig_getStreetscapeGeometryMode(session, this, out var outStreetscapeGeometryMode);
      Profiler.EndSample();
      return outStreetscapeGeometryMode;
    }
    public ArDepthMode GetDepthMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getDepthMode");
      ArConfig_getDepthMode(session, this, out var outDepthMode);
      Profiler.EndSample();
      return outDepthMode;
    }
    public ArSemanticMode GetSemanticMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getSemanticMode");
      ArConfig_getSemanticMode(session, this, out var outSemanticMode);
      Profiler.EndSample();
      return outSemanticMode;
    }
    public void SetDepthMode(ArSession session, ArDepthMode mode) {
      Profiler.BeginSample("ArConfig_setDepthMode");
      ArConfig_setDepthMode(session, this, mode);
      Profiler.EndSample();
    }
    public void SetSemanticMode(ArSession session, ArSemanticMode semanticMode) {
      Profiler.BeginSample("ArConfig_setSemanticMode");
      ArConfig_setSemanticMode(session, this, semanticMode);
      Profiler.EndSample();
    }
    public void SetInstantPlacementMode(ArSession session, ArInstantPlacementMode instantPlacementMode) {
      Profiler.BeginSample("ArConfig_setInstantPlacementMode");
      ArConfig_setInstantPlacementMode(session, this, instantPlacementMode);
      Profiler.EndSample();
    }
    public ArInstantPlacementMode GetInstantPlacementMode(ArSession session) {
      Profiler.BeginSample("ArConfig_getInstantPlacementMode");
      ArConfig_getInstantPlacementMode(session, this, out var instantPlacementMode);
      Profiler.EndSample();
      return instantPlacementMode;
    }
  }

  public readonly partial struct ArCameraConfig : IEquatable<ArCameraConfig>, IObject<ArCameraConfig>, IValueType, IDisposable {
    readonly nint _self;
    ArCameraConfig(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArCameraConfig FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArCameraConfig other && this == other;
    public static implicit operator bool(ArCameraConfig value) => value._self != 0;
    public static readonly ArCameraConfig Null = new(0);
    public bool Equals(ArCameraConfig other) => _self == other._self;
    public static bool operator ==(ArCameraConfig lhs, ArCameraConfig rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArCameraConfig lhs, ArCameraConfig rhs) => lhs._self != rhs._self;
    ArCameraConfig IObject<ArCameraConfig>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArCameraConfig(ArSession session) {
      Profiler.BeginSample("ArCameraConfig_create");
      ArCameraConfig_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArCameraConfig_destroy");
      ArCameraConfig_destroy(this);
      Profiler.EndSample();
    }
    public void GetImageDimensions(ArSession session, out int outWidth, out int outHeight) {
      Profiler.BeginSample("ArCameraConfig_getImageDimensions");
      ArCameraConfig_getImageDimensions(session, this, out outWidth, out outHeight);
      Profiler.EndSample();
    }
    public void GetTextureDimensions(ArSession session, out int outWidth, out int outHeight) {
      Profiler.BeginSample("ArCameraConfig_getTextureDimensions");
      ArCameraConfig_getTextureDimensions(session, this, out outWidth, out outHeight);
      Profiler.EndSample();
    }
    public void GetFpsRange(ArSession session, out int outMinFps, out int outMaxFps) {
      Profiler.BeginSample("ArCameraConfig_getFpsRange");
      ArCameraConfig_getFpsRange(session, this, out outMinFps, out outMaxFps);
      Profiler.EndSample();
    }
    public ArCameraConfigDepthSensorUsage GetDepthSensorUsage(ArSession session) {
      Profiler.BeginSample("ArCameraConfig_getDepthSensorUsage");
      ArCameraConfig_getDepthSensorUsage(session, this, out var outDepthSensorUsage);
      Profiler.EndSample();
      return outDepthSensorUsage;
    }
    public unsafe sbyte* GetCameraId(ArSession session) {
      Profiler.BeginSample("ArCameraConfig_getCameraId");
      ArCameraConfig_getCameraId(session, this, out var outCameraId);
      Profiler.EndSample();
      return outCameraId;
    }
    public ArCameraConfigFacingDirection GetFacingDirection(ArSession session) {
      Profiler.BeginSample("ArCameraConfig_getFacingDirection");
      ArCameraConfig_getFacingDirection(session, this, out var outFacing);
      Profiler.EndSample();
      return outFacing;
    }
    public ArCameraConfigStereoCameraUsage GetStereoCameraUsage(ArSession session) {
      Profiler.BeginSample("ArCameraConfig_getStereoCameraUsage");
      ArCameraConfig_getStereoCameraUsage(session, this, out var outStereoCameraUsage);
      Profiler.EndSample();
      return outStereoCameraUsage;
    }
  }

  public readonly partial struct ArCameraConfigList : IEquatable<ArCameraConfigList>, IObject<ArCameraConfigList>, IValueType, IDisposable {
    readonly nint _self;
    ArCameraConfigList(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArCameraConfigList FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArCameraConfigList other && this == other;
    public static implicit operator bool(ArCameraConfigList value) => value._self != 0;
    public static readonly ArCameraConfigList Null = new(0);
    public bool Equals(ArCameraConfigList other) => _self == other._self;
    public static bool operator ==(ArCameraConfigList lhs, ArCameraConfigList rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArCameraConfigList lhs, ArCameraConfigList rhs) => lhs._self != rhs._self;
    ArCameraConfigList IObject<ArCameraConfigList>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArCameraConfigList(ArSession session) {
      Profiler.BeginSample("ArCameraConfigList_create");
      ArCameraConfigList_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArCameraConfigList_destroy");
      ArCameraConfigList_destroy(this);
      Profiler.EndSample();
    }
    public int GetSize(ArSession session) {
      Profiler.BeginSample("ArCameraConfigList_getSize");
      ArCameraConfigList_getSize(session, this, out var outSize);
      Profiler.EndSample();
      return outSize;
    }
    public void GetItem(ArSession session, int index, ArCameraConfig outCameraConfig) {
      Profiler.BeginSample("ArCameraConfigList_getItem");
      ArCameraConfigList_getItem(session, this, index, outCameraConfig);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArCameraConfigFilter : IEquatable<ArCameraConfigFilter>, IObject<ArCameraConfigFilter>, IValueType, IDisposable {
    readonly nint _self;
    ArCameraConfigFilter(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArCameraConfigFilter FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArCameraConfigFilter other && this == other;
    public static implicit operator bool(ArCameraConfigFilter value) => value._self != 0;
    public static readonly ArCameraConfigFilter Null = new(0);
    public bool Equals(ArCameraConfigFilter other) => _self == other._self;
    public static bool operator ==(ArCameraConfigFilter lhs, ArCameraConfigFilter rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArCameraConfigFilter lhs, ArCameraConfigFilter rhs) => lhs._self != rhs._self;
    ArCameraConfigFilter IObject<ArCameraConfigFilter>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArCameraConfigFilter(ArSession session) {
      Profiler.BeginSample("ArCameraConfigFilter_create");
      ArCameraConfigFilter_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArCameraConfigFilter_destroy");
      ArCameraConfigFilter_destroy(this);
      Profiler.EndSample();
    }
    public void SetTargetFps(ArSession session, ArCameraConfigTargetFps fpsFilters /* changed from uint */) {
      Profiler.BeginSample("ArCameraConfigFilter_setTargetFps");
      ArCameraConfigFilter_setTargetFps(session, this, fpsFilters);
      Profiler.EndSample();
    }
    public ArCameraConfigTargetFps GetTargetFps(ArSession session) {
      Profiler.BeginSample("ArCameraConfigFilter_getTargetFps");
      ArCameraConfigFilter_getTargetFps(session, this, out var outFpsFilters);
      Profiler.EndSample();
      return outFpsFilters;
    }
    public void SetDepthSensorUsage(ArSession session, ArCameraConfigDepthSensorUsage depthSensorUsageFilters /* changed from uint */) {
      Profiler.BeginSample("ArCameraConfigFilter_setDepthSensorUsage");
      ArCameraConfigFilter_setDepthSensorUsage(session, this, depthSensorUsageFilters);
      Profiler.EndSample();
    }
    public ArCameraConfigDepthSensorUsage GetDepthSensorUsage(ArSession session) {
      Profiler.BeginSample("ArCameraConfigFilter_getDepthSensorUsage");
      ArCameraConfigFilter_getDepthSensorUsage(session, this, out var outDepthSensorUsage);
      Profiler.EndSample();
      return outDepthSensorUsage;
    }
    public void SetStereoCameraUsage(ArSession session, ArCameraConfigStereoCameraUsage stereoCameraUsageFilters /* changed from uint */) {
      Profiler.BeginSample("ArCameraConfigFilter_setStereoCameraUsage");
      ArCameraConfigFilter_setStereoCameraUsage(session, this, stereoCameraUsageFilters);
      Profiler.EndSample();
    }
    public ArCameraConfigStereoCameraUsage GetStereoCameraUsage(ArSession session) {
      Profiler.BeginSample("ArCameraConfigFilter_getStereoCameraUsage");
      ArCameraConfigFilter_getStereoCameraUsage(session, this, out var outStereoCameraUsage);
      Profiler.EndSample();
      return outStereoCameraUsage;
    }
    public void SetFacingDirection(ArSession session, ArCameraConfigFacingDirection facingDirectionFilter) {
      Profiler.BeginSample("ArCameraConfigFilter_setFacingDirection");
      ArCameraConfigFilter_setFacingDirection(session, this, facingDirectionFilter);
      Profiler.EndSample();
    }
    public ArCameraConfigFacingDirection GetFacingDirection(ArSession session) {
      Profiler.BeginSample("ArCameraConfigFilter_getFacingDirection");
      ArCameraConfigFilter_getFacingDirection(session, this, out var outFacingDirectionFilter);
      Profiler.EndSample();
      return outFacingDirectionFilter;
    }
  }

  public readonly partial struct ArRecordingConfig : IEquatable<ArRecordingConfig>, IObject<ArRecordingConfig>, IValueType, IDisposable {
    readonly nint _self;
    ArRecordingConfig(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArRecordingConfig FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArRecordingConfig other && this == other;
    public static implicit operator bool(ArRecordingConfig value) => value._self != 0;
    public static readonly ArRecordingConfig Null = new(0);
    public bool Equals(ArRecordingConfig other) => _self == other._self;
    public static bool operator ==(ArRecordingConfig lhs, ArRecordingConfig rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArRecordingConfig lhs, ArRecordingConfig rhs) => lhs._self != rhs._self;
    ArRecordingConfig IObject<ArRecordingConfig>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArRecordingConfig(ArSession session) {
      Profiler.BeginSample("ArRecordingConfig_create");
      ArRecordingConfig_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArRecordingConfig_destroy");
      ArRecordingConfig_destroy(this);
      Profiler.EndSample();
    }
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public unsafe sbyte* GetMp4DatasetFilePath(ArSession session) {
      Profiler.BeginSample("ArRecordingConfig_getMp4DatasetFilePath");
      ArRecordingConfig_getMp4DatasetFilePath(session, this, out var outMp4DatasetFilePath);
      Profiler.EndSample();
      return outMp4DatasetFilePath;
    }
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public unsafe void SetMp4DatasetFilePath(ArSession session, sbyte* mp4DatasetFilePath) {
      Profiler.BeginSample("ArRecordingConfig_setMp4DatasetFilePath");
      ArRecordingConfig_setMp4DatasetFilePath(session, this, mp4DatasetFilePath);
      Profiler.EndSample();
    }
    public unsafe sbyte* GetMp4DatasetUri(ArSession session) {
      Profiler.BeginSample("ArRecordingConfig_getMp4DatasetUri");
      ArRecordingConfig_getMp4DatasetUri(session, this, out var outMp4DatasetUri);
      Profiler.EndSample();
      return outMp4DatasetUri;
    }
    public unsafe void SetMp4DatasetUri(ArSession session, sbyte* mp4DatasetUri) {
      Profiler.BeginSample("ArRecordingConfig_setMp4DatasetUri");
      ArRecordingConfig_setMp4DatasetUri(session, this, mp4DatasetUri);
      Profiler.EndSample();
    }
    public int GetAutoStopOnPause(ArSession session) {
      Profiler.BeginSample("ArRecordingConfig_getAutoStopOnPause");
      ArRecordingConfig_getAutoStopOnPause(session, this, out var outConfigEnabled);
      Profiler.EndSample();
      return outConfigEnabled;
    }
    public void SetAutoStopOnPause(ArSession session, int configEnabled) {
      Profiler.BeginSample("ArRecordingConfig_setAutoStopOnPause");
      ArRecordingConfig_setAutoStopOnPause(session, this, configEnabled);
      Profiler.EndSample();
    }
    public int GetRecordingRotation(ArSession session) {
      Profiler.BeginSample("ArRecordingConfig_getRecordingRotation");
      ArRecordingConfig_getRecordingRotation(session, this, out var outRecordingRotation);
      Profiler.EndSample();
      return outRecordingRotation;
    }
    public void SetRecordingRotation(ArSession session, int recordingRotation) {
      Profiler.BeginSample("ArRecordingConfig_setRecordingRotation");
      ArRecordingConfig_setRecordingRotation(session, this, recordingRotation);
      Profiler.EndSample();
    }
    public void AddTrack(ArSession session, ArTrack track) {
      Profiler.BeginSample("ArRecordingConfig_addTrack");
      ArRecordingConfig_addTrack(session, this, track);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArTrack : IEquatable<ArTrack>, IObject<ArTrack>, IValueType, IDisposable {
    readonly nint _self;
    ArTrack(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArTrack FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArTrack other && this == other;
    public static implicit operator bool(ArTrack value) => value._self != 0;
    public static readonly ArTrack Null = new(0);
    public bool Equals(ArTrack other) => _self == other._self;
    public static bool operator ==(ArTrack lhs, ArTrack rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArTrack lhs, ArTrack rhs) => lhs._self != rhs._self;
    ArTrack IObject<ArTrack>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArTrack(ArSession session) {
      Profiler.BeginSample("ArTrack_create");
      ArTrack_create(session, out this);
      Profiler.EndSample();
    }
    public void SetId(ArSession session, in Guid trackIdUuid16) {
      Profiler.BeginSample("ArTrack_setId");
      ArTrack_setId(session, this, in trackIdUuid16);
      Profiler.EndSample();
    }
    public unsafe void SetMetadata(ArSession session, byte* trackMetadataBuffer, ulong trackMetadataBufferSize) {
      Profiler.BeginSample("ArTrack_setMetadata");
      ArTrack_setMetadata(session, this, trackMetadataBuffer, trackMetadataBufferSize);
      Profiler.EndSample();
    }
    public unsafe void SetMimeType(ArSession session, sbyte* mimeType) {
      Profiler.BeginSample("ArTrack_setMimeType");
      ArTrack_setMimeType(session, this, mimeType);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArTrack_destroy");
      ArTrack_destroy(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArSession : IEquatable<ArSession>, IObject<ArSession>, IValueType, IDisposable {
    readonly nint _self;
    ArSession(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArSession FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArSession other && this == other;
    public static implicit operator bool(ArSession value) => value._self != 0;
    public static readonly ArSession Null = new(0);
    public bool Equals(ArSession other) => _self == other._self;
    public static bool operator ==(ArSession lhs, ArSession rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArSession lhs, ArSession rhs) => lhs._self != rhs._self;
    ArSession IObject<ArSession>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static unsafe ArStatus Create(void* env, void* context, out ArSession outSessionPointer) {
      Profiler.BeginSample("ArSession_create");
      var returnValue = ArSession_create(env, context, out outSessionPointer);
      Profiler.EndSample();
      return returnValue;
    }
    public static unsafe ArStatus CreateWithFeatures(void* env, void* context, ArSessionFeature* features, out ArSession outSessionPointer) {
      Profiler.BeginSample("ArSession_createWithFeatures");
      var returnValue = ArSession_createWithFeatures(env, context, features, out outSessionPointer);
      Profiler.EndSample();
      return returnValue;
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArSession_destroy");
      ArSession_destroy(this);
      Profiler.EndSample();
    }
    [Obsolete("Deprecated in release 1.2.0. Please see function documentation")]
    public ArStatus CheckSupported(ArConfig config) {
      Profiler.BeginSample("ArSession_checkSupported");
      var returnValue = ArSession_checkSupported(this, config);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus Configure(ArConfig config) {
      Profiler.BeginSample("ArSession_configure");
      var returnValue = ArSession_configure(this, config);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetConfig(ArConfig outConfig) {
      Profiler.BeginSample("ArSession_getConfig");
      ArSession_getConfig(this, outConfig);
      Profiler.EndSample();
    }
    public ArStatus Resume() {
      Profiler.BeginSample("ArSession_resume");
      var returnValue = ArSession_resume(this);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus Pause() {
      Profiler.BeginSample("ArSession_pause");
      var returnValue = ArSession_pause(this);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe void SetCameraTextureNames(int numberOfTextures, uint* textureIds) {
      Profiler.BeginSample("ArSession_setCameraTextureNames");
      ArSession_setCameraTextureNames(this, numberOfTextures, textureIds);
      Profiler.EndSample();
    }
    public void SetCameraTextureName(uint textureId) {
      Profiler.BeginSample("ArSession_setCameraTextureName");
      ArSession_setCameraTextureName(this, textureId);
      Profiler.EndSample();
    }
    public void SetDisplayGeometry(ASurfaceRotation rotation /* changed from int */, int width, int height) {
      Profiler.BeginSample("ArSession_setDisplayGeometry");
      ArSession_setDisplayGeometry(this, rotation, width, height);
      Profiler.EndSample();
    }
    public ArStatus Update(ArFrame outFrame) {
      Profiler.BeginSample("ArSession_update");
      var returnValue = ArSession_update(this, outFrame);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireNewAnchor(ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArSession_acquireNewAnchor");
      var returnValue = ArSession_acquireNewAnchor(this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAllAnchors(ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArSession_getAllAnchors");
      ArSession_getAllAnchors(this, outAnchorList);
      Profiler.EndSample();
    }
    public void GetAllTrackables(ArTrackableType filterType, ArTrackableList outTrackableList) {
      Profiler.BeginSample("ArSession_getAllTrackables");
      ArSession_getAllTrackables(this, filterType, outTrackableList);
      Profiler.EndSample();
    }
    public ArStatus EstimateFeatureMapQualityForHosting(ArPose pose, out ArFeatureMapQuality outFeatureMapQuality) {
      Profiler.BeginSample("ArSession_estimateFeatureMapQualityForHosting");
      var returnValue = ArSession_estimateFeatureMapQualityForHosting(this, pose, out outFeatureMapQuality);
      Profiler.EndSample();
      return returnValue;
    }
    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public ArStatus HostAndAcquireNewCloudAnchor(ArAnchor anchor, out ArAnchor outCloudAnchor) {
      Profiler.BeginSample("ArSession_hostAndAcquireNewCloudAnchor");
      var returnValue = ArSession_hostAndAcquireNewCloudAnchor(this, anchor, out outCloudAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    [Obsolete("Use @c ::ArSession_resolveCloudAnchorAsync instead.")]
    public unsafe ArStatus ResolveAndAcquireNewCloudAnchor(sbyte* cloudAnchorId, out ArAnchor outCloudAnchor) {
      Profiler.BeginSample("ArSession_resolveAndAcquireNewCloudAnchor");
      var returnValue = ArSession_resolveAndAcquireNewCloudAnchor(this, cloudAnchorId, out outCloudAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public ArStatus HostAndAcquireNewCloudAnchorWithTtl(ArAnchor anchor, int ttlDays, out ArAnchor outCloudAnchor) {
      Profiler.BeginSample("ArSession_hostAndAcquireNewCloudAnchorWithTtl");
      var returnValue = ArSession_hostAndAcquireNewCloudAnchorWithTtl(this, anchor, ttlDays, out outCloudAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus HostCloudAnchorAsync(ArAnchor anchor, int ttlDays, void* context, ArHostCloudAnchorCallback callback, out ArHostCloudAnchorFuture outFuture) {
      Profiler.BeginSample("ArSession_hostCloudAnchorAsync");
      var returnValue = ArSession_hostCloudAnchorAsync(this, anchor, ttlDays, context, callback, out outFuture);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus ResolveCloudAnchorAsync(sbyte* cloudAnchorId, void* context, ArResolveCloudAnchorCallback callback, out ArResolveCloudAnchorFuture outFuture) {
      Profiler.BeginSample("ArSession_resolveCloudAnchorAsync");
      var returnValue = ArSession_resolveCloudAnchorAsync(this, cloudAnchorId, context, callback, out outFuture);
      Profiler.EndSample();
      return returnValue;
    }
    [Obsolete("Deprecated in release 1.11.0. Please see function documentation.")]
    public void GetSupportedCameraConfigs(ArCameraConfigList list) {
      Profiler.BeginSample("ArSession_getSupportedCameraConfigs");
      ArSession_getSupportedCameraConfigs(this, list);
      Profiler.EndSample();
    }
    public ArStatus SetCameraConfig(ArCameraConfig cameraConfig) {
      Profiler.BeginSample("ArSession_setCameraConfig");
      var returnValue = ArSession_setCameraConfig(this, cameraConfig);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetCameraConfig(ArCameraConfig outCameraConfig) {
      Profiler.BeginSample("ArSession_getCameraConfig");
      ArSession_getCameraConfig(this, outCameraConfig);
      Profiler.EndSample();
    }
    public void GetSupportedCameraConfigsWithFilter(ArCameraConfigFilter filter, ArCameraConfigList list) {
      Profiler.BeginSample("ArSession_getSupportedCameraConfigsWithFilter");
      ArSession_getSupportedCameraConfigsWithFilter(this, filter, list);
      Profiler.EndSample();
    }
    public ArEarth AcquireEarth() {
      Profiler.BeginSample("ArSession_acquireEarth");
      ArSession_acquireEarth(this, out var outEarth);
      Profiler.EndSample();
      return outEarth;
    }
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public unsafe ArStatus SetPlaybackDataset(sbyte* mp4DatasetFilePath) {
      Profiler.BeginSample("ArSession_setPlaybackDataset");
      var returnValue = ArSession_setPlaybackDataset(this, mp4DatasetFilePath);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus SetPlaybackDatasetUri(sbyte* mp4DatasetUri) {
      Profiler.BeginSample("ArSession_setPlaybackDatasetUri");
      var returnValue = ArSession_setPlaybackDatasetUri(this, mp4DatasetUri);
      Profiler.EndSample();
      return returnValue;
    }
    public ArPlaybackStatus PlaybackStatus {
      get {
        ArSession_getPlaybackStatus(this, out var outPlaybackStatus);
        return outPlaybackStatus;
      }
    }
    public ArStatus StartRecording(ArRecordingConfig recordingConfig) {
      Profiler.BeginSample("ArSession_startRecording");
      var returnValue = ArSession_startRecording(this, recordingConfig);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus StopRecording() {
      Profiler.BeginSample("ArSession_stopRecording");
      var returnValue = ArSession_stopRecording(this);
      Profiler.EndSample();
      return returnValue;
    }
    public ArRecordingStatus RecordingStatus {
      get {
        ArSession_getRecordingStatus(this, out var outRecordingStatus);
        return outRecordingStatus;
      }
    }
    public bool IsDepthModeSupported(ArDepthMode depthMode) {
      Profiler.BeginSample("ArSession_isDepthModeSupported");
      ArSession_isDepthModeSupported(this, depthMode, out var outIsSupported);
      Profiler.EndSample();
      return outIsSupported != 0;
    }
    public bool IsImageStabilizationModeSupported(ArImageStabilizationMode imageStabilizationMode) {
      Profiler.BeginSample("ArSession_isImageStabilizationModeSupported");
      ArSession_isImageStabilizationModeSupported(this, imageStabilizationMode, out var outIsSupported);
      Profiler.EndSample();
      return outIsSupported != 0;
    }
    public bool IsSemanticModeSupported(ArSemanticMode semanticMode) {
      Profiler.BeginSample("ArSession_isSemanticModeSupported");
      ArSession_isSemanticModeSupported(this, semanticMode, out var outIsSupported);
      Profiler.EndSample();
      return outIsSupported != 0;
    }
    public bool IsGeospatialModeSupported(ArGeospatialMode geospatialMode) {
      Profiler.BeginSample("ArSession_isGeospatialModeSupported");
      ArSession_isGeospatialModeSupported(this, geospatialMode, out var outIsSupported);
      Profiler.EndSample();
      return outIsSupported != 0;
    }
    public unsafe ArStatus CheckVpsAvailabilityAsync(double latitudeDegrees, double longitudeDegrees, void* context, ArVpsAvailabilityCallback callback, out ArVpsAvailabilityFuture outFuture) {
      Profiler.BeginSample("ArSession_checkVpsAvailabilityAsync");
      var returnValue = ArSession_checkVpsAvailabilityAsync(this, latitudeDegrees, longitudeDegrees, context, callback, out outFuture);
      Profiler.EndSample();
      return returnValue;
    }
  }

  public readonly partial struct ArPose : IEquatable<ArPose>, IObject<ArPose>, IValueType, IDisposable {
    readonly nint _self;
    ArPose(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArPose FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArPose other && this == other;
    public static implicit operator bool(ArPose value) => value._self != 0;
    public static readonly ArPose Null = new(0);
    public bool Equals(ArPose other) => _self == other._self;
    public static bool operator ==(ArPose lhs, ArPose rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArPose lhs, ArPose rhs) => lhs._self != rhs._self;
    ArPose IObject<ArPose>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public unsafe ArPose(ArSession session, float* poseRaw) {
      Profiler.BeginSample("ArPose_create");
      ArPose_create(session, poseRaw, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArPose_destroy");
      ArPose_destroy(this);
      Profiler.EndSample();
    }
    public unsafe void GetPoseRaw(ArSession session, float* outPoseRaw7) {
      Profiler.BeginSample("ArPose_getPoseRaw");
      ArPose_getPoseRaw(session, this, outPoseRaw7);
      Profiler.EndSample();
    }
    public unsafe void GetMatrix(ArSession session, float* outMatrixColMajor4x4) {
      Profiler.BeginSample("ArPose_getMatrix");
      ArPose_getMatrix(session, this, outMatrixColMajor4x4);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArCamera : IEquatable<ArCamera>, IObject<ArCamera>, IReferenceType, IDisposable, ILongLived {
    readonly nint _self;
    ArCamera(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArCamera FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArCamera other && this == other;
    public static implicit operator bool(ArCamera value) => value._self != 0;
    public static readonly ArCamera Null = new(0);
    public bool Equals(ArCamera other) => _self == other._self;
    public static bool operator ==(ArCamera lhs, ArCamera rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArCamera lhs, ArCamera rhs) => lhs._self != rhs._self;
    ArCamera IObject<ArCamera>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public void GetPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArCamera_getPose");
      ArCamera_getPose(session, this, outPose);
      Profiler.EndSample();
    }
    public void GetDisplayOrientedPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArCamera_getDisplayOrientedPose");
      ArCamera_getDisplayOrientedPose(session, this, outPose);
      Profiler.EndSample();
    }
    public unsafe void GetViewMatrix(ArSession session, float* outColMajor4x4) {
      Profiler.BeginSample("ArCamera_getViewMatrix");
      ArCamera_getViewMatrix(session, this, outColMajor4x4);
      Profiler.EndSample();
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArCamera_getTrackingState");
      ArCamera_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArTrackingFailureReason GetTrackingFailureReason(ArSession session) {
      Profiler.BeginSample("ArCamera_getTrackingFailureReason");
      ArCamera_getTrackingFailureReason(session, this, out var outTrackingFailureReason);
      Profiler.EndSample();
      return outTrackingFailureReason;
    }
    public unsafe void GetProjectionMatrix(ArSession session, float near, float far, float* destColMajor4x4) {
      Profiler.BeginSample("ArCamera_getProjectionMatrix");
      ArCamera_getProjectionMatrix(session, this, near, far, destColMajor4x4);
      Profiler.EndSample();
    }
    public void GetImageIntrinsics(ArSession session, ArCameraIntrinsics outCameraIntrinsics) {
      Profiler.BeginSample("ArCamera_getImageIntrinsics");
      ArCamera_getImageIntrinsics(session, this, outCameraIntrinsics);
      Profiler.EndSample();
    }
    public void GetTextureIntrinsics(ArSession session, ArCameraIntrinsics outCameraIntrinsics) {
      Profiler.BeginSample("ArCamera_getTextureIntrinsics");
      ArCamera_getTextureIntrinsics(session, this, outCameraIntrinsics);
      Profiler.EndSample();
    }
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArCamera_release");
      ArCamera_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArCameraIntrinsics : IEquatable<ArCameraIntrinsics>, IObject<ArCameraIntrinsics>, IValueType, IDisposable {
    readonly nint _self;
    ArCameraIntrinsics(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArCameraIntrinsics FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArCameraIntrinsics other && this == other;
    public static implicit operator bool(ArCameraIntrinsics value) => value._self != 0;
    public static readonly ArCameraIntrinsics Null = new(0);
    public bool Equals(ArCameraIntrinsics other) => _self == other._self;
    public static bool operator ==(ArCameraIntrinsics lhs, ArCameraIntrinsics rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArCameraIntrinsics lhs, ArCameraIntrinsics rhs) => lhs._self != rhs._self;
    ArCameraIntrinsics IObject<ArCameraIntrinsics>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArCameraIntrinsics(ArSession session) {
      Profiler.BeginSample("ArCameraIntrinsics_create");
      ArCameraIntrinsics_create(session, out this);
      Profiler.EndSample();
    }
    public void GetFocalLength(ArSession session, out float outFx, out float outFy) {
      Profiler.BeginSample("ArCameraIntrinsics_getFocalLength");
      ArCameraIntrinsics_getFocalLength(session, this, out outFx, out outFy);
      Profiler.EndSample();
    }
    public void GetPrincipalPoint(ArSession session, out float outCx, out float outCy) {
      Profiler.BeginSample("ArCameraIntrinsics_getPrincipalPoint");
      ArCameraIntrinsics_getPrincipalPoint(session, this, out outCx, out outCy);
      Profiler.EndSample();
    }
    public void GetImageDimensions(ArSession session, out int outWidth, out int outHeight) {
      Profiler.BeginSample("ArCameraIntrinsics_getImageDimensions");
      ArCameraIntrinsics_getImageDimensions(session, this, out outWidth, out outHeight);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArCameraIntrinsics_destroy");
      ArCameraIntrinsics_destroy(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArFrame : IEquatable<ArFrame>, IObject<ArFrame>, IValueType, IDisposable {
    readonly nint _self;
    ArFrame(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArFrame FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArFrame other && this == other;
    public static implicit operator bool(ArFrame value) => value._self != 0;
    public static readonly ArFrame Null = new(0);
    public bool Equals(ArFrame other) => _self == other._self;
    public static bool operator ==(ArFrame lhs, ArFrame rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArFrame lhs, ArFrame rhs) => lhs._self != rhs._self;
    ArFrame IObject<ArFrame>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public unsafe ArStatus RecordTrackData(ArSession session, in Guid trackIdUuid16, void* payload, ulong payloadSize) {
      Profiler.BeginSample("ArFrame_recordTrackData");
      var returnValue = ArFrame_recordTrackData(session, this, in trackIdUuid16, payload, payloadSize);
      Profiler.EndSample();
      return returnValue;
    }
    public ArFrame(ArSession session) {
      Profiler.BeginSample("ArFrame_create");
      ArFrame_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArFrame_destroy");
      ArFrame_destroy(this);
      Profiler.EndSample();
    }
    public bool GetDisplayGeometryChanged(ArSession session) {
      Profiler.BeginSample("ArFrame_getDisplayGeometryChanged");
      ArFrame_getDisplayGeometryChanged(session, this, out var outGeometryChanged);
      Profiler.EndSample();
      return outGeometryChanged != 0;
    }
    public long GetTimestamp(ArSession session) {
      Profiler.BeginSample("ArFrame_getTimestamp");
      ArFrame_getTimestamp(session, this, out var outTimestampNs);
      Profiler.EndSample();
      return outTimestampNs;
    }
    public void GetAndroidSensorPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArFrame_getAndroidSensorPose");
      ArFrame_getAndroidSensorPose(session, this, outPose);
      Profiler.EndSample();
    }
    [Obsolete("Deprecated in release 1.7.0. Please see function documentation.")]
    public unsafe void TransformDisplayUvCoords(ArSession session, int numElements, float* uvsIn, float* uvsOut) {
      Profiler.BeginSample("ArFrame_transformDisplayUvCoords");
      ArFrame_transformDisplayUvCoords(session, this, numElements, uvsIn, uvsOut);
      Profiler.EndSample();
    }
    public unsafe void TransformCoordinates2d(ArSession session, ArCoordinates2dType inputCoordinates, int numberOfVertices, float* vertices2d, ArCoordinates2dType outputCoordinates, float* outVertices2d) {
      Profiler.BeginSample("ArFrame_transformCoordinates2d");
      ArFrame_transformCoordinates2d(session, this, inputCoordinates, numberOfVertices, vertices2d, outputCoordinates, outVertices2d);
      Profiler.EndSample();
    }
    public unsafe void TransformCoordinates3d(ArSession session, ArCoordinates2dType inputCoordinates, int numberOfVertices, float* vertices2d, ArCoordinates3dType outputCoordinates, float* outVertices3d) {
      Profiler.BeginSample("ArFrame_transformCoordinates3d");
      ArFrame_transformCoordinates3d(session, this, inputCoordinates, numberOfVertices, vertices2d, outputCoordinates, outVertices3d);
      Profiler.EndSample();
    }
    public void HitTest(ArSession session, float pixelX, float pixelY, ArHitResultList hitResultList) {
      Profiler.BeginSample("ArFrame_hitTest");
      ArFrame_hitTest(session, this, pixelX, pixelY, hitResultList);
      Profiler.EndSample();
    }
    public void HitTestInstantPlacement(ArSession session, float pixelX, float pixelY, float approximateDistanceMeters, ArHitResultList hitResultList) {
      Profiler.BeginSample("ArFrame_hitTestInstantPlacement");
      ArFrame_hitTestInstantPlacement(session, this, pixelX, pixelY, approximateDistanceMeters, hitResultList);
      Profiler.EndSample();
    }
    public unsafe void HitTestRay(ArSession session, float* rayOrigin3, float* rayDirection3, ArHitResultList hitResultList) {
      Profiler.BeginSample("ArFrame_hitTestRay");
      ArFrame_hitTestRay(session, this, rayOrigin3, rayDirection3, hitResultList);
      Profiler.EndSample();
    }
    public void GetLightEstimate(ArSession session, ArLightEstimate outLightEstimate) {
      Profiler.BeginSample("ArFrame_getLightEstimate");
      ArFrame_getLightEstimate(session, this, outLightEstimate);
      Profiler.EndSample();
    }
    public ArStatus AcquirePointCloud(ArSession session, out ArPointCloud outPointCloud) {
      Profiler.BeginSample("ArFrame_acquirePointCloud");
      var returnValue = ArFrame_acquirePointCloud(session, this, out outPointCloud);
      Profiler.EndSample();
      return returnValue;
    }
    public ArCamera AcquireCamera(ArSession session) {
      Profiler.BeginSample("ArFrame_acquireCamera");
      ArFrame_acquireCamera(session, this, out var outCamera);
      Profiler.EndSample();
      return outCamera;
    }
    public ArStatus AcquireImageMetadata(ArSession session, out ArImageMetadata outMetadata) {
      Profiler.BeginSample("ArFrame_acquireImageMetadata");
      var returnValue = ArFrame_acquireImageMetadata(session, this, out outMetadata);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireCameraImage(ArSession session, out ArImage outImage) {
      Profiler.BeginSample("ArFrame_acquireCameraImage");
      var returnValue = ArFrame_acquireCameraImage(session, this, out outImage);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetUpdatedAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArFrame_getUpdatedAnchors");
      ArFrame_getUpdatedAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
    public void GetUpdatedTrackables(ArSession session, ArTrackableType filterType, ArTrackableList outTrackableList) {
      Profiler.BeginSample("ArFrame_getUpdatedTrackables");
      ArFrame_getUpdatedTrackables(session, this, filterType, outTrackableList);
      Profiler.EndSample();
    }
    public void GetUpdatedTrackData(ArSession session, in Guid trackIdUuid16, ArTrackDataList outTrackDataList) {
      Profiler.BeginSample("ArFrame_getUpdatedTrackData");
      ArFrame_getUpdatedTrackData(session, this, in trackIdUuid16, outTrackDataList);
      Profiler.EndSample();
    }
    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public ArStatus AcquireDepthImage(ArSession session, out ArImage outDepthImage) {
      Profiler.BeginSample("ArFrame_acquireDepthImage");
      var returnValue = ArFrame_acquireDepthImage(session, this, out outDepthImage);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireDepthImage16Bits(ArSession session, out ArImage outDepthImage) {
      Profiler.BeginSample("ArFrame_acquireDepthImage16Bits");
      var returnValue = ArFrame_acquireDepthImage16Bits(session, this, out outDepthImage);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireDepthImageMeters(ArSession session, out ArImage outDepthImage) {
      Profiler.BeginSample("ArFrame_acquireDepthImageMeters");
      var returnValue = ArFrame_acquireDepthImageMeters(session, this, out outDepthImage);
      Profiler.EndSample();
      return returnValue;
    }
    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireRawDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireRawDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public ArStatus AcquireRawDepthImage(ArSession session, out ArImage outDepthImage) {
      Profiler.BeginSample("ArFrame_acquireRawDepthImage");
      var returnValue = ArFrame_acquireRawDepthImage(session, this, out outDepthImage);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireRawDepthImage16Bits(ArSession session, out ArImage outDepthImage) {
      Profiler.BeginSample("ArFrame_acquireRawDepthImage16Bits");
      var returnValue = ArFrame_acquireRawDepthImage16Bits(session, this, out outDepthImage);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireRawDepthImageMeters(ArSession session, out ArImage outDepthImage) {
      Profiler.BeginSample("ArFrame_acquireRawDepthImageMeters");
      var returnValue = ArFrame_acquireRawDepthImageMeters(session, this, out outDepthImage);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireRawDepthConfidenceImage(ArSession session, out ArImage outConfidenceImage) {
      Profiler.BeginSample("ArFrame_acquireRawDepthConfidenceImage");
      var returnValue = ArFrame_acquireRawDepthConfidenceImage(session, this, out outConfidenceImage);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireSemanticImage(ArSession session, out ArImage outSemanticImage) {
      Profiler.BeginSample("ArFrame_acquireSemanticImage");
      var returnValue = ArFrame_acquireSemanticImage(session, this, out outSemanticImage);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus AcquireSemanticConfidenceImage(ArSession session, out ArImage outSemanticConfidenceImage) {
      Profiler.BeginSample("ArFrame_acquireSemanticConfidenceImage");
      var returnValue = ArFrame_acquireSemanticConfidenceImage(session, this, out outSemanticConfidenceImage);
      Profiler.EndSample();
      return returnValue;
    }
    public ArStatus GetSemanticLabelFraction(ArSession session, ArSemanticLabel queryLabel, out float outFraction) {
      Profiler.BeginSample("ArFrame_getSemanticLabelFraction");
      var returnValue = ArFrame_getSemanticLabelFraction(session, this, queryLabel, out outFraction);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus GetHardwareBuffer(ArSession session, out void* outHardwareBuffer) {
      Profiler.BeginSample("ArFrame_getHardwareBuffer");
      var returnValue = ArFrame_getHardwareBuffer(session, this, out outHardwareBuffer);
      Profiler.EndSample();
      return returnValue;
    }
    public uint GetCameraTextureName(ArSession session) {
      Profiler.BeginSample("ArFrame_getCameraTextureName");
      ArFrame_getCameraTextureName(session, this, out var outTextureId);
      Profiler.EndSample();
      return outTextureId;
    }
  }

  public readonly partial struct ArLightEstimate : IEquatable<ArLightEstimate>, IObject<ArLightEstimate>, IValueType, IDisposable {
    readonly nint _self;
    ArLightEstimate(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArLightEstimate FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArLightEstimate other && this == other;
    public static implicit operator bool(ArLightEstimate value) => value._self != 0;
    public static readonly ArLightEstimate Null = new(0);
    public bool Equals(ArLightEstimate other) => _self == other._self;
    public static bool operator ==(ArLightEstimate lhs, ArLightEstimate rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArLightEstimate lhs, ArLightEstimate rhs) => lhs._self != rhs._self;
    ArLightEstimate IObject<ArLightEstimate>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArLightEstimate(ArSession session) {
      Profiler.BeginSample("ArLightEstimate_create");
      ArLightEstimate_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArLightEstimate_destroy");
      ArLightEstimate_destroy(this);
      Profiler.EndSample();
    }
    public ArLightEstimateState GetState(ArSession session) {
      Profiler.BeginSample("ArLightEstimate_getState");
      ArLightEstimate_getState(session, this, out var outLightEstimateState);
      Profiler.EndSample();
      return outLightEstimateState;
    }
    public float GetPixelIntensity(ArSession session) {
      Profiler.BeginSample("ArLightEstimate_getPixelIntensity");
      ArLightEstimate_getPixelIntensity(session, this, out var outPixelIntensity);
      Profiler.EndSample();
      return outPixelIntensity;
    }
    public unsafe void GetColorCorrection(ArSession session, float* outColorCorrection4) {
      Profiler.BeginSample("ArLightEstimate_getColorCorrection");
      ArLightEstimate_getColorCorrection(session, this, outColorCorrection4);
      Profiler.EndSample();
    }
    public long GetTimestamp(ArSession session) {
      Profiler.BeginSample("ArLightEstimate_getTimestamp");
      ArLightEstimate_getTimestamp(session, this, out var outTimestampNs);
      Profiler.EndSample();
      return outTimestampNs;
    }
    public unsafe void GetEnvironmentalHdrMainLightDirection(ArSession session, float* outDirection3) {
      Profiler.BeginSample("ArLightEstimate_getEnvironmentalHdrMainLightDirection");
      ArLightEstimate_getEnvironmentalHdrMainLightDirection(session, this, outDirection3);
      Profiler.EndSample();
    }
    public unsafe void GetEnvironmentalHdrMainLightIntensity(ArSession session, float* outIntensity3) {
      Profiler.BeginSample("ArLightEstimate_getEnvironmentalHdrMainLightIntensity");
      ArLightEstimate_getEnvironmentalHdrMainLightIntensity(session, this, outIntensity3);
      Profiler.EndSample();
    }
    public unsafe void GetEnvironmentalHdrAmbientSphericalHarmonics(ArSession session, float* outCoefficients27) {
      Profiler.BeginSample("ArLightEstimate_getEnvironmentalHdrAmbientSphericalHarmonics");
      ArLightEstimate_getEnvironmentalHdrAmbientSphericalHarmonics(session, this, outCoefficients27);
      Profiler.EndSample();
    }
    public ArImageCubemap AcquireEnvironmentalHdrCubemap(ArSession session) {
      Profiler.BeginSample("ArLightEstimate_acquireEnvironmentalHdrCubemap");
      ArLightEstimate_acquireEnvironmentalHdrCubemap(session, this, out var outTextures6);
      Profiler.EndSample();
      return outTextures6;
    }
  }

  public readonly partial struct ArPointCloud : IEquatable<ArPointCloud>, IObject<ArPointCloud>, IReferenceType, IDisposable, ITransientLargeData {
    readonly nint _self;
    ArPointCloud(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArPointCloud FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArPointCloud other && this == other;
    public static implicit operator bool(ArPointCloud value) => value._self != 0;
    public static readonly ArPointCloud Null = new(0);
    public bool Equals(ArPointCloud other) => _self == other._self;
    public static bool operator ==(ArPointCloud lhs, ArPointCloud rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArPointCloud lhs, ArPointCloud rhs) => lhs._self != rhs._self;
    ArPointCloud IObject<ArPointCloud>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public int GetNumberOfPoints(ArSession session) {
      Profiler.BeginSample("ArPointCloud_getNumberOfPoints");
      ArPointCloud_getNumberOfPoints(session, this, out var outNumberOfPoints);
      Profiler.EndSample();
      return outNumberOfPoints;
    }
    public unsafe float* GetData(ArSession session) {
      Profiler.BeginSample("ArPointCloud_getData");
      ArPointCloud_getData(session, this, out var outPointCloudData);
      Profiler.EndSample();
      return outPointCloudData;
    }
    public unsafe int* GetPointIds(ArSession session) {
      Profiler.BeginSample("ArPointCloud_getPointIds");
      ArPointCloud_getPointIds(session, this, out var outPointIds);
      Profiler.EndSample();
      return outPointIds;
    }
    public long GetTimestamp(ArSession session) {
      Profiler.BeginSample("ArPointCloud_getTimestamp");
      ArPointCloud_getTimestamp(session, this, out var outTimestampNs);
      Profiler.EndSample();
      return outTimestampNs;
    }
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArPointCloud_release");
      ArPointCloud_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArImageMetadata : IEquatable<ArImageMetadata>, IObject<ArImageMetadata>, IReferenceType, IDisposable, ITransientLargeData {
    readonly nint _self;
    ArImageMetadata(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArImageMetadata FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArImageMetadata other && this == other;
    public static implicit operator bool(ArImageMetadata value) => value._self != 0;
    public static readonly ArImageMetadata Null = new(0);
    public bool Equals(ArImageMetadata other) => _self == other._self;
    public static bool operator ==(ArImageMetadata lhs, ArImageMetadata rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArImageMetadata lhs, ArImageMetadata rhs) => lhs._self != rhs._self;
    ArImageMetadata IObject<ArImageMetadata>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArImageMetadata_release");
      ArImageMetadata_release(this);
      Profiler.EndSample();
    }
    public unsafe void GetAllKeys(ArSession session, out int outNumberOfTags, out uint* outTags) {
      Profiler.BeginSample("ArImageMetadata_getAllKeys");
      ArImageMetadata_getAllKeys(session, this, out outNumberOfTags, out outTags);
      Profiler.EndSample();
    }
    public ArStatus GetConstEntry(ArSession session, uint tag, out ArImageMetadata_const_entry outMetadataEntry) {
      Profiler.BeginSample("ArImageMetadata_getConstEntry");
      var returnValue = ArImageMetadata_getConstEntry(session, this, tag, out outMetadataEntry);
      Profiler.EndSample();
      return returnValue;
    }
  }

  public readonly partial struct ArImage : IEquatable<ArImage>, IObject<ArImage>, IReferenceType, IDisposable, ITransientLargeData {
    readonly nint _self;
    ArImage(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArImage FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArImage other && this == other;
    public static implicit operator bool(ArImage value) => value._self != 0;
    public static readonly ArImage Null = new(0);
    public bool Equals(ArImage other) => _self == other._self;
    public static bool operator ==(ArImage lhs, ArImage rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArImage lhs, ArImage rhs) => lhs._self != rhs._self;
    ArImage IObject<ArImage>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public int GetWidth(ArSession session) {
      Profiler.BeginSample("ArImage_getWidth");
      ArImage_getWidth(session, this, out var outWidth);
      Profiler.EndSample();
      return outWidth;
    }
    public int GetHeight(ArSession session) {
      Profiler.BeginSample("ArImage_getHeight");
      ArImage_getHeight(session, this, out var outHeight);
      Profiler.EndSample();
      return outHeight;
    }
    public long GetTimestamp(ArSession session) {
      Profiler.BeginSample("ArImage_getTimestamp");
      ArImage_getTimestamp(session, this, out var outTimestampNs);
      Profiler.EndSample();
      return outTimestampNs;
    }
    public ArImageFormat GetFormat(ArSession session) {
      Profiler.BeginSample("ArImage_getFormat");
      ArImage_getFormat(session, this, out var outFormat);
      Profiler.EndSample();
      return outFormat;
    }
    public int GetNumberOfPlanes(ArSession session) {
      Profiler.BeginSample("ArImage_getNumberOfPlanes");
      ArImage_getNumberOfPlanes(session, this, out var outNumPlanes);
      Profiler.EndSample();
      return outNumPlanes;
    }
    public int GetPlanePixelStride(ArSession session, int planeIndex) {
      Profiler.BeginSample("ArImage_getPlanePixelStride");
      ArImage_getPlanePixelStride(session, this, planeIndex, out var outPixelStride);
      Profiler.EndSample();
      return outPixelStride;
    }
    public int GetPlaneRowStride(ArSession session, int planeIndex) {
      Profiler.BeginSample("ArImage_getPlaneRowStride");
      ArImage_getPlaneRowStride(session, this, planeIndex, out var outRowStride);
      Profiler.EndSample();
      return outRowStride;
    }
    public unsafe void GetPlaneData(ArSession session, int planeIndex, out byte* outData, out int outDataLength) {
      Profiler.BeginSample("ArImage_getPlaneData");
      ArImage_getPlaneData(session, this, planeIndex, out outData, out outDataLength);
      Profiler.EndSample();
    }
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArImage_release");
      ArImage_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArTrackable : IEquatable<ArTrackable>, IObject<ArTrackable>, IReferenceType, IDisposable, ILongLived {
    readonly nint _self;
    ArTrackable(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArTrackable FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArTrackable other && this == other;
    public static implicit operator bool(ArTrackable value) => value._self != 0;
    public static readonly ArTrackable Null = new(0);
    public bool Equals(ArTrackable other) => _self == other._self;
    public static bool operator ==(ArTrackable lhs, ArTrackable rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArTrackable lhs, ArTrackable rhs) => lhs._self != rhs._self;
    ArTrackable IObject<ArTrackable>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackableType GetType(ArSession session) {
      Profiler.BeginSample("ArTrackable_getType");
      ArTrackable_getType(session, this, out var outTrackableType);
      Profiler.EndSample();
      return outTrackableType;
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArTrackable_acquireNewAnchor");
      var returnValue = ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
    public static explicit operator ArPlane(ArTrackable trackable) => ArPlane.FromIntPtr(trackable._self);
    public static explicit operator ArPoint(ArTrackable trackable) => ArPoint.FromIntPtr(trackable._self);
    public static explicit operator ArDepthPoint(ArTrackable trackable) => ArDepthPoint.FromIntPtr(trackable._self);
    public static explicit operator ArInstantPlacementPoint(ArTrackable trackable) => ArInstantPlacementPoint.FromIntPtr(trackable._self);
    public static explicit operator ArAugmentedImage(ArTrackable trackable) => ArAugmentedImage.FromIntPtr(trackable._self);
    public static explicit operator ArAugmentedFace(ArTrackable trackable) => ArAugmentedFace.FromIntPtr(trackable._self);
    public static explicit operator ArStreetscapeGeometry(ArTrackable trackable) => ArStreetscapeGeometry.FromIntPtr(trackable._self);
    public static explicit operator ArEarth(ArTrackable trackable) => ArEarth.FromIntPtr(trackable._self);
  }

  public readonly partial struct ArTrackableList : IEquatable<ArTrackableList>, IObject<ArTrackableList>, IValueType, IDisposable {
    readonly nint _self;
    ArTrackableList(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArTrackableList FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArTrackableList other && this == other;
    public static implicit operator bool(ArTrackableList value) => value._self != 0;
    public static readonly ArTrackableList Null = new(0);
    public bool Equals(ArTrackableList other) => _self == other._self;
    public static bool operator ==(ArTrackableList lhs, ArTrackableList rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArTrackableList lhs, ArTrackableList rhs) => lhs._self != rhs._self;
    ArTrackableList IObject<ArTrackableList>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArTrackableList(ArSession session) {
      Profiler.BeginSample("ArTrackableList_create");
      ArTrackableList_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArTrackableList_destroy");
      ArTrackableList_destroy(this);
      Profiler.EndSample();
    }
    public int GetSize(ArSession session) {
      Profiler.BeginSample("ArTrackableList_getSize");
      ArTrackableList_getSize(session, this, out var outSize);
      Profiler.EndSample();
      return outSize;
    }
    public ArTrackable AcquireItem(ArSession session, int index) {
      Profiler.BeginSample("ArTrackableList_acquireItem");
      ArTrackableList_acquireItem(session, this, index, out var outTrackable);
      Profiler.EndSample();
      return outTrackable;
    }
  }

  public readonly partial struct ArTrackData : IEquatable<ArTrackData>, IObject<ArTrackData>, IReferenceType, IDisposable, ILongLived {
    readonly nint _self;
    ArTrackData(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArTrackData FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArTrackData other && this == other;
    public static implicit operator bool(ArTrackData value) => value._self != 0;
    public static readonly ArTrackData Null = new(0);
    public bool Equals(ArTrackData other) => _self == other._self;
    public static bool operator ==(ArTrackData lhs, ArTrackData rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArTrackData lhs, ArTrackData rhs) => lhs._self != rhs._self;
    ArTrackData IObject<ArTrackData>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public long GetFrameTimestamp(ArSession session) {
      Profiler.BeginSample("ArTrackData_getFrameTimestamp");
      ArTrackData_getFrameTimestamp(session, this, out var outTimestampNs);
      Profiler.EndSample();
      return outTimestampNs;
    }
    public unsafe void GetData(ArSession session, out byte* outData, out int outSize) {
      Profiler.BeginSample("ArTrackData_getData");
      ArTrackData_getData(session, this, out outData, out outSize);
      Profiler.EndSample();
    }
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArTrackData_release");
      ArTrackData_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArTrackDataList : IEquatable<ArTrackDataList>, IObject<ArTrackDataList>, IValueType, IDisposable {
    readonly nint _self;
    ArTrackDataList(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArTrackDataList FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArTrackDataList other && this == other;
    public static implicit operator bool(ArTrackDataList value) => value._self != 0;
    public static readonly ArTrackDataList Null = new(0);
    public bool Equals(ArTrackDataList other) => _self == other._self;
    public static bool operator ==(ArTrackDataList lhs, ArTrackDataList rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArTrackDataList lhs, ArTrackDataList rhs) => lhs._self != rhs._self;
    ArTrackDataList IObject<ArTrackDataList>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArTrackDataList(ArSession session) {
      Profiler.BeginSample("ArTrackDataList_create");
      ArTrackDataList_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArTrackDataList_destroy");
      ArTrackDataList_destroy(this);
      Profiler.EndSample();
    }
    public int GetSize(ArSession session) {
      Profiler.BeginSample("ArTrackDataList_getSize");
      ArTrackDataList_getSize(session, this, out var outSize);
      Profiler.EndSample();
      return outSize;
    }
    public ArTrackData AcquireItem(ArSession session, int index) {
      Profiler.BeginSample("ArTrackDataList_acquireItem");
      ArTrackDataList_acquireItem(session, this, index, out var outTrackData);
      Profiler.EndSample();
      return outTrackData;
    }
  }

  public readonly partial struct ArPlane : IEquatable<ArPlane>, IObject<ArPlane>, IReferenceType, IDisposable, ILongLived, ITrackable {
    readonly nint _self;
    ArPlane(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArPlane FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArPlane other && this == other;
    public static implicit operator bool(ArPlane value) => value._self != 0;
    public static readonly ArPlane Null = new(0);
    public bool Equals(ArPlane other) => _self == other._self;
    public static bool operator ==(ArPlane lhs, ArPlane rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArPlane lhs, ArPlane rhs) => lhs._self != rhs._self;
    ArPlane IObject<ArPlane>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.Plane;
    ArTrackableType ITrackable.InstanceStaticTrackableType => ArTrackableType.Plane;
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArPlane obj) => ArTrackable.FromIntPtr(obj._self);
    public ArPlane AcquireSubsumedBy(ArSession session) {
      Profiler.BeginSample("ArPlane_acquireSubsumedBy");
      ArPlane_acquireSubsumedBy(session, this, out var outSubsumedBy);
      Profiler.EndSample();
      return outSubsumedBy;
    }
    public ArPlaneType GetType(ArSession session) {
      Profiler.BeginSample("ArPlane_getType");
      ArPlane_getType(session, this, out var outPlaneType);
      Profiler.EndSample();
      return outPlaneType;
    }
    public void GetCenterPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArPlane_getCenterPose");
      ArPlane_getCenterPose(session, this, outPose);
      Profiler.EndSample();
    }
    public float GetExtentX(ArSession session) {
      Profiler.BeginSample("ArPlane_getExtentX");
      ArPlane_getExtentX(session, this, out var outExtentX);
      Profiler.EndSample();
      return outExtentX;
    }
    public float GetExtentZ(ArSession session) {
      Profiler.BeginSample("ArPlane_getExtentZ");
      ArPlane_getExtentZ(session, this, out var outExtentZ);
      Profiler.EndSample();
      return outExtentZ;
    }
    public int GetPolygonSize(ArSession session) {
      Profiler.BeginSample("ArPlane_getPolygonSize");
      ArPlane_getPolygonSize(session, this, out var outPolygonSize);
      Profiler.EndSample();
      return outPolygonSize;
    }
    public unsafe void GetPolygon(ArSession session, float* outPolygonXz) {
      Profiler.BeginSample("ArPlane_getPolygon");
      ArPlane_getPolygon(session, this, outPolygonXz);
      Profiler.EndSample();
    }
    public bool IsPoseInExtents(ArSession session, ArPose pose) {
      Profiler.BeginSample("ArPlane_isPoseInExtents");
      ArPlane_isPoseInExtents(session, this, pose, out var outPoseInExtents);
      Profiler.EndSample();
      return outPoseInExtents != 0;
    }
    public bool IsPoseInPolygon(ArSession session, ArPose pose) {
      Profiler.BeginSample("ArPlane_isPoseInPolygon");
      ArPlane_isPoseInPolygon(session, this, pose, out var outPoseInPolygon);
      Profiler.EndSample();
      return outPoseInPolygon != 0;
    }
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArTrackable_acquireNewAnchor");
      var returnValue = ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArPoint : IEquatable<ArPoint>, IObject<ArPoint>, IReferenceType, IDisposable, ILongLived, ITrackable {
    readonly nint _self;
    ArPoint(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArPoint FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArPoint other && this == other;
    public static implicit operator bool(ArPoint value) => value._self != 0;
    public static readonly ArPoint Null = new(0);
    public bool Equals(ArPoint other) => _self == other._self;
    public static bool operator ==(ArPoint lhs, ArPoint rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArPoint lhs, ArPoint rhs) => lhs._self != rhs._self;
    ArPoint IObject<ArPoint>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.Point;
    ArTrackableType ITrackable.InstanceStaticTrackableType => ArTrackableType.Point;
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArPoint obj) => ArTrackable.FromIntPtr(obj._self);
    public void GetPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArPoint_getPose");
      ArPoint_getPose(session, this, outPose);
      Profiler.EndSample();
    }
    public ArPointOrientationMode GetOrientationMode(ArSession session) {
      Profiler.BeginSample("ArPoint_getOrientationMode");
      ArPoint_getOrientationMode(session, this, out var outOrientationMode);
      Profiler.EndSample();
      return outOrientationMode;
    }
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackableType GetType(ArSession session) {
      Profiler.BeginSample("ArTrackable_getType");
      ArTrackable_getType(session, this, out var outTrackableType);
      Profiler.EndSample();
      return outTrackableType;
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArTrackable_acquireNewAnchor");
      var returnValue = ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArDepthPoint : IEquatable<ArDepthPoint>, IObject<ArDepthPoint>, IReferenceType, IDisposable, ILongLived, ITrackable {
    readonly nint _self;
    ArDepthPoint(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArDepthPoint FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArDepthPoint other && this == other;
    public static implicit operator bool(ArDepthPoint value) => value._self != 0;
    public static readonly ArDepthPoint Null = new(0);
    public bool Equals(ArDepthPoint other) => _self == other._self;
    public static bool operator ==(ArDepthPoint lhs, ArDepthPoint rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArDepthPoint lhs, ArDepthPoint rhs) => lhs._self != rhs._self;
    ArDepthPoint IObject<ArDepthPoint>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.DepthPoint;
    ArTrackableType ITrackable.InstanceStaticTrackableType => ArTrackableType.DepthPoint;
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArDepthPoint obj) => ArTrackable.FromIntPtr(obj._self);
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackableType GetType(ArSession session) {
      Profiler.BeginSample("ArTrackable_getType");
      ArTrackable_getType(session, this, out var outTrackableType);
      Profiler.EndSample();
      return outTrackableType;
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArTrackable_acquireNewAnchor");
      var returnValue = ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArInstantPlacementPoint : IEquatable<ArInstantPlacementPoint>, IObject<ArInstantPlacementPoint>, IReferenceType, IDisposable, ILongLived, ITrackable {
    readonly nint _self;
    ArInstantPlacementPoint(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArInstantPlacementPoint FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArInstantPlacementPoint other && this == other;
    public static implicit operator bool(ArInstantPlacementPoint value) => value._self != 0;
    public static readonly ArInstantPlacementPoint Null = new(0);
    public bool Equals(ArInstantPlacementPoint other) => _self == other._self;
    public static bool operator ==(ArInstantPlacementPoint lhs, ArInstantPlacementPoint rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArInstantPlacementPoint lhs, ArInstantPlacementPoint rhs) => lhs._self != rhs._self;
    ArInstantPlacementPoint IObject<ArInstantPlacementPoint>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.InstantPlacementPoint;
    ArTrackableType ITrackable.InstanceStaticTrackableType => ArTrackableType.InstantPlacementPoint;
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArInstantPlacementPoint obj) => ArTrackable.FromIntPtr(obj._self);
    public void GetPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArInstantPlacementPoint_getPose");
      ArInstantPlacementPoint_getPose(session, this, outPose);
      Profiler.EndSample();
    }
    public ArInstantPlacementPointTrackingMethod GetTrackingMethod(ArSession session) {
      Profiler.BeginSample("ArInstantPlacementPoint_getTrackingMethod");
      ArInstantPlacementPoint_getTrackingMethod(session, this, out var outTrackingMethod);
      Profiler.EndSample();
      return outTrackingMethod;
    }
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackableType GetType(ArSession session) {
      Profiler.BeginSample("ArTrackable_getType");
      ArTrackable_getType(session, this, out var outTrackableType);
      Profiler.EndSample();
      return outTrackableType;
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArTrackable_acquireNewAnchor");
      var returnValue = ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArAugmentedImage : IEquatable<ArAugmentedImage>, IObject<ArAugmentedImage>, IReferenceType, IDisposable, ILongLived, ITrackable {
    readonly nint _self;
    ArAugmentedImage(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArAugmentedImage FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArAugmentedImage other && this == other;
    public static implicit operator bool(ArAugmentedImage value) => value._self != 0;
    public static readonly ArAugmentedImage Null = new(0);
    public bool Equals(ArAugmentedImage other) => _self == other._self;
    public static bool operator ==(ArAugmentedImage lhs, ArAugmentedImage rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArAugmentedImage lhs, ArAugmentedImage rhs) => lhs._self != rhs._self;
    ArAugmentedImage IObject<ArAugmentedImage>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.AugmentedImage;
    ArTrackableType ITrackable.InstanceStaticTrackableType => ArTrackableType.AugmentedImage;
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArAugmentedImage obj) => ArTrackable.FromIntPtr(obj._self);
    public void GetCenterPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArAugmentedImage_getCenterPose");
      ArAugmentedImage_getCenterPose(session, this, outPose);
      Profiler.EndSample();
    }
    public float GetExtentX(ArSession session) {
      Profiler.BeginSample("ArAugmentedImage_getExtentX");
      ArAugmentedImage_getExtentX(session, this, out var outExtentX);
      Profiler.EndSample();
      return outExtentX;
    }
    public float GetExtentZ(ArSession session) {
      Profiler.BeginSample("ArAugmentedImage_getExtentZ");
      ArAugmentedImage_getExtentZ(session, this, out var outExtentZ);
      Profiler.EndSample();
      return outExtentZ;
    }
    public int GetIndex(ArSession session) {
      Profiler.BeginSample("ArAugmentedImage_getIndex");
      ArAugmentedImage_getIndex(session, this, out var outIndex);
      Profiler.EndSample();
      return outIndex;
    }
    public unsafe sbyte* AcquireName(ArSession session) {
      Profiler.BeginSample("ArAugmentedImage_acquireName");
      ArAugmentedImage_acquireName(session, this, out var outAugmentedImageName);
      Profiler.EndSample();
      return outAugmentedImageName;
    }
    public ArAugmentedImageTrackingMethod GetTrackingMethod(ArSession session) {
      Profiler.BeginSample("ArAugmentedImage_getTrackingMethod");
      ArAugmentedImage_getTrackingMethod(session, this, out var outTrackingMethod);
      Profiler.EndSample();
      return outTrackingMethod;
    }
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackableType GetType(ArSession session) {
      Profiler.BeginSample("ArTrackable_getType");
      ArTrackable_getType(session, this, out var outTrackableType);
      Profiler.EndSample();
      return outTrackableType;
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArTrackable_acquireNewAnchor");
      var returnValue = ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArAugmentedFace : IEquatable<ArAugmentedFace>, IObject<ArAugmentedFace>, IReferenceType, IDisposable, ILongLived, ITrackable {
    readonly nint _self;
    ArAugmentedFace(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArAugmentedFace FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArAugmentedFace other && this == other;
    public static implicit operator bool(ArAugmentedFace value) => value._self != 0;
    public static readonly ArAugmentedFace Null = new(0);
    public bool Equals(ArAugmentedFace other) => _self == other._self;
    public static bool operator ==(ArAugmentedFace lhs, ArAugmentedFace rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArAugmentedFace lhs, ArAugmentedFace rhs) => lhs._self != rhs._self;
    ArAugmentedFace IObject<ArAugmentedFace>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.Face;
    ArTrackableType ITrackable.InstanceStaticTrackableType => ArTrackableType.Face;
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArAugmentedFace obj) => ArTrackable.FromIntPtr(obj._self);
    public unsafe void GetMeshVertices(ArSession session, out float* outVertices, out int outNumberOfVertices) {
      Profiler.BeginSample("ArAugmentedFace_getMeshVertices");
      ArAugmentedFace_getMeshVertices(session, this, out outVertices, out outNumberOfVertices);
      Profiler.EndSample();
    }
    public unsafe void GetMeshNormals(ArSession session, out float* outNormals, out int outNumberOfNormals) {
      Profiler.BeginSample("ArAugmentedFace_getMeshNormals");
      ArAugmentedFace_getMeshNormals(session, this, out outNormals, out outNumberOfNormals);
      Profiler.EndSample();
    }
    public unsafe void GetMeshTextureCoordinates(ArSession session, out float* outTextureCoordinates, out int outNumberOfTextureCoordinates) {
      Profiler.BeginSample("ArAugmentedFace_getMeshTextureCoordinates");
      ArAugmentedFace_getMeshTextureCoordinates(session, this, out outTextureCoordinates, out outNumberOfTextureCoordinates);
      Profiler.EndSample();
    }
    public unsafe void GetMeshTriangleIndices(ArSession session, out ushort* outTriangleIndices, out int outNumberOfTriangles) {
      Profiler.BeginSample("ArAugmentedFace_getMeshTriangleIndices");
      ArAugmentedFace_getMeshTriangleIndices(session, this, out outTriangleIndices, out outNumberOfTriangles);
      Profiler.EndSample();
    }
    public void GetRegionPose(ArSession session, ArAugmentedFaceRegionType regionType, ArPose outPose) {
      Profiler.BeginSample("ArAugmentedFace_getRegionPose");
      ArAugmentedFace_getRegionPose(session, this, regionType, outPose);
      Profiler.EndSample();
    }
    public void GetCenterPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArAugmentedFace_getCenterPose");
      ArAugmentedFace_getCenterPose(session, this, outPose);
      Profiler.EndSample();
    }
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackableType GetType(ArSession session) {
      Profiler.BeginSample("ArTrackable_getType");
      ArTrackable_getType(session, this, out var outTrackableType);
      Profiler.EndSample();
      return outTrackableType;
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArTrackable_acquireNewAnchor");
      var returnValue = ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArStreetscapeGeometry : IEquatable<ArStreetscapeGeometry>, IObject<ArStreetscapeGeometry>, IReferenceType, IDisposable, ILongLived, ITrackable {
    readonly nint _self;
    ArStreetscapeGeometry(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArStreetscapeGeometry FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArStreetscapeGeometry other && this == other;
    public static implicit operator bool(ArStreetscapeGeometry value) => value._self != 0;
    public static readonly ArStreetscapeGeometry Null = new(0);
    public bool Equals(ArStreetscapeGeometry other) => _self == other._self;
    public static bool operator ==(ArStreetscapeGeometry lhs, ArStreetscapeGeometry rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArStreetscapeGeometry lhs, ArStreetscapeGeometry rhs) => lhs._self != rhs._self;
    ArStreetscapeGeometry IObject<ArStreetscapeGeometry>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.StreetscapeGeometry;
    ArTrackableType ITrackable.InstanceStaticTrackableType => ArTrackableType.StreetscapeGeometry;
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArStreetscapeGeometry obj) => ArTrackable.FromIntPtr(obj._self);
    public void GetMeshPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArStreetscapeGeometry_getMeshPose");
      ArStreetscapeGeometry_getMeshPose(session, this, outPose);
      Profiler.EndSample();
    }
    public ArStreetscapeGeometryType GetType(ArSession session) {
      Profiler.BeginSample("ArStreetscapeGeometry_getType");
      ArStreetscapeGeometry_getType(session, this, out var outType);
      Profiler.EndSample();
      return outType;
    }
    public ArStreetscapeGeometryQuality GetQuality(ArSession session) {
      Profiler.BeginSample("ArStreetscapeGeometry_getQuality");
      ArStreetscapeGeometry_getQuality(session, this, out var outQuality);
      Profiler.EndSample();
      return outQuality;
    }
    public ArMesh AcquireMesh(ArSession session) {
      Profiler.BeginSample("ArStreetscapeGeometry_acquireMesh");
      ArStreetscapeGeometry_acquireMesh(session, this, out var outMesh);
      Profiler.EndSample();
      return outMesh;
    }
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArTrackable_acquireNewAnchor");
      var returnValue = ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArEarth : IEquatable<ArEarth>, IObject<ArEarth>, IReferenceType, IDisposable, ILongLived, ITrackable {
    readonly nint _self;
    ArEarth(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArEarth FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArEarth other && this == other;
    public static implicit operator bool(ArEarth value) => value._self != 0;
    public static readonly ArEarth Null = new(0);
    public bool Equals(ArEarth other) => _self == other._self;
    public static bool operator ==(ArEarth lhs, ArEarth rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArEarth lhs, ArEarth rhs) => lhs._self != rhs._self;
    ArEarth IObject<ArEarth>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.Earth;
    ArTrackableType ITrackable.InstanceStaticTrackableType => ArTrackableType.Earth;
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArEarth obj) => ArTrackable.FromIntPtr(obj._self);
    public ArEarthState GetEarthState(ArSession session) {
      Profiler.BeginSample("ArEarth_getEarthState");
      ArEarth_getEarthState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
    public void GetCameraGeospatialPose(ArSession session, ArGeospatialPose outCameraGeospatialPose) {
      Profiler.BeginSample("ArEarth_getCameraGeospatialPose");
      ArEarth_getCameraGeospatialPose(session, this, outCameraGeospatialPose);
      Profiler.EndSample();
    }
    public ArStatus GetGeospatialPose(ArSession session, ArPose pose, ArGeospatialPose outGeospatialPose) {
      Profiler.BeginSample("ArEarth_getGeospatialPose");
      var returnValue = ArEarth_getGeospatialPose(session, this, pose, outGeospatialPose);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus GetPose(ArSession session, double latitude, double longitude, double altitude, float* eusQuaternion4, ArPose outPose) {
      Profiler.BeginSample("ArEarth_getPose");
      var returnValue = ArEarth_getPose(session, this, latitude, longitude, altitude, eusQuaternion4, outPose);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus AcquireNewAnchor(ArSession session, double latitude, double longitude, double altitude, float* eusQuaternion4, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArEarth_acquireNewAnchor");
      var returnValue = ArEarth_acquireNewAnchor(session, this, latitude, longitude, altitude, eusQuaternion4, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    [Obsolete("Use ArEarth_resolveAnchorOnTerrainAsync instead.")]
    public unsafe ArStatus ResolveAndAcquireNewAnchorOnTerrain(ArSession session, double latitude, double longitude, double altitudeAboveTerrain, float* eusQuaternion4, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArEarth_resolveAndAcquireNewAnchorOnTerrain");
      var returnValue = ArEarth_resolveAndAcquireNewAnchorOnTerrain(session, this, latitude, longitude, altitudeAboveTerrain, eusQuaternion4, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus ResolveAnchorOnTerrainAsync(ArSession session, double latitude, double longitude, double altitudeAboveTerrain, float* eusQuaternion4, void* context, ArResolveAnchorOnTerrainCallback callback, out ArResolveAnchorOnTerrainFuture outFuture) {
      Profiler.BeginSample("ArEarth_resolveAnchorOnTerrainAsync");
      var returnValue = ArEarth_resolveAnchorOnTerrainAsync(session, this, latitude, longitude, altitudeAboveTerrain, eusQuaternion4, context, callback, out outFuture);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus ResolveAnchorOnRooftopAsync(ArSession session, double latitude, double longitude, double altitudeAboveRooftop, float* eusQuaternion4, void* context, ArResolveAnchorOnRooftopCallback callback, out ArResolveAnchorOnRooftopFuture outFuture) {
      Profiler.BeginSample("ArEarth_resolveAnchorOnRooftopAsync");
      var returnValue = ArEarth_resolveAnchorOnRooftopAsync(session, this, latitude, longitude, altitudeAboveRooftop, eusQuaternion4, context, callback, out outFuture);
      Profiler.EndSample();
      return returnValue;
    }
    public void Release() {
      Profiler.BeginSample("ArTrackable_release");
      ArTrackable_release(this);
      Profiler.EndSample();
    }
    public ArTrackableType GetType(ArSession session) {
      Profiler.BeginSample("ArTrackable_getType");
      ArTrackable_getType(session, this, out var outTrackableType);
      Profiler.EndSample();
      return outTrackableType;
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArTrackable_getTrackingState");
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) {
      Profiler.BeginSample("ArTrackable_getAnchors");
      ArTrackable_getAnchors(session, this, outAnchorList);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArGeospatialPose : IEquatable<ArGeospatialPose>, IObject<ArGeospatialPose>, IValueType, IDisposable {
    readonly nint _self;
    ArGeospatialPose(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArGeospatialPose FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArGeospatialPose other && this == other;
    public static implicit operator bool(ArGeospatialPose value) => value._self != 0;
    public static readonly ArGeospatialPose Null = new(0);
    public bool Equals(ArGeospatialPose other) => _self == other._self;
    public static bool operator ==(ArGeospatialPose lhs, ArGeospatialPose rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArGeospatialPose lhs, ArGeospatialPose rhs) => lhs._self != rhs._self;
    ArGeospatialPose IObject<ArGeospatialPose>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArGeospatialPose(ArSession session) {
      Profiler.BeginSample("ArGeospatialPose_create");
      ArGeospatialPose_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArGeospatialPose_destroy");
      ArGeospatialPose_destroy(this);
      Profiler.EndSample();
    }
    public void GetLatitudeLongitude(ArSession session, out double outLatitudeDegrees, out double outLongitudeDegrees) {
      Profiler.BeginSample("ArGeospatialPose_getLatitudeLongitude");
      ArGeospatialPose_getLatitudeLongitude(session, this, out outLatitudeDegrees, out outLongitudeDegrees);
      Profiler.EndSample();
    }
    public double GetHorizontalAccuracy(ArSession session) {
      Profiler.BeginSample("ArGeospatialPose_getHorizontalAccuracy");
      ArGeospatialPose_getHorizontalAccuracy(session, this, out var outHorizontalAccuracyMeters);
      Profiler.EndSample();
      return outHorizontalAccuracyMeters;
    }
    public double GetAltitude(ArSession session) {
      Profiler.BeginSample("ArGeospatialPose_getAltitude");
      ArGeospatialPose_getAltitude(session, this, out var outAltitudeMeters);
      Profiler.EndSample();
      return outAltitudeMeters;
    }
    public double GetVerticalAccuracy(ArSession session) {
      Profiler.BeginSample("ArGeospatialPose_getVerticalAccuracy");
      ArGeospatialPose_getVerticalAccuracy(session, this, out var outVerticalAccuracyMeters);
      Profiler.EndSample();
      return outVerticalAccuracyMeters;
    }
    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getEastUpSouthQuaternion instead.")]
    public double GetHeading(ArSession session) {
      Profiler.BeginSample("ArGeospatialPose_getHeading");
      ArGeospatialPose_getHeading(session, this, out var outHeadingDegrees);
      Profiler.EndSample();
      return outHeadingDegrees;
    }
    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getOrientationYawAccuracy instead.")]
    public double GetHeadingAccuracy(ArSession session) {
      Profiler.BeginSample("ArGeospatialPose_getHeadingAccuracy");
      ArGeospatialPose_getHeadingAccuracy(session, this, out var outHeadingAccuracyDegrees);
      Profiler.EndSample();
      return outHeadingAccuracyDegrees;
    }
    public unsafe void GetEastUpSouthQuaternion(ArSession session, float* outQuaternion4) {
      Profiler.BeginSample("ArGeospatialPose_getEastUpSouthQuaternion");
      ArGeospatialPose_getEastUpSouthQuaternion(session, this, outQuaternion4);
      Profiler.EndSample();
    }
    public double GetOrientationYawAccuracy(ArSession session) {
      Profiler.BeginSample("ArGeospatialPose_getOrientationYawAccuracy");
      ArGeospatialPose_getOrientationYawAccuracy(session, this, out var outOrientationYawAccuracyDegrees);
      Profiler.EndSample();
      return outOrientationYawAccuracyDegrees;
    }
  }

  public readonly partial struct ArAugmentedImageDatabase : IEquatable<ArAugmentedImageDatabase>, IObject<ArAugmentedImageDatabase>, IValueType, IDisposable {
    readonly nint _self;
    ArAugmentedImageDatabase(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArAugmentedImageDatabase FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArAugmentedImageDatabase other && this == other;
    public static implicit operator bool(ArAugmentedImageDatabase value) => value._self != 0;
    public static readonly ArAugmentedImageDatabase Null = new(0);
    public bool Equals(ArAugmentedImageDatabase other) => _self == other._self;
    public static bool operator ==(ArAugmentedImageDatabase lhs, ArAugmentedImageDatabase rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArAugmentedImageDatabase lhs, ArAugmentedImageDatabase rhs) => lhs._self != rhs._self;
    ArAugmentedImageDatabase IObject<ArAugmentedImageDatabase>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArAugmentedImageDatabase(ArSession session) {
      Profiler.BeginSample("ArAugmentedImageDatabase_create");
      ArAugmentedImageDatabase_create(session, out this);
      Profiler.EndSample();
    }
    public static unsafe ArStatus Deserialize(ArSession session, byte* databaseRawBytes, long databaseRawBytesSize, out ArAugmentedImageDatabase outAugmentedImageDatabase) {
      Profiler.BeginSample("ArAugmentedImageDatabase_deserialize");
      var returnValue = ArAugmentedImageDatabase_deserialize(session, databaseRawBytes, databaseRawBytesSize, out outAugmentedImageDatabase);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe void Serialize(ArSession session, out byte* outImageDatabaseRawBytes, out long outImageDatabaseRawBytesSize) {
      Profiler.BeginSample("ArAugmentedImageDatabase_serialize");
      ArAugmentedImageDatabase_serialize(session, this, out outImageDatabaseRawBytes, out outImageDatabaseRawBytesSize);
      Profiler.EndSample();
    }
    public unsafe ArStatus AddImage(ArSession session, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, out int outIndex) {
      Profiler.BeginSample("ArAugmentedImageDatabase_addImage");
      var returnValue = ArAugmentedImageDatabase_addImage(session, this, imageName, imageGrayscalePixels, imageWidthInPixels, imageHeightInPixels, imageStrideInPixels, out outIndex);
      Profiler.EndSample();
      return returnValue;
    }
    public unsafe ArStatus AddImageWithPhysicalSize(ArSession session, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, float imageWidthInMeters, out int outIndex) {
      Profiler.BeginSample("ArAugmentedImageDatabase_addImageWithPhysicalSize");
      var returnValue = ArAugmentedImageDatabase_addImageWithPhysicalSize(session, this, imageName, imageGrayscalePixels, imageWidthInPixels, imageHeightInPixels, imageStrideInPixels, imageWidthInMeters, out outIndex);
      Profiler.EndSample();
      return returnValue;
    }
    public int GetNumImages(ArSession session) {
      Profiler.BeginSample("ArAugmentedImageDatabase_getNumImages");
      ArAugmentedImageDatabase_getNumImages(session, this, out var outNumberOfImages);
      Profiler.EndSample();
      return outNumberOfImages;
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArAugmentedImageDatabase_destroy");
      ArAugmentedImageDatabase_destroy(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArAnchor : IEquatable<ArAnchor>, IObject<ArAnchor>, IReferenceType, IDisposable, ILongLived {
    readonly nint _self;
    ArAnchor(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArAnchor FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArAnchor other && this == other;
    public static implicit operator bool(ArAnchor value) => value._self != 0;
    public static readonly ArAnchor Null = new(0);
    public bool Equals(ArAnchor other) => _self == other._self;
    public static bool operator ==(ArAnchor lhs, ArAnchor rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArAnchor lhs, ArAnchor rhs) => lhs._self != rhs._self;
    ArAnchor IObject<ArAnchor>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public void GetPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArAnchor_getPose");
      ArAnchor_getPose(session, this, outPose);
      Profiler.EndSample();
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      Profiler.BeginSample("ArAnchor_getTrackingState");
      ArAnchor_getTrackingState(session, this, out var outTrackingState);
      Profiler.EndSample();
      return outTrackingState;
    }
    public void Detach(ArSession session) {
      Profiler.BeginSample("ArAnchor_detach");
      ArAnchor_detach(session, this);
      Profiler.EndSample();
    }
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArAnchor_release");
      ArAnchor_release(this);
      Profiler.EndSample();
    }
    [Obsolete("For anchors hosted using ArSession_hostCloudAnchorAsync, the cloud anchor ID can be obtained from the callback or future object. This function will always return the empty string except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public unsafe sbyte* AcquireCloudAnchorId(ArSession session) {
      Profiler.BeginSample("ArAnchor_acquireCloudAnchorId");
      ArAnchor_acquireCloudAnchorId(session, this, out var outCloudAnchorId);
      Profiler.EndSample();
      return outCloudAnchorId;
    }
    [Obsolete("For anchors hosted or resolved using async cloud anchor APIs, the state can be obtained from the callback or future object. This function will always return AR_CLOUD_ANCHOR_STATE_NONE except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public ArCloudAnchorState GetCloudAnchorState(ArSession session) {
      Profiler.BeginSample("ArAnchor_getCloudAnchorState");
      ArAnchor_getCloudAnchorState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
    [Obsolete("For anchors resolved using async terrain anchor APIs, the state can be obtained from the callback or future object.")]
    public ArTerrainAnchorState GetTerrainAnchorState(ArSession session) {
      Profiler.BeginSample("ArAnchor_getTerrainAnchorState");
      ArAnchor_getTerrainAnchorState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
  }

  public readonly partial struct ArAnchorList : IEquatable<ArAnchorList>, IObject<ArAnchorList>, IValueType, IDisposable {
    readonly nint _self;
    ArAnchorList(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArAnchorList FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArAnchorList other && this == other;
    public static implicit operator bool(ArAnchorList value) => value._self != 0;
    public static readonly ArAnchorList Null = new(0);
    public bool Equals(ArAnchorList other) => _self == other._self;
    public static bool operator ==(ArAnchorList lhs, ArAnchorList rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArAnchorList lhs, ArAnchorList rhs) => lhs._self != rhs._self;
    ArAnchorList IObject<ArAnchorList>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArAnchorList(ArSession session) {
      Profiler.BeginSample("ArAnchorList_create");
      ArAnchorList_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArAnchorList_destroy");
      ArAnchorList_destroy(this);
      Profiler.EndSample();
    }
    public int GetSize(ArSession session) {
      Profiler.BeginSample("ArAnchorList_getSize");
      ArAnchorList_getSize(session, this, out var outSize);
      Profiler.EndSample();
      return outSize;
    }
    public ArAnchor AcquireItem(ArSession session, int index) {
      Profiler.BeginSample("ArAnchorList_acquireItem");
      ArAnchorList_acquireItem(session, this, index, out var outAnchor);
      Profiler.EndSample();
      return outAnchor;
    }
  }

  public readonly partial struct ArMesh : IEquatable<ArMesh>, IObject<ArMesh>, IReferenceType, IDisposable, ITransientLargeData {
    readonly nint _self;
    ArMesh(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArMesh FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArMesh other && this == other;
    public static implicit operator bool(ArMesh value) => value._self != 0;
    public static readonly ArMesh Null = new(0);
    public bool Equals(ArMesh other) => _self == other._self;
    public static bool operator ==(ArMesh lhs, ArMesh rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArMesh lhs, ArMesh rhs) => lhs._self != rhs._self;
    ArMesh IObject<ArMesh>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArMesh_release");
      ArMesh_release(this);
      Profiler.EndSample();
    }
    public int GetVertexListSize(ArSession session) {
      Profiler.BeginSample("ArMesh_getVertexListSize");
      ArMesh_getVertexListSize(session, this, out var outNumVertices);
      Profiler.EndSample();
      return outNumVertices;
    }
    public unsafe float* GetVertexList(ArSession session) {
      Profiler.BeginSample("ArMesh_getVertexList");
      ArMesh_getVertexList(session, this, out var outVertexPositionsXyz);
      Profiler.EndSample();
      return outVertexPositionsXyz;
    }
    public int GetIndexListSize(ArSession session) {
      Profiler.BeginSample("ArMesh_getIndexListSize");
      ArMesh_getIndexListSize(session, this, out var outNumIndices);
      Profiler.EndSample();
      return outNumIndices;
    }
    public unsafe uint* GetIndexList(ArSession session) {
      Profiler.BeginSample("ArMesh_getIndexList");
      ArMesh_getIndexList(session, this, out var outIndices);
      Profiler.EndSample();
      return outIndices;
    }
  }

  public readonly partial struct ArHitResult : IEquatable<ArHitResult>, IObject<ArHitResult>, IValueType, IDisposable {
    readonly nint _self;
    ArHitResult(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArHitResult FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArHitResult other && this == other;
    public static implicit operator bool(ArHitResult value) => value._self != 0;
    public static readonly ArHitResult Null = new(0);
    public bool Equals(ArHitResult other) => _self == other._self;
    public static bool operator ==(ArHitResult lhs, ArHitResult rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArHitResult lhs, ArHitResult rhs) => lhs._self != rhs._self;
    ArHitResult IObject<ArHitResult>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArHitResult(ArSession session) {
      Profiler.BeginSample("ArHitResult_create");
      ArHitResult_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArHitResult_destroy");
      ArHitResult_destroy(this);
      Profiler.EndSample();
    }
    public float GetDistance(ArSession session) {
      Profiler.BeginSample("ArHitResult_getDistance");
      ArHitResult_getDistance(session, this, out var outDistance);
      Profiler.EndSample();
      return outDistance;
    }
    public void GetHitPose(ArSession session, ArPose outPose) {
      Profiler.BeginSample("ArHitResult_getHitPose");
      ArHitResult_getHitPose(session, this, outPose);
      Profiler.EndSample();
    }
    public ArTrackable AcquireTrackable(ArSession session) {
      Profiler.BeginSample("ArHitResult_acquireTrackable");
      ArHitResult_acquireTrackable(session, this, out var outTrackable);
      Profiler.EndSample();
      return outTrackable;
    }
    public ArStatus AcquireNewAnchor(ArSession session, out ArAnchor outAnchor) {
      Profiler.BeginSample("ArHitResult_acquireNewAnchor");
      var returnValue = ArHitResult_acquireNewAnchor(session, this, out outAnchor);
      Profiler.EndSample();
      return returnValue;
    }
  }

  public readonly partial struct ArHitResultList : IEquatable<ArHitResultList>, IObject<ArHitResultList>, IValueType, IDisposable {
    readonly nint _self;
    ArHitResultList(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArHitResultList FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArHitResultList other && this == other;
    public static implicit operator bool(ArHitResultList value) => value._self != 0;
    public static readonly ArHitResultList Null = new(0);
    public bool Equals(ArHitResultList other) => _self == other._self;
    public static bool operator ==(ArHitResultList lhs, ArHitResultList rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArHitResultList lhs, ArHitResultList rhs) => lhs._self != rhs._self;
    ArHitResultList IObject<ArHitResultList>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArHitResultList(ArSession session) {
      Profiler.BeginSample("ArHitResultList_create");
      ArHitResultList_create(session, out this);
      Profiler.EndSample();
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() {
      Profiler.BeginSample("ArHitResultList_destroy");
      ArHitResultList_destroy(this);
      Profiler.EndSample();
    }
    public int GetSize(ArSession session) {
      Profiler.BeginSample("ArHitResultList_getSize");
      ArHitResultList_getSize(session, this, out var outSize);
      Profiler.EndSample();
      return outSize;
    }
    public void GetItem(ArSession session, int index, ArHitResult outHitResult) {
      Profiler.BeginSample("ArHitResultList_getItem");
      ArHitResultList_getItem(session, this, index, outHitResult);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArFuture : IEquatable<ArFuture>, IObject<ArFuture>, IReferenceType, IDisposable, ILongLived {
    readonly nint _self;
    ArFuture(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArFuture FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArFuture other && this == other;
    public static implicit operator bool(ArFuture value) => value._self != 0;
    public static readonly ArFuture Null = new(0);
    public bool Equals(ArFuture other) => _self == other._self;
    public static bool operator ==(ArFuture lhs, ArFuture rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArFuture lhs, ArFuture rhs) => lhs._self != rhs._self;
    ArFuture IObject<ArFuture>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    public ArFutureState GetState(ArSession session) {
      Profiler.BeginSample("ArFuture_getState");
      ArFuture_getState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
    public bool Cancel(ArSession session) {
      Profiler.BeginSample("ArFuture_cancel");
      ArFuture_cancel(session, this, out var outWasCancelled);
      Profiler.EndSample();
      return outWasCancelled != 0;
    }
    void IDisposable.Dispose() => Release();
    public void Release() {
      Profiler.BeginSample("ArFuture_release");
      ArFuture_release(this);
      Profiler.EndSample();
    }
    public static explicit operator ArHostCloudAnchorFuture(ArFuture future) => ArHostCloudAnchorFuture.FromIntPtr(future._self);
    public static explicit operator ArResolveCloudAnchorFuture(ArFuture future) => ArResolveCloudAnchorFuture.FromIntPtr(future._self);
    public static explicit operator ArResolveAnchorOnTerrainFuture(ArFuture future) => ArResolveAnchorOnTerrainFuture.FromIntPtr(future._self);
    public static explicit operator ArResolveAnchorOnRooftopFuture(ArFuture future) => ArResolveAnchorOnRooftopFuture.FromIntPtr(future._self);
    public static explicit operator ArVpsAvailabilityFuture(ArFuture future) => ArVpsAvailabilityFuture.FromIntPtr(future._self);
  }

  public readonly partial struct ArHostCloudAnchorFuture : IEquatable<ArHostCloudAnchorFuture>, IObject<ArHostCloudAnchorFuture>, IReferenceType, IDisposable, ILongLived, IFuture {
    readonly nint _self;
    ArHostCloudAnchorFuture(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArHostCloudAnchorFuture FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArHostCloudAnchorFuture other && this == other;
    public static implicit operator bool(ArHostCloudAnchorFuture value) => value._self != 0;
    public static readonly ArHostCloudAnchorFuture Null = new(0);
    public bool Equals(ArHostCloudAnchorFuture other) => _self == other._self;
    public static bool operator ==(ArHostCloudAnchorFuture lhs, ArHostCloudAnchorFuture rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArHostCloudAnchorFuture lhs, ArHostCloudAnchorFuture rhs) => lhs._self != rhs._self;
    ArHostCloudAnchorFuture IObject<ArHostCloudAnchorFuture>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    void IDisposable.Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArHostCloudAnchorFuture future) => ArFuture.FromIntPtr(future._self);
    public unsafe sbyte* AcquireResultCloudAnchorId(ArSession session) {
      Profiler.BeginSample("ArHostCloudAnchorFuture_acquireResultCloudAnchorId");
      ArHostCloudAnchorFuture_acquireResultCloudAnchorId(session, this, out var outCloudAnchorId);
      Profiler.EndSample();
      return outCloudAnchorId;
    }
    public ArCloudAnchorState GetResultCloudAnchorState(ArSession session) {
      Profiler.BeginSample("ArHostCloudAnchorFuture_getResultCloudAnchorState");
      ArHostCloudAnchorFuture_getResultCloudAnchorState(session, this, out var outCloudAnchorState);
      Profiler.EndSample();
      return outCloudAnchorState;
    }
    public ArFutureState GetState(ArSession session) {
      Profiler.BeginSample("ArFuture_getState");
      ArFuture_getState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
    public bool Cancel(ArSession session) {
      Profiler.BeginSample("ArFuture_cancel");
      ArFuture_cancel(session, this, out var outWasCancelled);
      Profiler.EndSample();
      return outWasCancelled != 0;
    }
    public void Release() {
      Profiler.BeginSample("ArFuture_release");
      ArFuture_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArResolveCloudAnchorFuture : IEquatable<ArResolveCloudAnchorFuture>, IObject<ArResolveCloudAnchorFuture>, IReferenceType, IDisposable, ILongLived, IFuture {
    readonly nint _self;
    ArResolveCloudAnchorFuture(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArResolveCloudAnchorFuture FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArResolveCloudAnchorFuture other && this == other;
    public static implicit operator bool(ArResolveCloudAnchorFuture value) => value._self != 0;
    public static readonly ArResolveCloudAnchorFuture Null = new(0);
    public bool Equals(ArResolveCloudAnchorFuture other) => _self == other._self;
    public static bool operator ==(ArResolveCloudAnchorFuture lhs, ArResolveCloudAnchorFuture rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArResolveCloudAnchorFuture lhs, ArResolveCloudAnchorFuture rhs) => lhs._self != rhs._self;
    ArResolveCloudAnchorFuture IObject<ArResolveCloudAnchorFuture>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    void IDisposable.Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArResolveCloudAnchorFuture future) => ArFuture.FromIntPtr(future._self);
    public ArAnchor AcquireResultAnchor(ArSession session) {
      Profiler.BeginSample("ArResolveCloudAnchorFuture_acquireResultAnchor");
      ArResolveCloudAnchorFuture_acquireResultAnchor(session, this, out var outAnchor);
      Profiler.EndSample();
      return outAnchor;
    }
    public ArCloudAnchorState GetResultCloudAnchorState(ArSession session) {
      Profiler.BeginSample("ArResolveCloudAnchorFuture_getResultCloudAnchorState");
      ArResolveCloudAnchorFuture_getResultCloudAnchorState(session, this, out var outCloudAnchorState);
      Profiler.EndSample();
      return outCloudAnchorState;
    }
    public ArFutureState GetState(ArSession session) {
      Profiler.BeginSample("ArFuture_getState");
      ArFuture_getState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
    public bool Cancel(ArSession session) {
      Profiler.BeginSample("ArFuture_cancel");
      ArFuture_cancel(session, this, out var outWasCancelled);
      Profiler.EndSample();
      return outWasCancelled != 0;
    }
    public void Release() {
      Profiler.BeginSample("ArFuture_release");
      ArFuture_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArResolveAnchorOnTerrainFuture : IEquatable<ArResolveAnchorOnTerrainFuture>, IObject<ArResolveAnchorOnTerrainFuture>, IReferenceType, IDisposable, ILongLived, IFuture {
    readonly nint _self;
    ArResolveAnchorOnTerrainFuture(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArResolveAnchorOnTerrainFuture FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArResolveAnchorOnTerrainFuture other && this == other;
    public static implicit operator bool(ArResolveAnchorOnTerrainFuture value) => value._self != 0;
    public static readonly ArResolveAnchorOnTerrainFuture Null = new(0);
    public bool Equals(ArResolveAnchorOnTerrainFuture other) => _self == other._self;
    public static bool operator ==(ArResolveAnchorOnTerrainFuture lhs, ArResolveAnchorOnTerrainFuture rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArResolveAnchorOnTerrainFuture lhs, ArResolveAnchorOnTerrainFuture rhs) => lhs._self != rhs._self;
    ArResolveAnchorOnTerrainFuture IObject<ArResolveAnchorOnTerrainFuture>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    void IDisposable.Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArResolveAnchorOnTerrainFuture future) => ArFuture.FromIntPtr(future._self);
    public ArAnchor AcquireResultAnchor(ArSession session) {
      Profiler.BeginSample("ArResolveAnchorOnTerrainFuture_acquireResultAnchor");
      ArResolveAnchorOnTerrainFuture_acquireResultAnchor(session, this, out var outAnchor);
      Profiler.EndSample();
      return outAnchor;
    }
    public ArTerrainAnchorState GetResultTerrainAnchorState(ArSession session) {
      Profiler.BeginSample("ArResolveAnchorOnTerrainFuture_getResultTerrainAnchorState");
      ArResolveAnchorOnTerrainFuture_getResultTerrainAnchorState(session, this, out var outTerrainAnchorState);
      Profiler.EndSample();
      return outTerrainAnchorState;
    }
    public ArFutureState GetState(ArSession session) {
      Profiler.BeginSample("ArFuture_getState");
      ArFuture_getState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
    public bool Cancel(ArSession session) {
      Profiler.BeginSample("ArFuture_cancel");
      ArFuture_cancel(session, this, out var outWasCancelled);
      Profiler.EndSample();
      return outWasCancelled != 0;
    }
    public void Release() {
      Profiler.BeginSample("ArFuture_release");
      ArFuture_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArResolveAnchorOnRooftopFuture : IEquatable<ArResolveAnchorOnRooftopFuture>, IObject<ArResolveAnchorOnRooftopFuture>, IReferenceType, IDisposable, ILongLived, IFuture {
    readonly nint _self;
    ArResolveAnchorOnRooftopFuture(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArResolveAnchorOnRooftopFuture FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArResolveAnchorOnRooftopFuture other && this == other;
    public static implicit operator bool(ArResolveAnchorOnRooftopFuture value) => value._self != 0;
    public static readonly ArResolveAnchorOnRooftopFuture Null = new(0);
    public bool Equals(ArResolveAnchorOnRooftopFuture other) => _self == other._self;
    public static bool operator ==(ArResolveAnchorOnRooftopFuture lhs, ArResolveAnchorOnRooftopFuture rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArResolveAnchorOnRooftopFuture lhs, ArResolveAnchorOnRooftopFuture rhs) => lhs._self != rhs._self;
    ArResolveAnchorOnRooftopFuture IObject<ArResolveAnchorOnRooftopFuture>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    void IDisposable.Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArResolveAnchorOnRooftopFuture future) => ArFuture.FromIntPtr(future._self);
    public ArAnchor AcquireResultAnchor(ArSession session) {
      Profiler.BeginSample("ArResolveAnchorOnRooftopFuture_acquireResultAnchor");
      ArResolveAnchorOnRooftopFuture_acquireResultAnchor(session, this, out var outAnchor);
      Profiler.EndSample();
      return outAnchor;
    }
    public ArRooftopAnchorState GetResultRooftopAnchorState(ArSession session) {
      Profiler.BeginSample("ArResolveAnchorOnRooftopFuture_getResultRooftopAnchorState");
      ArResolveAnchorOnRooftopFuture_getResultRooftopAnchorState(session, this, out var outRooftopAnchorState);
      Profiler.EndSample();
      return outRooftopAnchorState;
    }
    public ArFutureState GetState(ArSession session) {
      Profiler.BeginSample("ArFuture_getState");
      ArFuture_getState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
    public bool Cancel(ArSession session) {
      Profiler.BeginSample("ArFuture_cancel");
      ArFuture_cancel(session, this, out var outWasCancelled);
      Profiler.EndSample();
      return outWasCancelled != 0;
    }
    public void Release() {
      Profiler.BeginSample("ArFuture_release");
      ArFuture_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArVpsAvailabilityFuture : IEquatable<ArVpsAvailabilityFuture>, IObject<ArVpsAvailabilityFuture>, IReferenceType, IDisposable, ILongLived, IFuture {
    readonly nint _self;
    ArVpsAvailabilityFuture(nint value) => _self = value;
    public bool IsNull => _self == 0;
    public nint ToIntPtr() => _self;
    public static ArVpsAvailabilityFuture FromIntPtr(nint ptr) => new(ptr);
    public override int GetHashCode() => _self.GetHashCode();
    public override bool Equals(object obj) => obj is ArVpsAvailabilityFuture other && this == other;
    public static implicit operator bool(ArVpsAvailabilityFuture value) => value._self != 0;
    public static readonly ArVpsAvailabilityFuture Null = new(0);
    public bool Equals(ArVpsAvailabilityFuture other) => _self == other._self;
    public static bool operator ==(ArVpsAvailabilityFuture lhs, ArVpsAvailabilityFuture rhs) => lhs._self == rhs._self;
    public static bool operator !=(ArVpsAvailabilityFuture lhs, ArVpsAvailabilityFuture rhs) => lhs._self != rhs._self;
    ArVpsAvailabilityFuture IObject<ArVpsAvailabilityFuture>.InstanceStaticFromIntPtr(nint ptr) => new(ptr);
    void IDisposable.Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArVpsAvailabilityFuture future) => ArFuture.FromIntPtr(future._self);
    public ArVpsAvailability GetResult(ArSession session) {
      Profiler.BeginSample("ArVpsAvailabilityFuture_getResult");
      ArVpsAvailabilityFuture_getResult(session, this, out var outResultAvailability);
      Profiler.EndSample();
      return outResultAvailability;
    }
    public ArFutureState GetState(ArSession session) {
      Profiler.BeginSample("ArFuture_getState");
      ArFuture_getState(session, this, out var outState);
      Profiler.EndSample();
      return outState;
    }
    public bool Cancel(ArSession session) {
      Profiler.BeginSample("ArFuture_cancel");
      ArFuture_cancel(session, this, out var outWasCancelled);
      Profiler.EndSample();
      return outWasCancelled != 0;
    }
    public void Release() {
      Profiler.BeginSample("ArFuture_release");
      ArFuture_release(this);
      Profiler.EndSample();
    }
  }

  public readonly partial struct ArImageCubemap : IDisposable, IReadOnlyList<ArImage> {
    readonly ArImage _item0;
    readonly ArImage _item1;
    readonly ArImage _item2;
    readonly ArImage _item3;
    readonly ArImage _item4;
    readonly ArImage _item5;
    public int Count => 6;
    public ArImage this[int index] => index switch {
      0 => _item0,
      1 => _item1,
      2 => _item2,
      3 => _item3,
      4 => _item4,
      5 => _item5,
      _ => throw new IndexOutOfRangeException()
    };
    public void Dispose() {
      _item0.Release();
      _item1.Release();
      _item2.Release();
      _item3.Release();
      _item4.Release();
      _item5.Release();
    }
  }

  public static partial class ArCoreApk {
    public static unsafe void CheckAvailability(void* env, void* context, out ArAvailability outAvailability) {
      Profiler.BeginSample("ArCoreApk_checkAvailability");
      ArCoreApk_checkAvailability(env, context, out outAvailability);
      Profiler.EndSample();
    }
    public static unsafe void CheckAvailabilityAsync(void* env, void* applicationContext, void* callbackContext, ArAvailabilityCallback callback) {
      Profiler.BeginSample("ArCoreApk_checkAvailabilityAsync");
      ArCoreApk_checkAvailabilityAsync(env, applicationContext, callbackContext, callback);
      Profiler.EndSample();
    }
    public static unsafe ArStatus RequestInstall(void* env, void* applicationActivity, int userRequestedInstall, out ArInstallStatus outInstallStatus) {
      Profiler.BeginSample("ArCoreApk_requestInstall");
      var returnValue = ArCoreApk_requestInstall(env, applicationActivity, userRequestedInstall, out outInstallStatus);
      Profiler.EndSample();
      return returnValue;
    }
    public static unsafe ArStatus RequestInstallCustom(void* env, void* applicationActivity, int userRequestedInstall, ArInstallBehavior installBehavior, ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus) {
      Profiler.BeginSample("ArCoreApk_requestInstallCustom");
      var returnValue = ArCoreApk_requestInstallCustom(env, applicationActivity, userRequestedInstall, installBehavior, messageType, out outInstallStatus);
      Profiler.EndSample();
      return returnValue;
    }
  }

  public static partial class ArString {
    public static unsafe void Release(sbyte* str) {
      Profiler.BeginSample("ArString_release");
      ArString_release(str);
      Profiler.EndSample();
    }
  }

  public static partial class ArByteArray {
    public static unsafe void Release(byte* byteArray) {
      Profiler.BeginSample("ArByteArray_release");
      ArByteArray_release(byteArray);
      Profiler.EndSample();
    }
  }
}
