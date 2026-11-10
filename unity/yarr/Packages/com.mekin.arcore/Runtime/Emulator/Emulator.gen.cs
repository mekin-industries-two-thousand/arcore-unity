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

namespace Mekin.ArCore {
  public partial class Emulator {
    public static Emulator Instance { get; set; } = new();

    public virtual unsafe void ArCoreApk_checkAvailability(void* env, void* context, out ArAvailability outAvailability) {
      outAvailability = default;
    }

    public virtual unsafe void ArCoreApk_checkAvailabilityAsync(void* env, void* applicationContext, void* callbackContext, ArAvailabilityCallback callback) { }

    public virtual unsafe ArStatus ArCoreApk_requestInstall(void* env, void* applicationActivity, int userRequestedInstall, out ArInstallStatus outInstallStatus) {
      outInstallStatus = default;
      return default;
    }

    public virtual unsafe ArStatus ArCoreApk_requestInstallCustom(void* env, void* applicationActivity, int userRequestedInstall, ArInstallBehavior installBehavior, ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus) {
      outInstallStatus = default;
      return default;
    }

    public virtual unsafe ArStatus ArSession_create(void* env, void* context, out ArSession outSessionPointer) {
      outSessionPointer = default;
      return default;
    }

    public virtual unsafe ArStatus ArSession_createWithFeatures(void* env, void* context, ArSessionFeature* features, out ArSession outSessionPointer) {
      outSessionPointer = default;
      return default;
    }

    public virtual void ArSession_destroy(ArSession session) { }

    [Obsolete("Deprecated in release 1.2.0. Please see function documentation")]
    public virtual ArStatus ArSession_checkSupported(ArSession session, ArConfig config) {
      return default;
    }

    public virtual ArStatus ArSession_configure(ArSession session, ArConfig config) {
      return default;
    }

    public virtual void ArSession_getConfig(ArSession session, ArConfig outConfig) { }

    public virtual ArStatus ArSession_resume(ArSession session) {
      return default;
    }

    public virtual ArStatus ArSession_pause(ArSession session) {
      return default;
    }

    public virtual unsafe void ArSession_setCameraTextureNames(ArSession session, int numberOfTextures, uint* textureIds) { }

    public virtual void ArSession_setCameraTextureName(ArSession session, uint textureId) { }

    public virtual void ArSession_setDisplayGeometry(ArSession session, ASurfaceRotation rotation /* changed from int */, int width, int height) { }

    public virtual ArStatus ArSession_update(ArSession session, ArFrame outFrame) {
      return default;
    }

    public virtual ArStatus ArSession_acquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) {
      outAnchor = default;
      return default;
    }

    public virtual void ArSession_getAllAnchors(ArSession session, ArAnchorList outAnchorList) { }

    public virtual void ArSession_getAllTrackables(ArSession session, ArTrackableType filterType, ArTrackableList outTrackableList) { }

    public virtual ArStatus ArSession_estimateFeatureMapQualityForHosting(ArSession session, ArPose pose, out ArFeatureMapQuality outFeatureMapQuality) {
      outFeatureMapQuality = default;
      return default;
    }

    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public virtual ArStatus ArSession_hostAndAcquireNewCloudAnchor(ArSession session, ArAnchor anchor, out ArAnchor outCloudAnchor) {
      outCloudAnchor = default;
      return default;
    }

    [Obsolete("Use @c ::ArSession_resolveCloudAnchorAsync instead.")]
    public virtual unsafe ArStatus ArSession_resolveAndAcquireNewCloudAnchor(ArSession session, sbyte* cloudAnchorId, out ArAnchor outCloudAnchor) {
      outCloudAnchor = default;
      return default;
    }

    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public virtual ArStatus ArSession_hostAndAcquireNewCloudAnchorWithTtl(ArSession session, ArAnchor anchor, int ttlDays, out ArAnchor outCloudAnchor) {
      outCloudAnchor = default;
      return default;
    }

    public virtual unsafe ArStatus ArSession_hostCloudAnchorAsync(ArSession session, ArAnchor anchor, int ttlDays, void* context, ArHostCloudAnchorCallback callback, out ArHostCloudAnchorFuture outFuture) {
      outFuture = default;
      return default;
    }

    public virtual unsafe ArStatus ArSession_resolveCloudAnchorAsync(ArSession session, sbyte* cloudAnchorId, void* context, ArResolveCloudAnchorCallback callback, out ArResolveCloudAnchorFuture outFuture) {
      outFuture = default;
      return default;
    }

    [Obsolete("Deprecated in release 1.11.0. Please see function documentation.")]
    public virtual void ArSession_getSupportedCameraConfigs(ArSession session, ArCameraConfigList list) { }

    public virtual ArStatus ArSession_setCameraConfig(ArSession session, ArCameraConfig cameraConfig) {
      return default;
    }

    public virtual void ArSession_getCameraConfig(ArSession session, ArCameraConfig outCameraConfig) { }

    public virtual void ArSession_getSupportedCameraConfigsWithFilter(ArSession session, ArCameraConfigFilter filter, ArCameraConfigList list) { }

    public virtual void ArSession_acquireEarth(ArSession session, out ArEarth outEarth) {
      outEarth = default;
    }

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public virtual unsafe ArStatus ArSession_setPlaybackDataset(ArSession session, sbyte* mp4DatasetFilePath) {
      return default;
    }

    public virtual unsafe ArStatus ArSession_setPlaybackDatasetUri(ArSession session, sbyte* mp4DatasetUri) {
      return default;
    }

    public virtual void ArSession_getPlaybackStatus(ArSession session, out ArPlaybackStatus outPlaybackStatus) {
      outPlaybackStatus = default;
    }

    public virtual ArStatus ArSession_startRecording(ArSession session, ArRecordingConfig recordingConfig) {
      return default;
    }

    public virtual ArStatus ArSession_stopRecording(ArSession session) {
      return default;
    }

    public virtual void ArSession_getRecordingStatus(ArSession session, out ArRecordingStatus outRecordingStatus) {
      outRecordingStatus = default;
    }

    public virtual void ArSession_isDepthModeSupported(ArSession session, ArDepthMode depthMode, out int outIsSupported) {
      outIsSupported = default;
    }

    public virtual void ArSession_isImageStabilizationModeSupported(ArSession session, ArImageStabilizationMode imageStabilizationMode, out int outIsSupported) {
      outIsSupported = default;
    }

