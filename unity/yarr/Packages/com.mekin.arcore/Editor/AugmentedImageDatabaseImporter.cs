using System.IO;
using Mekin.ArCore.Interop;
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
      db.ImageList = AssetDatabase.LoadAssetAtPath<AugmentedImageDatabaseList>(GetImageListPath(ctx.assetPath));

      ctx.AddObjectToAsset("Mekin_ARCore_ImageDatabase", db);
      ctx.SetMainObject(db);
    }
  }
}
