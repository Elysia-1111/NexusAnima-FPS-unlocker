using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace NexusAnima240
{
    // Edit only the two top-level numeric tokens. Unknown graphics options,
    // whitespace, UTF-8 encoding and Unity's trailing null bytes are preserved.
    internal sealed class RegistryFrameDocument
    {
        internal const string BattleField="TargetFrameRateForInLevel",OtherField="TargetFrameRateForOthers";
        private readonly string json;
        private readonly int nullBytes;
        private readonly bool bom;
        private readonly Dictionary<string,int[]> spans=new Dictionary<string,int[]>();
        internal readonly int Battle,Other;
        internal RegistryFrameDocument(byte[] bytes)
        {
            if(bytes==null || bytes.Length==0 || bytes.Length>1024*1024)throw new InvalidDataException("崩坏3画面设置为空或格式异常。");
            int end=bytes.Length;while(end>0 && bytes[end-1]==0)end--;nullBytes=bytes.Length-end;
            bom=end>=3 && bytes[0]==0xef && bytes[1]==0xbb && bytes[2]==0xbf;
            json=new UTF8Encoding(false,true).GetString(bytes,bom?3:0,end-(bom?3:0));
            var parser=new JavaScriptSerializer {MaxJsonLength=1024*1024};
            var values=parser.DeserializeObject(json) as Dictionary<string,object>;
            if(values==null || !values.ContainsKey(BattleField) || !values.ContainsKey(OtherField) ||
               !(values[BattleField] is int) || !(values[OtherField] is int))
                throw new InvalidDataException("未找到崩坏3的战斗和非战斗帧率设置。请先正常打开游戏、保存画面设置，再退出游戏。");
            Battle=(int)values[BattleField];Other=(int)values[OtherField];
            int depth=0;
            for(int i=0;i<json.Length;i++)
            {
                char c=json[i];
                if(c=='{' || c=='['){depth++;continue;}
                if(c=='}' || c==']'){depth--;continue;}
                if(c!='"')continue;
                int start=i++;
                while(i<json.Length && json[i]!='"'){if(json[i]=='\\')i++;i++;}
                int next=i+1;while(next<json.Length && Char.IsWhiteSpace(json[next]))next++;
                if(depth!=1 || next>=json.Length || json[next]!=':')continue;
                string key=parser.Deserialize<string>(json.Substring(start,i-start+1));
                if(key!=BattleField && key!=OtherField)continue;
                if(spans.ContainsKey(key))throw new InvalidDataException("崩坏3帧率字段重复，已拒绝修改。");
                next++;while(next<json.Length && Char.IsWhiteSpace(json[next]))next++;
                int number=next;if(next<json.Length && json[next]=='-')next++;
                while(next<json.Length && json[next]>='0' && json[next]<='9')next++;
                int parsed;
                if(!Int32.TryParse(json.Substring(number,next-number),NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out parsed) || parsed!=(int)values[key])
                    throw new InvalidDataException("崩坏3帧率数值格式不受支持。");
                spans.Add(key,new[]{number,next-number});
            }
            if(spans.Count!=2)throw new InvalidDataException("崩坏3画面设置格式不受支持。");
        }
        internal byte[] WithFrames(int battle,int other)
        {
            string result=json;
            foreach(var item in spans.OrderByDescending(x=>x.Value[0]))
            {
                int value=item.Key==BattleField?battle:other;
                result=result.Remove(item.Value[0],item.Value[1]).Insert(item.Value[0],value.ToString(CultureInfo.InvariantCulture));
            }
            byte[] content=new UTF8Encoding(false,true).GetBytes(result),output=new byte[(bom?3:0)+content.Length+nullBytes];
            if(bom){output[0]=0xef;output[1]=0xbb;output[2]=0xbf;}
            Buffer.BlockCopy(content,0,output,bom?3:0,content.Length);return output;
        }
    }

    internal sealed class RegistryFrameSettings : IDisposable
    {
        private readonly RegistryKey root;
        private readonly string subkey,valueName;
        private RegistryFrameDocument original;
        private bool written,committed;
        internal int Target {get;private set;}
        internal int Original {get{return original.Battle;}}
        internal string BackupPath {get;private set;}
        private RegistryFrameSettings(RegistryKey hive,string key,string value){root=hive;subkey=key;valueName=value;}
        private byte[] Read(RegistryKey key)
        {
            if(key==null || !key.GetValueNames().Contains(valueName))throw new InvalidOperationException("未找到崩坏3画面设置。请先正常打开游戏、保存画面设置，再退出游戏。");
            if(key.GetValueKind(valueName)!=RegistryValueKind.Binary)throw new InvalidDataException("崩坏3画面设置格式不受支持，已保留原设置。");
            return (byte[])key.GetValue(valueName);
        }
        internal static RegistryFrameSettings Apply(GameProfile game,int target)
        {
            if(game==null || !game.UsesRegistry || !game.AcceptsTarget(target))throw new ArgumentOutOfRangeException("target");
            return Apply(Registry.CurrentUser,game.RegistryPath,game.RegistryValueName,target,Path.Combine(Files.DataDir,"registry-backups"));
        }
        // The explicit hive/key overload lets tests use isolated disposable keys.
        internal static RegistryFrameSettings Apply(RegistryKey root,string subkey,string valueName,int target,string backupDirectory)
        {
            if(target<1)throw new ArgumentOutOfRangeException("target");
            var change=new RegistryFrameSettings(root,subkey,valueName){Target=target};
            try
            {
                using(var key=root.OpenSubKey(subkey,true))
                {
                    byte[] before=change.Read(key);change.original=new RegistryFrameDocument(before);
                    byte[] after=change.original.WithFrames(target,target);
                    Directory.CreateDirectory(backupDirectory);
                    change.BackupPath=Path.GetFullPath(Path.Combine(backupDirectory,"Honkai3-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8)+".reg"));
                    string export="Windows Registry Editor Version 5.00\r\n\r\n["+root.Name+"\\"+subkey+"]\r\n\""+valueName+"\"=hex:"+String.Join(",",before.Select(x=>x.ToString("x2")))+"\r\n";
                    using(var stream=new FileStream(change.BackupPath,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                    {
                        byte[] preamble=Encoding.Unicode.GetPreamble(),body=Encoding.Unicode.GetBytes(export);
                        stream.Write(preamble,0,preamble.Length);stream.Write(body,0,body.Length);stream.Flush(true);
                    }
                    if(!change.Read(key).SequenceEqual(before))throw new InvalidOperationException("崩坏3设置已被其他程序更改，请重试。");
                    if(!before.SequenceEqual(after))
                    {
                        change.written=true;key.SetValue(valueName,after,RegistryValueKind.Binary);key.Flush();
                        if(!change.Read(key).SequenceEqual(after))throw new IOException("崩坏3帧率设置写入后校验失败。");
                    }
                }
                return change;
            }
            catch{change.Dispose();throw;}
        }
        internal void Commit(){committed=true;}
        internal void Rollback()
        {
            if(!written || committed)return;
            using(var key=root.OpenSubKey(subkey,true))
            {
                byte[] bytes=Read(key);var current=new RegistryFrameDocument(bytes);
                // Preserve unrelated options and any newer FPS choice from another writer.
                byte[] restored=current.WithFrames(current.Battle==Target?original.Battle:current.Battle,current.Other==Target?original.Other:current.Other);
                if(!bytes.SequenceEqual(restored)){key.SetValue(valueName,restored,RegistryValueKind.Binary);key.Flush();}
                if(!Read(key).SequenceEqual(restored))throw new IOException("恢复崩坏3设置失败，请使用备份："+BackupPath);
            }
            written=false;
        }
        public void Dispose(){Rollback();}
    }
}
