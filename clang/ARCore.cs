using System.Text;
using Yarr.CSharp;
using Yarr.Utils;
using Type = Yarr.CSharp.Type;

namespace Yarr.Clang;

public static class ARCore {
  public const string Namespace = Constants.RootNamespace;

  public static class Interfaces {
    public static Interface Object(Type typeparam) => new() {
      Name = "IObject",
      Namespace = Namespace,
      TypeParameters = [typeparam],
      Implements = [Interface.Disposable],
    };

    public static readonly Interface ValueType = new() {
      Name = "IValueType",
      Implements = [Interface.Disposable],
      Namespace = Namespace,
    };

    public static readonly Interface ReferenceType = new() {
      Name = "IReferenceType",
      Implements = [Interface.Disposable],
      Namespace = Namespace,
    };

    public static readonly Interface LongLived = new() {
      Name = "ILongLived",
      Implements = [ReferenceType],
      Namespace = Namespace,
    };

    public static readonly Interface TransientLargeData = new() {
      Name = "ITransientLargeData",
      Implements = [ReferenceType],
      Namespace = Namespace,
    };

    public static readonly Interface Trackable = new() {
      Name = "ITrackable",
      Implements = [ReferenceType],
      Namespace = Namespace,
    };

    public static readonly Interface Future = new() {
      Name = "IFuture",
      Implements = [LongLived],
      Namespace = Namespace,
    };
  }

  public static void AddStaticMethodsFromPInvoke(Class @class, Method pinvoke, Overrides.FunctionOverride? @override) {
    IEnumerable<string> Arguments(IEnumerable<Parameter> parameters) {
      foreach (var @param in @parameters) {
        yield return
          @param.Modifiers.ToKeywords()
            .Append(@param.Name)
            .JoinNotNullOrEmpty(' ');
      }
    }

    IEnumerable<Parameter> Parameters(IEnumerable<Parameter> parameters) {
      foreach (var @param in @parameters) {
        yield return @param;
      }
    }

    var method = new WrappedMethod {
      OriginalMethod = pinvoke,
      Modifiers = Modifier.Public | Modifier.Static,
      Name = string.Join("", pinvoke.Name.Split('_').Skip(1)).Capitalize(),
      Type = pinvoke.Type,
      Parameters = [.. Parameters(pinvoke.Parameters)],
      IsExpressionBodied = true,
      Body = $"{pinvoke.Name}({string.Join(", ", Arguments(pinvoke.Parameters))})"
    };

    if (method.Parameters.Any(p => p.Type is Pointer)) {
      method.Modifiers |= Modifier.Unsafe;
    }

    @class.Renderables.Add(method);
  }

