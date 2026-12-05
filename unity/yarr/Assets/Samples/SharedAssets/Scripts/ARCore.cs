using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mekin.ArCore;
using Mekin.ArCore.Interop;
using Mekin.ArCore.Urp;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;
using UnityEngine.UI;
using ImageConversion = Mekin.ArCore.ImageConversion;

namespace MekinARCoreSamples {
  public class ARCore : MonoBehaviour {
    [Tooltip("Configuration options for the ARCore session. Create one from the context menu > Mekin > ARCore > Config")]
    [SerializeField] SessionConfig _config;

    [Header("Camera")]
    [SerializeField] Camera _camera;
    [SerializeField] ArCameraConfigFacingDirection _cameraFacingDirection = ArCameraConfigFacingDirection.Back;
    [SerializeField] bool _passthroughEnabled = true;

    [Header("Ray cast")]
    [SerializeField] Transform _hitTestPrefab;
    [SerializeField] Transform _projectilePrefab;
    Transform _hitTestObject;

    [Header("Anchors")]
    [SerializeField] Transform _anchorPrefab;

    [Header("Depth")]
    [SerializeField] Material _pointCloudMaterial;
    [SerializeField] bool _visualizePointCloud;
    GraphicsBuffer _pointCloudGraphicsBuffer;
    static readonly int s_Points = Shader.PropertyToID("_Points");

    [Header("Plane Tracking")]
    [SerializeField] Transform _planePrefab;

    [Header("Image Tracking")]
    [SerializeField] Transform _augmentedImagePrefab;
    bool _suppressImageUpdates;

    [Header("Face Tracking")]
    [SerializeField] Transform _augmentedFacePrefab;
    [SerializeField] Transform _augmentedFaceRegionPrefab;

    [Header("Camera Image")]
    [SerializeField] Image _uiImage;
    [SerializeField, Tooltip("How to account for device and sensor rotation when rendering the camera image pixels.")]
    CameraImageTransformOptions _transformOptions;
    [SerializeField] CameraImageFormat _cameraImageFormat;

    bool _menuIsOpen;
    bool _hostAnchorRequested;
    bool _resolveAnchorRequested;
    ArFeatureMapQuality _featureMapQuality;
    const string k_CloudAnchorKey = "cloud-anchor-id";

    public enum CameraImageFormat {
      Color,
      Grayscale,
    }

    public enum CameraImageTransformOptions {
      None,

      /// <summary>
      /// Rearranges the raw pixel data in the texture data (applies mirroring and rotation).
      /// </summary>
      ReorderPixels,

      /// <summary>
      /// Uses the native pixel order, but applies a GPU transformation to render the texture in the correct orientation.
      /// </summary>
      ApplyTransform,

      /// <summary>
      /// Cycles through the available pixel reordering options on screen touch.
      /// </summary>
      TouchToCycle,
    }

    Texture2D _cameraImage;

    public struct CameraImageConversionData {
      public JobHandle Job;
      public ArImage Image;
    }

    CameraImageConversionData? _cameraImageConversionData;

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
    readonly Dictionary<ArInstantPlacementPoint, InstantPlacementAnchor> _instantPlacementPoints = new();
    readonly Dictionary<ArAnchor, Transform> _anchors = new();
    readonly HashSet<ArPlane> _planesToRemove = new();

    ARCoreCameraPassthroughRendererFeature _cameraPassthroughRendererFeature;

    ARCoreManager _manager;

    int _tapCount;

    struct ProfilerScope : IDisposable {
      public ProfilerScope(string name) => Profiler.BeginSample(name);
      public void Dispose() => Profiler.EndSample();
    }

    void Start() => StartAsync().LogExceptionsAndForget();

