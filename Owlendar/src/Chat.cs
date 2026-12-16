using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using D=System.Windows.Controls.Dock;
using Row=System.Collections.Generic.Dictionary<string,object>;
namespace OwlStudio {
public class Talk {public string time,who,text;}
partial class Main {
    List<Talk> history=new List<Talk>();
    string HistoryFile{get{return Path.Combine(store.Root,"conversation.json");}}
    DraftEvent proposal;
    void Say(string msg,string user="owl"){
        history.Add(new Talk{time=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),who=user,text=msg});
        if(chatLocked49)return;
        try{Store.Save(HistoryFile,history);}catch{Warn("这次对话未能保存。");}
    }
    void ImportChat(){
        if(chatLocked49){Recovery49();return;}
        var path=PickJson("owl_chat.json");if(path==null)return;
        try{
            var past=Store.Read<List<Talk>>(path);
            if(past==null||past.Any(t=>t==null||string.IsNullOrEmpty(t.text)||t.time==null||(t.who!="owl"&&t.who!="me")))throw new InvalidDataException();
            var all=past.Concat(history).GroupBy(t=>new{t.time,t.who,t.text}).Select(v=>v.First()).OrderBy(v=>v.time).ToList();
            if(Ask("合并 "+(all.Count-history.Count)+" 条历史消息？旧消息仅供阅读，不会执行指令。")){
                Store.Save(HistoryFile,all);history=all;Chat();
            }
        }catch{Warn("无法加载聊天记录。请选择原版 owl_chat.json。");}
    }
    void Chat(){
        var g=Open(PetName+"  ·  日程助手",null,false,408);
        var parent=(DockPanel)scroller.Parent;
        parent.Children.Remove(scroller);
        var bottom=new StackPanel{Margin=M(16,0,16,14)};
        Stack(bottom,Choice(new[]{"今天","明天","按远近排","倒数日","进度"},-1,i=>Respond(new[]{"今天有什么","明天有什么","按远近排","有哪些倒数日","今天进度"}[i])),4);
        Stack(bottom,Choice(new[]{"新建向导","四象限","装扮","帮助"},-1,i=>{if(i==0)Wizard();else if(i==1)Board();else if(i==2)Wardrobe();else Respond("帮助");}),2);
        var send=new DockPanel();
        var input=new TextBox{MaxLength=500,ToolTip="例如 4天后提醒我交报告"};
        Action submit=()=>{string text=input.Text.Trim();if(text!="")Respond(text);};
        input.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;submit();}};
        Dock(send,Btn("","发送",submit,"Enter",2,38),D.Right,8);send.Children.Add(Field(input));Stack(bottom,send,9);
        Dock(parent,bottom,D.Bottom);parent.Children.Add(scroller);
        var intro=new DockPanel();
        Dock(intro,MakeBird(42),D.Left,8);
        Dock(intro,Btn("","记录",ChatLog,"查看或管理历史",1,28,12),D.Right);
        intro.Children.Add(T("本机解析  ·  不上传聊天记录",p.Sub,12));g.Children.Add(intro);
        if(chatLocked49)Info(g,"历史文件读取失败，本次对话仅临时显示。",6);
        if(history.Count==0)Bubble(g,(IsMouse?"吱呀":IsHam?"吱吱":"咕咕")+"，我是"+PetName+"。试试说「4天后提醒我交报告」或「隔两个月检查设备」。我会先和你核对安排。",false);
        foreach(var t in history.Skip(Math.Max(0,history.Count-35)))Bubble(g,t.text,t.who=="me");
        if(proposal!=null){
            Stack(g,Choice(new[]{"确认加入","调整后保存","取消"},-1,i=>{
                if(i==0)ConfirmChat();else if(i==1){var v=proposal;proposal=null;Edit(v.Start,null,v);}else Respond("取消");
            }),8);
        }
        var viewer=scroller;
        if(!testing)Dispatcher.BeginInvoke(DispatcherPriority.Loaded,new Action(()=>{if(viewer==scroller){viewer.ScrollToEnd();input.Focus();}}));
    }
    void Bubble(Panel g,string s,bool mine){
        var t=T(s,mine?Paint.On(p.Accent):p.Ink,14);t.TextWrapping=TextWrapping.Wrap;t.LineHeight=22;t.MaxWidth=291;
        var bubble=Box(t,mine?p.Accent:p.Hover,12,11);bubble.HorizontalAlignment=mine?HorizontalAlignment.Right:HorizontalAlignment.Left;
        Stack(g,bubble,10);
    }
    void ChatLog(){
        if(chatLocked49){Recovery49();return;}
        var g=Open("聊天记录",null,false,406);
        Stack(g,Btn("back","回到对话",Chat,"",4));
        Stack(g,Btn("download","导入原版聊天",ImportChat,"",1),8);
        Stack(g,Btn("upload","导出聊天",()=>SaveCopy(history,"owl_chat","json"),"",1),8);
        Stack(g,Btn("trash","清空本机聊天记录",()=>{
            if(!Ask("清空融合版聊天和自动备份？原版文件不受影响。"))return;
            try{var empty=new List<Talk>();Store.Save(HistoryFile,empty);Store.Save(HistoryFile,empty);history=empty;proposal=null;Chat();}catch{Warn("未能完整清空记录。");}
        },"",3),8);
        foreach(var t in history.AsEnumerable().Reverse()){Info(g,t.time);Bubble(g,t.text,t.who=="me");}
    }
    void Wizard(){
        var g=Open(PetName+"  ·  新建向导");
        Info(g,"选一种日程，我会把日期、提醒和标签放到同一页，填完就能保存。",0);
        Stack(g,Btn("calendar","普通单日",()=>Edit(today,null),"",4,43),14);
        Stack(g,Btn("clock","倒数日",()=>Edit(today,null,new DraftEvent{Start=today,End=today,Count=true}),"",1,43),9);
        Stack(g,Btn("grid","连续多天",()=>Edit(today,null,new DraftEvent{Start=today,End=today.AddDays(1)}),"",1,43),9);
        Stack(g,Btn("repeat","重复日程",()=>Edit(today,null,new DraftEvent{Start=today,End=today,Rule="daily"}),"",1,43),9);
        Stack(g,Btn("back","返回聊天",Chat),14);
    }
    void ConfirmChat(){
        var v=proposal;if(v==null)return;
        if(!testing&&v.HasElapsed(DateTime.Now)){
            Say("这个提醒时间已经过去了。请点「调整后保存」，改用一个还没到的时间。");Chat();return;
        }
        var row=Book.New(v.Title,colors[0]);row["repeat"]=v.Repeat();
        row["remind_datetime"]=v.ReminderStamp(v.Start);
        if(v.Count){row["is_countdown"]=true;row["countdown_date"]=Book.Key(v.End);}
        if(v.End.Subtract(v.Start).Days>=60&&!Ask("将生成超过 60 条日程。继续？"))return;
        if(!Write(()=>SaveRange(row,v.Start,v.End)))return;
        proposal=null;anchor=v.Start;Draw();Say("已加入日历「"+v.Title+"」。");Chat();
    }

    void Respond(string raw){
        var s=raw.Trim();Say(s,"me");
        string reply;
        try{reply=Answer(s);}catch(ArgumentException){reply="这个日期或时间不太对，请检查后重试。";}catch(FormatException){reply="请核对日期和时间，再试一次。";}
        if(reply==null)return;
        Say(reply);Chat();
    }
    string Summary(IEnumerable<Item> source){
        var found=source.ToList();
        if(found.Count==0)return "没有找到符合条件的日程。";
        return string.Join("\n",found.Select(i=>(i.Done?"✓ ":"· ")+Book.Key(i.Day).Substring(5)+" "+(i.Series?Book.RuleName(i.R):i.Time)+"  "+i.Title));
    }
    void Complete(List<Item> items,bool done){
        if(Write(()=>{foreach(var i in items)if(i.Done!=done)Book.Toggle(i);}))Draw();
    }
    string Answer(string s){
        if(proposal!=null&&Regex.IsMatch(s,"^(是|确定|确认|保存|好|1|确认加入)$")){ConfirmChat();return null;}
        proposal=null;
        if(s=="取消")return "已取消，没有更改日程。";
        if(RelativeDate.UnsupportedRecurrence(s))return "目前能按「隔2个月」建一次日程；按月固定重复请用「每月15号」，按固定天数重复请用「每三天」。";
        var relative=RelativeDate.Match(s);
        if(relative.Success){
            if(RelativeDate.IncompletePrefix(relative,s))return "还没有完整识别这个时间。请用具体日期与时间，例如「明天15:00提醒我检查设备」。";
            if(RelativeDate.IsQuery(s,relative)){
                string ignored;var day=RelativeDate.Resolve(relative,today,out ignored);
                return Book.Key(day)+"\n"+Summary(book.On(day));
            }
            return Propose(s);
        }
        if(RelativeDate.NeedsPreciseDate(s))return "这个相对日期还不够明确，或者单位不支持。试试「四天后」或写出具体日期和时间。";
        if(DraftEvent.RequestsReminder(s))return Propose(s);
        if(Regex.IsMatch(s,"帮助|你会什么|怎么用"))return "可以试试这些说法\n4天后提醒我交报告\n隔2.5个月检查设备\n明天 15:00 提交报告\n周一到周三每天上午九点开会\n每月1号交房租\n每三天散步\n下周一有什么安排\n今天全部完成\n标记“阅读”完成\n删除“开会”\n换成"+NicknameFor(2)+" / 换成虎纹金熊 / 换成雪鸮\n"+TripVerb+" / 身体换成蓝色\n透明度调到 90%";
        if(Regex.IsMatch(s,"四象限|任务收纳")){Board();return null;}
        if(Regex.IsMatch(s,"新建向导|帮我新建$|^新建$")){Wizard();return null;}
        if(s.Contains("导出")){Files();return null;}
        if(s.Contains("装扮")||s=="皮肤"){Wardrobe();return null;}
        if(s.Contains("设置")){Hub();return null;}
        if(s.Contains("透明")){
            var n=Regex.Match(s,@"\d{1,3}");
            if(!n.Success){Settings();return null;}
            opt.Alpha=Options.Limit(int.Parse(n.Value),60,100);Change(false);return "窗口不透明度已设为 "+opt.Alpha+"%。";
        }
        if(Regex.IsMatch(s,"大一点|小一点|大一些|小一些|变大|变小")){
            opt.OwlSize+=s.Contains("大")?8:-8;Change(false);return "现在我的大小是 "+opt.OwlSize+"。";
        }
        if(Regex.IsMatch(s,"^(你是谁|你叫什么名字|你叫什么)[？?]?$"))return "我是"+PetName+"，你的"+(IsMouse?"小鼠":IsHam?"金丝熊":"猫头鹰")+"日程助手。";
        string alias=string.Join("|",Enumerable.Range(0,3).SelectMany(i=>LifePrefs.NameAliases[i].Concat(new[]{NicknameFor(i)})).Select(Regex.Escape));
        if(Regex.IsMatch(s,"^(请|让)?("+alias+"|你)?(飞一圈|出去玩|飞一下|起飞|跑一圈|走一圈|散个步|逛一圈|出去走走)[吧呀啦！!。]*$",RegexOptions.IgnoreCase)){
            if(OnTrip)return "我已经出发啦，等我回来再来一圈吧。";
            if(!LifeVisualAllowed(true)||Focusing)return "我先在这儿安静坐一会儿，恢复伙伴活动后再出发。";
            Roam();return IsMouse?"哒哒，我去看看日历里藏了什么！":IsHam?"哒哒哒，我去闻闻今天的日历！":"咕咕，我去飞一圈！";
        }
        var changePet=Regex.Match(s,@"^(换成|变成|切换到|换回)\s*(.+?)\s*[。！!]?$");
        int targetPet=changePet.Success?life.Who(changePet.Groups[2].Value):-1;
        if(targetPet>=0){
            opt.PetType=targetPet;lifeProfileIndex=targetPet;LifeRememberSelection();Change(false);LifeRefreshNoticeLabels();LifeMilestone("profile");
            return "我回来啦，我是"+PetName+"。";
        }
        if(s=="伙伴生活"){LifeCenter();return null;}
        if(s=="科研卡住了"||s=="给我一点鼓励"||s=="说句晚安"){
            string note=Memory46Line(s=="说句晚安"?"night":"research");
            return note==""?"我在这儿。":note;
        }
        if(s=="召回伙伴"){Recall();LifeEndVisit();LifeEndCompanionVisuals();return "好，我在这里。";}
        for(int i=0;i<mouseNames.Length;i++)if((s.Contains(mouseNames[i])||i==0&&s.IndexOf("C57 黑",StringComparison.OrdinalIgnoreCase)>=0)&&Regex.IsMatch(s,"换|变|皮肤")){
            opt.PetType=2;opt.MouseSkin=i;opt.MouseParts=new string[6];opt.MousePatch="";LifeRememberSelection();Change(false);return "换好了，今天是"+mouseNames[i]+"。";
        }
        for(int i=0;i<hamNames.Length;i++)if(s.Contains(hamNames[i])&&Regex.IsMatch(s,"换|变|皮肤")){
            opt.PetType=1;opt.HamSkin=i;opt.HamParts=new string[6];LifeRememberSelection();Change(false);return "换好了，今天是"+hamNames[i]+"。";
        }
        for(int i=1;i<skins.Length;i++)if(s.Contains(skins[i])&&Regex.IsMatch(s,"换|变|皮肤")){
            opt.PetType=0;opt.Skin=i;opt.Parts=new string[6];LifeRememberSelection();Change(false);return "换好了，今天是"+skins[i]+"。";
        }
        if(Regex.IsMatch(s,"身体|肚皮|眼白|眼睛|虹膜|瞳孔|喙|嘴|鼻爪|鼻子|爪子|眼眶")){
            int idx=Array.FindIndex(parts,k=>s.Contains(k));if(idx<0)idx=s.Contains("眼睛")?3:s.Contains("眼眶")?2:5;
            var palette=new[]{"蓝","紫","粉","红","黄","绿","青","天蓝","白","黑","橙","灰","棕"};
            var values=colors.Concat(new[]{"#FFFFFF","#252237","#FFAA77","#ACB3C1","#856046"}).ToArray();
            int j=Array.FindIndex(palette,k=>s.Contains(k+"色"));
            if(j>=0){var custom=CustomParts;custom[idx]=values[j];Change(false);return "已把"+PartName(idx)+"换成"+palette[j]+"色。";}
        }
        var on=book.On(today).ToList();
        if(Regex.IsMatch(s,"现在几点|现在时间"))return DateTime.Now.ToString("HH:mm");
        if(Regex.IsMatch(s,"今天星期|今天是几|今天几号"))return today.ToString("yyyy年M月d日")+" 周"+days[(int)today.DayOfWeek];
        if(Regex.IsMatch(s,"进度|完成多少|完成了多少|完成率|统计"))return "今天已完成 "+on.Count(i=>i.Done)+" / "+on.Count+" 项，还剩 "+on.Count(i=>!i.Done)+" 项。";
        if(Regex.IsMatch(s,"按远近|按时间|所有日程|全部日程"))return Summary(book.All().OrderBy(i=>Math.Abs((i.Day-today).Days)));
        if(Regex.IsMatch(s,"^倒数日$|哪些倒数|查看倒数|所有倒数|^倒计时$")){
            var result=book.All().Where(i=>Book.Yes(i.R,"is_countdown")).GroupBy(i=>i.Title+Book.Str(i.R,"countdown_date")).Select(x=>x.First()).OrderBy(i=>Book.Str(i.R,"countdown_date")).Select(i=>{
                DateTime d;return i.Title+(Book.Parse(Book.Str(i.R,"countdown_date"),out d)?"  "+(d<today?"已过 "+(today-d).Days:"还剩 "+(d-today).Days)+" 天":"");
            }).ToList();return result.Count==0?"还没有倒数日。":string.Join("\n",result);
        }
        if(Regex.IsMatch(s,"^已完成$|完成了哪些|哪些已完成"))return Summary(book.All().Where(i=>i.Done).OrderByDescending(i=>i.Day));
        bool del=Regex.IsMatch(s,"^(请|帮我)?(删除|删掉|清空)");
        if(del||s.Contains("标记")||s.Contains("全部完成")||s.Contains("全部取消")){
            string key=Regex.Replace(s,@"^(请|帮我)?(删除|删掉|清空|标记)|为?已?完成$|^把","").Trim(' ','“','”','\'','「','」','"');
            bool allToday=s.Contains("今天")&&Regex.IsMatch(s,"全部|所有|删除今天的?日程|清空今天");
            if(!allToday&&string.IsNullOrWhiteSpace(key))return "请指定日程关键词。";
            var found=allToday?on:book.All().Where(i=>i.Title.Contains(key)).ToList();
            if(found.Count==0)return "没有找到匹配的日程。";
            if(!allToday&&found.Any(i=>i.Series))return "匹配到重复系列。请点具体日期的日程，选择当天操作或整个系列。";
            if(!Ask((del?"删除或跳过":"更改完成状态，共 ")+found.Count+" 项？\n"+Summary(found.Take(8))))return "已取消。";
            if(!Write(()=>{foreach(var i in found){
                if(del){if(i.Series)Book.ToggleDay(i.R,"studio_skip",i.Day);else book.Drop(i);}
                else if(i.Done==s.Contains("取消"))Book.Toggle(i);
            }}))return "保存失败。";
            Draw();return "已更新 "+found.Count+" 条日程。";
        }
        var match=Regex.Match(s,DraftEvent.DayPattern);
        if((match.Success&&(s==match.Value||Regex.IsMatch(s,"有什么|什么安排|要做什么|有哪些|有啥|查询|查看|的日程$|忙什么")))){
            var d=DraftEvent.Day(match.Value,today);return Book.Key(d)+"\n"+Summary(book.On(d));
        }
        if(!match.Success&&!Regex.IsMatch(s,@"新建|添加|安排|提醒我|每天|每个?工作日|每隔|每.{1,3}天|每月|[0-9]+[:：点]"))return "我没听懂日期或操作。点「帮助」可以看例子。";
        return Propose(s);
    }
    string Propose(string s){
        var v=DraftEvent.Parse(s,today,opt.PlanDefaultTime);
        if(v.Title==""){Edit(v.Start,null,v);return null;}
        proposal=v;
        string repeat=v.Rule==""?"":Book.RuleName(new Row{{"repeat",v.Repeat()}})+" · ";
        string preview=repeat+Book.Key(v.Start)+(v.End==v.Start?"":" 至 "+Book.Key(v.End));
        if(v.Rule=="interval")preview+="、"+Book.Key(v.Start.AddDays(v.Step))+"、"+Book.Key(v.Start.AddDays(v.Step*2))+" …";
        string reminder=v.Time==""?"不设提醒":v.Time+" 本地提醒"+(v.DefaultedTime?"（默认时间，可调整）":"");
        bool past=!testing&&v.HasElapsed(DateTime.Now);
        return "请核对「"+v.Title+"」\n"+preview+"\n"+reminder+(v.OffsetNote==""?"":"\n"+v.OffsetNote)
            +(past?"\n这个时间已过去，请选择「调整后保存」。":"");
    }
}
}
