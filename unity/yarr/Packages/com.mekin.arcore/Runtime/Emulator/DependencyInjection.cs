using System;

namespace Mekin.ArCore {
  partial class Emulator {
    public class EmulatedTypeProvider {
      public class TypeOverride<T> {
        public Type Type { get; private set; } = typeof(T);
        public void SetType<TOverride>() where TOverride : T => Type = typeof(T);
        public T Instantiate() => (T) Activator.CreateInstance(Type);
      }

      public TypeOverride<Session> Session;
      public TypeOverride<Config> Config;
      public TypeOverride<CameraConfig> CameraConfig;
      public TypeOverride<CameraConfigFilter> CameraConfigFilter;
      public TypeOverride<CameraIntrinsics> CameraIntrinsics;
      public TypeOverride<Frame> Frame;
      public TypeOverride<Anchor> Anchor;
      public TypeOverride<Plane> Plane;
      public TypeOverride<Earth> Earth;
      public TypeOverride<Trackable> Trackable;
      public TypeOverride<Pose> Pose;
      public TypeOverride<GeospatialPose> GeospatialPose;
      public TypeOverride<AugmentedImageDatabase> AugmentedImageDatabase;
      public TypeOverride<Future> Future;
    }
  }
}
