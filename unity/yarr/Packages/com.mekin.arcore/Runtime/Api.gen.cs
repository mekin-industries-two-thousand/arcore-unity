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

using Mekin.ArCore.Interop;
using System;
using System.Collections.Generic;

using static Mekin.ArCore.Interop.PInvoke;

namespace Mekin.ArCore {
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

  public readonly partial struct ArConfig : IEquatable<ArConfig>, IObject<ArConfig>, IValueType, IDisposable, IPointerConstructible<ArConfig> {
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
    ArConfig IObject<ArConfig>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArConfig IPointerConstructible<ArConfig>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArConfig(ArSession session) => ArConfig_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArConfig_destroy(this);
    public ArLightEstimationMode GetLightEstimationMode(ArSession session) {
      ArConfig_getLightEstimationMode(session, this, out var lightEstimationMode);
      return lightEstimationMode;
    }
    public void SetLightEstimationMode(ArSession session, ArLightEstimationMode lightEstimationMode) => ArConfig_setLightEstimationMode(session, this, lightEstimationMode);
    public ArPlaneFindingMode GetPlaneFindingMode(ArSession session) {
      ArConfig_getPlaneFindingMode(session, this, out var planeFindingMode);
      return planeFindingMode;
    }
    public void SetPlaneFindingMode(ArSession session, ArPlaneFindingMode planeFindingMode) => ArConfig_setPlaneFindingMode(session, this, planeFindingMode);
    public ArUpdateMode GetUpdateMode(ArSession session) {
      ArConfig_getUpdateMode(session, this, out var updateMode);
      return updateMode;
    }
    public void SetUpdateMode(ArSession session, ArUpdateMode updateMode) => ArConfig_setUpdateMode(session, this, updateMode);
    public ArCloudAnchorMode GetCloudAnchorMode(ArSession session) {
      ArConfig_getCloudAnchorMode(session, this, out var outCloudAnchorMode);
      return outCloudAnchorMode;
    }
    public void SetCloudAnchorMode(ArSession session, ArCloudAnchorMode cloudAnchorMode) => ArConfig_setCloudAnchorMode(session, this, cloudAnchorMode);
    public void SetAugmentedImageDatabase(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase) => ArConfig_setAugmentedImageDatabase(session, this, augmentedImageDatabase);
    public void GetAugmentedImageDatabase(ArSession session, ArAugmentedImageDatabase outAugmentedImageDatabase) => ArConfig_getAugmentedImageDatabase(session, this, outAugmentedImageDatabase);
    public ArTextureUpdateMode GetTextureUpdateMode(ArSession session) {
      ArConfig_getTextureUpdateMode(session, this, out var outTextureUpdateMode);
      return outTextureUpdateMode;
    }
    public void SetTextureUpdateMode(ArSession session, ArTextureUpdateMode textureUpdateMode) => ArConfig_setTextureUpdateMode(session, this, textureUpdateMode);
    public ArAugmentedFaceMode GetAugmentedFaceMode(ArSession session) {
      ArConfig_getAugmentedFaceMode(session, this, out var augmentedFaceMode);
      return augmentedFaceMode;
    }
    public void SetAugmentedFaceMode(ArSession session, ArAugmentedFaceMode augmentedFaceMode) => ArConfig_setAugmentedFaceMode(session, this, augmentedFaceMode);
    public void SetFocusMode(ArSession session, ArFocusMode focusMode) => ArConfig_setFocusMode(session, this, focusMode);
    public ArFocusMode GetFocusMode(ArSession session) {
      ArConfig_getFocusMode(session, this, out var focusMode);
      return focusMode;
    }
    public ArFlashMode GetFlashMode(ArSession session) {
      ArConfig_getFlashMode(session, this, out var outFlashMode);
      return outFlashMode;
    }
    public void SetFlashMode(ArSession session, ArFlashMode flashMode) => ArConfig_setFlashMode(session, this, flashMode);
    public ArImageStabilizationMode GetImageStabilizationMode(ArSession session) {
      ArConfig_getImageStabilizationMode(session, this, out var outImageStabilizationMode);
      return outImageStabilizationMode;
    }
    public void SetImageStabilizationMode(ArSession session, ArImageStabilizationMode imageStabilizationMode) => ArConfig_setImageStabilizationMode(session, this, imageStabilizationMode);
    public void SetGeospatialMode(ArSession session, ArGeospatialMode geospatialMode) => ArConfig_setGeospatialMode(session, this, geospatialMode);
    public ArGeospatialMode GetGeospatialMode(ArSession session) {
      ArConfig_getGeospatialMode(session, this, out var outGeospatialMode);
      return outGeospatialMode;
    }
    public void SetStreetscapeGeometryMode(ArSession session, ArStreetscapeGeometryMode streetscapeGeometryMode) => ArConfig_setStreetscapeGeometryMode(session, this, streetscapeGeometryMode);
    public ArStreetscapeGeometryMode GetStreetscapeGeometryMode(ArSession session) {
      ArConfig_getStreetscapeGeometryMode(session, this, out var outStreetscapeGeometryMode);
      return outStreetscapeGeometryMode;
    }
    public ArDepthMode GetDepthMode(ArSession session) {
      ArConfig_getDepthMode(session, this, out var outDepthMode);
      return outDepthMode;
    }
    public ArSemanticMode GetSemanticMode(ArSession session) {
      ArConfig_getSemanticMode(session, this, out var outSemanticMode);
      return outSemanticMode;
    }
    public void SetDepthMode(ArSession session, ArDepthMode mode) => ArConfig_setDepthMode(session, this, mode);
    public void SetSemanticMode(ArSession session, ArSemanticMode semanticMode) => ArConfig_setSemanticMode(session, this, semanticMode);
    public void SetInstantPlacementMode(ArSession session, ArInstantPlacementMode instantPlacementMode) => ArConfig_setInstantPlacementMode(session, this, instantPlacementMode);
    public ArInstantPlacementMode GetInstantPlacementMode(ArSession session) {
      ArConfig_getInstantPlacementMode(session, this, out var instantPlacementMode);
      return instantPlacementMode;
    }
  }

  public readonly partial struct ArCameraConfig : IEquatable<ArCameraConfig>, IObject<ArCameraConfig>, IValueType, IDisposable, IPointerConstructible<ArCameraConfig> {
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
    ArCameraConfig IObject<ArCameraConfig>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArCameraConfig IPointerConstructible<ArCameraConfig>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArCameraConfig(ArSession session) => ArCameraConfig_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArCameraConfig_destroy(this);
    public void GetImageDimensions(ArSession session, out int outWidth, out int outHeight) => ArCameraConfig_getImageDimensions(session, this, out outWidth, out outHeight);
    public void GetTextureDimensions(ArSession session, out int outWidth, out int outHeight) => ArCameraConfig_getTextureDimensions(session, this, out outWidth, out outHeight);
    public void GetFpsRange(ArSession session, out int outMinFps, out int outMaxFps) => ArCameraConfig_getFpsRange(session, this, out outMinFps, out outMaxFps);
    public ArCameraConfigDepthSensorUsage GetDepthSensorUsage(ArSession session) {
      ArCameraConfig_getDepthSensorUsage(session, this, out var outDepthSensorUsage);
      return outDepthSensorUsage;
    }
    public unsafe sbyte* GetCameraId(ArSession session) {
      ArCameraConfig_getCameraId(session, this, out var outCameraId);
      return outCameraId;
    }
    public ArCameraConfigFacingDirection GetFacingDirection(ArSession session) {
      ArCameraConfig_getFacingDirection(session, this, out var outFacing);
      return outFacing;
    }
    public ArCameraConfigStereoCameraUsage GetStereoCameraUsage(ArSession session) {
      ArCameraConfig_getStereoCameraUsage(session, this, out var outStereoCameraUsage);
      return outStereoCameraUsage;
    }
  }

  public readonly partial struct ArCameraConfigList : IEquatable<ArCameraConfigList>, IObject<ArCameraConfigList>, IValueType, IDisposable, IPointerConstructible<ArCameraConfigList> {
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
    ArCameraConfigList IObject<ArCameraConfigList>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArCameraConfigList IPointerConstructible<ArCameraConfigList>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArCameraConfigList(ArSession session) => ArCameraConfigList_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArCameraConfigList_destroy(this);
    public int GetSize(ArSession session) {
      ArCameraConfigList_getSize(session, this, out var outSize);
      return outSize;
    }
    public void GetItem(ArSession session, int index, ArCameraConfig outCameraConfig) => ArCameraConfigList_getItem(session, this, index, outCameraConfig);
  }

