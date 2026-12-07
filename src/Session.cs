using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;

namespace NexusAnima240
{
    internal static class Files
    {
        internal static string DataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        internal static string JournalPath { get { return Path.Combine(DataDir, "restore.json"); } }
        internal static void Initialize()
        {
            try { Directory.CreateDirectory(DataDir); File.AppendAllText(Path.Combine(DataDir, "session.log"), ""); }
            catch { DataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NexusAnima240"); Directory.CreateDirectory(DataDir); }
        }
        internal static void Log(string message)
        {
            try { File.AppendAllText(Path.Combine(DataDir, "session.log"), DateTimeOffset.Now.ToString("o") + " " + message + Environment.NewLine, Encoding.UTF8); }
            catch { }
        }
        internal static void Save<T>(string path, T data)
        {
            string temp = path + ".tmp";
            using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
            { new DataContractJsonSerializer(typeof(T)).WriteObject(stream, data); stream.Flush(true); }
            if (File.Exists(path)) File.Replace(temp, path, null); else File.Move(temp, path);
        }
        internal static T Load<T>(string path)
        { using (var stream = File.OpenRead(path)) return (T)new DataContractJsonSerializer(typeof(T)).ReadObject(stream); }
    }

    [DataContract] internal sealed class RestoreRecord
    {
        [DataMember] public int Pid;
        [DataMember] public long Created;
        [DataMember] public int Original;
        [DataMember] public int Target;
        [DataMember] public string Hash;
    }

    internal sealed class FpsLease
    {
        internal readonly IntPtr Handle;
        internal readonly long Address;
        internal int Original;
        internal readonly int Target;
        internal bool WasWritten;
        internal int? LastConfirmedValue;
        internal Action<int> BeforeWrite;
        internal FpsLease(IntPtr handle, long address, int original, int target)
        {
            if (!Profile.PlausibleOriginal(original)) throw new InvalidOperationException(Strings.InvalidOriginal(original));
            if (target<1 || target>Profile.MaxFps) throw new ArgumentException(Strings.FrameRange);
            Handle = handle; Address = address; Original = original; Target = target;
        }
        internal int Current { get { return Native.ReadInt(Handle, Address); } }
        internal void Apply()
        {
            int current = Current;
            if (current == Target) { LastConfirmedValue=current; return; }
            if (!Profile.PlausibleOriginal(current)) throw new InvalidOperationException(Strings.InvalidCurrent(current));
            // The game can select its real cap after the loading screen. Remember each new
            // game-supplied value before overriding it; never restore an earlier loading cap.
            if (!WasWritten || Original!=current)
            {
                if (BeforeWrite!=null) BeforeWrite(current);
                Original=current;
            }
            // Track the write before attempting it so partial failures still enter the rollback path.
            WasWritten = true;
            Native.WriteInt(Handle, Address, Target);
            LastConfirmedValue=Target;
        }
        internal string Restore()
        {
            if (!WasWritten) return Strings.NoRestoreNeeded;
            int current = Current;
            if (current == Target) { Native.WriteInt(Handle, Address, Original); WasWritten = false; return Strings.Restored(Original); }
            if (current == Original) { WasWritten = false; return Strings.AlreadyRestored; }
            if (!Profile.PlausibleOriginal(current)) throw new InvalidOperationException(Strings.RestoreInvalid);
            WasWritten = false;
            return Strings.KeptCurrent(current);
        }
    }

    internal sealed class Session : IDisposable
    {
        internal int Pid;
        internal long Created;
        internal string GamePath;
        internal GameProfile Game;
        internal IntPtr Handle;
        internal FpsLease Lease;
        internal WorkerBridge Worker;
        private RegistryFrameSettings registrySettings;
        internal int Target {get{return registrySettings!=null?registrySettings.Target:Lease.Target;}}
        internal int OriginalTarget {get{return registrySettings!=null?registrySettings.Original:Lease.Original;}}
        internal int? RegistryTarget {get{return registrySettings!=null?(int?)registrySettings.Target:null;}}
        internal int WriteCount {get{return Worker!=null?Worker.Writes:registrySettings!=null?1:0;}}
        internal bool Active;
        internal bool Launched;
        internal bool Restored;
        internal string RestoreMessage;
        private Mutex writerMutex;
        private bool ownsMutex;
        private IntPtr startupThread;
        internal int? ConfirmedTarget { get { return Worker==null || Worker.State!=2 ? (int?)null : Worker.Current; } }

