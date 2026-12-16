using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using D=System.Windows.Controls.Dock;

namespace OwlStudio {
partial class Main {
    readonly ResearchClock46 session46=new ResearchClock46();
    DateTime focusEnd {
        get{return session46.Deadline;}
        set{session46.Deadline=value.ToUniversalTime();}
    }
    string focusTitle="",lastFocus46="";
    TextBlock focusBadge,focusClock;
    bool Focusing {get{return session46.Running;}}
    int focusPick,focusPet46=-1;
    bool freeFocus46;
    int Buddy46 {get{return researcher46.Companion<0?opt.PetType:researcher46.Companion;}}
    string BuddyCaption46(int pet){
        return pet==3?"仅计时":NicknameFor(pet)+new[]{" · 点灯读书"," · 安静嗑瓜子"," · 在电脑前工作"}[pet];
    }
    string ResearchLine46(string key,int pet){
        if(testing||!life.Words||!LifeVisualAllowed(true)||pet<0||pet>2||Focusing)return "";
        return Memory46Line(key,pet)??"";
    }
    void RefreshFocus(){
        if(!Focusing)return;
        string text=session46.Label(DateTime.UtcNow);
        if(focusClock!=null&&focusClock.Text!=text)focusClock.Text=text;
        string badge=(session46.Paused?"Ⅱ ":session46.CountUp?"↑ ":"")+text;
        if(focusBadge!=null&&focusBadge.Text!=badge)focusBadge.Text=badge;
    }
    void SetFocus(string title){
        if(Focusing)return;
        LifeFocusPause();focusTitle=title??"";focusPet46=Buddy46;
        session46.Start(DateTime.UtcNow,researcher46.CountUp,opt.FocusMinutes);
        finishStart46=DateTime.MinValue;deskUntil46=DateTime.MinValue;lastFocus46="";
        if(rest!=null)rest.Close();
        Draw();Suggestions();
    }
    void PauseFocus46(){
        if(!Focusing)return;
        DateTime now=DateTime.UtcNow;
        if(session46.Due(now)){FinishFocus(true);return;}
        session46.Toggle(now);
        Suggestions();RefreshFocus();
    }
    void FinishFocus(bool elapsed){
        if(!Focusing)return;
        DateTime utc=DateTime.UtcNow;
        bool up=session46.CountUp,completed=elapsed||session46.Due(utc);
        var duration=session46.Finish(utc);
        if(up&&duration.TotalSeconds<1)completed=false;
        lastTrip=lastTip=DateTime.Now;deferred=DateTime.MinValue;
        bool open=panelState==Suggestions;
        lastFocus46=(completed?"已专注 ":"提前结束 · 已专注 ")+ResearchClock46.Format(duration);
        focusTitle="";focusClock=null;
        finishSecond46=duration.TotalSeconds;
        bool animate=focusPet46<3&&!life.Reduced&&LifeVisualAllowed(true);
        finishStart46=animate&&duration.TotalSeconds>=1?utc:DateTime.MinValue;
        bool notify=completed&&!up&&!open&&pane==null&&!life.Dnd&&!life.Presentation&&!lifeFullScreen;
        string line=completed&&(open||notify)?ResearchLine46("focus",focusPet46):"";
        Draw();if(open)FocusPanel46(line);
        // Completing time never marks a calendar task done. Only deliberate count-up finishes
        // and elapsed countdowns qualify; cancelling a countdown grants no milestone.
        if(completed)LifeMilestone("focus");
        if(notify)Notice(lastFocus46+"。"+(line==""?"":"\n"+line),true);
    }
    void FocusTick(){
        if(Focusing){
            if(session46.Due(DateTime.UtcNow)){FinishFocus(true);return;}
            if(WindowState!=WindowState.Minimized)RefreshFocus();
        }
        ResearchMotion46();
    }
    IEnumerable<DateTime> MissingReviews(){
        for(int i=0;i<7;i++){
            var d=today.AddDays(-i);Daily n;
            if((!journal.TryGetValue(Book.Key(d),out n)||n==null||n.Empty())&&book.On(d).Any(e=>e.Done))yield return d;
        }
    }
    List<Item> FocusItems(){
        return book.On(today).Where(i=>!i.Done).OrderBy(i=>i.Time==""?"99":i.Time).ToList();
    }
    // The original toolbar and the new Life Center share one session and one timer.
    void ResearchLifePanel(){Suggestions();}
    void Suggestions(){FocusPanel46("");}
    void FocusPanel46(string justFinished){
        var g=Open("科研陪伴",Suggestions,false,448);
        int pet=Focusing?focusPet46:Buddy46;
        var pinned=new StackPanel{Margin=M(18,7,18,3)};
        var title=new DockPanel();
        if(pet!=3){
            var preview=MakeBirdFor(pet,H<570?62:82);
            BindResearchPreview46(preview,Desk46.Focus);
            Dock(title,preview,D.Left,13);
        }
        var line=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        var caption=T(BuddyCaption46(pet),p.Ink,15,true);
        Tip(caption,caption.Text);Stack(line,caption);
        if(Focusing){
            var display=T("",p.Accent,H<570?20:25,true);focusClock=display;
            display.Unloaded+=delegate{if(focusClock==display)focusClock=null;};
            Stack(line,display,1);RefreshFocus();
            Stack(line,T((session46.Paused?"已暂停 · ":"")+(session46.CountUp?"正计时":"倒计时"),p.Sub,12),1);
        }else{
            focusClock=null;
            Info(line,lastFocus46==""?"今天先做一件小事。":lastFocus46,3);
            if(!String.IsNullOrWhiteSpace(justFinished)){
                var done=T(justFinished,p.Accent,12);done.TextWrapping=TextWrapping.Wrap;done.MaxHeight=36;
                Tip(done,justFinished);Stack(line,done,3);
            }
        }
        title.Children.Add(line);
        Stack(pinned,Box(title,p.Tint(p.Accent,.09),12,H<570?7:11),3);
        if(Focusing)Stack(pinned,Choice(new[]{session46.Paused?"继续":"暂停",session46.CountUp?"结束并完成":"提前结束"},-1,i=>{
            if(i==0)PauseFocus46();else FinishFocus(session46.CountUp);
        }),6);
        PinResearch46(pinned);
        if(Focusing){
            Info(g,focusTitle==""?"自由专注":focusTitle,0);
        }else{
            var items=FocusItems();focusPick=items.Count==0?0:focusPick%items.Count;
            var task=items.Count==0||freeFocus46?null:items[focusPick];
            if(items.Count!=0){
                Stack(g,Choice(new[]{"今天的待办","自由专注"},freeFocus46?1:0,i=>{freeFocus46=i==1;Suggestions();}));
                if(task!=null){
                    var t=T((task.Time==""?"":task.Time+"  ")+task.Title,p.Accent,14,true);
                    t.TextWrapping=TextWrapping.Wrap;t.LineHeight=22;t.MaxHeight=66;Tip(t,t.Text);Stack(g,t,7);
                    if(items.Count>1)Stack(g,Btn("next","换一项  ·  "+(focusPick+1)+" / "+items.Count,()=>{focusPick++;Suggestions();},"",0,28,12),3);
                }
            }else Info(g,"今天没有待办，可以自由安排一段时间。",0);
            Stack(g,Choice(new[]{"倒计时","正计时"},researcher46.CountUp?1:0,i=>{
                var s=researcher46.Copy();s.CountUp=i==1;if(SaveResearch46(s))Suggestions();
            }),10);
            if(!researcher46.CountUp)Gauge(g,"倒计时长",opt.FocusMinutes,5,90,5," 分钟",v=>opt.FocusMinutes=v);
            Stack(g,Btn("clock","开始专注",()=>SetFocus(task==null?"":task.Title),"",2,37),8);
        }
        Label(g,"陪伴伙伴 · 只在本次计时画面中替换，记住下次选择",12);
        var names=new[]{NicknameFor(0),NicknameFor(1),NicknameFor(2)};
        var pick=Matrix(3);
        for(int k=0;k<3;k++){
            int index=k;
            // Constrain long custom names without clipping neighbouring options.
            var label=T(names[index],researcher46.Companion==k?Paint.On(p.Accent):p.Ink,12,true);
            label.HorizontalAlignment=HorizontalAlignment.Center;
            var option=Box(label,researcher46.Companion==k?p.Accent:p.Hover,8,6);
            option.Height=32;option.Margin=new Thickness(2);Tip(option,BuddyCaption46(k));
            Click(option,()=>PickBuddy46(index));Put(pick,option,k);
        }
        Stack(g,pick,5);
        Stack(g,Choice(new[]{"跟随主伙伴","仅计时"},researcher46.Companion==-1?0:researcher46.Companion==3?1:-1,i=>PickBuddy46(i==0?-1:3)),1);
        Info(g,"专注及暂停期间不弹休息卡、不主动串门。重要日程照常提醒。计时不自动勾选日程，退出程序即停止。",8);
        Stack(g,Btn("list","写今天的总结",()=>Journal46(today,Suggestions),"",1,32),12);
        Stack(g,T("组会前查漏",p.Ink,16,true),16);
        Info(g,MeetingStatus46(),5);
        Stack(g,Choice(new[]{"组会日期与时间","组会提纲"},-1,i=>{if(i==0)MeetingSettings46();else OpenMeeting46();}),7);
        var missing=MissingReviews().ToList();
        Info(g,missing.Count==0?"近 7 天没有待补的总结。":"近 7 天有 "+missing.Count+" 天勾了完成，还没写总结。",9);
        foreach(var d in missing){
            var day=d;int n=book.On(day).Count(e=>e.Done);
            Stack(g,Btn("list",day.ToString("M 月 d 日")+"   ·   已完成 "+n+" 项    写总结",()=>Journal46(day,Suggestions),"",1,32),5);
        }
        Stack(g,Btn("calendar","本周周报 · 自选区间",()=>Weekly(today),"",4,34),10);
        Stack(g,T("看看今天的日程",p.Ink,16,true),18);
        Switch(g,"根据日程关键词做小动作",researcher46.Match,v=>{
            var s=researcher46.Copy();s.Match=v;
            if(SaveResearch46(s)){deskUntil46=nextDesk46=DateTime.MinValue;Draw();Suggestions();}
        },10);
        Info(g,"只在本机匹配未完成日程，不上传文字，不改动原有装扮。",6);
        if(researcher46.Match)Stack(g,Btn("heart","预览九种日程互动",ResearchGallery46,"",4,33),9);
        if(researchReadError46)Info(g,"上次科研偏好未能读取，已暂停写入。请关闭程序，备份并修复或移走 research46.json，再重新打开。",10);
    }
    void PickBuddy46(int index){
        var s=researcher46.Copy();s.Companion=index;
        if(!SaveResearch46(s))return;
        if(Focusing)focusPet46=Buddy46;
        finishStart46=DateTime.MinValue;
        Draw();Suggestions();
    }
}
}