  public static void AddMethodsFromPInvoke(Struct s, Method pinvoke, Overrides.FunctionOverride? @override) {
    var method = new WrappedMethod {
      Modifiers = Modifier.Public,
      OriginalMethod = pinvoke,
      Name = string.Join("", pinvoke.Name.Split('_').Skip(1)).Capitalize(),
      Type = pinvoke.Type,
    };

    if (s.Implements.Contains(Interfaces.ValueType) && method.Name == "Destroy") {
      // Also add the interface method
      s.Renderables.Add(new Method {
        Name = $"{Interfaces.ValueType.Name}.{method.Name}",
        Type = method.Type,
        IsExpressionBodied = true,
        Body = "Dispose()",
      });

      method.Name = "Dispose";
    }

    if (s.Implements.Contains(Interfaces.ReferenceType) && method.Name == "Release") {
      // Also add the interface method
      s.Renderables.Add(new Method {
        Name = $"{Interface.Disposable}.Dispose",
        Type = method.Type,
        IsExpressionBodied = true,
        Body = "Release()",
      });
    }

    // Can we turn an out parameter into a return type?
    Parameter? returnedOutParameter = null;

    IEnumerable<Parameter> GetParameters() {
      foreach (var parameter in pinvoke.Parameters) {
        var mayConvertToThis = @override?.Parameters
          .FirstOrDefault(kvp => kvp.Key.SnakeCaseToCamelCase() == parameter.Name).Value.HasFlag(Overrides.ParamKind.NotSelf) != true;

        if (parameter.Type == s && mayConvertToThis) continue;
        if (parameter == returnedOutParameter) continue;
        yield return parameter;
      }
    }

    if (pinvoke.Type == Primitive.Void) {
      var convertToReturnCount = 0;
      foreach (var param in pinvoke.Parameters) {
        if (param.Modifiers.HasFlag(Modifier.Out)) {
          var mayConvertToReturn = @override?.Parameters
                                     .FirstOrDefault(kvp => kvp.Key.SnakeCaseToCamelCase() == param.Name).Value
                                     .HasFlag(Overrides.ParamKind.NotSelf) != true;

          if (mayConvertToReturn) {
            returnedOutParameter = param;
            convertToReturnCount++;
          }
        }
      }

      if (convertToReturnCount > 1) {
        returnedOutParameter = null;
      }

      if (returnedOutParameter != null && returnedOutParameter.Type == s && method.Name == "Create" && GetParameters().Any()) {
        method.IsCtor = true;
        method.Name = s.Name;
      }
    }

    method.Parameters = GetParameters().ToArray();

    var thisCount = 0;
    IEnumerable<string> GetInvocationArguments() {
      foreach (var parameter in pinvoke.Parameters) {
        var name = parameter.Name;

        var paramOverride = @override?.Parameters
          .FirstOrDefault(kvp => kvp.Key.SnakeCaseToCamelCase() == parameter.Name).Value;
        var mayConvertToThis = paramOverride != Overrides.ParamKind.NotSelf;

        if (parameter == returnedOutParameter && !method.IsCtor) {
          yield return $"out var {name}";
        } else {
          if (parameter.Type == s && mayConvertToThis) {
            thisCount++;
            name = "this";
          }

          yield return string.Join(' ', parameter.Modifiers.ToKeywords().Append(name));
        }
      }
    }

    if (returnedOutParameter != null) {
      if (method.IsCtor) {
        method.IsExpressionBodied = true;
        method.Body = $"{pinvoke.Name}({string.Join(", ", GetInvocationArguments())})";
      } else {
        method.Type = returnedOutParameter.Type;
        var returnExpression = returnedOutParameter.Name;

        var paramOverride = @override?.Parameters
          .FirstOrDefault(kvp => kvp.Key.SnakeCaseToCamelCase() == returnedOutParameter.Name);

        if (paramOverride?.Value.HasFlag(Overrides.ParamKind.Bool) == true) {
          if (returnedOutParameter.Type != Primitive.Int32) {
            throw new InvalidOperationException($"Expected {returnedOutParameter} to be an int");
          }
          method.Type = Primitive.Bool;
          returnExpression = $"{returnedOutParameter.Name} != 0";
        }

        method.Body = $"""
                      {pinvoke.Name}({string.Join(", ", GetInvocationArguments())});
                      return {returnExpression};
                      """;
      }
    } else {
      method.Body = $"{pinvoke.Name}({string.Join(", ", GetInvocationArguments())})";
      method.IsExpressionBodied = true;
    }

    if (method.Type != Primitive.Void && method.Parameters.Length == 0 && !method.IsCtor && method.Name.StartsWith("Get")) {
      // Convert method to a property
      s.Renderables.Add(new Property {
        Modifiers = method.Modifiers,
        Name = method.Name.RemovePrefix("Get"),
        Type = method.Type,
        Getter = new() {
          IsExpressionBodied = method.IsExpressionBodied,
          Body = method.Body,
        }
      });
    } else {
      if (thisCount == 0) {
        method.Modifiers |= Modifier.Static;
      }

      if (method.Parameters.Select(p => p.Type).OfType<Pointer>().Any() || method.Type is Pointer) {
        method.Modifiers |= Modifier.Unsafe;
      }

      // Copy obsolete attribute from pinvoke
      var obsolete = pinvoke.Attributes.OfType<Obsolete>().FirstOrDefault();
      if (obsolete != null) {
        method.Attributes = [obsolete];
      }

      s.Renderables.Add(method);
    }
  }

  public static Method CreateEmulatorMethod(Method pinvokeMethod) {
    var body = new StringBuilder();
    foreach (var param in pinvokeMethod.Parameters) {
      if (param.Modifiers.HasFlag(Modifier.Out)) {
        body.AppendLine($"{param.Name} = default;");
      }
    }

    if (pinvokeMethod.Type != Primitive.Void) {
      body.AppendLine("return default;");
    }

    var emulatorMethod = new Method {
      Modifiers = Modifier.Public | Modifier.Virtual,
      Attributes = [.. pinvokeMethod.Attributes.Where(a => a is not DllImport),],
      Name = pinvokeMethod.Name,
      Type = pinvokeMethod.Type,
      Parameters = pinvokeMethod.Parameters,
      Body = body.ToString(),
    };

    if ((pinvokeMethod.Modifiers & Modifier.Unsafe) != 0) {
      emulatorMethod.Modifiers |= Modifier.Unsafe;
    }

    return emulatorMethod;
  }

  public static Method CreateShimMethod(Method pinvokeMethod) {
    var arguments = pinvokeMethod.Parameters
      .Select(p => p.Modifiers.HasFlag(Modifier.Out) ? $"out {p.Name}" : p.Name);

    return new Method {
      Modifiers = pinvokeMethod.Modifiers & ~Modifier.Extern,
      Attributes = [.. pinvokeMethod.Attributes.Where(a => a is not DllImport),],
      Name = pinvokeMethod.Name,
      Type = pinvokeMethod.Type,
      Parameters = pinvokeMethod.Parameters,
      IsExpressionBodied = true,
      Body = $"Instance.{pinvokeMethod.Name}({string.Join(", ", arguments)})",
    };
  }
}
