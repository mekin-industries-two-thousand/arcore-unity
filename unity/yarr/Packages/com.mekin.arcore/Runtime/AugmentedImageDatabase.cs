using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Mekin.ArCore.Interop;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Mekin.ArCore {
  public class AugmentedImageDatabase : ScriptableObject {
    public byte[] DatabaseRawBytes;

    public AugmentedImageList ImageList;

    /// <summary>
    /// Converts this database into a runtime-ready <see cref="ArAugmentedImageDatabase"/>.
    /// </summary>
    /// <remarks>
    /// Even though this object is created by a tool at edit-time, it still requires 10-20 ms
    /// at runtime to convert it to an <see cref="ArAugmentedImageDatabase"/> that you can pass
    /// to an <see cref="ArConfig"/>. Therefore, this utility method uses a background thread
    /// to convert this database to an <see cref="ArAugmentedImageDatabase"/> asynchronously.
    /// </remarks>
    /// <param name="session"></param>
    /// <returns>Returns a new <see cref="ArAugmentedImageDatabase"/> that can be set on an <see cref="ArConfig"/>.</returns>
    /// <exception cref="ArOperationFailedException">Thrown if the <see cref="DatabaseRawBytes"/> cannot be deserialized
    /// to an <see cref="ArAugmentedImageDatabase"/>.</exception>
    public async Awaitable<ArAugmentedImageDatabase> DeserializeAsync(ArSession session) {
      if (DatabaseRawBytes?.Length > 0) {
        var handle = GCHandle.Alloc(DatabaseRawBytes, GCHandleType.Pinned);
        using var result = new NativeArray<(ArStatus, ArAugmentedImageDatabase)>(1, Allocator.TempJob);

        JobHandle job;
        unsafe {
          job = new DeserializeImageDatabaseJob {
            Session = session,
            DatabaseRawBytes = (byte*) handle.AddrOfPinnedObject(),
            DatabaseRawBytesSize = DatabaseRawBytes.Length,
            Output = result,
          }.Schedule();
        }

        await Job.WhenComplete(job);
        handle.Free();

        var (status, imageDatabase) = result[0];
        status.OrThrow("Unable to deserialize augmented image database");

        return imageDatabase;
      } else {
        return ArAugmentedImageDatabase.Null;
      }
    }
  }
}
