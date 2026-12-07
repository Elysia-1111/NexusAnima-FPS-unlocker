using System;
using System.Globalization;
using System.Threading;

namespace NexusAnima240
{
    internal static class Strings
    {
        // The Windows display language and regional number/date formats are independent.
        // All Chinese locales (including Traditional Chinese) share the Simplified Chinese UI.
        internal static bool Chinese { get { return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="zh"; } }
        internal static void Initialize()
        {
            Thread.CurrentThread.CurrentUICulture=CultureInfo.GetCultureInfo(Chinese?"zh-CN":"en-US");
        }
        internal static string FontFamily { get { return Chinese?"Microsoft YaHei UI":"Segoe UI"; } }

        // Main window
        internal static string Settings { get { return Chinese ? "设置" : "Settings"; } }
        internal static string Close { get { return Chinese ? "关闭" : "Close"; } }
        internal static string Minimize { get { return Chinese ? "最小化" : "Minimize"; } }
        internal static string SetGamePath { get { return Chinese ? "设置游戏路径" : "Set game path"; } }
        internal static string MinimizeToTray { get { return Chinese ? "最小化到托盘" : "Minimize to tray"; } }
        internal static string SwitchGame { get { return Chinese ? "切换游戏" : "Switch games"; } }
        internal static string SelectGame { get { return Chinese ? "选择游戏" : "Select a game"; } }
        internal static string SelectedGame(string game)
        { return String.Format(Chinese ? "选择游戏，当前为{0}" : "Select a game. Currently selected: {0}",game); }
        internal static string PickerHelp { get { return Chinese ? "按空格展开游戏列表，使用方向键切换游戏" : "Press Space to open the game list. Use the arrow keys to switch games."; } }
        internal static string TargetFps { get { return Chinese ? "目标帧率" : "Target frame rate"; } }
        internal static string UncappedHint { get { return Chinese ? "输入正整数，不设上限" : "Any positive whole number"; } }
        internal static string CappedHint { get { return Chinese ? "输入 1–240 之间的整数" : "Whole numbers from 1 to 240"; } }
        internal static string UncappedError { get { return Chinese ? "请输入有效的正整数" : "Enter a positive whole number"; } }
        internal static string CappedError { get { return Chinese ? "请输入 1–240 之间的整数" : "Enter a whole number from 1 to 240"; } }
        internal static string Launch { get { return Chinese ? "启动游戏" : "Launch game"; } }
        internal static string Starting { get { return Chinese ? "正在启动…" : "Launching…"; } }
        internal static string Preparing { get { return Chinese ? "正在准备游戏…" : "Preparing game…"; } }
        internal static string Running { get { return Chinese ? "游戏运行中" : "Game running"; } }
        internal static string ExitAndKeep { get { return Chinese ? "退出工具 · 保留崩坏3帧率设置" : "Exit and keep the saved frame rate"; } }
        internal static string ExitAndRestore { get { return Chinese ? "关闭并恢复游戏帧率" : "Exit and restore the original frame rate"; } }
        internal static string AutoHide { get { return Chinese ? "启动后自动收起到托盘" : "Minimizes to the tray after launch"; } }
        internal static string MissingGame(string file)
        { return String.Format(Chinese ? "未找到游戏，请在设置中选择 {0}" : "Game not found. Select {0} in Settings.",file); }
        internal static string SwitchFailed { get { return Chinese ? "切换失败，请悬停查看原因" : "Couldn’t switch games. Hover for details."; } }
        internal static string ExitFirst(string game)
        { return String.Format(Chinese ? "请先退出{0}，再从这里启动" : "Close {0} first, then launch it here.",game); }
        internal static string ElevationCanceled { get { return Chinese ? "已取消管理员确认" : "Administrator request canceled"; } }
        internal static string VersionMismatch { get { return Chinese ? "游戏版本不匹配，请更新工具" : "Unsupported game version. Update FireFly Unlocker."; } }
        internal static string AccessDenied { get { return Chinese ? "游戏访问被拒绝，请退出游戏后重试" : "Access denied. Close the game and try again."; } }
        internal static string LaunchFailed { get { return Chinese ? "启动失败，请悬停查看原因" : "Launch failed. Hover for details."; } }
        internal static string GameClosedSaved { get { return Chinese ? "游戏已退出，帧率设置已保留" : "Game closed. Frame rate saved."; } }
        internal static string GameClosed { get { return Chinese ? "游戏已退出" : "Game closed"; } }
        internal static string UnlockStopped { get { return Chinese ? "解锁已停止，请悬停查看原因" : "Unlocking stopped. Hover for details."; } }
        internal static string FrameRateSaved { get { return Chinese ? "帧率设置已保存" : "Frame rate saved"; } }
        internal static string RestoreOnExit { get { return Chinese ? "退出工具后恢复原帧率" : "Exiting the tool restores the original frame rate"; } }
        internal static string RestoreWarning { get { return Chinese ? "恢复帧率未完成，请正常退出并重新打开游戏。" : "The frame rate could not be restored. Close the game normally and reopen it."; } }

