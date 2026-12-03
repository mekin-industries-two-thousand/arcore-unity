using System;

public static class CompileCheck {
  [Obsolete]
  public static void Run() { }

  static void Test() => Run();
}
