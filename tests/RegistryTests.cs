using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace NexusAnima240
{
    internal static class RegistryTests
    {
        private const string ValueName="OwnedGraphicsFixture";
        private const string OriginalJson="{ \"TargetFrameRateForInLevel\" : 300, \"TargetFrameRateForOthers\":144, \"VSync\":false, \"Unknown\":{\"text\":\"保留未知设置\",\"TargetFrameRateForInLevel\":99} }";
        private static readonly byte[] Original=Encoding.UTF8.GetBytes(OriginalJson+"\0");
        private static void Check(bool value,string error){if(!value)throw new Exception(error);}
        private static byte[] Read(string path){using(var key=Registry.CurrentUser.OpenSubKey(path))return (byte[])key.GetValue(ValueName);}
        private static void Write(string path,byte[] bytes){using(var key=Registry.CurrentUser.CreateSubKey(path))key.SetValue(ValueName,bytes,RegistryValueKind.Binary);}
        private static bool Rejects(Action action){try{action();return false;}catch(ArgumentException){return true;}catch(InvalidDataException){return true;}catch(InvalidOperationException){return true;}}
        private static int Main(string[] args)
        {
            string previous=Files.DataDir;
            string fixture=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"registry-fixture-"+Guid.NewGuid().ToString("N")));
            string keyPath=@"Software\MissPinkElf\NexusAnimaFPS-Tests\"+Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(fixture);Files.DataDir=fixture;
            try
            {
                var doc=new RegistryFrameDocument(Original);
                byte[] high=doc.WithFrames(480,480);
                Check(Encoding.UTF8.GetString(high)==OriginalJson.Replace(": 300",": 480").Replace(":144",":480")+"\0","Unrelated JSON bytes changed");
                var highDoc=new RegistryFrameDocument(high);Check(highDoc.Battle==480 && highDoc.Other==480,"Both FPS fields were not changed");
                Console.WriteLine("PASS: 480 FPS changes only the two top-level frame values and preserves nested fields, Unicode and the terminator.");
                byte[] padded=Encoding.UTF8.GetPreamble().Concat(Original).Concat(new byte[]{0,0}).ToArray();
                Check(new RegistryFrameDocument(padded).WithFrames(300,144).SequenceEqual(padded),"BOM or padding changed");
                Check(new RegistryFrameDocument(doc.WithFrames(Int32.MaxValue,Int32.MaxValue)).Battle==Int32.MaxValue,"Valid large integer rejected");
                Console.WriteLine("PASS: BOM/null padding and full positive integer range round-trip without a 240 FPS cap.");
                foreach(string malformed in new[]{"{}","not json","{\"TargetFrameRateForInLevel\":60,\"TargetFrameRateForInLevel\":30,\"TargetFrameRateForOthers\":60}","{\"TargetFrameRateForInLevel\":60.5,\"TargetFrameRateForOthers\":60}","{\"TargetFrameRateForInLevel\":\"60\",\"TargetFrameRateForOthers\":60}"})
                    Check(Rejects(delegate{new RegistryFrameDocument(Encoding.UTF8.GetBytes(malformed));}),"Malformed/ambiguous frame settings accepted");
                Console.WriteLine("PASS: malformed, missing, duplicate and non-integer frame fields are rejected.");
                Write(keyPath,Original);
                string backups=Path.Combine(fixture,"backups");
                using(var change=RegistryFrameSettings.Apply(Registry.CurrentUser,keyPath,ValueName,480,backups))
                {
                    Check(Read(keyPath).SequenceEqual(high),"Registry readback differs from the requested value");
                    string backup=File.ReadAllText(change.BackupPath,Encoding.Unicode);
                    Check(backup.Contains("[HKEY_CURRENT_USER\\"+keyPath+"]") && backup.Contains(String.Join(",",Original.Select(x=>x.ToString("x2")))),"Original registry backup was not saved correctly");
                }
                Check(Read(keyPath).SequenceEqual(Original),"Uncommitted change was not rolled back");
                Console.WriteLine("PASS: write/readback, original-value backup and rollback before launch all work in an isolated registry key.");
                using(var change=RegistryFrameSettings.Apply(Registry.CurrentUser,keyPath,ValueName,1000,backups)){change.Commit();}
                Check(new RegistryFrameDocument(Read(keyPath)).Battle==1000,"Committed setting was not retained");
                Console.WriteLine("PASS: committed 1000 FPS persists after the tool session ends.");
                Write(keyPath,Original);
                using(var change=RegistryFrameSettings.Apply(Registry.CurrentUser,keyPath,ValueName,480,backups))
                {
                    string current=Encoding.UTF8.GetString(Read(keyPath)).Replace("\"VSync\":false","\"VSync\":true").Replace(": 480",": 60");
                    Write(keyPath,Encoding.UTF8.GetBytes(current));
                }
                var recovered=new RegistryFrameDocument(Read(keyPath));
                Check(recovered.Battle==60 && recovered.Other==144 && Encoding.UTF8.GetString(Read(keyPath)).Contains("\"VSync\":true"),"Rollback overwrote a newer setting");
                Console.WriteLine("PASS: rollback preserves newer FPS choices and unrelated graphics changes.");
                Write(keyPath,Original);string occupied=Path.Combine(fixture,"not-a-directory");File.WriteAllText(occupied,"owned fixture");
                bool failed=false;try{RegistryFrameSettings.Apply(Registry.CurrentUser,keyPath,ValueName,480,occupied);}catch(IOException){failed=true;}
                Check(failed && Read(keyPath).SequenceEqual(Original),"A failed backup allowed a registry write");
                foreach(int invalid in new[]{0,-1})Check(Rejects(delegate{RegistryFrameSettings.Apply(Registry.CurrentUser,keyPath,ValueName,invalid,backups);}),"Invalid target accepted");
                Check(Read(keyPath).SequenceEqual(Original),"Invalid input modified the registry");
                Console.WriteLine("PASS: backup failure and invalid targets leave the registry untouched.");
                using(var key=Registry.CurrentUser.OpenSubKey(keyPath,true))key.SetValue(ValueName,60,RegistryValueKind.DWord);
                Check(Rejects(delegate{RegistryFrameSettings.Apply(Registry.CurrentUser,keyPath,ValueName,480,backups);}),"Wrong registry value type accepted");
                string missing=keyPath+"\\missing";
                Check(Rejects(delegate{RegistryFrameSettings.Apply(Registry.CurrentUser,missing,ValueName,480,backups);}),"Missing settings accepted");
                using(var absent=Registry.CurrentUser.OpenSubKey(missing))Check(absent==null,"Missing game key was created");
                Console.WriteLine("PASS: missing or wrongly typed game settings are rejected without inventing defaults.");
                Write(keyPath,Original);
                var game=Profile.ForExecutable("BH3.exe");string realKey=game.RegistryPath,realValue=game.RegistryValueName;
                try
                {
                    game.RegistryPath=keyPath;game.RegistryValueName=ValueName;
                    string invalidDir=Path.Combine(fixture,"invalid-game");Directory.CreateDirectory(invalidDir);
                    File.WriteAllText(Path.Combine(invalidDir,"BH3.exe"),"not an executable");File.WriteAllText(Path.Combine(invalidDir,"UnityPlayer.dll"),"owned fixture");
                    bool launchFailed=false;try{using(var session=Session.Launch(Path.Combine(invalidDir,"BH3.exe"),480,delegate{},delegate{return false;})){} }catch(System.ComponentModel.Win32Exception){launchFailed=true;}
                    Check(launchFailed && Read(keyPath).SequenceEqual(Original),"Failed game launch left changed registry values");
                    Console.WriteLine("PASS: the production launch path rolls back both FPS values when process creation fails.");
                    int pid=0;
                    try
                    {
                        using(var session=Session.Launch(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"registry-process","BH3.exe"),480,delegate{},delegate{return false;}))
                        {
                            pid=session.Pid;session.Start();session.Tick();
                            Check(session.Worker==null && session.Lease==null && session.Target==480 && session.OriginalTarget==300 && session.RegistryTarget==480,"Registry launch used a memory worker or incorrect metadata");
                            session.Stop();
                        }
                        Check(new RegistryFrameDocument(Read(keyPath)).Battle==480,"Successful launch did not retain the requested setting");
                    }
                    finally{if(pid!=0)try{using(var process=Process.GetProcessById(pid)){if(!process.HasExited){process.Kill();process.WaitForExit();}}}catch(ArgumentException){}}
                    Console.WriteLine("PASS: production registry launch starts an owned mock game without injection and retains 480 FPS on exit.");
                }
                finally{game.RegistryPath=realKey;game.RegistryValueName=realValue;}
                return 0;
            }
            catch(Exception e){Console.WriteLine("FAIL: "+e);return 1;}
            finally
            {
                Files.DataDir=previous;
                // Delete only this unique test-owned registry key and directory.
                if(keyPath.StartsWith(@"Software\MissPinkElf\NexusAnimaFPS-Tests\",StringComparison.Ordinal))Registry.CurrentUser.DeleteSubKeyTree(keyPath,false);
                string allowed=Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
                if(fixture.StartsWith(allowed,StringComparison.OrdinalIgnoreCase) && Path.GetFileName(fixture).StartsWith("registry-fixture-",StringComparison.Ordinal))Directory.Delete(fixture,true);
            }
        }
    }
}
