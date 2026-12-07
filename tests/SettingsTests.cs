using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;

namespace NexusAnima240
{
    [DataContract] internal sealed class LegacySettings
    {
        [DataMember] public string GamePath;
        [DataMember] public int FrameRate;
    }
    internal static class SettingsTests
    {
        private static void Check(bool value,string message){if(!value)throw new Exception(message);}
        private static int Main()
        {
            string previous=Files.DataDir;
            string root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"settings-fixture-"+Guid.NewGuid().ToString("N")));
            Files.DataDir=root;Directory.CreateDirectory(root);
            try
            {
                var nexus=Profile.ForExecutable("NexusAnima.exe");var planet=Profile.ForExecutable("PetitPlanet.exe");
                string nexusDir=Path.Combine(root,"custom nexus folder"),planetDir=Path.Combine(root,"custom planet folder");
                Directory.CreateDirectory(nexusDir);Directory.CreateDirectory(planetDir);
                string nexusPath=Path.Combine(nexusDir,nexus.ExeName),planetPath=Path.Combine(planetDir,planet.ExeName);
                foreach(string path in new[]{nexusPath,planetPath}){File.WriteAllText(path,"owned test fixture");File.WriteAllText(Path.Combine(Path.GetDirectoryName(path),"UnityPlayer.dll"),"owned test fixture");}
                Files.Save(AppSettings.FilePath,new LegacySettings{GamePath=nexusPath,FrameRate=137});
                var settings=AppSettings.Load();
                Check(settings.SelectedGame==nexus && settings.GamePath==nexusPath && settings.FrameRate==137,"Legacy configuration was not migrated");
                Console.WriteLine("PASS: old single-game path migrates without losing the chosen FPS.");
                settings.SelectGame(planet);settings.SetGamePath(planetPath);settings.Save();
                settings.SelectGame(nexus);
                Check(settings.GamePath==nexusPath,"Switching lost the custom Nexus path");
                settings.SelectGame(planet);
                Check(settings.GamePath==planetPath,"Switching lost the custom Petit Planet path");
                settings.Save();settings=AppSettings.Load();
                Check(settings.SelectedGame==planet && settings.GamePath==planetPath && settings.GamePaths[nexus.Id]==nexusPath && settings.FrameRate==137,"Independent paths did not survive reload");
                Console.WriteLine("PASS: both custom paths and the last selected game survive switching and restarting.");
                bool rejected=false;try{settings.SetGamePath(nexusPath);}catch(ArgumentException){rejected=true;}
                Check(rejected && settings.GamePath==planetPath && settings.GamePaths[nexus.Id]==nexusPath,"Wrong-game selection corrupted a saved path");
                Check(!GameLocator.IsGame(nexusPath,planet) && !GameLocator.IsGame(planetPath,nexus),"Game validation crossed profiles");
                Console.WriteLine("PASS: selecting the other game's executable is rejected without changing either path.");
                Check(GameLocator.Resolve(nexusPath,nexus)==nexusPath && GameLocator.Resolve(planetPath,planet)==planetPath,"Auto-detection replaced a valid custom path");
                string detected=GameLocator.Detect(planet);
                Check(detected==null || Profile.ForExecutable(detected)==planet,"Auto-detection selected another game");
                Console.WriteLine("PASS: saved custom installations take priority and detection stays within the chosen game.");
                string unavailable=Path.Combine(root,"temporarily unavailable",planet.ExeName);
                settings.GamePath=unavailable;settings.GamePaths[planet.Id]=unavailable;settings.Save();
                settings=AppSettings.Load();
                Check(settings.SelectedGame==planet && settings.GamePath==unavailable && settings.GamePaths[nexus.Id]==nexusPath,"Unavailable installation lost its remembered path or selection");
                Console.WriteLine("PASS: temporarily unavailable installations retain their stored path and selected game.");
                // Simulate stale legacy data beside a newer explicit selection.
                settings.GamePath=nexusPath;settings.SelectedGameId=planet.Id;settings.GamePaths[planet.Id]=planetPath;
                Files.Save(AppSettings.FilePath,settings);settings=AppSettings.Load();
                Check(settings.SelectedGame==planet && settings.GamePath==planetPath,"Stale legacy mirror overrode the new selection");
                Console.WriteLine("PASS: newer per-game settings take priority over a stale legacy path.");
                var honkai=Profile.ForExecutable("BH3.exe");
                settings.SelectGame(honkai);settings.FrameRate=480;settings.Save();
                settings.SelectGame(nexus);Check(settings.FrameRate==137,"Uncapped FPS leaked into Nexus Anima");settings.Save();
                settings=AppSettings.Load();settings.SelectGame(honkai);
                Check(settings.FrameRate==480 && honkai.AcceptsTarget(1000) && !nexus.AcceptsTarget(1000),"Per-game FPS or game-specific limits were not preserved");
                Console.WriteLine("PASS: Honkai 3 retains 480 FPS across reloads without changing another game's 137 FPS or 240 cap.");
                return 0;
            }
            catch(Exception e){Console.WriteLine("FAIL: "+e);return 1;}
            finally
            {
                Files.DataDir=previous;
                string allowed=Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
                if(root.StartsWith(allowed,StringComparison.OrdinalIgnoreCase) && Path.GetFileName(root).StartsWith("settings-fixture-",StringComparison.Ordinal))Directory.Delete(root,true);
            }
        }
    }
}
