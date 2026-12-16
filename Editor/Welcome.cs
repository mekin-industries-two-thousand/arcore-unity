using UnityEditor;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  public enum WelcomeDialogState {
    NotShown,
    DismissedNeverShowAgain,
    DismissedShowNextTime,
  }

  public class Welcome : EditorWindow {
    const string dialogKey = "mekin.arcore.welcomeDialogShown";

    [InitializeOnLoadMethod]
    static void OnInit() {
      if (Application.isBatchMode) return;
      if (Settings.instance.DisableEntirePlugin) return;
      switch (Settings.instance.WelcomeDialogState) {
        case WelcomeDialogState.DismissedNeverShowAgain:
        case WelcomeDialogState.DismissedShowNextTime when SessionState.GetBool(dialogKey, defaultValue: false):
          return;
      }

      // All checks pass. Show it.
      EditorApplication.delayCall += () => EditorApplication.update += OnEditorReady;
    }

    static void OnEditorReady() {
      EditorApplication.update -= OnEditorReady;
      if (!HasOpenInstances<Welcome>()) {
        ShowDialog();
      }
    }

    public static void ShowDialog() {
      SessionState.SetBool(dialogKey, true);

      var window = GetWindow<Welcome>();
      window.titleContent = new GUIContent("Welcome");
      window.Show();
    }

    static class Style {
      public static readonly GUIStyle Welcome = new(EditorStyles.boldLabel) {
        alignment = TextAnchor.MiddleLeft,
        fontSize = 16,
        wordWrap = true
      };

      public static readonly GUIStyle Text = new(EditorStyles.label) {
        wordWrap = true,
      };
    }

    static class Layout {
      public static readonly GUILayoutOption[] Button = { GUILayout.Height(30f) };
    }

    static class Content {
      public static readonly Texture2D Icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Packages/com.mekin.arcore/Editor/Icons/ARCorePlugin_Logo_64.png");
    }

    void OnGUI() {
      EditorGUILayout.Space(10f);
      EditorGUILayout.LabelField(new GUIContent("    Welcome to the Mekin Plugin for ARCore", Content.Icon), Style.Welcome,
        GUILayout.ExpandWidth(true));
      EditorGUILayout.Space(10f);

      using (new EditorGUILayout.VerticalScope("box")) {
        EditorGUILayout.LabelField(
          "The Mekin Plugin for ARCore is a low-level plugin that provides ARCore functionality. " +
          "It talks directly to the arcore_c_api shared library using p/invokes from C#.", Style.Text);
        EditorGUILayout.Space(10f);
        EditorGUILayout.LabelField(
          "In order to render passthrough, you must configure the Universal Render Pipeline (URP). " +
          "You can also do this at any time from Project Settings > Mekin Plugin for ARCore. " +
          "Would you like to do this now?", Style.Text);
      }

      using (new EditorGUILayout.HorizontalScope()) {
        if (GUILayout.Button("Take me there", Layout.Button)) {
          Settings.instance.WelcomeDialogState = WelcomeDialogState.DismissedNeverShowAgain;
          Close();
          SettingsService.OpenProjectSettings(Settings.MenuPath);
        }

        if (GUILayout.Button("Remind me later", Layout.Button)) {
          Settings.instance.WelcomeDialogState = WelcomeDialogState.DismissedShowNextTime;
          Close();
        }

        if (GUILayout.Button("Ack; don't show again", Layout.Button)) {
          Settings.instance.WelcomeDialogState = WelcomeDialogState.DismissedNeverShowAgain;
          Close();
        }
      }
    }
  }
}