        // Settings and tray
        internal static string GameFound { get { return Chinese ? "已找到游戏" : "Game found"; } }
        internal static string GameNotFound { get { return Chinese ? "未找到游戏" : "Game not found"; } }
        internal static string GamePath { get { return Chinese ? "游戏路径" : "Game path"; } }
        internal static string PathPlaceholder(string file)
        { return String.Format(Chinese ? "请选择安装目录中的 {0}" : "Select {0} in the game folder.",file); }
        internal static string Detect { get { return Chinese ? "自动识别" : "Auto-detect"; } }
        internal static string Browse { get { return Chinese ? "选择游戏文件" : "Select game file"; } }
        internal static string SelectFile(string file)
        { return String.Format(Chinese ? "请选择 {0}" : "Select {0}",file); }
        internal static string FileDialog(string file)
        { return String.Format(Chinese ? "选择 {0}" : "Select {0}",file); }
        internal static string PathSaved { get { return Chinese ? "路径已保存" : "Path saved"; } }
        internal static string PathSaveFailed { get { return Chinese ? "路径保存失败" : "Couldn’t save path"; } }
        internal static string Developer { get { return Chinese ? "开发者" : "Developer"; } }
        internal static string OpenTool { get { return Chinese ? "打开工具" : "Open"; } }
        internal static string Exit { get { return Chinese ? "退出" : "Exit"; } }

