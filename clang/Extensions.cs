using ClangSharp;
using ClangSharp.Interop;

namespace clang;

public static class Extensions {
  public static IEnumerable<RecordDecl> Structs(this TranslationUnitDecl unit) {
    foreach (var child in unit.CursorChildren) {
      if (child.CursorKind == CXCursorKind.CXCursor_StructDecl) {
        yield return (RecordDecl) child;
      }
    }
  }

  public static IEnumerable<FunctionDecl> Functions(this TranslationUnitDecl unit) =>
    unit.CursorChildren.OfType<FunctionDecl>();

  public static IEnumerable<RecordDecl> Structs(this Cursor cursor) {
    foreach (var child in cursor.CursorChildren) {
      if (child.CursorKind == CXCursorKind.CXCursor_StructDecl) {
        yield return (RecordDecl) child;
      }
    }
  }
}
