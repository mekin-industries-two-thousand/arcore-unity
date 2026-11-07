using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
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

    [SerializeField]
    public string CloudApiKey;

    [Header("ARCore Tools")]

    [SerializeField]
    public string ARCoreImg;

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
      Debug.Log("Save");
      InternalEditorUtility.SaveToSerializedFileAndForget(new Object[] { this }, FilePath, allowTextSerialization: true);
    }

    static class GuiContent {
      public static readonly GUIContent CloudApiKey = new("Cloud API Key",
        tooltip: "Required to use cloud anchors. See ??? documentation.");

      public static readonly GUIContent ARCoreImg = new("Path to arcoreimg",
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
            settings.CloudApiKey = EditorGUILayout.TextField(GuiContent.CloudApiKey, settings.CloudApiKey);
            using (new EditorGUILayout.HorizontalScope()) {
              settings.ARCoreImg = EditorGUILayout.TextField(GuiContent.ARCoreImg, settings.ARCoreImg);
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
              EditorGUILayout.HelpBox($"This path appears valid. The arcoreimg CLI for {Application.platform} is at this location:\n{ArCoreImg.ResolveFullPath()}", MessageType.Info);
            } else {
              if (!string.IsNullOrEmpty(settings.ARCoreImg)) {
                // String contains a value, but the tool doesn't exist
                EditorGUILayout.HelpBox($"The arcoreimg CLI is not present at this location:\n{ArCoreImg.ResolveFullPath()}", MessageType.Warning);
              }
              using (new EditorGUI.DisabledScope(settings._isDownloading)) {
                if (GUILayout.Button(GuiContent.DownloadButton)) {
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
