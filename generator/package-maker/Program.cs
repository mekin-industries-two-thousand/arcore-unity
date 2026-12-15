using System.Formats.Tar;
using System.IO.Compression;
using System.Text.Json;

CreatePackage(new PackageInfo {
    SourcePath = "unity/Packages/com.mekin.arcore",
    SamplePath = "unity/yarr-dev/Assets/Samples",
  },
  destinationPath: "artifacts/staging");

return 0;

void CreatePackage(PackageInfo packageInfo, string destinationPath) {
  if (Directory.Exists(destinationPath)) {
    Console.WriteLine($"Delete existing folder {destinationPath}");
    Directory.Delete(destinationPath, recursive: true);
  }

  // Copy package structure
  Console.WriteLine($"Copy package structure {packageInfo.SourcePath} => {destinationPath}");
  var sourceDir = new DirectoryInfo(packageInfo.SourcePath);
  CopyDirRecursive(sourceDir, destinationPath);

  // Read package json
  var packageJsonPath = Path.Combine(destinationPath, sourceDir.Name, "package.json");
  Console.WriteLine($"Read package.json at {packageJsonPath}");
  var package = JsonSerializer.Deserialize<Package>(File.ReadAllText(packageJsonPath), options: new() {
    IncludeFields = true,
  })!;

  Console.WriteLine($"Copy {package.samples?.Length ?? 0} samples");

  // Copy samples
  foreach (var sample in package.samples ?? []) {
    var srcPath = sample.path.Replace("Samples~", packageInfo.SamplePath);
    var dstPath = Path.Combine(destinationPath, sourceDir.Name, sample.path);
    Console.WriteLine($"Copy sample '{sample.displayName}' {srcPath} => {dstPath}");
    foreach (var entry in new DirectoryInfo(srcPath).EnumerateFileSystemInfos()) {
      CopyDirRecursive(entry, dstPath);
    }
  }

  File.WriteAllText(Path.Combine("artifacts", "version.txt"), package.version);

  return;

  void CopyDirRecursive(FileSystemInfo entry, string targetDirectory) {
    Directory.CreateDirectory(targetDirectory);
    if (entry is DirectoryInfo dir) {
      var dirPath = Path.Combine(targetDirectory, entry.Name);
      foreach (var subEntry in dir.EnumerateFileSystemInfos()) {
        CopyDirRecursive(subEntry, dirPath);
      }
    } else if (entry is FileInfo file) {
      File.Copy(file.FullName, Path.Combine(targetDirectory, entry.Name), overwrite: true);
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
