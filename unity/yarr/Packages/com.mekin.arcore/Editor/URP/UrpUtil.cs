using System.Collections.Generic;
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
        if (QualitySettings.IsPlatformIncluded(NamedBuildTarget.Android.TargetName, i) &&
            (QualitySettings.GetRenderPipelineAssetAt(i) ?? GraphicsSettings.defaultRenderPipeline) is UniversalRenderPipelineAsset urp) {
          result.Add(urp);
        }
      }

      return result;
    }

    public static void AddPassthrough(UniversalRenderPipelineAsset asset) {
      foreach (var rendererData in asset.rendererDataList) {
        if (AddPassthrough(rendererData)) {
          Debug.Log($"Added passthrough to {rendererData.name}");
        } else {
          Debug.Log($"Skipped {rendererData.name} because passthrough already present");
        }
      }
    }

    [MenuItem("Mekin/Add passthrough")]
    public static void AddPassthroughToAll() {
      foreach (var asset in GetAndroidUrpAssets()) {
        AddPassthrough(asset);
      }
    }

    public static bool AddPassthrough(ScriptableRendererData rendererData) {
      if (!rendererData || rendererData.TryGetRendererFeature<ARCoreCameraPassthroughRendererFeature>(out _)) {
        return false;
      }

      return AddRendererFeature<ARCoreCameraPassthroughRendererFeature>(rendererData);
    }

    public static T AddRendererFeature<T>(ScriptableRendererData rendererData) where T : ScriptableRendererFeature {
      var feature = ScriptableObject.CreateInstance<T>();
      feature.name = typeof(T).Name;

      // Attach it as a sub-asset so it persists on disk
      AssetDatabase.AddObjectToAsset(feature, rendererData);
      AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out var localId);

      // Register it in both the list and URP's internal feature map
      var serializedObj = new SerializedObject(rendererData);
      var featuresProperty = serializedObj.FindProperty("m_RendererFeatures");
      var mapProperty = serializedObj.FindProperty("m_RendererFeatureMap");

      var index = featuresProperty.arraySize;
      featuresProperty.InsertArrayElementAtIndex(index);
      featuresProperty.GetArrayElementAtIndex(index).objectReferenceValue = feature;

      mapProperty.InsertArrayElementAtIndex(index);
      mapProperty.GetArrayElementAtIndex(index).longValue = localId;

      serializedObj.ApplyModifiedProperties();

      // 4. Refresh the renderer and save assets
      rendererData.SetDirty();
      EditorUtility.SetDirty(rendererData);
      AssetDatabase.SaveAssets();

      return feature;
    }
  }
}
