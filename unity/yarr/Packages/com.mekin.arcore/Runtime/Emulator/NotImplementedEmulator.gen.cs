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
  public partial class NotImplementedEmulator : Emulator {
    /// <summary>
    /// An implementation of an <see cref="Emulator"/> that always throws <see cref="NotImplementedException"/>.
    /// </summary>
    /// <remarks>
    /// Since the base class has a default implementation (usually a no-op), this useful if you want derive
    /// an <see cref="Emulator"/> implementation where no methods are silently ignored.
    /// </remarks>
    public override unsafe void ArCoreApk_checkAvailability(void* env, void* context, out ArAvailability outAvailability) => throw new NotImplementedException();
    public override unsafe void ArCoreApk_checkAvailabilityAsync(void* env, void* applicationContext, void* callbackContext, ArAvailabilityCallback callback) => throw new NotImplementedException();
    public override unsafe ArStatus ArCoreApk_requestInstall(void* env, void* applicationActivity, int userRequestedInstall, out ArInstallStatus outInstallStatus) => throw new NotImplementedException();
    public override unsafe ArStatus ArCoreApk_requestInstallCustom(void* env, void* applicationActivity, int userRequestedInstall, ArInstallBehavior installBehavior, ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus) => throw new NotImplementedException();
    public override unsafe ArStatus ArSession_create(void* env, void* context, out ArSession outSessionPointer) => throw new NotImplementedException();
    public override unsafe ArStatus ArSession_createWithFeatures(void* env, void* context, ArSessionFeature* features, out ArSession outSessionPointer) => throw new NotImplementedException();
    public override void ArSession_destroy(ArSession session) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.2.0. Please see function documentation")]
    public override ArStatus ArSession_checkSupported(ArSession session, ArConfig config) => throw new NotImplementedException();
    public override ArStatus ArSession_configure(ArSession session, ArConfig config) => throw new NotImplementedException();
    public override void ArSession_getConfig(ArSession session, ArConfig outConfig) => throw new NotImplementedException();
    public override ArStatus ArSession_resume(ArSession session) => throw new NotImplementedException();
    public override ArStatus ArSession_pause(ArSession session) => throw new NotImplementedException();
    public override unsafe void ArSession_setCameraTextureNames(ArSession session, int numberOfTextures, uint* textureIds) => throw new NotImplementedException();
    public override void ArSession_setCameraTextureName(ArSession session, uint textureId) => throw new NotImplementedException();
    public override void ArSession_setDisplayGeometry(ArSession session, ASurfaceRotation rotation /* changed from int */, int width, int height) => throw new NotImplementedException();
    public override ArStatus ArSession_update(ArSession session, ArFrame outFrame) => throw new NotImplementedException();
    public override ArStatus ArSession_acquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor) => throw new NotImplementedException();
    public override void ArSession_getAllAnchors(ArSession session, ArAnchorList outAnchorList) => throw new NotImplementedException();
    public override void ArSession_getAllTrackables(ArSession session, ArTrackableType filterType, ArTrackableList outTrackableList) => throw new NotImplementedException();
    public override ArStatus ArSession_estimateFeatureMapQualityForHosting(ArSession session, ArPose pose, out ArFeatureMapQuality outFeatureMapQuality) => throw new NotImplementedException();
    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public override ArStatus ArSession_hostAndAcquireNewCloudAnchor(ArSession session, ArAnchor anchor, out ArAnchor outCloudAnchor) => throw new NotImplementedException();
    [Obsolete("Use @c ::ArSession_resolveCloudAnchorAsync instead.")]
    public override unsafe ArStatus ArSession_resolveAndAcquireNewCloudAnchor(ArSession session, sbyte* cloudAnchorId, out ArAnchor outCloudAnchor) => throw new NotImplementedException();
    [Obsolete("Use ArSession_hostCloudAnchorAsync with ttl_days = 1 instead.")]
    public override ArStatus ArSession_hostAndAcquireNewCloudAnchorWithTtl(ArSession session, ArAnchor anchor, int ttlDays, out ArAnchor outCloudAnchor) => throw new NotImplementedException();
    public override unsafe ArStatus ArSession_hostCloudAnchorAsync(ArSession session, ArAnchor anchor, int ttlDays, void* context, ArHostCloudAnchorCallback callback, out ArHostCloudAnchorFuture outFuture) => throw new NotImplementedException();
    public override unsafe ArStatus ArSession_resolveCloudAnchorAsync(ArSession session, sbyte* cloudAnchorId, void* context, ArResolveCloudAnchorCallback callback, out ArResolveCloudAnchorFuture outFuture) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.11.0. Please see function documentation.")]
    public override void ArSession_getSupportedCameraConfigs(ArSession session, ArCameraConfigList list) => throw new NotImplementedException();
    public override ArStatus ArSession_setCameraConfig(ArSession session, ArCameraConfig cameraConfig) => throw new NotImplementedException();
    public override void ArSession_getCameraConfig(ArSession session, ArCameraConfig outCameraConfig) => throw new NotImplementedException();
    public override void ArSession_getSupportedCameraConfigsWithFilter(ArSession session, ArCameraConfigFilter filter, ArCameraConfigList list) => throw new NotImplementedException();
    public override void ArSession_acquireEarth(ArSession session, out ArEarth outEarth) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public override unsafe ArStatus ArSession_setPlaybackDataset(ArSession session, sbyte* mp4DatasetFilePath) => throw new NotImplementedException();
    public override unsafe ArStatus ArSession_setPlaybackDatasetUri(ArSession session, sbyte* mp4DatasetUri) => throw new NotImplementedException();
    public override void ArSession_getPlaybackStatus(ArSession session, out ArPlaybackStatus outPlaybackStatus) => throw new NotImplementedException();
    public override ArStatus ArSession_startRecording(ArSession session, ArRecordingConfig recordingConfig) => throw new NotImplementedException();
    public override ArStatus ArSession_stopRecording(ArSession session) => throw new NotImplementedException();
    public override void ArSession_getRecordingStatus(ArSession session, out ArRecordingStatus outRecordingStatus) => throw new NotImplementedException();
    public override void ArSession_isDepthModeSupported(ArSession session, ArDepthMode depthMode, out int outIsSupported) => throw new NotImplementedException();
    public override void ArSession_isImageStabilizationModeSupported(ArSession session, ArImageStabilizationMode imageStabilizationMode, out int outIsSupported) => throw new NotImplementedException();
    public override void ArSession_isSemanticModeSupported(ArSession session, ArSemanticMode semanticMode, out int outIsSupported) => throw new NotImplementedException();
    public override void ArSession_isGeospatialModeSupported(ArSession session, ArGeospatialMode geospatialMode, out int outIsSupported) => throw new NotImplementedException();
    public override unsafe ArStatus ArSession_checkVpsAvailabilityAsync(ArSession session, double latitudeDegrees, double longitudeDegrees, void* context, ArVpsAvailabilityCallback callback, out ArVpsAvailabilityFuture outFuture) => throw new NotImplementedException();
    public override void ArFuture_getState(ArSession session, ArFuture future, out ArFutureState outState) => throw new NotImplementedException();
    public override void ArFuture_cancel(ArSession session, ArFuture future, out int outWasCancelled) => throw new NotImplementedException();
    public override void ArFuture_release(ArFuture future) => throw new NotImplementedException();
    public override void ArConfig_create(ArSession session, out ArConfig outConfig) => throw new NotImplementedException();
    public override void ArConfig_destroy(ArConfig config) => throw new NotImplementedException();
    public override void ArConfig_getLightEstimationMode(ArSession session, ArConfig config, out ArLightEstimationMode lightEstimationMode) => throw new NotImplementedException();
    public override void ArConfig_setLightEstimationMode(ArSession session, ArConfig config, ArLightEstimationMode lightEstimationMode) => throw new NotImplementedException();
    public override void ArConfig_getPlaneFindingMode(ArSession session, ArConfig config, out ArPlaneFindingMode planeFindingMode) => throw new NotImplementedException();
    public override void ArConfig_setPlaneFindingMode(ArSession session, ArConfig config, ArPlaneFindingMode planeFindingMode) => throw new NotImplementedException();
    public override void ArConfig_getUpdateMode(ArSession session, ArConfig config, out ArUpdateMode updateMode) => throw new NotImplementedException();
    public override void ArConfig_setUpdateMode(ArSession session, ArConfig config, ArUpdateMode updateMode) => throw new NotImplementedException();
    public override void ArConfig_getCloudAnchorMode(ArSession session, ArConfig config, out ArCloudAnchorMode outCloudAnchorMode) => throw new NotImplementedException();
    public override void ArConfig_setCloudAnchorMode(ArSession session, ArConfig config, ArCloudAnchorMode cloudAnchorMode) => throw new NotImplementedException();
    public override void ArConfig_setAugmentedImageDatabase(ArSession session, ArConfig config, ArAugmentedImageDatabase augmentedImageDatabase) => throw new NotImplementedException();
    public override void ArConfig_getAugmentedImageDatabase(ArSession session, ArConfig config, ArAugmentedImageDatabase outAugmentedImageDatabase) => throw new NotImplementedException();
    public override void ArConfig_getTextureUpdateMode(ArSession session, ArConfig config, out ArTextureUpdateMode outTextureUpdateMode) => throw new NotImplementedException();
    public override void ArConfig_setTextureUpdateMode(ArSession session, ArConfig config, ArTextureUpdateMode textureUpdateMode) => throw new NotImplementedException();
    public override void ArConfig_getAugmentedFaceMode(ArSession session, ArConfig config, out ArAugmentedFaceMode augmentedFaceMode) => throw new NotImplementedException();
    public override void ArConfig_setAugmentedFaceMode(ArSession session, ArConfig config, ArAugmentedFaceMode augmentedFaceMode) => throw new NotImplementedException();
    public override void ArConfig_setFocusMode(ArSession session, ArConfig config, ArFocusMode focusMode) => throw new NotImplementedException();
    public override void ArConfig_getFocusMode(ArSession session, ArConfig config, out ArFocusMode focusMode) => throw new NotImplementedException();
    public override void ArConfig_getFlashMode(ArSession session, ArConfig config, out ArFlashMode outFlashMode) => throw new NotImplementedException();
    public override void ArConfig_setFlashMode(ArSession session, ArConfig config, ArFlashMode flashMode) => throw new NotImplementedException();
    public override void ArConfig_getImageStabilizationMode(ArSession session, ArConfig config, out ArImageStabilizationMode outImageStabilizationMode) => throw new NotImplementedException();
    public override void ArConfig_setImageStabilizationMode(ArSession session, ArConfig config, ArImageStabilizationMode imageStabilizationMode) => throw new NotImplementedException();
    public override void ArConfig_setGeospatialMode(ArSession session, ArConfig config, ArGeospatialMode geospatialMode) => throw new NotImplementedException();
    public override void ArConfig_getGeospatialMode(ArSession session, ArConfig config, out ArGeospatialMode outGeospatialMode) => throw new NotImplementedException();
    public override void ArConfig_setStreetscapeGeometryMode(ArSession session, ArConfig config, ArStreetscapeGeometryMode streetscapeGeometryMode) => throw new NotImplementedException();
    public override void ArConfig_getStreetscapeGeometryMode(ArSession session, ArConfig config, out ArStreetscapeGeometryMode outStreetscapeGeometryMode) => throw new NotImplementedException();
    public override void ArConfig_getDepthMode(ArSession session, ArConfig config, out ArDepthMode outDepthMode) => throw new NotImplementedException();
    public override void ArConfig_getSemanticMode(ArSession session, ArConfig config, out ArSemanticMode outSemanticMode) => throw new NotImplementedException();
    public override void ArConfig_setDepthMode(ArSession session, ArConfig config, ArDepthMode mode) => throw new NotImplementedException();
    public override void ArConfig_setSemanticMode(ArSession session, ArConfig config, ArSemanticMode semanticMode) => throw new NotImplementedException();
    public override void ArConfig_setInstantPlacementMode(ArSession session, ArConfig config, ArInstantPlacementMode instantPlacementMode) => throw new NotImplementedException();
    public override void ArConfig_getInstantPlacementMode(ArSession session, ArConfig config, out ArInstantPlacementMode instantPlacementMode) => throw new NotImplementedException();
    public override void ArCameraConfigList_create(ArSession session, out ArCameraConfigList outList) => throw new NotImplementedException();
    public override void ArCameraConfigList_destroy(ArCameraConfigList list) => throw new NotImplementedException();
    public override void ArCameraConfigList_getSize(ArSession session, ArCameraConfigList list, out int outSize) => throw new NotImplementedException();
    public override void ArCameraConfigList_getItem(ArSession session, ArCameraConfigList list, int index, ArCameraConfig outCameraConfig) => throw new NotImplementedException();
    public override void ArCameraConfig_create(ArSession session, out ArCameraConfig outCameraConfig) => throw new NotImplementedException();
    public override void ArCameraConfig_destroy(ArCameraConfig cameraConfig) => throw new NotImplementedException();
    public override void ArCameraConfig_getImageDimensions(ArSession session, ArCameraConfig cameraConfig, out int outWidth, out int outHeight) => throw new NotImplementedException();
    public override void ArCameraConfig_getTextureDimensions(ArSession session, ArCameraConfig cameraConfig, out int outWidth, out int outHeight) => throw new NotImplementedException();
    public override void ArCameraConfig_getFpsRange(ArSession session, ArCameraConfig cameraConfig, out int outMinFps, out int outMaxFps) => throw new NotImplementedException();
    public override void ArCameraConfig_getDepthSensorUsage(ArSession session, ArCameraConfig cameraConfig, out ArCameraConfigDepthSensorUsage outDepthSensorUsage /* changed from uint */) => throw new NotImplementedException();
    public override unsafe void ArCameraConfig_getCameraId(ArSession session, ArCameraConfig cameraConfig, out sbyte* outCameraId) => throw new NotImplementedException();
    public override void ArCameraConfig_getFacingDirection(ArSession session, ArCameraConfig cameraConfig, out ArCameraConfigFacingDirection outFacing) => throw new NotImplementedException();
    public override void ArCameraConfig_getStereoCameraUsage(ArSession session, ArCameraConfig cameraConfig, out ArCameraConfigStereoCameraUsage outStereoCameraUsage) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_create(ArSession session, out ArCameraConfigFilter outFilter) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_destroy(ArCameraConfigFilter filter) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_setTargetFps(ArSession session, ArCameraConfigFilter filter, ArCameraConfigTargetFps fpsFilters /* changed from uint */) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_getTargetFps(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigTargetFps outFpsFilters /* changed from uint */) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_setDepthSensorUsage(ArSession session, ArCameraConfigFilter filter, ArCameraConfigDepthSensorUsage depthSensorUsageFilters /* changed from uint */) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_getDepthSensorUsage(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigDepthSensorUsage outDepthSensorUsage /* changed from uint */) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_setStereoCameraUsage(ArSession session, ArCameraConfigFilter filter, ArCameraConfigStereoCameraUsage stereoCameraUsageFilters /* changed from uint */) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_getStereoCameraUsage(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigStereoCameraUsage outStereoCameraUsage /* changed from uint */) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_setFacingDirection(ArSession session, ArCameraConfigFilter filter, ArCameraConfigFacingDirection facingDirectionFilter) => throw new NotImplementedException();
    public override void ArCameraConfigFilter_getFacingDirection(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigFacingDirection outFacingDirectionFilter) => throw new NotImplementedException();
    public override void ArRecordingConfig_create(ArSession session, out ArRecordingConfig outConfig) => throw new NotImplementedException();
    public override void ArRecordingConfig_destroy(ArRecordingConfig config) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public override unsafe void ArRecordingConfig_getMp4DatasetFilePath(ArSession session, ArRecordingConfig config, out sbyte* outMp4DatasetFilePath) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    public override unsafe void ArRecordingConfig_setMp4DatasetFilePath(ArSession session, ArRecordingConfig config, sbyte* mp4DatasetFilePath) => throw new NotImplementedException();
    public override unsafe void ArRecordingConfig_getMp4DatasetUri(ArSession session, ArRecordingConfig config, out sbyte* outMp4DatasetUri) => throw new NotImplementedException();
    public override unsafe void ArRecordingConfig_setMp4DatasetUri(ArSession session, ArRecordingConfig config, sbyte* mp4DatasetUri) => throw new NotImplementedException();
    public override void ArRecordingConfig_getAutoStopOnPause(ArSession session, ArRecordingConfig config, out int outConfigEnabled) => throw new NotImplementedException();
    public override void ArRecordingConfig_setAutoStopOnPause(ArSession session, ArRecordingConfig config, int configEnabled) => throw new NotImplementedException();
    public override void ArRecordingConfig_getRecordingRotation(ArSession session, ArRecordingConfig config, out int outRecordingRotation) => throw new NotImplementedException();
    public override void ArRecordingConfig_setRecordingRotation(ArSession session, ArRecordingConfig config, int recordingRotation) => throw new NotImplementedException();
    public override void ArRecordingConfig_addTrack(ArSession session, ArRecordingConfig config, ArTrack track) => throw new NotImplementedException();
    public override void ArTrack_create(ArSession session, out ArTrack outTrack) => throw new NotImplementedException();
    public override void ArTrack_setId(ArSession session, ArTrack track, in Guid trackIdUuid16) => throw new NotImplementedException();
    public override unsafe void ArTrack_setMetadata(ArSession session, ArTrack track, byte* trackMetadataBuffer, ulong trackMetadataBufferSize) => throw new NotImplementedException();
    public override unsafe void ArTrack_setMimeType(ArSession session, ArTrack track, sbyte* mimeType) => throw new NotImplementedException();
    public override void ArTrack_destroy(ArTrack track) => throw new NotImplementedException();
    public override unsafe void ArHostCloudAnchorFuture_acquireResultCloudAnchorId(ArSession session, ArHostCloudAnchorFuture future, out sbyte* outCloudAnchorId) => throw new NotImplementedException();
    public override void ArHostCloudAnchorFuture_getResultCloudAnchorState(ArSession session, ArHostCloudAnchorFuture future, out ArCloudAnchorState outCloudAnchorState) => throw new NotImplementedException();
    public override void ArResolveCloudAnchorFuture_acquireResultAnchor(ArSession session, ArResolveCloudAnchorFuture future, out ArAnchor outAnchor) => throw new NotImplementedException();
    public override void ArResolveCloudAnchorFuture_getResultCloudAnchorState(ArSession session, ArResolveCloudAnchorFuture future, out ArCloudAnchorState outCloudAnchorState) => throw new NotImplementedException();
    public override unsafe ArStatus ArFrame_recordTrackData(ArSession session, ArFrame frame, in Guid trackIdUuid16, void* payload, ulong payloadSize) => throw new NotImplementedException();
    public override void ArFrame_create(ArSession session, out ArFrame outFrame) => throw new NotImplementedException();
    public override void ArFrame_destroy(ArFrame frame) => throw new NotImplementedException();
    public override void ArFrame_getDisplayGeometryChanged(ArSession session, ArFrame frame, out int outGeometryChanged) => throw new NotImplementedException();
    public override void ArFrame_getTimestamp(ArSession session, ArFrame frame, out long outTimestampNs) => throw new NotImplementedException();
    public override void ArFrame_getAndroidSensorPose(ArSession session, ArFrame frame, ArPose outPose) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.7.0. Please see function documentation.")]
    public override unsafe void ArFrame_transformDisplayUvCoords(ArSession session, ArFrame frame, int numElements, float* uvsIn, float* uvsOut) => throw new NotImplementedException();
    public override unsafe void ArFrame_transformCoordinates2d(ArSession session, ArFrame frame, ArCoordinates2dType inputCoordinates, int numberOfVertices, float* vertices2d, ArCoordinates2dType outputCoordinates, float* outVertices2d) => throw new NotImplementedException();
    public override unsafe void ArFrame_transformCoordinates3d(ArSession session, ArFrame frame, ArCoordinates2dType inputCoordinates, int numberOfVertices, float* vertices2d, ArCoordinates3dType outputCoordinates, float* outVertices3d) => throw new NotImplementedException();
    public override void ArFrame_hitTest(ArSession session, ArFrame frame, float pixelX, float pixelY, ArHitResultList hitResultList) => throw new NotImplementedException();
    public override void ArFrame_hitTestInstantPlacement(ArSession session, ArFrame frame, float pixelX, float pixelY, float approximateDistanceMeters, ArHitResultList hitResultList) => throw new NotImplementedException();
    public override unsafe void ArFrame_hitTestRay(ArSession session, ArFrame frame, float* rayOrigin3, float* rayDirection3, ArHitResultList hitResultList) => throw new NotImplementedException();
    public override void ArFrame_getLightEstimate(ArSession session, ArFrame frame, ArLightEstimate outLightEstimate) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquirePointCloud(ArSession session, ArFrame frame, out ArPointCloud outPointCloud) => throw new NotImplementedException();
    public override void ArFrame_acquireCamera(ArSession session, ArFrame frame, out ArCamera outCamera) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireImageMetadata(ArSession session, ArFrame frame, out ArImageMetadata outMetadata) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireCameraImage(ArSession session, ArFrame frame, out ArImage outImage) => throw new NotImplementedException();
    public override void ArFrame_getUpdatedAnchors(ArSession session, ArFrame frame, ArAnchorList outAnchorList) => throw new NotImplementedException();
    public override void ArFrame_getUpdatedTrackables(ArSession session, ArFrame frame, ArTrackableType filterType, ArTrackableList outTrackableList) => throw new NotImplementedException();
    public override void ArFrame_getUpdatedTrackData(ArSession session, ArFrame frame, in Guid trackIdUuid16, ArTrackDataList outTrackDataList) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public override ArStatus ArFrame_acquireDepthImage(ArSession session, ArFrame frame, out ArImage outDepthImage) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireDepthImage16Bits(ArSession session, ArFrame frame, out ArImage outDepthImage) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireDepthImageMeters(ArSession session, ArFrame frame, out ArImage outDepthImage) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.31.0. Please use ArFrame_acquireRawDepthImage16Bits instead, which expands the depth range from 8191mm to 65535mm. This deprecated version may be slower than ArFrame_acquireRawDepthImage16Bits due to the clearing of the top 3 bits per pixel.")]
    public override ArStatus ArFrame_acquireRawDepthImage(ArSession session, ArFrame frame, out ArImage outDepthImage) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireRawDepthImage16Bits(ArSession session, ArFrame frame, out ArImage outDepthImage) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireRawDepthImageMeters(ArSession session, ArFrame frame, out ArImage outDepthImage) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireRawDepthConfidenceImage(ArSession session, ArFrame frame, out ArImage outConfidenceImage) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireSemanticImage(ArSession session, ArFrame frame, out ArImage outSemanticImage) => throw new NotImplementedException();
    public override ArStatus ArFrame_acquireSemanticConfidenceImage(ArSession session, ArFrame frame, out ArImage outSemanticConfidenceImage) => throw new NotImplementedException();
    public override ArStatus ArFrame_getSemanticLabelFraction(ArSession session, ArFrame frame, ArSemanticLabel queryLabel, out float outFraction) => throw new NotImplementedException();
    public override unsafe ArStatus ArFrame_getHardwareBuffer(ArSession session, ArFrame frame, out void* outHardwareBuffer) => throw new NotImplementedException();
    public override void ArFrame_getCameraTextureName(ArSession session, ArFrame frame, out uint outTextureId) => throw new NotImplementedException();
    public override unsafe void ArPose_create(ArSession session, float* poseRaw, out ArPose outPose) => throw new NotImplementedException();
    public override void ArPose_destroy(ArPose pose) => throw new NotImplementedException();
    public override unsafe void ArPose_getPoseRaw(ArSession session, ArPose pose, float* outPoseRaw7) => throw new NotImplementedException();
    public override unsafe void ArPose_getMatrix(ArSession session, ArPose pose, float* outMatrixColMajor4x4) => throw new NotImplementedException();
    public override void ArCamera_getPose(ArSession session, ArCamera camera, ArPose outPose) => throw new NotImplementedException();
    public override void ArCamera_getDisplayOrientedPose(ArSession session, ArCamera camera, ArPose outPose) => throw new NotImplementedException();
    public override unsafe void ArCamera_getViewMatrix(ArSession session, ArCamera camera, float* outColMajor4x4) => throw new NotImplementedException();
    public override void ArCamera_getTrackingState(ArSession session, ArCamera camera, out ArTrackingState outTrackingState) => throw new NotImplementedException();
    public override void ArCamera_getTrackingFailureReason(ArSession session, ArCamera camera, out ArTrackingFailureReason outTrackingFailureReason) => throw new NotImplementedException();
    public override unsafe void ArCamera_getProjectionMatrix(ArSession session, ArCamera camera, float near, float far, float* destColMajor4x4) => throw new NotImplementedException();
    public override void ArCamera_getImageIntrinsics(ArSession session, ArCamera camera, ArCameraIntrinsics outCameraIntrinsics) => throw new NotImplementedException();
    public override void ArCamera_getTextureIntrinsics(ArSession session, ArCamera camera, ArCameraIntrinsics outCameraIntrinsics) => throw new NotImplementedException();
    public override void ArCamera_release(ArCamera camera) => throw new NotImplementedException();
    public override void ArCameraIntrinsics_create(ArSession session, out ArCameraIntrinsics outCameraIntrinsics) => throw new NotImplementedException();
    public override void ArCameraIntrinsics_getFocalLength(ArSession session, ArCameraIntrinsics intrinsics, out float outFx, out float outFy) => throw new NotImplementedException();
    public override void ArCameraIntrinsics_getPrincipalPoint(ArSession session, ArCameraIntrinsics intrinsics, out float outCx, out float outCy) => throw new NotImplementedException();
    public override void ArCameraIntrinsics_getImageDimensions(ArSession session, ArCameraIntrinsics intrinsics, out int outWidth, out int outHeight) => throw new NotImplementedException();
    public override void ArCameraIntrinsics_destroy(ArCameraIntrinsics cameraIntrinsics) => throw new NotImplementedException();
    public override void ArTrackData_getFrameTimestamp(ArSession session, ArTrackData trackData, out long outTimestampNs) => throw new NotImplementedException();
    public override unsafe void ArTrackData_getData(ArSession session, ArTrackData trackData, out byte* outData, out int outSize) => throw new NotImplementedException();
    public override void ArTrackData_release(ArTrackData trackData) => throw new NotImplementedException();
    public override void ArTrackDataList_create(ArSession session, out ArTrackDataList outTrackDataList) => throw new NotImplementedException();
    public override void ArTrackDataList_destroy(ArTrackDataList trackDataList) => throw new NotImplementedException();
    public override void ArTrackDataList_getSize(ArSession session, ArTrackDataList trackDataList, out int outSize) => throw new NotImplementedException();
    public override void ArTrackDataList_acquireItem(ArSession session, ArTrackDataList trackDataList, int index, out ArTrackData outTrackData) => throw new NotImplementedException();
    public override void ArMesh_release(ArMesh mesh) => throw new NotImplementedException();
    public override void ArMesh_getVertexListSize(ArSession session, ArMesh mesh, out int outNumVertices) => throw new NotImplementedException();
    public override unsafe void ArMesh_getVertexList(ArSession session, ArMesh mesh, out float* outVertexPositionsXyz) => throw new NotImplementedException();
    public override void ArMesh_getIndexListSize(ArSession session, ArMesh mesh, out int outNumIndices) => throw new NotImplementedException();
    public override unsafe void ArMesh_getIndexList(ArSession session, ArMesh mesh, out uint* outIndices) => throw new NotImplementedException();
    public override void ArPointCloud_getNumberOfPoints(ArSession session, ArPointCloud pointCloud, out int outNumberOfPoints) => throw new NotImplementedException();
    public override unsafe void ArPointCloud_getData(ArSession session, ArPointCloud pointCloud, out float* outPointCloudData) => throw new NotImplementedException();
    public override unsafe void ArPointCloud_getPointIds(ArSession session, ArPointCloud pointCloud, out int* outPointIds) => throw new NotImplementedException();
    public override void ArPointCloud_getTimestamp(ArSession session, ArPointCloud pointCloud, out long outTimestampNs) => throw new NotImplementedException();
    public override void ArPointCloud_release(ArPointCloud pointCloud) => throw new NotImplementedException();
    public override void ArImageMetadata_release(ArImageMetadata metadata) => throw new NotImplementedException();
    public override unsafe void ArImageMetadata_getAllKeys(ArSession session, ArImageMetadata imageMetadata, out int outNumberOfTags, out uint* outTags) => throw new NotImplementedException();
    public override ArStatus ArImageMetadata_getConstEntry(ArSession session, ArImageMetadata imageMetadata, uint tag, out ArImageMetadata_const_entry outMetadataEntry) => throw new NotImplementedException();
    public override void ArImage_getWidth(ArSession session, ArImage image, out int outWidth) => throw new NotImplementedException();
    public override void ArImage_getHeight(ArSession session, ArImage image, out int outHeight) => throw new NotImplementedException();
    public override void ArImage_getTimestamp(ArSession session, ArImage image, out long outTimestampNs) => throw new NotImplementedException();
    public override void ArImage_getFormat(ArSession session, ArImage image, out ArImageFormat outFormat) => throw new NotImplementedException();
    public override void ArImage_getNumberOfPlanes(ArSession session, ArImage image, out int outNumPlanes) => throw new NotImplementedException();
    public override void ArImage_getPlanePixelStride(ArSession session, ArImage image, int planeIndex, out int outPixelStride) => throw new NotImplementedException();
    public override void ArImage_getPlaneRowStride(ArSession session, ArImage image, int planeIndex, out int outRowStride) => throw new NotImplementedException();
    public override unsafe void ArImage_getPlaneData(ArSession session, ArImage image, int planeIndex, out byte* outData, out int outDataLength) => throw new NotImplementedException();
    public override void ArImage_release(ArImage image) => throw new NotImplementedException();
    public override void ArLightEstimate_create(ArSession session, out ArLightEstimate outLightEstimate) => throw new NotImplementedException();
    public override void ArLightEstimate_destroy(ArLightEstimate lightEstimate) => throw new NotImplementedException();
    public override void ArLightEstimate_getState(ArSession session, ArLightEstimate lightEstimate, out ArLightEstimateState outLightEstimateState) => throw new NotImplementedException();
    public override void ArLightEstimate_getPixelIntensity(ArSession session, ArLightEstimate lightEstimate, out float outPixelIntensity) => throw new NotImplementedException();
    public override unsafe void ArLightEstimate_getColorCorrection(ArSession session, ArLightEstimate lightEstimate, float* outColorCorrection4) => throw new NotImplementedException();
    public override void ArLightEstimate_getTimestamp(ArSession session, ArLightEstimate lightEstimate, out long outTimestampNs) => throw new NotImplementedException();
    public override unsafe void ArLightEstimate_getEnvironmentalHdrMainLightDirection(ArSession session, ArLightEstimate lightEstimate, float* outDirection3) => throw new NotImplementedException();
    public override unsafe void ArLightEstimate_getEnvironmentalHdrMainLightIntensity(ArSession session, ArLightEstimate lightEstimate, float* outIntensity3) => throw new NotImplementedException();
    public override unsafe void ArLightEstimate_getEnvironmentalHdrAmbientSphericalHarmonics(ArSession session, ArLightEstimate lightEstimate, float* outCoefficients27) => throw new NotImplementedException();
    public override void ArLightEstimate_acquireEnvironmentalHdrCubemap(ArSession session, ArLightEstimate lightEstimate, out ArImageCubemap outTextures6) => throw new NotImplementedException();
    public override void ArAnchorList_create(ArSession session, out ArAnchorList outAnchorList) => throw new NotImplementedException();
    public override void ArAnchorList_destroy(ArAnchorList anchorList) => throw new NotImplementedException();
    public override void ArAnchorList_getSize(ArSession session, ArAnchorList anchorList, out int outSize) => throw new NotImplementedException();
    public override void ArAnchorList_acquireItem(ArSession session, ArAnchorList anchorList, int index, out ArAnchor outAnchor) => throw new NotImplementedException();
    public override void ArAnchor_getPose(ArSession session, ArAnchor anchor, ArPose outPose) => throw new NotImplementedException();
    public override void ArAnchor_getTrackingState(ArSession session, ArAnchor anchor, out ArTrackingState outTrackingState) => throw new NotImplementedException();
    public override void ArAnchor_detach(ArSession session, ArAnchor anchor) => throw new NotImplementedException();
    public override void ArAnchor_release(ArAnchor anchor) => throw new NotImplementedException();
    [Obsolete("For anchors hosted using ArSession_hostCloudAnchorAsync, the cloud anchor ID can be obtained from the callback or future object. This function will always return the empty string except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public override unsafe void ArAnchor_acquireCloudAnchorId(ArSession session, ArAnchor anchor, out sbyte* outCloudAnchorId) => throw new NotImplementedException();
    [Obsolete("For anchors hosted or resolved using async cloud anchor APIs, the state can be obtained from the callback or future object. This function will always return AR_CLOUD_ANCHOR_STATE_NONE except for anchors created using the deprecated functions ArSession_resolveAndAcquireNewCloudAnchor, ArSession_hostAndAcquireNewCloudAnchor, and ArSession_hostAndAcquireNewCloudAnchorWithTtl.")]
    public override void ArAnchor_getCloudAnchorState(ArSession session, ArAnchor anchor, out ArCloudAnchorState outState) => throw new NotImplementedException();
    [Obsolete("For anchors resolved using async terrain anchor APIs, the state can be obtained from the callback or future object.")]
    public override void ArAnchor_getTerrainAnchorState(ArSession session, ArAnchor anchor, out ArTerrainAnchorState outState) => throw new NotImplementedException();
    public override void ArTrackableList_create(ArSession session, out ArTrackableList outTrackableList) => throw new NotImplementedException();
    public override void ArTrackableList_destroy(ArTrackableList trackableList) => throw new NotImplementedException();
    public override void ArTrackableList_getSize(ArSession session, ArTrackableList trackableList, out int outSize) => throw new NotImplementedException();
    public override void ArTrackableList_acquireItem(ArSession session, ArTrackableList trackableList, int index, out ArTrackable outTrackable) => throw new NotImplementedException();
    public override void ArTrackable_release(ArTrackable trackable) => throw new NotImplementedException();
    public override void ArTrackable_getType(ArSession session, ArTrackable trackable, out ArTrackableType outTrackableType) => throw new NotImplementedException();
    public override void ArTrackable_getTrackingState(ArSession session, ArTrackable trackable, out ArTrackingState outTrackingState) => throw new NotImplementedException();
    public override ArStatus ArTrackable_acquireNewAnchor(ArSession session, ArTrackable trackable, ArPose pose, out ArAnchor outAnchor) => throw new NotImplementedException();
    public override void ArTrackable_getAnchors(ArSession session, ArTrackable trackable, ArAnchorList outAnchorList) => throw new NotImplementedException();
    public override void ArPlane_acquireSubsumedBy(ArSession session, ArPlane plane, out ArPlane outSubsumedBy) => throw new NotImplementedException();
    public override void ArPlane_getType(ArSession session, ArPlane plane, out ArPlaneType outPlaneType) => throw new NotImplementedException();
    public override void ArPlane_getCenterPose(ArSession session, ArPlane plane, ArPose outPose) => throw new NotImplementedException();
    public override void ArPlane_getExtentX(ArSession session, ArPlane plane, out float outExtentX) => throw new NotImplementedException();
    public override void ArPlane_getExtentZ(ArSession session, ArPlane plane, out float outExtentZ) => throw new NotImplementedException();
    public override void ArPlane_getPolygonSize(ArSession session, ArPlane plane, out int outPolygonSize) => throw new NotImplementedException();
    public override unsafe void ArPlane_getPolygon(ArSession session, ArPlane plane, float* outPolygonXz) => throw new NotImplementedException();
    public override void ArPlane_isPoseInExtents(ArSession session, ArPlane plane, ArPose pose, out int outPoseInExtents) => throw new NotImplementedException();
    public override void ArPlane_isPoseInPolygon(ArSession session, ArPlane plane, ArPose pose, out int outPoseInPolygon) => throw new NotImplementedException();
    public override void ArPoint_getPose(ArSession session, ArPoint point, ArPose outPose) => throw new NotImplementedException();
    public override void ArPoint_getOrientationMode(ArSession session, ArPoint point, out ArPointOrientationMode outOrientationMode) => throw new NotImplementedException();
    public override void ArInstantPlacementPoint_getPose(ArSession session, ArInstantPlacementPoint instantPlacementPoint, ArPose outPose) => throw new NotImplementedException();
    public override void ArInstantPlacementPoint_getTrackingMethod(ArSession session, ArInstantPlacementPoint instantPlacementPoint, out ArInstantPlacementPointTrackingMethod outTrackingMethod) => throw new NotImplementedException();
    public override void ArAugmentedImage_getCenterPose(ArSession session, ArAugmentedImage augmentedImage, ArPose outPose) => throw new NotImplementedException();
    public override void ArAugmentedImage_getExtentX(ArSession session, ArAugmentedImage augmentedImage, out float outExtentX) => throw new NotImplementedException();
    public override void ArAugmentedImage_getExtentZ(ArSession session, ArAugmentedImage augmentedImage, out float outExtentZ) => throw new NotImplementedException();
    public override void ArAugmentedImage_getIndex(ArSession session, ArAugmentedImage augmentedImage, out int outIndex) => throw new NotImplementedException();
    public override unsafe void ArAugmentedImage_acquireName(ArSession session, ArAugmentedImage augmentedImage, out sbyte* outAugmentedImageName) => throw new NotImplementedException();
    public override void ArAugmentedImage_getTrackingMethod(ArSession session, ArAugmentedImage image, out ArAugmentedImageTrackingMethod outTrackingMethod) => throw new NotImplementedException();
    public override unsafe void ArAugmentedFace_getMeshVertices(ArSession session, ArAugmentedFace face, out float* outVertices, out int outNumberOfVertices) => throw new NotImplementedException();
    public override unsafe void ArAugmentedFace_getMeshNormals(ArSession session, ArAugmentedFace face, out float* outNormals, out int outNumberOfNormals) => throw new NotImplementedException();
    public override unsafe void ArAugmentedFace_getMeshTextureCoordinates(ArSession session, ArAugmentedFace face, out float* outTextureCoordinates, out int outNumberOfTextureCoordinates) => throw new NotImplementedException();
    public override unsafe void ArAugmentedFace_getMeshTriangleIndices(ArSession session, ArAugmentedFace face, out ushort* outTriangleIndices, out int outNumberOfTriangles) => throw new NotImplementedException();
    public override void ArAugmentedFace_getRegionPose(ArSession session, ArAugmentedFace face, ArAugmentedFaceRegionType regionType, ArPose outPose) => throw new NotImplementedException();
    public override void ArAugmentedFace_getCenterPose(ArSession session, ArAugmentedFace face, ArPose outPose) => throw new NotImplementedException();
    public override void ArAugmentedImageDatabase_create(ArSession session, out ArAugmentedImageDatabase outAugmentedImageDatabase) => throw new NotImplementedException();
    public override unsafe ArStatus ArAugmentedImageDatabase_deserialize(ArSession session, byte* databaseRawBytes, long databaseRawBytesSize, out ArAugmentedImageDatabase outAugmentedImageDatabase) => throw new NotImplementedException();
    public override unsafe void ArAugmentedImageDatabase_serialize(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, out byte* outImageDatabaseRawBytes, out long outImageDatabaseRawBytesSize) => throw new NotImplementedException();
    public override unsafe ArStatus ArAugmentedImageDatabase_addImage(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, out int outIndex) => throw new NotImplementedException();
    public override unsafe ArStatus ArAugmentedImageDatabase_addImageWithPhysicalSize(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, float imageWidthInMeters, out int outIndex) => throw new NotImplementedException();
    public override void ArAugmentedImageDatabase_getNumImages(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, out int outNumberOfImages) => throw new NotImplementedException();
    public override void ArAugmentedImageDatabase_destroy(ArAugmentedImageDatabase augmentedImageDatabase) => throw new NotImplementedException();
    public override void ArHitResultList_create(ArSession session, out ArHitResultList outHitResultList) => throw new NotImplementedException();
    public override void ArHitResultList_destroy(ArHitResultList hitResultList) => throw new NotImplementedException();
    public override void ArHitResultList_getSize(ArSession session, ArHitResultList hitResultList, out int outSize) => throw new NotImplementedException();
    public override void ArHitResultList_getItem(ArSession session, ArHitResultList hitResultList, int index, ArHitResult outHitResult) => throw new NotImplementedException();
    public override void ArHitResult_create(ArSession session, out ArHitResult outHitResult) => throw new NotImplementedException();
    public override void ArHitResult_destroy(ArHitResult hitResult) => throw new NotImplementedException();
    public override void ArHitResult_getDistance(ArSession session, ArHitResult hitResult, out float outDistance) => throw new NotImplementedException();
    public override void ArHitResult_getHitPose(ArSession session, ArHitResult hitResult, ArPose outPose) => throw new NotImplementedException();
    public override void ArHitResult_acquireTrackable(ArSession session, ArHitResult hitResult, out ArTrackable outTrackable) => throw new NotImplementedException();
    public override ArStatus ArHitResult_acquireNewAnchor(ArSession session, ArHitResult hitResult, out ArAnchor outAnchor) => throw new NotImplementedException();
    public override unsafe void ArString_release(sbyte* str) => throw new NotImplementedException();
    public override unsafe void ArByteArray_release(byte* byteArray) => throw new NotImplementedException();
    public override void ArEarth_getEarthState(ArSession session, ArEarth earth, out ArEarthState outState) => throw new NotImplementedException();
    public override void ArEarth_getCameraGeospatialPose(ArSession session, ArEarth earth, ArGeospatialPose outCameraGeospatialPose) => throw new NotImplementedException();
    public override ArStatus ArEarth_getGeospatialPose(ArSession session, ArEarth earth, ArPose pose, ArGeospatialPose outGeospatialPose) => throw new NotImplementedException();
    public override unsafe ArStatus ArEarth_getPose(ArSession session, ArEarth earth, double latitude, double longitude, double altitude, float* eusQuaternion4, ArPose outPose) => throw new NotImplementedException();
    public override unsafe ArStatus ArEarth_acquireNewAnchor(ArSession session, ArEarth earth, double latitude, double longitude, double altitude, float* eusQuaternion4, out ArAnchor outAnchor) => throw new NotImplementedException();
    [Obsolete("Use ArEarth_resolveAnchorOnTerrainAsync instead.")]
    public override unsafe ArStatus ArEarth_resolveAndAcquireNewAnchorOnTerrain(ArSession session, ArEarth earth, double latitude, double longitude, double altitudeAboveTerrain, float* eusQuaternion4, out ArAnchor outAnchor) => throw new NotImplementedException();
    public override unsafe ArStatus ArEarth_resolveAnchorOnTerrainAsync(ArSession session, ArEarth earth, double latitude, double longitude, double altitudeAboveTerrain, float* eusQuaternion4, void* context, ArResolveAnchorOnTerrainCallback callback, out ArResolveAnchorOnTerrainFuture outFuture) => throw new NotImplementedException();
    public override unsafe ArStatus ArEarth_resolveAnchorOnRooftopAsync(ArSession session, ArEarth earth, double latitude, double longitude, double altitudeAboveRooftop, float* eusQuaternion4, void* context, ArResolveAnchorOnRooftopCallback callback, out ArResolveAnchorOnRooftopFuture outFuture) => throw new NotImplementedException();
    public override void ArResolveAnchorOnTerrainFuture_acquireResultAnchor(ArSession session, ArResolveAnchorOnTerrainFuture future, out ArAnchor outAnchor) => throw new NotImplementedException();
    public override void ArResolveAnchorOnTerrainFuture_getResultTerrainAnchorState(ArSession session, ArResolveAnchorOnTerrainFuture future, out ArTerrainAnchorState outTerrainAnchorState) => throw new NotImplementedException();
    public override void ArResolveAnchorOnRooftopFuture_acquireResultAnchor(ArSession session, ArResolveAnchorOnRooftopFuture future, out ArAnchor outAnchor) => throw new NotImplementedException();
    public override void ArResolveAnchorOnRooftopFuture_getResultRooftopAnchorState(ArSession session, ArResolveAnchorOnRooftopFuture future, out ArRooftopAnchorState outRooftopAnchorState) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.37. Use ArFuture_getState instead.")]
    public override void ArVpsAvailabilityFuture_getState(ArSession session, ArVpsAvailabilityFuture future, out ArFutureState outState) => throw new NotImplementedException();
    public override void ArVpsAvailabilityFuture_getResult(ArSession session, ArVpsAvailabilityFuture future, out ArVpsAvailability outResultAvailability) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.37. Use ArFuture_cancel instead.")]
    public override void ArVpsAvailabilityFuture_cancel(ArSession session, ArVpsAvailabilityFuture future, out int outWasCancelled) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.37. Use ArFuture_release instead.")]
    public override void ArVpsAvailabilityFuture_release(ArVpsAvailabilityFuture future) => throw new NotImplementedException();
    public override void ArGeospatialPose_create(ArSession session, out ArGeospatialPose outPose) => throw new NotImplementedException();
    public override void ArGeospatialPose_destroy(ArGeospatialPose pose) => throw new NotImplementedException();
    public override void ArGeospatialPose_getLatitudeLongitude(ArSession session, ArGeospatialPose geospatialPose, out double outLatitudeDegrees, out double outLongitudeDegrees) => throw new NotImplementedException();
    public override void ArGeospatialPose_getHorizontalAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outHorizontalAccuracyMeters) => throw new NotImplementedException();
    public override void ArGeospatialPose_getAltitude(ArSession session, ArGeospatialPose geospatialPose, out double outAltitudeMeters) => throw new NotImplementedException();
    public override void ArGeospatialPose_getVerticalAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outVerticalAccuracyMeters) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getEastUpSouthQuaternion instead.")]
    public override void ArGeospatialPose_getHeading(ArSession session, ArGeospatialPose geospatialPose, out double outHeadingDegrees) => throw new NotImplementedException();
    [Obsolete("Deprecated in release 1.35.0. Please use ArGeospatialPose_getOrientationYawAccuracy instead.")]
    public override void ArGeospatialPose_getHeadingAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outHeadingAccuracyDegrees) => throw new NotImplementedException();
    public override unsafe void ArGeospatialPose_getEastUpSouthQuaternion(ArSession session, ArGeospatialPose geospatialPose, float* outQuaternion4) => throw new NotImplementedException();
    public override void ArGeospatialPose_getOrientationYawAccuracy(ArSession session, ArGeospatialPose geospatialPose, out double outOrientationYawAccuracyDegrees) => throw new NotImplementedException();
    public override void ArStreetscapeGeometry_getMeshPose(ArSession session, ArStreetscapeGeometry streetscapeGeometry, ArPose outPose) => throw new NotImplementedException();
    public override void ArStreetscapeGeometry_getType(ArSession session, ArStreetscapeGeometry streetscapeGeometry, out ArStreetscapeGeometryType outType) => throw new NotImplementedException();
    public override void ArStreetscapeGeometry_getQuality(ArSession session, ArStreetscapeGeometry streetscapeGeometry, out ArStreetscapeGeometryQuality outQuality) => throw new NotImplementedException();
    public override void ArStreetscapeGeometry_acquireMesh(ArSession session, ArStreetscapeGeometry streetscapeGeometry, out ArMesh outMesh) => throw new NotImplementedException();
  }
}
