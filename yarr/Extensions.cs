namespace yarr;

public static class Extensions{
  public static string After(this string str, char c) {
    var index = str.IndexOf(c);
    return index == -1 ? str : str[(index + 1)..];
  }

  public static string Before(this string str, char c) {
    var index = str.IndexOf(c);
    return index == -1 ? str : str[..index];
  }

  public static string ToPascalCase(this string str) {
    if (string.IsNullOrEmpty(str)) return str;
    if (str.Length == 1) return str.ToUpper();
    return char.ToUpper(str[0]) + str[1..];
  }
}