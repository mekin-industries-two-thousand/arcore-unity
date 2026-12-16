using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using UnityEditor.Android;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  public class AndroidManifest : IPostGenerateGradleAndroidProject {
    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string path) {
      if (Settings.instance.ModifyAndroidManifest && !Settings.instance.DisableEntirePlugin) {
        ModifyAndroidManifest(Path.Combine(path, "src", "main", "AndroidManifest.xml"));
      }
    }

    public static void ModifyAndroidManifest(string path) {
      var report = new StringBuilder();
      var settings = Settings.instance;
      var isRequired = settings.Requirement == Settings.ARCoreRequirement.Required;

      var doc = new XmlDocument();
      doc.Load(path);

      var ns = new XmlNamespaceManager(doc.NameTable);
      var namespaceUri = "http://schemas.android.com/apk/res/android";
      ns.AddNamespace("android", namespaceUri);

      var manifest = doc.DocumentElement;
      if (manifest != null) {
        CreateOrModify(manifest, "uses-permission", "name", "android.permission.CAMERA");
        CreateOrModify(manifest, "uses-feature", "name", "android.hardware.camera",
          ("required", isRequired ? "true" : "false"));
        CreateOrModify(manifest, "uses-feature", "name", "android.hardware.camera.ar",
          ("required", isRequired ? "true" : "false"));
        CreateOrModify(manifest, "uses-feature", "name", "com.google.ar.core.depth",
          ("required", Settings.instance.Depth == Settings.ARCoreRequirement.Required ? "true" : "false"));

        var application = (XmlElement) doc.SelectSingleNode("/manifest/application");
        if (application != null) {
          CreateOrModify(application, "meta-data", "name", "com.google.ar.core",
            ("value", isRequired ? "required" : "optional"));

          const string apiKeyName = "com.google.android.ar.API_KEY";
          if (string.IsNullOrEmpty(settings.ApiKey)) {
            Remove(application, "meta-data", "name", apiKeyName);
          } else {
            CreateOrModify(application, "meta-data", "name", apiKeyName,
              ("value", settings.ApiKey));
          }
        }
      }

      doc.Save(path);
      Debug.Log($"[Mekin] Updated AndroidManifest at {path}:\n{report}");
      return;

      XmlElement Get(XmlElement parent, string tag, string attribute, string value) {
        var xpath = $"{tag}[@android:{attribute}='{value}']";
        return (XmlElement) parent.SelectSingleNode(xpath, ns);
      }

      bool Remove(XmlElement parent, string tag, string attribute, string value) {
        var node = Get(parent, tag, attribute, value);
        if (node != null) {
          parent.RemoveChild(node);
          report.AppendLine($"Removing {tag} {attribute}={value}");
          return true;
        }

        return false;
      }

      void CreateOrModify(XmlElement parent, string tag, string attribute, string value, params ValueTuple<string, string>[] pairs) {
        var node = Get(parent, tag, attribute, value);
        var wasAdded = node == null;
        if (node == null) {
          node = doc.CreateElement(tag);
          node.SetAttribute(attribute, namespaceUri, value);
          parent.AppendChild(node);
        }

        foreach (var pair in pairs) {
          node.SetAttribute(pair.Item1, namespaceUri, pair.Item2);
        }

        var tagName = $"{tag} {attribute}={value}";
        var additionalAttributes = string.Join(' ', pairs.Select(p => $"{p.Item1}={p.Item2}"));

        if (wasAdded) {
          report.AppendLine($"Added new XML tag: {tagName} {additionalAttributes}");
        } else {
          if (pairs.Length > 0) {
            report.AppendLine($"Found existing {tag} {attribute}={value}; " +
                              $"updated with {additionalAttributes}");
          } else {
            report.AppendLine($"{tagName} already exists. Leaving as-is.");
          }
        }
      }
    }
  }
}
