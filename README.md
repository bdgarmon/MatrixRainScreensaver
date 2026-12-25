# Matrix Rain Screensaver

Version 1.0.0.0 — Windows 11 x64, .NET Framework 4.8 or later.

A standalone digital rain screensaver with a black background, cached glyphs, smooth time-based animation at approximately 30 FPS, native pixel rendering including 4K displays, and independent rain on every connected monitor.

## Install

1. Extract the release ZIP into a permanent local folder.
2. In File Explorer, right-click MatrixRain.scr, choose **Show more options** if necessary, then **Install**.
3. In Screen Saver Settings select MatrixRain, choose **Settings** to customize it, and set the idle timeout. Click Apply.
4. Use **Preview** to see the fullscreen effect. Move the mouse or press a key to resume normal use.

Alternatively open Windows Screen Saver Settings by searching Start for “Change screen saver.” For direct execution from PowerShell, use `& '.\MatrixRain.scr' /s` (fullscreen) or `& '.\MatrixRain.scr' /c` (settings). Windows uses /p with a parent window handle for its embedded preview. Settings are saved per user under HKCU\Software\AfterSix\MatrixRainScreensaver. The application itself runs as the signed-in user. Windows installation or system policy may require administrative approval.

## Appearance

- Rain speed: 4–60 character cells/second, with independent stream variation.
- Character size: 12–48 physical pixels.
- Horizontal spacing: 70–200%.
- Brightness: 10–100%.
- Trail length: 5–40 characters, with randomized stream lengths.
- Themes: classic green, cyan, amber, monochrome.
- Settings include Preview, Defaults, Save and Cancel.

On OLED panels, black background, moving characters and reduced brightness help reduce sustained illumination; they cannot eliminate burn-in risk. Windows controls display power and lock policy. Fullscreen mode exits on keyboard or mouse input and supports monitors with different resolutions and DPI. Display settings should be configured before the screensaver starts.

## Build

Run Build.ps1 in Windows PowerShell on x64 Windows with .NET Framework 4.8. The prebuilt .scr is in dist/. The project is independent of Matrix Rain workload testing.

## Verification

The Windows x64 executable was cross-compiled using .NET Framework 4.8 reference assemblies with warnings treated as errors. Package contents and binary version are checked locally. The screensaver is unsigned. Actual Windows screen saver integration, embedded preview, settings persistence, monitor coverage and dismissal require a Windows pilot.

Pilot: install on Windows 11, verify the Settings and Preview buttons, save each theme, test 4K and mixed-DPI dual monitors, confirm keyboard and mouse dismissal on each monitor, and let Windows start the saver after the configured idle timeout. Verify lock-on-resume independently if enabled.


## macOS 27 (Apple Silicon)

The signed and notarized macOS 1.0.1 release is now available: [Download for macOS](https://github.com/bdgarmon/MatrixRainScreensaver/releases/tag/macos-v1.0.1). See [macOS installation and MDM instructions](MACOS-INSTALL.md). The Windows 1.0.0 download remains available at [the Windows release](https://github.com/bdgarmon/MatrixRainScreensaver/releases/tag/v1.0.0).