    public virtual void ArSession_isSemanticModeSupported(ArSession session, ArSemanticMode semanticMode, out int outIsSupported) {
      outIsSupported = default;
    }

    public virtual void ArSession_isGeospatialModeSupported(ArSession session, ArGeospatialMode geospatialMode, out int outIsSupported) {
      outIsSupported = default;
    }

    public virtual unsafe ArStatus ArSession_checkVpsAvailabilityAsync(ArSession session, double latitudeDegrees, double longitudeDegrees, void* context, ArVpsAvailabilityCallback callback, out ArVpsAvailabilityFuture outFuture) {
      outFuture = default;
      return default;
    }

    public virtual void ArFuture_getState(ArSession session, ArFuture future, out ArFutureState outState) {
      outState = default;
    }

    public virtual void ArFuture_cancel(ArSession session, ArFuture future, out int outWasCancelled) {
      outWasCancelled = default;
    }

    public virtual void ArFuture_release(ArFuture future) { }

    public virtual void ArConfig_create(ArSession session, out ArConfig outConfig) {
      outConfig = default;
    }

    public virtual void ArConfig_destroy(ArConfig config) { }

    public virtual void ArConfig_getLightEstimationMode(ArSession session, ArConfig config, out ArLightEstimationMode lightEstimationMode) {
      lightEstimationMode = default;
    }

    public virtual void ArConfig_setLightEstimationMode(ArSession session, ArConfig config, ArLightEstimationMode lightEstimationMode) { }

    public virtual void ArConfig_getPlaneFindingMode(ArSession session, ArConfig config, out ArPlaneFindingMode planeFindingMode) {
      planeFindingMode = default;
    }

    public virtual void ArConfig_setPlaneFindingMode(ArSession session, ArConfig config, ArPlaneFindingMode planeFindingMode) { }

    public virtual void ArConfig_getUpdateMode(ArSession session, ArConfig config, out ArUpdateMode updateMode) {
      updateMode = default;
    }

    public virtual void ArConfig_setUpdateMode(ArSession session, ArConfig config, ArUpdateMode updateMode) { }

    public virtual void ArConfig_getCloudAnchorMode(ArSession session, ArConfig config, out ArCloudAnchorMode outCloudAnchorMode) {
      outCloudAnchorMode = default;
    }

    public virtual void ArConfig_setCloudAnchorMode(ArSession session, ArConfig config, ArCloudAnchorMode cloudAnchorMode) { }

    public virtual void ArConfig_setAugmentedImageDatabase(ArSession session, ArConfig config, ArAugmentedImageDatabase augmentedImageDatabase) { }

    public virtual void ArConfig_getAugmentedImageDatabase(ArSession session, ArConfig config, ArAugmentedImageDatabase outAugmentedImageDatabase) { }

    public virtual void ArConfig_getTextureUpdateMode(ArSession session, ArConfig config, out ArTextureUpdateMode outTextureUpdateMode) {
      outTextureUpdateMode = default;
    }

    public virtual void ArConfig_setTextureUpdateMode(ArSession session, ArConfig config, ArTextureUpdateMode textureUpdateMode) { }

    public virtual void ArConfig_getAugmentedFaceMode(ArSession session, ArConfig config, out ArAugmentedFaceMode augmentedFaceMode) {
      augmentedFaceMode = default;
    }

    public virtual void ArConfig_setAugmentedFaceMode(ArSession session, ArConfig config, ArAugmentedFaceMode augmentedFaceMode) { }

    public virtual void ArConfig_setFocusMode(ArSession session, ArConfig config, ArFocusMode focusMode) { }

    public virtual void ArConfig_getFocusMode(ArSession session, ArConfig config, out ArFocusMode focusMode) {
      focusMode = default;
    }

    public virtual void ArConfig_getFlashMode(ArSession session, ArConfig config, out ArFlashMode outFlashMode) {
      outFlashMode = default;
    }

    public virtual void ArConfig_setFlashMode(ArSession session, ArConfig config, ArFlashMode flashMode) { }

    public virtual void ArConfig_getImageStabilizationMode(ArSession session, ArConfig config, out ArImageStabilizationMode outImageStabilizationMode) {
      outImageStabilizationMode = default;
    }

    public virtual void ArConfig_setImageStabilizationMode(ArSession session, ArConfig config, ArImageStabilizationMode imageStabilizationMode) { }

    public virtual void ArConfig_setGeospatialMode(ArSession session, ArConfig config, ArGeospatialMode geospatialMode) { }

    public virtual void ArConfig_getGeospatialMode(ArSession session, ArConfig config, out ArGeospatialMode outGeospatialMode) {
      outGeospatialMode = default;
    }

    public virtual void ArConfig_setStreetscapeGeometryMode(ArSession session, ArConfig config, ArStreetscapeGeometryMode streetscapeGeometryMode) { }

    public virtual void ArConfig_getStreetscapeGeometryMode(ArSession session, ArConfig config, out ArStreetscapeGeometryMode outStreetscapeGeometryMode) {
      outStreetscapeGeometryMode = default;
    }

    public virtual void ArConfig_getDepthMode(ArSession session, ArConfig config, out ArDepthMode outDepthMode) {
      outDepthMode = default;
    }

    public virtual void ArConfig_getSemanticMode(ArSession session, ArConfig config, out ArSemanticMode outSemanticMode) {
      outSemanticMode = default;
    }

    public virtual void ArConfig_setDepthMode(ArSession session, ArConfig config, ArDepthMode mode) { }

    public virtual void ArConfig_setSemanticMode(ArSession session, ArConfig config, ArSemanticMode semanticMode) { }

    public virtual void ArConfig_setInstantPlacementMode(ArSession session, ArConfig config, ArInstantPlacementMode instantPlacementMode) { }

    public virtual void ArConfig_getInstantPlacementMode(ArSession session, ArConfig config, out ArInstantPlacementMode instantPlacementMode) {
      instantPlacementMode = default;
    }

    public virtual void ArCameraConfigList_create(ArSession session, out ArCameraConfigList outList) {
      outList = default;
    }

    public virtual void ArCameraConfigList_destroy(ArCameraConfigList list) { }

    public virtual void ArCameraConfigList_getSize(ArSession session, ArCameraConfigList list, out int outSize) {
      outSize = default;
    }

