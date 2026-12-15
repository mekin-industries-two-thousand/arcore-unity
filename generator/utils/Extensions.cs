namespace Yarr.Utils;

public static class Extensions {
  public static void Visit<T>(this IEnumerable<T> collection, Action<T> @delegate) {
    if (@delegate == null)
      throw new ArgumentNullException(nameof(@delegate));

    foreach (var item in collection) {
      @delegate(item);
    }
  }

  extension(string str) {
    public string Capitalize() => str.Length > 0
      ? str[0].ToString().ToUpper() + str[1..]
      : str;

    public string ToCamelCase() => str.Length > 0
      ? str[0].ToString().ToLower() + str[1..]
      : str;

    public string ToPascalCase() {
      if (string.IsNullOrEmpty(str)) return str;
      if (str.Length == 1) return str.ToUpper();
      return char.ToUpper(str[0]) + str[1..].ToLower();
    }

    public string After(char c) {
      var index = str.IndexOf(c);
      return index == -1 ? str : str[(index + 1)..];
    }

    public string Before(char c) {
      var index = str.IndexOf(c);
      return index == -1 ? str : str[..index];
    }
  }

  extension(IEnumerable<object?> objs) {
    public string JoinNotNullOrEmpty(char separator) => string.Join(separator, objs.Where(obj => !string.IsNullOrEmpty(obj?.ToString())));
    public string JoinNotNullOrEmpty(string separator) => string.Join(separator, objs.Where(obj => !string.IsNullOrEmpty(obj?.ToString())));
  }

  extension(IEnumerable<string> strings) {
    public string Join(char c, Func<string, bool> pred) => string.Join(c, strings.Where(pred));
    public string Join(string str, Func<string, bool> pred) => string.Join(str, strings.Where(pred));
  }

  extension<T>(IEnumerable<T> source) where T : class {
    public IEnumerable<T> WhereNonNull() => source.Where(item => item != null);
  }

  extension(IEnumerable<string> collection) {
    public IEnumerable<string> AppendNonNullOrEmpty(string str) => string.IsNullOrEmpty(str)
      ? collection
      : collection.Append(str);

    public IEnumerable<string?> AppendNonNullOrEmpty(object? obj) => collection.AppendNonNullOrEmpty(obj?.ToString());
  }
}
