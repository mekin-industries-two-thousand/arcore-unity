using System.Runtime.InteropServices;
using ClangSharp;
using ClangSharp.Interop;
using Yarr.Clang;
using Yarr.CSharp;
using Yarr.Utils;
using Delegate = Yarr.CSharp.Delegate;
using Enum = Yarr.CSharp.Enum;
using File = System.IO.File;

namespace Yarr;

public class SuggestedFunctionOverrides {
  public struct Param {
    public string Name;
    public string Override;
  }

  public List<Param> Parameters = new();
}

static class Program {
  const string _arcoreIncludePath = "arcore/libraries/include/arcore_c_api.h";
  const string _yaml = "overrides.yml";
  const string _packagePath = "unity/yarr/Packages/com.mekin.arcore";

  static readonly string _license = """
                                    // Copyright 2026 Tim Mowrer and contributors
                                    //
                                    // Licensed under the Apache License, Version 2.0 (the "License");
                                    // you may not use this file except in compliance with the License.
                                    // You may obtain a copy of the License at
                                    //
                                    //     http://www.apache.org/licenses/LICENSE-2.0
                                    //
                                    // Unless required by applicable law or agreed to in writing, software
                                    // distributed under the License is distributed on an "AS IS" BASIS,
                                    // WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
                                    // See the License for the specific language governing permissions and
                                    // limitations under the License.
                                    """;

  static void Main() {

    var overrides = Overrides.ReadEntireFile(_yaml);

    var translationUnit = Parser
      .Path(_arcoreIncludePath)
      .Define("__GNUC__=4")
      .LanguageStandard("c23")
      .Parse();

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
        TypeRegistry.Instance.RegisterARCoreStaticClass(typename);
      }

      if (!functions.ContainsKey(typename)) {
        functions.Add(typename, new());
      }