    public virtual void ArCameraConfigList_getItem(ArSession session, ArCameraConfigList list, int index, ArCameraConfig outCameraConfig) { }

    public virtual void ArCameraConfig_create(ArSession session, out ArCameraConfig outCameraConfig) {
      outCameraConfig = default;
    }

    public virtual void ArCameraConfig_destroy(ArCameraConfig cameraConfig) { }

    public virtual void ArCameraConfig_getImageDimensions(ArSession session, ArCameraConfig cameraConfig, out int outWidth, out int outHeight) {
      outWidth = default;
      outHeight = default;
    }

    public virtual void ArCameraConfig_getTextureDimensions(ArSession session, ArCameraConfig cameraConfig, out int outWidth, out int outHeight) {
      outWidth = default;
      outHeight = default;
    }

    public virtual void ArCameraConfig_getFpsRange(ArSession session, ArCameraConfig cameraConfig, out int outMinFps, out int outMaxFps) {
      outMinFps = default;
      outMaxFps = default;
    }

    public virtual void ArCameraConfig_getDepthSensorUsage(ArSession session, ArCameraConfig cameraConfig, out ArCameraConfigDepthSensorUsage outDepthSensorUsage /* changed from uint */) {
      outDepthSensorUsage = default;
    }

    public virtual unsafe void ArCameraConfig_getCameraId(ArSession session, ArCameraConfig cameraConfig, out sbyte* outCameraId) {
      outCameraId = default;
    }

    public virtual void ArCameraConfig_getFacingDirection(ArSession session, ArCameraConfig cameraConfig, out ArCameraConfigFacingDirection outFacing) {
      outFacing = default;
    }

    public virtual void ArCameraConfig_getStereoCameraUsage(ArSession session, ArCameraConfig cameraConfig, out ArCameraConfigStereoCameraUsage outStereoCameraUsage) {
      outStereoCameraUsage = default;
    }

    public virtual void ArCameraConfigFilter_create(ArSession session, out ArCameraConfigFilter outFilter) {
      outFilter = default;
    }

    public virtual void ArCameraConfigFilter_destroy(ArCameraConfigFilter filter) { }

    public virtual void ArCameraConfigFilter_setTargetFps(ArSession session, ArCameraConfigFilter filter, ArCameraConfigTargetFps fpsFilters /* changed from uint */) { }

    public virtual void ArCameraConfigFilter_getTargetFps(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigTargetFps outFpsFilters /* changed from uint */) {
      outFpsFilters = default;
    }

    public virtual void ArCameraConfigFilter_setDepthSensorUsage(ArSession session, ArCameraConfigFilter filter, ArCameraConfigDepthSensorUsage depthSensorUsageFilters /* changed from uint */) { }

    public virtual void ArCameraConfigFilter_getDepthSensorUsage(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigDepthSensorUsage outDepthSensorUsage /* changed from uint */) {
      outDepthSensorUsage = default;
    }

    public virtual void ArCameraConfigFilter_setStereoCameraUsage(ArSession session, ArCameraConfigFilter filter, ArCameraConfigStereoCameraUsage stereoCameraUsageFilters /* changed from uint */) { }

    public virtual void ArCameraConfigFilter_getStereoCameraUsage(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigStereoCameraUsage outStereoCameraUsage /* changed from uint */) {
      outStereoCameraUsage = default;
    }

    public virtual void ArCameraConfigFilter_setFacingDirection(ArSession session, ArCameraConfigFilter filter, ArCameraConfigFacingDirection facingDirectionFilter) { }

    public virtual void ArCameraConfigFilter_getFacingDirection(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigFacingDirection outFacingDirectionFilter) {
      outFacingDirectionFilter = default;
    }

    public virtual void ArRecordingConfig_create(ArSession session, out ArRecordingConfig outConfig) {
      outConfig = default;
    }

    public virtual void ArRecordingConfig_destroy(ArRecordingConfig config) { }

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public virtual unsafe void ArRecordingConfig_getMp4DatasetFilePath(ArSession session, ArRecordingConfig config, out sbyte* outMp4DatasetFilePath) {
      outMp4DatasetFilePath = default;
    }

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public virtual unsafe void ArRecordingConfig_setMp4DatasetFilePath(ArSession session, ArRecordingConfig config, sbyte* mp4DatasetFilePath) { }

    public virtual unsafe void ArRecordingConfig_getMp4DatasetUri(ArSession session, ArRecordingConfig config, out sbyte* outMp4DatasetUri) {
      outMp4DatasetUri = default;
    }

    public virtual unsafe void ArRecordingConfig_setMp4DatasetUri(ArSession session, ArRecordingConfig config, sbyte* mp4DatasetUri) { }

    public virtual void ArRecordingConfig_getAutoStopOnPause(ArSession session, ArRecordingConfig config, out int outConfigEnabled) {
      outConfigEnabled = default;
    }

    public virtual void ArRecordingConfig_setAutoStopOnPause(ArSession session, ArRecordingConfig config, int configEnabled) { }

    public virtual void ArRecordingConfig_getRecordingRotation(ArSession session, ArRecordingConfig config, out int outRecordingRotation) {
      outRecordingRotation = default;
    }

    public virtual void ArRecordingConfig_setRecordingRotation(ArSession session, ArRecordingConfig config, int recordingRotation) { }

    public virtual void ArRecordingConfig_addTrack(ArSession session, ArRecordingConfig config, ArTrack track) { }

    public virtual void ArTrack_create(ArSession session, out ArTrack outTrack) {
      outTrack = default;
    }

    public virtual void ArTrack_setId(ArSession session, ArTrack track, in Guid trackIdUuid16) { }

    public virtual unsafe void ArTrack_setMetadata(ArSession session, ArTrack track, byte* trackMetadataBuffer, ulong trackMetadataBufferSize) { }

    public virtual unsafe void ArTrack_setMimeType(ArSession session, ArTrack track, sbyte* mimeType) { }

    public virtual void ArTrack_destroy(ArTrack track) { }

    public virtual unsafe void ArHostCloudAnchorFuture_acquireResultCloudAnchorId(ArSession session, ArHostCloudAnchorFuture future, out sbyte* outCloudAnchorId) {
      outCloudAnchorId = default;
    }

