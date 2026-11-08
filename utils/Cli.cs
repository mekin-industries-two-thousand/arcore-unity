using System.Diagnostics;
using System.Text;

namespace Yarr.Utils;

public class Cli {
  public record Result {
    public string Invocation;
    public string StdOut;
    public string StdErr;
    public int ExitCode;
  }

  public static Result ExeCommand(string fileName, string arguments, string? workingDirectory = null) {
    var processInfo = new ProcessStartInfo {
      FileName = fileName,
      Arguments = arguments,
      CreateNoWindow = true,
      UseShellExecute = false,
      RedirectStandardOutput = true,
      RedirectStandardError = true,
      StandardOutputEncoding = Encoding.UTF8,
      StandardErrorEncoding = Encoding.UTF8
    };

    if (!string.IsNullOrEmpty(workingDirectory)) {
      processInfo.WorkingDirectory = workingDirectory;
    }

    var invocation = $"{processInfo.FileName} {processInfo.Arguments}";

    using (var process = Process.Start(processInfo)) {
      if (process == null) {
        return new() {
          Invocation = invocation,
          StdErr = $"Failed to start process at {processInfo.FileName}",
          ExitCode = 1,
        };
      }

      var stdout = process.StandardOutput.ReadToEnd();
      var stderr = process.StandardError.ReadToEnd();
      process.WaitForExit();

      return new Result {
        Invocation = invocation,
        StdOut = stdout,
        StdErr = stderr,
        ExitCode = process.ExitCode
      };
    }
  }
}
