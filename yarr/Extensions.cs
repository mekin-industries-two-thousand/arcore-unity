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
  }
}