    public virtual void ArHostCloudAnchorFuture_getResultCloudAnchorState(ArSession session, ArHostCloudAnchorFuture future, out ArCloudAnchorState outCloudAnchorState) {
      outCloudAnchorState = default;
    }

    public virtual void ArResolveCloudAnchorFuture_acquireResultAnchor(ArSession session, ArResolveCloudAnchorFuture future, out ArAnchor outAnchor) {
      outAnchor = default;
    }

    public virtual void ArResolveCloudAnchorFuture_getResultCloudAnchorState(ArSession session, ArResolveCloudAnchorFuture future, out ArCloudAnchorState outCloudAnchorState) {
      outCloudAnchorState = default;
    }

    public virtual unsafe ArStatus ArFrame_recordTrackData(ArSession session, ArFrame frame, in Guid trackIdUuid16, void* payload, ulong payloadSize) {
      return default;
    }

    public virtual void ArFrame_create(ArSession session, out ArFrame outFrame) {
      outFrame = default;
    }

    public virtual void ArFrame_destroy(ArFrame frame) { }

    public virtual void ArFrame_getDisplayGeometryChanged(ArSession session, ArFrame frame, out int outGeometryChanged) {
      outGeometryChanged = default;
    }

    public virtual void ArFrame_getTimestamp(ArSession session, ArFrame frame, out long outTimestampNs) {
      outTimestampNs = default;
    }

    public virtual void ArFrame_getAndroidSensorPose(ArSession session, ArFrame frame, ArPose outPose) { }

    [Obsolete("Deprecated in release 1.7.0. Please see function documentation.")]
    public virtual unsafe void ArFrame_transformDisplayUvCoords(ArSession session, ArFrame frame, int numElements, float* uvsIn, float* uvsOut) { }

    public virtual unsafe void ArFrame_transformCoordinates2d(ArSession session, ArFrame frame, ArCoordinates2dType inputCoordinates, int numberOfVertices, float* vertices2d, ArCoordinates2dType outputCoordinates, float* outVertices2d) { }

    public virtual unsafe void ArFrame_transformCoordinates3d(ArSession session, ArFrame frame, ArCoordinates2dType inputCoordinates, int numberOfVertices, float* vertices2d, ArCoordinates3dType outputCoordinates, float* outVertices3d) { }

    public virtual void ArFrame_hitTest(ArSession session, ArFrame frame, float pixelX, float pixelY, ArHitResultList hitResultList) { }

    public virtual void ArFrame_hitTestInstantPlacement(ArSession session, ArFrame frame, float pixelX, float pixelY, float approximateDistanceMeters, ArHitResultList hitResultList) { }

    public virtual unsafe void ArFrame_hitTestRay(ArSession session, ArFrame frame, float* rayOrigin3, float* rayDirection3, ArHitResultList hitResultList) { }

    public virtual void ArFrame_getLightEstimate(ArSession session, ArFrame frame, ArLightEstimate outLightEstimate) { }

    public virtual ArStatus ArFrame_acquirePointCloud(ArSession session, ArFrame frame, out ArPointCloud outPointCloud) {
      outPointCloud = default;
      return default;
    }

    public virtual void ArFrame_acquireCamera(ArSession session, ArFrame frame, out ArCamera outCamera) {
      outCamera = default;
    }

    public virtual ArStatus ArFrame_acquireImageMetadata(ArSession session, ArFrame frame, out ArImageMetadata outMetadata) {
      outMetadata = default;
      return default;
    }

    public virtual ArStatus ArFrame_acquireCameraImage(ArSession session, ArFrame frame, out ArImage outImage) {
      outImage = default;
      return default;
    }

    public virtual void ArFrame_getUpdatedAnchors(ArSession session, ArFrame frame, ArAnchorList outAnchorList) { }

    public virtual void ArFrame_getUpdatedTrackables(ArSession session, ArFrame frame, ArTrackableType filterType, ArTrackableList outTrackableList) { }

    public virtual void ArFrame_getUpdatedTrackData(ArSession session, ArFrame frame, in Guid trackIdUuid16, ArTrackDataList outTrackDataList) { }

    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public virtual ArStatus ArFrame_acquireDepthImage(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      outDepthImage = default;
      return default;
    }

    public virtual ArStatus ArFrame_acquireDepthImage16Bits(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      outDepthImage = default;
      return default;
    }

    public virtual ArStatus ArFrame_acquireDepthImageMeters(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      outDepthImage = default;
      return default;
    }

    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireRawDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireRawDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public virtual ArStatus ArFrame_acquireRawDepthImage(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      outDepthImage = default;
      return default;
    }

    public virtual ArStatus ArFrame_acquireRawDepthImage16Bits(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      outDepthImage = default;
      return default;
    }

    public virtual ArStatus ArFrame_acquireRawDepthImageMeters(ArSession session, ArFrame frame, out ArImage outDepthImage) {
      outDepthImage = default;
      return default;
    }

    public virtual ArStatus ArFrame_acquireRawDepthConfidenceImage(ArSession session, ArFrame frame, out ArImage outConfidenceImage) {
      outConfidenceImage = default;
      return default;
    }

    public virtual ArStatus ArFrame_acquireSemanticImage(ArSession session, ArFrame frame, out ArImage outSemanticImage) {
      outSemanticImage = default;
      return default;
    }

    public virtual ArStatus ArFrame_acquireSemanticConfidenceImage(ArSession session, ArFrame frame, out ArImage outSemanticConfidenceImage) {
      outSemanticConfidenceImage = default;
      return default;
    }

    public virtual ArStatus ArFrame_getSemanticLabelFraction(ArSession session, ArFrame frame, ArSemanticLabel queryLabel, out float outFraction) {
      outFraction = default;
      return default;
    }

    public virtual unsafe ArStatus ArFrame_getHardwareBuffer(ArSession session, ArFrame frame, out void* outHardwareBuffer) {
      outHardwareBuffer = default;
      return default;
    }

    public virtual void ArFrame_getCameraTextureName(ArSession session, ArFrame frame, out uint outTextureId) {
      outTextureId = default;
    }

    public virtual unsafe void ArPose_create(ArSession session, float* poseRaw, out ArPose outPose) {
      outPose = default;
    }

    public virtual void ArPose_destroy(ArPose pose) { }

    public virtual unsafe void ArPose_getPoseRaw(ArSession session, ArPose pose, float* outPoseRaw7) { }

