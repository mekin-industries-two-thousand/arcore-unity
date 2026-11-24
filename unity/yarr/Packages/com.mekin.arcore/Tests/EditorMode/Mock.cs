using NUnit.Framework;

namespace Mekin.ArCore.Tests.EditMode {
  [TestFixture]
  public class Mock {
    protected MockEmulator _mockEmulator;
    [SetUp]
    public void SetUpMock() {
      Emulator.Instance = _mockEmulator = new MockEmulator();
    }

    [TearDown]
    public void TearDownMock() {
      Emulator.Instance = new();
      _mockEmulator = null;
    }
  }
}
