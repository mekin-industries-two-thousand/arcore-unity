using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using Yarr.Utils;

namespace Yarr.CSharp;

[Flags]
public enum Modifier : uint {
  None = 0,
  Public =    1 << 0,
  Private =   1 << 1,
  Protected = 1 << 2,
  Internal =  1 << 3,
  File =      1 << 4,
  New =       1 << 5,
  Abstract =  1 << 6,
  Virtual =   1 << 7,
  Override =  1 << 8,
  Sealed =    1 << 9,
  Static =    1 << 10,
  Readonly =  1 << 11,
  Unsafe =    1 << 12,
  Volatile =  1 << 13,
  Extern =    1 << 14,
  Async =     1 << 15,
  Required =  1 << 16,
  Fixed =     1 << 17,
  Partial =   1 << 18,
  In =        1 << 19,
  Ref =       1 << 20,
  Out =       1 << 21,
}

public static class Extensions {
  extension(Modifier value) {
    public IEnumerable<string> ToKeywords() {
      for (var bit = 0; bit <= 21; bit++) {
        var testBit = (Modifier) (1 << bit);
        if ((value & testBit) != 0) {
          yield return testBit.ToString().ToLower();
        }
      }
    }
  }

  extension(string str) {
    public string PrefixIfNotEmpty(string prefix) => string.IsNullOrEmpty(str) ? "" : $"{prefix}{str}";
    public string Indent(int count = 1) => str.PrefixIfNotEmpty(Constants.GetIndent(count));
    public IEnumerable<string> IndentLines(int count = 1) => str.TrimEnd('\n').Split('\n').Indent();
  }

  extension(IEnumerable<string> lines) {
    public IEnumerable<string> Indent(int count = 1) {
      var indent = Constants.GetIndent(count);
      foreach (var line in lines) {
        yield return line.PrefixIfNotEmpty(indent);
      }
    }
  }

  public static IEnumerable<T> Filter<T>(this IEnumerable<T> collection, Func<T, bool> pred) {
    foreach (var item in collection) {
      if (pred(item)) {
        yield return item;
      }
    }
  }
}

public abstract class Member : IRenderable {
  public string Comment = "";
  public Attribute[] Attributes = [];
  public Modifier Modifiers;
  public string Keywords => string.Join(' ', Modifiers.ToKeywords());
  public required Type Type;

  public string? Name;

  public virtual string Decl =>
    Modifiers
      .ToKeywords()
      .AppendNonNullOrEmpty(Type)
      .Append(Name!)
      .JoinNotNullOrEmpty(' ');

  public abstract IEnumerable<string> GetDefinition();

  public IEnumerable<string> Render() => GetDefinition();
}

public class Field : Member {
  public string? Value;
  public string TypePrefix = "";

  public override string Decl =>
    Modifiers
      .ToKeywords()
      .AppendNonNullOrEmpty(string.IsNullOrEmpty(TypePrefix) ? Type : TypePrefix + Type)
      .Append(Name!)
      .JoinNotNullOrEmpty(' ');

  public override IEnumerable<string> GetDefinition() {
    if (!string.IsNullOrEmpty(Comment)) {
      foreach (var line in Comment.Split('\n')) {
        yield return $"// {line}";
      }
    }

    if (Value != null) {
      yield return $"{Decl} = {Value};";
    } else {
      yield return $"{Decl};";
    }
  }
}

public record Parameter {
  public string? Comment;
  public Modifier Modifiers;
  public required Type Type;
  public required string Name;

  public override string ToString() => ToString(includeType: true);

  public string ToString(bool includeType) =>
    Modifiers
      .ToKeywords()
      .Concat([includeType ? Type.ToString() : null, Name, string.IsNullOrEmpty(Comment) ? null : $"/* {Comment} */",])
      .JoinNotNullOrEmpty(' ');

}

public class Method : Member {
  public Parameter[] Parameters = [];
  public bool IsExpressionBodied;
  public string? Body;

  public bool IsCtor {
    get => Type == null;
    set => Type = null;
  }

  public override string Decl => $"{base.Decl}({string.Join(", ", Parameters)})";