        // Game profiles and command-line validation
        internal static string UnsupportedGame { get { return Chinese ? "不支持的游戏。" : "Unsupported game."; } }
        internal static string WrongExecutable(string file,string game)
        { return String.Format(Chinese ? "请选择{1}的 {0}。" : "Select {0} for {1}.",file,game); }
        internal static string FrameRange { get { return Chinese ? "帧率必须是 1–240 之间的整数。" : "The frame rate must be a whole number from 1 to 240."; } }
        internal static string MissingArgument(string option)
        { return String.Format(Chinese ? "{0} 缺少参数。" : "Missing value for {0}.",option); }
        internal static string TestDuration { get { return Chinese ? "测试持续时间须为 1–600 秒。" : "The test must run for 1 to 600 seconds."; } }
        internal static string TestEndError(string detail)
        { return String.Format(Chinese ? "结束验证时：{0}" : "Error finishing the test. {0}",detail); }
        internal static string InvalidRegistryProfile { get { return Chinese ? "内置崩坏3设置格式异常。" : "The built-in Honkai Impact 3rd settings are invalid."; } }
        internal static string UnknownMode { get { return Chinese ? "未知的帧率设置方式。" : "Unknown frame rate setting method."; } }
        internal static string InvalidProfile { get { return Chinese ? "内置游戏适配数据格式异常。" : "The built-in game profile is invalid."; } }
        internal static string InvalidSignatureData { get { return Chinese ? "内置引擎特征格式异常。" : "The built-in engine signature data is invalid."; } }
        internal static string InvalidAddress { get { return Chinese ? "内置帧率地址校验失败。" : "The built-in frame rate address failed validation."; } }
        internal static string SelectBH3 { get { return Chinese ? "请选择崩坏3安装文件夹内的 BH3.exe。" : "Select BH3.exe in the Honkai Impact 3rd installation folder."; } }
        internal static string WrongBuild(string game,string version)
        { return String.Format(Chinese ? "{0}游戏可执行文件指纹不匹配，已拒绝启动。当前适配安装版本为 {1}。" : "The {0} executable does not match the supported version ({1}). Launch canceled.",game,version); }
        internal static string InvalidVersionData { get { return Chinese ? "内置游戏版本校验信息不一致。" : "The built-in game version data is inconsistent."; } }
        internal static string WrongEngine(string game,string version)
        { return String.Format(Chinese ? "{0}游戏引擎版本不匹配。当前适配安装版本为 {1}，请等待工具适配。" : "The engine for {0} does not match the supported version ({1}). Please wait for an update.",game,version); }
        internal static string WrongSignature { get { return Chinese ? "内存中的引擎特征不匹配，已拒绝修改。" : "The game engine signature did not match. No changes were made."; } }
        internal static string MissingProfiles { get { return Chinese ? "缺少内置游戏适配数据。" : "The built-in game profiles are missing."; } }
        internal static string NoProfiles { get { return Chinese ? "没有可用的游戏适配。" : "No game profiles are available."; } }
        internal static string DuplicateProfile { get { return Chinese ? "游戏适配名称重复。" : "Duplicate game profile name."; } }
        internal static string InvalidSignature { get { return Chinese ? "无效的引擎特征。" : "Invalid engine signature."; } }

        // Honkai Impact 3rd settings
        internal static string EmptyGraphics { get { return Chinese ? "崩坏3画面设置为空或格式异常。" : "Honkai Impact 3rd graphics settings are empty or invalid."; } }
        internal static string NoFrameFields { get { return Chinese ? "未找到崩坏3的战斗和非战斗帧率设置。请先正常打开游戏、保存画面设置，再退出游戏。" : "Honkai Impact 3rd frame rate settings were not found. Open the game normally, save the graphics settings, then close the game."; } }
        internal static string DuplicateFrameFields { get { return Chinese ? "崩坏3帧率字段重复，已拒绝修改。" : "Duplicate Honkai Impact 3rd frame rate fields. No changes were made."; } }
        internal static string BadFrameNumber { get { return Chinese ? "崩坏3帧率数值格式不受支持。" : "Unsupported Honkai Impact 3rd frame rate format."; } }
        internal static string BadGraphicsFormat { get { return Chinese ? "崩坏3画面设置格式不受支持。" : "Unsupported Honkai Impact 3rd graphics settings format."; } }
        internal static string NoGraphics { get { return Chinese ? "未找到崩坏3画面设置。请先正常打开游戏、保存画面设置，再退出游戏。" : "Honkai Impact 3rd graphics settings were not found. Open the game normally, save the graphics settings, then close the game."; } }
        internal static string UnsupportedGraphics { get { return Chinese ? "崩坏3画面设置格式不受支持，已保留原设置。" : "Unsupported Honkai Impact 3rd graphics settings format. Original settings preserved."; } }
        internal static string GraphicsChanged { get { return Chinese ? "崩坏3设置已被其他程序更改，请重试。" : "Another program changed Honkai Impact 3rd settings. Try again."; } }
        internal static string GraphicsCheckFailed { get { return Chinese ? "崩坏3帧率设置写入后校验失败。" : "Could not verify the saved Honkai Impact 3rd frame rate."; } }
        internal static string UseBackup(string path)
        { return String.Format(Chinese ? "恢复崩坏3设置失败，请使用备份文件 {0}" : "Could not restore Honkai Impact 3rd settings. Use the backup at {0}.",path); }

