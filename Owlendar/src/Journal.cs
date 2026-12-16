using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System.Text;
using System.IO;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
public class Daily {
    public string Work="",Findings="",Plan="",Issues="",NextWeek="";
    public bool Empty(){return string.IsNullOrWhiteSpace(Work)&&string.IsNullOrWhiteSpace(Findings)&&string.IsNullOrWhiteSpace(Plan)&&string.IsNullOrWhiteSpace(Issues)&&string.IsNullOrWhiteSpace(NextWeek);}
}
partial class Main {
    Dictionary<string,Daily> journal=new Dictionary<string,Daily>();
    bool journalLocked49;
    void LoadJournal(){
        try{if(File.Exists(store.Journal))journal=ReadNotes(store.Journal);}
        catch{journalLocked49=true;loadProblems+="每日总结 ";}
    }
    static Dictionary<string,Daily> ReadNotes(string path){
        var notes=Store.Read<Dictionary<string,Daily>>(path);DateTime dt;
        if(notes==null||notes.Any(i=>!Book.Parse(i.Key,out dt)||i.Value==null||i.Value.Empty()))throw new InvalidDataException();
        return notes;
    }
    void ImportJournal(){
        if(journalLocked49){Recovery49();return;}
        var path=PickJson("journal.json");if(path==null)return;
        try{
            var incoming=ReadNotes(path);var copy=new Dictionary<string,Daily>(journal);
            foreach(var i in incoming)if(!copy.ContainsKey(i.Key))copy.Add(i.Key,i.Value);
            if(Ask("导入 "+(copy.Count-journal.Count)+" 篇总结？已有日期会跳过。")){
                bool added=copy.Count>journal.Count;Store.Save(store.Journal,copy);journal=copy;Draw();Files();if(added)LifeMilestone("journal");
            }
        }catch{Warn("无法读取总结，请选择每日总结备份 JSON。");}
    }

