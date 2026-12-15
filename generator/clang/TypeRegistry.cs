using ClangSharp;
using ClangSharp.Interop;
using Yarr.CSharp;
using Yarr.Utils;
using Attribute = Yarr.CSharp.Attribute;
using Delegate = Yarr.CSharp.Delegate;
using Enum = Yarr.CSharp.Enum;

namespace Yarr.Clang;

public class TypeRegistry {
  public static TypeRegistry Instance { get; } = new();

  public TypeRegistry() {
    AddCustomType(new Enum {
      Name = "ASurfaceRotation",
      UnderlyingStorage = Primitive.Int32,
    });
  }

  Dictionary<ClangSharp.Type, CSharp.Type> _cache = new();
  Dictionary<ClangSharp.Type, CSharp.Type> _arcoreObjects = new();
  List<Enum> _arcoreEnums = new();
  List<Delegate> _arcoreDelegates = new();
  List<Class> _arcoreStatics = new();
  Dictionary<string, CSharp.Type> _typesByName = new();

  public CSharp.Type? Get(string typename) => _typesByName.GetValueOrDefault(typename);

  /// <summary>
  /// Useful for adding types that are defined outside the ARCore header
  /// </summary>
  /// <param name="type"></param>
  public void AddCustomType(NamedType type) {
    _typesByName.Add(type.Name, type);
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
    var enumParts = enumName.SplitOnCase().ToArray();
    var overallMatchCount = enumParts.Length;

    if (@override?.RemovePrefix != null) {
      overallMatchCount = @override.RemovePrefix.Split('_').CountMatches(enumParts);
    } else {
      overallMatchCount = enumDecl.Enumerators
        .Select(c => c.Name)
        .Select(constantName => constantName.Split('_').CountMatches(enumParts))
        .Prepend(overallMatchCount)
        .Min();
    }

    var @enum = new CSharp.Enum {
      Name = enumName,
      Modifiers = Modifier.Public,
      UnderlyingStorage = (Primitive)ResolveCSharpType(typedefDecl.UnderlyingType.CanonicalType),
      Constants = enumDecl.Enumerators.Select(constant => new EnumConstant {
        Name = string.Join("", constant.Name.Split('_').Skip(overallMatchCount).Select(Utils.Extensions.ToPascalCase)),
        Value = constant.InitVal.ToString(),
        Attributes = constant.IsDeprecated
          ? [new Obsolete {Message = constant.GetDeprecationMessage()}]
          : []
      }).ToArray(),
    };

    if (@override?.IsFlags != null) {
      @enum.Attributes = [.. @enum.Attributes, Attribute.Flags,];
    }

    if (@override?.UnderlyingType != null) {
      @enum.UnderlyingStorage = Primitive.GetByCName(@override.UnderlyingType);
    }

    _typesByName.Add(enumName, @enum);
    _cache.Add(typedefDecl.TypeForDecl, @enum);
    _arcoreEnums.Add(@enum);
  }

  public void RegisterARCoreStaticClass(string name) {
    if (_typesByName.ContainsKey(name)) return;

    var @class = new Class {
      Modifiers = Modifier.Public | Modifier.Static | Modifier.Partial,
      Name = name,
    };

    _arcoreStatics.Add(@class);
    _typesByName.Add(name, @class);
  }

  public void RegisterARCoreObject(TypedefDecl typedefDecl, Overrides.ObjectOverride? @override) {
    var metadata = new ARCoreObjectMetadata {
      Name = typedefDecl.ToString(),
    };

    var brief = typedefDecl.Handle.RawCommentText.ToString();

    if (@override?.Ownership != null) {
      metadata.Ownership = @override!.Ownership;
    } else {
      if (!string.IsNullOrEmpty(brief)) {
        var ownershipIndex = brief.IndexOf("@ref ownership", StringComparison.Ordinal);
        if (ownershipIndex != -1) {
          var startQuote = brief.IndexOf('\"', ownershipIndex + 1);
          if (startQuote != -1) {
            var endQuote = brief.IndexOf('\"', startQuote + 1);
            if (endQuote != -1) {
              metadata.Ownership = brief[(startQuote + 1) .. endQuote]
                .Split(',')
                .Select(s => s.Trim().RemovePrefix("///").Trim()).ToOwnershipFlags();
            }
          }
        } else if (brief.Contains($"{metadata.Name}_create") && brief.Contains($"{metadata.Name}_destroy")) {
          metadata.Ownership = Ownership.ValueType;
          Console.WriteLine(
            $"{typedefDecl} missing ownership tags; inferred {metadata.Ownership} from create/destroy semantics.");
        } else if (brief.Contains("_acquire") && brief.Contains($"{metadata.Name}_release")) {
          metadata.Ownership = Ownership.ReferenceType | Ownership.LongLived;
          Console.WriteLine(
            $"{typedefDecl} missing ownership tags; inferred {metadata.Ownership} from acquire/release semantics.");
        }
      }

      if (metadata.Ownership == 0) {
        metadata.Ownership = Ownership.ValueType;
        Console.WriteLine($"{typedefDecl} missing ownership tags; inferred {metadata.Ownership} by default.");
      }
    }

    if (!string.IsNullOrEmpty(brief)) {
      const string trackableTypePrefix = "- Trackable type: @c #";
      var startIndex = brief.IndexOf(trackableTypePrefix, StringComparison.Ordinal);
      if (startIndex != -1) {
        var endIndex = brief.IndexOf("\r", startIndex + 1, StringComparison.Ordinal);
        if (endIndex == -1) {
          endIndex = brief.IndexOf("\n", startIndex + 1, StringComparison.Ordinal);
        }
        if (endIndex != -1) {
          metadata.ArTrackableType = brief[(startIndex + trackableTypePrefix.Length) .. endIndex];
        }
      }
    }

    if (!string.IsNullOrEmpty(brief)) {
      metadata.IsArFuture = brief.Contains("Release with @c ::ArFuture_release");
    }

    var record = (RecordType)typedefDecl.UnderlyingType.CanonicalType;
    var artype = CreateARCoreObject(metadata, record);
    _cache.Add(record, artype);
    _typesByName.Add(metadata.Name, artype);
  }

