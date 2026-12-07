# v1.5.2 · Automatic language selection

**FireFly Unlocker** · Developer: **MissPinkElf**

## Language support

- FireFly Unlocker now uses **Simplified Chinese** when your Windows display language is Chinese, including Traditional Chinese. For all other display languages, it uses **English**.
- The main window, game names, settings, tray menu and messages follow the same language. If you change the Windows display language, exit the app from the system tray and reopen it.
- Each game keeps its saved path and frame rate.

## Interface updates in v1.5.1

- The app is now called FireFly Unlocker. The main window and settings use a light theme, with a sky blue to mint green gradient on the launch button.
- Click the game icon or name at the top to see all five games. A checkmark shows the current selection. Use the arrow keys to navigate, Enter to confirm or Esc to cancel.
- Click the frame rate once to replace it. Input errors appear directly below the number.
- The tray menu matches the light theme and keeps both Open and Exit commands.

## Game support introduced in v1.5

- Added support for the mainland China Windows client of **Honkai Impact 3rd**, checked against version **9.2.0**. The tool sets the frame rate for both combat and other scenes.
- Honkai Impact 3rd accepts **valid positive whole numbers with no additional FPS cap**, such as `300`, `360` or `480`. Genshin Impact, Star Rail, Nexus Anima and Petit Planet remain limited to **1–240 FPS**, with a default of 240.
- All five games now have separate saved **paths and frame rates**, with their names and icons updated when selected. A high frame rate saved for Honkai Impact 3rd does not carry over to other games. Existing settings are retained.
- Honkai Impact 3rd's original graphics settings are backed up automatically before changes. If the tool cannot create the game process, it rolls back that frame-rate change. Once launch succeeds, the settings stay saved after the tool exits. The other games retain their existing background maintenance and restoration behavior.
- Automatic hiding in the tray after launch, right-click Exit, automatic path detection and manual path selection are retained. Long frame-rate values now fit in the input field.

The English and Simplified Chinese interfaces were checked at 100%, 125%, 150% and 200% scaling. In v1.5, the installed Honkai Impact 3rd settings were verified through a **300 → 480 → 300** write-and-restore check, with other graphics settings unchanged. **Actual in-game FPS was not tested for Honkai Impact 3rd in this update; Genshin Impact and Star Rail also remain pending in-game testing.** Nexus Anima and Petit Planet were previously verified in-game.

The tool changes the frame-rate limit. Actual FPS still depends on PC performance, graphics settings and V-Sync.

## Download and use

1. Obtain **`FireFly-Unlocker-MissPinkElf-v1.5.2.zip`** and extract the entire archive. If it is not listed in GitHub Releases, this test version has not been published yet.
2. Exit the game and the old tool normally. Replace the files in the existing tool folder, keeping its `data` folder. Keep the tool outside the game folder.
3. Run **`FireFly Unlocker.exe`** and select a game from the main window's **game dropdown**.
4. If the path is not found, click the gear icon and select the appropriate file: **`BH3.exe`** for Honkai Impact 3rd, **`YuanShen.exe`** for Genshin Impact, **`StarRail.exe`** for Star Rail, **`NexusAnima.exe`** for Nexus Anima, or **`PetitPlanet.exe`** for Petit Planet.
5. Enter a valid positive whole number for Honkai Impact 3rd, or a whole number from `1–240` for the other games. Click **Launch game** and allow administrator permission when Windows prompts you. Switching games is disabled during launch and while the game is running.

If Honkai Impact 3rd's graphics settings cannot be found, open the game normally, save its graphics settings once, then exit before using this tool. Original settings are saved in **`data\registry-backups`**. To restore them, exit the game and the tool, then double-click the `.reg` backup from the desired time and confirm the import. This restores the full graphics settings from that backup.

See the [README](README.en.md) for detailed instructions.

## Compatible versions and requirements

- **Current compatibility scope:** Mainland China clients of Honkai Impact 3rd **9.2.0**, Genshin Impact **7.2.0** and Star Rail **4.7.0**, plus Nexus Anima **0.75.0** and Petit Planet **1.0.0**. International client packages are not included. Updating a game or changing its installation package may require a tool update.
- **Runtime:** 64-bit Windows 11 with **.NET Framework 4.8.1**. If missing, [download the Runtime from Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481). The Developer Pack is not required.