        private void LockWriter()
        {
            writerMutex=new Mutex(false,"Local\\NexusAnima240_Writer");
            try { ownsMutex=writerMutex.WaitOne(0); } catch (AbandonedMutexException) { ownsMutex=true; }
            if (!ownsMutex) throw new InvalidOperationException(Strings.AlreadyUnlocking);
        }

        internal static int FindPid(GameProfile game)
        {
            Process[] matches = Process.GetProcessesByName(game.ProcessName);
            try
            {
                if (matches.Length == 0) throw new InvalidOperationException(Strings.ProcessMissing(game.ExeName));
                if (matches.Length != 1) throw new InvalidOperationException(Strings.ManyGames);
                return matches[0].Id;
            }
            finally { foreach (var p in matches) p.Dispose(); }
        }

        internal static Session Launch(string gamePath, int target, Action<string> progress, Func<bool> cancel)
        {
            var s=new Session();
            try
            {
                s.LockWriter();
                s.Game=Profile.ForExecutable(gamePath);
                if(s.Game==null)throw new InvalidOperationException(Strings.ChooseMatchingGame);
                if(!s.Game.AcceptsTarget(target))throw new ArgumentOutOfRangeException("target",s.Game.TargetError);
                Process[] existing=Process.GetProcessesByName(s.Game.ProcessName);
                int count=existing.Length; foreach (var p in existing) p.Dispose();
                if (count!=0) throw new InvalidOperationException(Strings.AlreadyRunning(s.Game.DisplayName));
                s.GamePath=Path.GetFullPath(gamePath);
                s.Game.CheckFiles(s.GamePath);
                if(s.Game.UsesRegistry)
                {
                    progress(Strings.SavingBH3);
                    s.registrySettings=RegistryFrameSettings.Apply(s.Game,target);
                    var registryStartup=new Native.StartupInfo();registryStartup.cb=(uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(Native.StartupInfo));
                    Native.ProcessInfo registryProcess;
                    if(!Native.CreateProcess(s.GamePath,new StringBuilder("\""+s.GamePath+"\""),IntPtr.Zero,IntPtr.Zero,false,0,IntPtr.Zero,Path.GetDirectoryName(s.GamePath),ref registryStartup,out registryProcess))
                        throw Native.Error(Strings.LaunchBH3Error);
                    s.Handle=registryProcess.Process;s.Pid=registryProcess.Pid;s.Launched=true;Native.CloseHandle(registryProcess.Thread);
                    s.registrySettings.Commit();
                    Files.Log("Honkai 3 registry settings saved; backup="+s.registrySettings.BackupPath);
                    return s;
                }
                Native.StartupInfo startup=new Native.StartupInfo(); startup.cb=(uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(Native.StartupInfo));
                Native.ProcessInfo created;
                // Prepare the FPS module using the handles returned for this launch,
                // then always resume the primary thread, including on setup failure.
                if (!Native.CreateProcess(s.GamePath,new StringBuilder("\""+s.GamePath+"\""),IntPtr.Zero,IntPtr.Zero,false,4,IntPtr.Zero,Path.GetDirectoryName(s.GamePath),ref startup,out created))
                    throw Native.Error(Strings.LaunchGameError);
                s.Handle=created.Process; s.Pid=created.Pid;s.startupThread=created.Thread;
                s.Launched=true;
                s.Created=Native.CreationTime(s.Handle);
                Files.Log("Created game pid="+s.Pid+" with startup preparation enabled.");
                progress(Strings.PreparingModule);
                try{s.Worker=WorkerBridge.PrepareStartup(s.Handle,s.startupThread,s.Pid,target);}
                finally{s.ResumeStartup();}
                progress(Strings.WaitingEngine);
                s.Worker.WaitUntilReady(delegate
                {
                    if(!s.Alive)throw new InvalidOperationException(Strings.ClosedAtLaunch);
                    return cancel();
                });
                s.Lease=new FpsLease(s.Handle,0,s.Worker.Original,target);
                if(File.Exists(Files.JournalPath))File.Delete(Files.JournalPath);
                Files.Log("Game worker validated engine; original="+s.Worker.Original+".");
                return s;
            }
            catch { s.Dispose(); throw; }
        }

