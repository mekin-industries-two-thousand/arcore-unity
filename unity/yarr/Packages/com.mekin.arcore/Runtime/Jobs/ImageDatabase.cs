using Mekin.ArCore.Interop;
using Unity.Android.Gradle.Manifest;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace Mekin.ArCore {
  public unsafe struct DeserializeImageDatabaseJob : IJob {
    public ArSession Session;

    [NativeDisableUnsafePtrRestriction]
    public byte* DatabaseRawBytes;

    public long DatabaseRawBytesSize;
    
    public NativeArray<(ArStatus, ArAugmentedImageDatabase)> Output;
    
    public void Execute() {
      var status = ArAugmentedImageDatabase.Deserialize(
        Session,
        DatabaseRawBytes,
        DatabaseRawBytesSize,
        out var imageDatabase);

      Output[0] = (status, imageDatabase);
    }
  }
  
  public unsafe struct AddImageJob : IJob {
    public ArSession Session;
    public ArAugmentedImageDatabase Database;
    [NativeDisableUnsafePtrRestriction] public sbyte* ImageName;
    [NativeDisableUnsafePtrRestriction] public byte* ImageGrayscalePixels;
    public int ImageWidthInPixels;
    public int ImageHeightInPixels;
    public int ImageStrideInPixels;
    public float? ImageWidthInMeters;
    public NativeArray<(ArStatus, int)> Result;

    public void Execute() {
      int index;
      var status = ImageWidthInMeters == null
        ? Database.AddImage(
          Session,
          ImageName,
          ImageGrayscalePixels,
          ImageWidthInPixels,
          ImageHeightInPixels,
          ImageStrideInPixels,
          out index)
        : Database.AddImageWithPhysicalSize(
          Session,
          ImageName,
          ImageGrayscalePixels,
          ImageWidthInPixels,
          ImageHeightInPixels,
          ImageStrideInPixels,
          ImageWidthInMeters.Value,
          out index);

      Result[0] = (status, index);
    }
  }
  
  public struct DisposeSessionJob : IJob {
    public ArSession Session;
    public void Execute() => Session.Dispose();
  }
}