  public override IEnumerable<string> GetDefinition() {
    if (!string.IsNullOrEmpty(Comment)) {
      foreach (var line in Comment.Split('\n')) {
        yield return $"// {line}";
      }
    }

    if ((Modifiers & Modifier.Extern) != 0 || (Modifiers & Modifier.Abstract) != 0) {
      yield return $"{Decl};";
    } else if (Body == null) {
      yield return $"{Decl};";
    } else if (IsExpressionBodied) {
      foreach (var line in string.Join(' ', [Decl, "=>", $"{Body};"]).Split('\n')) {
        yield return line;
      }
    } else {
      if (string.IsNullOrEmpty(Body)) {
        yield return $"{Decl} {{ }}";
      } else {
        yield return $"{Decl} {{";
        foreach (var line in Body.IndentLines()) {
          yield return line;
        }

        yield return "}";
      }
    }
  }
}

public class WrappedMethod : Method {
  public Method OriginalMethod;
}

public class Constructor : Method {
  public override string Decl => $"{Modifiers.ToKeywords().Append(Type.ToString()).JoinNotNullOrEmpty(' ')}({string.Join(", ", Parameters)})";
}

public class Operator : Method {
  public override string Decl =>
    $"{((string[])[Keywords, Type.ToString(), "operator", Name]).JoinNotNullOrEmpty(' ')}({string.Join(", ", Parameters)})";
}

public class BracketOperator : Method {
  public override string Decl =>
    $"{((string[]) [
      Keywords,
      Type.ToString(),
      $"this[{Parameters[0].Type} {Parameters[0].Name}]",
    ]).JoinNotNullOrEmpty(' ')}";
}

public class ConversionOperator : Method {
  public bool IsExplicit = false;
  public override string Decl =>
    $"{((string[]) [
      Keywords,
      IsExplicit ? "explicit" : "implicit",
      "operator",
      Type.ToString()
    ]).JoinNotNullOrEmpty(' ')}({string.Join(", ", Parameters)})";
}

public enum PropertyKind {
  Getter,
  Setter,
}

public class PropertyMethod {
  public Modifier Modifiers;
  public bool IsExpressionBodied;
  public required string Body;

  public IEnumerable<string> GetDefinition(PropertyKind kind) {
    var kindSpelling = kind == PropertyKind.Getter ? "get" : "set";
    if (IsExpressionBodied) {
      yield return Modifiers.ToKeywords().Concat([kindSpelling, "=>", Body + ";"]).JoinNotNullOrEmpty(' ');
    } else {
      yield return $"{kindSpelling} {{";
      foreach (var line in Body.IndentLines(1)) {
        yield return line;
      }

      yield return "}";
    }
  }
}

public class AutoProperty : Member {
  public bool HasSetter;
  public Modifier SetterModifiers;
  public string? Value;

  public override IEnumerable<string> GetDefinition() {
    IEnumerable<string> Parts() {
      yield return Decl;
      yield return "{";
      yield return "get;";
      if (HasSetter) {
        yield return SetterModifiers.ToKeywords().Append("set;").JoinNotNullOrEmpty(' ');
      }
      yield return "}";

      if (!string.IsNullOrEmpty(Value)) {
        yield return "=";
        yield return $"{Value};";
      }
    }

    yield return string.Join(' ', Parts());
  }
}

public class Property : Member {
  public PropertyMethod? Getter;
  public PropertyMethod? Setter;
  public override IEnumerable<string> GetDefinition() {
    IEnumerable<string> Setger(PropertyMethod method, PropertyKind kind) {
      if (method.IsExpressionBodied) {
        yield return $"{Decl} => {method.Body};";
      } else {
        yield return $"{Decl} {{";
        foreach (var line in method.GetDefinition(kind).Indent()) {
          yield return line;
        }
        yield return "}";
      }
    }

    if (Getter != null && Setter != null) {
      yield return $"{Decl} {{";

      foreach (var line in Getter.GetDefinition(PropertyKind.Getter).Indent()) {
        yield return line;
      }

      foreach (var line in Setter.GetDefinition(PropertyKind.Setter).Indent()) {
        yield return line;
      }

      yield return "}";
    } else if (Getter != null) {
      foreach (var line in Setger(Getter, PropertyKind.Getter)) {
        yield return line;
      }
    } else if (Setter != null) {
      foreach (var line in Setger(Setter, PropertyKind.Setter)) {
        yield return line;
      }
    } else {
      throw new InvalidOperationException("A property must have a getter or a setter");
    }
  }
}

