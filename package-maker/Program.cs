using System.Formats.Tar;
using System.IO.Compression;
using System.Text.Json;

var excludeList = new HashSet<string> {
  "Remote",
  "Experimental",
  ".editorconfig"
};

CreatePackage(new PackageInfo {
    SourcePath = "unity/yarr/Packages/com.mekin.arcore",
    SamplePath = "unity/yarr/Assets/Scenes",
  },
  destinationPath: "artifacts/package");

return 0;

void CreatePackage(PackageInfo packageInfo, string destinationPath) {
  if (Directory.Exists(destinationPath)) {
    Console.WriteLine($"Delete existing folder {destinationPath}");
    Directory.Delete(destinationPath, recursive: true);
  }

  Console.WriteLine($"Create directory {destinationPath}");
  Directory.CreateDirectory(destinationPath);

  // Copy package structure
  Console.WriteLine($"Copy package structure");
  foreach (var entry in new DirectoryInfo(packageInfo.SourcePath).EnumerateFileSystemInfos()) {
    CopyDirRecursive(entry, destinationPath);
  }

  // Copy samples
  var samples = new List<string>();
  foreach (var dir in new DirectoryInfo(packageInfo.SamplePath).EnumerateDirectories()) {
    var sample = Path.Combine(destinationPath, "Samples~", dir.Name);
    samples.Add(sample);
    Console.WriteLine($"Copy sample {sample}");
    CopyDirRecursive(dir, sample);
  }

  // Touch up package.json
  var packageJsonPath = Path.Combine(destinationPath, "package.json");
  var package = JsonSerializer.Deserialize<Package>(File.ReadAllText(packageJsonPath), options: new() {
    IncludeFields = true,
  })!;

  Console.WriteLine($"Rewrite package.json");
  File.WriteAllText(packageJsonPath, JsonSerializer.Serialize(package, new JsonSerializerOptions {
    IncludeFields = true,
    WriteIndented = true,
  }));

  // Validate sample paths
  var missingSamples = new List<string>();
  foreach (var sample in package.samples) {
    var path = Path.Combine(destinationPath, sample.path);
    if (!Directory.Exists(path)) {
      missingSamples.Add(path);
    }
  }

  if (missingSamples.Count > 0) {
    throw new InvalidDataException($"Missing samples:\n{string.Join('\n', missingSamples)}");
  }

  return;

  void CopyDirRecursive(FileSystemInfo entry, string target) {
    if (entry is DirectoryInfo dir) {
      if (excludeList.Contains(entry.Name)) {
        Console.WriteLine($"Skipping {entry.FullName} because it is in the exclude list.");
        return;
      }

      var dirPath = Path.Combine(target, entry.Name);
      Directory.CreateDirectory(dirPath);
      foreach (var subEntry in dir.EnumerateFileSystemInfos()) {
        CopyDirRecursive(subEntry, dirPath);
      }
    } else if (entry is FileInfo file) {
      if (excludeList.Contains(file.Name) ||
          (excludeList.Contains(Path.GetFileNameWithoutExtension(file.Name)) && file.Extension == ".meta")) {
        Console.WriteLine($"Skipping {entry.FullName} because it is in the exclude list.");
        return;
      }
      File.Copy(file.FullName, Path.Combine(target, entry.Name), overwrite: true);
    }
  }
}

#pragma warning disable CS8321
void CreateTarball(string sourceDir, string outputPath) {
  var outputDir = Path.GetDirectoryName(outputPath)!;

  Console.WriteLine($"Create {outputDir}");
  Directory.CreateDirectory(outputDir);

  using var fileStream = File.Create(outputPath);
  using var gzipStream = new GZipStream(fileStream, CompressionLevel.SmallestSize);

  TarFile.CreateFromDirectory(sourceDir, gzipStream, includeBaseDirectory: true);
  Console.WriteLine($"Created {outputPath}");
}
#pragma warning restore CS8321

struct PackageInfo {
  public string SourcePath;
  public string SamplePath;
}

class Package {
  public class Author {
    public string name = "";
    public string email = "";
    public string url = "";
  }

  public class Sample {
    public string displayName = "";
    public string path = "";
  }

  public string name = "";
  public string version = "";
  public string displayName = "";
  public string description = "";
  public string unity = "";
#pragma warning disable CS0649
  public Author? author;
#pragma warning restore CS0649
  public string[] keywords = [];
  public string license = "";
  public Sample[] samples = [];
}
