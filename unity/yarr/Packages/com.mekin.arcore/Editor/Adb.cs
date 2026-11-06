using System.IO;
using UnityEditor;
using UnityEditor.Android;
using UnityEngine;
using Application = UnityEngine.Device.Application;
using Debug = UnityEngine.Debug;

namespace Mekin.ArCore.Editor {
  public static class Adb {
    [MenuItem("Mekin/Test Adb")]
    static void TestAdb() {
      var result = ExeCommand("devices");

      Debug.Log(result.Invocation);

      if (!string.IsNullOrEmpty(result.StdOut)) {
        Debug.Log(result.StdOut);
      }

      if (!string.IsNullOrEmpty(result.StdErr)) {
        Debug.LogError(result.StdErr);
      }

      Debug.unityLogger.Log(
        result.ExitCode == 0 ? LogType.Log : LogType.Error,
        $"Exit with code {result.ExitCode}");
    }

    public static bool HasAdb => !string.IsNullOrEmpty(ResolveFullPath());

    public static string ResolveFullPath() {
      var rootPath = AndroidExternalToolsSettings.sdkRootPath;
      if (string.IsNullOrEmpty(rootPath)) return null;

      var fullPath = Path.Combine(rootPath, "platform-tools",
        Application.platform == RuntimePlatform.WindowsEditor ? "adb.exe" : "adb");

      return !File.Exists(fullPath) ? null : fullPath;
    }

    public static Cli.Result ExeCommand(string arguments) => Cli.ExeCommand(ResolveFullPath(), arguments);
  }
}