public interface IRenderable {
  IEnumerable<string> Render();
}

public class Comment : IRenderable {
  public string Content;
  public int SlashCount = 2;

  public IEnumerable<string> Render() {
    if (string.IsNullOrEmpty(Content)) yield break;

    foreach (var line in Content.Split('\n')) {
      yield return $"{new string('/', SlashCount)} {line}";
    }
  }
}

// public class XmlDocComment : IRenderable {
//   public struct Param {
//     public string Name;
//     public string Content;
//   }
//
//   public string? Summary;
//   public string? Remarks;
//   public string[] Seealso = [];
//   public string[] Throws = [];
//   public string[] Params = [];
// }

public class PreprocessorDirective : IRenderable {
  public string Text;

  public IEnumerable<string> Render() {
    yield return Text;
  }

  public static readonly PreprocessorDirective Else = new() {Text = "#else"};
  public static readonly PreprocessorDirective Endif = new() {Text = "#endif"};
}

public class If : PreprocessorDirective {
  [SetsRequiredMembers]
  public If(string define) {
    Text = $"#if {define}";
  }

  public static readonly If Editor = new("UNITY_EDITOR");
  public static readonly If Android = new("UNITY_ANDROID");
  public static readonly If AndroidOnly = new("UNITY_ANDROID && !UNITY_EDITOR");
}

public class Elif : PreprocessorDirective {
  [SetsRequiredMembers]
  public Elif(string define) {
    Text = $"#elif {define}";
  }

  public static readonly Elif Editor = new("UNITY_EDITOR");
  public static readonly Elif Android = new("UNITY_ANDROID");
  public static readonly Elif AndroidOnly = new("UNITY_ANDROID && !UNITY_EDITOR");
}

public abstract class Type : IRenderable {
  public Modifier Modifiers;
  public string Namespace = "";
  public abstract bool IsUnmanaged { get; }
  public IEnumerable<string> Render() => GetDefinition();
  public abstract IEnumerable<string> GetDefinition();
  public override string ToString() => throw new NotImplementedException();
}

public abstract class NamedType : Type {
  public required string Name;
  public override string ToString() => Name;
  public string FullyQualifiedName => string.IsNullOrEmpty(Namespace) ? ToString() : $"{Namespace}.{this}";
}

public class Primitive : NamedType {
  public override bool IsUnmanaged => true;

  public static readonly Primitive Bool = new() {Name = "bool"};
  public static readonly Primitive Int8 = new() {Name = "sbyte"};
  public static readonly Primitive Int16 = new() {Name = "short"};
  public static readonly Primitive Int32 = new() {Name = "int"};
  public static readonly Primitive Int64 = new() {Name = "long"};
  public static readonly Primitive UInt8 = new() {Name = "byte"};
  public static readonly Primitive UInt16 = new() {Name = "ushort"};
  public static readonly Primitive UInt32 = new() {Name = "uint"};
  public static readonly Primitive UInt64 = new() {Name = "ulong"};
  public static readonly Primitive Char = new() {Name = "char"};
  public static readonly Primitive Float = new() {Name = "float"};
  public static readonly Primitive Double = new() {Name = "double"};
  public static readonly Primitive IntPtr = new() {Name = "nint"};
  public static readonly Primitive UIntPtr = new() {Name = "nuint"};
  public static readonly Primitive Void = new() {Name = "void"};

  public static Primitive GetByCName(string typename) => typename switch {
    "uint8_t" => UInt8,
    "unsigned char" => UInt8,
    "int8_t" => Int8,
    "char" => Int8,
    "int16_t" => Int16,
    "uint16_t" => UInt16,
    "int" => Int32,
    "int32_t" => Int32,
    "uint32_t" => UInt32,
    "unsigned" => UInt32,
    "unsigned int" => UInt32,
    "int64_t" => Int64,
    "uint64_t" => UInt64,
  };

  public override IEnumerable<string> GetDefinition() => throw new NotImplementedException();
}

public class Pointer : Type {
  public required Type Pointee;
  public static readonly Pointer Void = new() { Pointee = Primitive.Void };

  public override string ToString() => $"{Pointee}*";
  public override bool IsUnmanaged => true;
  public override IEnumerable<string> GetDefinition() => throw new NotImplementedException();
}

