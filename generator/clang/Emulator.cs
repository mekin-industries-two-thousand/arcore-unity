using Yarr.CSharp;
using Enum = Yarr.CSharp.Enum;

namespace Yarr.Clang;

public class Emulator {
  public static class BaseClasses {
    public static readonly Class ValueType = new() {Name = "ValueType"};

    public static Class GenericValueType(Class emulatedType, Struct arcoreType) {
      return new Class {
        Name = "ValueType",
        TypeParameters = [emulatedType, arcoreType]
      };
    }

    public static readonly Class ReferenceType = new() {Name = "ReferenceType"};

    public static Class GenericReferenceType(Class emulatedType, Struct arcoreType) {
      return new Class {
        Name = "ReferenceType",
        TypeParameters = [emulatedType, arcoreType]
      };
    }

    public static Class GenericTrackableType(Class emulatedType, Struct arcoreType) => new() {
      Name = "Trackable",
      TypeParameters = [emulatedType, arcoreType]
    };

    public static Class GenericFutureType(Class emulatedType, Struct arcoreType) => new() {
      Name = "Future",
      TypeParameters = [emulatedType, arcoreType]
    };
  }

  public static Class GenerateWorldEmulator(Class emulator) => new() {
    Modifiers = Modifier.Partial | Modifier.Public,
    Name = "WorldEmulator",
    Implements = [emulator],
    Namespace = "Mekin.ArCore",
    Renderables = [.. GenerateClasses()],
    SeparateMembers = true,
  };

  public static IEnumerable<Class> GenerateClasses() {
    foreach (var arcoreType in TypeRegistry.Instance.ARCoreObjects.OfType<Struct>()) {
      var isValueType = arcoreType.Implements.Contains(ARCore.Interfaces.ValueType);
      var isReferenceType = arcoreType.Implements.Contains(ARCore.Interfaces.ReferenceType);

      if (!isValueType && !isReferenceType) continue;
      if (isValueType && arcoreType.Name.EndsWith("List")) continue;

      var @class = new Class {
        Modifiers = Modifier.Public | Modifier.Partial,
        Name = arcoreType.Name.RemovePrefix("Ar"),
      };

      @class.Renderables = [
        new ConversionOperator {
          Modifiers = Modifier.Public | Modifier.Static,
          IsExplicit = false,
          Type = @class,
          Parameters = [new Parameter {
            Name = "obj",
            Type = arcoreType,
          }],
          IsExpressionBodied = true,
          Body = $"From(obj)",
        }
      ];

      if (arcoreType.Implements.Contains(ARCore.Interfaces.ValueType)) {
        @class.Implements = [BaseClasses.GenericValueType(@class, arcoreType)];
      }

      if (isReferenceType) {
        if (arcoreType.Implements.Contains(ARCore.Interfaces.Trackable)) {
          @class.Implements = [BaseClasses.GenericTrackableType(@class, arcoreType)];
          var trackableType = arcoreType.Renderables.OfType<Field>().FirstOrDefault(f => f.Name == "TrackableType")!;
          @class.Renderables = [
            .. @class.Renderables, new Property {
              Modifiers = Modifier.Public | Modifier.Override,
              Name = trackableType.Name,
              Type = trackableType.Type,
              Getter = new PropertyMethod {
                IsExpressionBodied = true,
                Body = $"{trackableType.Value}",
              }
            }
          ];
        } else if (arcoreType.Implements.Contains(ARCore.Interfaces.Future)) {
          @class.Implements = [BaseClasses.GenericFutureType(@class, arcoreType)];
        } else {
          @class.Implements = [BaseClasses.GenericReferenceType(@class, arcoreType)];
        }
      }

      yield return @class;
    }
  }
}
