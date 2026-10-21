using Mekin.ArCore.Interop;
using static Mekin.ArCore.Interop.PInvoke;

namespace Mekin.ArCore {
  public static class ArCoreApk {
    public static ArAvailability CheckAvailability() {
      unsafe {
        ArCoreApk_checkAvailability(Unsafe.GetJavaEnv().ToPointer(), Unsafe.GetJavaContext().ToPointer(),
          out var outAvailability);
        return outAvailability;
      }
    }

    public static ArStatus RequestInstall(bool userRequestedInstall, out ArInstallStatus installStatus) {
      unsafe {
        return ArCoreApk_requestInstall(Unsafe.GetJavaEnv().ToPointer(), Unsafe.GetJavaActivity().ToPointer(),
          userRequestedInstall ? 1 : 0, out installStatus);
      }
    }

    public static ArStatus RequestInstallCustom(bool userRequestedInstall, ArInstallBehavior installBehavior,
      ArInstallUserMessageType messageType, out ArInstallStatus outInstallStatus) {
      unsafe {
        return ArCoreApk_requestInstallCustom(Unsafe.GetJavaEnv().ToPointer(), Unsafe.GetJavaActivity().ToPointer(),
          userRequestedInstall ? 1 : 0, installBehavior, messageType, out outInstallStatus);
      }
    }
  }
}