public class Array : Type {
  public required Type BaseType;
  public override bool IsUnmanaged => false;
  public override string ToString() => $"{BaseType}[]";
  public override IEnumerable<string> GetDefinition() => throw new NotImplementedException();
}

public abstract class CompoundType : NamedType {
  public Attribute[] Attributes = [];
  public Type[] TypeParameters = [];
  public Type[] Implements = [];
  public List<IRenderable> Renderables = new();
  public bool IsIncomplete;
  public bool SeparateMembers;

  public abstract string Keyword { get; }

  public bool IsGeneric => TypeParameters.Length > 0;

  public override IEnumerable<string> GetDefinition() {
    var decl = Modifiers.ToKeywords().Concat([Keyword, ToString()]);
    if (Implements.Length > 0) {
      decl = decl.Concat([":", string.Join(", ", Implements)]);
    }

    decl = decl.Concat(["{"]);

    foreach (var attribute in Attributes) {
      yield return attribute.ToString().Indent();
    }

    yield return string.Join(' ', decl);

    var first = true;
    foreach (var renderable in Renderables) {
      if (SeparateMembers) {
        if (!first) yield return "";
        first = false;
      }

      if (renderable is Member member) {
        foreach (var attribute in member.Attributes.Select(a => a.ToString()).Indent()) {
          yield return attribute;
        }
      }

      foreach (var line in renderable.Render().Indent()) {
        yield return line;
      }
    }

    yield return "}";
  }

  public override string ToString() => TypeParameters.Length == 0
    ? Name
    : $"{Name}<{string.Join(", ", TypeParameters)}>";
}

public class Interface : CompoundType {
  public override bool IsUnmanaged => false;
  public override string Keyword => "interface";

  public static readonly Interface Disposable = new() {Name = "IDisposable", Namespace = "System"};
  public static Interface Equatable(Type type) => new() {Name = "IEquatable", TypeParameters = [type], Namespace = "System"};
  public static Interface ReadOnlyList(Type type) => new() {
    Name = "IReadOnlyList",
    TypeParameters = [type],
    Namespace = "System.Collections.Generic",
  };
}

public class Struct : CompoundType {
  public override bool IsUnmanaged => Renderables
    .OfType<Field>()
    .Select(f => f.Type)
    .Where(t => t != this)
    .All(t => t.IsUnmanaged);

  public override string Keyword => "struct";

  public static readonly Struct Guid = new() {Name = "Guid", Namespace = "System"};
}

public class Class : CompoundType {
  public override bool IsUnmanaged => false;
  public override string Keyword => "class";

  public static readonly Class Object = new() {Name = "object"};

  public static readonly Class Version = new() {
    Namespace = "System",
    Name = "Version",
  };
}

public class Attribute {
  public required string Name;
  public string Namespace = "";

  protected virtual IEnumerable<string> Parameters() {
    yield break;
  }

  public override string ToString() => Parameters().Any()
    ? $"[{Name}({string.Join(", ", Parameters())})]"
    : $"[{Name}]";

  public static readonly Attribute Flags = new() {Name = "Flags"};
}

public class UnmanagedFunctionPointer : Attribute {
  public required CallingConvention CallingConvention;

  protected override IEnumerable<string> Parameters() {
    yield return $"{nameof(System.Runtime.InteropServices.CallingConvention)}.{CallingConvention}";
  }

  [SetsRequiredMembers]
  public UnmanagedFunctionPointer(CallingConvention callingConvention = CallingConvention.Cdecl) {
    Name = "UnmanagedFunctionPointer";
    Namespace = "System.Runtime.InteropServices";
    CallingConvention = callingConvention;
  }
}

public class Obsolete : Attribute {
  public string? Message;
  public bool IsError;

  [SetsRequiredMembers]
  public Obsolete() {
    Name = "Obsolete";
    Namespace = "System";
  }

  protected override IEnumerable<string> Parameters() {
    if (Message != null) {
      yield return $"\"{Message}\"";
      if (IsError) {
        yield return "true";
      }
    }
  }
}

public class DllImport : Attribute {
  public required string DllName;
  public CallingConvention? CallingConvention;
  public string? EntryPoint;

  public DllImport() {
    Name = "DllImport";
    Namespace = "System.Runtime.InteropServices";
  }