        // Launch and recovery
        internal static string InvalidOriginal(object value)
        { return String.Format(Chinese ? "原始帧率值异常，已拒绝修改（{0}）。" : "Unexpected original frame rate ({0}). No changes were made.",value); }
        internal static string InvalidCurrent(object value)
        { return String.Format(Chinese ? "运行中的帧率值异常，已停止（{0}）。" : "Unexpected frame rate ({0}). Unlocking stopped.",value); }
        internal static string NoRestoreNeeded { get { return Chinese ? "未修改帧率，无需恢复。" : "The frame rate was unchanged. No restore needed."; } }
        internal static string Restored(object value)
        { return String.Format(Chinese ? "已恢复游戏帧率 {0}。" : "Game frame rate restored to {0}.",value); }
        internal static string AlreadyRestored { get { return Chinese ? "游戏已恢复原始帧率。" : "The game has restored its original frame rate."; } }
        internal static string RestoreInvalid { get { return Chinese ? "恢复时发现异常值，已保留恢复记录；重启游戏可清除临时修改。" : "An unexpected value was found during restore. The recovery record was kept. Restart the game to clear temporary changes."; } }
        internal static string KeptCurrent(object value)
        { return String.Format(Chinese ? "游戏已自行改为 {0}，保留游戏当前设置。" : "The game changed the frame rate to {0}. Its current setting was kept.",value); }
        internal static string AlreadyUnlocking { get { return Chinese ? "另一个解锁实例正在运行，请先停止它。" : "Another unlocker is already running. Close it first."; } }
        internal static string ProcessMissing(string file)
        { return String.Format(Chinese ? "未发现 {0}。" : "Could not find {0}.",file); }
        internal static string ManyGames { get { return Chinese ? "发现多个游戏进程，请只保留一个游戏实例。" : "Multiple game processes were found. Keep only one instance open."; } }
        internal static string ChooseMatchingGame { get { return Chinese ? "请选择主界面所选游戏的可执行文件。" : "Choose the executable for the game selected in the main window."; } }
        internal static string AlreadyRunning(string game)
        { return String.Format(Chinese ? "请先从游戏内正常退出《{0}》，再由本工具启动。当前游戏不会被强制关闭。" : "Exit {0} normally, then launch it here. The tool will not force the game to close.",game); }
        internal static string SavingBH3 { get { return Chinese ? "正在保存崩坏3帧率设置…" : "Saving Honkai Impact 3rd frame rate…"; } }
        internal static string LaunchBH3Error { get { return Chinese ? "启动崩坏3失败" : "Could not launch Honkai Impact 3rd"; } }
        internal static string LaunchGameError { get { return Chinese ? "启动游戏失败" : "Could not launch the game"; } }
        internal static string PreparingModule { get { return Chinese ? "正在准备帧率模块…" : "Preparing the frame rate module…"; } }
        internal static string WaitingEngine { get { return Chinese ? "游戏已启动，等待引擎准备就绪…" : "Game launched. Waiting for the engine…"; } }
        internal static string ClosedAtLaunch { get { return Chinese ? "游戏在初始化阶段已退出。" : "The game closed during startup."; } }
        internal static string ResumeError { get { return Chinese ? "继续启动游戏失败" : "Could not resume game startup"; } }
        internal static string GameStateError { get { return Chinese ? "无法确认游戏运行状态" : "Could not check the game status"; } }
        internal static string GameExited { get { return Chinese ? "游戏已退出。" : "The game has closed."; } }
        internal static string RelaunchRequired { get { return Chinese ? "请正常退出游戏后，再选择新的帧率启动。" : "Exit the game normally, then select a new frame rate and launch it again."; } }
        internal static string UnlockEnded { get { return Chinese ? "游戏已退出，已停止解锁。" : "The game has closed. Unlocking stopped."; } }
        internal static string NotEnabled { get { return Chinese ? "未启用。" : "Not enabled."; } }
        internal static string KeptBH3(string path)
        { return String.Format(Chinese ? "崩坏3帧率设置已保留。原设置备份位于 {0}" : "Honkai Impact 3rd frame rate saved. Original settings backed up at {0}.",path); }
        internal static string RestoreUnconfirmed { get { return Chinese ? "帧率模块未确认恢复完成，当前帧率状态无法确认。" : "The module did not confirm restoration. The current frame rate is unknown."; } }
        internal static string KeptNewFps { get { return Chinese ? "保留游戏后来选择的帧率设置。" : "The frame rate subsequently selected by the game was kept."; } }
        internal static string TemporaryCleared { get { return Chinese ? "游戏进程已退出，临时修改已随进程清除。" : "The game closed and temporary changes were cleared."; } }
        internal static string RestoreFailed(string detail)
        { return String.Format(Chinese ? "恢复未完成。{0} 请重启游戏以恢复默认状态。" : "Restore incomplete. {0} Restart the game to restore default settings.",detail); }

