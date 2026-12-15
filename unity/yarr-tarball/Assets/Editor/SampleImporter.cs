using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using Mekin.ArCore.Urp.Editor;

public static class SampleImporter {
  const string PackageName = "com.mekin.arcore";
  const string SamplesRoot = "Assets/Samples";
  const string FirstScene = "Menu";

  // Run with: -executeMethod SampleImporter.SetupBuild
  public static void SetupBuild() {
    ImportSamples();
    ConfigureBuild();
  }

  [MenuItem("Mekin/Import Samples")]
  public static void ImportSamples() {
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
      Debug.Log($"[Mekin] Imported sample '{sample.displayName}' to {sample.importPath}");
    }

    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
  }

  [MenuItem("Mekin/Configure Build")]
  public static void ConfigureBuild() {
    // Put every sample scene in Build Settings so the default player build includes them.
    var scenes = AssetDatabase.FindAssets("t:Scene", new[] {SamplesRoot})
      .Select(AssetDatabase.GUIDToAssetPath)
      .OrderBy(path => Path.GetFileNameWithoutExtension(path) != FirstScene)
      .ThenBy(path => path, StringComparer.Ordinal)
      .Select(path => new EditorBuildSettingsScene(path, true))
      .ToArray();

    if (scenes.Length == 0) {
      throw new Exception($"No scenes found under {SamplesRoot}");
    }

    if (Path.GetFileNameWithoutExtension(scenes[0].path) != FirstScene) {
      throw new Exception($"Start scene '{FirstScene}' not found under {SamplesRoot}");
    }

    UrpUtil.AddPassthroughToAll();

    EditorBuildSettings.scenes = scenes;
    AssetDatabase.SaveAssets();

    foreach (var scene in scenes) {
      Debug.Log($"[Mekin] Added to Build Settings: {scene.path}");
    }
  }
}
