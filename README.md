# XLV — Made by Roshan.io

XLV is an independently maintained .NET 8 WPF front-end for Android device
mirroring. It launches bundled `adb` and scrcpy tools as separate processes.

## Included functionality in this source project

- ADB device scan and selection
- USB device launch through scrcpy
- Resolution, bitrate and FPS controls
- Audio, stay-awake, screen-off, always-on-top, fullscreen and show-touches options
- Screen recording to `Videos\\XLV`
- ADB wireless TCP connection and Android wireless pairing commands
- Saved settings and a live process log

This project is **not** a reconstruction of the original LyXel source. The
provided XLV GitHub source is a separate WPF application. Features not present
in this source (including any original mapper, device-profile system, or LyXel-
specific updater/notification behavior) are not claimed to be implemented.

## Requirements

- Windows 10/11 x64
- .NET 8 SDK
- Inno Setup 6 (only if you want to compile the installer)

## Build

The supplied x64 scrcpy/adb binaries are already included in
`tools/scrcpy-bundle.zip`. Restore of the NuGet dependency requires network
access on the build PC.

```powershell
./scripts/build-release.ps1
```

This publishes a self-contained single-file `artifacts/publish/XLV.exe`.
If Inno Setup 6 (`ISCC.exe`) is installed, the same script also creates
`artifacts/XLV-Setup-0.1.0-x64.exe`. Inno Setup generates a fresh matching
uninstaller; no LyXel `unins000.exe` or `unins000.dat` is reused.

To build only the application:

```powershell
./scripts/build-release.ps1 -SkipInstaller
```

## Third-party components

See `THIRD_PARTY_NOTICES.md`. The scrcpy license and modification notice and
Android adb notice are retained inside the tools bundle. The XLV MIT license
applies only to the XLV source covered by that license, not to third-party
binaries.

## Branding

Application title and About page: **XLV**

Author credit: **Made by Roshan.io**

No LyXel social links or old project URLs are included in the XLV WPF source.
