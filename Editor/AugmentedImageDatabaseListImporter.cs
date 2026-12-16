using System.IO;
using System.Linq;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  [ScriptedImporter(1, "imgdb-imglist.txt")]
  public class AugmentedImageDatabaseListImporter : ScriptedImporter {
    public override void OnImportAsset(AssetImportContext ctx) {
      var asset = ScriptableObject.CreateInstance<AugmentedImageDatabaseList>();
      asset.Entries = File.ReadAllLines(ctx.assetPath)
        .Select(entry => {
          var elements = entry.Split('|');
          float? physicalWidth = elements.Length > 2
            ? float.TryParse(elements[2], out var width)
              ? width
              : null
            : null;

          return new AugmentedImageDatabaseList.Entry {
            Name = elements.Length > 0 ? elements[0] : "",
            SourcePath = elements.Length > 1 ? elements[1] : "",
            HasPhysicalWidth = physicalWidth.HasValue,
            PhysicalWidthValue = physicalWidth ?? default,
          };
        }).ToArray();

      ctx.AddObjectToAsset("Mekin_ARCore_ImageDatabaseList", asset);
      ctx.SetMainObject(asset);
    }
  }
}
