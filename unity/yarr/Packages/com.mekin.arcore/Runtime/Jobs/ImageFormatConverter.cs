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
      public int Width, Height;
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

      public Options Options;

      public void Execute(int row) {
        var inputY = Options.MirrorY ? Height - 1 - row : row;
        var yOffset = inputY * YRowStride;
        var uvOffset = (inputY / 2) * UvRowStride;

        int rgbIndex, rgbStep;
        switch (Options.Rotation) {
          case ASurfaceRotation.Rotation90: {
            rgbIndex = Height - 1 - row;
            rgbStep = Height;
          } break;
          case ASurfaceRotation.Rotation180: {
            rgbIndex = (Height - 1 - row) * Width + Width - 1;
            rgbStep = -1;
          } break;
          case ASurfaceRotation.Rotation270: {
            rgbIndex = (Width - 1) * Height + row;
            rgbStep = -Height;
          } break;
          case ASurfaceRotation.Rotation0:
          default: {
            rgbIndex = row * Width;
            rgbStep = 1;
          } break;
        }

        var yuvX = Options.MirrorX ? Width - 1 : 0;
        var yuvStep = Options.MirrorX ? -1 : 1;
        for (var x = 0; x < Width; x++, yuvX += yuvStep, rgbIndex += rgbStep) {
          var uvIndex = uvOffset + (yuvX / 2) * UvPixelStride;
          float y = Y[yOffset + yuvX];
          float u = U[uvIndex] - 128;
          float v = V[uvIndex] - 128;

          Rgba[rgbIndex] = new Color32(
            (byte) math.clamp(y + 1.402f * v, 0, 255),
            (byte) math.clamp(y - 0.3456f * u - 0.7145f * v, 0, 255),
            (byte) math.clamp(y + 1.7710f * u, 0, 255),
            255);
        }
      }
    }

    public struct Options {
      public bool MirrorX;
      public bool MirrorY;
      public ASurfaceRotation Rotation;
    }

    public static JobHandle ScheduleYuv420888ToRgbaJob(ArSession session, ArImage image,
      NativeArray<Color32> destinationPixels,
      Options options = default,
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
        Height = height,
        YRowStride = image.GetPlaneRowStride(session, 0),
        UvRowStride = uRowStride,
        UvPixelStride = uPixelStride,
        Y = image.GetPlaneData(session, 0).AsNativeSlice(),
        U = image.GetPlaneData(session, 1).AsNativeSlice(),
        V = image.GetPlaneData(session, 2).AsNativeSlice(),
        Rgba = destinationPixels,
        Options = options
      }.ScheduleParallel(height, 1, dependency);

      return job;
    }

    [BurstCompile]
    public unsafe struct Yuv420888ToGrayscaleJob : IJobFor {
      public int Width;
      public int YRowStride;

      [NativeDisableUnsafePtrRestriction]
      public byte* Y;

      [WriteOnly, NativeDisableParallelForRestriction]
      public NativeArray<byte> Pixels;

      public void Execute(int row) {
        var yOffset = row * YRowStride;
        var outOffset = row * Width;

        for (var x = 0; x < Width; x++) {
          Pixels[outOffset + x] = Y[yOffset + x];
        }
      }
    }

    public static JobHandle ScheduleYuv420888ToGrayscaleJob(ArSession session, ArImage image,
      NativeArray<byte> destinationPixels, JobHandle dependency = default) {
      if (image.GetFormat(session) != ArImageFormat.Yuv420888) {
        throw new ArgumentException(
          $"Invalid image format. Expected {ArImageFormat.Yuv420888} but is {image.GetFormat(session)}",
          nameof(image));
      }

      var width = image.GetWidth(session);
      var height = image.GetHeight(session);
      if (destinationPixels.Length != width * height) {
        throw new ArgumentException(
          $"Invalid image data. Expected {width * height} pixels but got {destinationPixels.Length}",
          nameof(destinationPixels));
      }

      unsafe {
        var yRowStride = image.GetPlaneRowStride(session, 0);

        image.GetPlaneData(session, 0, out var y, out var length);
        if (length < yRowStride * height) {
          throw new InvalidDataException($"Y plane must have at least {yRowStride * height} pixels but has {length}.");
        }

        return new Yuv420888ToGrayscaleJob {
          YRowStride = yRowStride,
          Width = width,
          Y = y,
          Pixels = destinationPixels,
        }.ScheduleParallel(height, 1, dependency);
      }
    }
  }
}
