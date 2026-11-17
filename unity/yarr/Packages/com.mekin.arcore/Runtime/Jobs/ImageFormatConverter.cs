using System;
using System.IO;
using Mekin.ArCore.Interop;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Mekin.ArCore {
  public static class ImageFormatConverter {
    [BurstCompile]
    public struct Yuv420888ToRgbaJob : IJobFor {
      public int Width;
      public int YRowStride;
      public int UvRowStride;
      public int UvPixelStride;

      [ReadOnly, NativeDisableParallelForRestriction]
      public NativeSlice<byte> Y;

      [ReadOnly, NativeDisableParallelForRestriction]
      public NativeSlice<byte> U;

      [ReadOnly, NativeDisableParallelForRestriction]
      public NativeSlice<byte> V;

      [WriteOnly, NativeDisableParallelForRestriction]
      public NativeArray<Color32> Rgba;

      public void Execute(int row) {
        var yOffset = row * YRowStride;
        var uvOffset = (row / 2) * UvRowStride;
        var rgbOffset = row * Width;

        for (var x = 0; x < Width; x++) {
          var uvIndex = uvOffset + (x / 2) * UvPixelStride;
          float y = Y[yOffset + x];
          float u = U[uvIndex] - 128;
          float v = V[uvIndex] - 128;

          Rgba[rgbOffset + x] = new Color32(
            (byte) math.clamp(y + 1.402f * v, 0, 255),
            (byte) math.clamp(y - 0.3456f * u - 0.7145f * v, 0, 255),
            (byte) math.clamp(y + 1.7710f * u, 0, 255),
            255);
        }
      }
    }

    public static JobHandle ScheduleYuv420888ToRgbaJob(ArSession session, ArImage image,
      NativeArray<Color32> destinationPixels,
      JobHandle dependency = default) {
      if (image.GetFormat(session) != ArImageFormat.Yuv420888) {
        throw new ArgumentException(
          $"Invalid image format. Expected {ArImageFormat.Yuv420888} but is {image.GetFormat(session)}",
          nameof(image));
      }

      var width = image.GetWidth(session);
      var height = image.GetHeight(session);
      if (destinationPixels.Length != width * height) {
        throw new ArgumentException($"Invalid image data. Expected {width * height} pixels but got {destinationPixels.Length}",
          nameof(destinationPixels));
      }

      var planeCount = image.GetNumberOfPlanes(session);
      if (planeCount != 3)
        throw new InvalidOperationException($"Invalid planar image data. Expected 3 planes but got {planeCount}");

      var uRowStride = image.GetPlaneRowStride(session, 1);
      var vRowStride = image.GetPlaneRowStride(session, 2);
      if (uRowStride != vRowStride)
        throw new InvalidDataException($"UV row stride mismatch {uRowStride} != {vRowStride}");

      var uPixelStride = image.GetPlanePixelStride(session, 1);
      var vPixelStride = image.GetPlanePixelStride(session, 2);
      if (uPixelStride != vPixelStride)
        throw new InvalidDataException($"UV pixel stride mismatch {uPixelStride} != {vPixelStride}");

      var job = new Yuv420888ToRgbaJob {
        Width = width,
        YRowStride = image.GetPlaneRowStride(session, 0),
        UvRowStride = uRowStride,
        UvPixelStride = uPixelStride,
        Y = image.GetPlaneData(session, 0).AsNativeSlice(),
        U = image.GetPlaneData(session, 1).AsNativeSlice(),
        V = image.GetPlaneData(session, 2).AsNativeSlice(),
        Rgba = destinationPixels,
      }.ScheduleParallel(height, 1, dependency);

      return job;
    }
  }
}
