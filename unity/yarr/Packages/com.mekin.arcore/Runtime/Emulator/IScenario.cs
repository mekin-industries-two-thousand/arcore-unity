namespace Mekin.ArCore {
  partial class Emulator {
    public interface IScenario {
      void Initialize(World world);
      void Update(World world);
    }
  }
}
