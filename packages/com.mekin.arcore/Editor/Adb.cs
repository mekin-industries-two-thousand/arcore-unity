using System.IO;
using UnityEditor.Android;
using UnityEngine;
using Application = UnityEngine.Device.Application;

namespace Mekin.ArCore.Editor {
  public static class Adb {
    public static bool IsAvailable => !string.IsNullOrEmpty(ResolveFullPath());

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
