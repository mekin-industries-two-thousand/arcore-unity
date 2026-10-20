namespace Yarr.Clang;

[Flags]
public enum Ownership : uint {
  ValueType = 1 << 0,
  ReferenceType = 1 << 1,
  LongLived = 1 << 2,
  TransientLargeData = 1 << 3,
}

public static class OwnershipExtensions {
  extension(string str) {
    public Ownership ToOwnership() => str switch {
      "value type" => Ownership.ValueType,
      "reference type" => Ownership.ReferenceType,
      "long-lived" => Ownership.LongLived,
      "large data" => Ownership.TransientLargeData,
      _ => throw new NotSupportedException(),
    };
  }

  extension(IEnumerable<string> ownershipStrings) {
    public Ownership ToOwnershipFlags() => ownershipStrings
      .Aggregate<string, Ownership>(0, (current, str) =>
        current | str.ToOwnership());
  }
}
