using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using Mekin.ArCore.Interop;
using UnityEngine;
using UnityEngine.TestTools;

namespace Mekin.ArCore.Tests.EditMode {
  public class AvailabilityTest : Mock {
    const int TimeoutMs = 1000;

    unsafe void* _context;
    ArAvailabilityCallback _callback;
    ArInstallStatus _installStatus;
    ArStatus _requestInstallStatus;
    int _requestInstallCalls;
    Task<ArAvailability> _task;

    [OneTimeSetUp]
    public unsafe void OneTimeSetUp() {
      _mockEmulator.Implementation.ArCoreApk_checkAvailabilityAsync =
        (_, _, callbackContext, callback) => {
          _context = callbackContext;
          _callback = callback;
        };

      _mockEmulator.Implementation.ArCoreApk_requestInstallCustom = (void* _, void* _, int install,
        ArInstallBehavior behavior, ArInstallUserMessageType type, out ArInstallStatus status) => {
        if (_requestInstallCalls++ == 0) {
          status = ArInstallStatus.InstallRequested;
          return ArStatus.Success;
        }

        status = _installStatus;
        return _requestInstallStatus;
      };
    }

    static async Task<T> ToTask<T>(Awaitable<T> awaitable) => await awaitable;

    [SetUp]
    public void SetUpTests() {
      _requestInstallStatus = ArStatus.Success;
      _installStatus = ArInstallStatus.Installed;
      _requestInstallCalls = 0;

      // Begin the test
      _task = ToTask(ARCoreManager.InstallARCoreIfNecessary());
      Assert.That(_callback, Is.Not.Null);
    }

    async Task<ArAvailability> CompleteWith(ArAvailability availability) {
      unsafe {
        _callback(_context, availability);
      }

      Assert.That(
        await Task.WhenAny(_task, Task.Delay(TimeoutMs)),
        Is.SameAs(_task),
        $"{nameof(ARCoreManager.InstallARCoreIfNecessary)} timed out");

      // Await the task to rethrow any exception
      return await _task;
    }

    [Test, Timeout(TimeoutMs)]
    public async Task CheckAvailabilitySucceedsWhenAlreadyInstalled() {
      Assert.That(await CompleteWith(ArAvailability.SupportedInstalled), Is.EqualTo(ArAvailability.SupportedInstalled));
      Assert.That(_requestInstallCalls, Is.Zero);
    }

    [Test, Timeout(TimeoutMs)]
    public async Task InstallARCoreIfNecessaryDoesNotTryToInstallWhenDeviceUnsupported() {
      Assert.That(await CompleteWith(ArAvailability.UnsupportedDeviceNotCapable), Is.EqualTo(ArAvailability.UnsupportedDeviceNotCapable));
      Assert.That(_requestInstallCalls, Is.Zero, "Should not have tried to install when device not capable.");
    }

    [Timeout(TimeoutMs)]
    [TestCase(ArAvailability.SupportedNotInstalled)]
    [TestCase(ArAvailability.SupportedApkTooOld)]
    public async Task CheckAvailabilityInstallsWhenNecessary(ArAvailability availability) {
      Assert.That(await CompleteWith(availability), Is.EqualTo(ArAvailability.SupportedInstalled));
    }

    [Timeout(TimeoutMs)]
    [TestCase(ArAvailability.SupportedNotInstalled)]
    [TestCase(ArAvailability.SupportedApkTooOld)]
    public async Task CheckAvailabilityFailsWhenUserCancelsInstall(ArAvailability availability) {
      LogAssert.Expect(LogType.Error, new Regex(nameof(ArStatus.UnavailableUserDeclinedInstallation), RegexOptions.IgnoreCase));
      _requestInstallStatus = ArStatus.UnavailableUserDeclinedInstallation;
      Assert.That(await CompleteWith(availability), Is.EqualTo(availability));
    }
  }
}
