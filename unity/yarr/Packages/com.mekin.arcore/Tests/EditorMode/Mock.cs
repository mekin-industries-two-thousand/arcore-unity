using Mekin.ArCore.Interop;
using NUnit.Framework;

namespace Mekin.ArCore.Tests.EditMode {
  [TestFixture]
  public class Mock {
    protected MockEmulator _mockEmulator;
    [SetUp]
    public void SetUpMock() {
      Api.Instance = _mockEmulator = new MockEmulator();
    }

    [TearDown]
    public void TearDownMock() {
      Api.Instance = Api.CreateDefaultInstance();
      _mockEmulator = null;
    }
  }
}
