#if MEKIN_HAS_BURST_PACKAGE || UNITY_6000_6_OR_NEWER
#define MEKIN_HAS_BURST
#endif

#if MEKIN_HAS_MATHEMATICS_PACKAGE || UNITY_6000_6_OR_NEWER
#define MEKIN_HAS_MATHEMATICS
#endif

using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mekin.ArCore.Interop;
#if MEKIN_HAS_BURST
using Unity.Burst;
#endif
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
#if MEKIN_HAS_MATHEMATICS
using Unity.Mathematics;
#endif
using UnityEngine;

namespace Mekin.ArCore {
#if !MEKIN_HAS_BURST_PACKAGE
  // This lets us use the [BurstCompile] attribute even when burst isn't present. It will just be a no-op.
  class BurstCompileAttribute : Attribute {}
#endif

  public static class ImageConversion {
    /// <summary>
    /// Transformation options to be applied in the conversion jobs.
    /// </summary>
    /// <remarks>
    /// If both mirroring and rotation is specified, the result is as though the image was
    /// first mirrored and then rotated.
    /// </remarks>
    public struct Options {
      /// <summary>
      /// Mirrors (flips) the image across the vertical axis. The left-most pixel becomes the right-most.
      /// </summary>
      public bool MirrorX;

      /// <summary>
      /// Mirrors (flips) the image across the horizontal axis. The top-most pixel becomes the bottom-most.
      /// </summary>
      public bool MirrorY;

