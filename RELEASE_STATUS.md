# XLV release engineering status

## Source inspection

- The supplied XLV GitHub ZIP contains a separate .NET 8 WPF project (`XLV.csproj`),
  not recovered LyXel source.
- The supplied LyXel ZIP contains a compiled .NET 8 app (`LyXel.exe`, `LyXel.dll`,
  deps/runtimeconfig) and a legacy Inno Setup uninstaller pair.
- The previous `XLV-branding-patch.zip` still retained LyXel-named apphost/assembly
  files and the original uninstaller. Its only changed original file was `LyXel.dll`;
  it was a same-size binary patch, not a source rebuild.
- The original LyXel application and its installer/uninstaller are not included in
  this clean XLV source release kit.

## Work performed in this kit

- Preserved the supplied XLV source and branding assets.
- Corrected the WPF `WindowChrome` XAML namespace qualification.
- Set up the original supplied x64 scrcpy/adb bundle as an embedded resource.
- Preserved `LICENSE.txt`, `MODIFICACIONES.txt`, and Android `NOTICE.txt`.
- Added a new Inno Setup installer definition and Windows PowerShell release script.
- The new installer script generates a fresh uninstaller; the old LyXel uninstaller
  is not reused.
- The WPF source uses XLV / Roshan.io identity and contains no old LyXel social URLs.

## Validation performed here

- ZIP archives opened and extracted successfully.
- Source XAML files parsed as XML before the namespace fix; namespace references were
  reviewed and the `WindowChrome` prefix was corrected.
- Static source scan found no LyXel, old social handle, or old social URL strings in
  the XLV source tree (the bundled legacy `MODIFICACIONES.txt` remains a technical
  notice describing the provenance of the modified scrcpy binary).
- Bundle contents and notices were inspected.

## Not run / unresolved

- This environment does not have the .NET SDK, Windows WPF runtime, or Inno Setup
  compiler. Therefore no `dotnet publish`, Windows app startup, ADB device test,
  scrcpy launch, audio/recording test, installer test, or uninstall test was run.
- No compiled `XLV.exe` or installer executable is included in this source kit.
- The supplied XLV source does not implement the original LyXel mapper, device
  profiles, or all original LyXel UI/update/notification behavior. These are not
  claimed as preserved.
- The modified scrcpy source is absent. The supplied `scrcpy.exe` and
  `scrcpy-server-mapeador` binaries are carried forward unchanged with their notices.
- The supplied archive did not include separate license texts for every bundled
  SDL3/libusb/FFmpeg binary, nor FFmpeg build configuration/source. Verify the exact
  applicable obligations before public redistribution.
- Font assets from the old LyXel application are not part of this XLV source project.

## Test checklist for a Windows 10/11 x64 machine

1. Install .NET 8 SDK and Inno Setup 6.
2. Run `./scripts/build-release.ps1` from the XLV folder.
3. Install `artifacts/XLV-Setup-0.1.0-x64.exe` in a disposable Windows account.
4. Launch XLV; verify title, taskbar icon, About credit, and settings persistence.
5. Connect a test Android device with USB debugging; verify ADB scan and scrcpy launch.
6. Test audio, recording, resolution, bitrate, FPS, stop, wireless TCP and pairing.
7. Uninstall XLV; confirm only the XLV installation and shortcuts are removed.
8. Inspect `%APPDATA%\\XLV` and `%LOCALAPPDATA%\\XLV` separately before deciding whether
   user settings and extracted tool cache should be manually removed.
