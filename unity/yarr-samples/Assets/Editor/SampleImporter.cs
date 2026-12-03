using System;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;

// Run with: -executeMethod SampleImporter.ImportAll
public static class SampleImporter {
  const string PackageName = "com.mekin.arcore";
  const string SamplesRoot = "Assets/Samples";

  public static void ImportAll() {
    // An empty version means "the version installed in this project".
    var samples = Sample.FindByPackage(PackageName, string.Empty).ToList();
    if (samples.Count == 0) {
      throw new Exception($"No samples found for {PackageName}");
    }

    const Sample.ImportOptions options =
      Sample.ImportOptions.OverridePreviousImports | Sample.ImportOptions.HideImportWindow;

    foreach (var sample in samples) {
      if (!sample.Import(options)) {
        throw new Exception($"Failed to import sample '{sample.displayName}'");
      }
      Debug.Log($"Imported sample '{sample.displayName}' to {sample.importPath}");
    }

    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

    // Put every sample scene in Build Settings so the default player build includes them.
    // The first scene in the list is the one the APK starts in.
    var scenes = AssetDatabase.FindAssets("t:Scene", new[] { SamplesRoot })
      .Select(AssetDatabase.GUIDToAssetPath)
      .OrderBy(path => path, StringComparer.Ordinal)
      .Select(path => new EditorBuildSettingsScene(path, true))
      .ToArray();

    if (scenes.Length == 0) {
      throw new Exception($"No scenes found under {SamplesRoot}");
    }

    EditorBuildSettings.scenes = scenes;
    AssetDatabase.SaveAssets();

    foreach (var scene in scenes) {
      Debug.Log($"Added to Build Settings: {scene.path}");
    }
  }
}
