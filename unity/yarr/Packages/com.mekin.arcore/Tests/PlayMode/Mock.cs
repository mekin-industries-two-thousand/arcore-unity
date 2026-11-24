using NUnit.Framework;

namespace Mekin.ArCore.Tests.PlayMode {
  public class Mock {
    [SetUp]
    public void SetUp() {
      Emulator.Instance = new MockEmulator();
    }

    [TearDown]
    public void TearDown() {
      Emulator.Instance = new();
    }
  }
}
