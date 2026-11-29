# Optional hardware sensor dependencies

These unmodified libraries are loaded only by `sensors/Pulse.Sensors.exe`. Their licenses are in `sensors/licenses`. RAM and storage discovery is enabled while the hardware panel is open. The helper refreshes supplementary RAM and storage readings approximately every five seconds.

## Source and licenses

- LibreHardwareMonitorLib 0.9.6 — MPL-2.0. [Corresponding source archive](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/archive/refs/tags/v0.9.6.zip), commit `3d331e3370efb858411f19511373eff65a218701`.
- BlackSharp.Core 1.0.7 — MPL-2.0. [Corresponding source](https://github.com/Blacktempel/BlackSharp/tree/c70b735c6cec123ee8a046ac4a0bc6c606f52cf0).
- DiskInfoToolkit 1.1.2 — MPL-2.0. [Corresponding source](https://github.com/Blacktempel/DiskInfoToolkit/tree/25319eae5781e75bcf141e844ceab2afe94d40ea).
- RAMSPDToolkit-NDD 1.4.2 — MPL-2.0. [Corresponding source](https://github.com/Blacktempel/RAMSPDToolkit/tree/3b47b960e0830fef344624ad5e389675d5f0a1ce).
- HidSharp 2.6.4 — Apache-2.0; copyright James F. Bellinger. [Project](https://software.seekye.com/hidsharp).
- System.Buffers 4.6.1, System.Numerics.Vectors 4.6.1, System.Memory 4.6.3, System.Runtime.CompilerServices.Unsafe 6.1.2 — MIT; .NET Foundation and contributors. [Source repository](https://github.com/dotnet/maintenance-packages).
- LibreHardwareMonitor embeds signed PawnIO modules. The upstream source tree includes their LGPL-2.1 license and [source reference](https://github.com/namazso/PawnIO.Modules). These are distinct from the separately installed PawnIO driver. Consult the pinned LibreHardwareMonitor source archive for its resource files and notices.

NuGet package metadata is preserved alongside the licenses. Disk/RAM libraries are assembly dependencies of LibreHardwareMonitor used for device discovery.

## Binary provenance

Libraries were taken from the official .NET Framework release:

https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases/download/v0.9.6/LibreHardwareMonitor.zip

Verified release ZIP SHA-256:
`086d9f1b5a99e643edc2cfaaac16051685b551e4c5ac0b32a57c58c0e529c001`

The source tree includes these DLLs so `build.ps1` builds offline. The DLLs remain replaceable; no library source was modified. The source `sensors/SHA256.txt` records the prebuilt DLLs and configuration. `build.ps1 -Package` checks those files and also records the newly compiled sensor helper in the ZIP's checksum list.
