using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Win32;

namespace NexusAnima240
{
    [DataContract] internal sealed class AppSettings
    {
        [DataMember] public string GamePath="";
        [DataMember] public int FrameRate=240;
        [DataMember] public string SelectedGameId="";
        [DataMember] public Dictionary<string,string> GamePaths=new Dictionary<string,string>();
        [DataMember] public Dictionary<string,int> GameFrameRates=new Dictionary<string,int>();
        internal GameProfile SelectedGame { get { return Profile.All.FirstOrDefault(p=>p.Id==SelectedGameId) ?? Profile.All[0]; } }
        internal static string FilePath { get { return Path.Combine(Files.DataDir,"settings.json"); } }
        internal static AppSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var value=Files.Load<AppSettings>(FilePath);
                    value.Normalize();
                    return value;
                }
            }
            catch (Exception e) { Files.Log("Settings load: "+e.Message); }
            var fresh=new AppSettings();fresh.Normalize();return fresh;
        }
        private void Normalize()
        {
            if(GamePaths==null)GamePaths=new Dictionary<string,string>();
            foreach(var game in Profile.All)
            {
                string path;
                if(GamePaths.TryGetValue(game.Id,out path) && Profile.ForExecutable(path)!=game)GamePaths.Remove(game.Id);
            }
            // Keep the old single path, even if that installation is temporarily unavailable.
            var legacy=Profile.ForExecutable(GamePath);
            if(legacy!=null && !GamePaths.ContainsKey(legacy.Id))GamePaths[legacy.Id]=GamePath;
            if(!Profile.All.Any(p=>p.Id==SelectedGameId))
            {
                if(legacy!=null)SelectedGameId=legacy.Id;
                else
                {
                    string detected=GameLocator.Detect();
                    var game=Profile.ForExecutable(detected) ?? Profile.All[0];
                    SelectedGameId=game.Id;
                    if(detected!=null && !GamePaths.ContainsKey(game.Id))GamePaths[game.Id]=detected;
                }
            }
            string saved;GamePath=GamePaths.TryGetValue(SelectedGameId,out saved)?saved:"";
            if(GameFrameRates==null)GameFrameRates=new Dictionary<string,int>();
            foreach(var game in Profile.All)
            {
                int value;
                if(!GameFrameRates.TryGetValue(game.Id,out value) || !game.AcceptsTarget(value))
                    GameFrameRates[game.Id]=game.AcceptsTarget(FrameRate)?FrameRate:240;
            }
            FrameRate=GameFrameRates[SelectedGame.Id];
        }
        private void RememberPath()
        {
            if(Profile.ForExecutable(GamePath)==SelectedGame)GamePaths[SelectedGame.Id]=GamePath;
            if(SelectedGame.AcceptsTarget(FrameRate))GameFrameRates[SelectedGame.Id]=FrameRate;
        }
        internal void SelectGame(GameProfile game)
        {
            if(game==null || !Profile.All.Contains(game))throw new ArgumentException(Strings.UnsupportedGame);
            RememberPath();int previousFps=FrameRate;SelectedGameId=game.Id;
            string saved;GamePath=GamePaths.TryGetValue(game.Id,out saved)?saved:"";
            int savedFps;FrameRate=GameFrameRates.TryGetValue(game.Id,out savedFps) && game.AcceptsTarget(savedFps)?savedFps:game.AcceptsTarget(previousFps)?previousFps:240;
            ResolveSelectedPath();
        }
        internal bool ResolveSelectedPath()
        {
            string found=GameLocator.Resolve(GamePath,SelectedGame);
            if(found!=null){GamePath=found;RememberPath();}
            return GameLocator.IsGame(GamePath,SelectedGame);
        }
        internal void SetGamePath(string path)
        {
            if(!GameLocator.IsGame(path,SelectedGame))throw new ArgumentException(Strings.WrongExecutable(SelectedGame.ExeName,SelectedGame.DisplayName));
            GamePath=Path.GetFullPath(path);RememberPath();
        }
        internal void Save() { RememberPath();Files.Save(FilePath,this); }
    }

    internal static class GameLocator
    {
        internal static bool IsGame(string path)
        {
            try { var game=Profile.ForExecutable(path);return game!=null && File.Exists(path) && File.Exists(game.EnginePath(path)); }
            catch { return false; }
        }
        internal static bool IsGame(string path,GameProfile game)
        {return game!=null && Profile.ForExecutable(path)==game && IsGame(path);}
        private static string InFolder(string folder,GameProfile game)
        {
            if (String.IsNullOrWhiteSpace(folder)) return null;
            foreach (string relative in new[] {game.ExeName,Path.Combine(game.InstallFolder,game.ExeName),Path.Combine("games",game.InstallFolder,game.ExeName)})
            { string path=Path.Combine(folder,relative); if (IsGame(path,game)) return path; }
            return null;
        }
        internal static string Detect()
        {
            foreach(var game in Profile.All)
            {
                Process[] games=Process.GetProcessesByName(game.ProcessName);
                bool running=games.Length>0;
                try
                {
                    foreach(var process in games)
                    {try{string path=Native.ImagePath(process.Id);if(IsGame(path))return path;}catch{}}
                }
                finally{foreach(var process in games)process.Dispose();}
                // A protected running process may hide its path. Prefer that game's
                // known installations over another supported game's defaults.
                if(running){string found=DetectInstalled(game);if(found!=null)return found;}
            }
            foreach(var game in Profile.All){string found=DetectInstalled(game);if(found!=null)return found;}
            return null;
        }
        internal static string Detect(GameProfile game)
        {
            if(game==null)return null;
            Process[] processes=Process.GetProcessesByName(game.ProcessName);
            try
            {
                foreach(var process in processes)
                {try{string path=Native.ImagePath(process.Id);if(IsGame(path,game))return path;}catch{}}
            }
            finally{foreach(var process in processes)process.Dispose();}
            return DetectInstalled(game);
        }
        private static string DetectInstalled(GameProfile game)
        {
            foreach(string candidate in game.DefaultPaths)
            {string path=Environment.ExpandEnvironmentVariables(candidate);if(IsGame(path,game))return path;}
            foreach (string root in new[] {Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)})
                foreach (string folder in new[] {"Nexus Anima","PetitPlanet Launcher","HoYoPlay","miHoYo Launcher"})
                { string found=InFolder(Path.Combine(root,folder),game); if (found!=null) return found; }
            foreach (RegistryView view in new[] {RegistryView.Registry64,RegistryView.Registry32})
            {
                try
                {
                    using (var hive=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,view))
                    using (var list=hive.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"))
                    {
                        if (list==null) continue;
                        foreach (string key in list.GetSubKeyNames())
                            using (var item=list.OpenSubKey(key))
                            {
                                if (item==null) continue;
                                string name=item.GetValue("DisplayName","") as string ?? "";
                                if (name.IndexOf(game.Name.Replace("崩坏：",""),StringComparison.OrdinalIgnoreCase)<0 && name.IndexOf(game.ProcessName,StringComparison.OrdinalIgnoreCase)<0 && name.IndexOf(game.EnglishName.Replace("Honkai: ",""),StringComparison.OrdinalIgnoreCase)<0) continue;
                                string found=InFolder(item.GetValue("InstallLocation","") as string,game);
                                if (found!=null) return found;
                            }
                    }
                }
                catch { }
            }
            return null;
        }
        internal static string Resolve(string saved,GameProfile game)
        {
            // Keep a previously chosen, still-valid installation; otherwise auto-detect.
            if (IsGame(saved,game)) return saved;
            return Detect(game);
        }
    }
}
