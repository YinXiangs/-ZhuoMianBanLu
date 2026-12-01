using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
namespace HeyinDownload {
    internal static class MergeCore {
        internal const long Total = 6170147175L, Block = 461373440L;
        internal const string FinalHash = "586837a6ca8dd6722eb20e890f099b4b9d9f85655674b2bc4abd50442e9b9f23";
        static readonly HttpClient Client=new HttpClient { Timeout=TimeSpan.FromMinutes(45) };
        static string Hex(byte[] bytes) { return BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant(); }
        static string Name(int n) { return n==12 ? "Heyin240_12-entry.zip" : String.Format("Heyin240_{0:00}.zip",n); }
        static string FindLocal(int n,string[] folders) {
            foreach(var folder in folders) foreach(var name in n==12?new[]{Name(n),"禾音_2.4.0_合并入口.zip","Heyin240_12.zip"}:new[]{Name(n)}) {
                if(String.IsNullOrEmpty(folder))continue;
                string path=Path.Combine(folder,name);if(File.Exists(path))return path;
            }
            return null;
        }
        static void Download(string repo,int n,string temp,Action<string> log) {
            if(repo=="") throw new FileNotFoundException("缺少第 "+n+" 卷。请把它保存到输出文件所在的文件夹，再运行一次。");
            var uri="https://github.com/"+repo+"/releases/download/v2.4.0/"+Name(n);
            for(int attempt=1;;attempt++) {
                try {
                    using(var response=Client.GetAsync(uri,HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult()){
                        if(response.StatusCode==HttpStatusCode.NotFound)throw new FileNotFoundException("GitHub Release 缺少 "+Name(n)+"。");
                        response.EnsureSuccessStatusCode();
                        using(var input=response.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                        using(var dest=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                            var buffer=new byte[131072];int count;long received=0,last=0;
                            while((count=input.Read(buffer,0,buffer.Length))>0){
                                dest.Write(buffer,0,count);received+=count;
                                if(received-last>=16*1048576){log("第 "+n+"/14 卷已下载 "+(received/1048576)+" MiB");last=received;}
                            }
                        }
                    }
                    return;
                } catch(FileNotFoundException){throw;}
                catch(Exception e) when(attempt<3 && (e is HttpRequestException || e is IOException || e is System.Threading.Tasks.TaskCanceledException)){
                    if(File.Exists(temp))File.Delete(temp);log("第 "+n+" 卷传输中断，正在重试。");Thread.Sleep(attempt*1000);
                }
            }
        }
        static void Append(ZipArchive zip,FileStream output,int n) {
            var part=zip.GetEntry("volume.bin");long expected=n==14?Total-13*Block:Block;
            if(part==null || part.Length!=expected)throw new InvalidDataException("第 "+n+" 卷长度有误。");
            using(var input=part.Open())using(var sha=SHA256.Create()){
                var buffer=new byte[131072];long bytes=0;int count;
                while((count=input.Read(buffer,0,buffer.Length))>0){output.Write(buffer,0,count);sha.TransformBlock(buffer,0,count,buffer,0);bytes+=count;}
                sha.TransformFinalBlock(buffer,0,0);
                if(bytes!=expected || Hex(sha.Hash)!=PartHashes.Values[n-1])throw new InvalidDataException("第 "+n+" 卷校验失败，请重新下载该卷。");
            }
        }
        internal static void Run(string destination,string repo,string localFolder,Action<string> log) {
            destination=Path.GetFullPath(destination);repo=(repo??"").Trim();
            if(repo!="" && (!Regex.IsMatch(repo,@"\A[A-Za-z0-9][A-Za-z0-9-]*/[A-Za-z0-9_.-]+\z") || repo.EndsWith("/.") || repo.EndsWith("/..")))throw new InvalidDataException("仓库名无效。请重新从下载页获取工具。");
            if(File.Exists(destination))throw new IOException("该目标文件已存在，请选择其他文件名。");
            ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
            string partial=destination+".heyin240.partial";
            var parent=new DirectoryInfo(localFolder).Parent;
            var folders=new[]{localFolder,Path.GetDirectoryName(destination),parent==null?null:parent.FullName};
            using(var output=new FileStream(partial,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)){
                if(output.Length>Total)throw new InvalidDataException("暂存文件超出预计大小，请另选保存文件名。");
                int done=output.Length==Total?14:(int)(output.Length/Block);
                output.SetLength(done==14?Total:Block*done);output.Position=output.Length;
                for(int n=done+1;n<=14;n++){
                    long start=output.Position;string temp=partial+".transfer";
                    try {
                        if(File.Exists(temp))File.Delete(temp);
                        string local=FindLocal(n,folders);
                        if(local==null){log("正在下载第 "+n+"/14 卷…");Download(repo,n,temp,log);local=temp;}
                        log("正在合并并校验第 "+n+"/14 卷…");
                        using(var file=File.OpenRead(local))using(var zip=new ZipArchive(file,ZipArchiveMode.Read)){
                            var inner=n==12?zip.GetEntry("Heyin240_12.zip"):null;
                            if(inner==null)Append(zip,output,n);
                            else using(var spool=new FileStream(temp+".inner",FileMode.Create,FileAccess.ReadWrite,FileShare.None,131072,FileOptions.DeleteOnClose)){
                                using(var s=inner.Open()){s.CopyTo(spool);}spool.Position=0;
                                using(var innerZip=new ZipArchive(spool,ZipArchiveMode.Read,true)){Append(innerZip,output,n);}
                            }
                        }
                        output.Flush(true);
                    }catch{output.SetLength(start);throw;}
                    finally {if(File.Exists(temp))File.Delete(temp);}
                }
                log("正在校验完整 ZIP 的 SHA-256…");output.Position=0;
                using(var sha=SHA256.Create())if(output.Length!=Total || Hex(sha.ComputeHash(output))!=FinalHash){
                    output.SetLength(0);throw new InvalidDataException("完整 ZIP 校验失败，再次运行将从头合并。");
                }
            }
            File.Move(partial,destination);
        }
    }
}
