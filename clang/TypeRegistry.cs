using System.Diagnostics;
using ClangSharp;
using ClangSharp.Interop;
using Yarr.CSharp;
using Yarr.Utils;
using Attribute = Yarr.CSharp.Attribute;

namespace Yarr.Clang;

public class TypeRegistry {
  public static TypeRegistry Instance { get; } = new();

  Dictionary<ClangSharp.Type, CSharp.Type> _cache = new();
  Dictionary<ClangSharp.Type, CSharp.Type> _arcoreObjects = new();
  List<CSharp.Enum> _arcoreEnums = new();
  Dictionary<string, CSharp.Type> _typesByName = new();

  public CSharp.Type? Get(string typename) => _typesByName.GetValueOrDefault(typename);

  string ConvertCEnumConstantNameToCSharpName(string enumName, string cName, Overrides.EnumOverride? @override) {
    if (@override != null) {
      return Utils.Extensions.JoinNotNullOrEmpty([
        @override.AddPrefix,
        cName.RemovePrefix(@override.RemovePrefix).SnakeCaseToPascalCase()
      ], "");
    }

    return cName
      .SnakeCaseToPascalCase()
      .RemovePrefix(enumName);
  }

  public void RegisterARCoreEnum(TypedefDecl typedefDecl, EnumDecl enumDecl, Overrides.EnumOverride? @override) {
    // NOTE(tim): The ARCore header defines enums like this:
    //
    // #define AR_DEFINE_ENUM(_type) \
    //   typedef int32_t _type;      \
    //   enum
    // #endif
    //
    // The AST doesn't express a relationship between _type and the enum, so we must rely on the lexical
    // relationship (i.e., the enum declaration immediately follows the typedef).
    var enumName = typedefDecl.Name;
    var @enum = new CSharp.Enum {
      Name = enumName,
      Modifiers = Modifier.Public,
      UnderlyingStorage = (Primitive)ResolveCSharpType(typedefDecl.UnderlyingType.CanonicalType),
      Constants = enumDecl.Enumerators.Select(constant => new EnumConstant {
        Name = ConvertCEnumConstantNameToCSharpName(enumName, constant.Name, @override),
        Value = constant.InitVal.ToString(),
        Attributes = constant.IsDeprecated
          ? [new Obsolete {Message = constant.GetDeprecationMessage()}]
          : []
      }).ToArray(),
    };

    _typesByName.Add(enumName, @enum);
    _cache.Add(typedefDecl.TypeForDecl, @enum);
    _arcoreEnums.Add(@enum);
  }

  public void RegisterARCoreObject(TypedefDecl typedefDecl, Overrides.ObjectOverride? @override) {
    var name = typedefDecl.ToString();

    Ownership ownership = 0;
    var brief = typedefDecl.Handle.RawCommentText.ToString();

    if (@override?.Ownership != null) {
      ownership = @override!.Ownership;
    } else {
      if (!string.IsNullOrEmpty(brief)) {
        var ownershipIndex = brief.IndexOf("@ref ownership", StringComparison.Ordinal);
        if (ownershipIndex != -1) {
          var startQuote = brief.IndexOf('\"', ownershipIndex + 1);
          if (startQuote != -1) {
            var endQuote = brief.IndexOf('\"', startQuote + 1);
            if (endQuote != -1) {
              ownership = brief[(startQuote + 1) .. endQuote]
                .Split(',')
                .Select(s => s.Trim().RemovePrefix("///").Trim()).ToOwnershipFlags();
            }
          }
        } else if (brief.Contains($"{name}_create") && brief.Contains($"{name}_destroy")) {
          ownership = Ownership.ValueType;
          Console.WriteLine(
            $"{typedefDecl} missing ownership tags; inferred {ownership} from create/destroy semantics.");
        } else if (brief.Contains("_acquire") && brief.Contains($"{name}_release")) {
          ownership = Ownership.ReferenceType | Ownership.LongLived;
          Console.WriteLine(
            $"{typedefDecl} missing ownership tags; inferred {ownership} from acquire/release semantics.");
        }
      }

      if (ownership == 0) {
        ownership = Ownership.ValueType;
        Console.WriteLine($"{typedefDecl} missing ownership tags; inferred {ownership} by default.");
      }
    }

    var trackableType = "";
    if (!string.IsNullOrEmpty(brief)) {
      const string trackableTypePrefix = "- Trackable type: @c #";
      var startIndex = brief.IndexOf(trackableTypePrefix, StringComparison.Ordinal);
      if (startIndex != -1) {
        var endIndex = brief.IndexOf("\r", startIndex + 1, StringComparison.Ordinal);
        if (endIndex == -1) {
          endIndex = brief.IndexOf("\n", startIndex + 1, StringComparison.Ordinal);
        }
        if (endIndex != -1) {
          trackableType = brief[(startIndex + trackableTypePrefix.Length) .. endIndex];
        }
      }
    }

    var record = (RecordType)typedefDecl.UnderlyingType.CanonicalType;
    var artype = CreateARCoreObject(name, ownership, trackableType, record);
    _cache.Add(record, artype);
    _typesByName.Add(name, artype);
  }