    async Awaitable StartAsync() {
      if (_hitTestPrefab) {
        _hitTestObject = Instantiate(_hitTestPrefab, parent: transform);
        _hitTestObject.gameObject.SetActive(false);
      }

      if (SampleUtil.TryGetRendererFeature(out _cameraPassthroughRendererFeature)) {
        Debug.Log($"Got reference to {nameof(ARCoreCameraPassthroughRendererFeature)}");
      } else {
        Debug.LogError($"Unable to get render feature of type {nameof(ARCoreCameraPassthroughRendererFeature)}");
      }

      var availability = await ARCoreManager.InstallARCoreIfNecessary();
      Debug.Log($"ARCore availability: {availability}");

      if (availability == ArAvailability.SupportedInstalled) {
        const string cameraPermission = "android.permission.CAMERA";
        if (!Permission.HasUserAuthorizedPermission(cameraPermission)) {
          var permissionManager = new AsyncPermissionManager();
          var permissionStatus = await permissionManager.RequestPermissionAsync(cameraPermission);
          Debug.Log($"Camera permission {permissionStatus}");

          if (permissionStatus != PermissionStatus.Granted) {
            Debug.LogWarning($"Camera permisison not granted; abort starting ARCore.");
            return;
          }
        }

        if (ArSession.Create(out var session)
            .OrLogErrorFormat("ArSession creation failed: {0}")
            .Success()) {

          if (_config == null) {
            Debug.LogWarning($"No config specified; using a default configuration");
          }

          using var config = _config ? await _config.ToArConfigAsync(session) : new ArConfig(session);

          using (var cameraConfigList = new ArCameraConfigList(session)) {
            using var manager = ACameraManager.Create();
            using var filter = new ArCameraConfigFilter(session);
            filter.SetFacingDirection(session, _cameraFacingDirection);

            session.GetSupportedCameraConfigsWithFilter(filter, cameraConfigList);
            Debug.Log($"Number of camera configs matching filter: {cameraConfigList.GetSize(session)}");
            foreach (var cameraConfig in cameraConfigList.ToEnumerable(session)) {
              cameraConfig.GetFpsRange(session, out var minFps, out var maxFps);
              cameraConfig.GetImageDimensions(session, out var width, out var height);

              Debug.Log(
                $"cameraId={cameraConfig.GetCameraIdString(session)}, " +
                $"fps range=({minFps}, {maxFps}), " +
                $"size={width}x{height}, " +
                $"facing={cameraConfig.GetFacingDirection(session)}, " +
                $"depth_usage={cameraConfig.GetDepthSensorUsage(session)}, " +
                $"sensor_orientation={manager.GetSensorOrientation(session, cameraConfig)}");

              session.SetCameraConfig(cameraConfig);
            }
          }

          _manager = await ARCoreManager.CreateAsync(session, config);
        }
      } else {
        Debug.LogError($"ARCore is not available.");
        enabled = false;
      }
    }

    void OnDestroy() {
      _pointCloudGraphicsBuffer?.Release();
      _manager?.DisposeAsync();
    }

    void LateUpdate() {
      if (_cameraImageConversionData.HasValue) {
        // Ensure job is complete
        _cameraImageConversionData.Value.Job.Complete();

        // Release the ArImage; if we don't we quickly exhaust the image resource
        _cameraImageConversionData.Value.Image.Release();

        // Update Texture2D
        _cameraImage.Apply(updateMipmaps: false);

        _cameraImageConversionData = null;
      }
    }

    void OnApplicationPause(bool pauseStatus) => _manager?.OnPause(pauseStatus);

    void FireProjectile(Ray ray, Vector3? target = null) {
      if (_projectilePrefab) {
        var projectile = Instantiate(_projectilePrefab, ray.origin, Quaternion.identity);
        if (projectile.TryGetComponent<Rigidbody>(out var body)) {
          var force = ray.direction * 200f;
          if (target.HasValue) {
            var flightTime = .5f;
            var deltaPosition = target.Value - ray.origin;
            body.linearVelocity = deltaPosition / flightTime - Physics.gravity * (.5f * flightTime);
          } else {
            body.AddForce(force);
          }
        }
      }
    }

    void Update() {
      if (Touchscreen.current != null) {
        if (Touchscreen.current.primaryTouch.press.wasReleasedThisFrame) {
          _tapCount++;
        }
      }

      if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) {
        var ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        var groundPosition = new Vector3(ray.origin.x, 0, ray.origin.z);
        var direction = new Vector3(ray.direction.x, 0, ray.direction.z);

        FireProjectile(ray, groundPosition + direction * 10f);
      }

      if (_manager == null) return;

      var session = _manager.Session;
      using var frame = new ArFrame(session);

      // Update ARCore
      if (!_manager.Update(frame).Success()) return;

      // Update passthrough
      if (_cameraPassthroughRendererFeature) {
        if (_passthroughEnabled) {
          // This is not free so let's not do it if we aren't trying to render passthrough
          _manager.UpdateCameraTexture(frame, _cameraPassthroughRendererFeature);
        }

        _cameraPassthroughRendererFeature.SetActive(_passthroughEnabled);
      }

      // Get a temporary pose object to be reused a few times below
      using var arPose = new ArPose(session);

