using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  [ScriptedImporter(1, "imgdb-imglist.txt")]
  public class AugmentedImageListImporter : ScriptedImporter {
    public override void OnImportAsset(AssetImportContext ctx) {
      var asset = ScriptableObject.CreateInstance<AugmentedImageList>();
      asset.Entries = File.ReadAllLines(ctx.assetPath)
        .Select(entry => {
          var elements = entry.Split('|');
          float? physicalWidth = elements.Length > 2
            ? float.TryParse(elements[2], out var width)
              ? width
              : null
            : null;

          return new AugmentedImageList.Entry {
            Name = elements.Length > 0 ? elements[0] : "",
            SourcePath = elements.Length > 1 ? elements[1] : "",
            HasPhysicalWidth = physicalWidth.HasValue,
            PhysicalWidthValue = physicalWidth ?? default,
          };
        }).ToArray();

      ctx.AddObjectToAsset("Image List", asset);
      ctx.SetMainObject(asset);
    }
  }
}
