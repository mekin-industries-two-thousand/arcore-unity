using ClangSharp;
using ClangSharp.Interop;

namespace clang;

public class Parse {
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

    public TranslationUnitDecl Execute() {
      var args =
        _includes.Select(include => $"-I{include}")
          .Concat(_defines.Select(define => $"-D{define}"))
          .ToList();

      if (_languageStandard != null) {
        args.Add($"std={_languageStandard}");
      }

      var index = CXIndex.Create();
      var error = CXTranslationUnit.TryParse(index, _path, args.ToArray(), default, default, out var translationUnit);
      if (error != CXErrorCode.CXError_Success)
        throw new InvalidOperationException(error.ToString());

      return TranslationUnit.GetOrCreate(translationUnit).TranslationUnitDecl;
    }
  }

  public static FluentQuery Path(string path) => new FluentQuery(path);
}
