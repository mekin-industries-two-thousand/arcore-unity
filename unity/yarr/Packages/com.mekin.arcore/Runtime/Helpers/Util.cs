using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Profiling;
using Mekin.ArCore.Interop;

namespace Mekin.ArCore {
  public static class Util {
    // Adapted from https://github.com/google-ar/arcore-android-sdk/blob/main/samples/hello_ar_c/app/src/main/cpp/hello_ar_application.cc#L505-L532
    public static Matrix4x4 ComputeDisplayTransform(ArSession session, ArFrame frame) {
      unsafe {
        var basis = stackalloc Vector2[3];
        basis[0] = new(0, 1);
        basis[1] = new(1, 1);
        basis[2] = new(0, 0);

        var affine = stackalloc Vector2[3];

        frame.TransformCoordinates2d(
          session,
          ArCoordinates2dType.ViewNormalized,
          new(basis, 3),
          ArCoordinates2dType.TextureNormalized,
          new(affine, 3));

        var origin = affine[0];
        var xaxis = affine[1];
        var yaxis = affine[2];

        var displayTransform = Matrix4x4.identity;
        displayTransform.m00 = xaxis.x - origin.x;
        displayTransform.m01 = yaxis.x - origin.x;
        displayTransform.m03 = origin.x;

        displayTransform.m10 = xaxis.y - origin.y;
        displayTransform.m11 = yaxis.y - origin.y;
        displayTransform.m13 = origin.y;

        return displayTransform;
      }
    }

    public static void UpdateMeshFromAugmentedFace(ArSession session, ArAugmentedFace face, Mesh mesh, int submesh = 0,
      bool calculateBounds = true) {
      try {
        Profiler.BeginSample(nameof(UpdateMeshFromAugmentedFace));

        if (mesh == null) {
          throw new ArgumentNullException(nameof(mesh));
        }

        var rightHandedVertices = face.GetMeshVertices(session);

        if (mesh.vertexCount != rightHandedVertices.Length) {
          mesh.Clear();
        }

        using (var leftHandedVertices = new NativeArray<Vector3>(rightHandedVertices.Length, Allocator.Temp)) {
          var vertices = leftHandedVertices;
          for (var i = 0; i < vertices.Length; i++) {
            var v = rightHandedVertices[i];
            vertices[i] = new(v.x, v.y, -v.z);
          }

          mesh.SetVertices(vertices);
        }

        var rightHandedNormals = face.GetMeshNormals(session);
        using (var leftHandedNormals = new NativeArray<Vector3>(rightHandedNormals.Length, Allocator.Temp)) {
          var normals = leftHandedNormals;
          for (var i = 0; i < normals.Length; i++) {
            var n = rightHandedVertices[i];
            normals[i] = new(n.x, n.y, -n.z);
          }

          mesh.SetNormals(normals);
        }

        var arcoreTextureCoordinates = face.GetMeshTextureCoordinates(session);
        using (var unityTextureCoordinates =
               new NativeArray<Vector2>(arcoreTextureCoordinates.Length, Allocator.Temp)) {
          var uvs = unityTextureCoordinates;
          for (var i = 0; i < uvs.Length; i++) {
            uvs[i] = arcoreTextureCoordinates[i];
          }
          mesh.SetUVs(0, unityTextureCoordinates);
        }

        var rightHandedIndices = face.GetMeshTriangleIndices(session);
        using (var leftHandedIndices = new NativeArray<ushort>(rightHandedIndices.Length, Allocator.Temp)) {
          var indices = leftHandedIndices;
          for (var i = 0; i < indices.Length; i += 3) {
            indices[i + 0] = rightHandedIndices[i + 0];
            indices[i + 1] = rightHandedIndices[i + 1];
            indices[i + 2] = rightHandedIndices[i + 2];
          }

          mesh.SetIndices(indices, MeshTopology.Triangles, submesh, calculateBounds);
          mesh.RecalculateTangents();
        }
      } finally {
        Profiler.EndSample();
      }
    }

    public static void UpdateMeshFromPlanePolygon(ArSession session, ArPlane plane, Pose pose, Mesh mesh, int submesh = 0,
      bool calculateBounds = true) {
      try {
        Profiler.BeginSample(nameof(UpdateMeshFromPlanePolygon));

        if (mesh == null) {
          throw new ArgumentNullException(nameof(mesh));
        }

        // Use a native array to avoid GC allocations
        using var polygon = plane.GetRawPolygon(session, Allocator.Temp);

        // The plane polygon is defined in the x-z plane around (0, 0) with normal pointing up (+y).
        // The mesh's GameObject is transformed by the plane's center point.

        // The polygon is always convex, so we can create a triangle mesh by using the center as a common point
        using var vertexArray = new NativeArray<Vector3>(polygon.Length + 1, Allocator.Temp);
        var vertices = vertexArray;
        for (var i = 0; i < polygon.Length; i++) {
          vertices[i] = new(polygon[i].x, 0, -polygon[i].y);
        }
        // intentionally leave the last one at zero

        using var uvArray = new NativeArray<Vector2>(vertexArray.Length, Allocator.Temp);
        var uvs = uvArray;
        var planeRight = pose.rotation * Vector3.right;
        var planeForward = pose.rotation * Vector3.forward;
        for (var i = 0; i < uvs.Length; i++) {
          var vertex = pose.rotation * vertices[i];
          var u = Vector3.Dot(vertex, planeRight);
          var v = Vector3.Dot(vertex, planeForward);
          uvs[i] = new(u, v);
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
        mesh.SetUVs(0, uvs);
        mesh.SetIndices(indices, MeshTopology.Triangles, submesh, calculateBounds);
        mesh.RecalculateTangents();
      } finally {
        Profiler.EndSample();
      }
    }

    public static void SetFrameRate(ArSession session) {
      using var cameraConfig = new ArCameraConfig(session);
      session.GetCameraConfig(cameraConfig);
      cameraConfig.GetFpsRange(session, out _, out var maxFps);
      Application.targetFrameRate = maxFps;
      QualitySettings.vSyncCount = 0; // must set to zero or targetFrameRate is ignored
    }

    public static void WarningTest() {
      PInvoke.ArSession_checkSupported(default, default);
    }
  }
}