      // Update camera properties
      if (_camera) {
        using (new ProfilerScope("Camera Params")) {
          using var arCamera = frame.AcquireCamera(session);
          if (arCamera.GetTrackingState(session) == ArTrackingState.Tracking) {
            arCamera.GetDisplayOrientedPose(session, arPose);
            var cameraPose = arPose.GetPose(session);
            _camera.transform.SetLocalPositionAndRotation(cameraPose.position, cameraPose.rotation);

            _camera.projectionMatrix =
              arCamera.GetProjectionMatrix(session, _camera.nearClipPlane, _camera.farClipPlane);
          } else {
            // You can query camera.GetTrackingFailureReason(session) to find out more information if tracking fails
          }
        }
      }

      if (_camera && _config && _config.CloudAnchorMode == ArCloudAnchorMode.Enabled) {
        using (var pose = new ArPose(session, new Pose(_camera.transform.position, _camera.transform.rotation))) {
          if (session.EstimateFeatureMapQualityForHosting(pose, out var featureMapQuality).Success()) {
            _featureMapQuality = featureMapQuality;
          }

          if (_hostAnchorRequested) {
            _hostAnchorRequested = false;
            var status = session.AcquireNewAnchor(pose, out var anchor)
              .OrLogErrorFormat("Failed to create anchor: {0}");
            if (status.Success()) {
              using (anchor) {
                WaitForCloudAnchor(session.HostCloudAnchorAsync(anchor, 1))
                  .LogExceptionsAndForget();
              }
            }
          }
        }

        if (_resolveAnchorRequested) {
          _resolveAnchorRequested = false;
          WaitToResolveCloudAnchor(session, PlayerPrefs.GetString(k_CloudAnchorKey))
            .LogExceptionsAndForget();
        }
      }

      if (_uiImage) {
        Debug.Assert(_cameraImageConversionData == null, "An image conversion is already in progress");

        using (new ProfilerScope("Camera Image")) {
          var status = frame.AcquireCameraImage(session, out var image);

          if (status.Success()) {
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

            // This just schedules the job; we process the results in LateUpdate
            var job = ImageConversion.ScheduleYuv420888ToRgbaJob(session, image,
              destinationPixels: _cameraImage.GetRawTextureData<Color32>(),
              options,
              color: _cameraImageFormat == CameraImageFormat.Color);

            // Save this info and check for completion in LateUpdate
            _cameraImageConversionData = new CameraImageConversionData {
              Job = job,
              Image = image,
            };
          }
        }
      }

      if (_pointCloudMaterial && _visualizePointCloud) {
        using (new ProfilerScope("Point cloud")) {
          if (frame.AcquirePointCloud(session, out var pointCloud).Success()) {
            using (pointCloud) {
              var pointCloudData = pointCloud.GetDataSpan(session);
              if (pointCloudData.Length > 0) {
                if (_pointCloudGraphicsBuffer == null || _pointCloudGraphicsBuffer.count < pointCloudData.Length) {
                  _pointCloudGraphicsBuffer?.Release();

                  // ARCore provides an array of Vector4s representing (x, y, z, confidence)
                  _pointCloudGraphicsBuffer = new(
                    GraphicsBuffer.Target.Structured,
                    GraphicsBuffer.UsageFlags.LockBufferForWrite,
                    Mathf.NextPowerOfTwo(pointCloudData.Length),
                    stride: 16 /* sizeof(Vector4) */) {
                    name = "Point Cloud",
                  };
                }

                // Copy point cloud data directly into graphics buffer
                pointCloud
                  .GetDataSpan(session)
                  .CopyTo(_pointCloudGraphicsBuffer.LockBufferForWrite<Vector4>(0, pointCloudData.Length));
                _pointCloudGraphicsBuffer.UnlockBufferAfterWrite<Vector4>(pointCloudData.Length);

                // Render
                _pointCloudMaterial.SetBuffer(s_Points, _pointCloudGraphicsBuffer);
                Graphics.RenderPrimitives(new RenderParams(_pointCloudMaterial) {
                  worldBounds = new Bounds(Vector3.zero, Vector3.one * 1000f)
                }, MeshTopology.Triangles, 6, pointCloudData.Length);
              }
            }
          }
        }
      }

