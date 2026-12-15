namespace Yarr.CSharp;

public static class Constants {
  public static string GetIndent(int count = 1) => new(' ', 2 * count);
  public const string RootNamespace = "Mekin.ArCore";
  public const string InteropNamespace = $"{RootNamespace}.Interop";
}
