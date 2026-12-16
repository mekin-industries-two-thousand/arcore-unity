using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Mekin.ArCore.Interop;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Debug = UnityEngine.Debug;

namespace Mekin.ArCore.Editor {
  [FilePath(SettingsFilePath, FilePathAttribute.Location.ProjectFolder)]
  public class Settings : ScriptableSingleton<Settings> {
    public const string SettingsFilePath = "ProjectSettings/MekinARCoreSettings.asset";
    public const string MenuPath = "Project/Mekin Plugin for ARCore";

    bool _isDownloading;

    public enum ARCoreRequirement {
      Optional,
      Required,
    }

    [SerializeField] bool _modifyGradle = true;

    public bool ModifyGradle {
      get => _modifyGradle;
      set {
        _modifyGradle = value;
        Save();
      }
    }

    [SerializeField] bool _modifyAndroidManifest = true;

    public bool ModifyAndroidManifest {
      get => _modifyAndroidManifest;
      set {
        _modifyAndroidManifest = value;
        Save();
      }
    }

    [SerializeField] ARCoreRequirement _requirement = ARCoreRequirement.Optional;

    public ARCoreRequirement Requirement {
      get => _requirement;
      set {
        _requirement = value;
        Save();
      }
    }

    [SerializeField] ARCoreRequirement _depth = ARCoreRequirement.Optional;

    public ARCoreRequirement Depth {
      get => _depth;
      set {
        _depth = value;
        Save();
      }
    }

    [SerializeField] string _apiKey;

    public string ApiKey {
      get => _apiKey;
      set {
        _apiKey = value;
        Save();
      }
    }

    [SerializeField] bool _keylessAuthEnabled;

    public bool KeylessAuthEnabled {
      get => _keylessAuthEnabled;
      set {
        _keylessAuthEnabled = value;
        Save();
      }
    }

    [SerializeField] string _playServicesAuthVersion = "22.0.0";

    public string PlayServicesAuthVersion {
      get => _playServicesAuthVersion;
      set {
        _playServicesAuthVersion = value;
        Save();
      }
    }

    [SerializeField] string _arcoreimgPath;

    public string ArcoreimgPath {
      get => _arcoreimgPath;
      set {
        _arcoreimgPath = value;
        Save();
      }
    }

    [SerializeField] bool _disableEntirePlugin;

    public bool DisableEntirePlugin {
      get => _disableEntirePlugin;
      set {
        _disableEntirePlugin = value;
        Save();
      }
    }

    [SerializeField] WelcomeDialogState _welcomeDialogState;

    public WelcomeDialogState WelcomeDialogState {
      get => _welcomeDialogState;
      set {
        _welcomeDialogState = value;
        Save();
      }
    }

    public void Save() => Save(saveAsText: true);

    const string k_Attr = "mekin-arcore-settings";

    [InitializeOnLoadMethod]
    static void RegisterHyperlinkClicked() {
      EditorGUI.hyperLinkClicked -= OnLinkClicked; // guard against double-subscribe
      EditorGUI.hyperLinkClicked += OnLinkClicked;
    }

    static void OnLinkClicked(EditorWindow window, HyperLinkClickedEventArgs args) {
      if (args.hyperLinkData.TryGetValue(k_Attr, out var path)) {
        SettingsService.OpenProjectSettings(path);
      }
    }

    /// Rich-text link that opens a Project Settings page when clicked in the Console.
    public static string Link(string text, string settingsPath) => $"<a {k_Attr}=\"{settingsPath}\">{text}</a>";

    static class Label {
      public static readonly GUIContent DisableEntirePlugin = new("Disable Entire Plugin",
        tooltip:
        "When enabled, this will disable the entire Mekin Plugin for ARCore, removing native plugin dependencies from your Android build. " +
        "This is useful when you intend to target other Android platforms and don't want ARCore to interfere.");

      public static readonly GUIContent Depth = new("Depth Requirement",
        tooltip: "When required, the Play Store restricts visibility to devices which support depth. Use this if your " +
                 "app cannot function without depth data. Otherwise, I recommend setting this to optional.");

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

