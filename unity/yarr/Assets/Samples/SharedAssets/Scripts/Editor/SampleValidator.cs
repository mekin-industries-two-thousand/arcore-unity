using System.Linq;
using Mekin.ArCore.Editor;
using Mekin.ArCore.Urp;
using Mekin.ArCore.Urp.Editor;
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
      if (UrpUtil.GetAndroidUrpPipelines().Any(p => {
            foreach (var r in p.rendererDataList) {
              if (r.TryGetRendererFeature<ARCoreCameraPassthroughRendererFeature>(out _)) {
                return true;
              }
            }

            return false;
          })) {
        return;
      }

      Debug.LogWarning(
        $"[Mekin] Renderer is missing {nameof(ARCoreCameraPassthroughRendererFeature)}. Passthrough may not work. " +
        $"Open {Settings.Link("Project Settings > Mekin Plugin for ARCore", Settings.MenuPath)} to fix.");
    }
  }
}
