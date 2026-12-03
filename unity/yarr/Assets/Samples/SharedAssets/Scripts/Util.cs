using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MekinARCoreSamples {
  public static class SampleUtil {
    public static bool TryGetRendererFeature<T>(out T value) where T : ScriptableRendererFeature {
      if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp) {
        foreach (var renderer in urp.rendererDataList) {
          if (renderer && renderer.TryGetRendererFeature<T>(out value)) {
            return true;
          }
        }
      }

      value = default;
      return false;
    }
  }
}