      functions[typename].Add(func);
    }


    var suggestions = new Dictionary<string, SuggestedFunctionOverrides>();

    var typeRegistry = TypeRegistry.Instance;
    var pinvokeMethods = new List<Method>();
    var shimMethods = new List<Method>();
    var emulatorMethods = new List<Method>();
    var dllimport = new DllImport("arcore_sdk_c");
    foreach (var (typename, functionDecls) in functions) {
      var artype = TypeRegistry.Instance.Get(typename) as CompoundType;
      foreach (var functionDecl in functionDecls) {
        var functionOverride = overrides.GetFunctionOverride(functionDecl.ToString());
        var functionName = functionDecl.ToString();
        var pinvokeMethod = new Method {
          Attributes = [dllimport],
          Modifiers = Modifier.Public | Modifier.Static | Modifier.Extern,
          Name = functionName,
          Body = null,
          Type = typeRegistry.ResolveCSharpType(functionDecl.ReturnType),
          Parameters = functionDecl.Parameters.Select(p => {
            var paramName = p.Name.SnakeCaseToCamelCase();

            Modifier modifiers = 0;
            var type = typeRegistry.ResolveCSharpType(p.Type);
            if (type is Pointer pointer) {
              var paramOverride = functionOverride?.GetArgumentOverride(p.Name);
              if (paramOverride?.HasFlag(Overrides.ParamKind.Array) == true) {
                // Okay; leave it as it is
              } else if (pointer.Pointee is Struct pointee && pointee.Name.StartsWith("Ar")) {
                modifiers |= Modifier.Out;
                type = pointee;
              } else if (pointer.Pointee != Primitive.Void && pointer.Pointee != Primitive.Int8) {
                if (paramOverride.HasValue) {
                  if (paramOverride.Value.HasFlag(Overrides.ParamKind.Out)) {
                    modifiers |= Modifier.Out;
                    type = pointer.Pointee;
                  }

                  if (paramOverride.Value.HasFlag(Overrides.ParamKind.In)) {
                    modifiers |= Modifier.In;
                    type = pointer.Pointee;
                  }

                  if (paramOverride.Value.HasFlag(Overrides.ParamKind.Uuid)) {
                    type = Struct.Guid;
                  }
                } else {
                  if (!suggestions.TryGetValue(functionName, out var suggestion)) {
                    suggestions.Add(functionName, new());
                  }

                  suggestions[functionName].Parameters.Add(new() {
                    Name = p.Name,
                    Override = p.Type.PointeeType.IsLocalConstQualified ? "in" : "out",
                  });
                }
              }
            }

            string comment = null;

            if (functionOverride?.GetArgumentOverride(p.Name)?.HasFlag(Overrides.ParamKind.Custom) == true) {
              var typeOverride = TypeRegistry.Instance.Get(functionOverride.ParameterTypenames[p.Name]);
              if (typeOverride is Enum @enum) {
                if (type is Primitive originalParamType) {
                  comment = $"changed from {originalParamType}";
                  if (@enum.UnderlyingStorage != originalParamType) {
                    throw new InvalidOperationException(
                      $"Passing an enum with incompatible underlying storage. {originalParamType} replaced with {@enum}");
                  }
                }

                type = typeOverride;
              }
            }

            if (functionOverride?.GetArgumentOverride(p.Name)?.HasFlag(Overrides.ParamKind.Out) == true) {
              modifiers |= Modifier.Out;
            }

            return new Parameter {
              Modifiers = modifiers,
              Comment = comment,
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
        if (functionOverride is not {Ignore: true}) {
          if (artype is Struct @struct) {
            ARCore.AddMethodsFromPInvoke(@struct, pinvokeMethod, functionOverride);
          } else if (artype is Class @class) {
            ARCore.AddStaticMethodsFromPInvoke(@class, pinvokeMethod, functionOverride);
          }
        }

        emulatorMethods.Add(ARCore.CreateEmulatorMethod(pinvokeMethod));
        shimMethods.Add(ARCore.CreateShimMethod(pinvokeMethod));
      }
    }

    var baseTrackable = (Struct)TypeRegistry.Instance.Get("ArTrackable")!;
    foreach (var derivedTrackable in TypeRegistry.Instance.ARCoreObjects
               .OfType<Struct>()
               .Where(s => s.Implements.Contains(ARCore.Interfaces.Trackable))) {
      foreach (var method in baseTrackable.Renderables.OfType<Method>()) {
        if (method is Constructor) continue;
        if ((method.Modifiers & Modifier.Public) == 0) continue;
        if (derivedTrackable.Renderables.OfType<Method>().All(m => m.Name != method.Name)) {
          derivedTrackable.Renderables.Add(method);
        }
      }
    }

    // Add conversion operators for "polymorphic" types liike ArTrackable and ArFutures
    TypeRegistry.Instance.AddSubTypeMethodsAndConversions("ArTrackable", ARCore.Interfaces.Trackable);
    TypeRegistry.Instance.AddSubTypeMethodsAndConversions("ArFuture", ARCore.Interfaces.Future);
    TypeRegistry.Instance.ModifyNativeWrappers(TypeRegistry.Instance.ARCoreObjects, overrides);
    TypeRegistry.Instance.ModifyNativeWrappers(TypeRegistry.Instance.ARCoreStatics, overrides);

    Console.WriteLine($"Generated {TypeRegistry.Instance.ARCoreObjects.Count()} ARCore objects");

    Version? sdkVersion = null;
    string versionTag = null;
    {
      var result = Cli.ExeCommand("git", arguments: "describe --tags", Path.GetDirectoryName(_arcoreIncludePath));
      if (result.ExitCode != 0)
        throw new InvalidOperationException(result.StdErr);

      versionTag = result.StdOut.Trim();
      var tags = result.StdOut.Split('\n').Select(l => l.Trim());
      var firstTag = tags.FirstOrDefault();
      if (firstTag != null) {
        if (!Version.TryParse(firstTag, out sdkVersion)) {
          throw new InvalidOperationException(firstTag);
        }
      }
    }

    if (sdkVersion == null)
      throw new InvalidOperationException("Could not determine ARCore SDK version");

    var generatedFromARCoreHeader = $"""
                                     // <auto-generated>
                                     // This file was generated by a tool from the arcore_c_api.h header at
                                     // https://github.com/google-ar/arcore-android-sdk/blob/v{versionTag}/libraries/include/arcore_c_api.h
                                     //
                                     // arcore_c_api.h is Copyright 2017 Google LLC and is licensed under the Apache License, Version 2.0 
                                     // (https://www.apache.org/licenses/LICENSE-2.0).
                                     // See https://developers.google.com/ar/reference/c for detailed documentation for the ARCore C API.
                                     // </auto-generated>
                                     """;


    var versionField = new Field {
      Modifiers = Modifier.Public | Modifier.Static | Modifier.Readonly,
      Comment = "Determined from https://github.com/google-ar/arcore-android-sdk/tags",
      Type = Class.Version,
      Name = "SdkVersion",
      Value = $"new({sdkVersion.Major}, {sdkVersion.Minor}, {sdkVersion.Build})",
    };

    var pinvokes = new Class {
      Modifiers = Modifier.Public | Modifier.Static | Modifier.Partial,
      Name = "PInvoke",
      Renderables = [versionField, .. pinvokeMethods,],
      Namespace = Constants.InteropNamespace,
      SeparateMembers = true,
    };

    var apiInterface = new Interface {
      Modifiers = Modifier.Public | Modifier.Partial,
      Name = "IApi",
      Renderables = [
        .. pinvokeMethods.Where(m => m.Modifiers.HasFlag(Modifier.Static)).Select(m => new Method {
          Modifiers = m.Modifiers & ~Modifier.Static & ~Modifier.Public & ~Modifier.Extern,
          Name = m.Name,
          Type = m.Type,
          Parameters = m.Parameters,
        })
      ]
    };

    var nativeApi = new Class {
      Modifiers = Modifier.Public | Modifier.Partial,
      Name = "Native",
      Implements = [apiInterface],
      Renderables = [
        .. pinvokeMethods.Select(m => new Method {
          Modifiers = m.Modifiers & ~Modifier.Extern & ~Modifier.Static,
          Attributes = [
            .. m.Attributes.Where(a => a is not DllImport),
          ],
          Type = m.Type,
          Name = m.Name,
          Parameters = m.Parameters,
          IsExpressionBodied = true,
          Body = $"{pinvokes}.{m.Name}({string.Join(", ", m.Parameters.Select(p => p.ToString(includeType: false)))})",
        })
      ]
    };

    var emulator = new Class {
      Modifiers = Modifier.Public | Modifier.Partial,
      Name = "Emulator",
      Implements = [apiInterface],
      Namespace = "Mekin.ArCore",
      SeparateMembers = true,
      Renderables = [..emulatorMethods],
    };

    var api = new Class {
      Namespace = "Mekin.ArCore.Interop",
      Modifiers = Modifier.Public | Modifier.Static | Modifier.Partial,
      Name = "Api",
      Renderables = [
        new Field {
          Modifiers = Modifier.Static | Modifier.Public,
          Type = apiInterface,
          Name = "Instance",
          Value = $"CreateDefaultInstance()",
        },
        .. shimMethods,
      ],
    };

    var worldEmulator = Emulator.GenerateWorldEmulator(emulator);

    var mockDelegates = emulatorMethods.Select(m => new Delegate {
      Name = m.Name,
      Modifiers = m.Modifiers & ~Modifier.Virtual,
      Attributes = m.Attributes,
      ReturnType = m.Type,
      Parameters = m.Parameters,
    }).ToArray();

    var mockImplementation = new Class {
      Modifiers = Modifier.Public | Modifier.Partial,
      Name = "MockImplementation",
      Renderables = [
        .. mockDelegates.Select(d => new Field {
          Name = d.Name,
          Modifiers = d.Modifiers,
          Attributes = d.Attributes,
          TypePrefix = "Delegate.",
          Type = d,
          Value =
            $"({string.Join(", ", d.Parameters.Select(p => string.Join(' ', [.. p.Modifiers.ToKeywords(), p.Type, p.Name])))}) => throw new NotImplementedException()",
        })
      ]
    };

    var mockEmulator = new Class {
      Modifiers = emulator.Modifiers,
      Name = "MockEmulator",
      Implements = [emulator],
      Namespace = emulator.Namespace,
      SeparateMembers = false,
      Renderables = [
        new Field {
          Modifiers = Modifier.Public,
          Name = "Implementation",
          Type = mockImplementation,
          Value = "new()",
        },

        new Class {
          Modifiers = Modifier.Public | Modifier.Static | Modifier.Partial,
          Name = "Delegate",
          Renderables = [.. mockDelegates],
        },

        mockImplementation,

        .. emulatorMethods.Select(m => new Method {
          Modifiers = (m.Modifiers & ~Modifier.Virtual | Modifier.Override),
          Attributes = m.Attributes,
          Name = m.Name,
          Type = m.Type,
          Parameters = m.Parameters,
          IsExpressionBodied = true,
          Body = $"Implementation.{m.Name}({string.Join(", ", m.Parameters.Select(p => string.Join(' ', [..p.Modifiers.ToKeywords(), p.Name])))})",
        })
      ],
    };

    var notImplementedEmulator = new Class {
      Modifiers = emulator.Modifiers,
      Name = "NotImplementedEmulator",
      Implements = [emulator],
      Namespace = emulator.Namespace,
      SeparateMembers = false,
      Renderables = [
        new Comment {
          SlashCount = 3,
          Content = """
                    <summary>
                    An implementation of an <see cref="Emulator"/> that always throws <see cref="NotImplementedException"/>.
                    </summary>
                    <remarks>
                    Since the base class has a default implementation (usually a no-op), this useful if you want derive
                    an <see cref="Emulator"/> implementation where no methods are silently ignored.
                    </remarks>
                    """
        },
        .. emulatorMethods.Select(m => new Method {
        Modifiers = (m.Modifiers & ~Modifier.Virtual | Modifier.Override),
        Attributes = m.Attributes,
        Name = m.Name,
        Type = m.Type,
        Parameters = m.Parameters,
        IsExpressionBodied = true,
        Body = "throw new NotImplementedException()"
      })],
    };

    WriteFile(new CSharp.File {
      Comments = [
        generatedFromARCoreHeader,
        _license
      ],
      Namespace = "Mekin.ArCore.Interop",
      AdditionalNamespaces = [pinvokes.Namespace, "UnityEngine.Profiling"],
      StaticUsings = [api.FullyQualifiedName],
      Renderables = [
        .. TypeRegistry.Instance.ARCoreEnums,
        .. TypeRegistry.Instance.ARCoreObjects,
        .. TypeRegistry.Instance.ARCoreStatics,
      ],
    }, Path.Combine(_packagePath, "Runtime", "Interop", "Types.gen.cs"));

    WriteFile(new CSharp.File {
      Comments = [
        generatedFromARCoreHeader,
        _license,
      ],
      Namespace = pinvokes.Namespace,
      Renderables = [
        .. TypeRegistry.Instance.ARCoreDelegates,
        apiInterface,
        pinvokes,
        nativeApi,
        api,
      ],
    }, Path.Combine(_packagePath, "Runtime", "Interop", "Bindings.gen.cs"));

    WriteFile(new CSharp.File {
      Comments = [
        generatedFromARCoreHeader,
        _license],
      Namespace = emulator.Namespace,
      Renderables = [emulator],
    }, Path.Combine(_packagePath, "Runtime", "Emulator", "Emulator.gen.cs"));

    WriteFile(new CSharp.File {
      Comments = [
        generatedFromARCoreHeader,
        _license
      ],
      Namespace = notImplementedEmulator.Namespace,
      Renderables = [notImplementedEmulator],
    }, Path.Combine(_packagePath, "Runtime", "Emulator", "NotImplementedEmulator.gen.cs"));

    WriteFile(new CSharp.File {
      Comments = [
        generatedFromARCoreHeader,
        _license
      ],
      Namespace = mockEmulator.Namespace,
      Renderables = [mockEmulator],
    }, Path.Combine(_packagePath, "Runtime", "Emulator", "MockEmulator.gen.cs"));

    WriteFile(new CSharp.File {
      Comments = [
        generatedFromARCoreHeader,
        _license
      ],
      AdditionalNamespaces = ["Mekin.ArCore.Interop"],
      Namespace = worldEmulator.Namespace,
      Renderables = [worldEmulator,],
    }, Path.Combine(_packagePath, "Runtime", "Experimental", "WorldEmulator.gen.cs"));

    foreach (var (functionName, suggestion) in suggestions) {
      Console.WriteLine($"  {functionName}:");
      foreach (var param in suggestion.Parameters) {
        Console.WriteLine($"    {param.Name}: {param.Override}");
      }
    }

    if (suggestions.Count > 0) {
      throw new InvalidDataException($"Missing override specifier for {suggestions.Count} parameters.");
    }
  }

  static void WriteFile(CSharp.File file, string path) {
    File.WriteAllLines(path, file.GetLines());
    Console.WriteLine($"Wrote {path}");
  }
}