  public IEnumerable<CSharp.Type> RegisteredTypes => _cache.Values;
  public IEnumerable<CSharp.Type> ARCoreObjects => _arcoreObjects.Values;
  public IEnumerable<CSharp.Type> ARCoreEnums => _arcoreEnums;

  CSharp.Type GetARCoreObject(RecordType record) {
    if (_arcoreObjects.TryGetValue(record, out var type)) return type;
    throw new NotSupportedException();
  }

  CSharp.Type CreateARCoreObject(string name, Ownership ownership, string trackableType, RecordType record) {
    var @struct = new Struct {
      Modifiers = Modifier.Public | Modifier.Readonly | Modifier.Partial,
      Name = name,
    };

    _arcoreObjects.Add(record, @struct);

    var implements = new List<CSharp.Type>();
    implements.Add(Interface.Equatable(@struct));

    var members = new List<Member>();
    members.Add(new Field {
      Modifiers = Modifier.Readonly,
      Type = Primitive.IntPtr,
      Name = "_self",
    });

    members.Add(new Constructor {
      Type = @struct,
      Parameters = [
        new Parameter {
          Type = Primitive.IntPtr,
          Name = "value"
        }
      ],
      IsExpressionBodied = true,
      Body = "_self = value",
      Name = ""
    });

    members.Add(new Property {
      Modifiers = Modifier.Public,
      Type = Primitive.Bool,
      Getter = new() {
        IsExpressionBodied = true,
        Body = "_self == 0",
      },
      Name = "IsNull",
    });

    members.Add(new Method {
      Modifiers = Modifier.Public,
      Type = Primitive.IntPtr,
      IsExpressionBodied = true,
      Name = "ToIntPtr",
      Body = "_self"
    });

    members.Add(new Method {
      Modifiers = Modifier.Public | Modifier.Static,
      Type = @struct,
      IsExpressionBodied = true,
      Name = "FromIntPtr",
      Parameters = [
        new Parameter {
          Type = Primitive.IntPtr,
          Name = "ptr",
        }
      ],
      Body = "new(ptr)"
    });

    members.Add(new Method {
      Modifiers = Modifier.Public | Modifier.Override,
      Type = Primitive.Int32,
      Name = "GetHashCode",
      Body = "_self.GetHashCode()",
      IsExpressionBodied = true,
    });

    members.Add(new Method {
      Modifiers = Modifier.Public | Modifier.Override,
      Type = Primitive.Bool,
      Name = "Equals",
      Parameters = [
        new Parameter {
          Type = Class.Object,
          Name = "obj",
        }
      ],
      Body = $"obj is {@struct} other && this == other",
      IsExpressionBodied = true,
    });

    members.Add(new ConversionOperator {
      Modifiers = Modifier.Public | Modifier.Static,
      Type = Primitive.Bool,
      IsExpressionBodied = true,
      Parameters = [
        new Parameter {
          Name = "value",
          Type = @struct,
        }
      ],
      Body = "value._self != 0",
      Name = "",
    });

    members.Add(new Field {
      Modifiers = Modifier.Public | Modifier.Static | Modifier.Readonly,
      Type = @struct,
      Name = "Null",
      Value = "new(0)"
    });

    members.Add(new Method {
      Modifiers = Modifier.Public,
      Type = Primitive.Bool,
      Name = "Equals",
      Parameters = [
        new Parameter {
          Type = @struct,
          Name = "other",
        }
      ],
      IsExpressionBodied = true,
      Body = "_self == other._self",
    });

    members.Add(new Operator {
      Modifiers = Modifier.Public | Modifier.Static,
      Type = Primitive.Bool,
      Name = "==",
      Parameters = [
        new Parameter {
          Type = @struct,
          Name = "lhs",
        },
        new Parameter {
          Type = @struct,
          Name = "rhs",
        }
      ],
      IsExpressionBodied = true,
      Body = "lhs._self == rhs._self",
    });

    members.Add(new Operator {
      Modifiers = Modifier.Public | Modifier.Static,
      Type = Primitive.Bool,
      Name = "!=",
      Parameters = [
        new Parameter {
          Type = @struct,
          Name = "lhs",
        },
        new Parameter {
          Type = @struct,
          Name = "rhs",
        }
      ],
      IsExpressionBodied = true,
      Body = "lhs._self != rhs._self",
    });

    if ((ownership & Ownership.ValueType) != 0) {
      implements.Add(ARCore.Interfaces.ValueType);
      implements.Add(Interface.Disposable);
    }

    if ((ownership & Ownership.ReferenceType) != 0) {
      implements.Add(ARCore.Interfaces.ReferenceType);
      implements.Add(Interface.Disposable);

      if ((ownership & Ownership.LongLived) != 0) {
        implements.Add(ARCore.Interfaces.LongLived);
      }

      if ((ownership & Ownership.TransientLargeData) != 0) {
        implements.Add(ARCore.Interfaces.TransientLargeData);
      }
    }

    if (!string.IsNullOrEmpty(trackableType)) {
      implements.Add(ARCore.Interfaces.ArTrackable);
      var arTrackableType = _arcoreEnums.First(e => e.Name == "ArTrackableType");
      var arTrackable = _typesByName["ArTrackable"] as Struct;

      var trackableTypeField = new Field {
        Modifiers = Modifier.Public | Modifier.Static | Modifier.Readonly,
        Name = "TrackableType",
        Type = arTrackableType,
        Value = $"{arTrackableType.Name}.{trackableType.RemovePrefix("AR_TRACKABLE_").SnakeCaseToPascalCase()}",
      };
      members.Add(trackableTypeField);

      members.Add(new Property {
        Name = $"{ARCore.Interfaces.ArTrackable.Name}.TrackableTypeInternal",
        Type = arTrackableType,
        Getter = new PropertyMethod {
          IsExpressionBodied = true,
          Body = trackableTypeField.Value,
        }
      });

      members.Add(new Method {
        Name = $"{ARCore.Interfaces.ReferenceType.Name}.Release",
        Type = Primitive.Void,
        IsExpressionBodied = true,
        Body = "Dispose()"
      });

      members.Add(new Method {
        Modifiers = Modifier.Public,
        Name = "Dispose",
        Type = Primitive.Void,
        IsExpressionBodied = true,
        Body = "ArTrackable_release(this)"
      });

      members.Add(new ConversionOperator {
        Modifiers = Modifier.Public | Modifier.Static,
        IsExpressionBodied = true,
        Type = arTrackable,
        Parameters = [
          new Parameter {
            Name = "obj",
            Type = @struct,
          }
        ],
        Body = $"{arTrackable}.FromIntPtr(obj._self)",
      });
    }

    @struct.Members = members;
    @struct.Implements = implements.ToArray();

    return @struct;
  }

