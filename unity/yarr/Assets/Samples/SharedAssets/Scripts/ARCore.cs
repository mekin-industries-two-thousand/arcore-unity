using System;
using System.Collections.Generic;
using Mekin.ArCore;
using Mekin.ArCore.Interop;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using ImageConversion = Mekin.ArCore.ImageConversion;

namespace MekinARCoreSamples {
  public class ARCore : MonoBehaviour {
    [SerializeField] ARConfig _config;

    ARConfig Config {
      get => _config;
      set {
        _config = value;
        if (_arCoreManager != null) {
          var session = _arCoreManager.Session;
          if (session != ArSession.Null) {
            using var config = new ArConfig(_arCoreManager.Session);
            // Get the current config so that any future properties are not overwritten
            session.GetConfig(config);

            config.SetAugmentedFaceMode(session, _config.AugmentedFaceMode);
            if (_config.AugmentedImageDatabase) {
              if (ArAugmentedImageDatabase.Deserialize(session, _config.AugmentedImageDatabase.DatabaseRawBytes,
                    out var imageDatabase)
                  .OrLogErrorFormat("Failed to deserialize image database: {0}")
                  .Success()) {
                using (imageDatabase) {
                  config.SetAugmentedImageDatabase(session, imageDatabase);
                }
              }
            } else {
              config.SetAugmentedImageDatabase(session, ArAugmentedImageDatabase.Null);
            }
          }
        }
      }
    }
    
    [Header("Camera")]
    [SerializeField] Camera _camera;
    [SerializeField] ArCameraConfigFacingDirection _cameraFacingDirection;
    [SerializeField] ScriptableRendererData _rendererData;

    [Header("Light estimation")]
    [SerializeField] ArLightEstimationMode _lightEstimationMode;

    [Header("Hardware")]
    [SerializeField] ArFocusMode _focusMode;
    [SerializeField] ArFlashMode _flashMode;
    [SerializeField] ArImageStabilizationMode _imageStabilizationMode;

    [Header("Ray cast")]
    [SerializeField] Transform _hitTestObject;

    [Header("Instant Placement")]
    [SerializeField] ArInstantPlacementMode _instantPlacementMode;

    [Header("Anchors")]
    [SerializeField] ArCloudAnchorMode _cloudAnchorMode;
    [SerializeField] Transform _anchorPrefab;
    [SerializeField] ArGeospatialMode _geospatialMode;
    [SerializeField] ArStreetscapeGeometryMode _streetscapeGeometryMode;

    [Header("Depth")]
    [SerializeField] ArDepthMode _depthMode;
    [SerializeField] ArSemanticMode _semanticMode;
    [SerializeField] Material _pointCloudMaterial;
    [SerializeField] bool _enablePointCloud;
    GraphicsBuffer _pointCloudGraphicsBuffer;
    static readonly int s_Points = Shader.PropertyToID("_Points");

    [Header("Plane Tracking")]
    [SerializeField] ArPlaneFindingMode _planeFindingMode;
    [SerializeField] Transform _planePrefab;

    [Header("Image Tracking")]
    [SerializeField] AugmentedImageDatabase _augmentedImageDatabase;
    [SerializeField] Transform _augmentedImagePrefab;
    bool _suppressImageUpdates;

    [Header("Face Tracking")]
    [SerializeField] ArAugmentedFaceMode _augmentedFaceMode;
    [SerializeField] Transform _augmentedFacePrefab;
    [SerializeField] Transform _augmentedFaceRegionPrefab;

    [Header("Camera Image")]
    [SerializeField] Image _uiImage;
    [SerializeField, Tooltip("How to account for device and sensor rotation when rendering the camera image pixels.")]
    CameraImageTransformOptions _transformOptions;
    [SerializeField] CameraImageFormat _format;

    bool _menuIsOpen;

    public enum CameraImageFormat {
      Color,
      Grayscale,
    }

    public enum CameraImageTransformOptions {
      None,
      ReorderPixels,
      ApplyTransform,
      TouchToCycle,
    }

    Texture2D _cameraImage;

    struct FaceTransforms {
      public Transform Center;
      public List<Transform> Regions;
    }

    struct InstantPlacementAnchor {
      public ArAnchor Anchor;
      public Transform Transform;
    }

    readonly Dictionary<ArPlane, Transform> _planes = new();
    readonly Dictionary<ArAugmentedFace, FaceTransforms> _faces = new();
    readonly Dictionary<ArAugmentedImage, Transform> _augmentedImages = new();
    readonly Dictionary<ArInstantPlacementPoint, InstantPlacementAnchor> _instantPlacementPoints = new(); // todo(tim)
    readonly Dictionary<ArAnchor, Transform> _anchors = new();

