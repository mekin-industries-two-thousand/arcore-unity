namespace Mekin.ArCore {
  partial class WorldEmulator {
    public interface IScenario {
      void Initialize(World world);
      void Update(World world);
    }
  }
}