  record ARCoreObjectMetadata {
    public string Name;
    public bool IsArFuture;
    public string ArTrackableType = "";
    public Ownership Ownership;
  }

  public IEnumerable<CSharp.Type> RegisteredTypes => _cache.Values;
  public IEnumerable<CSharp.Type> ARCoreObjects => _arcoreObjects.Values;
  public IEnumerable<CSharp.Type> ARCoreEnums => _arcoreEnums;
  public IEnumerable<CSharp.Type> ARCoreDelegates => _arcoreDelegates;
  public IEnumerable<CSharp.Type> ARCoreStatics => _arcoreStatics;

  CSharp.Type GetARCoreObject(RecordType record) {
    if (_arcoreObjects.TryGetValue(record, out var type)) return type;
    throw new NotSupportedException();
  }

  CSharp.Type CreateARCoreObject(ARCoreObjectMetadata metadata, RecordType record) {
    var thisType = new Struct {
      Modifiers = Modifier.Public | Modifier.Readonly | Modifier.Partial,
      Name = metadata.Name,
    };

    _arcoreObjects.Add(record, thisType);

    var implements = new List<CSharp.Type>();
    implements.Add(Interface.Equatable(thisType));
    var objInterface = ARCore.Interfaces.Object(thisType);
    implements.Add(objInterface);

    var members = new List<Member>();
    members.Add(new Field {
      Modifiers = Modifier.Readonly,
      Type = Primitive.IntPtr,
      Name = "_self",
    });

    members.Add(new Constructor {
      Type = thisType,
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
      Type = thisType,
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
      Body = $"obj is {thisType} other && this == other",
      IsExpressionBodied = true,
    });

    members.Add(new ConversionOperator {
      Modifiers = Modifier.Public | Modifier.Static,
      Type = Primitive.Bool,
      IsExpressionBodied = true,
      Parameters = [
        new Parameter {
          Name = "value",
          Type = thisType,
        }
      ],
      Body = "value._self != 0",
      Name = "",
    });

    members.Add(new Field {
      Modifiers = Modifier.Public | Modifier.Static | Modifier.Readonly,
      Type = thisType,
      Name = "Null",
      Value = "new(0)"
    });

    members.Add(new Method {
      Modifiers = Modifier.Public,
      Type = Primitive.Bool,
      Name = "Equals",
      Parameters = [
        new Parameter {
          Type = thisType,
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
          Type = thisType,
          Name = "lhs",
        },
        new Parameter {
          Type = thisType,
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
          Type = thisType,
          Name = "lhs",
        },
        new Parameter {
          Type = thisType,
          Name = "rhs",
        }
      ],
      IsExpressionBodied = true,
      Body = "lhs._self != rhs._self",
    });

    members.Add(new Method {
      Name = $"{objInterface}.InstanceStaticFromIntPtr",
      Type = thisType,
      Parameters = [new Parameter {
          Name = "ptr",
          Type = Primitive.IntPtr
        }
      ],
      IsExpressionBodied = true,
      Body = "new(ptr)"
    });

    if ((metadata.Ownership & Ownership.ValueType) != 0) {
      implements.Add(ARCore.Interfaces.ValueType);
      implements.Add(Interface.Disposable);
    }

    if ((metadata.Ownership & Ownership.ReferenceType) != 0) {
      implements.Add(ARCore.Interfaces.ReferenceType);
      implements.Add(Interface.Disposable);

      if ((metadata.Ownership & Ownership.LongLived) != 0) {
        implements.Add(ARCore.Interfaces.LongLived);
      }

      if ((metadata.Ownership & Ownership.TransientLargeData) != 0) {
        implements.Add(ARCore.Interfaces.TransientLargeData);
      }
    }

    if (metadata.IsArFuture) {
      implements.Add(ARCore.Interfaces.Future);
      members.Add(new Method {
        Name = $"{Interface.Disposable}.Dispose",
        Type = Primitive.Void,
        IsExpressionBodied = true,
        Body = "ArFuture_release(this)",
      });

      members.Add(new ConversionOperator {
        Modifiers = Modifier.Public | Modifier.Static,
        Type = _typesByName["ArFuture"],
        IsExpressionBodied = true,
        Parameters = [new Parameter {
          Name = "future",
          Type = thisType,
        }],
        Body = "ArFuture.FromIntPtr(future._self)",
      });
    }

    if (!string.IsNullOrEmpty(metadata.ArTrackableType)) {
      implements.Add(ARCore.Interfaces.Trackable);
      var arTrackableType = _arcoreEnums.First(e => e.Name == "ArTrackableType");
      var arTrackable = (Struct)_typesByName["ArTrackable"];

      var trackableTypeField = new Field {
        Modifiers = Modifier.Public | Modifier.Static | Modifier.Readonly,
        Name = "TrackableType",
        Type = arTrackableType,
        Value = $"{arTrackableType.Name}.{metadata.ArTrackableType.RemovePrefix("AR_TRACKABLE_").SnakeCaseToPascalCase()}",
      };
      members.Add(trackableTypeField);

      members.Add(new Property {
        Name = $"{ARCore.Interfaces.Trackable.Name}.InstanceStaticTrackableType",
        Type = arTrackableType,
        Getter = new PropertyMethod {
          IsExpressionBodied = true,
          Body = trackableTypeField.Value,
        }
      });

      members.Add(new Method {
        Name = $"{Interface.Disposable}.Dispose",
        Type = Primitive.Void,
        IsExpressionBodied = true,
        Body = "Release()"
      });

      members.Add(new ConversionOperator {
        Modifiers = Modifier.Public | Modifier.Static,
        IsExpressionBodied = true,
        Type = arTrackable,
        Parameters = [
          new Parameter {
            Name = "obj",
            Type = thisType,
          }
        ],
        Body = $"{arTrackable}.FromIntPtr(obj._self)",
      });
    }

    thisType.Renderables = [.. members,];
    thisType.Implements = [.. implements,];

    return thisType;
  }