    public virtual unsafe void ArPose_getMatrix(ArSession session, ArPose pose, float* outMatrixColMajor4x4) { }

    public virtual void ArCamera_getPose(ArSession session, ArCamera camera, ArPose outPose) { }

    public virtual void ArCamera_getDisplayOrientedPose(ArSession session, ArCamera camera, ArPose outPose) { }

    public virtual unsafe void ArCamera_getViewMatrix(ArSession session, ArCamera camera, float* outColMajor4x4) { }

    public virtual void ArCamera_getTrackingState(ArSession session, ArCamera camera, out ArTrackingState outTrackingState) {
      outTrackingState = default;
    }

    public virtual void ArCamera_getTrackingFailureReason(ArSession session, ArCamera camera, out ArTrackingFailureReason outTrackingFailureReason) {
      outTrackingFailureReason = default;
    }

    public virtual unsafe void ArCamera_getProjectionMatrix(ArSession session, ArCamera camera, float near, float far, float* destColMajor4x4) { }

    public virtual void ArCamera_getImageIntrinsics(ArSession session, ArCamera camera, ArCameraIntrinsics outCameraIntrinsics) { }

    public virtual void ArCamera_getTextureIntrinsics(ArSession session, ArCamera camera, ArCameraIntrinsics outCameraIntrinsics) { }

    public virtual void ArCamera_release(ArCamera camera) { }

    public virtual void ArCameraIntrinsics_create(ArSession session, out ArCameraIntrinsics outCameraIntrinsics) {
      outCameraIntrinsics = default;
    }

    public virtual void ArCameraIntrinsics_getFocalLength(ArSession session, ArCameraIntrinsics intrinsics, out float outFx, out float outFy) {
      outFx = default;
      outFy = default;
    }

    public virtual void ArCameraIntrinsics_getPrincipalPoint(ArSession session, ArCameraIntrinsics intrinsics, out float outCx, out float outCy) {
      outCx = default;
      outCy = default;
    }

    public virtual void ArCameraIntrinsics_getImageDimensions(ArSession session, ArCameraIntrinsics intrinsics, out int outWidth, out int outHeight) {
      outWidth = default;
      outHeight = default;
    }

    public virtual void ArCameraIntrinsics_destroy(ArCameraIntrinsics cameraIntrinsics) { }

    public virtual void ArTrackData_getFrameTimestamp(ArSession session, ArTrackData trackData, out long outTimestampNs) {
      outTimestampNs = default;
    }

    public virtual unsafe void ArTrackData_getData(ArSession session, ArTrackData trackData, out byte* outData, out int outSize) {
      outData = default;
      outSize = default;
    }

    public virtual void ArTrackData_release(ArTrackData trackData) { }

    public virtual void ArTrackDataList_create(ArSession session, out ArTrackDataList outTrackDataList) {
      outTrackDataList = default;
    }

    public virtual void ArTrackDataList_destroy(ArTrackDataList trackDataList) { }

    public virtual void ArTrackDataList_getSize(ArSession session, ArTrackDataList trackDataList, out int outSize) {
      outSize = default;
    }

    public virtual void ArTrackDataList_acquireItem(ArSession session, ArTrackDataList trackDataList, int index, out ArTrackData outTrackData) {
      outTrackData = default;
    }

    public virtual void ArMesh_release(ArMesh mesh) { }

    public virtual void ArMesh_getVertexListSize(ArSession session, ArMesh mesh, out int outNumVertices) {
      outNumVertices = default;
    }

    public virtual unsafe void ArMesh_getVertexList(ArSession session, ArMesh mesh, out float* outVertexPositionsXyz) {
      outVertexPositionsXyz = default;
    }

    public virtual void ArMesh_getIndexListSize(ArSession session, ArMesh mesh, out int outNumIndices) {
      outNumIndices = default;
    }

    public virtual unsafe void ArMesh_getIndexList(ArSession session, ArMesh mesh, out uint* outIndices) {
      outIndices = default;
    }

    public virtual void ArPointCloud_getNumberOfPoints(ArSession session, ArPointCloud pointCloud, out int outNumberOfPoints) {
      outNumberOfPoints = default;
    }

    public virtual unsafe void ArPointCloud_getData(ArSession session, ArPointCloud pointCloud, out float* outPointCloudData) {
      outPointCloudData = default;
    }

    public virtual unsafe void ArPointCloud_getPointIds(ArSession session, ArPointCloud pointCloud, out int* outPointIds) {
      outPointIds = default;
    }

    public virtual void ArPointCloud_getTimestamp(ArSession session, ArPointCloud pointCloud, out long outTimestampNs) {
      outTimestampNs = default;
    }

    public virtual void ArPointCloud_release(ArPointCloud pointCloud) { }

    public virtual void ArImageMetadata_release(ArImageMetadata metadata) { }

    public virtual unsafe void ArImageMetadata_getAllKeys(ArSession session, ArImageMetadata imageMetadata, out int outNumberOfTags, out uint* outTags) {
      outNumberOfTags = default;
      outTags = default;
    }

    public virtual ArStatus ArImageMetadata_getConstEntry(ArSession session, ArImageMetadata imageMetadata, uint tag, out ArImageMetadata_const_entry outMetadataEntry) {
      outMetadataEntry = default;
      return default;
    }

    public virtual void ArImage_getWidth(ArSession session, ArImage image, out int outWidth) {
      outWidth = default;
    }

    public virtual void ArImage_getHeight(ArSession session, ArImage image, out int outHeight) {
      outHeight = default;
    }

    public virtual void ArImage_getTimestamp(ArSession session, ArImage image, out long outTimestampNs) {
      outTimestampNs = default;
    }

    public virtual void ArImage_getFormat(ArSession session, ArImage image, out ArImageFormat outFormat) {
      outFormat = default;
    }

    public virtual void ArImage_getNumberOfPlanes(ArSession session, ArImage image, out int outNumPlanes) {
      outNumPlanes = default;
    }

    public virtual void ArImage_getPlanePixelStride(ArSession session, ArImage image, int planeIndex, out int outPixelStride) {
      outPixelStride = default;
    }

    public virtual void ArImage_getPlaneRowStride(ArSession session, ArImage image, int planeIndex, out int outRowStride) {
      outRowStride = default;
    }