  public readonly partial struct ArCameraConfigFilter : IEquatable<ArCameraConfigFilter>, IObject<ArCameraConfigFilter>, IValueType, IDisposable, IPointerConstructible<ArCameraConfigFilter> {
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
    ArCameraConfigFilter IObject<ArCameraConfigFilter>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArCameraConfigFilter IPointerConstructible<ArCameraConfigFilter>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArCameraConfigFilter(ArSession session) => ArCameraConfigFilter_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArCameraConfigFilter_destroy(this);
    public void SetTargetFps(ArSession session, ArCameraConfigTargetFps fpsFilters /* changed from uint */) => ArCameraConfigFilter_setTargetFps(session, this, fpsFilters);
    public ArCameraConfigTargetFps GetTargetFps(ArSession session) {
      ArCameraConfigFilter_getTargetFps(session, this, out var outFpsFilters);
      return outFpsFilters;
    }
    public void SetDepthSensorUsage(ArSession session, ArCameraConfigDepthSensorUsage depthSensorUsageFilters /* changed from uint */) => ArCameraConfigFilter_setDepthSensorUsage(session, this, depthSensorUsageFilters);
    public ArCameraConfigDepthSensorUsage GetDepthSensorUsage(ArSession session) {
      ArCameraConfigFilter_getDepthSensorUsage(session, this, out var outDepthSensorUsage);
      return outDepthSensorUsage;
    }
    public void SetStereoCameraUsage(ArSession session, ArCameraConfigStereoCameraUsage stereoCameraUsageFilters /* changed from uint */) => ArCameraConfigFilter_setStereoCameraUsage(session, this, stereoCameraUsageFilters);
    public ArCameraConfigStereoCameraUsage GetStereoCameraUsage(ArSession session) {
      ArCameraConfigFilter_getStereoCameraUsage(session, this, out var outStereoCameraUsage);
      return outStereoCameraUsage;
    }
    public void SetFacingDirection(ArSession session, ArCameraConfigFacingDirection facingDirectionFilter) => ArCameraConfigFilter_setFacingDirection(session, this, facingDirectionFilter);
    public ArCameraConfigFacingDirection GetFacingDirection(ArSession session) {
      ArCameraConfigFilter_getFacingDirection(session, this, out var outFacingDirectionFilter);
      return outFacingDirectionFilter;
    }
  }

  public readonly partial struct ArRecordingConfig : IEquatable<ArRecordingConfig>, IObject<ArRecordingConfig>, IValueType, IDisposable, IPointerConstructible<ArRecordingConfig> {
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
    ArRecordingConfig IObject<ArRecordingConfig>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArRecordingConfig IPointerConstructible<ArRecordingConfig>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArRecordingConfig(ArSession session) => ArRecordingConfig_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArRecordingConfig_destroy(this);
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public unsafe sbyte* GetMp4DatasetFilePath(ArSession session) {
      ArRecordingConfig_getMp4DatasetFilePath(session, this, out var outMp4DatasetFilePath);
      return outMp4DatasetFilePath;
    }
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public unsafe void SetMp4DatasetFilePath(ArSession session, sbyte* mp4DatasetFilePath) => ArRecordingConfig_setMp4DatasetFilePath(session, this, mp4DatasetFilePath);
    public unsafe sbyte* GetMp4DatasetUri(ArSession session) {
      ArRecordingConfig_getMp4DatasetUri(session, this, out var outMp4DatasetUri);
      return outMp4DatasetUri;
    }
    public unsafe void SetMp4DatasetUri(ArSession session, sbyte* mp4DatasetUri) => ArRecordingConfig_setMp4DatasetUri(session, this, mp4DatasetUri);
    public int GetAutoStopOnPause(ArSession session) {
      ArRecordingConfig_getAutoStopOnPause(session, this, out var outConfigEnabled);
      return outConfigEnabled;
    }
    public void SetAutoStopOnPause(ArSession session, int configEnabled) => ArRecordingConfig_setAutoStopOnPause(session, this, configEnabled);
    public int GetRecordingRotation(ArSession session) {
      ArRecordingConfig_getRecordingRotation(session, this, out var outRecordingRotation);
      return outRecordingRotation;
    }
    public void SetRecordingRotation(ArSession session, int recordingRotation) => ArRecordingConfig_setRecordingRotation(session, this, recordingRotation);
    public void AddTrack(ArSession session, ArTrack track) => ArRecordingConfig_addTrack(session, this, track);
  }

  public readonly partial struct ArTrack : IEquatable<ArTrack>, IObject<ArTrack>, IValueType, IDisposable, IPointerConstructible<ArTrack> {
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
    ArTrack IObject<ArTrack>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArTrack IPointerConstructible<ArTrack>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArTrack(ArSession session) => ArTrack_create(session, out this);
    public void SetId(ArSession session, in Guid trackIdUuid16) => ArTrack_setId(session, this, in trackIdUuid16);
    public unsafe void SetMetadata(ArSession session, byte* trackMetadataBuffer, ulong trackMetadataBufferSize) => ArTrack_setMetadata(session, this, trackMetadataBuffer, trackMetadataBufferSize);
    public unsafe void SetMimeType(ArSession session, sbyte* mimeType) => ArTrack_setMimeType(session, this, mimeType);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArTrack_destroy(this);
  }

  public readonly partial struct ArSession : IEquatable<ArSession>, IObject<ArSession>, IValueType, IDisposable, IPointerConstructible<ArSession> {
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
    ArSession IObject<ArSession>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArSession IPointerConstructible<ArSession>.FromIntPtrInternal(nint ptr) => new(ptr);
    public static unsafe ArStatus Create(void* env, void* context, out ArSession outSessionPointer) => ArSession_create(env, context, out outSessionPointer);
    public static unsafe ArStatus CreateWithFeatures(void* env, void* context, ArSessionFeature* features, out ArSession outSessionPointer) => ArSession_createWithFeatures(env, context, features, out outSessionPointer);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArSession_destroy(this);
    [Obsolete("Deprecated in release 1.2.0. Please see function documentation")]
    public ArStatus CheckSupported(ArConfig config) => ArSession_checkSupported(this, config);
    public ArStatus Configure(ArConfig config) => ArSession_configure(this, config);
    public void GetConfig(ArConfig outConfig) => ArSession_getConfig(this, outConfig);
    public ArStatus Resume() => ArSession_resume(this);
    public ArStatus Pause() => ArSession_pause(this);
    public unsafe void SetCameraTextureNames(int numberOfTextures, uint* textureIds) => ArSession_setCameraTextureNames(this, numberOfTextures, textureIds);
    public void SetCameraTextureName(uint textureId) => ArSession_setCameraTextureName(this, textureId);
    public void SetDisplayGeometry(ASurfaceRotation rotation /* changed from int */, int width, int height) => ArSession_setDisplayGeometry(this, rotation, width, height);
    public ArStatus Update(ArFrame outFrame) => ArSession_update(this, outFrame);
    public ArStatus AcquireNewAnchor(ArPose pose, out ArAnchor outAnchor) => ArSession_acquireNewAnchor(this, pose, out outAnchor);
    public void GetAllAnchors(ArAnchorList outAnchorList) => ArSession_getAllAnchors(this, outAnchorList);
    public void GetAllTrackables(ArTrackableType filterType, ArTrackableList outTrackableList) => ArSession_getAllTrackables(this, filterType, outTrackableList);
    public ArStatus EstimateFeatureMapQualityForHosting(ArPose pose, out ArFeatureMapQuality outFeatureMapQuality) => ArSession_estimateFeatureMapQualityForHosting(this, pose, out outFeatureMapQuality);
    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public ArStatus HostAndAcquireNewCloudAnchor(ArAnchor anchor, out ArAnchor outCloudAnchor) => ArSession_hostAndAcquireNewCloudAnchor(this, anchor, out outCloudAnchor);
    [Obsolete("Use @c ::ArSession_resolveCloudAnchorAsync instead.")]
    public unsafe ArStatus ResolveAndAcquireNewCloudAnchor(sbyte* cloudAnchorId, out ArAnchor outCloudAnchor) => ArSession_resolveAndAcquireNewCloudAnchor(this, cloudAnchorId, out outCloudAnchor);
    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public ArStatus HostAndAcquireNewCloudAnchorWithTtl(ArAnchor anchor, int ttlDays, out ArAnchor outCloudAnchor) => ArSession_hostAndAcquireNewCloudAnchorWithTtl(this, anchor, ttlDays, out outCloudAnchor);
    public unsafe ArStatus HostCloudAnchorAsync(ArAnchor anchor, int ttlDays, void* context, ArHostCloudAnchorCallback callback, out ArHostCloudAnchorFuture outFuture) => ArSession_hostCloudAnchorAsync(this, anchor, ttlDays, context, callback, out outFuture);
    public unsafe ArStatus ResolveCloudAnchorAsync(sbyte* cloudAnchorId, void* context, ArResolveCloudAnchorCallback callback, out ArResolveCloudAnchorFuture outFuture) => ArSession_resolveCloudAnchorAsync(this, cloudAnchorId, context, callback, out outFuture);
    [Obsolete("Deprecated in release 1.11.0. Please see function documentation.")]
    public void GetSupportedCameraConfigs(ArCameraConfigList list) => ArSession_getSupportedCameraConfigs(this, list);
    public ArStatus SetCameraConfig(ArCameraConfig cameraConfig) => ArSession_setCameraConfig(this, cameraConfig);
    public void GetCameraConfig(ArCameraConfig outCameraConfig) => ArSession_getCameraConfig(this, outCameraConfig);
    public void GetSupportedCameraConfigsWithFilter(ArCameraConfigFilter filter, ArCameraConfigList list) => ArSession_getSupportedCameraConfigsWithFilter(this, filter, list);
    public ArEarth AcquireEarth() {
      ArSession_acquireEarth(this, out var outEarth);
      return outEarth;
    }
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public unsafe ArStatus SetPlaybackDataset(sbyte* mp4DatasetFilePath) => ArSession_setPlaybackDataset(this, mp4DatasetFilePath);
    public unsafe ArStatus SetPlaybackDatasetUri(sbyte* mp4DatasetUri) => ArSession_setPlaybackDatasetUri(this, mp4DatasetUri);
    public ArPlaybackStatus PlaybackStatus {
      get {
        ArSession_getPlaybackStatus(this, out var outPlaybackStatus);
        return outPlaybackStatus;
      }
    }
    public ArStatus StartRecording(ArRecordingConfig recordingConfig) => ArSession_startRecording(this, recordingConfig);
    public ArStatus StopRecording() => ArSession_stopRecording(this);
    public ArRecordingStatus RecordingStatus {
      get {
        ArSession_getRecordingStatus(this, out var outRecordingStatus);
        return outRecordingStatus;
      }
    }
    public bool IsDepthModeSupported(ArDepthMode depthMode) {
      ArSession_isDepthModeSupported(this, depthMode, out var outIsSupported);
      return outIsSupported != 0;
    }
    public int IsImageStabilizationModeSupported(ArImageStabilizationMode imageStabilizationMode) {
      ArSession_isImageStabilizationModeSupported(this, imageStabilizationMode, out var outIsSupported);
      return outIsSupported;
    }
    public int IsSemanticModeSupported(ArSemanticMode semanticMode) {
      ArSession_isSemanticModeSupported(this, semanticMode, out var outIsSupported);
      return outIsSupported;
    }
    public int IsGeospatialModeSupported(ArGeospatialMode geospatialMode) {
      ArSession_isGeospatialModeSupported(this, geospatialMode, out var outIsSupported);
      return outIsSupported;
    }
    public unsafe ArStatus CheckVpsAvailabilityAsync(double latitudeDegrees, double longitudeDegrees, void* context, ArVpsAvailabilityCallback callback, out ArVpsAvailabilityFuture outFuture) => ArSession_checkVpsAvailabilityAsync(this, latitudeDegrees, longitudeDegrees, context, callback, out outFuture);
  }

