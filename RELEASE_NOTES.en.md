# v1.3 · Added Petit Planet support

**FPS Unlocker · Nexus Anima / Petit Planet** · Developer: **MissPinkElf**

## What's changed

- Added support for the Windows version of **Petit Planet 1.0.0**, with **any whole-number limit from 1–240 FPS**, defaulting to 240.
- Retained Honkai: Nexus Anima support. Select the appropriate game executable in Settings to switch games; the main window's title and tray icon change to match.
- Retained automatic game-path detection, automatic hiding in the system tray after launch, and right-click Exit. Exiting restores the selected game's original frame-rate setting; restoration is also attempted after an unexpected tool exit.

The tool changes the frame-rate limit. Actual FPS still depends on PC performance, the scene being rendered, and V-Sync settings.

Petit Planet was tested continuously for three minutes, covering launch and entry into a playable scene. The 240 FPS limit remained active, and the game's original 60 FPS limit was restored successfully when the test ended.

## Download and use

1. Download **`NexusAnimaFPS-MissPinkElf-v1.3.zip`** from **Assets** below and extract the entire archive.
2. Exit both the game and the old tool normally, then replace the files in the tool's existing folder.
3. Run **`NexusAnimaFPS.exe`** and check that the main window shows the game you want to play. To switch games, select **`PetitPlanet.exe`** (Petit Planet) or **`NexusAnima.exe`** (Nexus Anima) in Settings.
4. Enter a whole number from `1–240` (default: `240`), click **启动游戏 (Launch game)**, and allow administrator permission when prompted.

> For detailed game path setup and frequently asked questions, see the [README](https://github.com/Elysia-1111/NexusAnima-FPS-unlocker/blob/main/README.en.md) on the repository's home page.

## Compatibility notes

- **Supported versions:** The Windows versions of Honkai: Nexus Anima **0.75.0** and Petit Planet **1.0.0**, using the supported installation packages. Updating a game or using another installation package may cause a “Version mismatch” message.
- **Runtime requirement:** Verified on **64-bit Windows 11**. Requires **.NET Framework 4.8.1**. If it is missing, [download the Runtime from Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481).
