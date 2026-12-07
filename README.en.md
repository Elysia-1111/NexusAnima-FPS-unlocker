# FireFly Unlocker · Honkai Impact 3rd / Genshin Impact / Star Rail / Petit Planet / Nexus Anima

[简体中文](README.md)

PC games still capped at 60 FPS in 2026?

**FireFly Unlocker** (formerly “Honkai: Nexus Anima FPS Unlocker”) is a small Windows utility by MissPinkElf. Click the game icon or name at the top of the window to switch between five games. Each game remembers its own installation path and frame rate, so you only have to enter them once.

> **Three things to know before you start**
>
> - **Close the game completely**, then launch it through FireFly Unlocker. The tool can’t change the frame rate of a game that’s already running.
> - **Only the mainland China clients and versions listed below are supported.** International clients aren’t supported yet. If you see “Unsupported game version” after a major game update, wait for an updated version of the tool.
> - Tested on **64-bit Windows 11**. The tool requires **.NET Framework 4.8.1**. If it won’t open, [download and install the runtime from Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/thank-you/net481-web-installer). You don’t need the Developer Pack.

## How to use it

1. **Download and extract the ZIP.** Go to [Releases](https://github.com/Elysia-1111/NexusAnima-FPS-unlocker/releases/latest) and download `FireFly-Unlocker-MissPinkElf-v1.5.2.zip` under **Assets**. Extract it to a separate folder **outside the game folder**.
2. **Choose a game and set the frame rate.** Open `FireFly Unlocker.exe`, click the icon or name at the top to select a game, then click the large number in the middle to enter your target FPS. The default is `240`. Whole numbers like `120`, `144` and `165` work too.
3. **Launch the game.** Click **Launch game** and choose **Yes** if Windows asks for administrator permission. Once the game starts, the tool minimizes to the system tray at the bottom right of the taskbar. If the window disappears, it’s still running.

> **Upgrading from v1.2?** Close the game and the old tool first. Extract the new ZIP into the same folder and keep the `data` folder to carry over your saved path and frame rate. Use `FireFly Unlocker.exe` from now on. Retire the old `NexusAnimaFPS.exe` and update any desktop shortcuts.

**Running in the background and exiting**

Click the tray icon to reopen the window. If the icon is hidden, click `^` to find it. Clicking `×` in the main window or right-clicking the tray icon and choosing **Exit** leaves the game running. What happens to the frame rate depends on the game.

- **Honkai Impact 3rd** accepts any positive whole number with no extra cap. The tool sets both combat and non-combat frame rates and backs up the original settings first. **The new frame rate stays in effect after you exit the tool.**
- **Genshin Impact / Star Rail / Petit Planet / Nexus Anima** support **1–240 FPS**. Keep the tool running in the background while you play. Exiting it normally restores the original frame-rate limit.

## Supported games and versions

| Game | Supported version | FPS range | Game file to select | Test status |
| --- | --- | --- | --- | --- |
| Honkai Impact 3rd (mainland China) | 9.2.0 | Any positive whole number, no extra cap | `BH3.exe` | Local tests passed. In-game testing pending |
| Genshin Impact (mainland China) | 7.2.0 | 1–240 FPS | `YuanShen.exe` | Local tests passed. In-game testing pending |
| Honkai: Star Rail (mainland China) | 4.7.0 | 1–240 FPS | `StarRail.exe` | Local tests passed. In-game testing pending |
| Petit Planet | 1.0.0 | 1–240 FPS | `PetitPlanet.exe` | Verified in-game |
| Honkai: Nexus Anima | 0.75.2 (third playtest build) | 1–240 FPS | `NexusAnima.exe` | Verified in-game |

> All five games have passed local tests. If something goes wrong, please let us know.

## Can’t find the game?

The tool looks for the installation automatically. If you see “Game not found,” you can select it yourself.

1. Select the game in the main window and click the gear icon in the top right to open Settings.
2. Try **Auto-detect** first. If that doesn’t work, click **Select game file**, open the game’s installation folder and choose the `.exe` listed above. For Genshin Impact, for example, select `YuanShen.exe`. **Don’t select** a desktop shortcut, the miHoYo launcher or FireFly Unlocker itself.
3. Close Settings when you see “Game found” or “Path saved.” The tool remembers that path when you switch games.

## Frequently asked questions

**Can I get banned?**

So far, there are no known cases of a ban in a miHoYo game solely for unlocking the frame rate.

**I set 240 FPS. Why isn’t the game reaching it?**

The tool raises the frame-rate limit. Your actual FPS depends on your hardware, graphics settings, V-Sync and any frame-rate cap set in your graphics driver. The number in the main window shows the target you entered. It doesn’t measure live FPS.

**Why is there a 240 FPS cap?**

For these types of games, 240 FPS is already more than enough. Higher frame rates often serve purposes beyond improving the gameplay experience, so the tool keeps this limit for the four capped games.

**Can I change the frame rate or switch games while playing?**

No. Exit the game normally, reopen the tool from the system tray, make your changes and click **Launch game** again.

**What if I see “Access denied”?**

Make sure the game is fully closed. Launch it through the tool and approve the administrator prompt. If the error persists, hover over the status message at the bottom of the window for details.

**What if the original frame rate doesn’t come back after I exit the tool?**

For games other than Honkai Impact 3rd, exiting the tool normally restores the original limit. The tool also tries to restore it after a crash. If the limit still hasn’t reset, close the game normally and reopen it.

**What if the tool can’t find my Honkai Impact 3rd graphics settings?**

Open Honkai Impact 3rd the usual way and save your graphics settings once in the game. Close it completely, then launch it through FireFly Unlocker.

**How do I restore my original Honkai Impact 3rd graphics settings?**

To change just the frame rate, enter a new value in the tool and launch the game again. For a full restore, the tool saves a backup named `Honkai3-date-time-ID.reg` in `data\registry-backups` before each change. Close the game and the tool, double-click the backup with the date and time you want, then confirm the import. **This also restores the other graphics options to their values at the time of the backup.**

**Why is the interface in English?**

The tool follows your Windows display language. Both Simplified and Traditional Chinese settings use the Simplified Chinese interface. All other display languages use English. After changing your Windows display language, exit the tool from the tray and reopen it.

## Updates, removal and feedback

- **Updates** are manual. Close the game and the tool, extract the new ZIP into the same folder and keep the `data` folder to preserve your paths, frame rates and backups.
- **To remove the tool**, close it and the game, then delete the tool folder. This also deletes the backups. If you want your original Honkai Impact 3rd settings back, import the backup first.
- **To report a problem**, open an [issue](https://github.com/Elysia-1111/NexusAnima-FPS-unlocker/issues). Include the **tool version, game name and version, Windows version and a screenshot of the error**. Hide any personal information before posting.
