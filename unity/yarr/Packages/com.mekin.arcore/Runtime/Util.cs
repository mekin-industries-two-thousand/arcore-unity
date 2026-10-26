using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Profiling;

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

    public static void UpdateMeshFromPlanePolygon(ArSession session, ArPlane plane, Mesh mesh, int submesh = 0,
      bool calculateBounds = true) {
      try {
        Profiler.BeginSample(nameof(UpdateMeshFromPlanePolygon));

        if (mesh == null) {
          throw new ArgumentNullException(nameof(mesh));
        }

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
        mesh.SetIndices(indices, MeshTopology.Triangles, submesh, calculateBounds);
      } finally {
        Profiler.EndSample();
      }
    }
  }
}
