using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;

namespace NexusAnima240
{
    internal sealed class GameVersionException : InvalidOperationException
    {
        internal GameVersionException(string message) : base(message) {}
    }

    [DataContract] internal sealed class GameProfile
    {
#pragma warning disable 0649 // Populated by DataContractJsonSerializer from the embedded catalog.
        [DataMember] internal string Id, Name, EnglishName, Version, ExeName, EngineHash, ExeHash;
        [DataMember] internal int MenuOrder;
        [DataMember] internal string EngineName, InstallFolder;
        [DataMember] internal string UnlockMode, RegistryPath, RegistryValueName;
        [DataMember] internal string[] DefaultPaths, CodeHex;
        [DataMember] internal int FpsRva;
        [DataMember] internal int[] CodeRvas;
#pragma warning restore 0649
        internal byte[][] Code;
        internal string DisplayName { get { return Strings.Chinese ? Name : EnglishName; } }
        internal bool UsesRegistry { get { return UnlockMode=="registry"; } }
        internal bool AcceptsTarget(int value) { return value>=1 && (UsesRegistry || value<=Profile.MaxFps); }
        internal string TargetHint { get { return UsesRegistry ? Strings.UncappedHint : Strings.CappedHint; } }
        internal string TargetError { get { return UsesRegistry ? Strings.UncappedError : Strings.CappedError; } }
        internal string ProcessName { get { return Path.GetFileNameWithoutExtension(ExeName); } }
        internal string EnginePath(string executable) { return Path.Combine(Path.GetDirectoryName(executable),EngineName); }

        internal void Initialize()
        {
            if(String.IsNullOrEmpty(EngineName))EngineName="UnityPlayer.dll";
            if(String.IsNullOrEmpty(InstallFolder))InstallFolder=ProcessName+" Game";
            if(UsesRegistry)
            {
                if(Id!="honkai-impact-3rd" || ExeName!="BH3.exe" || EngineName!="UnityPlayer.dll" ||
                   RegistryPath!=@"Software\miHoYo\崩坏3" || RegistryValueName!="GENERAL_DATA_V2_PersonalGraphicsSettingV2_h3480068519")
                    throw new InvalidDataException(Strings.InvalidRegistryProfile);
                Code=new byte[0][];CodeRvas=new int[0];return;
            }
            if(!String.IsNullOrEmpty(UnlockMode) && UnlockMode!="memory")throw new InvalidDataException(Strings.UnknownMode);
            if (String.IsNullOrEmpty(Id) || Path.GetFileName(ExeName)!=ExeName ||
                Path.GetFileName(EngineName)!=EngineName || Path.GetFileName(InstallFolder)!=InstallFolder ||
                FpsRva<4096 || FpsRva>0x40000000 || (FpsRva&3)!=0 ||
                CodeRvas==null || CodeRvas.Length!=4 || CodeHex==null || CodeHex.Length!=4 ||
                EngineHash==null || EngineHash.Length!=64 || ExeHash==null || ExeHash.Length!=64)
                throw new InvalidDataException(Strings.InvalidProfile);
            Code=CodeHex.Select(Profile.Hex).ToArray();
            for(int i=0;i<Code.Length;i++)
                if(Code[i].Length<7 || Code[i].Length>64 || CodeRvas[i]<4096 || CodeRvas[i]>0x40000000)
                    throw new InvalidDataException(Strings.InvalidSignatureData);
            if(Code[0][0]!=0x8b || Code[0][1]!=0x05 || Code[1][0]!=0x89 || Code[1][1]!=0x0d ||
                CodeRvas[0]+6+BitConverter.ToInt32(Code[0],2)!=FpsRva ||
                CodeRvas[1]+6+BitConverter.ToInt32(Code[1],2)!=FpsRva)
                throw new InvalidDataException(Strings.InvalidAddress);
        }
        internal void CheckFiles(string executable)
        {
            if(UsesRegistry)
            {
                if(!String.Equals(Path.GetFileName(executable),ExeName,StringComparison.OrdinalIgnoreCase) || !File.Exists(executable) || !File.Exists(EnginePath(executable)))
                    throw new InvalidOperationException(Strings.SelectBH3);
                return;
            }
            if(!String.Equals(Path.GetFileName(executable),ExeName,StringComparison.OrdinalIgnoreCase) || Profile.Sha256(executable)!=ExeHash)
                throw new GameVersionException(Strings.WrongBuild(DisplayName,Version));
            if(!String.Equals(EngineName,ExeName,StringComparison.OrdinalIgnoreCase))CheckFile(EnginePath(executable));
            else if(EngineHash!=ExeHash)throw new InvalidDataException(Strings.InvalidVersionData);
        }
        internal void CheckFile(string path)
        {
            if(!String.Equals(Path.GetFileName(path),EngineName,StringComparison.OrdinalIgnoreCase) || Profile.Sha256(path)!=EngineHash)
                throw new GameVersionException(Strings.WrongEngine(DisplayName,Version));
        }
        internal void CheckBytes(int index,byte[] data)
        {
            if(!Code[index].SequenceEqual(data))throw new GameVersionException(Strings.WrongSignature);
        }
        internal void CheckMemory(IntPtr handle,long moduleBase)
        {
            for(int i=0;i<CodeRvas.Length;i++)CheckBytes(i,Native.Read(handle,moduleBase+CodeRvas[i],Code[i].Length));
        }
    }

    internal static class Profile
    {
        internal const int MaxFps=240;
        internal static readonly GameProfile[] All=Load();
        private static GameProfile[] Load()
        {
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("profiles.json"))
            {
                if(stream==null)throw new InvalidDataException(Strings.MissingProfiles);
                var profiles=(GameProfile[])new DataContractJsonSerializer(typeof(GameProfile[])).ReadObject(stream);
                if(profiles==null || profiles.Length==0)throw new InvalidDataException(Strings.NoProfiles);
                foreach(var profile in profiles)profile.Initialize();
                if(profiles.Select(p=>p.ExeName.ToLowerInvariant()).Distinct().Count()!=profiles.Length)
                    throw new InvalidDataException(Strings.DuplicateProfile);
                return profiles;
            }
        }
        internal static GameProfile ForExecutable(string path)
        {
            if(String.IsNullOrWhiteSpace(path))return null;
            try{return All.FirstOrDefault(p=>String.Equals(Path.GetFileName(path),p.ExeName,StringComparison.OrdinalIgnoreCase));}
            catch(ArgumentException){return null;}
        }
        internal static byte[] Hex(string text)
        {
            if(text==null || (text.Length&1)!=0)throw new InvalidDataException(Strings.InvalidSignature);
            byte[] bytes=new byte[text.Length/2];
            for(int i=0;i<bytes.Length;i++)bytes[i]=Convert.ToByte(text.Substring(i*2,2),16);
            return bytes;
        }
        internal static string Sha256(string path)
        {
            using(var stream=File.OpenRead(path))using(var sha=SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
        }
        internal static bool PlausibleOriginal(int value){return value==-1 || (value>=0 && value<=MaxFps);}
    }
}