        // Windows and frame rate diagnostics
        internal static string WindowsError(string operation,int code)
        { return String.Format(Chinese ? "{0}（Windows 错误 {1}）" : "{0} (Windows error {1})",operation,code); }
        internal static string ReadPathError { get { return Chinese ? "读取游戏路径失败" : "Could not read the game path"; } }
        internal static string ReadProcessIdError { get { return Chinese ? "读取进程标识失败" : "Could not read the process identity"; } }
        internal static string ReadMapError { get { return Chinese ? "读取进程内存映射失败" : "Could not read the process memory map"; } }
        internal static string MapBoundsError { get { return Chinese ? "进程内存映射边界异常。" : "Invalid process memory map bounds."; } }
        internal static string DuplicateEngine { get { return Chinese ? "发现多个同名引擎模块，已停止。" : "Multiple engine modules with the same name were found."; } }
        internal static string ModuleLimit { get { return Chinese ? "模块列表超出边界，已停止。" : "The module list exceeded its limit."; } }
        internal static string EngineNotUnique { get { return Chinese ? "游戏引擎模块不唯一。" : "More than one game engine module was found."; } }
        internal static string ReadFpsError { get { return Chinese ? "读取帧率内存失败" : "Could not read the frame rate from memory"; } }
        internal static string ReadFpsPartial { get { return Chinese ? "读取帧率内存不完整，已停止本次操作。" : "The frame rate could not be read in full. Operation stopped."; } }
        internal static string InspectPageError { get { return Chinese ? "无法检查内存页" : "Could not inspect the memory page"; } }
        internal static string NotWritable { get { return Chinese ? "帧率地址不在可写数据页，已停止。" : "The frame rate address is not writable. Operation stopped."; } }
        internal static string WriteFpsError { get { return Chinese ? "写入帧率失败" : "Could not write the frame rate"; } }
        internal static string WriteFpsPartial { get { return Chinese ? "写入帧率不完整，已保留恢复记录。" : "The frame rate was only partially written. The recovery record was kept."; } }
        internal static string WriteMismatch { get { return Chinese ? "帧率写入回读不一致，已停止。" : "The frame rate did not match after writing. Operation stopped."; } }