      public static readonly GUIContent ApiKey = new("API Key",
        tooltip: "(Optional) Used for cloud anchors with a max TTL of 24 hours. See documentation at https://developers.google.com/ar/develop/c/cloud-anchors/developer-guide.");

      public static readonly GUIContent KeylessAuthEnabled = new("Keyless Auth",
        tooltip: "(Recommended) Used to authorize your app using Keyless authentication, create OAuth 2.0 client IDs.");

      public static readonly GUIContent PlayServicesAuthVersion = new("Play Services Auth Version",
        tooltip: "Override the play services auth version.");

      public static readonly GUIContent ARCoreImg = new("Path to arcoreimg folder",
        tooltip: "arcoreimg is a command line tool that generates and evaluates ARCore image libraries. " +
                 "This is required for image tracking and must be downloaded separately. " +
                 "This is the path to a folder containing subfolders for different platforms (windows, macos, and linux)");

      public static readonly GUIContent DownloadButton = new("Download arcoreimg",
        tooltip: "Downloads the command line tools from github " +
                 "(https://github.com/google-ar/arcore-android-sdk/tree/main/tools/arcoreimg). " +
                 "This option is provided for convenience, but you can also download or otherwise obtain them manually " +
                 "and reference them instead.");

      public static readonly Texture2D Icon =
        AssetDatabase.LoadAssetAtPath<Texture2D>("Packages/com.mekin.arcore/Editor/Icons/ARCorePlugin_Logo_64.png");

      public static readonly GUIContent Version = new($"Google ARCore SDK Version: {PInvoke.SdkVersion}");

      public static readonly GUIContent OkIcon = LoadIcon("TestPassed", "✓", "Passthrough feature present");

      public static readonly GUIContent ErrorIcon = LoadIcon("TestFailed", "✗", "Passthrough feature missing");
    }

    static GUIContent LoadIcon(string name, string fallback, string tooltip) {
      var content = EditorGUIUtility.IconContent(name);
      return content?.image != null
        ? new GUIContent(content.image, tooltip)
        : new GUIContent(fallback, tooltip);
    }

    static class Style {
      public static readonly GUIStyle Panel = new(EditorStyles.helpBox);
    }

    public class MekinArCoreSettingsProvider : SettingsProvider {
      SerializedObject _settingsObject;

      public MekinArCoreSettingsProvider(string path, SettingsScope scopes, IEnumerable<string> keywords = null)
        : base(path, scopes, keywords) { }

      public override void OnActivate(string searchContext, VisualElement rootElement) {
        _settingsObject = new SerializedObject(Settings.instance);
      }

