# Matrix Rain Screensaver for macOS

**Version 1.0.1 · macOS 27 · Apple Silicon (arm64)**

A native Swift screensaver using AppKit, Core Graphics and Core Text. It supports Retina rendering, independent rain on each hosted display, approximately 30 FPS, configurable speed, character size, spacing, brightness, trail length, and classic green, cyan, amber and monochrome themes.

## Download and install

Download the **MatrixRainScreensaver-1.0.1-macOS-arm64-notarized.zip** asset from the [macOS release](https://github.com/bdgarmon/MatrixRainScreensaver/releases/tag/macos-v1.0.1). Extract it, then double-click **Matrix Rain Personal.saver** in Finder. Select installation for all users if managing the Mac through MDM. The bundle is Developer ID signed by After Six Computers and notarized by Apple.

1. Open **System Settings > Wallpaper > Screen Saver**.
2. Under **Use Screen Saver** (or **User Screen Saver**), choose **Custom**.
3. Scroll down to **Other**, expand **Show All** if needed, and select **Matrix Rain Personal**.
4. Click **Options** to customize the appearance. Click **Save**, then **Done**.
5. Set the idle timeout and allow the Mac to idle. macOS handles mouse/keyboard dismissal, display sleep and authentication.

For one user, the installed location is `~/Library/Screen Savers/Matrix Rain Personal.saver`. For a system-wide installation, use `/Library/Screen Savers/Matrix Rain Personal.saver`. If Finder installed it for the current user and you require the system-wide location, use Terminal:

```bash
sudo ditto "$HOME/Library/Screen Savers/Matrix Rain Personal.saver" "/Library/Screen Savers/Matrix Rain Personal.saver"
```

Remove the duplicate user copy after verifying the system-wide copy, so the picker lists only one entry. Keep the system-managed display sleep settings as desired.

## Configuration

Rain speed 4–60 cells/second; character size 12–48 physical pixels; horizontal spacing 70–200%; brightness 10–100%; trail length 5–40 characters. Four themes and animated live preview, Defaults, Save and Cancel. Moving content and lower brightness can reduce sustained OLED illumination.

## Managed Macs

If the selection appears to revert to Flurry, check the MDM screensaver preference. On our macOS 27 pilot, a Workspace ONE Login Window profile enforced Flurry despite the user's saved selection. Update the enforced module name to **Matrix Rain Personal** and the module path to **/Library/Screen Savers/Matrix Rain Personal.saver** after installing the bundle there. Alternatively remove just the enforced screensaver selection through your management console. Keep unrelated login and security settings in place.

The macOS 27.3.1 Apple Silicon pilot successfully started the signed, notarized screensaver in full-screen idle mode at the managed system-wide path. Logs confirmed 2× Retina backing scale on a 3360×1890-point display. Other display configurations still need independent testing.

## Build

Use the macOS 27 SDK and run `./build.sh`. This builds the arm64 diagnostic bundle in dist. For external distribution use your own Developer ID Application signing identity and validated notarization credentials (see SIGNING.md). The release ZIP contains the tested, notarized binary. Verify its SHA-256 using the separate checksum asset.
