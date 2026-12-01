using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace HeyinPublisher {
    internal static class Prepare {
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
        static extern bool CreateHardLink(string newName,string original,IntPtr reserved);
        const long Block=461373440L, Total=6170147175L;
        const string FullHash="586837a6ca8dd6722eb20e890f099b4b9d9f85655674b2bc4abd50442e9b9f23";
        static string Hash(string path){using(var f=File.OpenRead(path))using(var sha=SHA256.Create()){return BitConverter.ToString(sha.ComputeHash(f)).Replace("-","").ToLowerInvariant();}}
        static void WriteSlice(string full,ZipArchive wrappers,string temp,int n){
            using(var output=File.Create(temp))using(var input=File.OpenRead(full)){
                string prefix=n.ToString("00");
                using(var head=wrappers.GetEntry(prefix+".head").Open()){head.CopyTo(output);}
                input.Position=(n-1)*Block;long remain=Math.Min(Block,Total-input.Position);
                var buffer=new byte[131072];
                while(remain>0){int count=input.Read(buffer,0,(int)Math.Min(buffer.Length,remain));if(count==0)throw new EndOfStreamException();output.Write(buffer,0,count);remain-=count;}
                using(var tail=wrappers.GetEntry(prefix+".tail").Open()){tail.CopyTo(output);}
            }
        }
        [STAThread] static void Main(){
            Console.OutputEncoding=new UTF8Encoding(false);Console.Title="禾音 · 整理 GitHub Release 附件";Application.EnableVisualStyles();
            try {
                using(var picker=new FolderBrowserDialog{Description="选择存放禾音原始 ZIP 的文件夹。将自动整理到该目录下的 GitHub-Releases。"}){
                    if(picker.ShowDialog()!=DialogResult.OK)return;
                    string root=picker.SelectedPath,output=Path.Combine(root,"GitHub-Releases"),here=AppDomain.CurrentDomain.BaseDirectory;
                    string full=Directory.EnumerateFiles(root,"*.zip").FirstOrDefault(s=>new FileInfo(s).Length==Total);
                    bool checkedFull=false;int ok=0,missing=0;
                    string[] lines=File.ReadAllLines(Path.Combine(here,"release-assets.csv"),Encoding.UTF8);
                    using(var stream=File.OpenRead(Path.Combine(here,"wrappers.zip")))using(var wrappers=new ZipArchive(stream,ZipArchiveMode.Read)){
                        foreach(string line in lines.Skip(1)){
                            if(String.IsNullOrWhiteSpace(line))continue;
                            var c=line.Split(',');string tag=c[0],name=c[2],expected=c[4];
                            string dst=Path.Combine(output,tag,name);
                            if(File.Exists(dst)){if(Hash(dst)!=expected)throw new InvalidDataException("已有同名文件的校验不符，请挪走后重试："+dst);ok++;continue;}
                            string src=new[]{Path.Combine(root,c[1]),Path.Combine(root,name)}.FirstOrDefault(File.Exists);
                            bool split=src==null && full!=null && name.StartsWith("Heyin240_");
                            if(src==null && !split){Console.WriteLine("未找到："+c[1]);missing++;continue;}
                            Directory.CreateDirectory(Path.GetDirectoryName(dst));string temp=dst+"."+Guid.NewGuid().ToString("N")+".tmp";
                            try {
                                Console.WriteLine("整理 "+tag+" / "+name);
                                if(split){
                                    if(!checkedFull){if(Hash(full)!=FullHash)throw new InvalidDataException("完整包的 SHA-256 有误。");checkedFull=true;}
                                    WriteSlice(full,wrappers,temp,Int32.Parse(name.Substring(9,2)));
                                }else if(!CreateHardLink(temp,src,IntPtr.Zero)){File.Copy(src,temp);}
                                if(new FileInfo(temp).Length!=Int64.Parse(c[3]) || Hash(temp)!=expected)throw new InvalidDataException("文件与该版本不符："+name);
                                File.Move(temp,dst);ok++;
                            }finally{if(File.Exists(temp))File.Delete(temp);}
                        }
                    }
                    MessageBox.Show("已整理 "+ok+" 个附件，缺少 "+missing+" 个。\n\n"+output+"\n\n将各文件夹里的 ZIP 上传到同名标签的 GitHub Release。","禾音附件整理");
                }
            }catch(Exception e){MessageBox.Show(e.Message,"禾音附件整理");}
        }
    }
}