      public override void OnGUI(string searchContext) {
        if (_settingsObject == null) return;
        _settingsObject.Update();

        using (new EditorGUILayout.HorizontalScope()) {
          EditorGUILayout.LabelField(new GUIContent("", Label.Icon),
            GUILayout.Width(Label.Icon.width),
            GUILayout.Height(Label.Icon.height));
          using (new EditorGUILayout.VerticalScope()) {
            EditorGUILayout.LabelField(Label.Version, new GUIStyle(EditorStyles.label) {
              alignment = TextAnchor.MiddleLeft,
            });
            using (new EditorGUILayout.VerticalScope(Style.Panel)) {
              EditorGUILayout.LabelField("ARCore is Google's augmented reality SDK for Android devices. " +
                                         "The Mekin Plugin for ARCore is a standalone Unity integration for ARCore that doesn't require any other XR packages. " +
                                         "Its API mirrors Google's ARCore C API one-to-one, giving you full access to ARCore features." +
                                         "\n\n" +
                                         "The Mekin Plugin for ARCore is not affiliated with, sponsored by, or endorsed by Google LLC. " +
                                         "ARCore is a trademark of Google LLC.",
                EditorStyles.wordWrappedLabel);
            }
          }
        }

        GUILayout.Label("Resources", EditorStyles.boldLabel);
        using (new EditorGUILayout.VerticalScope(Style.Panel)) {
          if (EditorGUILayout.LinkButton("Supported devices")) {
            Application.OpenURL("https://developers.google.com/ar/devices");
          }

          if (EditorGUILayout.LinkButton("API Reference")) {
            Application.OpenURL("https://developers.google.com/ar/reference/c");
          }

          if (EditorGUILayout.LinkButton("Setup Cloud Anchors")) {
            Application.OpenURL("https://developers.google.com/ar/develop/authorization?platform=android#set_up_an_authorization_method");
          }

          EditorGUILayout.Space(2f);
        }

        GUILayout.Label("Build settings", EditorStyles.boldLabel);
        using (new EditorGUI.IndentLevelScope(1))
        using (new EditorGUILayout.VerticalScope(Style.Panel)) {
          var disabledProp = _settingsObject.FindProperty(nameof(_disableEntirePlugin));
          using (new EditorGUI.DisabledGroupScope(disabled: disabledProp.boolValue)) {
            var requirementProp = _settingsObject.FindProperty(nameof(_requirement));
            EditorGUILayout.PropertyField(requirementProp, Label.Requirement);
            if ((ARCoreRequirement) requirementProp.enumValueIndex == ARCoreRequirement.Required) {
              EditorGUILayout.HelpBox("When ARCore is required, ARCore always assumes it is running on a " +
                                      "supported device. If you side-load an APK (e.g., Build and Run from Unity), ARCore " +
                                      "does not check whether ARCore is actually installed and may falsely report that it is." +
                                      "\n\n" +
                                      "Although this is the as-designed behavior, it is surprising to many developers new to ARCore.",
                MessageType.Warning);
            }

            EditorGUILayout.PropertyField(_settingsObject.FindProperty(nameof(_depth)), Label.Depth);
            EditorGUILayout.PropertyField(_settingsObject.FindProperty(nameof(_modifyGradle)), Label.ModifyGradle);
            EditorGUILayout.PropertyField(_settingsObject.FindProperty(nameof(_modifyAndroidManifest)),
              Label.ModifyAndroidManifest);

            if (EditorGUILayout.LinkButton("Cloud Anchors")) {
              Application.OpenURL(
                "https://developers.google.com/ar/develop/authorization?platform=android");
            }
            using (new EditorGUILayout.VerticalScope(Style.Panel)) {
              var apiKey = _settingsObject.FindProperty(nameof(_apiKey));
              EditorGUILayout.PropertyField(apiKey, Label.ApiKey);

              var keyless = _settingsObject.FindProperty(nameof(_keylessAuthEnabled));
              EditorGUILayout.PropertyField(keyless, Label.KeylessAuthEnabled);

              using (new EditorGUI.DisabledScope(disabled: !keyless.boolValue)) {
                EditorGUILayout.PropertyField(_settingsObject.FindProperty(nameof(_playServicesAuthVersion)),
                  Label.PlayServicesAuthVersion);
              }

              if (!string.IsNullOrEmpty(apiKey.stringValue) && keyless.boolValue) {
                EditorGUILayout.HelpBox("Typically, you should configure the app to use either an API key or keyless authentication. " +
                  "Enabling both will add the relevant entires to your AndroidManifest and Gradle file, but this may cause unintended behavior.",
                  MessageType.Error);
              }
            }
          }

          EditorGUILayout.PropertyField(disabledProp, Label.DisableEntirePlugin);
          if (disabledProp.boolValue) {
            EditorGUILayout.HelpBox("Enabling this option basically means \"stop messing with my build\":\n" +
                                    "1. Native plugins from this package will be excluded from the build.\n" +
                                    "2. No modifications will be made to the AndroidManifest.\n" +
                                    "3. No modifications will be made to the Gradle file.\n" +
                                    "\n" +
                                    "This is done to avoid conflicts with other platforms, plugins, and packages. " +
                                    "If you previously built with this plugin enabled, there may be stale entries in your AndroidManifest and/or Gradle file. " +
                                    "Disabling the plugin does not remove them. " +
                                    "I recommend you perform a clean build after enabling this option.",
              MessageType.Warning);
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
        }

        GUILayout.Label("URP Validation", EditorStyles.boldLabel);
        using (new EditorGUILayout.VerticalScope(Style.Panel)) {
#if MEKIN_URP
          Urp.Editor.UrpUtil.RenderUI();
#else
          EditorGUILayout.HelpBox(
            "The Universal Render Pipeline is not available. Install URP and configure it here in order to use passthrough. " +
            "If you don't need passthrough, you can ignore this message.",
            MessageType.Error);
#endif
        }

        GUILayout.Label("Build Validation", EditorStyles.boldLabel);
        using (new EditorGUILayout.VerticalScope(Style.Panel)) {
          using (new EditorGUILayout.HorizontalScope()) {
            var sdkOk = PlayerSettings.Android.minSdkVersion >= AndroidSdkVersions.AndroidApiLevel26;
            GUILayout.Label(sdkOk ? Label.OkIcon : Label.ErrorIcon, GUILayout.Width(20), GUILayout.Height(18));
            GUILayout.Space(EditorGUI.indentLevel * 15);
            EditorGUILayout.LabelField(new GUIContent(
              text: $"Min Android SDK Version must be 26 (currently {(int)PlayerSettings.Android.minSdkVersion})",
              tooltip: "Although the original, OpenGL-only ARCore only required SDK version 24, Vulkan support requires " +
                       "26 or later. Note that SDK version 24 corresponds to Android 7, released in 2016 and support " +
                       "ended in 2019."
            ));
          }
        }

        GUILayout.Label("Augmented Image Database Generator", EditorStyles.boldLabel);
        using (new EditorGUILayout.VerticalScope(Style.Panel)) {
          var arcoreimgProp = _settingsObject.FindProperty(nameof(_arcoreimgPath));
          using (new EditorGUILayout.HorizontalScope()) {
            EditorGUILayout.PropertyField(arcoreimgProp, Label.ARCoreImg);
            if (GUILayout.Button("Browse", EditorStyles.miniButton, GUILayout.Width(60))) {
              var folder = EditorUtility.OpenFolderPanel(
                title: "arcoreimg",
                folder: string.IsNullOrEmpty(arcoreimgProp.stringValue)
                  ? Application.dataPath
                  : arcoreimgProp.stringValue,
                defaultName: "arcoreimg"
              );

              if (!string.IsNullOrEmpty(folder)) {
                arcoreimgProp.stringValue = Path.GetFullPath(folder);
              }
            }
          }

          if (ArCoreImg.IsAvailabile) {
            EditorGUILayout.Space(10f);
            EditorGUILayout.HelpBox(message: $"This path appears valid. The arcoreimg CLI for {Application.platform} " +
                                             $"was found at this location:\n{ArCoreImg.ResolveFullPath()}",
              MessageType.Info);
          } else {
            if (!string.IsNullOrEmpty(arcoreimgProp.stringValue)) {
              // String contains a value, but the tool doesn't exist
              EditorGUILayout.HelpBox(
                $"The arcoreimg CLI is not present at this location:\n{ArCoreImg.ResolveFullPath()}",
                MessageType.Warning);
            }

            using (new EditorGUI.DisabledScope(instance._isDownloading)) {
              if (GUILayout.Button(Label.DownloadButton)) {
                var destinationFolder = EditorUtility.SaveFolderPanel(
                  title: "arcoreimg",
                  folder: Application.dataPath,
                  defaultName: "arcoreimg"
                );

                if (!string.IsNullOrEmpty(destinationFolder)) {
                  _ = instance.DownloadArcoreimgAsync(
                    sourceUrl: "https://github.com/google-ar/arcore-android-sdk/raw/refs/heads/main/tools/arcoreimg",
                    destinationFolder);
                }
              }
            }
          }
        }

        if (_settingsObject.ApplyModifiedProperties()) {
          instance.Save(saveAsText: true);
        }
      }
    }

