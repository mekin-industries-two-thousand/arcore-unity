using System.Collections.Generic;
using System.Linq;
using Mekin.ArCore.Urp;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Mekin.ArCore.Editor {
  public static class UrpUtil {
    public static HashSet<UniversalRenderPipelineAsset> GetAndroidUrpAssets() {
      var result = new HashSet<UniversalRenderPipelineAsset>();
      for (var i = 0; i < QualitySettings.count; i++) {
        if (!QualitySettings.IsPlatformIncluded(NamedBuildTarget.Android.TargetName, i))
          continue;

        var asset = QualitySettings.GetRenderPipelineAssetAt(i) ?? GraphicsSettings.defaultRenderPipeline;
        if (asset is UniversalRenderPipelineAsset urp)
          result.Add(urp);
      }

      return result;
    }

    public static bool HasFeature<T>(ScriptableRendererData rendererData) where T : ScriptableRendererFeature =>
      rendererData.rendererFeatures.OfType<T>().Any();

    public static void AddPassthroughFeature(UniversalRenderPipelineAsset asset) {
      foreach (var pipeline in GetAndroidUrpAssets()) {
        foreach (var rendererData in asset.rendererDataList) {
          if (AddPassthrough(rendererData)) {
            Debug.Log($"Added passthrough to {rendererData.name}");
          } else {
            Debug.Log($"Skipped {rendererData.name} because passthrough already present");
          }
        }
      }
    }

    [MenuItem("Mekin/Add passthrough")]
    public static void AddPassthroughToAll() {
      foreach (var asset in GetAndroidUrpAssets()) {
        AddPassthroughFeature(asset);
      }
    }

    public static bool AddPassthrough(ScriptableRendererData rendererData) {
      if (!rendererData || rendererData.TryGetRendererFeature<ARCoreCameraPassthroughRendererFeature>(out _)) {
        return false;
      }

      var feature = ScriptableObject.CreateInstance<ARCoreCameraPassthroughRendererFeature>();
      feature.name = nameof(ARCoreCameraPassthroughRendererFeature); // shown as the feature's title in the inspector
      rendererData.rendererFeatures.Add(feature);

      // AssetDatabase.AddObjectToAsset(feature, rendererData);
      //
      // if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long localId)) {
      //   Debug.LogError("[Passthrough] Failed to get local file ID for the new feature.");
      //   Object.DestroyImmediate(feature, true);
      //   return false;
      // }

      rendererData.SetDirty(); // URP's own method: invalidates the cached renderer
      EditorUtility.SetDirty(rendererData);
      AssetDatabase.SaveAssetIfDirty(rendererData);

      return true;
    }
  }
}
