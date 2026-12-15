using System;
using UnityEngine;

namespace Mekin.ArCore {
  [Icon("Packages/com.mekin.arcore/Editor/Icons/ARCoreImageDatabaseList@4x.png")]
  public class AugmentedImageDatabaseList : ScriptableObject {
    [Serializable]
    public struct Entry {
      public string Name;
      public string SourcePath;
      public bool HasPhysicalWidth;
      public float PhysicalWidthValue;

      public float? PhysicalWidth {
        get => HasPhysicalWidth ? PhysicalWidthValue : null;
        set {
          HasPhysicalWidth = value.HasValue;
          PhysicalWidthValue = value ?? default;
        }
      }
    }

    public Entry[] Entries = Array.Empty<Entry>();
  }
}
