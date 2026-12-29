# CPU-W for Windows 10 Mobile (UWP)

[![Built with Google Antigravity](https://img.shields.io/badge/Built%20with-Google%20Antigravity-F40201?style=flat-square)](https://antigravity.google)

**CPU-W** (`v1.0.3.0`) is a **CPU-Z for Android** inspired hardware & system diagnostics app built for **Windows 10 Mobile** using Universal Windows Platform (UWP) C# / XAML.

It blends the classic dark two-column **CPU-Z Android** telemetry layout with a **bright red accent theme** (`#F40201` / `#FF4040` / `#FF1717`), custom red microchip branding, custom Qualcomm Snapdragon SoC badge, and native **Windows 10 Mobile UWP** UX patterns (`Pivot` swipe navigation, dark mobile `StatusBar`, and bottom `CommandBar` built with `Segoe MDL2 Assets` icons compatible down to Windows 10 Mobile **build `10586` / Version 1511** through **`15254` / Version 1709**).

---

## Features & Tabs

- **SOC:** Custom Qualcomm Snapdragon hero badge, SoC name & max clock, model code, core count, `big.LITTLE` cluster layout, architecture, topology, revision, process node (nm), min–max clock speed, per-core readouts (`CPU 0`..`CPU N-1`), Adreno GPU renderer, DirectX feature level, and instruction set.
- **DEVICE:** Device model & codename, manufacturer, board, hardware platform, live screen size (inches), physical screen resolution (raw pixels), screen density (DPI), UI scale factor, RAM / AppContainer memory headroom bar, and live internal storage capacity & free space bar.
- **SYSTEM:** Windows 10 Mobile release & full OS build (`AnalyticsInfo`), `DeviceFamily`, `UniversalApiContract` version, firmware & hardware version (`EasClientDeviceInformation`), DirectX support, processor architecture, logical CPU count, language/region, and live ticking system uptime (`GetTickCount64`).
- **BATTERY:** Live `Windows.Devices.Power.Battery` & `PowerManager` report—battery percentage bar, health %, charge/discharge status, power source, Energy Saver state, battery chemistry, live charge/discharge rate (`mW`), design/full/remaining capacity (`mWh`), and wear level.
- **THERMAL:** Thermal zone status overview under the UWP AppContainer sandbox with toggleable `°C` / `°F` unit preference.
- **SENSORS:** Lazy-loaded live hardware sensor streaming (`Accelerometer`, `Gyrometer`, `Magnetometer`, `Compass`, `Inclinometer`, `Ambient Light`, `Barometer`, `Orientation`, `Proximity`) active only while viewing the tab to save battery and keep launch instant.
- **ABOUT:** App version, `°C` / `°F` switch, live cluster estimate vs. rated clock range switch, manual hardware profile preview selector (15 iconic Lumia & OEM Windows 10 Mobile devices), and one-tap **Copy Report** / **Share Specs** plain-text validation exporter.

---

## Ready-to-Sideload Windows 10 Mobile (`ARM`) Package

Pre-built signed ARM install files are included in [`CPU-W Files For Install/`](CPU-W%20Files%20For%20Install/):

1. Enable **Developer Mode** on your phone (**Settings → Update & security → For developers**).
2. Install [`CPU-W.cer`](CPU-W%20Files%20For%20Install/CPU-W.cer) first to trust the signing certificate.
3. Install the two ARM runtime packages in [`CPU-W Files For Install/Dependencies/`](CPU-W%20Files%20For%20Install/Dependencies/) (`Microsoft.VCLibs.ARM.14.00.appx` and `Microsoft.NET.Native.Runtime.1.7.appx`) if not already present on your phone.
4. Install [`CPU-W_1.0.3.0_ARM.appx`](CPU-W%20Files%20For%20Install/CPU-W_1.0.3.0_ARM.appx) via File Explorer on the phone or **Windows Device Portal** from a PC browser.

---

## Interactive Browser Preview

Open [`preview/CPU-W-Preview.html`](preview/CPU-W-Preview.html) in any web browser to preview all 7 tabs, live ticking uptime/clocks/sensors, and switch between Lumia 950 XL, Lumia 950, HP Elite x3, Lumia 930, and Lumia 650 profiles without needing Visual Studio.

---

## Building from Source

1. Install **Visual Studio 2017 / 2019 / 2022** with **WinUI / Universal Windows Platform tools** and **Windows 10 SDK (`10.0.19041.0` or `10.0.15063.0`)**.
2. Open [`CPU-W.sln`](CPU-W.sln) and restore NuGet packages (`Microsoft.NETCore.UniversalWindowsPlatform` `6.2.14`).
3. Build **Release | ARM** (note: `CPU-W.csproj` is pre-configured with `TargetPlatformMinVersion=10.0.10586.0`, loose `.xbf` packaging for Windows 10 Mobile compatibility, and `UseDotNetNativeSharedAssemblyFrameworkPackage=false` to eliminate the bulky external `.NET Native Framework` dependency).
4. Generate your own self-signed `.pfx` / `.cer` matching `Publisher="CN=CPU-W"` and sign the generated `.appx` with `signtool.exe`.

---

## Contributors

- **[@Slayultraa](https://github.com/Slayultraa)** — Project Creator, UI Direction, Artwork & Windows 10 Mobile Hardware Testing
- **[Google Antigravity](https://antigravity.google)** ([@google-antigravity](https://github.com/google-antigravity)) — UWP C#/XAML Architecture, Hardware Diagnostics Engine & Packaging