  public readonly partial struct ArPose : IEquatable<ArPose>, IObject<ArPose>, IValueType, IDisposable, IPointerConstructible<ArPose> {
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
    ArPose IObject<ArPose>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArPose IPointerConstructible<ArPose>.FromIntPtrInternal(nint ptr) => new(ptr);
    public unsafe ArPose(ArSession session, float* poseRaw) => ArPose_create(session, poseRaw, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArPose_destroy(this);
    public unsafe void GetPoseRaw(ArSession session, float* outPoseRaw7) => ArPose_getPoseRaw(session, this, outPoseRaw7);
    public unsafe void GetMatrix(ArSession session, float* outMatrixColMajor4x4) => ArPose_getMatrix(session, this, outMatrixColMajor4x4);
  }

  public readonly partial struct ArCamera : IEquatable<ArCamera>, IObject<ArCamera>, IReferenceType, IDisposable, ILongLived, IPointerConstructible<ArCamera> {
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
    ArCamera IObject<ArCamera>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArCamera IPointerConstructible<ArCamera>.FromIntPtrInternal(nint ptr) => new(ptr);
    public void GetPose(ArSession session, ArPose outPose) => ArCamera_getPose(session, this, outPose);
    public void GetDisplayOrientedPose(ArSession session, ArPose outPose) => ArCamera_getDisplayOrientedPose(session, this, outPose);
    public unsafe void GetViewMatrix(ArSession session, float* outColMajor4x4) => ArCamera_getViewMatrix(session, this, outColMajor4x4);
    public ArTrackingState GetTrackingState(ArSession session) {
      ArCamera_getTrackingState(session, this, out var outTrackingState);
      return outTrackingState;
    }
    public ArTrackingFailureReason GetTrackingFailureReason(ArSession session) {
      ArCamera_getTrackingFailureReason(session, this, out var outTrackingFailureReason);
      return outTrackingFailureReason;
    }
    public unsafe void GetProjectionMatrix(ArSession session, float near, float far, float* destColMajor4x4) => ArCamera_getProjectionMatrix(session, this, near, far, destColMajor4x4);
    public void GetImageIntrinsics(ArSession session, ArCameraIntrinsics outCameraIntrinsics) => ArCamera_getImageIntrinsics(session, this, outCameraIntrinsics);
    public void GetTextureIntrinsics(ArSession session, ArCameraIntrinsics outCameraIntrinsics) => ArCamera_getTextureIntrinsics(session, this, outCameraIntrinsics);
    void IDisposable.Dispose() => Release();
    public void Release() => ArCamera_release(this);
  }

  public readonly partial struct ArCameraIntrinsics : IEquatable<ArCameraIntrinsics>, IObject<ArCameraIntrinsics>, IValueType, IDisposable, IPointerConstructible<ArCameraIntrinsics> {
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
    ArCameraIntrinsics IObject<ArCameraIntrinsics>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArCameraIntrinsics IPointerConstructible<ArCameraIntrinsics>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArCameraIntrinsics(ArSession session) => ArCameraIntrinsics_create(session, out this);
    public void GetFocalLength(ArSession session, out float outFx, out float outFy) => ArCameraIntrinsics_getFocalLength(session, this, out outFx, out outFy);
    public void GetPrincipalPoint(ArSession session, out float outCx, out float outCy) => ArCameraIntrinsics_getPrincipalPoint(session, this, out outCx, out outCy);
    public void GetImageDimensions(ArSession session, out int outWidth, out int outHeight) => ArCameraIntrinsics_getImageDimensions(session, this, out outWidth, out outHeight);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArCameraIntrinsics_destroy(this);
  }

  public readonly partial struct ArFrame : IEquatable<ArFrame>, IObject<ArFrame>, IValueType, IDisposable, IPointerConstructible<ArFrame> {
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
    ArFrame IObject<ArFrame>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArFrame IPointerConstructible<ArFrame>.FromIntPtrInternal(nint ptr) => new(ptr);
    public unsafe ArStatus RecordTrackData(ArSession session, in Guid trackIdUuid16, void* payload, ulong payloadSize) => ArFrame_recordTrackData(session, this, in trackIdUuid16, payload, payloadSize);
    public ArFrame(ArSession session) => ArFrame_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArFrame_destroy(this);
    public bool GetDisplayGeometryChanged(ArSession session) {
      ArFrame_getDisplayGeometryChanged(session, this, out var outGeometryChanged);
      return outGeometryChanged != 0;
    }
    public long GetTimestamp(ArSession session) {
      ArFrame_getTimestamp(session, this, out var outTimestampNs);
      return outTimestampNs;
    }
    public void GetAndroidSensorPose(ArSession session, ArPose outPose) => ArFrame_getAndroidSensorPose(session, this, outPose);
    [Obsolete("Deprecated in release 1.7.0. Please see function documentation.")]
    public unsafe void TransformDisplayUvCoords(ArSession session, int numElements, float* uvsIn, float* uvsOut) => ArFrame_transformDisplayUvCoords(session, this, numElements, uvsIn, uvsOut);
    public unsafe void TransformCoordinates2d(ArSession session, ArCoordinates2dType inputCoordinates, int numberOfVertices, float* vertices2d, ArCoordinates2dType outputCoordinates, float* outVertices2d) => ArFrame_transformCoordinates2d(session, this, inputCoordinates, numberOfVertices, vertices2d, outputCoordinates, outVertices2d);
    public float TransformCoordinates3d(ArSession session, ArCoordinates2dType inputCoordinates, int numberOfVertices, in float vertices2d, ArCoordinates3dType outputCoordinates) {
      ArFrame_transformCoordinates3d(session, this, inputCoordinates, numberOfVertices, in vertices2d, outputCoordinates, out var outVertices3d);
      return outVertices3d;
    }
    public void HitTest(ArSession session, float pixelX, float pixelY, ArHitResultList hitResultList) => ArFrame_hitTest(session, this, pixelX, pixelY, hitResultList);
    public void HitTestInstantPlacement(ArSession session, float pixelX, float pixelY, float approximateDistanceMeters, ArHitResultList hitResultList) => ArFrame_hitTestInstantPlacement(session, this, pixelX, pixelY, approximateDistanceMeters, hitResultList);
    public unsafe void HitTestRay(ArSession session, float* rayOrigin3, float* rayDirection3, ArHitResultList hitResultList) => ArFrame_hitTestRay(session, this, rayOrigin3, rayDirection3, hitResultList);
    public void GetLightEstimate(ArSession session, ArLightEstimate outLightEstimate) => ArFrame_getLightEstimate(session, this, outLightEstimate);
    public ArStatus AcquirePointCloud(ArSession session, out ArPointCloud outPointCloud) => ArFrame_acquirePointCloud(session, this, out outPointCloud);
    public ArCamera AcquireCamera(ArSession session) {
      ArFrame_acquireCamera(session, this, out var outCamera);
      return outCamera;
    }
    public ArStatus AcquireImageMetadata(ArSession session, out ArImageMetadata outMetadata) => ArFrame_acquireImageMetadata(session, this, out outMetadata);
    public ArStatus AcquireCameraImage(ArSession session, out ArImage outImage) => ArFrame_acquireCameraImage(session, this, out outImage);
    public void GetUpdatedAnchors(ArSession session, ArAnchorList outAnchorList) => ArFrame_getUpdatedAnchors(session, this, outAnchorList);
    public void GetUpdatedTrackables(ArSession session, ArTrackableType filterType, ArTrackableList outTrackableList) => ArFrame_getUpdatedTrackables(session, this, filterType, outTrackableList);
    public void GetUpdatedTrackData(ArSession session, in Guid trackIdUuid16, ArTrackDataList outTrackDataList) => ArFrame_getUpdatedTrackData(session, this, in trackIdUuid16, outTrackDataList);
    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public ArStatus AcquireDepthImage(ArSession session, out ArImage outDepthImage) => ArFrame_acquireDepthImage(session, this, out outDepthImage);
    public ArStatus AcquireDepthImage16Bits(ArSession session, out ArImage outDepthImage) => ArFrame_acquireDepthImage16Bits(session, this, out outDepthImage);
    public ArStatus AcquireDepthImageMeters(ArSession session, out ArImage outDepthImage) => ArFrame_acquireDepthImageMeters(session, this, out outDepthImage);
    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireRawDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireRawDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public ArStatus AcquireRawDepthImage(ArSession session, out ArImage outDepthImage) => ArFrame_acquireRawDepthImage(session, this, out outDepthImage);
    public ArStatus AcquireRawDepthImage16Bits(ArSession session, out ArImage outDepthImage) => ArFrame_acquireRawDepthImage16Bits(session, this, out outDepthImage);
    public ArStatus AcquireRawDepthImageMeters(ArSession session, out ArImage outDepthImage) => ArFrame_acquireRawDepthImageMeters(session, this, out outDepthImage);
    public ArStatus AcquireRawDepthConfidenceImage(ArSession session, out ArImage outConfidenceImage) => ArFrame_acquireRawDepthConfidenceImage(session, this, out outConfidenceImage);
    public ArStatus AcquireSemanticImage(ArSession session, out ArImage outSemanticImage) => ArFrame_acquireSemanticImage(session, this, out outSemanticImage);
    public ArStatus AcquireSemanticConfidenceImage(ArSession session, out ArImage outSemanticConfidenceImage) => ArFrame_acquireSemanticConfidenceImage(session, this, out outSemanticConfidenceImage);
    public ArStatus GetSemanticLabelFraction(ArSession session, ArSemanticLabel queryLabel, out float outFraction) => ArFrame_getSemanticLabelFraction(session, this, queryLabel, out outFraction);
    public unsafe ArStatus GetHardwareBuffer(ArSession session, out void* outHardwareBuffer) => ArFrame_getHardwareBuffer(session, this, out outHardwareBuffer);
    public uint GetCameraTextureName(ArSession session) {
      ArFrame_getCameraTextureName(session, this, out var outTextureId);
      return outTextureId;
    }
  }

  public readonly partial struct ArLightEstimate : IEquatable<ArLightEstimate>, IObject<ArLightEstimate>, IValueType, IDisposable, IPointerConstructible<ArLightEstimate> {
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
    ArLightEstimate IObject<ArLightEstimate>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArLightEstimate IPointerConstructible<ArLightEstimate>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArLightEstimate(ArSession session) => ArLightEstimate_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArLightEstimate_destroy(this);
    public ArLightEstimateState GetState(ArSession session) {
      ArLightEstimate_getState(session, this, out var outLightEstimateState);
      return outLightEstimateState;
    }
    public float GetPixelIntensity(ArSession session) {
      ArLightEstimate_getPixelIntensity(session, this, out var outPixelIntensity);
      return outPixelIntensity;
    }
    public unsafe void GetColorCorrection(ArSession session, float* outColorCorrection4) => ArLightEstimate_getColorCorrection(session, this, outColorCorrection4);
    public long GetTimestamp(ArSession session) {
      ArLightEstimate_getTimestamp(session, this, out var outTimestampNs);
      return outTimestampNs;
    }
    public unsafe void GetEnvironmentalHdrMainLightDirection(ArSession session, float* outDirection3) => ArLightEstimate_getEnvironmentalHdrMainLightDirection(session, this, outDirection3);
    public unsafe void GetEnvironmentalHdrMainLightIntensity(ArSession session, float* outIntensity3) => ArLightEstimate_getEnvironmentalHdrMainLightIntensity(session, this, outIntensity3);
    public unsafe void GetEnvironmentalHdrAmbientSphericalHarmonics(ArSession session, float* outCoefficients27) => ArLightEstimate_getEnvironmentalHdrAmbientSphericalHarmonics(session, this, outCoefficients27);
    public ArImageCubemap AcquireEnvironmentalHdrCubemap(ArSession session) {
      ArLightEstimate_acquireEnvironmentalHdrCubemap(session, this, out var outTextures6);
      return outTextures6;
    }
  }

  public readonly partial struct ArPointCloud : IEquatable<ArPointCloud>, IObject<ArPointCloud>, IReferenceType, IDisposable, ITransientLargeData, IPointerConstructible<ArPointCloud> {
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
    ArPointCloud IObject<ArPointCloud>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArPointCloud IPointerConstructible<ArPointCloud>.FromIntPtrInternal(nint ptr) => new(ptr);
    public int GetNumberOfPoints(ArSession session) {
      ArPointCloud_getNumberOfPoints(session, this, out var outNumberOfPoints);
      return outNumberOfPoints;
    }
    public unsafe float* GetData(ArSession session) {
      ArPointCloud_getData(session, this, out var outPointCloudData);
      return outPointCloudData;
    }
    public unsafe int* GetPointIds(ArSession session) {
      ArPointCloud_getPointIds(session, this, out var outPointIds);
      return outPointIds;
    }
    public long GetTimestamp(ArSession session) {
      ArPointCloud_getTimestamp(session, this, out var outTimestampNs);
      return outTimestampNs;
    }
    void IDisposable.Dispose() => Release();
    public void Release() => ArPointCloud_release(this);
  }

  public readonly partial struct ArImageMetadata : IEquatable<ArImageMetadata>, IObject<ArImageMetadata>, IReferenceType, IDisposable, ITransientLargeData, IPointerConstructible<ArImageMetadata> {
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
    ArImageMetadata IObject<ArImageMetadata>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArImageMetadata IPointerConstructible<ArImageMetadata>.FromIntPtrInternal(nint ptr) => new(ptr);
    void IDisposable.Dispose() => Release();
    public void Release() => ArImageMetadata_release(this);
    public unsafe void GetAllKeys(ArSession session, out int outNumberOfTags, out uint* outTags) => ArImageMetadata_getAllKeys(session, this, out outNumberOfTags, out outTags);
    public ArStatus GetConstEntry(ArSession session, uint tag, out ArImageMetadata_const_entry outMetadataEntry) => ArImageMetadata_getConstEntry(session, this, tag, out outMetadataEntry);
  }

  public readonly partial struct ArImage : IEquatable<ArImage>, IObject<ArImage>, IReferenceType, IDisposable, ITransientLargeData, IPointerConstructible<ArImage> {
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
    ArImage IObject<ArImage>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArImage IPointerConstructible<ArImage>.FromIntPtrInternal(nint ptr) => new(ptr);
    public int GetWidth(ArSession session) {
      ArImage_getWidth(session, this, out var outWidth);
      return outWidth;
    }
    public int GetHeight(ArSession session) {
      ArImage_getHeight(session, this, out var outHeight);
      return outHeight;
    }
    public long GetTimestamp(ArSession session) {
      ArImage_getTimestamp(session, this, out var outTimestampNs);
      return outTimestampNs;
    }
    public ArImageFormat GetFormat(ArSession session) {
      ArImage_getFormat(session, this, out var outFormat);
      return outFormat;
    }
    public int GetNumberOfPlanes(ArSession session) {
      ArImage_getNumberOfPlanes(session, this, out var outNumPlanes);
      return outNumPlanes;
    }
    public int GetPlanePixelStride(ArSession session, int planeIndex) {
      ArImage_getPlanePixelStride(session, this, planeIndex, out var outPixelStride);
      return outPixelStride;
    }
    public int GetPlaneRowStride(ArSession session, int planeIndex) {
      ArImage_getPlaneRowStride(session, this, planeIndex, out var outRowStride);
      return outRowStride;
    }
    public unsafe void GetPlaneData(ArSession session, int planeIndex, out byte* outData, out int outDataLength) => ArImage_getPlaneData(session, this, planeIndex, out outData, out outDataLength);
    void IDisposable.Dispose() => Release();
    public void Release() => ArImage_release(this);
  }

  public readonly partial struct ArTrackable : IEquatable<ArTrackable>, IObject<ArTrackable>, IReferenceType, IDisposable, ILongLived, IPointerConstructible<ArTrackable> {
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
    ArTrackable IObject<ArTrackable>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArTrackable IPointerConstructible<ArTrackable>.FromIntPtrInternal(nint ptr) => new(ptr);
    void IDisposable.Dispose() => Release();
    public void Release() => ArTrackable_release(this);
    public ArTrackableType GetType(ArSession session) {
      ArTrackable_getType(session, this, out var outTrackableType);
      return outTrackableType;
    }
    public ArTrackingState GetTrackingState(ArSession session) {
      ArTrackable_getTrackingState(session, this, out var outTrackingState);
      return outTrackingState;
    }
    public ArStatus AcquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) => ArTrackable_acquireNewAnchor(session, this, pose, out outAnchor);
    public void GetAnchors(ArSession session, ArAnchorList outAnchorList) => ArTrackable_getAnchors(session, this, outAnchorList);
    public static explicit operator ArPlane(ArTrackable trackable) => ArPlane.FromIntPtr(trackable._self);
    public static explicit operator ArPoint(ArTrackable trackable) => ArPoint.FromIntPtr(trackable._self);
    public static explicit operator ArDepthPoint(ArTrackable trackable) => ArDepthPoint.FromIntPtr(trackable._self);
    public static explicit operator ArInstantPlacementPoint(ArTrackable trackable) => ArInstantPlacementPoint.FromIntPtr(trackable._self);
    public static explicit operator ArAugmentedImage(ArTrackable trackable) => ArAugmentedImage.FromIntPtr(trackable._self);
    public static explicit operator ArAugmentedFace(ArTrackable trackable) => ArAugmentedFace.FromIntPtr(trackable._self);
    public static explicit operator ArStreetscapeGeometry(ArTrackable trackable) => ArStreetscapeGeometry.FromIntPtr(trackable._self);
    public static explicit operator ArEarth(ArTrackable trackable) => ArEarth.FromIntPtr(trackable._self);
  }

