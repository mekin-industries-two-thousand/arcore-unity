using YamlDotNet.Serialization;

namespace Yarr.Clang;

public class Overrides {
  Dictionary<string, object> _root;
  Dictionary<string, FunctionOverride> _functions = new();
  Dictionary<string, EnumOverride> _enums = new();
  Dictionary<string, ObjectOverride> _objects = new();

  [Flags]
  public enum ParamKind : uint {
    Array = 1 << 0,
    Bool = 1 << 1,
    Uuid = 1 << 2,
    NotSelf = 1 << 3,
    Out = 1 << 4,
    In = 1 << 5,
    Custom = 1 << 6,
    Nullable = 1 << 7,
  }

  public class FunctionOverride {
    public bool Ignore;
    public Dictionary<string, ParamKind> Parameters = new();
    public Dictionary<string, string> ParameterTypenames = new();
    public ParamKind? GetArgumentOverride(string name) => Parameters.GetValueOrDefault(name);
  }

  public class EnumOverride {
    public string? RemovePrefix;
    public string? AddPrefix;
    public bool? IsFlags;
    public string? UnderlyingType;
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
        if (args is string command) {
          switch (command) {
            case "ignore": @override.Ignore = true; break;
            default: throw new NotSupportedException(command);
          }
        } else if (args is Dictionary<object, object> dict) {
          foreach (var kvp in dict) {
            var paramName = (string) kvp.Key;
            ParamKind kinds = 0;
            foreach (var kindSpelling in ((string) kvp.Value).Split('|')) {
              var kind = kindSpelling switch {
                "array" => ParamKind.Array,
                "bool" => ParamKind.Bool,
                "uuid" => ParamKind.Uuid,
                "not-self" => ParamKind.NotSelf,
                "out" => ParamKind.Out,
                "in" => ParamKind.In,
                "nullable" => ParamKind.Nullable,
                _ => ParamKind.Custom,
              };

              kinds |= kind;

              if (kind == ParamKind.Custom) {
                @override.ParameterTypenames.Add(paramName, kindSpelling);
              }
            }

            @override.Parameters.Add(paramName, kinds);
          }
        }

        _functions.Add((string) function, @override);
      }

      if (_root.TryGetValue("Enums", out var enums)) {
        foreach (var (@enum, dict) in (Dictionary<object, object>) enums) {
          var @override = new EnumOverride();
          foreach (var kvp in (Dictionary<object, object>) dict) {
            switch (kvp.Key) {
              case "removePrefix": @override.RemovePrefix = kvp.Value as string; break;
              case "addPrefix": @override.AddPrefix = kvp.Value as string; break;
              case "flags": @override.IsFlags = string.CompareOrdinal((string) kvp.Value, "true") == 0; break;
              case "underlyingType": @override.UnderlyingType = kvp.Value as string; break;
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

    var lines = File.ReadAllLines(path);
    var set = new HashSet<string>();
    foreach (var line in lines) {
      if (line.Length - line.TrimStart().Length == 2) {
        if (!set.Add(line))
          throw new InvalidDataException($"Duplicate entry {line}");
      }
    }

    return new Overrides(deserializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(path)));
  }
}
