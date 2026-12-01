using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
namespace HeyinDownload {
    internal static class Downloader {
        [STAThread] static void Main(){
            Console.OutputEncoding=new UTF8Encoding(false);Console.Title="禾音 2.4.0 · 完整包下载";
            try {
                Application.EnableVisualStyles();
                string folder=AppDomain.CurrentDomain.BaseDirectory,config=Path.Combine(folder,"repo.txt");
                string repo=File.Exists(config)?File.ReadAllText(config).Trim():"";
                using(var d=new SaveFileDialog{Title="选择完整包保存位置",FileName="禾音_2.4.0_完整安装包.zip",Filter="ZIP 文件 (*.zip)|*.zip",AddExtension=true}){
                    if(d.ShowDialog()!=DialogResult.OK)return;
                    Console.WriteLine("保存到："+d.FileName);
                    MergeCore.Run(d.FileName,repo,folder,Console.WriteLine);
                    MessageBox.Show("完整包已通过校验，请全部提取后运行安装程序。\n\n"+d.FileName,"禾音下载完成");
                }
            }catch(Exception e){MessageBox.Show(e.Message+"\n\n再次运行并选择相同文件名可从已完成的分卷继续。","禾音下载提示");}
        }
    }
}