  public readonly partial struct ArTrackableList : IEquatable<ArTrackableList>, IObject<ArTrackableList>, IValueType, IDisposable, IPointerConstructible<ArTrackableList> {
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
    ArTrackableList IObject<ArTrackableList>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArTrackableList IPointerConstructible<ArTrackableList>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArTrackableList(ArSession session) => ArTrackableList_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArTrackableList_destroy(this);
    public int GetSize(ArSession session) {
      ArTrackableList_getSize(session, this, out var outSize);
      return outSize;
    }
    public ArTrackable AcquireItem(ArSession session, int index) {
      ArTrackableList_acquireItem(session, this, index, out var outTrackable);
      return outTrackable;
    }
  }

  public readonly partial struct ArTrackData : IEquatable<ArTrackData>, IObject<ArTrackData>, IReferenceType, IDisposable, ILongLived, IPointerConstructible<ArTrackData> {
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
    ArTrackData IObject<ArTrackData>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArTrackData IPointerConstructible<ArTrackData>.FromIntPtrInternal(nint ptr) => new(ptr);
    public long GetFrameTimestamp(ArSession session) {
      ArTrackData_getFrameTimestamp(session, this, out var outTimestampNs);
      return outTimestampNs;
    }
    public unsafe void GetData(ArSession session, out byte* outData, out int outSize) => ArTrackData_getData(session, this, out outData, out outSize);
    void IDisposable.Dispose() => Release();
    public void Release() => ArTrackData_release(this);
  }

