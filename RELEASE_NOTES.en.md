# v1.4 · Genshin Impact and Star Rail support (in-game testing pending)

**FPS Unlocker** · Developer: **MissPinkElf**

## What's changed

- Added frame-rate unlocking support for the mainland China Windows clients of **Genshin Impact 7.2.0** and **Honkai: Star Rail 4.7.0**.
- The main window now offers Genshin Impact, Star Rail, Nexus Anima and Petit Planet. Each game has a separate saved path, with its name and icons updated when selected.
- All four games accept **any whole number from 1–240 FPS**, defaulting to 240. Automatic hiding in the tray after launch, right-click Exit, and restoration of the original frame-rate setting on exit are retained.
- Automatic detection and manual path selection apply only to the selected game. Existing settings are retained.

**Verification status:** The two new integrations have passed installation-file matching, local frame-rate maintenance and restoration tests, and four-game selection checks. This unattended session had no administrator privileges, so **Genshin Impact and Star Rail have not yet been tested in actual gameplay; their unlocking results remain unverified**. Nexus Anima and Petit Planet were previously verified in-game and passed the local regression tests for this update.

The tool changes the frame-rate limit. Actual FPS still depends on PC performance, graphics settings and V-Sync.

## Download and use

1. Obtain **`NexusAnimaFPS-MissPinkElf-v1.4.zip`** and extract the entire archive. If it is not listed in GitHub Releases, this test version has not been published yet.
2. Exit the game and the old tool normally. Replace the files in the existing tool folder, keeping its `data` folder. Keep the tool outside the game folder.
3. Run **`NexusAnimaFPS.exe`** and select a game from the main window's **游戏 (Game) dropdown**.
4. If the path is not found, click the gear icon and select the appropriate file: **`YuanShen.exe`** for Genshin Impact, **`StarRail.exe`** for Star Rail, **`NexusAnima.exe`** for Nexus Anima, or **`PetitPlanet.exe`** for Petit Planet.
5. Enter a whole number from `1–240`, click **启动游戏 (Launch game)**, and allow administrator permission when Windows prompts you. Switching games is disabled during launch and while the game is running.

See the [README](README.en.md) for detailed instructions.

## Compatible versions and requirements

- **Installation packages:** Mainland China clients of Genshin Impact **7.2.0** and Star Rail **4.7.0**, Nexus Anima **0.75.0**, and Petit Planet **1.0.0**. International client packages are not included. Updating a game or changing its installation package may require a tool update.
- **Runtime:** 64-bit Windows 11 with **.NET Framework 4.8.1**. If missing, [download the Runtime from Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481). The Developer Pack is not required.
