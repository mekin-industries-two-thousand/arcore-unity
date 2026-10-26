using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mekin.ArCore;
using Mekin.ArCore.Interop;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Mekin.ARCoreSamples {
  public class ARCore : MonoBehaviour {
    [SerializeField] Camera _camera;

    [SerializeField] Transform _hitTestObject;

    [SerializeField] ScriptableRendererData _rendererData;

    [SerializeField] Transform _planePrefab;

    readonly Dictionary<ArPlane, Transform> _planes = new();

    readonly HashSet<ArPlane> _existingPlanes = new();
    readonly HashSet<ArPlane> _destroyedPlanes = new();

    ARCoreRenderFeature _renderFeature;

    ArFrame _frame;

    ARCoreManager _arCoreManager;

    void Start() {
      if (_hitTestObject) {
        _hitTestObject.gameObject.SetActive(false);
      }

      if (_rendererData) {
        if (_rendererData.TryGetRendererFeature(out _renderFeature)) {
          Debug.Log($"Got reference to {nameof(ARCoreRenderFeature)}");
        } else {
          Debug.LogError($"Unable to get render feature of type {nameof(ARCoreRenderFeature)}");
        }
      }

      StartArCore();
    }

    void OnDestroy() {
      if (_arCoreManager != null) {
        _arCoreManager.Dispose();
      }
    }

    void OnEndContextRendering(ScriptableRenderContext context, List<Camera> cameras) {
      StartNextARCoreFrame();
    }

    async Task StartNextARCoreFrame() {
      if (_arCoreManager != null) {
        if (_frame.IsNull) {
          _frame = new ArFrame(_arCoreManager.Session);
        }

        lock (_arCoreManager.Mutex) {
          // Make sure we aren't in the middle of a frame update
        }

        // Call update on the render thread and wait for the result
        var status = await _arCoreManager.UpdateAsync(_frame);
        if (status != ArStatus.Success) {
          Debug.LogError($"ARCore update => {status}");
        }
      }
    }

    void Update() {
      var frameCount = Time.frameCount;
      if (_arCoreManager != null) {
        // if (_arCoreManager.UpdatePending) {
        //   Debug.Log($"{frameCount} Skiping ARCore update because an updating is pending");
        //   return;
        // }

        var session = _arCoreManager.Session;
        var frame = _frame;

        /*if (status != ArStatus.Success) {
          Debug.LogError($"ARCore update => {status}");
        } else*/ {
          Profiler.BeginSample("Acquire Mutex");
          lock (_arCoreManager.Mutex) {
            Profiler.EndSample();

            Profiler.BeginSample("SetDisplayGeometry");
            session.SetDisplayGeometry(Screen.orientation, Screen.width, Screen.height);
            Profiler.EndSample();

            if (_renderFeature) {
              Profiler.BeginSample("Render Params");

              var cameraName = frame.GetCameraTextureName(session);
              if (cameraName != 0) {
                var displayTransform = Util.ComputeDisplayTransform(session, frame);

                using var camera = frame.AcquireCamera(session);
                using var intrinsics = new ArCameraIntrinsics(session);
                camera.GetTextureIntrinsics(session, intrinsics);
                intrinsics.GetImageDimensions(session, out var width, out var height);

                _renderFeature.UpdateTextureParameters(width, height, cameraName, displayTransform);
              } else {
                Debug.LogWarning($"camera texture is 0 -- skipping camera render");
              }

              Profiler.EndSample();
            }

            // Get a temporary pose object to be reused a few times below
            using var arPose = new ArPose(session, Pose.identity);

            // Update camera properties
            if (_camera) {
              Profiler.BeginSample("Camera Params");

              using var arCamera = frame.AcquireCamera(session);

              arCamera.GetDisplayOrientedPose(session, arPose);
              var cameraPose = arPose.GetPose(session);
              _camera.transform.SetLocalPositionAndRotation(cameraPose.position, cameraPose.rotation);

              _camera.projectionMatrix =
                arCamera.GetProjectionMatrix(session, _camera.nearClipPlane, _camera.farClipPlane);

              Profiler.EndSample();
            }

            // See if we detected any planes
            Profiler.BeginSample("Update Planes");
            using (var list = new ArTrackableList(session)) {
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
                var subsumedBy = plane.AcquireSubsumedBy(session);
                if (!subsumedBy.IsNull) {
                  subsumedBy.Release();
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
                  planeObj.name = $"Plane {plane.ToIntPtr()}";
                  if (planeObj.TryGetComponent<MeshFilter>(out var filter)) {
                    // Force a new mesh on instantiation
                    mesh = filter.mesh;
                  }

                  _planes.Add(plane, planeObj);
                } else if (planeObj.TryGetComponent<MeshFilter>(out var filter)) {
                  // We already have a reference to it, so it is safe to release this reference
                  plane.Release();

                  // If the GameObject already exists, then just get the sharedMesh
                  mesh = filter.sharedMesh;
                }

                planeObj.SetLocalPositionAndRotation(pose.position, pose.rotation);

                if (mesh) {
                  Profiler.BeginSample("Update Mesh");
                  // TODO(tim): Use jobs

                  // Use a native array to avoid GC allocations
                  using var polygon = plane.GetPolygon(session, Allocator.Temp);

                  // The plane polygon is defined in the x-z plane around (0, 0) with normal pointing up (+y).
                  // The mesh's GameObject is transformed by the plane's center point.

                  // The polygon is always convex, so we can create a triangle mesh by using the center as a common point
                  using var vertexArray = new NativeArray<Vector3>(polygon.Length + 1, Allocator.Temp);
                  var vertices = vertexArray;
                  for (var i = 0; i < polygon.Length; i++) {
                    vertices[i] = new(polygon[i].x, 0, polygon[i].y);
                  }

                  using var normalArray = new NativeArray<Vector3>(vertices.Length, Allocator.Temp);
                  var normals = normalArray;
                  for (var i = 0; i < normals.Length; i++) {
                    normals[i] = Vector3.up;
                  }

                  using var indexArray = new NativeArray<int>(polygon.Length * 3, Allocator.Temp);
                  var indices = indexArray;
                  for (var i = 0; i < polygon.Length; i++) {
                    indices[i * 3 + 0] = polygon.Length;
                    indices[i * 3 + 1] = (i + 1) % polygon.Length;
                    indices[i * 3 + 2] = i;
                  }

                  if (mesh.vertexCount != vertices.Length) {
                    mesh.Clear();
                  }

                  mesh.SetVertices(vertices);
                  mesh.SetNormals(normals);
                  mesh.SetIndices(indices, MeshTopology.Triangles, 0, calculateBounds: true);

                  Profiler.EndSample();
                }
              }

              Profiler.BeginSample("Remove destroyed planes");
              // Collect all existing planes
              _existingPlanes.Clear();
              session.GetAllTrackables<ArPlane>(list);
              foreach (var plane in list.ToEnumerable<ArPlane>(session)) {
                using (plane) {
                  _existingPlanes.Add(plane);
                }
              }

              // Now find planes in our dictionary that no longer exist
              _destroyedPlanes.Clear();
              foreach (var (plane, planeObj) in _planes) {
                var subsumedBy = plane.AcquireSubsumedBy(session);
                if (!subsumedBy.IsNull || !_existingPlanes.Contains(plane)) {
                  // Plane doesn't exist; destroy it.
                  if (planeObj.TryGetComponent<MeshFilter>(out var meshFilter)) {
                    if (meshFilter.sharedMesh) {
                      Destroy(meshFilter.sharedMesh);
                    }
                  }

                  Destroy(planeObj.gameObject);
                  _destroyedPlanes.Add(plane);
                }

                if (!subsumedBy.IsNull) {
                  subsumedBy.Release();
                }
              }

              // Finally, remove them. This has to be separate from the above loop because we can't modify the
              // dictionary while iterating it.
              foreach (var plane in _destroyedPlanes) {
                _planes.Remove(plane);
              }
              Profiler.EndSample();
            }
            Profiler.EndSample();

            // Do a raycast
            var hitSomething = false;
            if (Touchscreen.current != null) {
              var touch = Touchscreen.current.primaryTouch;
              if (touch is {isInProgress: true}) {
                Profiler.BeginSample("Raycast");

                using var rayHitList = new ArHitResultList(session);
                frame.HitTestRay(session, _camera.ScreenPointToRay(touch.position.ReadValue()), rayHitList);

                foreach (var hit in rayHitList.ToEnumerable(session)) {
                  hit.GetHitPose(session, arPose);
                  var hitPose = arPose.GetPose(session);

                  // First is closest, so only set position if first
                  if (_hitTestObject && !hitSomething) {
                    _hitTestObject.SetLocalPositionAndRotation(hitPose.position, hitPose.rotation);
                  }

                  hitSomething = true;
                }

                Profiler.EndSample();
              }
            }

            if (_hitTestObject && hitSomething) {
              _hitTestObject.gameObject.SetActive(true);
            }
          }
        }
      }

      // var startTime = Time.realtimeSinceStartup;
      // while ((Time.realtimeSinceStartup - startTime) * 1000f < 30f) {
      //   Thread.Yield();
      // }
    }

    async void StartArCore() {
      try {
        var availability = await ArCoreApk.CheckAvailabilityAsync();
        Debug.Log($"ARCore availability: {availability}");

        if (availability == ArAvailability.SupportedInstalled) {
          const string cameraPermission = "android.permission.CAMERA";
          if (!Permission.HasUserAuthorizedPermission(cameraPermission)) {
            Debug.Log($"Requesting camera permission");

            var permissionManager = new PermissionManager();
            var permissionStatus = await permissionManager.RequestPermissionAsync("android.permission.CAMERA");
            Debug.Log($"Camera permission {permissionStatus}");

            if (permissionStatus != PermissionStatus.Granted) {
              Debug.Log($"Camera permisison not granted; stop trying to make AR a thing.");
              return;
            }
          }

          var status = ArSession.Create(out var session);
          Debug.Log($"Create session: {status}, {session.ToIntPtr()}");

          if (status == ArStatus.Success) {
            using var config = new ArConfig(session);

            config.SetPlaneFindingMode(session, ArPlaneFindingMode.HorizontalAndVertical);
            config.SetFocusMode(session, ArFocusMode.Auto);
            config.SetUpdateMode(session, ArUpdateMode.Blocking);

            Debug.Log($"graphicsDeviceType={SystemInfo.graphicsDeviceType}");

            switch (SystemInfo.graphicsDeviceType) {
              case GraphicsDeviceType.OpenGLES3: {
                // Use OpenGL
                config.SetTextureUpdateMode(session, ArTextureUpdateMode.BindToTextureExternalOes);

                // Create textures for ARCore to use. Multithreaded requires at least 2.
                Debug.Log("Waiting for textures to be created on the render thread");
                var textures = await OpenGL.GenTexturesAsync(SystemInfo.graphicsMultiThreaded ? 2 : 1);
                Debug.Log($"{textures.Length} textures created: [{string.Join(", ", textures)}]");

                session.SetCameraTextureNames(textures);
            } break;
              case GraphicsDeviceType.Vulkan: {
                config.SetTextureUpdateMode(session, ArTextureUpdateMode.ExposeHardwareBuffer);
              } break;
              default: {
                Debug.LogError($"{SystemInfo.graphicsDeviceType} is not supported.");
              } break;
            }

            status = session.Configure(config);
            Debug.Log($"ArSession_configure => {status}");

            using (var cameraConfigList = new ArCameraConfigList(session)) {
              using var filter = new ArCameraConfigFilter(session);
              // filter.SetFacingDirection(session, ArCameraConfigFacingDirection.Back);
              // filter.SetTargetFps(session, (uint)ArCameraConfigTargetFps.Fps60);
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
                  $"depth_usage={cameraConfig.GetDepthSensorUsage(session)}");

                if (maxFps >= 60) {
                  Debug.Log($"Setting config with maxfps {maxFps}");
                  session.SetCameraConfig(cameraConfig);
                }
              }
            }

            if (status == ArStatus.Success) {
              status = session.Resume();
              Debug.Log($"ArSession_resume: {status}");

              if (status == ArStatus.Success) {
                _arCoreManager = new(session);

                RenderPipelineManager.endContextRendering += OnEndContextRendering;
              }
            }
          }
        }
      } catch (Exception e) {
        Debug.LogException(e);
      }
    }
  }
}
