using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using ClangSharp;
using ClangSharp.Interop;
using Microsoft.VisualBasic;
using Yarr.Clang;
using Yarr.CSharp;
using Yarr.Utils;
using Enum = Yarr.CSharp.Enum;
using File = System.IO.File;
using Type = Yarr.CSharp.Type;

namespace Yarr;

static class Program {
  const string _arcoreIncludePath = "arcore/libraries/include/arcore_c_api.h";
  const string _yaml = "overrides.yml";
  const string _packagePath = "unity/yarr/Packages/com.mekin.arcore";

  static void Main() {

    var overrides = Overrides.ReadEntireFile(_yaml);

    var translationUnit = Parse
      .Path(_arcoreIncludePath)
      .LanguageStandard("c23")
      .Execute();

    foreach (var typedefDecl in translationUnit
               .CursorChildren
               .OfType<TypedefDecl>()) {
      if (typedefDecl.Next() is EnumDecl enumDecl) {
        var enumOverride = overrides.GetEnumOverride(typedefDecl.Name);
        TypeRegistry.Instance.RegisterARCoreEnum(typedefDecl, enumDecl, enumOverride);
      }
    }

    var opaqueTypes = new Dictionary<string, TypedefDecl>();
    foreach (var typedef in translationUnit
               .CursorChildren
               .OfType<TypedefDecl>()
               .Where(typedef => typedef.UnderlyingType.CanonicalType is RecordType &&
                                 typedef.UnderlyingType.Handle.Declaration.NumFields == 0))
    {
      opaqueTypes.Add(typedef.ToString(), typedef);
      TypeRegistry.Instance.RegisterARCoreObject(typedef, overrides.GetObjectOverride(typedef.ToString()));
    }

    var functions = new Dictionary<string, List<FunctionDecl>>();
    foreach (var func in translationUnit
               .CursorChildren
               .OfType<FunctionDecl>()
               .Where(cursor => cursor.Spelling.StartsWith("Ar"))) {
      var typename = func.Spelling.Before('_');
      if (!opaqueTypes.Keys.Contains(typename)) {
        Console.WriteLine($"Warning: {func} implies it operates on '{typename}' but this is not a known type.");
      }

      if (!functions.ContainsKey(typename)) {
        functions.Add(typename, new());
      }

      functions[typename].Add(func);
    }

    var typeRegistry = TypeRegistry.Instance;
    var pinvokeMethods = new List<Method>();
    var dllimport = new DllImport("arcore_c_api");
    foreach (var (typename, functionDecls) in functions) {
      var artype = TypeRegistry.Instance.Get(typename) as Struct;
      foreach (var functionDecl in functionDecls) {
        var functionOverride = overrides.GetFunctionOverride(functionDecl.ToString());
        var pinvokeMethod = new Method {
          Attributes = [dllimport],
          Modifiers = Modifier.Public | Modifier.Static | Modifier.Extern,
          Name = functionDecl.ToString(),
          Body = null,
          Type = typeRegistry.ResolveCSharpType(functionDecl.ReturnType),
          Parameters = functionDecl.Parameters.Select(p => {
            var paramName = p.Name.SnakeCaseToCamelCase();

            Modifier modifiers = 0;
            var type = typeRegistry.ResolveCSharpType(p.Type);
            if (type is Pointer pointer) {
              if (functionOverride?.GetArgumentOverride(p.Name) == Overrides.ParamKind.Array) {
                // Okay; leave it as it is
              } else if (pointer.Pointee is Struct pointee && pointee.Name.StartsWith("Ar")) {
                modifiers |= Modifier.Out;
                type = pointee;
              } else if (pointer.Pointee is Struct s2 && s2.Name.StartsWith("Ar")) {
                type = pointer.Pointee;
              } else if (pointer.Pointee != Primitive.Void && pointer.Pointee != Primitive.Int8) {
                if (p.Type.PointeeType.IsLocalConstQualified) {
                  modifiers |= Modifier.In;
                } else {
                  modifiers |= Modifier.Out;
                }

                if (functionOverride?.GetArgumentOverride(p.Name) == Overrides.ParamKind.Uuid) {
                  type = Struct.Guid;
                } else {
                  type = pointer.Pointee;
                }
              }
            }

            if ((modifiers & Modifier.Out) != 0) {
              Console.WriteLine($"WARNING: {functionDecl} {paramName} changed from pointer to 'out'");
            }

            if (functionOverride?.GetArgumentOverride(p.Name) == Overrides.ParamKind.Out) {
              modifiers |= Modifier.Out;
            }

            return new Parameter {
              Modifiers = modifiers,
              Name = paramName,
              Type = type,
            };
          }).ToArray(),
        };

        if (pinvokeMethod.Parameters.Select(p => p.Type).OfType<Pointer>().Any()) {
          pinvokeMethod.Modifiers |= Modifier.Unsafe;
        }

        if (functionDecl.IsDeprecated) {
          var obsolete = new Obsolete();

          var deprecatedAttribute = functionDecl.Attrs
            .FirstOrDefault(attr => attr.Kind == CX_AttrKind.CX_AttrKind_Deprecated);

          if (deprecatedAttribute != null) {
            obsolete.Message = deprecatedAttribute.GetDeprecationMessage();
          }

          pinvokeMethod.Attributes = [obsolete, dllimport];
        }

        pinvokeMethods.Add(pinvokeMethod);

        // Now process 'object' it goes with
        if (artype != null) {
          ARCore.CreateMethodFromPInvoke(artype, pinvokeMethod, functionOverride);
        }
      }
    }

    var pinvokes = new Class {
      Modifiers = Modifier.Public | Modifier.Static,
      Name = "CApi",
      Members = pinvokeMethods.Cast<Member>().ToList(),
      Namespace = "Mekin.ArCore.Interop",
      SeparateMembers = true,
    };

    var file = new CSharp.File {
      Namespace = "Mekin.ArCore",
      StaticUsings = [pinvokes.FullQualifiedName],
      Types = TypeRegistry.Instance.ARCoreEnums
        .Concat(TypeRegistry.Instance.ARCoreObjects)
        .ToArray(),
    };

    File.WriteAllLines(Path.Combine(_packagePath, "Runtime", "Api.gen.cs"), file.GetLines());

    file = new CSharp.File {
      Namespace = pinvokes.Namespace,
      Types = [pinvokes],
    };

    File.WriteAllLines(Path.Combine(_packagePath, "Runtime", "Interop", "Bindings.gen.cs"), file.GetLines());
  }
}
