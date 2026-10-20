using System;
using System.Runtime.InteropServices;

namespace Mekin.ArCore.Interop {
  public static class CApi {
    [DllImport("arcore_c_api")]
    public static unsafe extern void ArCoreApk_checkAvailability(void* env, void* context, out ArAvailability outAvailability);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArCoreApk_requestInstall(void* env, void* applicationActivity, int userRequestedInstall, out ArInstallStatus outInstallStatus);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArCoreApk_requestInstallCustom(void* env, void* applicationActivity, int userRequestedInstall, ArInstallBehavior installBehavior, ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArSession_create(void* env, void* context, out ArSession outSessionPointer);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArSession_createWithFeatures(void* env, void* context, ArSessionFeature* features, out ArSession outSessionPointer);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_destroy(ArSession session);

    [Obsolete("Deprecated in release 1.2.0. Please see function documentation")]
    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_checkSupported(ArSession session, ArConfig config);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_configure(ArSession session, ArConfig config);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_getConfig(ArSession session, ArConfig outConfig);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_resume(ArSession session);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_pause(ArSession session);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArSession_setCameraTextureNames(ArSession session, int numberOfTextures, uint* textureIds);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_setCameraTextureName(ArSession session, uint textureId);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_setDisplayGeometry(ArSession session, int rotation, int width, int height);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_update(ArSession session, ArFrame outFrame);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_acquireNewAnchor(ArSession session, ArPose pose, out ArAnchor outAnchor);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_getAllAnchors(ArSession session, ArAnchorList outAnchorList);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_getAllTrackables(ArSession session, ArTrackableType filterType, ArTrackableList outTrackableList);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_estimateFeatureMapQualityForHosting(ArSession session, ArPose pose, out ArFeatureMapQuality outFeatureMapQuality);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_hostAndAcquireNewCloudAnchor(ArSession session, ArAnchor anchor, out ArAnchor outCloudAnchor);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArSession_resolveAndAcquireNewCloudAnchor(ArSession session, sbyte* cloudAnchorId, out ArAnchor outCloudAnchor);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_hostAndAcquireNewCloudAnchorWithTtl(ArSession session, ArAnchor anchor, int ttlDays, out ArAnchor outCloudAnchor);

    [Obsolete("Deprecated in release 1.11.0. Please see function documentation.")]
    [DllImport("arcore_c_api")]
    public static extern void ArSession_getSupportedCameraConfigs(ArSession session, ArCameraConfigList list);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_setCameraConfig(ArSession session, ArCameraConfig cameraConfig);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_getCameraConfig(ArSession session, ArCameraConfig outCameraConfig);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_getSupportedCameraConfigsWithFilter(ArSession session, ArCameraConfigFilter filter, ArCameraConfigList list);

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArSession_setPlaybackDataset(ArSession session, sbyte* mp4DatasetFilePath);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArSession_setPlaybackDatasetUri(ArSession session, sbyte* mp4DatasetUri);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_getPlaybackStatus(ArSession session, out ArPlaybackStatus outPlaybackStatus);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_startRecording(ArSession session, ArRecordingConfig recordingConfig);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArSession_stopRecording(ArSession session);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_getRecordingStatus(ArSession session, out ArRecordingStatus outRecordingStatus);

    [DllImport("arcore_c_api")]
    public static extern void ArSession_isDepthModeSupported(ArSession session, ArDepthMode depthMode, out int outIsSupported);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_create(ArSession session, out ArConfig outConfig);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_destroy(ArConfig config);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getLightEstimationMode(ArSession session, ArConfig config, out ArLightEstimationMode lightEstimationMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setLightEstimationMode(ArSession session, ArConfig config, ArLightEstimationMode lightEstimationMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getPlaneFindingMode(ArSession session, ArConfig config, out ArPlaneFindingMode planeFindingMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setPlaneFindingMode(ArSession session, ArConfig config, ArPlaneFindingMode planeFindingMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getUpdateMode(ArSession session, ArConfig config, out ArUpdateMode updateMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setUpdateMode(ArSession session, ArConfig config, ArUpdateMode updateMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getCloudAnchorMode(ArSession session, ArConfig config, out ArCloudAnchorMode outCloudAnchorMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setCloudAnchorMode(ArSession session, ArConfig config, ArCloudAnchorMode cloudAnchorMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setAugmentedImageDatabase(ArSession session, ArConfig config, ArAugmentedImageDatabase augmentedImageDatabase);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getAugmentedImageDatabase(ArSession session, ArConfig config, ArAugmentedImageDatabase outAugmentedImageDatabase);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getAugmentedFaceMode(ArSession session, ArConfig config, out ArAugmentedFaceMode augmentedFaceMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setAugmentedFaceMode(ArSession session, ArConfig config, ArAugmentedFaceMode augmentedFaceMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setFocusMode(ArSession session, ArConfig config, ArFocusMode focusMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getFocusMode(ArSession session, ArConfig config, out ArFocusMode focusMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getDepthMode(ArSession session, ArConfig config, out ArDepthMode outDepthMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setDepthMode(ArSession session, ArConfig config, ArDepthMode mode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_setInstantPlacementMode(ArSession session, ArConfig config, ArInstantPlacementMode instantPlacementMode);

    [DllImport("arcore_c_api")]
    public static extern void ArConfig_getInstantPlacementMode(ArSession session, ArConfig config, out ArInstantPlacementMode instantPlacementMode);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigList_create(ArSession session, out ArCameraConfigList outList);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigList_destroy(ArCameraConfigList list);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigList_getSize(ArSession session, ArCameraConfigList list, out int outSize);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigList_getItem(ArSession session, ArCameraConfigList list, int index, ArCameraConfig outCameraConfig);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfig_create(ArSession session, out ArCameraConfig outCameraConfig);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfig_destroy(ArCameraConfig cameraConfig);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfig_getImageDimensions(ArSession session, ArCameraConfig cameraConfig, out int outWidth, out int outHeight);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfig_getTextureDimensions(ArSession session, ArCameraConfig cameraConfig, out int outWidth, out int outHeight);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfig_getFpsRange(ArSession session, ArCameraConfig cameraConfig, out int outMinFps, out int outMaxFps);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfig_getDepthSensorUsage(ArSession session, ArCameraConfig cameraConfig, out uint outDepthSensorUsage);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArCameraConfig_getCameraId(ArSession session, ArCameraConfig cameraConfig, out sbyte* outCameraId);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfig_getFacingDirection(ArSession session, ArCameraConfig cameraConfig, out ArCameraConfigFacingDirection outFacing);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfig_getStereoCameraUsage(ArSession session, ArCameraConfig cameraConfig, out ArCameraConfigStereoCameraUsage outStereoCameraUsage);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_create(ArSession session, out ArCameraConfigFilter outFilter);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_destroy(ArCameraConfigFilter filter);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_setTargetFps(ArSession session, ArCameraConfigFilter filter, uint fpsFilters);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_getTargetFps(ArSession session, ArCameraConfigFilter filter, out uint outFpsFilters);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_setDepthSensorUsage(ArSession session, ArCameraConfigFilter filter, uint depthSensorUsageFilters);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_getDepthSensorUsage(ArSession session, ArCameraConfigFilter filter, out uint outDepthSensorUsage);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_setStereoCameraUsage(ArSession session, ArCameraConfigFilter filter, uint stereoCameraUsageFilters);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_getStereoCameraUsage(ArSession session, ArCameraConfigFilter filter, out uint outStereoCameraUsage);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_setFacingDirection(ArSession session, ArCameraConfigFilter filter, ArCameraConfigFacingDirection facingDirectionFilter);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraConfigFilter_getFacingDirection(ArSession session, ArCameraConfigFilter filter, out ArCameraConfigFacingDirection outFacingDirectionFilter);

    [DllImport("arcore_c_api")]
    public static extern void ArRecordingConfig_create(ArSession session, out ArRecordingConfig outConfig);

    [DllImport("arcore_c_api")]
    public static extern void ArRecordingConfig_destroy(ArRecordingConfig config);

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    [DllImport("arcore_c_api")]
    public static unsafe extern void ArRecordingConfig_getMp4DatasetFilePath(ArSession session, ArRecordingConfig config, out sbyte* outMp4DatasetFilePath);

    [Obsolete("Deprecated in release 1.26.0. Please see function documentation")]
    [DllImport("arcore_c_api")]
    public static unsafe extern void ArRecordingConfig_setMp4DatasetFilePath(ArSession session, ArRecordingConfig config, sbyte* mp4DatasetFilePath);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArRecordingConfig_getMp4DatasetUri(ArSession session, ArRecordingConfig config, out sbyte* outMp4DatasetUri);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArRecordingConfig_setMp4DatasetUri(ArSession session, ArRecordingConfig config, sbyte* mp4DatasetUri);

    [DllImport("arcore_c_api")]
    public static extern void ArRecordingConfig_getAutoStopOnPause(ArSession session, ArRecordingConfig config, out int outConfigEnabled);

    [DllImport("arcore_c_api")]
    public static extern void ArRecordingConfig_setAutoStopOnPause(ArSession session, ArRecordingConfig config, int configEnabled);

    [DllImport("arcore_c_api")]
    public static extern void ArRecordingConfig_getRecordingRotation(ArSession session, ArRecordingConfig config, out int outRecordingRotation);

    [DllImport("arcore_c_api")]
    public static extern void ArRecordingConfig_setRecordingRotation(ArSession session, ArRecordingConfig config, int recordingRotation);

    [DllImport("arcore_c_api")]
    public static extern void ArRecordingConfig_addTrack(ArSession session, ArRecordingConfig config, ArTrack track);

    [DllImport("arcore_c_api")]
    public static extern void ArTrack_create(ArSession session, out ArTrack outTrack);

    [DllImport("arcore_c_api")]
    public static extern void ArTrack_setId(ArSession session, ArTrack track, in Guid trackIdUuid16);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArTrack_setMetadata(ArSession session, ArTrack track, byte* trackMetadataBuffer, ulong trackMetadataBufferSize);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArTrack_setMimeType(ArSession session, ArTrack track, sbyte* mimeType);

    [DllImport("arcore_c_api")]
    public static extern void ArTrack_destroy(ArTrack track);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArFrame_recordTrackData(ArSession session, ArFrame frame, in Guid trackIdUuid16, void* payload, ulong payloadSize);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_create(ArSession session, out ArFrame outFrame);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_destroy(ArFrame frame);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_getDisplayGeometryChanged(ArSession session, ArFrame frame, out int outGeometryChanged);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_getTimestamp(ArSession session, ArFrame frame, out long outTimestampNs);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_getAndroidSensorPose(ArSession session, ArFrame frame, ArPose outPose);

    [Obsolete("Deprecated in release 1.7.0. Please see function documentation.")]
    [DllImport("arcore_c_api")]
    public static unsafe extern void ArFrame_transformDisplayUvCoords(ArSession session, ArFrame frame, int numElements, float* uvsIn, float* uvsOut);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArFrame_transformCoordinates2d(ArSession session, ArFrame frame, ArCoordinates2dType inputCoordinates, int numberOfVertices, float* vertices2d, ArCoordinates2dType outputCoordinates, float* outVertices2d);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_hitTest(ArSession session, ArFrame frame, float pixelX, float pixelY, ArHitResultList hitResultList);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_hitTestInstantPlacement(ArSession session, ArFrame frame, float pixelX, float pixelY, float approximateDistanceMeters, ArHitResultList hitResultList);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArFrame_hitTestRay(ArSession session, ArFrame frame, float* rayOrigin3, float* rayDirection3, ArHitResultList hitResultList);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_getLightEstimate(ArSession session, ArFrame frame, ArLightEstimate outLightEstimate);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArFrame_acquirePointCloud(ArSession session, ArFrame frame, out ArPointCloud outPointCloud);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_acquireCamera(ArSession session, ArFrame frame, out ArCamera outCamera);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArFrame_acquireImageMetadata(ArSession session, ArFrame frame, out ArImageMetadata outMetadata);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArFrame_acquireCameraImage(ArSession session, ArFrame frame, out ArImage outImage);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_getUpdatedAnchors(ArSession session, ArFrame frame, ArAnchorList outAnchorList);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_getUpdatedTrackables(ArSession session, ArFrame frame, ArTrackableType filterType, ArTrackableList outTrackableList);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_getUpdatedTrackData(ArSession session, ArFrame frame, in Guid trackIdUuid16, ArTrackDataList outTrackDataList);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArFrame_acquireDepthImage(ArSession session, ArFrame frame, out ArImage outDepthImage);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArFrame_acquireRawDepthImage(ArSession session, ArFrame frame, out ArImage outDepthImage);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArFrame_acquireRawDepthConfidenceImage(ArSession session, ArFrame frame, out ArImage outConfidenceImage);

    [DllImport("arcore_c_api")]
    public static extern void ArFrame_getCameraTextureName(ArSession session, ArFrame frame, out uint outTextureId);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArPose_create(ArSession session, float* poseRaw, out ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArPose_destroy(ArPose pose);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArPose_getPoseRaw(ArSession session, ArPose pose, float* outPoseRaw7);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArPose_getMatrix(ArSession session, ArPose pose, float* outMatrixColMajor4x4);

    [DllImport("arcore_c_api")]
    public static extern void ArCamera_getPose(ArSession session, ArCamera camera, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArCamera_getDisplayOrientedPose(ArSession session, ArCamera camera, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArCamera_getViewMatrix(ArSession session, ArCamera camera, float* outColMajor4x4);

    [DllImport("arcore_c_api")]
    public static extern void ArCamera_getTrackingState(ArSession session, ArCamera camera, out ArTrackingState outTrackingState);

    [DllImport("arcore_c_api")]
    public static extern void ArCamera_getTrackingFailureReason(ArSession session, ArCamera camera, out ArTrackingFailureReason outTrackingFailureReason);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArCamera_getProjectionMatrix(ArSession session, ArCamera camera, float near, float far, float* destColMajor4x4);

    [DllImport("arcore_c_api")]
    public static extern void ArCamera_getImageIntrinsics(ArSession session, ArCamera camera, ArCameraIntrinsics outCameraIntrinsics);

    [DllImport("arcore_c_api")]
    public static extern void ArCamera_getTextureIntrinsics(ArSession session, ArCamera camera, ArCameraIntrinsics outCameraIntrinsics);

    [DllImport("arcore_c_api")]
    public static extern void ArCamera_release(ArCamera camera);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraIntrinsics_create(ArSession session, out ArCameraIntrinsics outCameraIntrinsics);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraIntrinsics_getFocalLength(ArSession session, ArCameraIntrinsics intrinsics, out float outFx, out float outFy);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraIntrinsics_getPrincipalPoint(ArSession session, ArCameraIntrinsics intrinsics, out float outCx, out float outCy);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraIntrinsics_getImageDimensions(ArSession session, ArCameraIntrinsics intrinsics, out int outWidth, out int outHeight);

    [DllImport("arcore_c_api")]
    public static extern void ArCameraIntrinsics_destroy(ArCameraIntrinsics cameraIntrinsics);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackData_getFrameTimestamp(ArSession session, ArTrackData trackData, out long outTimestampNs);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArTrackData_getData(ArSession session, ArTrackData trackData, out byte* outData, out int outSize);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackData_release(ArTrackData trackData);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackDataList_create(ArSession session, out ArTrackDataList outTrackDataList);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackDataList_destroy(ArTrackDataList trackDataList);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackDataList_getSize(ArSession session, ArTrackDataList trackDataList, out int outSize);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackDataList_acquireItem(ArSession session, ArTrackDataList trackDataList, int index, out ArTrackData outTrackData);

    [DllImport("arcore_c_api")]
    public static extern void ArPointCloud_getNumberOfPoints(ArSession session, ArPointCloud pointCloud, out int outNumberOfPoints);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArPointCloud_getData(ArSession session, ArPointCloud pointCloud, out float* outPointCloudData);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArPointCloud_getPointIds(ArSession session, ArPointCloud pointCloud, out int* outPointIds);

    [DllImport("arcore_c_api")]
    public static extern void ArPointCloud_getTimestamp(ArSession session, ArPointCloud pointCloud, out long outTimestampNs);

    [DllImport("arcore_c_api")]
    public static extern void ArPointCloud_release(ArPointCloud pointCloud);

    [DllImport("arcore_c_api")]
    public static extern void ArImageMetadata_release(ArImageMetadata metadata);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArImageMetadata_getAllKeys(ArSession session, ArImageMetadata imageMetadata, out int outNumberOfTags, out uint* outTags);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArImageMetadata_getConstEntry(ArSession session, ArImageMetadata imageMetadata, uint tag, out ArImageMetadata_const_entry outMetadataEntry);

    [DllImport("arcore_c_api")]
    public static extern void ArImage_getWidth(ArSession session, ArImage image, out int outWidth);

    [DllImport("arcore_c_api")]
    public static extern void ArImage_getHeight(ArSession session, ArImage image, out int outHeight);

    [DllImport("arcore_c_api")]
    public static extern void ArImage_getTimestamp(ArSession session, ArImage image, out long outTimestampNs);

    [DllImport("arcore_c_api")]
    public static extern void ArImage_getFormat(ArSession session, ArImage image, out ArImageFormat outFormat);

    [DllImport("arcore_c_api")]
    public static extern void ArImage_getNumberOfPlanes(ArSession session, ArImage image, out int outNumPlanes);

    [DllImport("arcore_c_api")]
    public static extern void ArImage_getPlanePixelStride(ArSession session, ArImage image, int planeIndex, out int outPixelStride);

    [DllImport("arcore_c_api")]
    public static extern void ArImage_getPlaneRowStride(ArSession session, ArImage image, int planeIndex, out int outRowStride);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArImage_getPlaneData(ArSession session, ArImage image, int planeIndex, out byte* outData, out int outDataLength);

    [DllImport("arcore_c_api")]
    public static extern void ArImage_release(ArImage image);

    [DllImport("arcore_c_api")]
    public static extern void ArLightEstimate_create(ArSession session, out ArLightEstimate outLightEstimate);

    [DllImport("arcore_c_api")]
    public static extern void ArLightEstimate_destroy(ArLightEstimate lightEstimate);

    [DllImport("arcore_c_api")]
    public static extern void ArLightEstimate_getState(ArSession session, ArLightEstimate lightEstimate, out ArLightEstimateState outLightEstimateState);

    [DllImport("arcore_c_api")]
    public static extern void ArLightEstimate_getPixelIntensity(ArSession session, ArLightEstimate lightEstimate, out float outPixelIntensity);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArLightEstimate_getColorCorrection(ArSession session, ArLightEstimate lightEstimate, float* outColorCorrection4);

    [DllImport("arcore_c_api")]
    public static extern void ArLightEstimate_getTimestamp(ArSession session, ArLightEstimate lightEstimate, out long outTimestampNs);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArLightEstimate_getEnvironmentalHdrMainLightDirection(ArSession session, ArLightEstimate lightEstimate, float* outDirection3);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArLightEstimate_getEnvironmentalHdrMainLightIntensity(ArSession session, ArLightEstimate lightEstimate, float* outIntensity3);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArLightEstimate_getEnvironmentalHdrAmbientSphericalHarmonics(ArSession session, ArLightEstimate lightEstimate, float* outCoefficients27);

    [DllImport("arcore_c_api")]
    public static extern void ArLightEstimate_acquireEnvironmentalHdrCubemap(ArSession session, ArLightEstimate lightEstimate, out ArImageCubemap outTextures6);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchorList_create(ArSession session, out ArAnchorList outAnchorList);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchorList_destroy(ArAnchorList anchorList);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchorList_getSize(ArSession session, ArAnchorList anchorList, out int outSize);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchorList_acquireItem(ArSession session, ArAnchorList anchorList, int index, out ArAnchor outAnchor);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchor_getPose(ArSession session, ArAnchor anchor, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchor_getTrackingState(ArSession session, ArAnchor anchor, out ArTrackingState outTrackingState);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchor_detach(ArSession session, ArAnchor anchor);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchor_release(ArAnchor anchor);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArAnchor_acquireCloudAnchorId(ArSession session, ArAnchor anchor, out sbyte* outCloudAnchorId);

    [DllImport("arcore_c_api")]
    public static extern void ArAnchor_getCloudAnchorState(ArSession session, ArAnchor anchor, out ArCloudAnchorState outState);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackableList_create(ArSession session, out ArTrackableList outTrackableList);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackableList_destroy(ArTrackableList trackableList);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackableList_getSize(ArSession session, ArTrackableList trackableList, out int outSize);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackableList_acquireItem(ArSession session, ArTrackableList trackableList, int index, out ArTrackable outTrackable);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackable_release(ArTrackable trackable);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackable_getType(ArSession session, ArTrackable trackable, out ArTrackableType outTrackableType);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackable_getTrackingState(ArSession session, ArTrackable trackable, out ArTrackingState outTrackingState);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArTrackable_acquireNewAnchor(ArSession session, ArTrackable trackable, ArPose pose, out ArAnchor outAnchor);

    [DllImport("arcore_c_api")]
    public static extern void ArTrackable_getAnchors(ArSession session, ArTrackable trackable, ArAnchorList outAnchorList);

    [DllImport("arcore_c_api")]
    public static extern void ArPlane_acquireSubsumedBy(ArSession session, ArPlane plane, out ArPlane outSubsumedBy);

    [DllImport("arcore_c_api")]
    public static extern void ArPlane_getType(ArSession session, ArPlane plane, out ArPlaneType outPlaneType);

    [DllImport("arcore_c_api")]
    public static extern void ArPlane_getCenterPose(ArSession session, ArPlane plane, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArPlane_getExtentX(ArSession session, ArPlane plane, out float outExtentX);

    [DllImport("arcore_c_api")]
    public static extern void ArPlane_getExtentZ(ArSession session, ArPlane plane, out float outExtentZ);

    [DllImport("arcore_c_api")]
    public static extern void ArPlane_getPolygonSize(ArSession session, ArPlane plane, out int outPolygonSize);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArPlane_getPolygon(ArSession session, ArPlane plane, float* outPolygonXz);

    [DllImport("arcore_c_api")]
    public static extern void ArPlane_isPoseInExtents(ArSession session, ArPlane plane, ArPose pose, out int outPoseInExtents);

    [DllImport("arcore_c_api")]
    public static extern void ArPlane_isPoseInPolygon(ArSession session, ArPlane plane, ArPose pose, out int outPoseInPolygon);

    [DllImport("arcore_c_api")]
    public static extern void ArPoint_getPose(ArSession session, ArPoint point, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArPoint_getOrientationMode(ArSession session, ArPoint point, out ArPointOrientationMode outOrientationMode);

    [DllImport("arcore_c_api")]
    public static extern void ArInstantPlacementPoint_getPose(ArSession session, ArInstantPlacementPoint instantPlacementPoint, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArInstantPlacementPoint_getTrackingMethod(ArSession session, ArInstantPlacementPoint instantPlacementPoint, out ArInstantPlacementPointTrackingMethod outTrackingMethod);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedImage_getCenterPose(ArSession session, ArAugmentedImage augmentedImage, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedImage_getExtentX(ArSession session, ArAugmentedImage augmentedImage, out float outExtentX);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedImage_getExtentZ(ArSession session, ArAugmentedImage augmentedImage, out float outExtentZ);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedImage_getIndex(ArSession session, ArAugmentedImage augmentedImage, out int outIndex);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArAugmentedImage_acquireName(ArSession session, ArAugmentedImage augmentedImage, out sbyte* outAugmentedImageName);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedImage_getTrackingMethod(ArSession session, ArAugmentedImage image, out ArAugmentedImageTrackingMethod outTrackingMethod);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArAugmentedFace_getMeshVertices(ArSession session, ArAugmentedFace face, out float* outVertices, out int outNumberOfVertices);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArAugmentedFace_getMeshNormals(ArSession session, ArAugmentedFace face, out float* outNormals, out int outNumberOfNormals);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArAugmentedFace_getMeshTextureCoordinates(ArSession session, ArAugmentedFace face, out float* outTextureCoordinates, out int outNumberOfTextureCoordinates);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArAugmentedFace_getMeshTriangleIndices(ArSession session, ArAugmentedFace face, out ushort* outTriangleIndices, out int outNumberOfTriangles);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedFace_getRegionPose(ArSession session, ArAugmentedFace face, ArAugmentedFaceRegionType regionType, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedFace_getCenterPose(ArSession session, ArAugmentedFace face, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedImageDatabase_create(ArSession session, out ArAugmentedImageDatabase outAugmentedImageDatabase);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArAugmentedImageDatabase_deserialize(ArSession session, byte* databaseRawBytes, long databaseRawBytesSize, out ArAugmentedImageDatabase outAugmentedImageDatabase);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArAugmentedImageDatabase_serialize(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, out byte* outImageDatabaseRawBytes, out long outImageDatabaseRawBytesSize);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArAugmentedImageDatabase_addImage(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, out int outIndex);

    [DllImport("arcore_c_api")]
    public static unsafe extern ArStatus ArAugmentedImageDatabase_addImageWithPhysicalSize(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, sbyte* imageName, byte* imageGrayscalePixels, int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, float imageWidthInMeters, out int outIndex);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedImageDatabase_getNumImages(ArSession session, ArAugmentedImageDatabase augmentedImageDatabase, out int outNumberOfImages);

    [DllImport("arcore_c_api")]
    public static extern void ArAugmentedImageDatabase_destroy(ArAugmentedImageDatabase augmentedImageDatabase);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResultList_create(ArSession session, out ArHitResultList outHitResultList);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResultList_destroy(ArHitResultList hitResultList);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResultList_getSize(ArSession session, ArHitResultList hitResultList, out int outSize);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResultList_getItem(ArSession session, ArHitResultList hitResultList, int index, ArHitResult outHitResult);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResult_create(ArSession session, out ArHitResult outHitResult);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResult_destroy(ArHitResult hitResult);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResult_getDistance(ArSession session, ArHitResult hitResult, out float outDistance);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResult_getHitPose(ArSession session, ArHitResult hitResult, ArPose outPose);

    [DllImport("arcore_c_api")]
    public static extern void ArHitResult_acquireTrackable(ArSession session, ArHitResult hitResult, out ArTrackable outTrackable);

    [DllImport("arcore_c_api")]
    public static extern ArStatus ArHitResult_acquireNewAnchor(ArSession session, ArHitResult hitResult, out ArAnchor outAnchor);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArString_release(sbyte* str);

    [DllImport("arcore_c_api")]
    public static unsafe extern void ArByteArray_release(byte* byteArray);
  }
}