    public virtual unsafe void ArImage_getPlaneData(ArSession session, ArImage image, int planeIndex, out byte* outData, out int outDataLength) {
      outData = default;
      outDataLength = default;
    }

    public virtual void ArImage_release(ArImage image) { }

    public virtual void ArLightEstimate_create(ArSession session, out ArLightEstimate outLightEstimate) {
      outLightEstimate = default;
    }

    public virtual void ArLightEstimate_destroy(ArLightEstimate lightEstimate) { }

    public virtual void ArLightEstimate_getState(ArSession session, ArLightEstimate lightEstimate, out ArLightEstimateState outLightEstimateState) {
      outLightEstimateState = default;
    }

    public virtual void ArLightEstimate_getPixelIntensity(ArSession session, ArLightEstimate lightEstimate, out float outPixelIntensity) {
      outPixelIntensity = default;
    }

    public virtual unsafe void ArLightEstimate_getColorCorrection(ArSession session, ArLightEstimate lightEstimate, float* outColorCorrection4) { }

    public virtual void ArLightEstimate_getTimestamp(ArSession session, ArLightEstimate lightEstimate, out long outTimestampNs) {
      outTimestampNs = default;
    }

    public virtual unsafe void ArLightEstimate_getEnvironmentalHdrMainLightDirection(ArSession session, ArLightEstimate lightEstimate, float* outDirection3) { }

    public virtual unsafe void ArLightEstimate_getEnvironmentalHdrMainLightIntensity(ArSession session, ArLightEstimate lightEstimate, float* outIntensity3) { }

    public virtual unsafe void ArLightEstimate_getEnvironmentalHdrAmbientSphericalHarmonics(ArSession session, ArLightEstimate lightEstimate, float* outCoefficients27) { }

    public virtual void ArLightEstimate_acquireEnvironmentalHdrCubemap(ArSession session, ArLightEstimate lightEstimate, out ArImageCubemap outTextures6) {
      outTextures6 = default;
    }

    public virtual void ArAnchorList_create(ArSession session, out ArAnchorList outAnchorList) {
      outAnchorList = default;
    }

    public virtual void ArAnchorList_destroy(ArAnchorList anchorList) { }

    public virtual void ArAnchorList_getSize(ArSession session, ArAnchorList anchorList, out int outSize) {
      outSize = default;
    }

    public virtual void ArAnchorList_acquireItem(ArSession session, ArAnchorList anchorList, int index, out ArAnchor outAnchor) {
      outAnchor = default;
    }

    public virtual void ArAnchor_getPose(ArSession session, ArAnchor anchor, ArPose outPose) { }

    public virtual void ArAnchor_getTrackingState(ArSession session, ArAnchor anchor, out ArTrackingState outTrackingState) {
      outTrackingState = default;
    }

    public virtual void ArAnchor_detach(ArSession session, ArAnchor anchor) { }

    public virtual void ArAnchor_release(ArAnchor anchor) { }

