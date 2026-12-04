# v1.3.1 · Game dropdown and separate saved paths

**FPS Unlocker · Nexus Anima / Petit Planet** · Developer: **MissPinkElf**

## What's changed

- Added a **Game dropdown** to the main window for switching directly between Honkai: Nexus Anima and Petit Planet.
- **Saves each game's path separately**, uses the matching path when switching, and remembers your last selected game.
- Updates the main window's name, game image, window icon and tray icon to match your selection.
- Automatic detection and manual path selection now apply only to the selected game. Paths saved by older versions are retained automatically.
- Both games support **any whole-number limit from 1–240 FPS**, defaulting to 240. Automatic hiding in the tray after launch, right-click Exit, and restoration of the original frame-rate setting on exit are retained. Switching is temporarily disabled while the game is running; exit the game normally before selecting another.

The tool changes the frame-rate limit. Actual FPS still depends on PC performance, the scene being rendered, and V-Sync settings.

## Download and use

1. Download **`NexusAnimaFPS-MissPinkElf-v1.3.1.zip`** from **Assets** below and extract the entire archive.
2. Exit both the game and the old tool normally, then replace the files in the tool's existing folder. Keep the existing `data` folder.
3. Run **`NexusAnimaFPS.exe`** and choose a game from the main window's **游戏 (Game) dropdown**. If its path cannot be found, click the gear icon and select that game's file in Settings: **`PetitPlanet.exe`** for Petit Planet, or **`NexusAnima.exe`** for Nexus Anima.
4. Enter a whole number from `1–240` (default: `240`), click **启动游戏 (Launch game)**, and allow administrator permission when prompted.

> For detailed game path setup and frequently asked questions, see the [README](https://github.com/Elysia-1111/NexusAnima-FPS-unlocker/blob/main/README.en.md) on the repository's home page.

## Compatibility notes

- **Supported versions:** The Windows versions of Honkai: Nexus Anima **0.75.0** and Petit Planet **1.0.0**, using the supported installation packages. Updating a game or using another installation package may cause a “Version mismatch” message.
- **Runtime requirement:** Verified on **64-bit Windows 11**. Requires **.NET Framework 4.8.1**. If it is missing, [download the Runtime from Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481).
