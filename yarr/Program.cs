using clang;
using ClangSharp;
using ClangSharp.Interop;

namespace yarr;

static class Program{
  private static string _arcoreIncludePath = "arcore/libraries/include/arcore_c_api.h";

  static void Main() {
    var translationUnit = Parse
      .Path(_arcoreIncludePath)
      .Execute();

    var functions = new Dictionary<string, FunctionDecl>();
    foreach (var func in translationUnit
               .CursorChildren
               .OfType<FunctionDecl>()
               .Where(cursor => cursor.Spelling.StartsWith("Ar"))) {
      var type = func.Spelling.Before('_');
      var funcName = func.Spelling.After('_');
      Console.WriteLine($"{type}::{funcName.ToPascalCase()}");
      functions[type] = func;
    }
  }
}