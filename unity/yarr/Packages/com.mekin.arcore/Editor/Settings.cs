using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Mekin.ArCore.Interop;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace Mekin.ArCore.Editor {
  public class Settings : ScriptableObject {
    public const string FilePath = "ProjectSettings/MekinArCoreSettings.asset";
    public const string MenuPath = "Project/Mekin ArCore";

    bool _isDownloading;

    public enum ARCoreRequirement {
      Optional,
      Required,
    }

    [SerializeField] public bool ModifyGradle = true;
    [SerializeField] public bool ModifyAndroidManifest = true;
    [SerializeField] public ARCoreRequirement Requirement = ARCoreRequirement.Optional;
    [SerializeField] public string CloudApiKey;
    [SerializeField] public string ARCoreImg;

    public static Settings GetOrCreate() {
      // Try to load the native Unity YAML asset file from the ProjectSettings folder
      var settings = InternalEditorUtility
        .LoadSerializedFileAndForget(FilePath)
        .OfType<Settings>()
        .FirstOrDefault();

      if (settings == null) {
        settings = CreateInstance<Settings>();
        settings.Save();
      }

      return settings;
    }

    public void Save() {
      InternalEditorUtility.SaveToSerializedFileAndForget(new Object[] { this }, FilePath, allowTextSerialization: true);
    }

    static class Label {
      public static readonly GUIContent ModifyGradle = new("Modify Gradle",
        tooltip: "When enabled, runs a build step that modifies the gradle file to include the ARCore libraries. " +
        "I recommend you enable this unless you want to manually customize your gradle file and don't want this process messing with it.");

      public static readonly GUIContent ModifyAndroidManifest = new("Modify AndroidManifest",
        tooltip: "When enabled, runs a build step that modifies the AndroidManifest to include required ARCore entries. " +
                 "Disable this if you want full control over your AndroidManifest. " +
                 "See https://developers.google.com/ar/develop/java/enable-arcore for more details.");

      public static readonly GUIContent Requirement = new("AR Requirement",
        tooltip: "If optional, your app will be available to unsupported devices. " +
                 "When required, ARCore assumes that the device it is running on supports ARCore, and the Play Store limits visibility to supported devices.");

      public static readonly GUIContent CloudApiKey = new("Cloud API Key",
        tooltip: "(Optional) Used for cloud anchors with a max TTL of 24 hours. See documentation at https://developers.google.com/ar/develop/c/cloud-anchors/developer-guide.");

      public static readonly GUIContent ARCoreImg = new("Path to arcoreimg tool",
        tooltip: "arcoreimg is a command line tool that generates and evaluates ARCore image libraries. " +
                 "This is required for image tracking and must be downloaded separately.");

      public static readonly GUIContent DownloadButton = new("Download arcoreimg",
        tooltip: "Downloads the command line tools from github " +
                 "(https://github.com/google-ar/arcore-android-sdk/tree/main/tools/arcoreimg). " +
                 "This option is provided for convenience, but you can also download or otherwise obtain them manually " +
                 "and reference them instead.");
    }

    [SettingsProvider]
    public static SettingsProvider CreateProvider() {
      var provider = new SettingsProvider(MenuPath, SettingsScope.Project) {
        label = "Mekin ArCore",
        guiHandler = searchContent => {
          var settings = GetOrCreate();

          using (var changeCheck = new EditorGUI.ChangeCheckScope()) {
            EditorGUILayout.LabelField($"ARCore SDK Version: {PInvoke.SdkVersion}");

            GUILayout.Label("Build settings", EditorStyles.boldLabel);
            using (new EditorGUI.IndentLevelScope(1))
            using (new EditorGUILayout.VerticalScope("box")) {
              settings.Requirement =
                (ARCoreRequirement) EditorGUILayout.EnumPopup(Label.Requirement, settings.Requirement);
              if (settings.Requirement == ARCoreRequirement.Required) {
                EditorGUILayout.HelpBox("When ARCore is required, ARCore always assumes it is running on a " +
                                        "supported device. If you side-load an APK (e.g., Build and Run from Unity), ARCore " +
                                        "does not check whether ARCore is actually installed and may falsely report that it is." +
                                        "\n\n" +
                                        "Although this is the as-designed behavior, it is surprising to many developers new to ARCore.",
                  MessageType.Warning);
              }

              settings.ModifyGradle = EditorGUILayout.Toggle(Label.ModifyGradle, settings.ModifyGradle);
              settings.ModifyAndroidManifest =
                EditorGUILayout.Toggle(Label.ModifyAndroidManifest, settings.ModifyAndroidManifest);
              settings.CloudApiKey = EditorGUILayout.TextField(Label.CloudApiKey, settings.CloudApiKey);
            }

            if (GUILayout.Button("Update custom AndroidManifest")) {
              var path = EditorUtility.OpenFilePanel(
                title: "AndroidManifest",
                directory: "Assets",
                @extension: "xml"
              );

              if (!string.IsNullOrEmpty(path)) {
                AndroidManifest.ModifyAndroidManifest(path);
              }
            }

            using (new EditorGUILayout.HorizontalScope()) {
              settings.ARCoreImg = EditorGUILayout.TextField(Label.ARCoreImg, settings.ARCoreImg);
              if (GUILayout.Button("Browse", EditorStyles.miniButton, GUILayout.Width(60))) {
                var folder = EditorUtility.OpenFolderPanel(
                  title: "arcoreimg",
                  folder: string.IsNullOrEmpty(settings.ARCoreImg) ? Application.dataPath : settings.ARCoreImg,
                  defaultName: "arcoreimg"
                );

                if (!string.IsNullOrEmpty(folder)) {
                  settings.ARCoreImg = Path.GetFullPath(folder);
                  settings.Save();
                }
              }
            }

            if (ArCoreImg.IsAvailabile) {
              EditorGUILayout.HelpBox(message: $"This path appears valid. The arcoreimg CLI for {Application.platform} " +
                                      $"was found at this location:\n{ArCoreImg.ResolveFullPath()}",
                MessageType.Info);
            } else {
              if (!string.IsNullOrEmpty(settings.ARCoreImg)) {
                // String contains a value, but the tool doesn't exist
                EditorGUILayout.HelpBox($"The arcoreimg CLI is not present at this location:\n{ArCoreImg.ResolveFullPath()}", MessageType.Warning);
              }
              using (new EditorGUI.DisabledScope(settings._isDownloading)) {
                if (GUILayout.Button(Label.DownloadButton)) {
                  var destinationFolder = EditorUtility.SaveFolderPanel(
                    title: "arcoreimg",
                    folder: Application.dataPath,
                    defaultName: "arcoreimg"
                  );

                  if (!string.IsNullOrEmpty(destinationFolder)) {
                    _ = settings.DownloadAsync(
                      sourceUrl: "https://github.com/google-ar/arcore-android-sdk/raw/refs/heads/main/tools/arcoreimg",
                      destinationFolder);
                  }
                }
              }
            }

            if (changeCheck.changed) {
              settings.Save();
            }
          }
        },

        keywords = new[] {
          "arcore",
          "mekin",
          "xr",
          "ar",
          "tool"
        }
      };

      return provider;
    }

    async Task DownloadAsync(string sourceUrl, string destinationFolder) {
      _isDownloading = true;
      try {
        using var client = new HttpClient();

        var stopwatch = new Stopwatch();
        stopwatch.Start();

        var files = await Task.WhenAll(
          client.GetByteArrayAsync($"{sourceUrl}/linux/arcoreimg"),
          client.GetByteArrayAsync($"{sourceUrl}/macos/arcoreimg"),
          client.GetByteArrayAsync($"{sourceUrl}/windows/arcoreimg.exe"));

        Debug.Log($"Downloaded ({string.Join(", ", files.Select(f => f.Length))}) in {stopwatch.ElapsedMilliseconds} ms");

        var linux = Directory.CreateDirectory(Path.Combine(destinationFolder, "linux"));
        var macos = Directory.CreateDirectory(Path.Combine(destinationFolder, "macos"));
        var windows = Directory.CreateDirectory(Path.Combine(destinationFolder, "windows"));

        if (Application.platform == RuntimePlatform.LinuxEditor) {
          Cli.ExeCommand("chmod", $"+x {Path.Combine(linux.FullName, "arcoreimg")}");
        }

        if (Application.platform == RuntimePlatform.OSXEditor) {
          Cli.ExeCommand("chmod", $"+x \"{Path.Combine(macos.FullName, "arcoreimg")}\"");
        }

        await Task.WhenAll(
          File.WriteAllBytesAsync(Path.Combine(linux.FullName, "arcoreimg"), files[0]), // todo(tim): Make executable
          File.WriteAllBytesAsync(Path.Combine(macos.FullName, "arcoreimg"), files[1]),
          File.WriteAllBytesAsync(Path.Combine(windows.FullName, "arcoreimg.exe"), files[2]));

        ARCoreImg = Path.GetFullPath(destinationFolder);
        Save();
      } catch (Exception e) {
        Debug.LogException(e);
      } finally {
        _isDownloading = false;
      }
    }
  }
}