    readonly HashSet<ArPlane> _planesToRemove = new();

    ARCoreCameraPassthroughRendererFeature _cameraPassthroughRendererFeature;

    ArFrame _frame;

    ARCoreManager _arCoreManager;

    VulkanCameraTexture _vulkanCameraTexture;

    int _tapCount;

    GUIStyle _buttonStyle;

    int _lastRenderedFrame;

    struct ProfilerScope : IDisposable {
      public ProfilerScope(string name) => Profiler.BeginSample(name);
      public void Dispose() => Profiler.EndSample();
    }

    void Start() {
      if (_hitTestObject) {
        _hitTestObject.gameObject.SetActive(false);
      }

      if (_rendererData) {
        if (_rendererData.TryGetRendererFeature(out _cameraPassthroughRendererFeature)) {
          Debug.Log($"Got reference to {nameof(ARCoreCameraPassthroughRendererFeature)}");
        } else {
          Debug.LogError($"Unable to get render feature of type {nameof(ARCoreCameraPassthroughRendererFeature)}");
        }
      }

      StartArCore();
    }

    void OnDestroy() {
      _pointCloudGraphicsBuffer?.Release();
      _arCoreManager?.Dispose();
      _vulkanCameraTexture?.Dispose();
      if (!_frame.IsNull) {
        _frame.Dispose();
      }
    }

    void OnEndContextRendering(ScriptableRenderContext context, List<Camera> cameras) {
      if (Application.isPlaying && Time.frameCount != _lastRenderedFrame) {
        _ = StartNextARCoreFrame();
        _lastRenderedFrame = Time.frameCount;
      }
    }

    async Awaitable StartNextARCoreFrame() {
      if (_arCoreManager != null) {
        if (_frame.IsNull) {
          _frame = new ArFrame(_arCoreManager.Session);
        }

        lock (_arCoreManager.Mutex) {
          // Make sure we aren't in the middle of a frame update
        }

        // Call update on the render thread and wait for the result
        (await _arCoreManager.UpdateAsync(_frame))
          .OrLogErrorFormat("ARCore update => {0}");
      }
    }