        // Module startup and monitoring
        internal static string MissingModule { get { return Chinese ? "缺少内置帧率模块，请重新下载完整工具。" : "The frame rate module is missing. Download the full tool again."; } }
        internal static string InvalidModule { get { return Chinese ? "帧率模块校验失败，已拒绝加载。" : "The frame rate module failed verification and was not loaded."; } }
        internal static string ReadFunctionError { get { return Chinese ? "读取系统函数信息失败" : "Could not read system function information"; } }
        internal static string ReadSystemModuleError { get { return Chinese ? "读取系统模块信息失败" : "Could not read system module information"; } }
        internal static string SystemModuleNotReady { get { return Chinese ? "游戏系统模块尚未就绪。" : "The game’s system module is not ready."; } }
        internal static string MissingBootstrap { get { return Chinese ? "缺少内置启动模块。" : "The startup module is missing."; } }
        internal static string InvalidBootstrap { get { return Chinese ? "内置启动模块格式异常。" : "The startup module format is invalid."; } }
        internal static string PrepareBootstrapError { get { return Chinese ? "无法准备启动模块" : "Could not prepare the startup module"; } }
        internal static string WriteParametersError { get { return Chinese ? "启动模块参数写入失败" : "Could not write startup module parameters"; } }
        internal static string WriteBootstrapError { get { return Chinese ? "启动模块写入失败" : "Could not write the startup module"; } }
        internal static string InitBootstrapError { get { return Chinese ? "启动模块初始化失败" : "Could not initialize the startup module"; } }
        internal static string StartThreadError { get { return Chinese ? "启动模块线程创建失败" : "Could not create the startup module thread"; } }
        internal static string PrepareDenied { get { return Chinese ? "游戏未允许准备启动模块" : "The game did not allow the startup module to be prepared"; } }
        internal static string BootstrapError(object code)
        { return String.Format(Chinese ? "启动模块返回错误 0x{0}。" : "The startup module returned error 0x{0}.",code); }
        internal static string BootstrapTimeout { get { return Chinese ? "启动模块未能及时加载。" : "The startup module timed out while loading."; } }
        internal static string WaitCanceled { get { return Chinese ? "已取消等待；游戏继续正常运行。" : "Wait canceled. The game will keep running."; } }
        internal static string ModuleInitError(object code)
        { return String.Format(Chinese ? "帧率模块未能初始化，代码 {0}。" : "Could not initialize the frame rate module (code {0}).",code); }
        internal static string EngineTimeout { get { return Chinese ? "等待游戏引擎超时。" : "Timed out waiting for the game engine."; } }
        internal static string PreparePathError { get { return Chinese ? "无法准备帧率模块路径" : "Could not prepare the frame rate module path"; } }
        internal static string SendPathError { get { return Chinese ? "无法传入帧率模块路径" : "Could not pass the frame rate module path"; } }
        internal static string PartialPath { get { return Chinese ? "帧率模块路径写入不完整。" : "The frame rate module path was only partially written."; } }
        internal static string LoadDenied { get { return Chinese ? "游戏未允许加载帧率模块" : "The game did not allow the frame rate module to load"; } }
        internal static string ModuleTimeout { get { return Chinese ? "等待帧率模块加载超时。" : "Timed out waiting for the frame rate module to load."; } }
        internal static string ModuleNotLoaded { get { return Chinese ? "帧率模块未加载成功，游戏继续正常运行。" : "The frame rate module did not load. The game will keep running."; } }
        internal static string ReadModuleError { get { return Chinese ? "读取内置模块信息失败" : "Could not read the built-in module information"; } }
        internal static string MissingEntryPoint { get { return Chinese ? "帧率模块入口不存在。" : "The frame rate module entry point is missing."; } }
        internal static string StartModuleDenied { get { return Chinese ? "游戏未允许启动帧率模块" : "The game did not allow the frame rate module to start"; } }
        internal static string ModuleStopped(object code)
        { return String.Format(Chinese ? "帧率模块停止，校验代码 {0}。" : "The frame rate module stopped (verification code {0}).",code); }
        internal static string ModuleExited(object code)
        { return String.Format(Chinese ? "帧率模块已退出，代码 {0}。" : "The frame rate module exited (code {0}).",code); }
        internal static string ModuleNoResponse { get { return Chinese ? "帧率模块未及时响应。" : "The frame rate module did not respond in time."; } }
        internal static string MaintainStopped(object state,object code)
        { return String.Format(Chinese ? "帧率维持已停止，模块状态 {0}，代码 {1}。" : "Frame rate control stopped (module state {0}, code {1}).",state,code); }
        internal static string ModuleHung { get { return Chinese ? "帧率模块失去响应，已请求恢复。" : "The frame rate module stopped responding. A restore was requested."; } }
    }
}
