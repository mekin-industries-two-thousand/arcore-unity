using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mekin.ArCore.Interop;
using UnityEditor.Android;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  public class Gradle : IPostGenerateGradleAndroidProject {
    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string path) {
      if (Settings.instance.DisableEntirePlugin) return;
      if (!Settings.instance.ModifyGradle) return;

      var gradlePath = Path.Combine(path, "build.gradle");
      Debug.Log($"[Mekin] Attempting to modify Gradle file: {gradlePath}");

      if (!File.Exists(gradlePath)) {
        Debug.LogWarning($"[Mekin] Unable to find expected gradle file at {gradlePath}. ARCore library files may not be included in the build.");
        return;
      }

      var lines = File.ReadAllLines(gradlePath).ToList();
      ModifyDependenciesInPlace(lines, gradlePath);
      File.WriteAllLines(gradlePath, lines);
    }

    public static void ModifyDependenciesInPlace(List<string> lines, string path) {
      var dependenciesIndex = lines.FindIndex(line => line.TrimStart().StartsWith("dependencies {"));
      if (dependenciesIndex == -1) {
        Debug.LogError($"[Mekin] Gradle file missing dependencies block. Unable to add ARCore dependencies: {path}");
        return;
      }

      var dependenciesEnd = lines.FindIndex(dependenciesIndex, line => line.TrimStart().StartsWith("}"));

      var dependenciesStart = dependenciesIndex + 1;
      for (var i = dependenciesStart; i < dependenciesEnd; i++) {
        var line = lines[i].TrimStart();
        if (!line.StartsWith("implementation")) continue;
        if (line.Contains("com.google.ar:core")) {
          lines.RemoveAt(i--);
          dependenciesEnd--;
        }

        if (line.Contains("com.google.android.gms:play-services-auth")) {
          lines.RemoveAt(i--);
          dependenciesEnd--;
        }
      }

      if (!string.IsNullOrEmpty(Settings.instance.PlayServicesAuthVersion)) {
        InsertAndLog(lines, dependenciesStart,
          $"    implementation 'com.google.android.gms:play-services-auth:{Settings.instance.PlayServicesAuthVersion}'");
      }

      InsertAndLog(lines, dependenciesStart, $"    implementation 'com.google.ar:core:{PInvoke.SdkVersion}'");
    }

    static void InsertAndLog(List<string> lines, int index, string line) {
      lines.Insert(index, line);
      Debug.Log($"[Mekin] Added Gradle dependency: {line}");
    }
  }
}