    void Update() {
      if (Touchscreen.current != null) {
        if (Touchscreen.current.primaryTouch.press.wasReleasedThisFrame) {
          _tapCount++;
        }
      }

      if (_arCoreManager != null && !_frame.IsNull) {
        var session = _arCoreManager.Session;
        var frame = _frame;

        Profiler.BeginSample("Acquire Mutex");
        lock (_arCoreManager.Mutex) {
          Profiler.EndSample();

          using (new ProfilerScope("SetDisplayGeometry")) {
            session.SetDisplayGeometry(Screen.orientation, Screen.width, Screen.height);
          }

          if (_cameraPassthroughRendererFeature) {
            using (new ProfilerScope("Render Params")) {
              var displayTransform = Util.ComputeDisplayTransform(session, frame);

              switch (SystemInfo.graphicsDeviceType) {
                case GraphicsDeviceType.OpenGLES3: {
                  var cameraName = frame.GetCameraTextureName(session);
                  if (cameraName != 0) {
                    using var camera = frame.AcquireCamera(session);
                    using var intrinsics = new ArCameraIntrinsics(session);
                    camera.GetTextureIntrinsics(session, intrinsics);
                    intrinsics.GetImageDimensions(session, out var width, out var height);

                    _cameraPassthroughRendererFeature.UpdateTextureParameters(
                      width,
                      height,
                      (nint)cameraName,
                      displayTransform);
                  }
                } break;
                case GraphicsDeviceType.Vulkan: {
                  var status = frame.GetHardwareBuffer(session, out AHardwareBuffer buffer);
                  if (status == ArStatus.Success) {
                    _vulkanCameraTexture.ImportHardwareBuffer(buffer);
                  }

                  if (_vulkanCameraTexture.NativeTex != IntPtr.Zero) {
                    _cameraPassthroughRendererFeature.UpdateTextureParameters(
                      _vulkanCameraTexture.Width,
                      _vulkanCameraTexture.Height,
                      _vulkanCameraTexture.NativeTex,
                      displayTransform);
                  }
                } break;
              }
            }
          }

          // Get a temporary pose object to be reused a few times below
          using var arPose = new ArPose(session);

          // Update camera properties
          if (_camera) {
            using (new ProfilerScope("Camera Params")) {
              using var arCamera = frame.AcquireCamera(session);

              arCamera.GetDisplayOrientedPose(session, arPose);
              var cameraPose = arPose.GetPose(session);
              _camera.transform.SetLocalPositionAndRotation(cameraPose.position, cameraPose.rotation);

              _camera.projectionMatrix =
                arCamera.GetProjectionMatrix(session, _camera.nearClipPlane, _camera.farClipPlane);
            }
          }

          if (_uiImage) {
            using (new ProfilerScope("Camera Image")) {
              Profiler.BeginSample("AcquireCameraImage");
              var status = frame.AcquireCameraImage(session, out var image);
              Profiler.EndSample();

              if (status.Success()) {
                using (image) {
                  var width = image.GetWidth(session);
                  var height = image.GetHeight(session);
                  var options = default(ImageConversion.Options);

                  if (_transformOptions == CameraImageTransformOptions.TouchToCycle) {
                    var value = _tapCount % 16;
                    options = new() {
                      MirrorX = (value & 4) == 4,
                      MirrorY = (value & 8) == 8,
                      Rotation = (ASurfaceRotation) (value % 4),
                    };
                  }

                  using (var arCamera = frame.AcquireCamera(session)) {
                    arCamera.GetDisplayOrientedPose(session, arPose);
                    var displayOrientedPose = arPose.GetPose(session);
                    arCamera.GetPose(session, arPose);
                    var worldPose = arPose.GetPose(session);

                    var relativeRotation = Quaternion.Inverse(displayOrientedPose.rotation) * worldPose.rotation;

                    if (_transformOptions == CameraImageTransformOptions.ReorderPixels) {
                      var angle = (int) Mathf.Round(relativeRotation.eulerAngles.z / 90f);
                      options = new() {
                        MirrorY = true,
                        Rotation = angle switch {
                          1 => ASurfaceRotation.Rotation90,
                          2 => ASurfaceRotation.Rotation180,
                          3 => ASurfaceRotation.Rotation270,
                          _ => ASurfaceRotation.Rotation0
                        }
                      };
                    } else if (_transformOptions == CameraImageTransformOptions.ApplyTransform) {
                      _uiImage.rectTransform.localRotation = relativeRotation;
                      _uiImage.rectTransform.localScale = new Vector3(1, -1, 1);
                    }
                  }

                  // If rotated sideways, swap width and height
                  if (options.Rotation is ASurfaceRotation.Rotation90 or ASurfaceRotation.Rotation270) {
                    (width, height) = (height, width);
                  }

                  if (_cameraImage == null || _cameraImage.width != width || _cameraImage.height != height) {
                    if (_cameraImage) Destroy(_cameraImage);
                    _cameraImage = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false, linear: false);
                    var uiRect = _uiImage.rectTransform.rect;
                    uiRect.height = uiRect.width * height / width;
                    _uiImage.sprite = Sprite.Create(_cameraImage, new Rect(0, 0, width, height), Vector2.one / 2);
                  }

                  var profilerName = "Convert";
                  if (options.MirrorX) profilerName += "|X";
                  if (options.MirrorY) profilerName += "|Y";
                  if (options.Rotation != ASurfaceRotation.Rotation0) profilerName = $"{profilerName}|{options.Rotation}";

                  using (new ProfilerScope(profilerName)) {
                    var texturePixels = _cameraImage.GetRawTextureData<Color32>();
                    var job = _format == CameraImageFormat.Color
                      ? ImageConversion.ScheduleYuv420888ToRgbaJob(session, image, texturePixels, options)
                      : ImageConversion.ScheduleYuv420888ToGrayscaleJob(session, image, texturePixels, options);

                    job.Complete();
                    _cameraImage.Apply(updateMipmaps: false);
                  }
                }
              }
            }
          }

          if (_pointCloudMaterial && _enablePointCloud) {
            using (new ProfilerScope("Point cloud")) {
              if (frame.AcquirePointCloud(session, out var pointCloud).Success()) {
                using (pointCloud) {
                  var count = pointCloud.GetNumberOfPoints(session);
                  if (count > 0) {
                    if (_pointCloudGraphicsBuffer == null || _pointCloudGraphicsBuffer.count < count) {
                      _pointCloudGraphicsBuffer?.Release();

                      // ARCore provides an array of Vector4s representing (x, y, z, confidence)
                      _pointCloudGraphicsBuffer = new(
                        GraphicsBuffer.Target.Structured,
                        GraphicsBuffer.UsageFlags.LockBufferForWrite,
                        Mathf.NextPowerOfTwo(count),
                        stride: 16 /* sizeof(Vector4) */);
                    }

                    // Copy point cloud data directly into graphics buffer:
                    unsafe {
                      UnsafeUtility.MemCpy(
                        destination: _pointCloudGraphicsBuffer.LockBufferForWrite<Vector4>(0, count).GetUnsafePtr(),
                        source: pointCloud.GetData(session),
                        size: sizeof(Vector4) * count);
                    }
                    _pointCloudGraphicsBuffer.UnlockBufferAfterWrite<Vector4>(count);

                    // Render
                    _pointCloudMaterial.SetBuffer(s_Points, _pointCloudGraphicsBuffer);
                    Graphics.RenderPrimitives(new RenderParams(_pointCloudMaterial) {
                      worldBounds = new Bounds(Vector3.zero, Vector3.one * 1000f)
                    }, MeshTopology.Triangles, 6, count);
                  }
                }
              }
            }
          }

          using (new ProfilerScope("Anchors")) {
            using (var anchorList = new ArAnchorList(session)) {
              frame.GetUpdatedAnchors(session, anchorList);
              foreach (var anchor in anchorList.ToEnumerable(session)) {
                using (anchor) { // enumerating the anchor list creates a strong reference
                  if (_anchors.TryGetValue(anchor, out var t)) {
                    var trackingState = anchor.GetTrackingState(session);
                    if (trackingState == ArTrackingState.Stopped) {
                      // Stopped means it will never resume tracking, so we can get rid of it.
                      Debug.LogWarning($"Anchor {anchor.ToIntPtr()} stopped tracking; destroying GameObject");
                      Destroy(t.gameObject);
                      anchor.Release();
                      _anchors.Remove(anchor);
                    } else {
                      anchor.GetPose(session, arPose);
                      var pose = arPose.GetPose(session);
                      t.SetLocalPositionAndRotation(pose.position, pose.rotation);
                    }
                  }
                }
              }
            }
          }

          using (var list = new ArTrackableList(session)) {
            // Instant placement
            using (new ProfilerScope("Update instant placement")) {
              frame.GetUpdatedTrackables<ArInstantPlacementPoint>(session, list);
              foreach (var point in list.ToEnumerable<ArInstantPlacementPoint>(session)) {
                using (point) {
                  if (_instantPlacementPoints.TryGetValue(point, out var data)) {
                    var trackingMethod = point.GetTrackingMethod(session);
                    point.GetPose(session, arPose);
                    var pointPose = arPose.GetPose(session);
                    data.Transform.SetLocalPositionAndRotation(pointPose.position, pointPose.rotation);

                    data.Anchor.GetPose(session, arPose);
                    var anchorPose = arPose.GetPose(session);
                    Debug.Log($"IP={trackingMethod} {pointPose}, Anchor({data.Anchor.ToIntPtr()})={data.Anchor.GetTrackingState(session)} {anchorPose}");
                  }
                }
              }
            }

            // Faces
            using (new ProfilerScope("Update faces")) {
              frame.GetUpdatedTrackables<ArAugmentedFace>(session, list);
              foreach (var augmentedFace in list.ToEnumerable<ArAugmentedFace>(session)) {
                augmentedFace.GetCenterPose(session, arPose);
                var pose = arPose.GetPose(session);

                Mesh mesh = null;

                if (_faces.TryGetValue(augmentedFace, out var transforms)) {
                  augmentedFace.Release();
                  if (transforms.Center.TryGetComponent<MeshFilter>(out var meshFilter)) {
                    mesh = meshFilter.sharedMesh;
                  }
                } else {
                  Debug.Log($"Detected face at {pose}");
                  transforms = new FaceTransforms {
                    Regions = new(),
                  };

                  if (_augmentedFacePrefab) {
                    transforms.Center = Instantiate(_augmentedFacePrefab, transform, false);
                  } else {
                    transforms.Center = new GameObject().transform;
                    transforms.Center.parent = transform;
                  }

                  transforms.Center.gameObject.name = $"Augmented Face {augmentedFace.ToIntPtr()}";
                  if (transforms.Center.TryGetComponent<MeshFilter>(out var meshFilter)) {
                    mesh = meshFilter.mesh; // creates a new mesh for this face
                  }

                  for (var i = 0; i <= (int) ArAugmentedFaceRegionType.ForeheadRight; i++) {
                    Transform regionTransform;
                    if (_augmentedFaceRegionPrefab) {
                      regionTransform = Instantiate(_augmentedFaceRegionPrefab, transform, false);
                    } else {
                      regionTransform = new GameObject().transform;
                      regionTransform.parent = transform;
                    }

                    transforms.Regions.Add(regionTransform);
                  }

                  _faces.Add(augmentedFace, transforms);
                }

                var trackingState = augmentedFace.GetTrackingState(session);

                transforms.Center.SetLocalPositionAndRotation(pose.position, pose.rotation);
                transforms.Center.gameObject.SetActive(trackingState == ArTrackingState.Tracking);

                if (transforms.Regions != null) {
                  for (var i = 0; i < transforms.Regions.Count; i++) {
                    augmentedFace.GetRegionPose(session, (ArAugmentedFaceRegionType) i, arPose);
                    var regionPose = arPose.GetPose(session);
                    transforms.Regions[i].SetLocalPositionAndRotation(regionPose.position, regionPose.rotation);
                    transforms.Regions[i].gameObject.SetActive(trackingState == ArTrackingState.Tracking);
                  }
                }

                if (mesh && trackingState == ArTrackingState.Tracking) {
                  // Mesh will be wrong (looks like a flat disc) if the tracking state is not Tracking
                  Util.UpdateMeshFromAugmentedFace(session, augmentedFace, mesh);
                }
              }
            }

            // Images
            if (_augmentedImagePrefab) {
              using (new ProfilerScope("Update images")) {
                frame.GetUpdatedTrackables<ArAugmentedImage>(session, list);
                foreach (var augmentedImage in list.ToEnumerable<ArAugmentedImage>(session)) {
                  var imageName = augmentedImage.GetName(session);
                  var trackingMethod = augmentedImage.GetTrackingMethod(session);
                  augmentedImage.GetCenterPose(session, arPose);
                  var pose = arPose.GetPose(session);

                  if (_augmentedImages.TryGetValue(augmentedImage, out var imageTransform)) {
                    augmentedImage.Release();
                  } else {
                    Debug.Log($"Detected image '{imageName}': {trackingMethod} at {pose}");
                    imageTransform = Instantiate(_augmentedImagePrefab, parent: transform);
                    _augmentedImages.Add(augmentedImage, imageTransform);
                  }

                  if (!_suppressImageUpdates) {
                    imageTransform.SetLocalPositionAndRotation(pose.position, pose.rotation);

                    // Hide when not tracking
                    imageTransform.gameObject.SetActive(trackingMethod != ArAugmentedImageTrackingMethod.NotTracking);
                  }

                  // Update outline
                  var lineRenderer = imageTransform.GetComponentInChildren<LineRenderer>();
                  if (lineRenderer) {
                    lineRenderer.transform.localScale = new(
                      augmentedImage.GetExtentX(session),
                      0,
                      augmentedImage.GetExtentZ(session));

                    // Color indicates tracking state
                    lineRenderer.startColor = lineRenderer.endColor = trackingMethod switch {
                      ArAugmentedImageTrackingMethod.NotTracking => Color.gray,
                      ArAugmentedImageTrackingMethod.LastKnownPose => Color.orange,
                      ArAugmentedImageTrackingMethod.FullTracking => Color.green,
                      _ => Color.black,
                    };
                  }
                }
              }
            }

            // See if we detected any planes
            using (new ProfilerScope("Update Planes")) {
              if (_planePrefab) {
                frame.GetUpdatedTrackables<ArPlane>(session, list);
                foreach (var plane in list.ToEnumerable<ArPlane>(session)) {
                  // Note: The enumerator acquires a strong reference to each plane

                  // If a plane was "subsumed", it means it got merged into the "subsumedBy" plane.
                  // ARCore keeps the subsumed plane around, which can be useful if you were using that plane before it
                  // it got merged into another one. ARCore will continue to update the subsumed plane, and it acts like
                  // a copy of the plane that subsumed it.
                  //
                  // For this visualization, rendering subsumed planes would create duplicates, so we ignore any planes
                  // that have been subsumed.
                  using var subsumedBy = plane.AcquireSubsumedBy(session);
                  if (!subsumedBy.IsNull) {
                    plane.Release();

                    // Ignore subsumed (merged) planes
                    continue;
                  }

                  plane.GetCenterPose(session, arPose);
                  var pose = arPose.GetPose(session);

                  Mesh mesh = null;
                  if (!_planes.TryGetValue(plane, out var planeObj)) {
                    var extents = new Vector2(plane.GetExtentX(session), plane.GetExtentZ(session));
                    var type = plane.GetType(session);
                    Debug.Log(
                      $"New plane: {plane.ToIntPtr()}: {type}, {pose}, {extents}");

                    planeObj = Instantiate(_planePrefab, transform);
                    planeObj.name = $"{type} Plane {(long) plane.ToIntPtr():x}";
                    if (planeObj.TryGetComponent<MeshFilter>(out var filter)) {
                      // Force a new mesh on instantiation
                      mesh = filter.mesh;
                    }

                    _planes.Add(plane, planeObj);
                  } else {
                    // We already have a reference to it, so it is safe to release this reference
                    plane.Release();

                    if (planeObj.TryGetComponent<MeshFilter>(out var filter)) {
                      // If the GameObject already exists, then just get the sharedMesh
                      mesh = filter.sharedMesh;
                      mesh.name = $"Generated plane mesh";
                    }
                  }

                  planeObj.SetLocalPositionAndRotation(pose.position, pose.rotation);

                  if (mesh) {
                    Util.UpdateMeshFromPlanePolygon(session, plane, pose, mesh);
                  }
                }

                using (new ProfilerScope("Remove destroyed planes")) {
                  // Collect all existing planes
                  _planesToRemove.Clear();
                  session.GetAllTrackables<ArPlane>(list);
                  foreach (var plane in list.ToEnumerable<ArPlane>(session)) {
                    using (plane) {
                      _planesToRemove.Add(plane);
                    }
                  }

                  // Now find planes in our dictionary that no longer exist
                  foreach (var (plane, planeObj) in _planes) {
                    using var subsumedBy = plane.AcquireSubsumedBy(session);
                    if (!subsumedBy.IsNull || !_planesToRemove.Contains(plane)) {
                      // Plane doesn't exist; destroy it.
                      if (planeObj.TryGetComponent<MeshFilter>(out var meshFilter)) {
                        if (meshFilter.sharedMesh) {
                          Destroy(meshFilter.sharedMesh);
                        }
                      }

                      Destroy(planeObj.gameObject);
                    } else {
                      // Keep this one
                      _planesToRemove.Remove(plane);
                    }
                  }

                  // Finally, remove them from the dictionary. This has to be separate from the above loop because we can't
                  // modify the dictionary while iterating it.
                  foreach (var plane in _planesToRemove) {
                    _planes.Remove(plane);
                  }
                }
              }
            }
          }

          // Do a raycast
          var hitSomething = false;
          if (Touchscreen.current != null) {
            var touch = Touchscreen.current.primaryTouch;
            if (touch.isInProgress) {
              using (new ProfilerScope("Raycast")) {
                using var rayHitList = new ArHitResultList(session);
                frame.HitTestRay(session, _camera.ScreenPointToRay(touch.position.ReadValue()), rayHitList);
                foreach (var hit in rayHitList.ToEnumerable(session)) {
                  hit.GetHitPose(session, arPose);
                  var hitPose = arPose.GetPose(session);

                  // First is closest, so only set position if first
                  if (!hitSomething) {
                    if (_hitTestObject) {
                      _hitTestObject.SetLocalPositionAndRotation(hitPose.position, hitPose.rotation);
                    }
                  }

                  hitSomething = true;
                }
              }
            }

            if (touch.press.wasReleasedThisFrame) {
              using (new ProfilerScope("Instant Placement")) {
                if (_anchorPrefab && touch.press.wasReleasedThisFrame) {
                  var touchPosition = touch.position.ReadValue();
                  touchPosition.y = Screen.height - touchPosition.y;
                  using var hitResultList = new ArHitResultList(session);
                  frame.HitTestInstantPlacement(session, touchPosition.x, touchPosition.y,
                    approximateDistanceMeters: 1f, hitResultList);

                  // Docs say if it hit anything, there will be exactly one
                  if (hitResultList.GetSize(session) > 0) {
                    using var hitResult = new ArHitResult(session);
                    hitResultList.GetItem(session, 0, hitResult);
                    using var trackable = hitResult.AcquireTrackable(session);

                    // HitTestInstantPlacement should only give us trackables of type InstantPlacementPoint
                    if (trackable.GetType(session) == ArTrackableType.InstantPlacementPoint) {
                      var instantPlacementPoint = (ArInstantPlacementPoint)trackable;
                      instantPlacementPoint.GetPose(session, arPose);

                      // Docs say to perform an instant placement hit-test, then create a new anchor using the
                      // instant placement point's pose. This will create an anchor that is "attached" to the instant
                      // placement point. From here on, we can just keep track of the anchor.
                      if (instantPlacementPoint.AcquireNewAnchor(session, arPose, out var anchor)
                          .OrLogErrorFormat("Failed to acquire new anchor: {0}")
                          .Success()) {

                        // Instantiate prefab to visualize it
                        var anchorTransform = Instantiate(_anchorPrefab, parent: transform, worldPositionStays: false);

                        // Note the initial instant placement pose might be approximate, based on the distance we
                        // provided to HitTestInstantPlacement. In this case, the anchor will likely "jump" to the
                        // correct pose after a few frames. You can detect when this happens by checking the
                        // instant placement point's tracking method:
                        // - ArInstantPlacementPointTrackingMethod.ScreenspaceWithApproximateDistance
                        // - ArInstantPlacementPointTrackingMethod.FullTracking
                        var hitPose = arPose.GetPose(session);
                        anchorTransform.SetLocalPositionAndRotation(hitPose.position, hitPose.rotation);

                        _anchors.Add(anchor, anchorTransform);

                        Debug.Log($"Created new instant placement anchor {anchor.ToIntPtr()} at {hitPose} " +
                                  $"with {instantPlacementPoint.GetTrackingMethod(session)}");
                      }
                    } else {
                      Debug.LogWarning($"Instant placement hit test returned a {trackable.GetType(session)}");
                    }
                  }
                }
              }
            }
          }

          if (_hitTestObject && hitSomething) {
            _hitTestObject.gameObject.SetActive(true);
          }
        }
      }
    }

