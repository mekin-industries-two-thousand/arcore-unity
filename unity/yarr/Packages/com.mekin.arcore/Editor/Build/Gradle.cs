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

      if (!File.Exists(gradlePath)) {
        Debug.LogWarning($"[Mekin] Unable to find expected gradle file at {gradlePath}. ARCore library files may not be included in the build.");
        return;
      }

      var lines = File.ReadAllLines(gradlePath).ToList();

      var existing = lines.FirstOrDefault(line => line.Contains("com.google.ar:core"));
      if (!string.IsNullOrEmpty(existing)) {
        Debug.Log($"[Mekin] Skipping gradle modification because required ARCore line already exists: {existing}");
        return;
      }

      var dependenciesIndex = lines.FindIndex(line => line.Trim().StartsWith("dependencies {"));

      if (dependenciesIndex < 0) {
        Debug.LogError("[Mekin] Could not locate dependencies block in gradle file.");
        return;
      }

      lines.Insert(dependenciesIndex + 1, $"    implementation 'com.google.ar:core:{PInvoke.SdkVersion}'");

      File.WriteAllLines(gradlePath, lines);

      Debug.Log($"[Mekin] Modified {gradlePath} to include a dependency on ARCore.");
    }
  }
}
