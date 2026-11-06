using System.Diagnostics;
using System.Text;

namespace Mekin.ArCore.Editor {
  public class Cli {
    public readonly struct Result {
      public readonly string Invocation;
      public readonly string StdOut;
      public readonly string StdErr;
      public readonly int ExitCode;

      public Result(string invocation, string stdout, string stderr, int exitCode) =>
        (Invocation, StdOut, StdErr, ExitCode) = (invocation, stdout, stderr, exitCode);
    }

    public static Result ExeCommand(string fileName, string arguments) {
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

      var invocation = $"{processInfo.FileName} {processInfo.Arguments}";

      using (var process = Process.Start(processInfo)) {
        if (process == null) {
          return new(invocation, null, $"Failed to start process at {processInfo.FileName}", 1);
        }

        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();

        return new(invocation, stdout, stderr, process.ExitCode);
      }
    }
  }
}