    async void StartArCore() {
      try {
        var availability = await ARCoreManager.InstallARCoreIfNecessary();
        Debug.Log($"ARCore availability: {availability}");

        if (availability == ArAvailability.SupportedInstalled) {
          const string cameraPermission = "android.permission.CAMERA";
          if (!Permission.HasUserAuthorizedPermission(cameraPermission)) {
            var permissionManager = new PermissionManager();
            var permissionStatus = await permissionManager.RequestPermissionAsync("android.permission.CAMERA");
            Debug.Log($"Camera permission {permissionStatus}");

            if (permissionStatus != PermissionStatus.Granted) {
              Debug.Log($"Camera permisison not granted; stop trying to make AR a thing.");
              return;
            }
          }

          if (ArSession.Create(out var session)
              .OrLogErrorFormat("ArSession creation failed: {0}")
              .Success()) {
            using var config = new ArConfig(session);
            config.SetUpdateMode(session, ArUpdateMode.Blocking);
            config.SetLightEstimationMode(session, _lightEstimationMode);
            config.SetFocusMode(session, _focusMode);
            config.SetFlashMode(session, _flashMode);
            config.SetPlaneFindingMode(session, _planeFindingMode);
            config.SetInstantPlacementMode(session, _instantPlacementMode);
            config.SetCloudAnchorMode(session, _cloudAnchorMode);
            config.SetDepthMode(session, _depthMode);
            config.SetGeospatialMode(session, _geospatialMode);
            config.SetImageStabilizationMode(session, _imageStabilizationMode);
            config.SetSemanticMode(session, _semanticMode);
            config.SetStreetscapeGeometryMode(session, _streetscapeGeometryMode);
            config.SetAugmentedFaceMode(session, _augmentedFaceMode);

            if (_augmentedImageDatabase) {
              var imageDatabaseStatus = ArAugmentedImageDatabase.Deserialize(session, _augmentedImageDatabase.DatabaseRawBytes,
                out var imageDatabase);

              using (imageDatabase) {
                if (imageDatabaseStatus == ArStatus.Success) {
                  Debug.Log($"Setting augmented image database with {imageDatabase.GetNumImages(session)} images");
                  config.SetAugmentedImageDatabase(session, imageDatabase);
                } else {
                  Debug.LogError($"Failed to deserialize augmented image database: {imageDatabaseStatus}");
                }
              }
            }

            using (var cameraConfigList = new ArCameraConfigList(session)) {
              using var manager = ACameraManager.Create();
              using var filter = new ArCameraConfigFilter(session);
              filter.SetFacingDirection(session, _cameraFacingDirection);
              session.GetSupportedCameraConfigsWithFilter(filter, cameraConfigList);
              Debug.Log($"Camera configs: {cameraConfigList.GetSize(session)}");
              foreach (var cameraConfig in cameraConfigList.ToEnumerable(session)) {
                cameraConfig.GetFpsRange(session, out var minFps, out var maxFps);
                cameraConfig.GetImageDimensions(session, out var width, out var height);

                Debug.Log(
                  $"cameraId={cameraConfig.GetCameraIdString(session)}, " +
                  $"fps range=({minFps}, " +
                  $"{maxFps}), " +
                  $"size=({width} x {height}), " +
                  $"facing={cameraConfig.GetFacingDirection(session)}, " +
                  $"depth_usage={cameraConfig.GetDepthSensorUsage(session)}, " +
                  $"sensor_orientation={manager.GetSensorOrientation(session, cameraConfig)}");

                session.SetCameraConfig(cameraConfig);

                if (maxFps >= 60) {
                  Debug.Log($"Setting camera config with maxfps {maxFps}");
                  session.SetCameraConfig(cameraConfig);
                }
              }
            }

            Debug.Log($"graphicsDeviceType={SystemInfo.graphicsDeviceType}");

            uint[] openglTextures = null;

            switch (SystemInfo.graphicsDeviceType) {
              case GraphicsDeviceType.OpenGLES3: {
                // Use OpenGL
                config.SetTextureUpdateMode(session, ArTextureUpdateMode.BindToTextureExternalOes);

                // Create textures for ARCore to use. Multithreaded requires at least 2.
                openglTextures = await OpenGL.GenTexturesAsync(SystemInfo.graphicsMultiThreaded ? 2 : 1);
            } break;
              case GraphicsDeviceType.Vulkan: {
                _vulkanCameraTexture = new();
                config.SetTextureUpdateMode(session, ArTextureUpdateMode.ExposeHardwareBuffer);
              } break;
              default: {
                Debug.LogError($"{SystemInfo.graphicsDeviceType} is not supported.");
              } break;
            }

            // Configure the session after we pick a camera config, otherwise the configuration may fail
            if (session.Configure(config)
                .OrLogErrorFormat("Failed to configure ArSession: {0}")
                .Success()) {
              if (session.Resume()
                  .OrLogErrorFormat("Failed to resume ArSession: {0}")
                  .Success()) {
                if (openglTextures != null) {
                  session.SetCameraTextureNames(openglTextures);
                }

                _arCoreManager = new(session);
                RenderPipelineManager.endContextRendering += OnEndContextRendering;
              }
            }
          }
        } else {
          Debug.LogError($"ARCore is not available.");
        }
      } catch (Exception e) {
        Debug.LogException(e);
      }
    }

