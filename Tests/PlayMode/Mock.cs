using Mekin.ArCore.Interop;
using NUnit.Framework;

namespace Mekin.ArCore.Tests.PlayMode {
  public class Mock {
    [SetUp]
    public void SetUp() {
      Api.Instance = new MockEmulator();
    }

    [TearDown]
    public void TearDown() {
      Api.Instance = Api.CreateDefaultInstance();
    }
  }
}
