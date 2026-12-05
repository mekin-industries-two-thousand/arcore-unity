using System.IO;
using System.Linq;
using Mekin.ArCore.Editor;
using UnityEditor;
using UnityEngine;

static class DevMenu {
  [MenuItem("Mekin/Show Welcome Dialog")]
  static void ShowWelcomeDialog() => Welcome.ShowDialog();

  [MenuItem("Mekin/Test console link")]
  static void ConsoleLink() {
    Debug.LogWarning($"Open {Settings.Link("Project Settings > Mekin ARCore", Settings.MenuPath)} to fix.");
  }

  [MenuItem("Mekin/Gradle")]
  static void GradleTest() {
    var path =
      "C:\\Users\\tim\\code\\yarr\\unity\\yarr\\Library\\Bee\\Android\\Prj\\IL2CPP\\Gradle\\unityLibrary\\build.gradle";
    var lines = File.ReadAllLines(path).ToList();
    Gradle.ModifyDependenciesInPlace(lines, path);
    Debug.Log(string.Join("\n", lines));
  }
}
