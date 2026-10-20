namespace Yarr;

public static class Extensions {
  extension(string str) {
    public string After(char c) {
      var index = str.IndexOf(c);
      return index == -1 ? str : str[(index + 1)..];
    }

    public string Before(char c) {
      var index = str.IndexOf(c);
      return index == -1 ? str : str[..index];
    }

    public string ToPascalCase() {
      if (string.IsNullOrEmpty(str)) return str;
      if (str.Length == 1) return str.ToUpper();
      return char.ToUpper(str[0]) + str[1..];
    }
  }
}
