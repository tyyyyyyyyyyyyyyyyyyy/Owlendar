using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
namespace OwlStudio {
public partial class Store {
    public string Library{get;private set;}
    string Pointer{get{return Path.Combine(Root,"library-path.json");}}
    public string Journal{get{return Path.Combine(Library,"journal.json");}}
    void Locate(){
        Library=Root;if(!File.Exists(Pointer))return;
        string dir=Read<string>(Pointer);
        if(!Directory.Exists(dir)||!File.Exists(Path.Combine(dir,"agenda.json"))||!File.Exists(Path.Combine(dir,"journal.json")))throw new DirectoryNotFoundException();
        Library=dir;
    }
    public void Relocate(string parent,Book book,Dictionary<string,Daily> journal){
        var target=Path.Combine(parent,"Owlendar-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,5));
        if(!Directory.Exists(parent)||Directory.Exists(target))throw new IOException();
        Directory.CreateDirectory(target);
        string file=Path.Combine(target,"agenda.json"),notes=Path.Combine(target,"journal.json");
        Export(file,book.Rows);Export(notes,journal);
        if(Json().Serialize(Book.Load(file))!=Json().Serialize(book.Rows)||Json().Serialize(Read<Dictionary<string,Daily>>(notes))!=Json().Serialize(journal))throw new IOException();
        Save(Pointer,target);Library=target;
    }
}
partial class Main {
    void LocationPanel(Panel g){
        Label(g,"当前日程库  ·  "+book.All().Count()+" 条日程，"+journal.Count+" 篇总结",0);
        var path=T(store.Library,p.Ink);path.TextWrapping=TextWrapping.Wrap;path.TextTrimming=TextTrimming.None;
        Stack(g,Box(path,p.Base,8,10),8);
        Stack(g,Choice(new[]{"打开文件夹","更换位置"},-1,i=>{
            try{
                if(i==0){System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(store.Library){UseShellExecute=true});return;}
                if(journalLocked49){Recovery49();return;}
                using(var pick=new System.Windows.Forms.FolderBrowserDialog{Description="选择保存位置，程序会在这里新建独立的日程库文件夹"}){
                    if(pick.ShowDialog()!=System.Windows.Forms.DialogResult.OK)return;
                    if(!Ask("在这个位置新建日程库并切换？\n"+pick.SelectedPath+"\n日程与总结将复制过去，原文件留作备份，不再同步。"))return;
                    store.Relocate(pick.SelectedPath,book,journal);Files();
                }
            }catch{Warn("未能打开或切换目录，请确认磁盘已连接、文件夹可读写。");}
        }),8);
        Info(g,"平时直接编辑，自动保存到上方文件夹。更换位置会复制日程和总结并切换保存目录。图片仍引用原路径，聊天、草稿、邮箱和设置留在本机。");
        Label(g,"导入与备份");
        Info(g,"首次从原版迁移，选 calendar_data.json。相同记录跳过，改过的记录会保留两份。导出只生成副本，不改变保存位置。",5);
        Stack(g,Btn("download","导入日程 JSON",Import,"",2,36),9);
        Stack(g,Btn("upload","备份日程 JSON",Export,"",1),8);
        if(!journalLocked49)Stack(g,Btn("upload","备份每日总结 JSON",()=>SaveCopy(journal,"journal","json"),"",1),8);
        Stack(g,Btn("download","导入每日总结",ImportJournal,"",1),8);
    }
}
}