  CSharp.Type Resolve(ClangSharp.Type clangType) {
    if (clangType is TypedefType typedef) {
      if (typedef.Decl.Next() is EnumDecl) {
        if (_cache.ContainsKey(typedef.UnqualifiedType)) {
          return ResolveCSharpType(typedef.UnqualifiedType);
        }

        throw new NotSupportedException();
      } else if (typedef.AsTagDecl is RecordDecl record) {
        if (record.Spelling.StartsWith("Ar") && record.Spelling.EndsWith("_")) {
          return GetARCoreObject((RecordType) typedef.CanonicalType);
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
          Renderables = [
            .. Enumerable
              .Range(0, (int) arrayType.Size)
              .Select(i => new Field {
                Modifiers = Modifier.Readonly,
                Name = $"_item{i}",
                Type = elementType,
              }),

            new Property {
              Modifiers = Modifier.Public,
              Name = "Count",
              Type = Primitive.Int32,
              Getter = new PropertyMethod {
                Body = arrayType.Size.ToString(),
                IsExpressionBodied = true,
              }
            },

            new BracketOperator {
              Modifiers = Modifier.Public,
              Type = elementType,
              Parameters = [
                new Parameter {
                  Name = "index",
                  Type = Primitive.Int32,
                }
              ],
              IsExpressionBodied = true,
              Body = Enumerable
                .Range(0, (int) arrayType.Size)
                .Select(i => $"{i} => _item{i},".Indent())
                .Append("_ => throw new IndexOutOfRangeException()".Indent())
                .Append("}")
                .Prepend("index switch {")
                .JoinNotNullOrEmpty('\n'),
            },

            new Method {
              Modifiers = Modifier.Public,
              Name = "Dispose",
              Type = Primitive.Void,
              Body = Enumerable
                .Range(0, (int) arrayType.Size)
                .Select(i => $"_item{i}.Release();")
                .JoinNotNullOrEmpty('\n')
            }
          ],
          Implements = [
            Interface.Disposable,
            Interface.ReadOnlyList(elementType)
          ]
        };

        _arcoreObjects.Add(arrayType, s);
        return s;
      } else if (typedef.PointeeType is FunctionProtoType functionPrototype) {
        var @delegate = new Delegate {
          Name = typedef.ToString(),
          Namespace = Constants.InteropNamespace,
          Attributes = [new UnmanagedFunctionPointer()],
          Parameters = typedef.Decl.CursorChildren
            .OfType<ParmVarDecl>()
            .Select((p, i) => new Parameter {
              Type = ResolveCSharpType(p.Type),
              Name = p.Name.SnakeCaseToCamelCase(),
            }).ToArray(),
          ReturnType = ResolveCSharpType(functionPrototype.ReturnType),
          Modifiers = Modifier.Public,
        };

        if (@delegate.Parameters.Any(p => p.Type is Pointer)) {
          @delegate.Modifiers |= Modifier.Unsafe;
        }

        _arcoreDelegates.Add(@delegate);
        return @delegate;
      } else {
        return ResolveCSharpType(typedef.UnqualifiedDesugaredType);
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

  /// <summary>
  /// Adds profile markers and input validation
  /// </summary>
  public void ModifyNativeWrappers(IEnumerable<CSharp.Type> types, Overrides overrides) {
    var visitedMethod = new HashSet<Method>();
    foreach (var compoundType in types.OfType<CompoundType>()) {
      foreach (var method in compoundType.Renderables
                 .OfType<WrappedMethod>()
                 .Where(m => !visitedMethod.Contains(m))) {
        var beginSample = $"Profiler.BeginSample(\"{method.OriginalMethod.Name}\");";
        var endSample = "Profiler.EndSample();";

        List<string> body;
        if (method.IsExpressionBodied) {
          body = method.Type == Primitive.Void || method.IsCtor
            ? [beginSample, $"{method.Body};", endSample]
            : [beginSample, $"var returnValue = {method.Body};", endSample, "return returnValue;"];
        } else {
          body = method.Body!.Split('\n').ToList();
          body.Insert(0, beginSample);
          body.Insert(body.Count - 1, endSample);
        }

        var functionOverride = overrides.GetFunctionOverride(method.OriginalMethod.Name!);
        var paramOverrides = functionOverride?.Parameters.ToDictionary(
          keySelector: p => p.Key.SnakeCaseToCamelCase(),
          elementSelector: p => p.Value) ?? null;

        body.InsertRange(0, method.Parameters
          .Where(p => !p.Modifiers.HasFlag(Modifier.Out))
          .Where(p => p.Type is Struct s && Instance.ARCoreObjects.Contains(s))
          .Where(p => {
            if (paramOverrides != null && paramOverrides.TryGetValue(p.Name, out var @override)) {
              return !@override.HasFlag(Overrides.ParamKind.Nullable);
            }

            return true;
          })
          .Select(p => $"if ({p.Name}.IsNull) throw new ArgumentNullException(\"{p.Name}\");"));

        // Validate 'this' is not null
        if (!method.Modifiers.HasFlag(Modifier.Static) &&     // Static methods have no 'this'
            !method.IsCtor &&                                 // Don't validate 'this' in constructor
            !method.OriginalMethod.Name!.EndsWith("_release") // Okay to call _release on null
            ) {
          body.Insert(0, $"if (IsNull) throw new NullReferenceException(\"This {compoundType.Name} does not refer to an instance of an object. Check for null with IsNull.\");");
        }

        method.IsExpressionBodied = false;
        method.Body = string.Join('\n', body);
        visitedMethod.Add(method);
      }
    }
  }

  public void AddSubTypeMethodsAndConversions(string baseTypename, Interface @interface) {
    var paramName = baseTypename.RemovePrefix("Ar").ToCamelCase();
    var baseType = (Struct) Get(baseTypename)!;
    foreach (var subType in ARCoreObjects
               .OfType<Struct>()
               .Where(s => s.Implements.Contains(@interface))) {
      baseType.Renderables.Add(new ConversionOperator {
        Modifiers = Modifier.Public | Modifier.Static,
        IsExplicit = true,
        Type = subType,
        Parameters = [
          new Parameter {
            Name = paramName,
            Type = baseType,
          }
        ],
        IsExpressionBodied = true,
        Body = $"{subType}.FromIntPtr({paramName}._self)",
      });

      foreach (var method in baseType.Renderables.OfType<Method>()) {
        if (method is Constructor) continue;
        if ((method.Modifiers & Modifier.Public) == 0) continue;
        var shouldAddMethod = true;
        foreach (var existingMethod in subType.Renderables.OfType<Method>()) {
          if (existingMethod.Name == method.Name) {
            shouldAddMethod = false;
            if (existingMethod.Attributes.OfType<Obsolete>().Any()) {
              shouldAddMethod = true;
              subType.Renderables.Remove(existingMethod);
              break;
            }
          }
        }

        if (shouldAddMethod) {
          subType.Renderables.Add(method);
        }
      }
    }
  }
}