        private void ResumeStartup()
        {
            if(startupThread==IntPtr.Zero)return;
            if(Native.ResumeThread(startupThread)==UInt32.MaxValue)throw Native.Error(Strings.ResumeError);
            Native.CloseHandle(startupThread);startupThread=IntPtr.Zero;
            Files.Log("Primary game thread resumed.");
        }

        internal bool Alive
        {
            get
            {
                if (Handle==IntPtr.Zero) return false;
                uint code;
                if (!Native.GetExitCodeProcess(Handle,out code)) throw Native.Error(Strings.GameStateError);
                return code==259;
            }
        }

        internal void Start()
        {
            if (Active) return;
            if (!Alive) throw new InvalidOperationException(Strings.GameExited);
            if(registrySettings!=null){Active=true;return;}
            Files.Save(Files.JournalPath, new RestoreRecord { Pid=Pid, Created=Created, Original=Lease.Original, Target=Lease.Target, Hash=Game.EngineHash });
            Active = true;
            try { Worker.Start();SynchronizeWorker();Files.Log("Enabled in-process target=" + Lease.Target); }
            catch { Stop(); throw; }
        }

        internal void Reconfigure(int target)
        {
            throw new InvalidOperationException(Strings.RelaunchRequired);
        }

        private void SynchronizeWorker()
        {
            int original=Worker.Original;
            if(Worker.WasWritten && original!=Lease.Original)
            {
                Files.Save(Files.JournalPath,new RestoreRecord {Pid=Pid,Created=Created,Original=original,Target=Lease.Target,Hash=Game.EngineHash});
                Files.Log("Worker captured game-selected restore target="+original);
            }
            Lease.Original=original;Lease.LastConfirmedValue=Worker.Current;Lease.WasWritten=Worker.WasWritten;
        }

        internal void Tick()
        {
            if (!Active) return;
            if (!Alive) { Stop(); throw new InvalidOperationException(Strings.UnlockEnded); }
            if(registrySettings!=null)return;
            Worker.Tick();SynchronizeWorker();
        }

        internal string Stop()
        {
            if (!Active) return RestoreMessage ?? Strings.NotEnabled;
            Active = false;
            if(registrySettings!=null)
            {
                RestoreMessage=Strings.KeptBH3(registrySettings.BackupPath);
                Files.Log(RestoreMessage);return RestoreMessage;
            }
            try
            {
                if (Alive)
                {
                    bool restored=Worker.Stop();
                    Lease.Original=Worker.Original;Lease.LastConfirmedValue=Worker.Current;
                    if(!restored)throw new InvalidOperationException(Strings.RestoreUnconfirmed);
                    Lease.WasWritten=false;
                    RestoreMessage=Worker.RestoreResult==1 ? Strings.Restored(Worker.Current) : Worker.RestoreResult==2 ? Strings.KeptNewFps : Strings.NoRestoreNeeded;
                }
                else RestoreMessage = Strings.TemporaryCleared;
                Restored = true;
                if (File.Exists(Files.JournalPath)) File.Delete(Files.JournalPath);
                Files.Log(RestoreMessage);
                return RestoreMessage;
            }
            catch (Exception e)
            {
                Restored = false;
                RestoreMessage = Strings.RestoreFailed(e.Message);
                Files.Log(RestoreMessage);
                return RestoreMessage;
            }
        }

        public void Dispose()
        {
            if(startupThread!=IntPtr.Zero){try{ResumeStartup();}catch(Exception e){Files.Log(e.ToString());}}
            if (Active) Stop();
            if (Worker!=null){Worker.Dispose();Worker=null;}
            if (Handle != IntPtr.Zero) { Native.CloseHandle(Handle); Handle = IntPtr.Zero; }
            try{if(registrySettings!=null){registrySettings.Dispose();registrySettings=null;}}
            finally{if (writerMutex != null) { if (ownsMutex) writerMutex.ReleaseMutex(); writerMutex.Dispose(); writerMutex = null; ownsMutex = false; }}
        }
    }
}