    [SettingsProvider]
    public static SettingsProvider CreateProvider() => new MekinArCoreSettingsProvider(MenuPath, SettingsScope.Project) {
      label = "Mekin Plugin for ARCore",
      keywords = new[] {
        "arcore",
        "mekin",
        "xr",
        "ar",
        "tool"
      }
    };

    async Task DownloadAsync(Task<HttpResponseMessage> messageTask, FileStream fileStream, int progressId) {
      try {
        using var response = await messageTask;
        response.EnsureSuccessStatusCode();

        var fileSize = response.Content.Headers.ContentLength;

        await using var sourceStream = await response.Content.ReadAsStreamAsync();

        float progress = 0;

        Progress.Report(progressId, 0, "Downloading");
        var task = Task.Run(async () => {
          long totalBytesRead = 0;
          int bytesRead;
          var buffer = new byte[1024 * 1024];

          while ((bytesRead = await sourceStream.ReadAsync(buffer)) > 0) {
            await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead));
            totalBytesRead += bytesRead;
            if (fileSize.HasValue) {
              progress = (float) totalBytesRead / fileSize.Value;
            }
          }
        });

        while (await Task.WhenAny(task, Task.Delay(100)) != task) {
          Progress.Report(progressId, progress, "Downloading");
        }

        await task; // rethrows exceptions
      } finally {
        Progress.Report(progressId, 1f, "Complete");
      }
    }