    static float GetUiScale() => Screen.dpi > 0f ? Mathf.Max(1f, Screen.dpi / 160f) : 1f;

    void OnGUI() {
      var scale = GetUiScale();
      if (_buttonStyle == null) {
        _buttonStyle = new GUIStyle(GUI.skin.button) {
          fontSize = Mathf.RoundToInt(18f * scale),
          alignment = TextAnchor.MiddleLeft,
          padding = new RectOffset(
            Mathf.RoundToInt(12f * scale), Mathf.RoundToInt(12f * scale),
            Mathf.RoundToInt(6f * scale), Mathf.RoundToInt(6f * scale)),
        };
      }

      var safe = Screen.safeArea;
      safe.y = Screen.height - safe.yMax;

      var panel = safe;
      panel.width = Math.Min(256, safe.width / 2);
      panel.height = ( _buttonStyle.lineHeight + _buttonStyle.padding.vertical) * (_menuIsOpen ? 3 : 1) + 0.5f;

      if (_menuIsOpen) {
        using (new GUILayout.AreaScope(panel, GUIContent.none, GUI.skin.box)) {
          if (_augmentedImageDatabase) {
            if (GUILayout.Button(_suppressImageUpdates ? "Image updates: Frozen" : "Image updates: Realtime",
                  _buttonStyle)) {
              _suppressImageUpdates = !_suppressImageUpdates;
            }
          }

          if (_pointCloudMaterial) {
            if (GUILayout.Button(_enablePointCloud ? "Point Cloud: Enabled" : "Point Cloud: Disabled", _buttonStyle)) {
              _enablePointCloud = !_enablePointCloud;
            }
          }

          if (GUILayout.Button("Close menu", _buttonStyle)) {
            _menuIsOpen = false;
          }
        }
      } else {
        if (GUI.Button(new Rect(safe.x, safe.y, 256f, 36f * scale), "Open menu", _buttonStyle)) {
          _menuIsOpen = true;
        }
      }
    }
  }
}