  CSharp.Type Resolve(ClangSharp.Type clangType) {
    if (clangType is ElaboratedType elaborated) {
      if (elaborated.Desugar is TypedefType typedef) {
        if (typedef.Decl.Next() is EnumDecl) {
          if (_cache.ContainsKey(typedef)) {
            return ResolveCSharpType(typedef);
          }

          throw new NotSupportedException();
        } else if (typedef.AsTagDecl is RecordDecl record) {
          if (record.Spelling.StartsWith("Ar") && record.Spelling.EndsWith("_")) {
            return GetARCoreObject((RecordType)typedef.CanonicalType);
          } else if (record.CursorChildren.Count > 1) {
            Console.WriteLine($"Warning: Create {record} by hand");
            return new Struct {
              Name = record.ToString(),
              IsIncomplete = true,
            };
          }
        } else if (typedef.CanonicalType is ConstantArrayType arrayType) {
          var elementType = ResolveCSharpType(arrayType.ElementType);
          var s = new Struct {
            Modifiers = Modifier.Partial | Modifier.Public | Modifier.Readonly,
            Name = typedef.ToString(),
            Members = Enumerable
              .Range(0, (int)arrayType.Size)
              .Select(i => new Field {
                Modifiers = Modifier.Readonly,
                Name = $"_item{i}",
                Type = elementType,
              })
              .Cast<Member>()
              .Append(new Property {
                Modifiers = Modifier.Public,
                Name = "Count",
                Type = Primitive.Int32,
                Getter = new PropertyMethod {
                  Body = arrayType.Size.ToString(),
                  IsExpressionBodied = true,
                }
              })
              .Append(new BracketOperator {
                Modifiers = Modifier.Public,
                Type = elementType,
                Parameters = [new Parameter {
                    Name = "index",
                    Type = Primitive.Int32,
                  }
                ],
                IsExpressionBodied = true,
                Body = Enumerable
                  .Range(0, (int)arrayType.Size)
                  .Select(i => $"{i} => _item{i},".Indent())
                  .Append("_ => throw new IndexOutOfRangeException()".Indent())
                  .Append("}")
                  .Prepend("index switch {")
                  .JoinNotNullOrEmpty('\n'),
              })
              .Append(new Method {
                Modifiers = Modifier.Public,
                Name = "Dispose",
                Type = Primitive.Void,
                Body = Enumerable
                  .Range(0, (int)arrayType.Size)
                  .Select(i => $"_item{i}.Dispose();")
                  .JoinNotNullOrEmpty('\n')
              })
              .ToList(),
            Implements = [
              Interface.Disposable,
              Interface.ReadOnlyList(elementType)
            ]
          };

          _arcoreObjects.Add(arrayType, s);
          return s;
        } else {
          return ResolveCSharpType(typedef.UnqualifiedDesugaredType);
        }
      }
    }

    switch (clangType.Desugar.Kind) {
      case CXTypeKind.CXType_Void: return Primitive.Void;
      case CXTypeKind.CXType_Bool: return Primitive.Bool;
      case CXTypeKind.CXType_SChar: return Primitive.Int8;
      case CXTypeKind.CXType_Char_S: return Primitive.Int8;
      case CXTypeKind.CXType_Char_U: return Primitive.UInt8;
      case CXTypeKind.CXType_Short: return Primitive.Int16;
      case CXTypeKind.CXType_Int: return Primitive.Int32;
      case CXTypeKind.CXType_Long: return Primitive.Int32;
      case CXTypeKind.CXType_LongLong: return Primitive.Int64;
      case CXTypeKind.CXType_UChar: return Primitive.UInt8;
      case CXTypeKind.CXType_UShort: return Primitive.UInt16;
      case CXTypeKind.CXType_UInt: return Primitive.UInt32;
      case CXTypeKind.CXType_ULong: return Primitive.UInt32;
      case CXTypeKind.CXType_ULongLong: return Primitive.UInt64;
      case CXTypeKind.CXType_Float: return Primitive.Float;
      case CXTypeKind.CXType_Double: return Primitive.Double;
    }

    if (clangType.IsPointerType) {
      if (clangType.PointeeType.AsTagDecl is RecordDecl record && _arcoreObjects.TryGetValue((RecordType)record.TypeForDecl, out var artype)) {
        return artype;
      }
      return new Pointer {
        // Todo(tim): this should pick up pointers to opaque types but doesn't seem to (e.g., ArSession**)
        Pointee = ResolveCSharpType(clangType.PointeeType),
      };
    }

    throw new NotImplementedException($"Implement support for {clangType}");
  }

  public CSharp.Type ResolveCSharpType(ClangSharp.Type clangType) {
    if (!_cache.TryGetValue(clangType, out var csharpType)) {
      csharpType = Resolve(clangType);
      if (csharpType == null) throw new InvalidOperationException();
      _cache.Add(clangType, csharpType);
    }

    return csharpType;
  }
}
