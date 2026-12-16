using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using Microsoft.Win32;
using D=System.Windows.Controls.Dock;
using Row=System.Collections.Generic.Dictionary<string,object>;
namespace OwlStudio {
partial class Main {
    void DatePick(TextBox box,FrameworkElement picker){
        DateTime dt;if(!Book.Parse(box.Text,out dt)||dt.Year<1901||dt.Year>2199)dt=today;
        var popup=new System.Windows.Controls.Primitives.Popup{PlacementTarget=picker,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom,StaysOpen=false,AllowsTransparency=true};
        var cal=new System.Windows.Controls.Calendar{SelectedDate=dt,DisplayDate=dt,DisplayDateStart=new DateTime(1901,1,1),DisplayDateEnd=new DateTime(2199,12,31)};
        cal.FirstDayOfWeek=opt.Start==1?DayOfWeek.Monday:DayOfWeek.Sunday;
        cal.SelectedDatesChanged+=delegate{if(cal.SelectedDate.HasValue){box.Text=Book.Key(cal.SelectedDate.Value);popup.IsOpen=false;}};
        popup.Child=Box(cal,p.Hover,9,6);popup.IsOpen=true;
    }
    string PickJson(string name){
        var file=new OpenFileDialog{Title="选择 "+name,Filter="JSON 文件|*.json",CheckFileExists=true};
        if(file.ShowDialog(this)!=true)return null;
        if(Path.GetFileName(file.FileName).Equals("calendar_config.json",StringComparison.OrdinalIgnoreCase)){Warn("不读取原版邮箱配置，请选择 "+name);return null;}
        return file.FileName;
    }
    void SaveCopy(object value,string label,string ext){
        var file=new SaveFileDialog{Title="另存为新文件",FileName=label+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"."+ext,Filter=ext+"|*."+ext,OverwritePrompt=false};
        if(file.ShowDialog(this)!=true)return;
        try{
            if(ext=="json")Store.Export(file.FileName,value);
            else using(var output=new FileStream(file.FileName,FileMode.CreateNew,FileAccess.Write))
            using(var w=new StreamWriter(output,new UTF8Encoding(false)))w.Write((string)value);
            Warn("已导出。");
        }catch{Warn("请用新的文件名保存，并确认目标位置可写。");}
    }
    void SaveRange(Row row,DateTime start,DateTime end){
        if(start==end){book.Add(start,row);return;}
        string id=Guid.NewGuid().ToString("N");string time=Book.Str(row,"remind_datetime");
        for(DateTime d=start;d<=end;d=d.AddDays(1)){
            var copy=new Row(row);if(d!=start)copy.Remove("progress_note");copy["group_id"]=id;
            if(time.Length>=16)copy["remind_datetime"]=Book.Key(d)+time.Substring(10);
            book.Add(d,copy);
        }
    }
    List<Item> Group(string id){return book.All().Where(i=>id!=""&&Book.Str(i.R,"group_id")==id).ToList();}
    void UpdateGroup(string id,Row row){
        string time=Book.Str(row,"remind_datetime");
        foreach(var item in Group(id)){
            foreach(string key in new[]{"text","tag_color","image_path","is_countdown","countdown_date","remind_method"})if(row.ContainsKey(key))item.R[key]=row[key];
            string stamp=time.Length>=16?Book.Key(item.Day)+time.Substring(10):"";
            if(stamp!=item.Stamp)item.R["reminded"]=false;
            item.R["remind_datetime"]=stamp;
        }
    }
    static bool LocalPhoto(string file){
        return !string.IsNullOrEmpty(file)&&System.Text.RegularExpressions.Regex.IsMatch(file,@"^[A-Za-z]:[\\/]")&&
            new[]{"png","jpeg","jpg","bmp","gif","webp"}.Contains(Path.GetExtension(file).TrimStart('.').ToLowerInvariant())&&
            new DriveInfo(file.Substring(0,1)).DriveType==DriveType.Fixed;
    }
    static BitmapImage Photo(string path,int width){
        try{
            if(!LocalPhoto(path)||!File.Exists(path)||new FileInfo(path).Length>40*1024*1024)return null;
            var source=new BitmapImage();
            using(var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite)){
                source.BeginInit();source.CacheOption=BitmapCacheOption.OnLoad;source.DecodePixelWidth=width;source.StreamSource=input;source.EndInit();
            }
            source.Freeze();return source;
        }catch{return null;}
    }
    void ImageEditor(Row row,StackPanel g){
        g.Children.Clear();
        var head=new DockPanel();
        Dock(head,Btn("photo","选图",()=>{
            var dialog=new OpenFileDialog{Title="选择本机硬盘图片",Filter="图片|*.png;*.jpg;*.jpeg;*.bmp;*.gif"};
            if(dialog.ShowDialog(this)!=true)return;
            if(Photo(dialog.FileName,320)==null){Warn("请使用本机硬盘上 40 MB 以内的有效图片。");return;}
            row["image_path"]=dialog.FileName;ImageEditor(row,g);
        },"保留本机路径",1,29,12),D.Right);
        string path=Book.Str(row,"image_path");
        if(path!="")Dock(head,Btn("","清除",()=>{row["image_path"]="";ImageEditor(row,g);},"",3,29,12),D.Right);
        head.Children.Add(T("图片附件",p.Ink));g.Children.Add(head);
        if(path=="")return;
        var img=Photo(path,640);
        if(img==null){Info(g,"图片不可用，原路径仍保留。");return;}
        var thumb=new Image{Source=img,MaxHeight=135};
        Click(thumb,()=>{
            var full=Photo(path,1700);if(full==null)return;
            var view=new Window{Title="图片预览",Owner=this,Width=Math.Min(W,880),Height=Math.Min(H,660),Background=Brush(p.Base),WindowStartupLocation=WindowStartupLocation.CenterOwner,Content=new Image{Source=full}};
            view.KeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Escape)view.Close();};view.ShowDialog();
        });
        Stack(g,thumb,6);Tip(thumb,"点击放大");
    }
    string IcsText(){
        var b=new StringBuilder();
        Action<string> line=s=>{
            int n=0;var tokens=System.Globalization.StringInfo.GetTextElementEnumerator(s);
            while(tokens.MoveNext()){
                string token=tokens.GetTextElement();int k=Encoding.UTF8.GetByteCount(token);
                if(n+k>75){b.Append("\r\n ");n=1;}b.Append(token);n+=k;
            }
            b.Append("\r\n");
        };
        line("BEGIN:VCALENDAR");line("VERSION:2.0");line("PRODID:-//Owlendar//Fusion//ZH");
        foreach(var item in book.All()){
            DateTime start=item.Day;
            if(item.Series){
                int count=0;while(count++<370&&!Book.Matches(item.R,start))start=start.AddDays(1);
                if(!Book.Matches(item.R,start))continue;
            }
            line("BEGIN:VEVENT");line("UID:"+Guid.NewGuid().ToString("N")+"@owlendar.local");
            line("DTSTAMP:"+DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'"));
            string time=item.Time==""?"":"T"+item.Time.Replace(":","")+"00";
            line("DTSTART"+(time==""?";VALUE=DATE":"")+":"+start.ToString("yyyyMMdd")+time);
            line("SUMMARY:"+(item.Done?"[完成] ":"")+item.Title.Replace("\\","\\\\").Replace("\r","").Replace("\n","\\n").Replace(",","\\,").Replace(";","\\;"));
            if(item.Series){
                var rule=Book.Rule(item.R);string type=Book.Str(rule,"type");
                string freq=type=="weekly"?"WEEKLY":type=="monthly"?"MONTHLY;BYMONTHDAY="+Book.Num(rule,"month_day",item.Day.Day):type=="daily"?"DAILY":type=="interval"?"DAILY;INTERVAL="+Book.Num(rule,"step",1):"DAILY;BYDAY=MO,TU,WE,TH,FR";
                line("RRULE:FREQ="+freq);
                foreach(var date in Book.Str(item.R,"studio_skip").Split('|')){
                    DateTime dt;if(Book.Parse(date,out dt))line("EXDATE"+(time==""?";VALUE=DATE":"")+":"+dt.ToString("yyyyMMdd")+time);
                }
            }
            line("END:VEVENT");
        }
        line("END:VCALENDAR");return b.ToString();
    }
    void Ics(){SaveCopy(IcsText(),"Owlendar","ics");}
}
}