    async Task DownloadArcoreimgAsync(string sourceUrl, string destinationFolder) {
      _isDownloading = true;
      try {
        using var client = new HttpClient();

        var stopwatch = new Stopwatch();
        stopwatch.Start();

        var platforms = new[] {
          RuntimePlatform.LinuxEditor, RuntimePlatform.OSXEditor, RuntimePlatform.WindowsEditor
        };

        string GetPlatformName(RuntimePlatform platform) => platform switch {
          RuntimePlatform.LinuxEditor => "linux",
          RuntimePlatform.OSXEditor => "macos",
          RuntimePlatform.WindowsEditor => "windows",
          _ => throw new NotSupportedException($"Unsupported platform {platform}")
        };

        string GetFilename(RuntimePlatform platform) => platform switch {
          RuntimePlatform.LinuxEditor => "arcoreimg",
          RuntimePlatform.OSXEditor => "arcoreimg",
          RuntimePlatform.WindowsEditor => "arcoreimg.exe",
          _ => throw new NotSupportedException($"Unsupported platform {platform}")
        };

        var sourceUrls = platforms
          .Select(platform => $"{sourceUrl}/{GetPlatformName(platform)}/{GetFilename(platform)}")
          .ToArray();

        var destinationPaths = platforms
          .Select(platform =>
            Path.Combine(destinationFolder, GetPlatformName(platform), $"{GetFilename(platform)}"))
          .ToArray();

        // Ensure destination exists
        Array.ForEach(destinationPaths, path => Directory.CreateDirectory(Path.GetDirectoryName(path)!));

        var fileStreams = Array.Empty<FileStream>();
        var progressId = Progress.Start("Downloading arcoreimg");

        var childIds = platforms
          .Select(platform =>
            Progress.Start(GetPlatformName(platform), "Starting", Progress.Options.None, progressId))
          .ToArray();

        try {
          fileStreams = destinationPaths.Select(path => File.Create(path)).ToArray();
          await Task.WhenAll(Enumerable
            .Range(0, sourceUrls.Length)
            .Select(index => DownloadAsync(
              client.GetAsync(sourceUrls[index], HttpCompletionOption.ResponseHeadersRead),
              fileStreams[index],
              childIds[index])
            )
          );

          Progress.Finish(progressId);

          // Ensure executible on unix-like platforms
          for (var i = 0; i < platforms.Length; i++) {
            if (Application.platform == platforms[i] && platforms[i] != RuntimePlatform.WindowsEditor) {
              Cli.ExeCommand("chmod", $"+x \"{destinationPaths[i]}\"");
            }
          }

          _arcoreimgPath = Path.GetFullPath(destinationFolder);
          Save(saveAsText: true);
        } finally {
          Array.ForEach(fileStreams, s => s?.Dispose());
          Array.ForEach(childIds, id => Progress.Finish(id));
        }
      } catch (Exception e) {
        Debug.LogException(e);
      } finally {
        _isDownloading = false;
      }
    }
  }
}
