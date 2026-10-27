using System;

namespace Mekin.ArCore {
  partial class Emulator {
    public class EmulatedTypeProvider {
      public class TypeOverride<T> {
        public Type Type { get; private set; } = typeof(T);
        public void SetType<TOverride>() where TOverride : T => Type = typeof(TOverride);
        public T Instantiate() => (T) Activator.CreateInstance(Type);
      }

      public TypeOverride<Session> Session = new();
      public TypeOverride<Config> Config = new();
      public TypeOverride<Camera> Camera = new();
      public TypeOverride<CameraConfig> CameraConfig = new();
      public TypeOverride<CameraConfigFilter> CameraConfigFilter = new();
      public TypeOverride<CameraIntrinsics> CameraIntrinsics = new();
      public TypeOverride<Frame> Frame = new();
      public TypeOverride<Anchor> Anchor = new();
      public TypeOverride<Plane> Plane = new();
      public TypeOverride<Earth> Earth = new();
      public TypeOverride<Trackable> Trackable = new();
      public TypeOverride<Pose> Pose = new();
      public TypeOverride<GeospatialPose> GeospatialPose = new();
      public TypeOverride<AugmentedImageDatabase> AugmentedImageDatabase = new();
      public TypeOverride<Future> Future = new();
    }
  }
}