    void Journal(DateTime date){Journal46(date,null);}
    void Journal46(DateTime date,Action back){
        if(journalLocked49){Recovery49();return;}
        var g=Open("每日总结  ·  "+date.ToString("M月d日"),null,false,416);
        string key=Book.Key(date);Daily note;
        if(!journal.TryGetValue(key,out note))note=new Daily();
        var done=book.On(date).Where(i=>i.Done).Select(i=>i.Title).ToArray();
        Stack(g,Btn("back",back==null?"返回 · 不保存":"返回上页 · 不保存",()=>{
            if(back==null)Dismiss();else back();
        },"",0,26,12));
        Stack(g,T(key+"   周"+days[(int)date.DayOfWeek],p.Accent,14,true),5);
        Info(g,done.Length==0?"还没有勾选完成的日程，可以直接写下今天做过的事。":"当日已完成 "+done.Length+" 项\n"+string.Join("\n",done.Select(t=>"✓  "+t)),8);
        Func<string,string,int,TextBox> field=(name,value,h)=>{
            Label(g,name);var box=new TextBox{Text=value??"",AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,Height=h,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxLength=18000};
            Stack(g,Field(box),5);box.VerticalContentAlignment=VerticalAlignment.Top;return box;
        };
        var work=field("今天实际做了什么",note.Work,83);
        var result=field("结果、发现或卡住的地方",note.Findings,63);
        var plan=field("下一步 / 组会上想问什么",note.Plan,58);
        var issues=field("遗留问题 · 可选，单列到组会提纲",note.Issues,53);
        var nextWeek=field("下周计划 · 可选，单列到组会提纲",note.NextWeek,53);
        Func<bool> save=()=>{
            var data=new Daily{Work=work.Text.Trim(),Findings=result.Text.Trim(),Plan=plan.Text.Trim(),Issues=issues.Text.Trim(),NextWeek=nextWeek.Text.Trim()};
            if(data.Empty()&&journal.ContainsKey(key)&&!Ask("清空当天的总结？"))return false;
            var copy=new Dictionary<string,Daily>(journal);
            if(data.Empty())copy.Remove(key);else copy[key]=data;
            try{Store.Save(store.Journal,copy);}catch{Warn("总结未能保存，请检查日程库是否可写。");return false;}
            journal=copy;Draw();if(!data.Empty())LifeMilestone("journal");return true;
        };
        saveAction=()=>{
            if(!save())return;
            if(back!=null){back();return;}
            Dismiss();
            if(journal.ContainsKey(key)&&LifeVisualAllowed()){
                string line=ResearchLine46("journal",opt.PetType);
                if(line!="")LifeShowCaption(line,4.5);
            }
        };
        var bar=new StackPanel{Margin=M(16,8,16,12)};
        Stack(bar,Choice(new[]{"前一天","后一天","组会周报"},-1,i=>{
            if(!save())return;
            if(i==2)Weekly(date);
            else{var nx=date.AddDays(i==0?-1:1);if(nx.Year>=1901&&nx.Year<=2199)Journal46(nx,back);}
        }));
        Stack(bar,Btn("check","保存总结",saveAction,"Ctrl+Enter",2,36),7);
        var dock=(DockPanel)scroller.Parent;dock.Children.Remove(scroller);Dock(dock,bar,D.Bottom);dock.Children.Add(scroller);
    }
    string Report(DateTime start){
        var b=new StringBuilder();
        b.AppendLine("# 组会周报  "+Book.Key(start)+" 至 "+Book.Key(start.AddDays(6)));
        for(int j=0;j<7;j++){
            DateTime d=start.AddDays(j);Daily n;
            journal.TryGetValue(Book.Key(d),out n);
            var items=book.On(d).Where(i=>i.Done).ToList();
            if(n==null&&items.Count==0)continue;
            b.AppendLine().AppendLine("## "+Book.Key(d)+"  周"+days[(int)d.DayOfWeek]);
            foreach(var item in items)b.AppendLine("- 已完成  "+item.Title);
            if(n==null)continue;
            if(n.Work!="")b.AppendLine("工作记录  "+n.Work);
            if(n.Findings!="")b.AppendLine("结果与问题  "+n.Findings);
            if(n.Plan!="")b.AppendLine("下一步与讨论  "+n.Plan);
            if(!String.IsNullOrWhiteSpace(n.Issues))b.AppendLine("遗留问题  "+n.Issues);
            if(!String.IsNullOrWhiteSpace(n.NextWeek))b.AppendLine("下周计划  "+n.NextWeek);
        }
        return b.ToString();
    }
    void Weekly(DateTime date){
        DateTime firstDay=date.Date.AddDays(-((int)date.DayOfWeek+6)%7);
        DateTime lastDay=firstDay.AddDays(6);
        if(firstDay.Year<1901)firstDay=new DateTime(1901,1,1);
        if(lastDay.Year>2199)lastDay=new DateTime(2199,12,31);
        ReportPanel46(firstDay,lastDay);
    }
    void Useful(){
        var g=Open("实用工具",Useful);
        Stack(g,Btn("list","写今天的总结",()=>Journal(today),"",2),8);
        Stack(g,Btn("calendar","组会周报",()=>Weekly(today),"",4),8);
        Stack(g,Btn("clock","科研陪伴 · 专注与组会设置",Suggestions,"",1),8);
        Switch(g,"日期旁显示总结标记",opt.MarkNotes,v=>{opt.MarkNotes=v;Change();});
        Switch(g,"底栏显示周报快捷入口",opt.ShowWeekly,v=>{opt.ShowWeekly=v;Change();});
        Switch(g,"晚上提醒写总结",opt.Evening,v=>{opt.Evening=v;Change();});
        if(opt.Evening){
            var time=new TextBox{Text=opt.ReviewTime};Stack(g,Rollers(time,true),8);Info(g,WheelHelp,4);
            time.TextChanged+=delegate{DateTime dt;if(DateTime.TryParseExact(time.Text,"HH:mm",null,System.Globalization.DateTimeStyles.None,out dt)){opt.ReviewTime=time.Text;Change(false);}};
            Info(g,"当日还没写总结时，在设定时间弹窗一次。");
        }
        Stack(g,Btn("clock","休息提醒",RestSettings,"",1),13);
        Stack(g,Btn("folder","数据位置与备份",Files,"",1),8);
        Stack(g,Btn("lock","开机启动检查",DesktopOptions,"",1),8);
    }
    DateTime nudged,pendingReview46;
    void PromptReview(DateTime now){
        if(!opt.Evening||nudged==today||journal.ContainsKey(Book.Key(today))){pendingReview46=DateTime.MinValue;return;}
        if(now.ToString("HH:mm")==opt.ReviewTime)pendingReview46=today;
        if(pendingReview46!=today||Focusing||life.Dnd||life.Presentation||lifeFullScreen)return;
        if(alerts.Count>0&&now.ToString("HH:mm")!=opt.ReviewTime)return;
        pendingReview46=DateTime.MinValue;nudged=today;Notice("今天有哪件事值得带到组会上？\n在今日清单里写下每日总结吧。",false);
    }
}
}
