using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using D=System.Windows.Controls.Dock;

namespace OwlStudio {
partial class Main {
    ResearchPrefs46 researcher46=new ResearchPrefs46();
    bool researchReadError46;
    ResearchDigest46 autoReview46;
    DateTime retryReview46;
    string researchPath46 {get{return Path.Combine(store.Root,"research46.json");}}
    void ResearchLifeLoad(){
        try{
            var data=File.Exists(researchPath46)?Store.Read<ResearchPrefs46>(researchPath46):new ResearchPrefs46();
            if(data==null)throw new InvalidDataException();
            data.Validate();researcher46=data;researchReadError46=false;
        }catch{researcher46=new ResearchPrefs46();researchReadError46=true;}
    }
    bool SaveResearch46(ResearchPrefs46 candidate,bool quiet=false){
        if(!lifeBackupReady||researchReadError46){
            if(!quiet)Warn(researchReadError46?
                "科研偏好文件无法读取，已暂停写入。请关闭程序，备份并修复或移走 research46.json，再重新打开。":
                "升级前的配置备份未完成。请检查存储空间和文件夹写入权限，重新启动后再保存。");
            return false;
        }
        candidate.Validate();
        try{
            if(!testing)Store.Save(researchPath46,candidate);
            researcher46=candidate;researchReadError46=false;return true;
        }catch{
            if(!quiet)Warn("未能保存科研偏好，原设置仍然有效。请检查本机存储权限。");
            return false;
        }
    }
    static string ResearchMark46(Item item){return ResearchLogic46.Marked(item)?"★ ":"";}
    void PinResearch46(FrameworkElement header){
        var wrap=(DockPanel)scroller.Parent;
        wrap.Children.Remove(scroller);Dock(wrap,header,D.Top);wrap.Children.Add(scroller);
    }
    string MeetingStatus46(){
        if(!researcher46.Enabled)return "可设置固定组会。开会前一天，我会在本机检查近 7 天记录。";
        var when=ResearchLogic46.Meeting(researcher46,DateTime.Now);
        if(when==DateTime.MinValue)return "本次单次组会已过。可以设置下一场。";
        var line=(researcher46.Once?"单次":"每周"+days[researcher46.Weekday])+" · 下次 "+Book.Key(when)+" "+researcher46.Time;
        if(researcher46.Checked!=Book.Key(when))return line;
        if(autoReview46==null||autoReview46.End!=when.Date.AddDays(-1))return line+" · 已查漏";
        return line+"\n上次查漏：完成 "+autoReview46.Completed+" 项 · 总结 "+autoReview46.Notes+" 篇 · 待补 "+autoReview46.Missing.Count+" 天";
    }
    void OpenMeeting46(){
        var due=ResearchLogic46.PrepDue(researcher46,DateTime.Now);
        var end=due==DateTime.MinValue?today:due.Date.AddDays(-1);
        ReportPanel46(end.AddDays(-6),end);
    }
    void ResearchLifePulse(DateTime now){
        if(Focusing&&session46.Due(DateTime.UtcNow))FinishFocus(true);
        if(!lifeBackupReady||researchReadError46)return;
        ScheduleDesk46(now);
        try{MeetingPulse46(now);}
        catch(InvalidDataException){retryReview46=now.AddMinutes(10);}
        catch(ArgumentException){retryReview46=now.AddMinutes(10);}
        catch(InvalidOperationException){retryReview46=now.AddMinutes(10);}
    }
    void MeetingPulse46(DateTime now){
        DateTime when=ResearchLogic46.PrepDue(researcher46,now);
        if(when==DateTime.MinValue||now<retryReview46)return;
        // The preflight is silent and idempotent. No potentially sensitive text is cached.
        // If the app was closed, catch up before the meeting. Do not send a stale reminder.
        var start=when.Date.AddDays(-7);var end=when.Date.AddDays(-1);
        if(!ResearchLogic46.ValidRange(start,end))return;
        if(ResearchLogic46.Newer(when,researcher46.Checked)){
            autoReview46=ResearchLogic46.Digest(book,journal,start,end,false);
            var check=researcher46.Copy();check.Checked=Book.Key(when);
            if(!SaveResearch46(check,true)){retryReview46=now.AddMinutes(10);return;}
        }
        if(!ResearchLogic46.Newer(when,researcher46.Prompted)||now.Hour<7||now.Hour>=23||life.Preset==0||
           Focusing||pane!=null||alerts.Count!=0||rest!=null||!LifeVisualAllowed())return;
        // Re-check immediately before the one optional nudge, not from yesterday's snapshot.
        var report=ResearchLogic46.Digest(book,journal,start,end,false);
        var pending=researcher46.Copy();pending.Prompted=Book.Key(when);
        autoReview46=report;
        if(!SaveResearch46(pending,true)){retryReview46=now.AddMinutes(10);return;}
        string header=(when.Date==now.Date?"今天":"明天")+" "+researcher46.Time+" 有组会。";
        string body="近 7 天：已完成 "+report.Completed+" 项，标星 "+report.Starred+" 项，总结 "+report.Notes+" 篇。";
        if(report.Missing.Count>0)body+="\n"+String.Join("、",report.Missing.Select(d=>d.ToString("M/d")))+" 有完成事项，还没写总结。";
        else if(report.Completed+report.Notes+report.Starred==0)body="这 7 天还没有可汇总的记录。";
        Notice(header+"\n"+NicknameFor(2)+"翻了翻记录："+body,true,()=>ReportPanel46(start,end));
    }
    void MeetingSettings46(){
        var g=Open("组会前的小助手",null,false,442);
        var header=new StackPanel{Margin=M(17,6,17,1)};
        Stack(header,Btn("back","返回科研陪伴",Suggestions,"",0,27));
        var row=new DockPanel();
        var preview=MakeBirdFor(2,H<570?56:72);BindResearchPreview46(preview,Desk46.Meeting);
        Dock(row,preview,D.Left,10);
        var intro=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        Stack(intro,T(NicknameFor(2)+"的组会小本子",p.Ink,15,true));Info(intro,MeetingStatus46(),3);
        row.Children.Add(intro);Stack(header,Box(row,p.Tint(p.Accent,.09),10,9),4);PinResearch46(header);
        bool enabled=researcher46.Enabled,once=researcher46.Once;
        int weekday=researcher46.Weekday;
        var date=new TextBox{Text=researcher46.Date==""?Book.Key(today.AddDays(1)):researcher46.Date,MaxLength=10};
        var time=new TextBox{Text=researcher46.Time,MaxLength=5};
        var config=new StackPanel();
        Toggle(g,"启用组会前一天查漏",enabled,v=>{enabled=v;config.Visibility=v?Visibility.Visible:Visibility.Collapsed;});
        var selector=new Border();var weekly=new Border();var exact=DateRoll(date,true);
        Action<int> pickDay=null;
        pickDay=i=>{weekday=(i+1)%7;weekly.Child=Choice(new[]{"一","二","三","四","五","六","日"},i,pickDay);};
        pickDay((weekday+6)%7);
        Action<int> mode=null;
        mode=i=>{
            once=i==1;selector.Child=Choice(new[]{"每周固定","指定日期 · 仅一次"},i,mode);
            weekly.Visibility=once?Visibility.Collapsed:Visibility.Visible;
            exact.Visibility=once?Visibility.Visible:Visibility.Collapsed;
        };
        mode(once?1:0);Stack(config,selector,13);Stack(config,weekly,7);Stack(config,exact,7);
        Label(config,"组会时间 · 本机时区",12);Stack(config,Rollers(time,true),5);Info(config,WheelHelp,4);
        config.Visibility=enabled?Visibility.Visible:Visibility.Collapsed;Stack(g,config);
        Info(g,"前一天检查此前 7 个日历日（含前一天）。程序未运行时，会在开会前重新打开后补查。只在可打扰时轻声提醒一次，不会新增日程或向外发送内容。",12);
        var error=T("",p.Coral,12,true);error.TextWrapping=TextWrapping.Wrap;Stack(g,error,7);
        saveAction=()=>{
            var s=researcher46.Copy();s.Enabled=enabled;
            if(enabled){
                DateTime dt;
                if(!ResearchLogic46.Clock(time.Text.Trim(),out dt)){error.Text="请填 24 小时制时间，如 09:30。";return;}
                if(once&&!ResearchLogic46.Day(date.Text.Trim(),out dt)){error.Text="请选择有效组会日期。";return;}
                s.Once=once;s.Weekday=weekday;s.Time=time.Text.Trim();s.Date=date.Text.Trim();
                if(ResearchLogic46.Meeting(s,DateTime.Now)==DateTime.MinValue){error.Text="单次组会请选未来的日期和时间。";return;}
            }
            if(SaveResearch46(s))Suggestions();
        };
        Stack(g,Btn("check","保存组会设置",saveAction,"Ctrl+Enter",2,36),6);
        Stack(g,Btn("list","先看近七天提纲",()=>ReportPanel46(today.AddDays(-6),today),"不保存上方的修改",1,34),9);
    }
    void ReportPanel46(DateTime start,DateTime end,string confirmation=null){
        start=start.Date;end=end.Date;
        if(!ResearchLogic46.ValidRange(start,end)){Warn("请选择 1901 至 2199 年内、最长 366 天的有效区间。");return;}
        ResearchDigest46 report;
        try{report=ResearchLogic46.Digest(book,journal,start,end);}
        catch(InvalidDataException){Warn("记录较多，请把统计区间缩短后再试。");return;}
        var g=Open("组会周报 · 汇报提纲",null,false,492);
        var pinned=new StackPanel{Margin=M(17,6,17,2)};
        var heading=new DockPanel();
        Dock(heading,Btn("back","科研陪伴",Suggestions,"返回科研陪伴",0,27,12),D.Left,8);
        var summary=T(report.Range,p.Accent,13,true);
        summary.HorizontalAlignment=HorizontalAlignment.Right;heading.Children.Add(summary);
        Stack(pinned,heading);
        var a=new TextBox{Text=Book.Key(start),MaxLength=10};var b=new TextBox{Text=Book.Key(end),MaxLength=10};
        var prompt=T("完成 "+report.Completed+" 项 · 总结 "+report.Notes+" 篇 · 标星 "+report.Starred+" 项",p.Sub,12,true);
        prompt.TextWrapping=TextWrapping.Wrap;
        if(!String.IsNullOrWhiteSpace(confirmation)){prompt.Text=confirmation;prompt.MaxHeight=42;Tip(prompt,confirmation);}
        bool changed=false;
        Action sync=()=>{
            changed=a.Text.Trim()!=Book.Key(start)||b.Text.Trim()!=Book.Key(end);
            prompt.Text=changed?"区间已改动，点「应用日期」后再复制或导出。":"完成 "+report.Completed+" 项 · 总结 "+report.Notes+" 篇 · 标星 "+report.Starred+" 项";
        };
        a.TextChanged+=delegate{sync();};b.TextChanged+=delegate{sync();};
        Stack(pinned,Choice(new[]{"复制提纲","导出 Markdown","应用日期"},-1,i=>{
            if(i==2){
                DateTime x,y;
                if(!ResearchLogic46.Day(a.Text.Trim(),out x)||!ResearchLogic46.Day(b.Text.Trim(),out y)||!ResearchLogic46.ValidRange(x,y)){
                    prompt.Text="日期倒置或超出范围。请选择先后有序的 1 至 366 天。";return;
                }
                ReportPanel46(x,y);return;
            }
            if(changed){sync();return;}
            if(i==1){SaveCopy(report.Text,"组会提纲-"+Book.Key(start),"md");return;}
            try{Clipboard.SetText(report.Text);prompt.Text="已复制完整提纲。";}catch{prompt.Text="剪贴板正忙，请稍后重试或导出 Markdown。";}
        }),4);
        Stack(pinned,prompt,5);PinResearch46(pinned);
        int span=(end-start).Days+1;
        Stack(g,Choice(new[]{span==7?"前一周":"上一段","本周",span==7?"后一周":"下一段","近 7 天"},-1,i=>{
            if(i==3)ReportPanel46(today.AddDays(-6),today);
            else if(i==1)Weekly(today);
            else{int offset=i==0?-span:span;ReportPanel46(start.AddDays(offset),end.AddDays(offset));}
        }));
        Label(g,"区间起点 · 含当天",10);Stack(g,DateRoll(a,true),4);
        Label(g,"区间终点 · 含当天",9);Stack(g,DateRoll(b,true),4);
        Info(g,"只取本机记录。点清单的 ☆ 标星；未勾选的标星事项会注明「未完成」，不会计入成果。",8);
        if(report.Missing.Count>0){
            Label(g,"勾选了完成，还没写总结 · "+report.Missing.Count+" 天",12);
            DateButtons46(g,report.Missing,start,end);
        }
        var body=report.Text;
        if(body.Length>16000){
            // Avoid splitting a surrogate when previewing very large real journals.
            int n=Char.IsHighSurrogate(body[15999])?15999:16000;
            body=body.Substring(0,n)+"\n\n（长文预览已截断。复制或导出可保留完整提纲。）";
        }
        var preview=T(body,p.Ink,13);preview.TextWrapping=TextWrapping.Wrap;preview.TextTrimming=TextTrimming.None;preview.LineHeight=22;
        Stack(g,Box(preview,p.Base,10,13),11);
        if((end-start).Days==6){
            Label(g,"查看或补写这周的每日总结");
            DateButtons46(g,Enumerable.Range(0,7).Select(i=>start.AddDays(i)).ToList(),start,end);
            Stack(g,Choice(new[]{"复制逐日周报","另存逐日周报"},-1,i=>{
                if(changed){sync();return;}
                if(i==1){SaveCopy(Report(start),"周报-"+Book.Key(start),"md");return;}
                try{Clipboard.SetText(Report(start));prompt.Text="已复制逐日周报。";}catch{prompt.Text="剪贴板正忙，请稍后重试。";}
            }),10);
        }
        bool reported=researcher46.Reported==report.Key;
        if(report.Completed+report.Notes+report.Starred>0){
            Stack(g,Btn("check",reported?"已确认本次汇报":"我已做完这次组会汇报",()=>{
                if(changed){sync();return;}
                if(reported||!Ask("确认已经在组会上汇报了这段内容？仅记入本机纪念册，不会发送提纲。"))return;
                var s=researcher46.Copy();s.Reported=report.Key;
                if(SaveResearch46(s)){
                    LifeMilestone("meeting");ReportPanel46(start,end,"已确认本次汇报。"+ResearchLine46("meeting",opt.PetType));
                }
            },"只在实际汇报后确认",reported?1:4,36),12);
        }
        Stack(g,Btn("calendar","设置组会日期与时间",MeetingSettings46,"",1),8);
    }
    void DateButtons46(Panel g,List<DateTime> entries,DateTime start,DateTime end){
        if(entries.Count==0)return;
        var host=new Border();Stack(g,host,4);Action<int> page=null;
        page=index=>{
            var part=entries.Skip(index*14).Take(14).ToList();
            var block=new StackPanel();
            Stack(block,Choice(part.Select(d=>d.ToString("M/d")).ToArray(),-1,i=>{
                Journal46(part[i],()=>ReportPanel46(start,end));
            },Math.Min(7,part.Count)));
            if(entries.Count>14)Stack(block,Choice(new[]{"上页","第 "+(index+1)+" / "+((entries.Count+13)/14)+" 页","下页"},-1,i=>{
                page(Math.Max(0,Math.Min((entries.Count-1)/14,index+i-1)));
            }),3);
            host.Child=block;
        };page(0);
    }
}
}
