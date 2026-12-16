# Mekin Plugin for ARCore

The Mekin Plugin for ARCore is a zero-dependency [ARCore](https://developers.google.com/ar) integration for Unity.

This repo also contains all the supporting tools to generate the package from scratch. If you just want to use the package in your Unity project, follow the instructions below.

## Getting Started

### Installing the package in Unity

The production-ready package is available as a GitHub url in the `upm` branch, or as a tarball from the [releases](https://github.com/mekin-industries-two-thousand/arcore-unity/releases) page. To import it into an existing Unity project, open the Package Manager (Window > Package Manager > Package Manager), then perform one of the following:

#### From a git URL

From the Package Manager window, click `Install package from git URL...` and enter https://github.com/mekin-industries-two-thousand/arcore-unity.git#upm

You can specify a specific version with the syntax `#upm/vX.Y.Z`, e.g., `https://github.com/mekin-industries-two-thousand/arcore-unity.git#upm/v1.58.0`. Alternatively, you may edit your project's manifest.json directly:

```json
{
  ...
  "com.mekin.arcore": "https://github.com/mekin-industries-two-thousand/arcore-unity.git#upm/v1.58.0",
  ...
}
```

#### From a tarball

Download a package tarball from the [releases](https://github.com/mekin-industries-two-thousand/arcore-unity/releases) page. From the Package Manager window, click `Install package from tarball...` and select the downloaded package.

Alternatively, you may edit your project's manifest.json directly:

```json
{
  ...
  "com.mekin.arcore": "file:path/to/com.mekin.arcore-1.58.0.tgz",
  ...
}
```

### Samples

The package includes several samples showing how to use the API. They can be imported using Unity's Package Manager.

Open the Package Manager (Window > Package Manager > Package Manager), select the Mekin Plugin for ARCore package, then click on the "Samples" tab. The samples share common assets, so you should import the "Shared Assets (Import First)" sample before any others.

![Import samples](images/unity-import-samples.png)

### Configure URP

You must configure the Universal Render Pipeline to render the camera passthrough. The Mekin Plugin for ARCore settings window (Edit > Project Settings > Mekin Plugin for ARCore) provides a utility to assist with this.

![Settings Window](images/mekin-settings-window.png)

Alternatively, you can find your renderer asset (the default is called `Mobile_Renderer`) and manually add the AR Core Camera Passthrough Renderer feature:

![Configure URP](images/configure-urp.png)

## Design Philosophy

### Zero dependency plugin

The plugin is a standalone package with no other dependencies. The min supported version is Unity 6.

The Mekin Plugin for ARCore does not participate in the broader [Unity XR Tech Stack](https://docs.unity.com/en-us/engine/6000.6/manual/xr/support/xrplugin-architecture). It is a standalone plugin that works in vanilla Unity without the XR module, AR Foundation, or XR Subsystems.

### 100% open source

There are no precompiled binaries. The plugin is mostly written in C#. A small C++ library is provided for Vulkan interop, but it is compiled by Unity during the build step, so the C++ plugin is completely open source.

### Direct 1:1 mapping

The package represents a low-level, 1:1 mapping with the ARCore framework provided by Google.

The Mekin Plugin for ARCore p/invokes directly into the ARCore C API (arcore_c_sdk) and uses Unity's Java API for Java calls. Nothing is hidden or obfuscated.

I've prioritized **customizability** over **usability**, which I believe is what serious AR developers want. While it may initially be appealing to have something high level & easy to start with, ultimately that approach becomes difficult to customize to your specific needs.

### Native objects

Native object pointers from ARCore are represented by a struct with the same name whose only field is an `IntPtr`. This allows you to pass around objects with the same name as they have in the native framework, e.g.,

```c#
ArStatus Update(ArSession session, ArFrame frame) {
  return ArSession_update(session, frame);
}
```

The bindings layer also contains member methods where it can reasonably deduce the "this" parameter. The above call can also be written as:

```c#
ArStatus Update(ArSession session, ArFrame frame) {
  return session.Update(frame);
}
```

## Generating packages from scratch

The bindings (the p/invokes and native types) are generated using a C# program called "yarr" in this repo. Yarr uses ClangSharp to parse the relevant framework file(s) (e.g., arcore_c_api.h) and generates the C# p/invokes and native types.

## License

This plugin, including its binding generator, is licensed under the
[Apache License 2.0](LICENSE). See [NOTICE](NOTICE) and
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) for attributions.

### Using ARCore in your app

This plugin does not include ARCore. When you build for Android, it adds a
Gradle dependency on Google's ARCore SDK, which is governed by the
[Google APIs Terms of Service](https://developers.google.com/terms/) and the
[ARCore Additional Terms of Service](https://developers.google.com/ar/develop/terms).
**You are responsible for complying with those terms in your app.** Among
other things, they require you to:

- tell your end users that your app includes ARCore functionality provided by Google, and
- state that use of that functionality is subject to the current
  [Google Terms of Service](https://policies.google.com/terms) and
  [Google Privacy Policy](https://policies.google.com/privacy).

Read the full terms before you ship.

This project is not affiliated with, sponsored by, or endorsed by Google.
ARCore is a trademark of Google LLC.