  [SetsRequiredMembers]
  public DllImport(string dllName) : this() => DllName = dllName;

  protected override IEnumerable<string> Parameters() {
    yield return $"\"{DllName}\"";
    if (CallingConvention != null) {
      yield return $"CallingConvention = {nameof(System.Runtime.InteropServices.CallingConvention)}.{CallingConvention}";
    }

    if (EntryPoint != null) {
      yield return $"EntryPoint = \"{EntryPoint}\"";
    }
  }
}

public record EnumConstant {
  public Attribute[] Attributes = [];
  public required string Name;
  public string? Value;

  public override string ToString() => Value != null ? $"{Name} = {Value}" : Name;
}

public class Enum : NamedType {
  public Attribute[] Attributes = [];
  public EnumConstant[] Constants = [];
  public Primitive? UnderlyingStorage;
  public override bool IsUnmanaged => true;

  public override IEnumerable<string> GetDefinition() {
    foreach (var attr in Attributes) {
      yield return attr.ToString();
    }

    var decl = Modifiers.ToKeywords().Concat(["enum", Name]);
    if (UnderlyingStorage != null) {
      decl = decl.Concat([":", UnderlyingStorage.ToString()]);
    }

    decl = decl.Concat(["{"]);
    yield return string.Join(' ', decl);

    foreach (var constant in Constants) {
      foreach (var attr in constant.Attributes) {
        yield return attr.ToString().Indent();
      }
      yield return $"{constant.ToString().Indent()},";
    }

    yield return "}";
  }
}

public class Delegate : NamedType {
  public Attribute[] Attributes = [];
  public Parameter[] Parameters = [];
  public required Type ReturnType;
  public override bool IsUnmanaged => false;

  public override IEnumerable<string> GetDefinition() {
    foreach (var attr in Attributes) {
      yield return attr.ToString();
    }

    var decl = Modifiers
        .ToKeywords()
        .Concat(["delegate", ReturnType.ToString(), Name])
      .JoinNotNullOrEmpty(' ');

    yield return $"{decl}({string.Join(", ", Parameters.Select(p => string.Join(' ', [..p.Modifiers.ToKeywords(), p.Type.ToString(), p.Name])))});";
  }
}

public class File {
  public string[] Comments = [];
  public string[] AdditionalNamespaces = [];
  public IEnumerable<string> ComputedNamespaces {
    get {
      var set = new HashSet<string?>();
      foreach (var type in Renderables.OfType<Type>()) {
        set.Add(type.Namespace);
        if (type is CompoundType ctype) {
          set.UnionWith(ctype.TypeParameters.Select(p => p.Namespace));
          set.UnionWith(ctype.Implements.Select(i => i.Namespace));
          set.UnionWith(ctype.Renderables.OfType<Member>().Select(m => m.Type?.Namespace));
          set.UnionWith(ctype.Renderables.OfType<Member>().SelectMany(m => m.Attributes).Select(a => a.Namespace));
          set.UnionWith(ctype.Renderables.OfType<Method>().SelectMany(m => m.Parameters).Select(p => p.Type.Namespace));
        }
      }

      set.UnionWith(AdditionalNamespaces);
      set.Remove(Namespace);

      return set
        .Where(n => !string.IsNullOrEmpty(n))
        .Select(n => n!);
    }
  }

  public required string Namespace;
  public string[] StaticUsings = [];

  public IRenderable[] Renderables = [];

  public IEnumerable<string> GetLines() {
    IEnumerable<string> Chunks() {
      foreach (var renderable in Renderables) {
        yield return string.Join('\n', renderable.Render().Indent(renderable is PreprocessorDirective ? 0 : 1));
      }
    }

    if (Comments.Length > 0) {
      yield return string.Join("\n//\n", Comments);
      yield return "";
    }

    foreach (var @namespace in ComputedNamespaces.Order()) {
      yield return $"using {@namespace};";
    }
    if (ComputedNamespaces.Any()) yield return "";

    foreach (var @namespace in StaticUsings) {
      yield return $"using static {@namespace};";
    }
    if (StaticUsings.Any()) yield return "";

    yield return $"namespace {Namespace} {{";
    yield return string.Join("\n\n", Chunks());
    yield return "}";
  }

  public override string ToString() => string.Join('\n', GetLines());
}
