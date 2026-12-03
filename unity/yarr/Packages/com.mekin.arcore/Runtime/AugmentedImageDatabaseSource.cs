using System;
using UnityEngine;

namespace Mekin.ArCore {
  [CreateAssetMenu(menuName = "Mekin/ARCore/Augmented Image Database")]
  [Icon("Packages/com.mekin.arcore/Editor/Icons/ARCoreImageDatabaseSource@4x.png")]
  public class AugmentedImageDatabaseSource : ScriptableObject {
    [Serializable]
    public struct Entry {
      public Texture2D Image;
      public string Name;
      public bool SpecifyPhysicalWidth;
      public float PhysicalWidth;
      public bool HasScore;
      public int Score;
    }

    public Entry[] Entries = Array.Empty<Entry>();

    [SerializeField] internal AugmentedImageDatabase _augmentedImageDatabase;

    public AugmentedImageDatabase AugmentedImageDatabase => _augmentedImageDatabase;
  }
}
