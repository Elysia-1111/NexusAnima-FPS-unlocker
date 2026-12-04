# FPS Unlocker · Genshin Impact / Star Rail / Nexus Anima / Petit Planet

[简体中文](README.md)

PC games still locked to 60 FPS in 2026? A small tool for raising the frame-rate limit in the Windows versions of **Genshin Impact**, **Honkai: Star Rail**, **Honkai: Nexus Anima** and **Petit Planet**, developed by **MissPinkElf**.

Set a custom limit of **1–240 FPS** (default: **240**) and switch games using the dropdown in the main window. The tool saves each game's path separately and remembers your last selected game and frame rate. The name and icons update to match your selection. After the game starts, it hides in the system tray and maintains your chosen frame rate in the background. Exiting the tool normally restores the game's original frame-rate setting.

> **Before you begin (please read):**
>
> - **The game must be closed first:** Fully exit the game, then launch it through this tool. The tool cannot take over a game that is already running.
> - **Version compatibility:** Only the Windows installation packages listed below are supported. Updating a game or using another package may cause a “Version mismatch” message. The new Genshin Impact and Star Rail support is pending in-game testing; actual unlocking results have not yet been verified.
> - **System requirements:** Verified on **64-bit Windows 11**; requires **.NET Framework 4.8.1**. If the tool shows an error or does not open, first [download .NET Framework 4.8.1 Runtime from Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481) and install it. You do not need the Developer Pack.

## Supported versions

| Game | Installation version | Verification status |
| --- | --- | --- |
| Honkai: Nexus Anima | 0.75.0 (third playtest package) | Verified in the game |
| Petit Planet | 1.0.0 | Verified in the game |
| Honkai: Star Rail (mainland China client) | 4.7.0 | Installation files matched and local tests passed; in-game testing pending |
| Genshin Impact (mainland China client) | 7.2.0 | Installation files matched and local tests passed; in-game testing pending |

The new Genshin Impact and Star Rail integrations have passed local program tests, but their frame-rate behavior in actual gameplay has not yet been verified. International client packages are not included in this release.

## Quick start

1. **Download and extract**

   Check the repository's **[Releases](https://github.com/Elysia-1111/NexusAnima-FPS-unlocker/releases)** page for published versions. The v1.4 test package is named **`NexusAnimaFPS-MissPinkElf-v1.4.zip`**. If it is not listed, this version has not been published yet. Extract the entire archive into a separate folder outside the game folder.

2. **Launch the game**

   Run the extracted **`NexusAnimaFPS.exe`**. Select the game you want to play from the **游戏 (Game) dropdown**. Enter a target frame rate (a whole number from 1 to 240, such as `120`, `144` or `240`), and click **启动游戏 (Launch game)**.

   *If Windows asks for administrator permission, click “Yes.” The tool needs this permission to apply the frame-rate setting.*

3. **Keep the tool running in the background**

   After detecting that the game has started and applying the frame-rate setting, the tool automatically hides in the system tray, at the bottom right of the taskbar. Its icon may be inside the `^` hidden-icons menu. The disappearing window is normal; keep the tool running in the background.

## Select the game path manually

If the tool cannot automatically find the game:

1. Select the game in the main window's **游戏 (Game) dropdown**, then click the **gear icon** in the top-right corner.
2. Try **自动识别 (Auto-detect)** first. If the game is still not found, click **选择游戏文件 (Select game file)**. These settings apply only to the currently selected game.
3. Open the game's installation folder and select the file listed below. **Do not** select a desktop shortcut, the game launcher, or this tool itself.
4. Once the status confirms that the path has been detected or saved, close Settings. Each game's path is saved separately, so you do not need to select it again when switching games.

| Game | File to select | Typical folder |
| --- | --- | --- |
| Honkai: Nexus Anima | `NexusAnima.exe` | `NexusAnima Game` |
| Petit Planet | `PetitPlanet.exe` | `PetitPlanet Game` |
| Honkai: Star Rail | `StarRail.exe` | `Star Rail Game` |
| Genshin Impact | `YuanShen.exe` | `Genshin Impact Game` |

**Switching games:** Exit the game currently being unlocked, then choose another game from the main window's **游戏 (Game) dropdown**. The tool uses that game's saved path. On first selection, it tries to find the game automatically; if it cannot, select the path manually in Settings. The main window's name, window icon and tray icon update together. All four games support a limit of 1–240 FPS. The tool unlocks one game at a time; switching is temporarily disabled during launch and while the game is running.

## System tray and exiting

| Action | Result |
| --- | --- |
| Successfully launch the game / Click Minimize | Hide the window in the system tray and continue maintaining the frame-rate setting in the background |
| Left-click the tray icon / Right-click → 打开工具 (Open tool) | Reopen the main window |
| Right-click the tray icon → 退出 (Exit) / Click `×` in the main window | Exit the tool and restore the game's original frame-rate limit without closing the game |

## Frequently asked questions

**Q: I set 240 FPS. Why isn't the game reaching it?**

The tool changes the frame-rate limit. Actual FPS depends on graphics card performance, graphics settings, V-Sync and any frame-rate limit set by the graphics driver. The number shown in the tool is your chosen target, not a live FPS reading.

**Q: Can I change the frame rate while the game is running?**

Not currently. The frame-rate field is locked while the game is running. To change it, first exit the game, then enter a new value and launch the game again.

**Q: What should I do if I see “游戏访问被拒绝” (Game access denied)?**

Make sure the game is fully closed. Reopen the tool and allow it to run as administrator when Windows asks for permission. If the error persists, hover over the status message at the bottom of the main window to see the specific reason.

**Q: What if the original frame-rate limit is not restored after I exit the tool?**

Exiting normally restores the original limit automatically. The tool also attempts to restore it after an unexpected exit. If the limit is still not restored, close the game normally and open it again to reset it.

## Updating and removing the tool

- **Update:** Exit the game first, then right-click the tray icon and exit the old tool. Extract the new ZIP into the existing folder and replace the old files. Keep the existing `data` folder to retain your frame rate and paths. A single game path saved by an older version is automatically assigned to the matching game. If you use a new folder, you will need to set the paths again. The tool does not update automatically.
- **Remove:** This is a portable app with no uninstaller required. Exit both the game and the tool normally, then delete the tool's entire folder.

## Reporting problems

If you encounter an error or a compatibility issue, please report it in this repository's **[Issues](https://github.com/Elysia-1111/NexusAnima-FPS-unlocker/issues)**. Include the **tool version, game version and Windows version**, along with a **screenshot of the error message**. Hide any personal information before sharing the screenshot.