      /// <summary>
      /// Rotates the image by the specified amount (90 degree increments).
      /// </summary>
      public ASurfaceRotation Rotation;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void GetYuvIndexAndStep(bool mirrorX, bool mirrorY, int width, int height, int rowStride, int row,
      out int inputY, out int yStartingIndex, out int yuvX, out int yuvStep) {
      inputY = mirrorY ? height - 1 - row : row;
      yStartingIndex = inputY * rowStride;
      yuvX = mirrorX ? width - 1 : 0;
      yuvStep = mirrorX ? -1 : 1;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void GetOutputIndexAndStep(ASurfaceRotation rotation, int width, int height, int row,
      out int startingIndex, out int step) {
      switch (rotation) {
        case ASurfaceRotation.Rotation90: {
          startingIndex = height - 1 - row;
          step = height;
        } break;
        case ASurfaceRotation.Rotation180: {
          startingIndex = (height - 1 - row) * width + width - 1;
          step = -1;
        } break;
        case ASurfaceRotation.Rotation270: {
          startingIndex = (width - 1) * height + row;
          step = -height;
        } break;
        case ASurfaceRotation.Rotation0:
        default: {
          startingIndex = row * width;
          step = 1;
        } break;
      }
    }

    [BurstCompile]
    public unsafe struct YuvToRgbaColorJob : IJobFor {
      public Options Options;
      public int Width;
      public int Height;
      public int YRowStride;
      public int UvRowStride;
      public int UvPixelStride;

      [ReadOnly, NativeDisableUnsafePtrRestriction]
      public byte* Y;

      [ReadOnly, NativeDisableUnsafePtrRestriction]
      public byte* U;

      [ReadOnly, NativeDisableUnsafePtrRestriction]
      public byte* V;

      [WriteOnly, NativeDisableParallelForRestriction]
      public NativeArray<Color32> Rgba;

      public void Execute(int row) {
        GetYuvIndexAndStep(Options.MirrorX, Options.MirrorY, Width, Height, YRowStride, row,
          out var inputY, out var yOffset, out var yuvX, out var yuvStep);
        GetOutputIndexAndStep(Options.Rotation, Width, Height, row, out var rgbIndex, out var rgbStep);
        var uvOffset = (inputY / 2) * UvRowStride;

        for (var x = 0; x < Width; x++, yuvX += yuvStep, rgbIndex += rgbStep) {
          var uvIndex = uvOffset + (yuvX / 2) * UvPixelStride;
          float y = Y[yOffset + yuvX];
          float u = U[uvIndex] - 128;
          float v = V[uvIndex] - 128;

          Rgba[rgbIndex] = new Color32(
#if MEKIN_HAS_MATHEMATICS
            (byte) math.clamp(y + 1.402f * v, 0, 255),
            (byte) math.clamp(y - 0.3456f * u - 0.7145f * v, 0, 255),
            (byte) math.clamp(y + 1.7710f * u, 0, 255),
#else
            (byte) Mathf.Clamp(y + 1.402f * v, 0, 255),
            (byte) Mathf.Clamp(y - 0.3456f * u - 0.7145f * v, 0, 255),
            (byte) Mathf.Clamp(y + 1.7710f * u, 0, 255),
#endif
            255);

        }
      }
    }

    [BurstCompile]
    public unsafe struct YuvToRgbaGrayscaleJob : IJobFor {
      public Options Options;
      public int Width;
      public int Height;
      public int YRowStride;

      [NativeDisableUnsafePtrRestriction]
      public byte* Y;

      [WriteOnly, NativeDisableParallelForRestriction]
      public NativeArray<Color32> Pixels;

      public void Execute(int row) {
        GetYuvIndexAndStep(Options.MirrorX, Options.MirrorY, Width, Height, YRowStride, row,
          out _, out var yOffset, out var yuvX, out var yuvStep);
        var yIndex = yOffset + yuvX;
        GetOutputIndexAndStep(Options.Rotation, Width, Height, row, out var outputIndex, out var outputStep);

        for (var x = 0; x < Width; x++, yIndex += yuvStep, outputIndex += outputStep) {
          var value = Y[yIndex]; // grayscale does not require U or V channels
          Pixels[outputIndex] = new(value, value, value, 255);
        }
      }
    }

    /// <summary>
    /// Schedules a job to convert a YUV formatted image to an RGBA image.
    /// </summary>
    /// <remarks>
    /// An ARCore camera image (see <see cref="ArImage"/>) is in a YUV video format, with separate
    /// Y (luminosity), and UV (chromaticity) planar channels. This method schedules a job-system job that
    /// converts YUV to RGBA. It does this without allocating any buffers; <paramref name="destinationPixels"/>
    /// must already be the correct size (width * height) to hold the result.
    ///
    /// You must not release the <see cref="ArImage"/> before the job completes, or there is no guarantee the
    /// pixel data is still valid.
    ///
    /// Note: Android's YUV_420_888 format is incompatible with Unity's `TextureFormat.YUY2` format.
    ///
    /// Example usage:
    /// <code>
    /// <![CDATA[
    /// using (var image = frame.AcquireCameraImage(session)) {
    ///   var job = ImageConversion.ScheduleYuv420888ToRgbaJob(
    ///     session, image, texture.GetRawTextureData<Color32>());
    ///
    ///   job.Complete();
    ///   texture.Apply();
    /// }
    /// ]]>
    /// </code>
    ///
    /// Note: Many CV libraries do not require full color, and it is generally faster to convert to a grayscale image
    /// rather than full color (often 10x faster).
    /// </remarks>
    /// <param name="session">The <see cref="ArSession"/> associated with the <paramref name="image"/>.</param>
    /// <param name="image">The <see cref="ArImage"/> in <see cref="ArImageFormat.Yuv420888"/> format.
    /// Acquire one with <see cref="ArFrame.AcquireCameraImage"/>.</param>
    /// <param name="destinationPixels">The destination pixel buffer. If you have a Texture2D, you can use `GetRawTextureData`.</param>
    /// <param name="options">(Optional) additional transformation options, like rotation and mirroring.
    /// These may increase processing time.</param>
    /// <param name="color">(Optional) if `true`, generates a full color image, otherwise generates a grayscale
    /// (black and white) image. A full color conversion is significantly more expensive than grayscale, and may be
    /// unnecessary for many use cases.</param>
    /// <param name="dependency">(Optional) a dependent job.</param>
    /// <returns>Returns a `JobHandle` representing the scheduled job.</returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    /// <exception cref="InvalidDataException"></exception>
    public static JobHandle ScheduleYuv420888ToRgbaJob(ArSession session, ArImage image,
      NativeArray<Color32> destinationPixels, Options options = default, bool color = false, JobHandle dependency = default) {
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

      JobHandle job;

      if (color) {
        var planeCount = image.GetNumberOfPlanes(session);
        if (planeCount != 3)
          throw new InvalidOperationException($"Invalid planar image data. Expected 3 planes but got {planeCount}");

        var uRowStride = image.GetPlaneRowStride(session, 1);
        var vRowStride = image.GetPlaneRowStride(session, 2);
        if (uRowStride != vRowStride)
          throw new InvalidDataException($"UV row stride mismatch {uRowStride} != {vRowStride}");

        var yPixelStride = image.GetPlanePixelStride(session, 0);
        if (yPixelStride != 1)
          throw new InvalidDataException($"Y pixel stride must be 1 but is {yPixelStride}");

        var uPixelStride = image.GetPlanePixelStride(session, 1);
        var vPixelStride = image.GetPlanePixelStride(session, 2);
        if (uPixelStride != vPixelStride)
          throw new InvalidDataException($"UV pixel stride mismatch {uPixelStride} != {vPixelStride}");

        unsafe {
          image.GetPlaneData(session, 0, out var y, out _);
          image.GetPlaneData(session, 1, out var u, out _);
          image.GetPlaneData(session, 2, out var v, out _);

          job = new YuvToRgbaColorJob {
            Options = options,
            Width = width,
            Height = height,
            YRowStride = image.GetPlaneRowStride(session, 0),
            UvRowStride = uRowStride,
            UvPixelStride = uPixelStride,
            Y = y,
            U = u,
            V = v,
            Rgba = destinationPixels,
          }.ScheduleParallel(height, 1, dependency);
        }
      } else {
        unsafe {
          var yRowStride = image.GetPlaneRowStride(session, 0);

          image.GetPlaneData(session, 0, out var y, out var length);
          if (length < yRowStride * height) {
            throw new InvalidDataException(
              $"Y plane must have at least {yRowStride * height} pixels but has {length}.");
          }

          job = new YuvToRgbaGrayscaleJob {
            YRowStride = yRowStride,
            Width = width,
            Height = height,
            Y = y,
            Pixels = destinationPixels,
            Options = options,
          }.ScheduleParallel(height, 1, dependency);
        }
      }

      JobHandle.ScheduleBatchedJobs(); // start immediately
      return job;
    }
  }
}