      using (new ProfilerScope("Anchors")) {
        using (var anchorList = new ArAnchorList(session)) {
          frame.GetUpdatedAnchors(session, anchorList);
          foreach (var anchor in anchorList.ToEnumerable(session)) {
            using (anchor) {
              // enumerating the anchor list creates a strong reference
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
              if (_instantPlacementPoints.TryGetValue(point, out var data) && data.Transform) {
                var trackingMethod = point.GetTrackingMethod(session);
                point.GetPose(session, arPose);
                var pointPose = arPose.GetPose(session);
                data.Transform.SetLocalPositionAndRotation(pointPose.position, pointPose.rotation);

                data.Anchor.GetPose(session, arPose);
                var anchorPose = arPose.GetPose(session);
                // Debug.Log(
                //   $"IP={trackingMethod} {pointPose}, Anchor({data.Anchor.ToIntPtr()})={data.Anchor.GetTrackingState(session)} {anchorPose}");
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
                  mesh.MarkDynamic();

                  if (planeObj.TryGetComponent<MeshCollider>(out var meshCollider)) {
                    meshCollider.convex = false;
                    meshCollider.sharedMesh = mesh;
                  }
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
                if (planeObj.TryGetComponent<MeshCollider>(out var meshCollider)) {
                  // Rebake the physics mesh
                  meshCollider.sharedMesh = null;
                  meshCollider.sharedMesh = mesh;
                }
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
      if (Touchscreen.current != null) {
        Vector3? hitPosition = null;
        var touch = Touchscreen.current.primaryTouch;
        if (touch.isInProgress) {
          using (new ProfilerScope("Raycast")) {
            using var rayHitList = new ArHitResultList(session);
            frame.HitTestRay(session, _camera.ScreenPointToRay(touch.position.ReadValue()), rayHitList);
            foreach (var hit in rayHitList.ToEnumerable(session)) {
              hit.GetHitPose(session, arPose);
              var hitPose = arPose.GetPose(session);

              using var trackable = hit.AcquireTrackable(session);
              if (!trackable.IsNull && trackable.GetType(session) == ArTrackableType.Plane) {
                var plane = (ArPlane) trackable;
                if (!plane.IsPoseInPolygon(session, arPose)) {
                  // ARCore docs say:
                  // Significant geometric leeway is given when returning hit results.
                  // For example, a plane hit may be generated if the ray came close, but did not actually hit within
                  // the plane extents or plane bounds (ArPlane_isPoseInExtents and ArPlane_isPoseInPolygon can be used
                  // to determine these cases).
                  continue;
                }
              }

              // First is closest, so only set position if first
              if (!hitPosition.HasValue) {
                hitPosition = hitPose.position;
                if (_hitTestObject) {
                  _hitTestObject.SetLocalPositionAndRotation(hitPose.position, hitPose.rotation);
                }
              }
            }
          }
        }

        if (_hitTestObject && hitPosition.HasValue) {
          _hitTestObject.gameObject.SetActive(true);
        }

        if (touch.press.wasPressedThisFrame) {
          var ray = _camera.ScreenPointToRay(Touchscreen.current.primaryTouch.position.ReadValue());
          var target = hitPosition;
          if (target == null) {
            // Pick a point on the "floor" about 2 meters away
            var originHeight = 1.67f;
            var floor = new Vector3(ray.origin.x, -originHeight, ray.origin.z);
            target = floor + new Vector3(ray.direction.x, 0, ray.direction.z) * 2f;
          }

          FireProjectile(ray, target);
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
                  var instantPlacementPoint = (ArInstantPlacementPoint) trackable;
                  if (!_instantPlacementPoints.ContainsKey(instantPlacementPoint)) {
                    instantPlacementPoint.GetPose(session, arPose);

                    // Docs say to perform an instant placement hit-test, then create a new anchor using the
                    // instant placement point's pose. This will create an anchor that is "attached" to the instant
                    // placement point. From here on, we can just keep track of the anchor.
                    if (instantPlacementPoint.AcquireNewAnchor(session, arPose, out var anchor)
                        .OrLogErrorFormat("Failed to acquire new anchor: {0}")
                        .Success()) {

                      // Note the initial instant placement pose might be approximate, based on the distance we
                      // provided to HitTestInstantPlacement. In this case, the anchor will likely "jump" to the
                      // correct pose after a few frames. You can detect when this happens by checking the
                      // instant placement point's tracking method:
                      // - ArInstantPlacementPointTrackingMethod.ScreenspaceWithApproximateDistance
                      // - ArInstantPlacementPointTrackingMethod.FullTracking

                      var anchorTransform = InstantiateAnchorPrefab(session, anchor);
                      _instantPlacementPoints.Add(instantPlacementPoint, new InstantPlacementAnchor {
                        Anchor = anchor,
                        Transform = anchorTransform,
                      });

                      Debug.Log($"Created new instant placement anchor {anchor.ToIntPtr()} at {anchorTransform} " +
                                $"with {instantPlacementPoint.GetTrackingMethod(session)}");
                    }
                  }
                } else {
                  Debug.LogWarning($"Instant placement hit test returned a {trackable.GetType(session)}");
                }
              }
            }
          }
        }
      }
    }

