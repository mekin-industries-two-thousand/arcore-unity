using System.Linq;
using UnityEditor;

namespace Mekin.ArCore.Editor {
  [InitializeOnLoad]
  public static class PluginEnabler {
    static PluginEnabler() {
      foreach (var importer in PluginImporter
                 .GetAllImporters()
                 .Where(i => i.assetPath.StartsWith("Packages/com.mekin.arcore"))) {
        importer.SetIncludeInBuildDelegate(_ => !Settings.instance.DisableEntirePlugin);
      }
    }
  }
}
