# Third-Party Notices

This project includes or depends on the third-party components listed below.
Each one is governed by its own license, which is separate from the license
for this project.

## ARCore C API header (`arcore_c_api.h`)

- **Copyright:** © 2017 Google LLC
- **License:** Apache License, Version 2.0 — https://www.apache.org/licenses/LICENSE-2.0
- **How it is used:** The C# bindings in this repository are generated from
  `arcore_c_api.h` by the binding generator included in this repository. The
  generated files may contain names, constants, type definitions and
  documentation comments taken from that header. The header itself is not
  included in this repository or in the distributed package.

## ARCore SDK for Android (client library)

- **Copyright:** © Google LLC
- **License:** [Google APIs Terms of Service](https://developers.google.com/terms/)
  and [ARCore Additional Terms of Service](https://developers.google.com/ar/develop/terms)
- **How it is used:** Not included or redistributed. At build time, the plugin
  adds a Gradle dependency so that the ARCore client library is downloaded
  directly from Google's Maven repository. By building with this plugin, you
  agree to Google's terms for that library.
