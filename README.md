# YARR

Yet another reality repo

This repo includes Unity plugins to support Google ARCore and Apple ARKit provided as Unity Package Manager (UPM) packages:
- com.mekin.arcore
- com.mekin.arkit

This repo contains all the supporting tools to generate the packages from scratch. If you just want to use the packages in your Unity project, follow the instructions below.

## Installing packages in Unity

The production-ready packages are located at

```
/Packages/com.mekin.arcore
/Packages/com.mekin.arkit
```

To import them into a Unity project, open the Package Manager (Window > Package Manager > Package Manager) and click `Install packages from git URL...`

Then add your desired packages:

* https://github.com/tdmowrer/yarr?path=/Packages/com.mekin.arcore
* https://github.com/tdmowrer/yarr?path=/Packages/com.mekin.arkit

Alternatively, edit your project's manifest.json directly:

```json
{
  ...
  "com.mekin.arcore": "https://github.com/tdmowrer/yarr?path=/Packages/com.mekin.arcore",
  "com.mekin.arkit": "https://github.com/tdmowrer/yarr?path=/Packages/com.mekin.arkit",
  ...
}
```

## Design Philosphy

### Zero dependency libraries

Each package is a standalone package with zero dependencies (other than Unity itself). The min supported version is Unity 6.

These packages do not participate in the broader [Unity XR Tech Stack](https://docs.unity.com/en-us/engine/6000.6/manual/xr/support/xrplugin-architecture). They are standalone plugins that work in vanilla Unity without the XR module, AR Foundation, or XR Subsystems.

### 100% open source

There are no precompiled binaries. Everything is written in C# (except for some Objective-C bridging code, but it's still open source).

### Direct 1:1 mapping

The packages represent a low-level, 1:1 mapping with the ARKit and ARCore frameworks provided by Apple and Google, respectively.

Mekin ARCore, for example, p/invokes directly into the ARCore C API (arcore_c_sdk) and uses Unity's Java API for Java calls. Nothing is hidden or ofuscated.

I've prioritized **customizability** over **usability**, which I believe is what serious AR developers want. While it may initially be appealing to have something high level & easy to start with, ultimately that approach becomes impossible to customize to your specific needs.

### Native objects

Native object pointers from ARCore and ARKit are represented by a struct with the same name whose only field is an `IntPtr`. This allows you to pass around objects with the same name as they have in the native framework, e.g.,

```c#
ArStatus Update(ArSesson session, ArFrame frame) {
  return ArSession_update(session, frame);
}
```

The bindings layer also contains member methods where it can reasonably deduce the "this" parameter. The above call can also be written as:

```c#
ArStatus Update(ArSesson session, ArFrame frame) {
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