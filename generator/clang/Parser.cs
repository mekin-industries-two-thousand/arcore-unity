using ClangSharp;
using ClangSharp.Interop;

namespace Yarr.Clang;

public class Parser {
  public struct FluentQuery{
    readonly string _path;

    readonly HashSet<string> _includes = new();

    readonly HashSet<string> _defines = new();

    string? _languageStandard = null;

    public FluentQuery(string path) {
      _path = path;
    }

    public FluentQuery Include(string path) {
      _includes.Add(path);
      return this;
    }

    public FluentQuery Define(string define) {
      _defines.Add(define);
      return this;
    }

    public FluentQuery LanguageStandard(string std) {
      _languageStandard = std;
      return this;
    }

    public TranslationUnitDecl Parse() {
      var args =
        _includes.Select(include => $"-I{include}")
          .Concat(_defines.Select(define => $"-D{define}"))
          .ToList();

      args.Add("-ffreestanding");
      args.Add("-xc");
      if (_languageStandard != null) {
        args.Add($"-std={_languageStandard}");
      }

      var options =
        CXTranslationUnit_Flags.CXTranslationUnit_IncludeAttributedTypes |
        CXTranslationUnit_Flags.CXTranslationUnit_DetailedPreprocessingRecord;

      var index = CXIndex.Create();
      var error = CXTranslationUnit.TryParse(index, _path, args.ToArray(), default, options, out var translationUnit);
      if (error != CXErrorCode.CXError_Success)
        throw new InvalidOperationException(error.ToString());

      foreach (var diag in translationUnit.DiagnosticSet) {
        Console.WriteLine(diag);
      }

      if (translationUnit.DiagnosticSet.Any())
        throw new InvalidOperationException("Abort due to compilation errors");

      return TranslationUnit.GetOrCreate(translationUnit).TranslationUnitDecl;
    }
  }

  public static FluentQuery Path(string path) => new FluentQuery(path);
}
