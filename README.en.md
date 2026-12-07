# FireFly Unlocker · Honkai Impact 3rd / Genshin Impact / Star Rail / Nexus Anima / Petit Planet

[简体中文](README.md)

PC games still locked to 60 FPS in 2026? A small tool for raising the frame-rate limit in the Windows versions of **Honkai Impact 3rd**, **Genshin Impact**, **Honkai: Star Rail**, **Honkai: Nexus Anima** and **Petit Planet**, developed by **MissPinkElf**.

**Honkai Impact 3rd accepts valid positive whole numbers with no additional FPS cap**, such as `300`, `360` or `480`. The other four games support **1–240 FPS**. The default is **240**. Switch games using the dropdown in the main window. Each game has its own saved path and frame rate, and the name and icons update to match your selection.

After the game starts, the tool hides in the system tray. **Honkai Impact 3rd's frame-rate settings stay saved after you exit the tool**, with the original settings automatically backed up before each change. For the other four games, the tool maintains the frame rate in the background and restores the original setting when you exit it normally.

> **Before you begin (please read):**
>
> - **The game must be closed first:** Fully exit the game, then launch it through this tool. The tool cannot take over a game that is already running.
> - **Version compatibility:** See the table below for the current scope. Game updates or different installation packages may require an updated tool. Saving and restoring Honkai Impact 3rd's settings has been verified; Genshin Impact and Star Rail have passed local tests. Actual in-game FPS has not yet been verified for these three games.
> - **System requirements:** Verified on **64-bit Windows 11**; requires **.NET Framework 4.8.1**. If the tool shows an error or does not open, first [download .NET Framework 4.8.1 Runtime from Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481) and install it. You do not need the Developer Pack.

## Supported versions

| Game | Installation version | Verification status |
| --- | --- | --- |
| Honkai Impact 3rd (mainland China client) | 9.2.0 | Settings write, backup and restoration verified; in-game testing pending |
| Honkai: Nexus Anima | 0.75.0 (third playtest package) | Verified in the game |
| Petit Planet | 1.0.0 | Verified in the game |
| Honkai: Star Rail (mainland China client) | 4.7.0 | Installation files matched and local tests passed; in-game testing pending |
| Genshin Impact (mainland China client) | 7.2.0 | Installation files matched and local tests passed; in-game testing pending |

Honkai Impact 3rd support depends on the format of its saved graphics settings. If the tool cannot find them, open the game normally, save its graphics settings once, then exit the game before using the tool. The other four games require matching installation files; the tool refuses to modify unsupported versions. International client packages are not included.

## Quick start

FireFly Unlocker checks your **Windows display language** at startup. If Windows uses Chinese, including Traditional Chinese, the app displays **Simplified Chinese**. All other languages use **English**. After changing the Windows display language, exit the app from the system tray and open it again.

1. **Download and extract**

   Check the repository's **[Releases](https://github.com/Elysia-1111/NexusAnima-FPS-unlocker/releases)** page for published versions. The v1.5.2 test package is named **`FireFly-Unlocker-MissPinkElf-v1.5.2.zip`**. If it is not listed, this version has not been published yet. Extract the entire archive into a separate folder outside the game folder.

2. **Launch the game**

   Run the extracted **`FireFly Unlocker.exe`**. Click the **game icon or name** at the top to open the list and choose a game. Click the large number to replace it with your target frame rate, then click **Launch game**. Honkai Impact 3rd accepts valid positive whole numbers such as `300`, `360` or `480`; the other games accept whole numbers from 1 to 240, such as `120`, `144` or `240`.

   *If Windows asks for administrator permission, click “Yes.” The tool needs this permission to apply the frame-rate setting.*

3. **Keep the tool running in the background**

   After detecting that the game has started and applying the frame-rate setting, the tool automatically hides in the system tray, at the bottom right of the taskbar. Its icon may be inside the `^` hidden-icons menu. The disappearing window is normal. Keep the tool running for games other than Honkai Impact 3rd; for Honkai Impact 3rd, you may exit the tool once the settings are saved.

## Select the game path manually

If the tool cannot automatically find the game:

1. Select the game in the main window's **game dropdown**, then click the **gear icon** in the top-right corner.
2. Try **Auto-detect** first. If the game is still not found, click **Select game file**. These settings apply only to the currently selected game.
3. Open the game's installation folder and select the file listed below. **Do not** select a desktop shortcut, the game launcher, or this tool itself.
4. Once the status confirms that the path has been detected or saved, close Settings. Each game's path is saved separately, so you do not need to select it again when switching games.

| Game | File to select | Typical folder |
| --- | --- | --- |
| Honkai Impact 3rd | `BH3.exe` | `Honkai Impact 3rd Game` |
| Honkai: Nexus Anima | `NexusAnima.exe` | `NexusAnima Game` |
| Petit Planet | `PetitPlanet.exe` | `PetitPlanet Game` |
| Honkai: Star Rail | `StarRail.exe` | `Star Rail Game` |
| Genshin Impact | `YuanShen.exe` | `Genshin Impact Game` |

**Switching games:** Exit the game currently being unlocked, then choose another game from the main window's **game dropdown**. The tool uses that game's saved path and frame rate. On first selection, it tries to find the game automatically; if it cannot, select the path manually in Settings. The main window's name, window icon and tray icon update together. A high frame rate saved for Honkai Impact 3rd does not affect the other games' 240 FPS cap. The tool manages one game at a time; switching is temporarily disabled during launch and while the game is running.

## System tray and exiting

| Action | Result |
| --- | --- |
| Successfully launch the game / Click Minimize | Hide the window in the system tray |
| Left-click the tray icon / Right-click → Open | Reopen the main window |
| Right-click the tray icon → Exit / Click `×` in the main window | Exit the tool without closing the game; Honkai Impact 3rd keeps its saved frame rate, while the other games return to their original limit |

## Frequently asked questions

**Q: I set a high frame rate. Why isn't the game reaching it?**

The tool changes the frame-rate limit. Actual FPS depends on graphics card performance, graphics settings, V-Sync and any frame-rate limit set by the graphics driver. The number shown in the tool is your chosen target, not a live FPS reading.

**Q: Can I change the frame rate while the game is running?**

Not currently. The frame-rate field is locked while the game is running. To change it, first exit the game, then enter a new value and launch the game again.

**Q: What should I do if I see “Access denied”?**

Make sure the game is fully closed. Reopen the tool and allow it to run as administrator when Windows asks for permission. If the error persists, hover over the status message at the bottom of the main window to see the specific reason.

**Q: What if the original frame-rate limit is not restored after I exit the tool?**

Honkai Impact 3rd keeps its saved frame rate; this is expected. For the other four games, exiting normally restores the original limit automatically. The tool also attempts to restore it after an unexpected exit. If the limit is still not restored, close the game normally and open it again to reset it.

**Q: How do I restore Honkai Impact 3rd's original settings?**

Before applying a change, the tool backs up the original graphics settings in **`data\registry-backups`** inside the tool's folder. Exit Honkai Impact 3rd and the tool first. Open that folder, find the **`Honkai3-date-time-ID.reg`** file from the time you want to restore, double-click it, and confirm the import when Windows prompts you. This restores the full graphics settings from that backup, including other graphics options. To simply choose a different frame rate, enter a new value in the tool and launch the game again.

## Updating and removing the tool

- **Update:** Exit the game first, then right-click the tray icon and exit the old tool. Extract the new ZIP into the existing folder and replace the old files. Keep the existing `data` folder to retain your frame rates, paths and backups. A single game path saved by an older version is automatically assigned to the matching game. If you use a new folder, you will need to set the paths again. The tool does not update automatically.
- **Remove:** This is a portable app with no uninstaller required. Exit both the game and the tool normally, then delete the tool's entire folder. Deleting the tool does not restore Honkai Impact 3rd's settings. If you want to restore them, import a backup as described above before deleting the folder.

## Reporting problems

If you encounter an error or a compatibility issue, please report it in this repository's **[Issues](https://github.com/Elysia-1111/NexusAnima-FPS-unlocker/issues)**. Include the **tool version, game version and Windows version**, along with a **screenshot of the error message**. Hide any personal information before sharing the screenshot.
