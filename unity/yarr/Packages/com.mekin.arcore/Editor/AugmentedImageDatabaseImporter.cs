using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  [ScriptedImporter(1, "imgdb")]
  public class AugmentedImageDatabaseAssetImporter : ScriptedImporter {
    static string GetImageListPath(string dbPath) => $"{dbPath}-imglist.txt";

    static string[] GatherDependenciesFromSourceFile(string path) => new[] {
      GetImageListPath(path)
    };

    public override void OnImportAsset(AssetImportContext ctx) {
      var db = ScriptableObject.CreateInstance<AugmentedImageDatabase>();
      db.DatabaseRawBytes = File.ReadAllBytes(ctx.assetPath);
      db.ImageList = AssetDatabase.LoadAssetAtPath<AugmentedImageList>(GetImageListPath(ctx.assetPath));

      ctx.AddObjectToAsset(nameof(AugmentedImageDatabase), db);
      ctx.SetMainObject(db);
    }
  }
}
