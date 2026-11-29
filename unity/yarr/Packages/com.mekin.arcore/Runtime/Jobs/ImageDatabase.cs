using Mekin.ArCore.Interop;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace Mekin.ArCore {
  public struct DeserializeImageDatabaseJob : IJob {
    public ArSession Session;
    
    public NativeSlice<byte> DatabaseRawBytes;
    
    public NativeArray<(ArStatus, ArAugmentedImageDatabase)> Output;
    
    public unsafe void Execute() {
      var status = ArAugmentedImageDatabase.Deserialize(
        Session,
        (byte*)DatabaseRawBytes.GetUnsafeReadOnlyPtr(),
        DatabaseRawBytes.Length,
        out var imageDatabase);

      Output[0] = (status, imageDatabase);
    }
  }
}
