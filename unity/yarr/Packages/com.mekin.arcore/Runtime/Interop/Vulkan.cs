using System.Runtime.InteropServices;
using UnityEngine;

namespace Mekin.ArCore.Interop {
  public class Vulkan {
    const string libName = "GfxPluginMekin";

    /// <summary>
    /// Echos back the input value.
    /// </summary>
    /// <param name="value">A value to return.</param>
    /// <returns>Returns <paramref name="value"/></returns>
    [DllImport(libName)]
    public static extern int mkEcho(int value);

    // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    // static void OnLoad() => mkEcho(42);
  }
}