    [Obsolete("For anchors hosted using ArSession_hostCloudAnchorAsync, the cloud anchor ID can be obtained from the callback or future object. This function will always return the empty string except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public virtual unsafe void ArAnchor_acquireCloudAnchorId(ArSession session, ArAnchor anchor, out sbyte* outCloudAnchorId) {
      outCloudAnchorId = default;
    }

    [Obsolete("For anchors hosted or resolved using async cloud anchor APIs, the state can be obtained from the callback or future object. This function will always return AR_CLOUD_ANCHOR_STATE_NONE except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public virtual void ArAnchor_getCloudAnchorState(ArSession session, ArAnchor anchor, out ArCloudAnchorState outState) {
      outState = default;
    }

    [Obsolete("For anchors resolved using async terrain anchor APIs, the state can be obtained from the callback or future object.")]
    public virtual void ArAnchor_getTerrainAnchorState(ArSession session, ArAnchor anchor, out ArTerrainAnchorState outState) {
      outState = default;
    }

    public virtual void ArTrackableList_create(ArSession session, out ArTrackableList outTrackableList) {
      outTrackableList = default;
    }

    public virtual void ArTrackableList_destroy(ArTrackableList trackableList) { }

    public virtual void ArTrackableList_getSize(ArSession session, ArTrackableList trackableList, out int outSize) {
      outSize = default;
    }

    public virtual void ArTrackableList_acquireItem(ArSession session, ArTrackableList trackableList, int index, out ArTrackable outTrackable) {
      outTrackable = default;
    }

    public virtual void ArTrackable_release(ArTrackable trackable) { }

    public virtual void ArTrackable_getType(ArSession session, ArTrackable trackable, out ArTrackableType outTrackableType) {
      outTrackableType = default;
    }

    public virtual void ArTrackable_getTrackingState(ArSession session, ArTrackable trackable, out ArTrackingState outTrackingState) {
      outTrackingState = default;
    }

    public virtual ArStatus ArTrackable_acquireNewAnchor(ArSession session, ArTrackable trackable, ArPose pose, out ArAnchor outAnchor) {
      outAnchor = default;
      return default;
    }

    public virtual void ArTrackable_getAnchors(ArSession session, ArTrackable trackable, ArAnchorList outAnchorList) { }

    public virtual void ArPlane_acquireSubsumedBy(ArSession session, ArPlane plane, out ArPlane outSubsumedBy) {
      outSubsumedBy = default;
    }

    public virtual void ArPlane_getType(ArSession session, ArPlane plane, out ArPlaneType outPlaneType) {
      outPlaneType = default;
    }

    public virtual void ArPlane_getCenterPose(ArSession session, ArPlane plane, ArPose outPose) { }

    public virtual void ArPlane_getExtentX(ArSession session, ArPlane plane, out float outExtentX) {
      outExtentX = default;
    }

    public virtual void ArPlane_getExtentZ(ArSession session, ArPlane plane, out float outExtentZ) {
      outExtentZ = default;
    }

    public virtual void ArPlane_getPolygonSize(ArSession session, ArPlane plane, out int outPolygonSize) {
      outPolygonSize = default;
    }

    public virtual unsafe void ArPlane_getPolygon(ArSession session, ArPlane plane, float* outPolygonXz) { }

    public virtual void ArPlane_isPoseInExtents(ArSession session, ArPlane plane, ArPose pose, out int outPoseInExtents) {
      outPoseInExtents = default;
    }

    public virtual void ArPlane_isPoseInPolygon(ArSession session, ArPlane plane, ArPose pose, out int outPoseInPolygon) {
      outPoseInPolygon = default;
    }

    public virtual void ArPoint_getPose(ArSession session, ArPoint point, ArPose outPose) { }

    public virtual void ArPoint_getOrientationMode(ArSession session, ArPoint point, out ArPointOrientationMode outOrientationMode) {
      outOrientationMode = default;
    }

    public virtual void ArInstantPlacementPoint_getPose(ArSession session, ArInstantPlacementPoint instantPlacementPoint, ArPose outPose) { }

    public virtual void ArInstantPlacementPoint_getTrackingMethod(ArSession session, ArInstantPlacementPoint instantPlacementPoint, out ArInstantPlacementPointTrackingMethod outTrackingMethod) {
      outTrackingMethod = default;
    }

    public virtual void ArAugmentedImage_getCenterPose(ArSession session, ArAugmentedImage augmentedImage, ArPose outPose) { }

    public virtual void ArAugmentedImage_getExtentX(ArSession session, ArAugmentedImage augmentedImage, out float outExtentX) {
      outExtentX = default;
    }

    public virtual void ArAugmentedImage_getExtentZ(ArSession session, ArAugmentedImage augmentedImage, out float outExtentZ) {
      outExtentZ = default;
    }

    public virtual void ArAugmentedImage_getIndex(ArSession session, ArAugmentedImage augmentedImage, out int outIndex) {
      outIndex = default;
    }

    public virtual unsafe void ArAugmentedImage_acquireName(ArSession session, ArAugmentedImage augmentedImage, out sbyte* outAugmentedImageName) {
      outAugmentedImageName = default;
    }

    public virtual void ArAugmentedImage_getTrackingMethod(ArSession session, ArAugmentedImage image, out ArAugmentedImageTrackingMethod outTrackingMethod) {
      outTrackingMethod = default;
    }

    public virtual unsafe void ArAugmentedFace_getMeshVertices(ArSession session, ArAugmentedFace face, out float* outVertices, out int outNumberOfVertices) {
      outVertices = default;
      outNumberOfVertices = default;
    }

    public virtual unsafe void ArAugmentedFace_getMeshNormals(ArSession session, ArAugmentedFace face, out float* outNormals, out int outNumberOfNormals) {
      outNormals = default;
      outNumberOfNormals = default;
    }

    public virtual unsafe void ArAugmentedFace_getMeshTextureCoordinates(ArSession session, ArAugmentedFace face, out float* outTextureCoordinates, out int outNumberOfTextureCoordinates) {
      outTextureCoordinates = default;
      outNumberOfTextureCoordinates = default;
    }

    public virtual unsafe void ArAugmentedFace_getMeshTriangleIndices(ArSession session, ArAugmentedFace face, out ushort* outTriangleIndices, out int outNumberOfTriangles) {
      outTriangleIndices = default;
      outNumberOfTriangles = default;
    }

    public virtual void ArAugmentedFace_getRegionPose(ArSession session, ArAugmentedFace face, ArAugmentedFaceRegionType regionType, ArPose outPose) { }

    public virtual void ArAugmentedFace_getCenterPose(ArSession session, ArAugmentedFace face, ArPose outPose) { }

    public virtual void ArAugmentedImageDatabase_create(ArSession session, out ArAugmentedImageDatabase outAugmentedImageDatabase) {
      outAugmentedImageDatabase = default;
    }

    public virtual unsafe ArStatus ArAugmentedImageDatabase_deserialize(ArSession session, byte* databaseRawBytes, long databaseRawBytesSize, out ArAugmentedImageDatabase outAugmentedImageDatabase) {
      outAugmentedImageDatabase = default;
      return default;
    }

    public virtual unsafe void ArAugmentedImageDatabase_serialize(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, out byte* outImageDatabaseRawBytes, out long outImageDatabaseRawBytesSize) {
      outImageDatabaseRawBytes = default;
      outImageDatabaseRawBytesSize = default;
    }

    public virtual unsafe ArStatus ArAugmentedImageDatabase_addImage(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, out int outIndex) {
      outIndex = default;
      return default;
    }

    public virtual unsafe ArStatus ArAugmentedImageDatabase_addImageWithPhysicalSize(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, float imageWidthInMeters, out int outIndex) {
      outIndex = default;
      return default;
    }

    public virtual void ArAugmentedImageDatabase_getNumImages(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, out int outNumberOfImages) {
      outNumberOfImages = default;
    }

    public virtual void ArAugmentedImageDatabase_destroy(ArAugmentedImageDatabase augmentedImageDatabase) { }

    public virtual void ArHitResultList_create(ArSession session, out ArHitResultList outHitResultList) {
      outHitResultList = default;
    }

    public virtual void ArHitResultList_destroy(ArHitResultList hitResultList) { }

    public virtual void ArHitResultList_getSize(ArSession session, ArHitResultList hitResultList, out int outSize) {
      outSize = default;
    }

    public virtual void ArHitResultList_getItem(ArSession session, ArHitResultList hitResultList, int index, ArHitResult outHitResult) { }

    public virtual void ArHitResult_create(ArSession session, out ArHitResult outHitResult) {
      outHitResult = default;
    }

    public virtual void ArHitResult_destroy(ArHitResult hitResult) { }

    public virtual void ArHitResult_getDistance(ArSession session, ArHitResult hitResult, out float outDistance) {
      outDistance = default;
    }

    public virtual void ArHitResult_getHitPose(ArSession session, ArHitResult hitResult, ArPose outPose) { }

    public virtual void ArHitResult_acquireTrackable(ArSession session, ArHitResult hitResult, out ArTrackable outTrackable) {
      outTrackable = default;
    }

    public virtual ArStatus ArHitResult_acquireNewAnchor(ArSession session, ArHitResult hitResult, out ArAnchor outAnchor) {
      outAnchor = default;
      return default;
    }

    public virtual unsafe void ArString_release(sbyte* str) { }

    public virtual unsafe void ArByteArray_release(byte* byteArray) { }

    public virtual void ArEarth_getEarthState(ArSession session, ArEarth earth, out ArEarthState outState) {
      outState = default;
    }

    public virtual void ArEarth_getCameraGeospatialPose(ArSession session, ArEarth earth, ArGeospatialPose outCameraGeospatialPose) { }

    public virtual ArStatus ArEarth_getGeospatialPose(ArSession session, ArEarth earth, ArPose pose, ArGeospatialPose outGeospatialPose) {
      return default;
    }

    public virtual unsafe ArStatus ArEarth_getPose(ArSession session, ArEarth earth, double latitude, double longitude, double altitude, float* eusQuaternion4, ArPose outPose) {
      return default;
    }

    public virtual unsafe ArStatus ArEarth_acquireNewAnchor(ArSession session, ArEarth earth, double latitude, double longitude, double altitude, float* eusQuaternion4, out ArAnchor outAnchor) {
      outAnchor = default;
      return default;
    }

    [Obsolete("Use ArEarth_resolveAnchorOnTerrainAsync instead.")]
    public virtual unsafe ArStatus ArEarth_resolveAndAcquireNewAnchorOnTerrain(ArSession session, ArEarth earth, double latitude, double longitude, double altitudeAboveTerrain, float* eusQuaternion4, out ArAnchor outAnchor) {
      outAnchor = default;
      return default;
    }

    public virtual unsafe ArStatus ArEarth_resolveAnchorOnTerrainAsync(ArSession session, ArEarth earth, double latitude, double longitude, double altitudeAboveTerrain, float* eusQuaternion4, void* context, ArResolveAnchorOnTerrainCallback callback, out ArResolveAnchorOnTerrainFuture outFuture) {
      outFuture = default;
      return default;
    }

    public virtual unsafe ArStatus ArEarth_resolveAnchorOnRooftopAsync(ArSession session, ArEarth earth, double latitude, double longitude, double altitudeAboveRooftop, float* eusQuaternion4, void* context, ArResolveAnchorOnRooftopCallback callback, out ArResolveAnchorOnRooftopFuture outFuture) {
      outFuture = default;
      return default;
    }

    public virtual void ArResolveAnchorOnTerrainFuture_acquireResultAnchor(ArSession session, ArResolveAnchorOnTerrainFuture future, out ArAnchor outAnchor) {
      outAnchor = default;
    }

    public virtual void ArResolveAnchorOnTerrainFuture_getResultTerrainAnchorState(ArSession session, ArResolveAnchorOnTerrainFuture future, out ArTerrainAnchorState outTerrainAnchorState) {
      outTerrainAnchorState = default;
    }

    public virtual void ArResolveAnchorOnRooftopFuture_acquireResultAnchor(ArSession session, ArResolveAnchorOnRooftopFuture future, out ArAnchor outAnchor) {
      outAnchor = default;
    }

    public virtual void ArResolveAnchorOnRooftopFuture_getResultRooftopAnchorState(ArSession session, ArResolveAnchorOnRooftopFuture future, out ArRooftopAnchorState outRooftopAnchorState) {
      outRooftopAnchorState = default;
    }

    [Obsolete("Deprecated in release 1.37. Use ArFuture_getState instead.")]
    public virtual void ArVpsAvailabilityFuture_getState(ArSession session, ArVpsAvailabilityFuture future, out ArFutureState outState) {
      outState = default;
    }

    public virtual void ArVpsAvailabilityFuture_getResult(ArSession session, ArVpsAvailabilityFuture future, out ArVpsAvailability outResultAvailability) {
      outResultAvailability = default;
    }

    [Obsolete("Deprecated in release 1.37. Use ArFuture_cancel instead.")]
    public virtual void ArVpsAvailabilityFuture_cancel(ArSession session, ArVpsAvailabilityFuture future, out int outWasCancelled) {
      outWasCancelled = default;
    }

    [Obsolete("Deprecated in release 1.37. Use ArFuture_release instead.")]
    public virtual void ArVpsAvailabilityFuture_release(ArVpsAvailabilityFuture future) { }

    public virtual void ArGeospatialPose_create(ArSession session, out ArGeospatialPose outPose) {
      outPose = default;
    }

    public virtual void ArGeospatialPose_destroy(ArGeospatialPose pose) { }

    public virtual void ArGeospatialPose_getLatitudeLongitude(ArSession session, ArGeospatialPose geospatialPose, out double outLatitudeDegrees, out double outLongitudeDegrees) {
      outLatitudeDegrees = default;
      outLongitudeDegrees = default;
    }

    public virtual void ArGeospatialPose_getHorizontalAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outHorizontalAccuracyMeters) {
      outHorizontalAccuracyMeters = default;
    }

    public virtual void ArGeospatialPose_getAltitude(ArSession session, ArGeospatialPose geospatialPose, out double outAltitudeMeters) {
      outAltitudeMeters = default;
    }

    public virtual void ArGeospatialPose_getVerticalAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outVerticalAccuracyMeters) {
      outVerticalAccuracyMeters = default;
    }

    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getEastUpSouthQuaternion instead.")]
    public virtual void ArGeospatialPose_getHeading(ArSession session, ArGeospatialPose geospatialPose, out double outHeadingDegrees) {
      outHeadingDegrees = default;
    }

    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getOrientationYawAccuracy instead.")]
    public virtual void ArGeospatialPose_getHeadingAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outHeadingAccuracyDegrees) {
      outHeadingAccuracyDegrees = default;
    }

    public virtual unsafe void ArGeospatialPose_getEastUpSouthQuaternion(ArSession session, ArGeospatialPose geospatialPose, float* outQuaternion4) { }

    public virtual void ArGeospatialPose_getOrientationYawAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outOrientationYawAccuracyDegrees) {
      outOrientationYawAccuracyDegrees = default;
    }

    public virtual void ArStreetscapeGeometry_getMeshPose(ArSession session, ArStreetscapeGeometry streetscapeGeometry, ArPose outPose) { }

    public virtual void ArStreetscapeGeometry_getType(ArSession session, ArStreetscapeGeometry streetscapeGeometry, out ArStreetscapeGeometryType outType) {
      outType = default;
    }

    public virtual void ArStreetscapeGeometry_getQuality(ArSession session, ArStreetscapeGeometry streetscapeGeometry, out ArStreetscapeGeometryQuality outQuality) {
      outQuality = default;
    }

    public virtual void ArStreetscapeGeometry_acquireMesh(ArSession session, ArStreetscapeGeometry streetscapeGeometry, out ArMesh outMesh) {
      outMesh = default;
    }
  }
}
