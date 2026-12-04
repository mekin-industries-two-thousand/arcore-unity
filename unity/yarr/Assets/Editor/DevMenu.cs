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
}
