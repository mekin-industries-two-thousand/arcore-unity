using System.IO;
using System.Xml;
using UnityEditor.Android;

namespace Mekin.ArCore.Editor {
  public class AndroidManifest : IPostGenerateGradleAndroidProject {
    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string path) {
      if (Settings.GetOrCreate().ModifyAndroidManifest) {
        ModifyAndroidManifest(Path.Combine(path, "src", "main", "AndroidManifest.xml"));
      }
    }

    public static void ModifyAndroidManifest(string path) {
      var settings = Settings.GetOrCreate();
      var isRequired = settings.Requirement == Settings.ARCoreRequirement.Required;

      var doc = new XmlDocument();
      doc.Load(path);

      var ns = new XmlNamespaceManager(doc.NameTable);
      var namespaceUri = "http://schemas.android.com/apk/res/android";
      ns.AddNamespace("android", namespaceUri);

      var manifest = doc.DocumentElement;
      if (manifest != null) {
        _ = GetOrCreate(manifest, "uses-permission", "name", "android.permission.CAMERA");

        if (isRequired) {
          var hardwareCameraAr = GetOrCreate(manifest, "uses-feature", "name", "android.hardware.camera.ar");
          hardwareCameraAr.SetAttribute("required", namespaceUri, "true");
        }

        var application = (XmlElement) doc.SelectSingleNode("/manifest/application");
        if (application != null) {
          var metaData = GetOrCreate(application, "meta-data", "name", "com.google.ar.core");
          metaData.SetAttribute(
            "value",
            namespaceUri,
            isRequired ? "required" : "optional");

          application.AppendChild(metaData);
        }
      }

      doc.Save(path);
      return;

      XmlElement Get(XmlElement parent, string tag, string attribute, string value) {
        var xpath = $"{tag}[@android:{attribute}='{value}']";
        return (XmlElement) parent.SelectSingleNode(xpath, ns);
      }

      XmlElement GetOrCreate(XmlElement parent, string tag, string attribute, string value) {
        var node = Get(parent, tag, attribute, value);
        if (node == null) {
          node = doc.CreateElement(tag, namespaceUri);
          node.SetAttribute(attribute, namespaceUri, value);
          parent.AppendChild(node);
        }

        return node;
      }
    }
  }
}
