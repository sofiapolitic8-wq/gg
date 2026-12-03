# Third-party components and bundled-tool notices

XLV is a WPF front-end. It launches the bundled Android platform-tools `adb.exe`
 and scrcpy components as separate processes. The XLV C# source does not contain
the source code for those tools.

## Bundled scrcpy components

The supplied x64 bundle carries forward `scrcpy.exe` and `scrcpy-server-mapeador`
from the provided LyXel distribution. Its accompanying `MODIFICACIONES.txt`
identifies them as modified scrcpy 5.0.1 builds. The complete scrcpy Apache-2.0
license is included as `LICENSE.txt`; the modification notice is retained
unchanged. The original modified scrcpy source was not present in the supplied
archives, so these binaries are not claimed to be reproducibly buildable here.

## FFmpeg

The bundled FFmpeg 9.0.2 DLLs (`avcodec-63.dll`, `avformat-63.dll`, `avutil-61.dll`,
and `swresample-7.dll`) are identified in `MODIFICACIONES.txt` as LGPL 2.1 or later.
The supplied archive did not contain a separate FFmpeg license text or build
configuration. Confirm the exact build configuration and satisfy any applicable
source-offer / corresponding-source obligations before public redistribution.

## Android platform tools

The Android `adb.exe` and companion DLLs are accompanied by the original
`NOTICE-adb.txt` copied from the supplied distribution. Preserve that notice.

## Other bundled dependencies

The scrcpy bundle also contains SDL3 and libusb files. The supplied archive did
not include separate license texts for every such binary. Their exact versions
and applicable license notices remain to be verified before redistribution.

## XLV source

The XLV source project is licensed under the MIT License in `LICENSE`. That
license applies to the XLV source covered by it; it does not relicense bundled
third-party binaries or inherited modified components.
