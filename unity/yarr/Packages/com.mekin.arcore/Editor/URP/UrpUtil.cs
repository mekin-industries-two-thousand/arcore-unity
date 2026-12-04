using System.Collections.Generic;
using Mekin.ArCore.Urp;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Mekin.ArCore.Editor {
  public static class UrpUtil {
    public static HashSet<UniversalRenderPipelineAsset> GetAndroidUrpPipelines() {
      var result = new HashSet<UniversalRenderPipelineAsset>();
      for (var i = 0; i < QualitySettings.count; i++) {
        if (QualitySettings.IsPlatformIncluded(NamedBuildTarget.Android.TargetName, i) &&
            (QualitySettings.GetRenderPipelineAssetAt(i) ?? GraphicsSettings.defaultRenderPipeline) is
            UniversalRenderPipelineAsset urp) {
          result.Add(urp);
        }
      }

      return result;
    }

    public static void AddPassthroughToPipeline(UniversalRenderPipelineAsset pipeline) {
      foreach (var rendererData in pipeline.rendererDataList) {
        if (AddPassthrough(rendererData)) {
          Debug.Log($"Added passthrough to {rendererData.name}");
        } else {
          Debug.Log($"Skipped {rendererData.name} because passthrough already present");
        }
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

    static class Content {
      public static readonly GUIContent OkIcon = LoadIcon("TestPassed", "✓", "Passthrough feature present");
      public static readonly GUIContent ErrorIcon = LoadIcon("TestFailed", "✗", "Passthrough feature missing");
      public static readonly GUIContent FixButton = new("Fix",
        $"Adds a {nameof(ARCoreCameraPassthroughRendererFeature)} to the renderer data's feature list.");
    }

    static class Style {
      public static GUIStyle Ping = new(EditorStyles.label) {
        padding = new RectOffset(4, 6, 1, 1),
        margin = new RectOffset(2, 2, 1, 1),
        fixedHeight = 18,
      };
    }

    static GUIContent LoadIcon(string name, string fallback, string tooltip) {
      var content = EditorGUIUtility.IconContent(name);
      return content?.image != null
        ? new GUIContent(content.image, tooltip)
        : new GUIContent(fallback, tooltip);
    }

    public static void RenderUI() {
      var with = 0;
      var withOut = 0;

      foreach (var asset in GetAndroidUrpPipelines()) {
        PingableLabel(asset.name, asset, EditorStyles.boldLabel);

        using (new EditorGUI.IndentLevelScope(1)) {
          foreach (var rendererData in asset.rendererDataList) {
            if (rendererData) {
              if (DrawRendererRow(rendererData)) {
                with++;
              } else {
                withOut++;
              }
            }
          }
        }
      }

      EditorGUILayout.Space(10f);
      EditorGUILayout.LabelField($"{with} / {with + withOut} renderers are configured for passthrough");

      if (withOut > 0) {
        if (GUILayout.Button("Fix all")) {
          AddPassthroughToAll();
        }
      }
    }

    static Color OutlineColor =>
      EditorGUIUtility.isProSkin ? new Color(1f, 1f, 1f, 0.22f) : new Color(0f, 0f, 0f, 0.28f);

    static Color HoverColor =>
      EditorGUIUtility.isProSkin ? new Color(1f, 1f, 1f, 0.06f) : new Color(0f, 0f, 0f, 0.06f);

    static bool PingButton(Object target, string text) {
      var content = new GUIContent(text, AssetPreview.GetMiniThumbnail(target), "Click to select this asset");

      // Size to content instead of stretching across the row.
      var rect = GUILayoutUtility.GetRect(content, Style.Ping, GUILayout.ExpandWidth(false));

      EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);

      if (Event.current.type == EventType.Repaint) {
        if (rect.Contains(Event.current.mousePosition)) {
          EditorGUI.DrawRect(rect, HoverColor);
        }
      }

      return GUI.Button(rect, content, Style.Ping);
    }

    static void PingableLabel(string label, Object obj, GUIStyle style = null) {
      // Clicking the label pings/selects the asset.
      if (PingButton(obj, label)) {
        EditorGUIUtility.PingObject(obj);
        Selection.activeObject = obj;
      }
    }

    static bool DrawRendererRow(ScriptableRendererData rendererData) {
      var hasFeature = rendererData.TryGetRendererFeature<ARCoreCameraPassthroughRendererFeature>(out var feature);

      using (new EditorGUILayout.HorizontalScope()) {
        GUILayout.Space(EditorGUI.indentLevel * 15);
        GUILayout.Label(hasFeature ? Content.OkIcon : Content.ErrorIcon, GUILayout.Width(20), GUILayout.Height(18));

        var label = $"{rendererData.name} ({(hasFeature ? feature.name : "missing passthrough feature")})";
        PingableLabel(label, rendererData);

        GUILayout.FlexibleSpace();

        if (!hasFeature && GUILayout.Button(Content.FixButton, GUILayout.Width(60))) {
          AddPassthrough(rendererData);
          EditorGUIUtility.PingObject(rendererData);
        }
      }

      return hasFeature;
    }

    public static void AddPassthroughToAll() {
      foreach (var asset in GetAndroidUrpPipelines()) {
        AddPassthroughToPipeline(asset);
      }
    }
  }
}