  public readonly partial struct ArTrackDataList : IEquatable<ArTrackDataList>, IObject<ArTrackDataList>, IValueType, IDisposable, IPointerConstructible<ArTrackDataList> {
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
    ArTrackDataList IObject<ArTrackDataList>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArTrackDataList IPointerConstructible<ArTrackDataList>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArTrackDataList(ArSession session) => ArTrackDataList_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArTrackDataList_destroy(this);
    public int GetSize(ArSession session) {
      ArTrackDataList_getSize(session, this, out var outSize);
      return outSize;
    }
    public ArTrackData AcquireItem(ArSession session, int index) {
      ArTrackDataList_acquireItem(session, this, index, out var outTrackData);
      return outTrackData;
    }
  }

  public readonly partial struct ArPlane : IEquatable<ArPlane>, IObject<ArPlane>, IReferenceType, IDisposable, ILongLived, ITrackable, IPointerConstructible<ArPlane> {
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
    ArPlane IObject<ArPlane>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.Plane;
    ArTrackableType ITrackable.TrackableTypeInternal => ArTrackableType.Plane;
    public void Release() => ArTrackable_release(this);
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArPlane obj) => ArTrackable.FromIntPtr(obj._self);
    ArPlane IPointerConstructible<ArPlane>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArPlane AcquireSubsumedBy(ArSession session) {
      ArPlane_acquireSubsumedBy(session, this, out var outSubsumedBy);
      return outSubsumedBy;
    }
    public ArPlaneType GetType(ArSession session) {
      ArPlane_getType(session, this, out var outPlaneType);
      return outPlaneType;
    }
    public void GetCenterPose(ArSession session, ArPose outPose) => ArPlane_getCenterPose(session, this, outPose);
    public float GetExtentX(ArSession session) {
      ArPlane_getExtentX(session, this, out var outExtentX);
      return outExtentX;
    }
    public float GetExtentZ(ArSession session) {
      ArPlane_getExtentZ(session, this, out var outExtentZ);
      return outExtentZ;
    }
    public int GetPolygonSize(ArSession session) {
      ArPlane_getPolygonSize(session, this, out var outPolygonSize);
      return outPolygonSize;
    }
    public unsafe void GetPolygon(ArSession session, float* outPolygonXz) => ArPlane_getPolygon(session, this, outPolygonXz);
    public bool IsPoseInExtents(ArSession session, ArPose pose) {
      ArPlane_isPoseInExtents(session, this, pose, out var outPoseInExtents);
      return outPoseInExtents != 0;
    }
    public bool IsPoseInPolygon(ArSession session, ArPose pose) {
      ArPlane_isPoseInPolygon(session, this, pose, out var outPoseInPolygon);
      return outPoseInPolygon != 0;
    }
  }

  public readonly partial struct ArPoint : IEquatable<ArPoint>, IObject<ArPoint>, IReferenceType, IDisposable, ILongLived, ITrackable, IPointerConstructible<ArPoint> {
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
    ArPoint IObject<ArPoint>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.Point;
    ArTrackableType ITrackable.TrackableTypeInternal => ArTrackableType.Point;
    public void Release() => ArTrackable_release(this);
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArPoint obj) => ArTrackable.FromIntPtr(obj._self);
    ArPoint IPointerConstructible<ArPoint>.FromIntPtrInternal(nint ptr) => new(ptr);
    public void GetPose(ArSession session, ArPose outPose) => ArPoint_getPose(session, this, outPose);
    public ArPointOrientationMode GetOrientationMode(ArSession session) {
      ArPoint_getOrientationMode(session, this, out var outOrientationMode);
      return outOrientationMode;
    }
  }

  public readonly partial struct ArDepthPoint : IEquatable<ArDepthPoint>, IObject<ArDepthPoint>, IReferenceType, IDisposable, ILongLived, ITrackable, IPointerConstructible<ArDepthPoint> {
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
    ArDepthPoint IObject<ArDepthPoint>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.DepthPoint;
    ArTrackableType ITrackable.TrackableTypeInternal => ArTrackableType.DepthPoint;
    public void Release() => ArTrackable_release(this);
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArDepthPoint obj) => ArTrackable.FromIntPtr(obj._self);
    ArDepthPoint IPointerConstructible<ArDepthPoint>.FromIntPtrInternal(nint ptr) => new(ptr);
  }

  public readonly partial struct ArInstantPlacementPoint : IEquatable<ArInstantPlacementPoint>, IObject<ArInstantPlacementPoint>, IReferenceType, IDisposable, ILongLived, ITrackable, IPointerConstructible<ArInstantPlacementPoint> {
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
    ArInstantPlacementPoint IObject<ArInstantPlacementPoint>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.InstantPlacementPoint;
    ArTrackableType ITrackable.TrackableTypeInternal => ArTrackableType.InstantPlacementPoint;
    public void Release() => ArTrackable_release(this);
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArInstantPlacementPoint obj) => ArTrackable.FromIntPtr(obj._self);
    ArInstantPlacementPoint IPointerConstructible<ArInstantPlacementPoint>.FromIntPtrInternal(nint ptr) => new(ptr);
    public void GetPose(ArSession session, ArPose outPose) => ArInstantPlacementPoint_getPose(session, this, outPose);
    public ArInstantPlacementPointTrackingMethod GetTrackingMethod(ArSession session) {
      ArInstantPlacementPoint_getTrackingMethod(session, this, out var outTrackingMethod);
      return outTrackingMethod;
    }
  }

  public readonly partial struct ArAugmentedImage : IEquatable<ArAugmentedImage>, IObject<ArAugmentedImage>, IReferenceType, IDisposable, ILongLived, ITrackable, IPointerConstructible<ArAugmentedImage> {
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
    ArAugmentedImage IObject<ArAugmentedImage>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.AugmentedImage;
    ArTrackableType ITrackable.TrackableTypeInternal => ArTrackableType.AugmentedImage;
    public void Release() => ArTrackable_release(this);
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArAugmentedImage obj) => ArTrackable.FromIntPtr(obj._self);
    ArAugmentedImage IPointerConstructible<ArAugmentedImage>.FromIntPtrInternal(nint ptr) => new(ptr);
    public void GetCenterPose(ArSession session, ArPose outPose) => ArAugmentedImage_getCenterPose(session, this, outPose);
    public float GetExtentX(ArSession session) {
      ArAugmentedImage_getExtentX(session, this, out var outExtentX);
      return outExtentX;
    }
    public float GetExtentZ(ArSession session) {
      ArAugmentedImage_getExtentZ(session, this, out var outExtentZ);
      return outExtentZ;
    }
    public int GetIndex(ArSession session) {
      ArAugmentedImage_getIndex(session, this, out var outIndex);
      return outIndex;
    }
    public unsafe sbyte* AcquireName(ArSession session) {
      ArAugmentedImage_acquireName(session, this, out var outAugmentedImageName);
      return outAugmentedImageName;
    }
    public ArAugmentedImageTrackingMethod GetTrackingMethod(ArSession session) {
      ArAugmentedImage_getTrackingMethod(session, this, out var outTrackingMethod);
      return outTrackingMethod;
    }
  }

  public readonly partial struct ArAugmentedFace : IEquatable<ArAugmentedFace>, IObject<ArAugmentedFace>, IReferenceType, IDisposable, ILongLived, ITrackable, IPointerConstructible<ArAugmentedFace> {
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
    ArAugmentedFace IObject<ArAugmentedFace>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.Face;
    ArTrackableType ITrackable.TrackableTypeInternal => ArTrackableType.Face;
    public void Release() => ArTrackable_release(this);
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArAugmentedFace obj) => ArTrackable.FromIntPtr(obj._self);
    ArAugmentedFace IPointerConstructible<ArAugmentedFace>.FromIntPtrInternal(nint ptr) => new(ptr);
    public unsafe void GetMeshVertices(ArSession session, out float* outVertices, out int outNumberOfVertices) => ArAugmentedFace_getMeshVertices(session, this, out outVertices, out outNumberOfVertices);
    public unsafe void GetMeshNormals(ArSession session, out float* outNormals, out int outNumberOfNormals) => ArAugmentedFace_getMeshNormals(session, this, out outNormals, out outNumberOfNormals);
    public unsafe void GetMeshTextureCoordinates(ArSession session, out float* outTextureCoordinates, out int outNumberOfTextureCoordinates) => ArAugmentedFace_getMeshTextureCoordinates(session, this, out outTextureCoordinates, out outNumberOfTextureCoordinates);
    public unsafe void GetMeshTriangleIndices(ArSession session, out ushort* outTriangleIndices, out int outNumberOfTriangles) => ArAugmentedFace_getMeshTriangleIndices(session, this, out outTriangleIndices, out outNumberOfTriangles);
    public void GetRegionPose(ArSession session, ArAugmentedFaceRegionType regionType, ArPose outPose) => ArAugmentedFace_getRegionPose(session, this, regionType, outPose);
    public void GetCenterPose(ArSession session, ArPose outPose) => ArAugmentedFace_getCenterPose(session, this, outPose);
  }

  public readonly partial struct ArStreetscapeGeometry : IEquatable<ArStreetscapeGeometry>, IObject<ArStreetscapeGeometry>, IReferenceType, IDisposable, ILongLived, ITrackable, IPointerConstructible<ArStreetscapeGeometry> {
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
    ArStreetscapeGeometry IObject<ArStreetscapeGeometry>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.StreetscapeGeometry;
    ArTrackableType ITrackable.TrackableTypeInternal => ArTrackableType.StreetscapeGeometry;
    public void Release() => ArTrackable_release(this);
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArStreetscapeGeometry obj) => ArTrackable.FromIntPtr(obj._self);
    ArStreetscapeGeometry IPointerConstructible<ArStreetscapeGeometry>.FromIntPtrInternal(nint ptr) => new(ptr);
    public void GetMeshPose(ArSession session, ArPose outPose) => ArStreetscapeGeometry_getMeshPose(session, this, outPose);
    public ArStreetscapeGeometryType GetType(ArSession session) {
      ArStreetscapeGeometry_getType(session, this, out var outType);
      return outType;
    }
    public ArStreetscapeGeometryQuality GetQuality(ArSession session) {
      ArStreetscapeGeometry_getQuality(session, this, out var outQuality);
      return outQuality;
    }
    public ArMesh AcquireMesh(ArSession session) {
      ArStreetscapeGeometry_acquireMesh(session, this, out var outMesh);
      return outMesh;
    }
  }

  public readonly partial struct ArEarth : IEquatable<ArEarth>, IObject<ArEarth>, IReferenceType, IDisposable, ILongLived, ITrackable, IPointerConstructible<ArEarth> {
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
    ArEarth IObject<ArEarth>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public static readonly ArTrackableType TrackableType = ArTrackableType.Earth;
    ArTrackableType ITrackable.TrackableTypeInternal => ArTrackableType.Earth;
    public void Release() => ArTrackable_release(this);
    void IDisposable.Dispose() => Release();
    public static implicit operator ArTrackable(ArEarth obj) => ArTrackable.FromIntPtr(obj._self);
    ArEarth IPointerConstructible<ArEarth>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArEarthState GetEarthState(ArSession session) {
      ArEarth_getEarthState(session, this, out var outState);
      return outState;
    }
    public void GetCameraGeospatialPose(ArSession session, ArGeospatialPose outCameraGeospatialPose) => ArEarth_getCameraGeospatialPose(session, this, outCameraGeospatialPose);
    public ArStatus GetGeospatialPose(ArSession session, ArPose pose, ArGeospatialPose outGeospatialPose) => ArEarth_getGeospatialPose(session, this, pose, outGeospatialPose);
    public unsafe ArStatus GetPose(ArSession session, double latitude, double longitude, double altitude, float* eusQuaternion4, ArPose outPose) => ArEarth_getPose(session, this, latitude, longitude, altitude, eusQuaternion4, outPose);
    public unsafe ArStatus AcquireNewAnchor(ArSession session, double latitude, double longitude, double altitude, float* eusQuaternion4, out ArAnchor outAnchor) => ArEarth_acquireNewAnchor(session, this, latitude, longitude, altitude, eusQuaternion4, out outAnchor);
    [Obsolete("Use ArEarth_resolveAnchorOnTerrainAsync instead.")]
    public unsafe ArStatus ResolveAndAcquireNewAnchorOnTerrain(ArSession session, double latitude, double longitude, double altitudeAboveTerrain, float* eusQuaternion4, out ArAnchor outAnchor) => ArEarth_resolveAndAcquireNewAnchorOnTerrain(session, this, latitude, longitude, altitudeAboveTerrain, eusQuaternion4, out outAnchor);
    public unsafe ArStatus ResolveAnchorOnTerrainAsync(ArSession session, double latitude, double longitude, double altitudeAboveTerrain, in float eusQuaternion4, void* context, ArResolveAnchorOnTerrainCallback callback, out ArResolveAnchorOnTerrainFuture outFuture) => ArEarth_resolveAnchorOnTerrainAsync(session, this, latitude, longitude, altitudeAboveTerrain, in eusQuaternion4, context, callback, out outFuture);
    public unsafe ArStatus ResolveAnchorOnRooftopAsync(ArSession session, double latitude, double longitude, double altitudeAboveRooftop, float* eusQuaternion4, void* context, ArResolveAnchorOnRooftopCallback callback, out ArResolveAnchorOnRooftopFuture outFuture) => ArEarth_resolveAnchorOnRooftopAsync(session, this, latitude, longitude, altitudeAboveRooftop, eusQuaternion4, context, callback, out outFuture);
  }

  public readonly partial struct ArGeospatialPose : IEquatable<ArGeospatialPose>, IObject<ArGeospatialPose>, IValueType, IDisposable, IPointerConstructible<ArGeospatialPose> {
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
    ArGeospatialPose IObject<ArGeospatialPose>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArGeospatialPose IPointerConstructible<ArGeospatialPose>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArGeospatialPose(ArSession session) => ArGeospatialPose_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArGeospatialPose_destroy(this);
    public void GetLatitudeLongitude(ArSession session, out double outLatitudeDegrees, out double outLongitudeDegrees) => ArGeospatialPose_getLatitudeLongitude(session, this, out outLatitudeDegrees, out outLongitudeDegrees);
    public double GetHorizontalAccuracy(ArSession session) {
      ArGeospatialPose_getHorizontalAccuracy(session, this, out var outHorizontalAccuracyMeters);
      return outHorizontalAccuracyMeters;
    }
    public double GetAltitude(ArSession session) {
      ArGeospatialPose_getAltitude(session, this, out var outAltitudeMeters);
      return outAltitudeMeters;
    }
    public double GetVerticalAccuracy(ArSession session) {
      ArGeospatialPose_getVerticalAccuracy(session, this, out var outVerticalAccuracyMeters);
      return outVerticalAccuracyMeters;
    }
    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getEastUpSouthQuaternion instead.")]
    public double GetHeading(ArSession session) {
      ArGeospatialPose_getHeading(session, this, out var outHeadingDegrees);
      return outHeadingDegrees;
    }
    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getOrientationYawAccuracy instead.")]
    public double GetHeadingAccuracy(ArSession session) {
      ArGeospatialPose_getHeadingAccuracy(session, this, out var outHeadingAccuracyDegrees);
      return outHeadingAccuracyDegrees;
    }
    public unsafe void GetEastUpSouthQuaternion(ArSession session, float* outQuaternion4) => ArGeospatialPose_getEastUpSouthQuaternion(session, this, outQuaternion4);
    public double GetOrientationYawAccuracy(ArSession session) {
      ArGeospatialPose_getOrientationYawAccuracy(session, this, out var outOrientationYawAccuracyDegrees);
      return outOrientationYawAccuracyDegrees;
    }
  }

  public readonly partial struct ArAugmentedImageDatabase : IEquatable<ArAugmentedImageDatabase>, IObject<ArAugmentedImageDatabase>, IValueType, IDisposable, IPointerConstructible<ArAugmentedImageDatabase> {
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
    ArAugmentedImageDatabase IObject<ArAugmentedImageDatabase>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArAugmentedImageDatabase IPointerConstructible<ArAugmentedImageDatabase>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArAugmentedImageDatabase(ArSession session) => ArAugmentedImageDatabase_create(session, out this);
    public static unsafe ArStatus Deserialize(ArSession session, byte* databaseRawBytes, long databaseRawBytesSize, out ArAugmentedImageDatabase outAugmentedImageDatabase) => ArAugmentedImageDatabase_deserialize(session, databaseRawBytes, databaseRawBytesSize, out outAugmentedImageDatabase);
    public unsafe void Serialize(ArSession session, out byte* outImageDatabaseRawBytes, out long outImageDatabaseRawBytesSize) => ArAugmentedImageDatabase_serialize(session, this, out outImageDatabaseRawBytes, out outImageDatabaseRawBytesSize);
    public unsafe ArStatus AddImage(ArSession session, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, out int outIndex) => ArAugmentedImageDatabase_addImage(session, this, imageName, imageGrayscalePixels, imageWidthInPixels, imageHeightInPixels, imageStrideInPixels, out outIndex);
    public unsafe ArStatus AddImageWithPhysicalSize(ArSession session, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, float imageWidthInMeters, out int outIndex) => ArAugmentedImageDatabase_addImageWithPhysicalSize(session, this, imageName, imageGrayscalePixels, imageWidthInPixels, imageHeightInPixels, imageStrideInPixels, imageWidthInMeters, out outIndex);
    public int GetNumImages(ArSession session) {
      ArAugmentedImageDatabase_getNumImages(session, this, out var outNumberOfImages);
      return outNumberOfImages;
    }
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArAugmentedImageDatabase_destroy(this);
  }

  public readonly partial struct ArAnchor : IEquatable<ArAnchor>, IObject<ArAnchor>, IReferenceType, IDisposable, ILongLived, IPointerConstructible<ArAnchor> {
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
    ArAnchor IObject<ArAnchor>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArAnchor IPointerConstructible<ArAnchor>.FromIntPtrInternal(nint ptr) => new(ptr);
    public void GetPose(ArSession session, ArPose outPose) => ArAnchor_getPose(session, this, outPose);
    public ArTrackingState GetTrackingState(ArSession session) {
      ArAnchor_getTrackingState(session, this, out var outTrackingState);
      return outTrackingState;
    }
    public void Detach(ArSession session) => ArAnchor_detach(session, this);
    void IDisposable.Dispose() => Release();
    public void Release() => ArAnchor_release(this);
    [Obsolete("For anchors hosted using ArSession_hostCloudAnchorAsync, the cloud anchor ID can be obtained from the callback or future object. This function will always return the empty string except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public unsafe sbyte* AcquireCloudAnchorId(ArSession session) {
      ArAnchor_acquireCloudAnchorId(session, this, out var outCloudAnchorId);
      return outCloudAnchorId;
    }
    [Obsolete("For anchors hosted or resolved using async cloud anchor APIs, the state can be obtained from the callback or future object. This function will always return AR_CLOUD_ANCHOR_STATE_NONE except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public ArCloudAnchorState GetCloudAnchorState(ArSession session) {
      ArAnchor_getCloudAnchorState(session, this, out var outState);
      return outState;
    }
    [Obsolete("For anchors resolved using async terrain anchor APIs, the state can be obtained from the callback or future object.")]
    public ArTerrainAnchorState GetTerrainAnchorState(ArSession session) {
      ArAnchor_getTerrainAnchorState(session, this, out var outState);
      return outState;
    }
  }

  public readonly partial struct ArAnchorList : IEquatable<ArAnchorList>, IObject<ArAnchorList>, IValueType, IDisposable, IPointerConstructible<ArAnchorList> {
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
    ArAnchorList IObject<ArAnchorList>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArAnchorList IPointerConstructible<ArAnchorList>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArAnchorList(ArSession session) => ArAnchorList_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArAnchorList_destroy(this);
    public int GetSize(ArSession session) {
      ArAnchorList_getSize(session, this, out var outSize);
      return outSize;
    }
    public ArAnchor AcquireItem(ArSession session, int index) {
      ArAnchorList_acquireItem(session, this, index, out var outAnchor);
      return outAnchor;
    }
  }

  public readonly partial struct ArMesh : IEquatable<ArMesh>, IObject<ArMesh>, IReferenceType, IDisposable, ITransientLargeData, IPointerConstructible<ArMesh> {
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
    ArMesh IObject<ArMesh>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArMesh IPointerConstructible<ArMesh>.FromIntPtrInternal(nint ptr) => new(ptr);
    void IDisposable.Dispose() => Release();
    public void Release() => ArMesh_release(this);
    public int GetVertexListSize(ArSession session) {
      ArMesh_getVertexListSize(session, this, out var outNumVertices);
      return outNumVertices;
    }
    public unsafe float* GetVertexList(ArSession session) {
      ArMesh_getVertexList(session, this, out var outVertexPositionsXyz);
      return outVertexPositionsXyz;
    }
    public int GetIndexListSize(ArSession session) {
      ArMesh_getIndexListSize(session, this, out var outNumIndices);
      return outNumIndices;
    }
    public unsafe uint* GetIndexList(ArSession session) {
      ArMesh_getIndexList(session, this, out var outIndices);
      return outIndices;
    }
  }

  public readonly partial struct ArHitResult : IEquatable<ArHitResult>, IObject<ArHitResult>, IValueType, IDisposable, IPointerConstructible<ArHitResult> {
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
    ArHitResult IObject<ArHitResult>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArHitResult IPointerConstructible<ArHitResult>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArHitResult(ArSession session) => ArHitResult_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArHitResult_destroy(this);
    public float GetDistance(ArSession session) {
      ArHitResult_getDistance(session, this, out var outDistance);
      return outDistance;
    }
    public void GetHitPose(ArSession session, ArPose outPose) => ArHitResult_getHitPose(session, this, outPose);
    public ArTrackable AcquireTrackable(ArSession session) {
      ArHitResult_acquireTrackable(session, this, out var outTrackable);
      return outTrackable;
    }
    public ArStatus AcquireNewAnchor(ArSession session, out ArAnchor outAnchor) => ArHitResult_acquireNewAnchor(session, this, out outAnchor);
  }

  public readonly partial struct ArHitResultList : IEquatable<ArHitResultList>, IObject<ArHitResultList>, IValueType, IDisposable, IPointerConstructible<ArHitResultList> {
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
    ArHitResultList IObject<ArHitResultList>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArHitResultList IPointerConstructible<ArHitResultList>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArHitResultList(ArSession session) => ArHitResultList_create(session, out this);
    void IValueType.Destroy() => Dispose();
    public void Dispose() => ArHitResultList_destroy(this);
    public int GetSize(ArSession session) {
      ArHitResultList_getSize(session, this, out var outSize);
      return outSize;
    }
    public void GetItem(ArSession session, int index, ArHitResult outHitResult) => ArHitResultList_getItem(session, this, index, outHitResult);
  }

  public readonly partial struct ArFuture : IEquatable<ArFuture>, IObject<ArFuture>, IReferenceType, IDisposable, ILongLived, IPointerConstructible<ArFuture> {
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
    ArFuture IObject<ArFuture>.InstanceFromIntPtr(nint ptr) => new(ptr);
    ArFuture IPointerConstructible<ArFuture>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArFutureState GetState(ArSession session) {
      ArFuture_getState(session, this, out var outState);
      return outState;
    }
    public bool Cancel(ArSession session) {
      ArFuture_cancel(session, this, out var outWasCancelled);
      return outWasCancelled != 0;
    }
    void IDisposable.Dispose() => Release();
    public void Release() => ArFuture_release(this);
    public static explicit operator ArHostCloudAnchorFuture(ArFuture future) => ArHostCloudAnchorFuture.FromIntPtr(future._self);
    public static explicit operator ArResolveCloudAnchorFuture(ArFuture future) => ArResolveCloudAnchorFuture.FromIntPtr(future._self);
    public static explicit operator ArResolveAnchorOnTerrainFuture(ArFuture future) => ArResolveAnchorOnTerrainFuture.FromIntPtr(future._self);
    public static explicit operator ArResolveAnchorOnRooftopFuture(ArFuture future) => ArResolveAnchorOnRooftopFuture.FromIntPtr(future._self);
    public static explicit operator ArVpsAvailabilityFuture(ArFuture future) => ArVpsAvailabilityFuture.FromIntPtr(future._self);
  }

  public readonly partial struct ArHostCloudAnchorFuture : IEquatable<ArHostCloudAnchorFuture>, IObject<ArHostCloudAnchorFuture>, IReferenceType, IDisposable, ILongLived, IFuture, IPointerConstructible<ArHostCloudAnchorFuture> {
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
    ArHostCloudAnchorFuture IObject<ArHostCloudAnchorFuture>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public ArFutureState GetState(ArSession session) => ((ArFuture)this).GetState(session);
    public bool Cancel(ArSession session) => ((ArFuture)this).Cancel(session);
    void IReferenceType.Release() => Dispose();
    public void Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArHostCloudAnchorFuture future) => ArFuture.FromIntPtr(future._self);
    ArHostCloudAnchorFuture IPointerConstructible<ArHostCloudAnchorFuture>.FromIntPtrInternal(nint ptr) => new(ptr);
    public unsafe sbyte* AcquireResultCloudAnchorId(ArSession session) {
      ArHostCloudAnchorFuture_acquireResultCloudAnchorId(session, this, out var outCloudAnchorId);
      return outCloudAnchorId;
    }
    public ArCloudAnchorState GetResultCloudAnchorState(ArSession session) {
      ArHostCloudAnchorFuture_getResultCloudAnchorState(session, this, out var outCloudAnchorState);
      return outCloudAnchorState;
    }
  }

  public readonly partial struct ArResolveCloudAnchorFuture : IEquatable<ArResolveCloudAnchorFuture>, IObject<ArResolveCloudAnchorFuture>, IReferenceType, IDisposable, ILongLived, IFuture, IPointerConstructible<ArResolveCloudAnchorFuture> {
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
    ArResolveCloudAnchorFuture IObject<ArResolveCloudAnchorFuture>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public ArFutureState GetState(ArSession session) => ((ArFuture)this).GetState(session);
    public bool Cancel(ArSession session) => ((ArFuture)this).Cancel(session);
    void IReferenceType.Release() => Dispose();
    public void Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArResolveCloudAnchorFuture future) => ArFuture.FromIntPtr(future._self);
    ArResolveCloudAnchorFuture IPointerConstructible<ArResolveCloudAnchorFuture>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArAnchor AcquireResultAnchor(ArSession session) {
      ArResolveCloudAnchorFuture_acquireResultAnchor(session, this, out var outAnchor);
      return outAnchor;
    }
    public ArCloudAnchorState GetResultCloudAnchorState(ArSession session) {
      ArResolveCloudAnchorFuture_getResultCloudAnchorState(session, this, out var outCloudAnchorState);
      return outCloudAnchorState;
    }
  }

  public readonly partial struct ArResolveAnchorOnTerrainFuture : IEquatable<ArResolveAnchorOnTerrainFuture>, IObject<ArResolveAnchorOnTerrainFuture>, IReferenceType, IDisposable, ILongLived, IFuture, IPointerConstructible<ArResolveAnchorOnTerrainFuture> {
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
    ArResolveAnchorOnTerrainFuture IObject<ArResolveAnchorOnTerrainFuture>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public ArFutureState GetState(ArSession session) => ((ArFuture)this).GetState(session);
    public bool Cancel(ArSession session) => ((ArFuture)this).Cancel(session);
    void IReferenceType.Release() => Dispose();
    public void Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArResolveAnchorOnTerrainFuture future) => ArFuture.FromIntPtr(future._self);
    ArResolveAnchorOnTerrainFuture IPointerConstructible<ArResolveAnchorOnTerrainFuture>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArAnchor AcquireResultAnchor(ArSession session) {
      ArResolveAnchorOnTerrainFuture_acquireResultAnchor(session, this, out var outAnchor);
      return outAnchor;
    }
    public ArTerrainAnchorState GetResultTerrainAnchorState(ArSession session) {
      ArResolveAnchorOnTerrainFuture_getResultTerrainAnchorState(session, this, out var outTerrainAnchorState);
      return outTerrainAnchorState;
    }
  }

  public readonly partial struct ArResolveAnchorOnRooftopFuture : IEquatable<ArResolveAnchorOnRooftopFuture>, IObject<ArResolveAnchorOnRooftopFuture>, IReferenceType, IDisposable, ILongLived, IFuture, IPointerConstructible<ArResolveAnchorOnRooftopFuture> {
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
    ArResolveAnchorOnRooftopFuture IObject<ArResolveAnchorOnRooftopFuture>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public ArFutureState GetState(ArSession session) => ((ArFuture)this).GetState(session);
    public bool Cancel(ArSession session) => ((ArFuture)this).Cancel(session);
    void IReferenceType.Release() => Dispose();
    public void Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArResolveAnchorOnRooftopFuture future) => ArFuture.FromIntPtr(future._self);
    ArResolveAnchorOnRooftopFuture IPointerConstructible<ArResolveAnchorOnRooftopFuture>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArAnchor AcquireResultAnchor(ArSession session) {
      ArResolveAnchorOnRooftopFuture_acquireResultAnchor(session, this, out var outAnchor);
      return outAnchor;
    }
    public ArRooftopAnchorState GetResultRooftopAnchorState(ArSession session) {
      ArResolveAnchorOnRooftopFuture_getResultRooftopAnchorState(session, this, out var outRooftopAnchorState);
      return outRooftopAnchorState;
    }
  }

  public readonly partial struct ArVpsAvailabilityFuture : IEquatable<ArVpsAvailabilityFuture>, IObject<ArVpsAvailabilityFuture>, IReferenceType, IDisposable, ILongLived, IFuture, IPointerConstructible<ArVpsAvailabilityFuture> {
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
    ArVpsAvailabilityFuture IObject<ArVpsAvailabilityFuture>.InstanceFromIntPtr(nint ptr) => new(ptr);
    public ArFutureState GetState(ArSession session) => ((ArFuture)this).GetState(session);
    public bool Cancel(ArSession session) => ((ArFuture)this).Cancel(session);
    void IReferenceType.Release() => Dispose();
    public void Dispose() => ArFuture_release(this);
    public static implicit operator ArFuture(ArVpsAvailabilityFuture future) => ArFuture.FromIntPtr(future._self);
    ArVpsAvailabilityFuture IPointerConstructible<ArVpsAvailabilityFuture>.FromIntPtrInternal(nint ptr) => new(ptr);
    public ArVpsAvailability GetResult(ArSession session) {
      ArVpsAvailabilityFuture_getResult(session, this, out var outResultAvailability);
      return outResultAvailability;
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
    public static unsafe void CheckAvailability(void* env, void* context, out ArAvailability outAvailability) => ArCoreApk_checkAvailability(env, context, out outAvailability);
    public static unsafe void CheckAvailabilityAsync(void* env, void* applicationContext, void* callbackContext, ArAvailabilityCallback callback) => ArCoreApk_checkAvailabilityAsync(env, applicationContext, callbackContext, callback);
    public static unsafe ArStatus RequestInstall(void* env, void* applicationActivity, int userRequestedInstall, out ArInstallStatus outInstallStatus) => ArCoreApk_requestInstall(env, applicationActivity, userRequestedInstall, out outInstallStatus);
    public static unsafe ArStatus RequestInstallCustom(void* env, void* applicationActivity, int userRequestedInstall, ArInstallBehavior installBehavior, ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus) => ArCoreApk_requestInstallCustom(env, applicationActivity, userRequestedInstall, installBehavior, messageType, out outInstallStatus);
  }

  public static partial class ArString {
    public static unsafe void Release(sbyte* str) => ArString_release(str);
  }

  public static partial class ArByteArray {
    public static unsafe void Release(byte* byteArray) => ArByteArray_release(byteArray);
  }
}
