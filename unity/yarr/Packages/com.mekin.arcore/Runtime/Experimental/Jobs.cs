using System;
using Mekin.ArCore.Interop;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace Mekin.ArCore {
  partial struct ArAugmentedImageDatabase {
    public readonly struct AddJobResult {
      public readonly ArStatus Status;
      public readonly int Index;

      public AddJobResult(ArStatus status, int index) {
        Status = status;
        Index = index;
      }
    }

    public struct AddImageJob : IJob {
      public ArAugmentedImageDatabase Database;
      public ArSession Session;
      public Unsafe.UnmanagedUTF8String ImageName;
      public NativeArray<byte> ImageGrayscalePixels;
      public int ImageWidthInPixels;
      public int ImageHeightInPixels;
      public int ImageStrideInPixels;
      public NativeArray<AddJobResult> Result;

      public unsafe void Execute() {
        var status = Database.AddImage(
          Session,
          ImageName.ToPointer(),
          (byte*) ImageGrayscalePixels.GetUnsafeReadOnlyPtr(),
          ImageWidthInPixels,
          ImageHeightInPixels,
          ImageStrideInPixels,
          out var index);

        ImageName.Dispose();
        Result[0] = new(status, index);
      }
    }

    public JobHandle ScheduleAddImageJob(ArSession session, string imageName, NativeArray<byte> imageGrayscalePixels,
      int imageWidthInPixels, int imageHeightInPixels, int imageStrideInPixels, out NativeArray<AddJobResult> result,
      JobHandle deps = default) {
      var job = new AddImageJob {
        Database = this,
        Session = session,
        ImageName = new Unsafe.UnmanagedUTF8String(imageName),
        ImageGrayscalePixels = imageGrayscalePixels,
        ImageWidthInPixels = imageWidthInPixels,
        ImageHeightInPixels = imageHeightInPixels,
        ImageStrideInPixels = imageStrideInPixels,
        Result = result = new NativeArray<AddJobResult>(1, Allocator.TempJob),
      };

      return job.Schedule(deps);
    }

    public struct ConvertImageDataJob : IJobFor {
      [ReadOnly] public NativeArray<Color32> ColorPixels;
      [WriteOnly] public NativeArray<byte> GrayscalePixels;

      public void Execute(int index) {
        var color = ColorPixels[index];
        // ITU-R BT.709 standard conversion
        var gray = color.r * .2126f + color.g * .7152f + color.b * .0722f;
        GrayscalePixels[index] = (byte) gray;
      }
    }

    public JobHandle ScheduleAddImageJob(ArSession session, string imageName, Texture2D texture,
      out NativeArray<AddJobResult> result, JobHandle deps = default) {
      if (!texture.isReadable)
        throw new ArgumentException($"{nameof(texture)} must be readable", nameof(texture));

      var colorPixels = texture.GetPixelData<Color32>(0);
      var grayscalePixels = new NativeArray<byte>(colorPixels.Length, Allocator.TempJob);

      return grayscalePixels.Dispose(
        ScheduleAddImageJob(session, imageName, grayscalePixels, texture.width, texture.height, texture.width,
        out result,
        new ConvertImageDataJob {
          ColorPixels = colorPixels,
          GrayscalePixels = grayscalePixels,
        }.Schedule(colorPixels.Length, deps)));
    }
  }
}
