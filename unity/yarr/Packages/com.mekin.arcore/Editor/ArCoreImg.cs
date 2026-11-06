using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Mekin.ArCore.Editor {
  public static class ArCoreImg {
    public static string GetSubDirectory(RuntimePlatform platform) => platform switch {
      RuntimePlatform.LinuxEditor => "linux",
      RuntimePlatform.OSXEditor => "macos",
      RuntimePlatform.WindowsEditor => "windows",
      _ => throw new ArgumentException($"Unsupported platform '{platform}'. Platform must be one of the linux, osx, or windows editors.", nameof(platform))
    };

    public static string GetExtension(RuntimePlatform platform) => platform switch {
      RuntimePlatform.WindowsEditor => ".exe",
      _ => ""
    };

    public static bool IsAvailabile => !string.IsNullOrEmpty(ResolveFullPath());

    public static string ResolveFullPath() {
      var settings = Settings.GetOrCreate();
      var fullPath = Path.Combine(settings.ARCoreImg, GetSubDirectory(Application.platform), "arcoreimg" + GetExtension(Application.platform));
      return File.Exists(fullPath) ? fullPath : null;
    }

    public static Cli.Result ExeCommand(string arguments) => Cli.ExeCommand(ResolveFullPath(), arguments);

    public static Version Version {
      get {
        var result = ExeCommand("version");
        if (result.ExitCode == 0 && !string.IsNullOrEmpty(result.StdOut)) {
          return Version.Parse(result.StdOut);
        }

        throw new InvalidOperationException($"arcoreimg failed with code {result.ExitCode}: {result.StdErr}");
      }
    }

    public struct Entry {
      public string Name;
      public string Path;
      public float? PhysicalWidthInMeters;
    }

    public static Cli.Result BuildDb(Texture2D[] textures, string outputPath, out int[] scores) {
      return BuildDb(textures.Select(t => new Entry {
        Name = t.name,
        Path = AssetDatabase.GetAssetPath(t),
      }), outputPath, out scores);
    }

    public static Cli.Result BuildDb(IEnumerable<Entry> entries, string outputPath, out int[] scores) {
      if (entries == null)
        throw new ArgumentNullException(nameof(entries));

      if (string.IsNullOrEmpty(outputPath))
        throw new ArgumentNullException(nameof(outputPath));

      if (!IsAvailabile)
        throw new InvalidOperationException($"arcoreimg is not available.");

      var imageListFilePath = Path.Combine(Path.GetTempPath(), Path.GetTempFileName());

      Cli.Result result;
      scores = null;
      try {
        File.WriteAllText(imageListFilePath,
          contents: string.Join('\n', entries.Select(entry => string.Join('|', GetEntryParts(entry)))));

        result = ExeCommand($"build-db --input_image_list_path=\"{imageListFilePath}\" --output_db_path=\"{outputPath}\"");
      } finally {
        File.Delete(imageListFilePath);
        var outputImageListFilePath = $"{outputPath}-imglist.txt";
        if (File.Exists(outputImageListFilePath)) {
          try {
            var evalResult = EvalDb(outputPath, outputImageListFilePath);
            if (evalResult.ExitCode == 0) {
              scores = evalResult.StdOut
                .Trim()
                .Split('\n')
                .Select(line => int.TryParse(line.Trim().Split(' ').Last(), out var i) ? i : 0)
                .ToArray();
            }
          } catch (Exception e) {
            scores = null;
            Debug.LogException(e);
          }
        }
      }

      return result;

      IEnumerable<string> GetEntryParts(Entry entry) {
        yield return entry.Name;
        yield return entry.Path;
        if (entry.PhysicalWidthInMeters.HasValue) {
          yield return entry.PhysicalWidthInMeters.Value.ToString(CultureInfo.InvariantCulture);
        }
      }
    }

    public static Cli.Result EvalDb(string inputDbPath, string inputImageListPath) =>
      ExeCommand($"eval-db --input_db_path=\"{inputDbPath}\" --input_image_list_path=\"{inputImageListPath}\"");
  }
}
