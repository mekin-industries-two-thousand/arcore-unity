using System.Text;
using ClangSharp;
using ClangSharp.Interop;
using Yarr.Utils;

namespace Yarr.Clang;

public static class Extensions {
  extension(string str) {
    public string SnakeCaseToPascalCase() => string.Join("", str
      .Split('_')
      .Select(part => part.Length > 1 ? part[0] + part[1..]
        .ToLower() : part));

    public string SnakeCaseToCamelCase() => string.Join("", str
      .Split('_')
      .Select(part => part.ToLower())
      .Select((part, i) => i == 0 ? part : part.Capitalize()));

    public string RemovePrefix(string prefix) {
      var index = 0;
      for (; index < Math.Min(prefix.Length, str.Length); index++) {
        if (prefix[index] != str[index]) {
          break;
        }
      }

      return str[index ..];
    }

    public IEnumerable<string> SplitOnCase() {
      var sb = new StringBuilder();
      var previousWasSplit = false;
      foreach (var c in str) {
        var isSplitChar = (c is >= 'A' and <= 'Z') || (c is >= '0' and <= '9');
        if (isSplitChar && previousWasSplit) {
          yield return sb.ToString();
          sb.Clear();
          sb.Append(c);
        } else {
          sb.Append(c.ToString().ToUpper()[0]);
        }

        previousWasSplit = !isSplitChar;
      }

      if (sb.Length > 0) {
        yield return sb.ToString();
      }
    }
  }

  extension(IEnumerable<string> source) {
    public int CountMatches(IEnumerable<string> other) {
      var matchCount = 0;
      using var a = source.GetEnumerator();
      using var b = other.GetEnumerator();
      while (a.MoveNext() && b.MoveNext()) {
        if (a.Current == b.Current) {
          matchCount++;
        } else {
          break;
        }
      }

      return matchCount;
    }
  }

  extension(Attr attr) {
    public string GetDeprecationMessage() {
      var sb = new StringBuilder();
      foreach (var line in attr.GetSource()) {
        var firstQuote = line.IndexOf('\"');
        var lastQuote = line.LastIndexOf('\"');
        if (firstQuote != -1 && lastQuote != -1) {
          sb.Append(line[(firstQuote + 1) .. lastQuote]);
        }
      }

      return sb.ToString();
    }
  }

  extension(Decl decl) {
    public string? GetDeprecationMessage() {
      if (!decl.IsDeprecated) return null;
      unsafe {
        int alwaysDeprecated, alwaysUnavailable;
        CXString deprecatedMessage, unavailableMessage;

        if (clang.getCursorPlatformAvailability(decl.Handle,
              &alwaysDeprecated, &deprecatedMessage,
              &alwaysUnavailable, &unavailableMessage,
              null, 0) == 0) {
          return deprecatedMessage.ToString();
        };
      }

      // Fallback to parsing the code
      return decl
        .Attrs
        .First(attr => attr.Kind == CX_AttrKind.CX_AttrKind_Deprecated)
        .GetDeprecationMessage();
    }
  }

  extension(Cursor cursor) {
    public IEnumerable<string> GetSource() {
      cursor.Extent.Start.GetFileLocation(out var startFile, out var startLine, out var startColumn, out var startOffset);
      cursor.Extent.End.GetFileLocation(out var endFile, out var endLine, out var endColumn, out var endOffset);
      if (startFile != endFile) {
        throw new InvalidOperationException();
      }

      var lines = File.ReadAllLines(startFile.Name.ToString());
      return lines.Skip((int) (startLine - 1)).Take((int) (endLine - startLine + 1));
    }

    public Cursor Previous() {
      var children = cursor.LexicalParentCursor.CursorChildren.ToArray();
      return children[children.IndexOf(cursor) - 1];
    }

    public Cursor Next() {
      var children = cursor.LexicalParentCursor.CursorChildren.ToArray();
      return children[children.IndexOf(cursor) + 1];
    }
  }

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
