using System.Threading.Tasks;
using Mekin.ArCore.Interop;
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
      if (DatabaseRawBytes == null || DatabaseRawBytes.Length == 0) {
        return ArAugmentedImageDatabase.Null;
      }

      var bytes = DatabaseRawBytes;       // so we don't capture 'this' in the async lambda
      ArAugmentedImageDatabase imageDatabase;
      
      // Docs say "this function takes about 10-20ms for a 5MB byte array. Run this in a
      // background thread if this affects your application."
      (await Task.Run(() => ArAugmentedImageDatabase.Deserialize(session, bytes, out imageDatabase)))
        .OrThrow("Failed to deserialize augmented image database.");

      return imageDatabase;
    }
  }
}
