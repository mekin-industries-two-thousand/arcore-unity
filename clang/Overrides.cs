using YamlDotNet.Serialization;

namespace Yarr.Clang;

public class Overrides {
  Dictionary<string, object> _root;
  Dictionary<string, FunctionOverride> _functions = new();
  Dictionary<string, EnumOverride> _enums = new();
  Dictionary<string, ObjectOverride> _objects = new();

  public enum ParamKind {
    Array = 1,
    Bool,
    Uuid,
    NotSelf,
    Out,
    Other,
  }

  public class FunctionOverride {
    public Dictionary<string, ParamKind> Parameters = new();
    public Dictionary<string, string> ParameterTypenames = new();
    public ParamKind? GetArgumentOverride(string name) => Parameters.GetValueOrDefault(name);
  }

  public class EnumOverride {
    public string? RemovePrefix;
    public string? AddPrefix;
  }

  public class ObjectOverride {
    public Ownership Ownership = 0;
  }

  public FunctionOverride? GetFunctionOverride(string name) => _functions.GetValueOrDefault(name);
  public EnumOverride? GetEnumOverride(string name) => _enums.GetValueOrDefault(name);
  public ObjectOverride? GetObjectOverride(string name) => _objects.GetValueOrDefault(name);

  Overrides(Dictionary<string, object> root) {
    _root = root;

    if (_root.TryGetValue("Functions", out var functions)) {
      foreach (var (function, args) in (Dictionary<object, object>) functions) {
        var @override = new FunctionOverride();
        foreach (var kvp in (Dictionary<object, object>) args) {
          var paramName = (string) kvp.Key;
          var kind = kvp.Value switch {
            "array" => ParamKind.Array,
            "bool" => ParamKind.Bool,
            "uuid" => ParamKind.Uuid,
            "not-self" => ParamKind.NotSelf,
            "out" => ParamKind.Out,
            _ => ParamKind.Other,
          };

          @override.Parameters.Add(paramName, kind);
          if (kind == ParamKind.Other) {
            @override.ParameterTypenames.Add(paramName, (string) kvp.Value);
          }
        }

        _functions.Add((string) function, @override);
      }

      if (_root.TryGetValue("Enums", out var enums)) {
        foreach (var (@enum, dict) in (Dictionary<object, object>) enums) {
          var @override = new EnumOverride();
          foreach (var kvp in (Dictionary<object, object>) dict) {
            switch (kvp.Key) {
              case "removePrefix": @override.RemovePrefix = (string) kvp.Value; break;
              case "addPrefix": @override.AddPrefix = (string) kvp.Value; break;
              default: throw new NotSupportedException(kvp.Key.ToString());
            }
          }

          _enums.Add((string) @enum, @override);
        }
      }

      if (_root.TryGetValue("Objects", out var objects)) {
        foreach (var (typename, dict) in (Dictionary<object, object>) objects) {
          var @override = new ObjectOverride();
          foreach (var kvp in (Dictionary<object, object>) dict) {
            switch (kvp.Key) {
              case "ownership": {
                @override.Ownership = ((List<object>) kvp.Value).Select(i => (string) i).ToOwnershipFlags();
              } break;
            }
          }

          _objects.Add((string)typename, @override);
        }
      }
    }
  }

  public static Overrides ReadEntireFile(string path) {
    var deserializer = new DeserializerBuilder()
      .Build();
    return new Overrides(deserializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(path)));
  }
}
