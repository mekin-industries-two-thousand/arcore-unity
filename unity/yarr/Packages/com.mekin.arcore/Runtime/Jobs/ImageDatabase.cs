using Mekin.ArCore.Interop;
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

  public struct DisposeSessionJob : IJob {
    public ArSession Session;
    public void Execute() => Session.Dispose();
  }
}