    Transform InstantiateAnchorPrefab(ArSession session, ArAnchor anchor) {
      var anchorTransform = Instantiate(_anchorPrefab, parent: transform, worldPositionStays: false);
      _anchors.Add(anchor, anchorTransform);

      using (var arPose = new ArPose(session)) {
        anchor.GetPose(session, arPose);
        var pose = arPose.GetPose(session);
        anchorTransform.SetLocalPositionAndRotation(pose.position, pose.rotation);
      }

      return anchorTransform;
    }

    async Awaitable WaitToResolveCloudAnchor(ArSession session, string anchorId) {
      Debug.Log($"Starting resolve anchor");
      var startTime = Time.realtimeSinceStartup;
      var anchor = await session.ResolveAndAcquireCloudAnchorAsync(anchorId);
      Debug.Log($"Resolved cloud anchor {anchorId} in {Time.realtimeSinceStartup - startTime} seconds");
      InstantiateAnchorPrefab(session, anchor);
    }

    async Awaitable WaitForCloudAnchor(Task<string> task) {
      var anchorId = await task;
      Debug.Log($"Hosted new cloud anchor: {anchorId}");
      PlayerPrefs.SetString(k_CloudAnchorKey, anchorId);
    }

    static class Style {
      public static float Scale => Screen.dpi > 0f ? Mathf.Max(1f, Screen.dpi / 160f) : 1f;

      public static readonly GUIStyle Button = new(GUI.skin.button) {
        fontSize = Mathf.RoundToInt(18f * Scale),
        alignment = TextAnchor.MiddleLeft,
        padding = new RectOffset(
          Mathf.RoundToInt(12f * Scale), Mathf.RoundToInt(12f * Scale),
          Mathf.RoundToInt(6f * Scale), Mathf.RoundToInt(6f * Scale)),
      };
    }

    void OnGUI() {
      var safe = Screen.safeArea;
      safe.y = Screen.height - safe.yMax;

      var panel = safe;
      panel.width = Math.Min(400f * Style.Scale, safe.width / 2);
      panel.height = (Style.Button.lineHeight + Style.Button.padding.vertical) * (_menuIsOpen ? 4 : 1) + 0.5f;

      if (_menuIsOpen) {
        using (new GUILayout.AreaScope(panel, GUIContent.none, GUI.skin.box)) {
          if (_augmentedImages.Count > 0) {
            if (GUILayout.Button(_suppressImageUpdates ? "Image updates: Frozen" : "Image updates: Realtime",
                  Style.Button)) {
              _suppressImageUpdates = !_suppressImageUpdates;
            }
          }

          if (_pointCloudMaterial) {
            if (GUILayout.Button(_visualizePointCloud ? "Point Cloud: Enabled" : "Point Cloud: Disabled",
                  Style.Button)) {
              _visualizePointCloud = !_visualizePointCloud;
            }
          }

          if (_uiImage) {
            if (GUILayout.Button(_cameraImageFormat == CameraImageFormat.Color ? "Camera Image: Color" : "Camera Image: Grayscale",
                  Style.Button)) {
              _cameraImageFormat = _cameraImageFormat == CameraImageFormat.Color
                ? CameraImageFormat.Grayscale
                : CameraImageFormat.Color;
            }
          }

          if (GUILayout.Button(_passthroughEnabled ? "Passthrough: Enabled" : "Passthrough: Disabled",
                Style.Button)) {
            _passthroughEnabled = !_passthroughEnabled;
          }

          if (_config && _config.CloudAnchorMode == ArCloudAnchorMode.Enabled) {
            if (GUILayout.Button($"Host cloud anchor ({_featureMapQuality})", Style.Button)) {
              _hostAnchorRequested = true;
            }

            if (PlayerPrefs.HasKey(k_CloudAnchorKey)) {
              if (GUILayout.Button("Resolve cloud anchor", Style.Button)) {
                _resolveAnchorRequested = true;
              }
            }
          }

          if (GUILayout.Button("Close menu", Style.Button)) {
            _menuIsOpen = false;
          }
        }
      } else if (GUI.Button(new Rect(safe.x, safe.y, 256f * Style.Scale, 36f * Style.Scale), "Open menu",
                   Style.Button)) {
        _menuIsOpen = true;
      }
    }
  }
}
