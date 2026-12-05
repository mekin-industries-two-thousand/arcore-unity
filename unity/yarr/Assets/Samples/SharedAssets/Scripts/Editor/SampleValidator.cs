using Mekin.ArCore.Editor;
using Mekin.ArCore.Urp;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MekinARCoreSamples.Editor {
  public class SampleValidator : IPreprocessBuildWithReport {
    public int callbackOrder { get; }

    public void OnPreprocessBuild(BuildReport report) {
      if (report.summary.platform != BuildTarget.Android) return;
      if (Settings.instance.DisableEntirePlugin) return;
      if (SampleUtil.TryGetRendererFeature<ARCoreCameraPassthroughRendererFeature>(out _)) return;

      // todo(tim): Seems to issue a false positive
      Debug.LogWarning(
        $"[Mekin] Renderer is missing {nameof(ARCoreCameraPassthroughRendererFeature)}. Passthrough may not work. " +
        $"Open {Settings.Link("Project Settings > Mekin ARCore", Settings.MenuPath)} to fix.");
    }
  }
}
