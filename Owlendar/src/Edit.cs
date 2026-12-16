using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Win32;
using Row=System.Collections.Generic.Dictionary<string,object>;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    void Edit(DateTime day,Item old,DraftEvent seed=null,Match48 resume=null){
        bool editing=old!=null;
        bool series=editing&&old.Series;
        var stack=Open(series?"编辑重复日程":editing?"编辑日程":"新建日程",null,false,364);
        var row=editing?new Row(old.R):Book.New("",colors[0]);
        if(resume!=null){
            row["text"]=Next48(resume.Summary,resume.Note);
            if(resume.Entry!=null&&Book.ColorOK(Book.Str(resume.Entry.R,"tag_color")))row["tag_color"]=Book.Str(resume.Entry.R,"tag_color");
        }
        if(seed!=null){
            row["text"]=seed.Title;row["remind_datetime"]=seed.ReminderStamp(day);
            if(seed.Count){row["is_countdown"]=true;row["countdown_date"]=Book.Key(seed.End);}
        }
        string gid=Book.Str(row,"group_id");
        bool group=false;
        if(gid!=""){
            var opts=new Border();Action<int> selectGroup=null;
            selectGroup=i=>{group=i==1;opts.Child=Choice(new[]{"只编辑这天","应用到整组"},i,selectGroup);};selectGroup(0);
            Stack(stack,opts);Info(stack,"整组修改保留各自日期和完成状态。",4);
        }
        var title=new TextBox{Text=Book.Str(row,"text"),TextWrapping=TextWrapping.Wrap,AcceptsReturn=true,Height=65,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxLength=20000};
        Label(stack,"日程内容",0);Stack(stack,Field(title),7);
        if(resume!=null)Info(stack,"接续 "+Book.Key(resume.Day)+" 的记录 · 另建一条，不改原文\n"+resume.Summary+(resume.Note==""?"":"\n上次进度  "+resume.Note),6);
        var progressNote=new TextBox{Text=editing?Progress48(old):"",MaxLength=2000,TextWrapping=TextWrapping.Wrap,MaxHeight=88,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        var date=new TextBox{Text=series?Book.Str(Book.Rule(row),"from"):Book.Key(day)};
        if(editing||resume!=null){
            Label(stack,series?"本次进度  ·  仅 "+Book.Key(day):"本次进度（选填）",9);Stack(stack,Field(progressNote),4);
            Info(stack,"例如「读到第 55 页」。下次搜索书名，点「接着安排」。",3);
        }else{
            var more=new Border();var link=new DockPanel();
            var prog=Field(progressNote);prog.Visibility=Visibility.Collapsed;
            Dock(link,Btn("plus","记进度",()=>{prog.Visibility=Visibility.Visible;progressNote.Focus();},"可选，如读到第 55 页",4,28,12),D.Right,6);
            var lookup=new StackPanel{Visibility=Visibility.Collapsed};
            var picked=T("",p.Sub,12);picked.TextWrapping=TextWrapping.Wrap;picked.Visibility=Visibility.Collapsed;
            var lookupInput=new TextBox{MaxLength=200};
            var found=new StackPanel();
            int page48=0;
            Action showOld=null;
            showOld=()=>{
                var prior=Records48(lookupInput.Text.Trim(),1);
                found.Children.Clear();
                Info(found,prior.Count==0?"没有找到，试试书名或更短的词。":"点一条带入标题，日期和已填的其他选项不变。",4);
                foreach(var match in prior.Skip(4*page48).Take(4)){
                    var body=new StackPanel();
                    Stack(body,T(Book.Key(match.Day)+"   "+match.Summary,p.Ink,12,true));
                    if(match.Note!="")Stack(body,T(match.Note,p.Accent,12),3);
                    var btn=Box(body,p.Tint(p.Accent,.09),8,8);
                    Tip(btn,match.Summary+" "+match.Note);Hover(btn,p.Tint(p.Accent,.2));
                    Click(btn,()=>{
                        string suggestion=Next48(match.Summary,match.Note);
                        if(title.Text!=""&&suggestion!=title.Text&&!Ask("用这条记录替换当前草稿的标题？其他选项会保留。"))return;
                        title.Text=suggestion;title.CaretIndex=title.Text.Length;
                        picked.Text="上次  ·  "+Book.Key(match.Day)+"  "+(match.Note!=""?match.Note:match.Summary);
                        picked.Visibility=Visibility.Visible;lookup.Visibility=Visibility.Collapsed;
                    });
                    Stack(found,btn,4);
                }
                if(prior.Count>4){
                    var nav=Choice(new[]{"上一页","下一页"},-1,i=>{page48+=i==0?-1:1;showOld();});
                    nav.Children[0].IsEnabled=page48>0;nav.Children[1].IsEnabled=(page48+1)*4<prior.Count;Stack(found,nav,4);
                }
            };
            var searchBar=new DockPanel();
            Dock(searchBar,Btn("search","查找",()=>{page48=0;showOld();},"按书名或关键词",4,32,12),D.Right,5);
            searchBar.Children.Add(Field(lookupInput));Stack(lookup,searchBar);
            lookupInput.TextChanged+=delegate{found.Children.Clear();};
            lookupInput.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;page48=0;showOld();}};
            Stack(lookup,found);
            link.Children.Add(Btn("search","查以前的记录",()=>{
                if(lookup.Visibility==Visibility.Visible){lookup.Visibility=Visibility.Collapsed;return;}
                lookup.Visibility=Visibility.Visible;lookupInput.Text=title.Text.Trim();page48=0;showOld();lookupInput.Focus();lookupInput.SelectAll();
            },"用书名或关键词查找",1,28,12));
            more.Child=link;Stack(stack,more,6);Stack(stack,lookup,6);Stack(stack,picked,5);Stack(stack,prog,3);
            progressNote.ToolTip="例如「读到第 55 页」，下次可搜索并接着安排";
        }
        if(!testing)Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>{title.Focus();title.CaretIndex=title.Text.Length;}));
        Label(stack,series?"重复开始日期":"日期");
        Stack(stack,DateRoll(date,true),6);
        Info(stack,WheelHelp+"点数字可输入。",4);
        Label(stack,"标签颜色");
        string color=Book.Str(row,"tag_color");
        Border custom=null;
        var chips=new Border();Action<string> choose=null;
        choose=c=>{color=c;chips.Child=Swatches(color,choose);custom.BorderThickness=new Thickness(0,0,0,2);custom.BorderBrush=Brush(Book.ColorOK(c)?c:p.Accent);};
        custom=Btn("","自定义标签色",()=>PickColor(color,choose),"",0,25,12);
        choose(color);Stack(stack,chips,4);Stack(stack,custom,3);
        if(!editing||series){
            if(series)Info(stack,Book.RuleName(row)+"重复。修改会应用到整个系列。");
        }
        var endDate=new TextBox{Text=Book.Key(seed!=null?seed.End:day)};
        var stepDays=new TextBox{Text=seed==null?"3":Math.Max(1,seed.Step).ToString(),MaxLength=3};
        int repeat=0;
        if(!editing){
            Label(stack,"重复");
            var scope=new Border();var extra=new StackPanel();var endWheel=DateRoll(endDate);
            Action<int> select=null;
            select=i=>{
                repeat=i;scope.Child=Choice(new[]{"不重复","每天","工作日","每周","每月","连续多天","每 N 天"},i,select,4);
                extra.Children.Clear();if(stepDays.Parent is Border)((Border)stepDays.Parent).Child=null;
                if(i==5){Label(extra,"结束日期（含当天）",7);Stack(extra,endWheel,5);}
                if(i==6){Label(extra,"每隔多少天执行一次（3 表示 1 日、4 日、7 日）",7);Stack(extra,Field(stepDays),5);}
            };
            select(seed==null?0:seed.End>seed.Start?5:Math.Max(0,Array.IndexOf(new[]{"","daily","workday","weekly","monthly","","interval"},seed.Rule)));
            Stack(stack,scope,6);Stack(stack,extra);
        }
        string stamp=Book.Str(row,"remind_datetime");
        var clockText=new TextBox{Text=stamp.Length>=16?stamp.Substring(11,5):"09:00",MaxLength=5};
        var clockRow=new DockPanel();
        var remindDate=new TextBox{Text=stamp.Length>=10?stamp.Substring(0,10):Book.Key(day)};
        var methods=new StackPanel();
        var channels=new[]{"仅弹窗","弹窗+提示音","仅发邮件","弹窗+发邮件","弹窗+提示音+发邮件","微信推送","弹窗+微信推送"};
        int mode=0;var channelGrid=new Border();Action<int> channel=null;
        channel=i=>{mode=i;channelGrid.Child=Choice(channels,i,channel,2);};
        channel(Math.Max(0,Array.IndexOf(channels,Book.Str(row,"remind_method"))));
        if(!series){Label(methods,"提醒日期（单日日程可提前提醒）",8);Stack(methods,DateRoll(remindDate),5);}
        Stack(methods,channelGrid,7);
        Info(methods,"邮件、微信需先在底栏「设置」中启用。",3);
        var cfield=Rollers(clockText,true);cfield.Width=151;Dock(clockRow,cfield,D.Left,10);
        clockRow.Children.Add(T(opt.RollerMode==1?"点箭头微调":"加按 Shift 调 5 分钟",p.Sub,12));
        var switchBox=new StackPanel();
        bool remind=stamp!="";
        Action<bool> set=null;
        set=v=>{remind=v;switchBox.Children.Clear();Switch(switchBox,"本地提醒与推送",remind,set);methods.Visibility=clockRow.Visibility=remind?Visibility.Visible:Visibility.Collapsed;};
        set(remind);Stack(stack,switchBox);Stack(stack,clockRow,8);
        Stack(stack,methods);
        var imageSlot=new StackPanel();
        ImageEditor(row,imageSlot);Stack(stack,imageSlot,12);
        bool countdown=Book.Yes(row,"is_countdown");
        var cd=new TextBox{Text=countdown?Book.Str(row,"countdown_date"):date.Text};
        string lastDate=date.Text;
        date.TextChanged+=delegate{
            if(remindDate.Text==lastDate)remindDate.Text=date.Text;
            if(cd.Text==lastDate)cd.Text=date.Text;
            if(endDate.Text==lastDate)endDate.Text=date.Text;
            lastDate=date.Text;
        };
        var cdBox=DateRoll(cd);var cdSwitch=new StackPanel();
        Action<bool> count=null;
        count=v=>{countdown=v;cdSwitch.Children.Clear();Switch(cdSwitch,"显示倒数日 · 目标日期",v,count);cdBox.Visibility=v?Visibility.Visible:Visibility.Collapsed;};
        count(countdown);Stack(stack,cdSwitch);Stack(stack,cdBox,7);
        if(!series)Toggle(stack,"标记为已完成",Book.Yes(row,"done"),v=>row["done"]=v);
        bool starred46=ResearchLogic46.Marked(old);
        Toggle(stack,series?"★ 组会标星 · 只标所选当天":"★ 组会标星",starred46,v=>starred46=v);
        if(!editing)Info(stack,"重复日程只标首次；连续多天按独立日程分别标星。",4);
        else if(gid!="")Info(stack,"整组编辑时，标星只作用于当前这条。",4);
        var err=T("",p.Coral,12,true);err.TextWrapping=TextWrapping.Wrap;err.Visibility=Visibility.Collapsed;Stack(stack,err,10);
        Action<string> error=s=>{err.Text=s;err.Visibility=Visibility.Visible;err.BringIntoView();};
        saveAction=()=>{
            DateTime d,temp;
            if(string.IsNullOrWhiteSpace(title.Text)){error("请填写日程内容。");title.Focus();return;}
            if(!Book.Parse(date.Text.Trim(),out d)||d.Year<1901||d.Year>2199){error("日期格式为 2026-12-12，支持 1901 至 2199 年。");return;}
            if(countdown&&!Book.Parse(cd.Text.Trim(),out temp)){error("请填写有效的倒数日日期，例如 2026-12-31。");return;}
            if(remind&&!DateTime.TryParseExact(clockText.Text.Trim(),"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out temp)){error("请用 09:30 这样的格式填写提醒时间。");return;}
            DateTime end=d,rd=d;
            int interval=0;
            if(repeat==5&&(!Book.Parse(endDate.Text.Trim(),out end)||end<d||end.Year>2199||(end-d).Days>3659)){error("结束日期需在开始日期之后，跨度最多 3660 天。");return;}
            if(repeat==6&&(!int.TryParse(stepDays.Text,out interval)||interval<1||interval>999)){error("间隔天数应为 1 到 999。");return;}
            if(remind&&repeat==0&&!series&&!group&&!Book.Parse(remindDate.Text.Trim(),out rd)){error("提醒日期格式为 2026-12-12。");return;}

            if(remind&&!Ready(channels[mode])){error("请先到「设置 → 计划提醒 → 邮件与微信推送」启用所选通道，或改选仅弹窗。");return;}
            if(remind)row["remind_method"]=channels[mode];
            row["text"]=title.Text.Trim();row["tag_color"]=color;
            row["is_countdown"]=countdown;row["countdown_date"]=countdown?cd.Text.Trim():"";
            string newStamp=remind?Book.Key(rd)+" "+clockText.Text.Trim():"";
            if(series&&remind&&stamp.Length>=16&&stamp.Substring(11,5)==clockText.Text.Trim()&&date.Text.Trim()==Book.Str(Book.Rule(row),"from"))newStamp=stamp;
            if(newStamp!=stamp){row["reminded"]=false;row.Remove("studio_last");}
            row["remind_datetime"]=newStamp;
            if((repeat!=0&&repeat!=5)||series){
                var rule=series?new Row(Book.Rule(row)):new Row{{"type",new[]{"","daily","workday","weekly","monthly","","interval"}[repeat]},{"weekday",null},{"month_day",null}};
                if(!series||Book.Str(rule,"from")!=Book.Key(d)){
                    rule["from"]=Book.Key(d);
                    if(Book.Str(rule,"type")=="monthly")rule["month_day"]=d.Day;
                    if(Book.Str(rule,"type")=="weekly")rule["weekday"]=((int)d.DayOfWeek+6)%7;
                }
                if(repeat==6)rule["step"]=interval;
                row["repeat"]=rule;
            }
            DateTime starDay=series?day:d;
            bool isRepeat=Book.Rule(row)!=null;
            if(!series&&isRepeat&&starred46){
                // A new workday series entered on the weekend first materializes on Monday.
                for(int offset=0;offset<7&&!Book.Matches(row,starDay);offset++)starDay=starDay.AddDays(1);
            }
            if(isRepeat&&starred46&&(starDay.Year>2199||!Book.Matches(row,starDay))){
                error("所选日期不在新的重复规则内，请先取消当天的组会标星。");return;
            }
            string memoKey=ProgressKey48(isRepeat,starDay);
            if(progressNote.Text.Trim()=="")row.Remove(memoKey);else row[memoKey]=progressNote.Text.Trim();
            ResearchLogic46.Mark(row,isRepeat,starDay,starred46);
            if((end-d).Days>=60&&!Ask("将创建超过 60 条日程，确定继续？"))return;
            if(group&&!Ask("把更改应用到整组 "+Group(gid).Count+" 条日程？"))return;
            if(Write(()=>{
                if(group){UpdateGroup(gid,row);if(row.ContainsKey(memoKey))old.R[memoKey]=row[memoKey];else old.R.Remove(memoKey);ResearchLogic46.Mark(old.R,false,old.Day,starred46);}
                else{if(editing)book.Drop(old);if(gid!="")row["group_id"]=d==day?gid:"";SaveRange(row,d,end);}
            })){
                DateTime dest=series?day:d;
                if(dest<first||dest>=first.AddDays(7*rows))anchor=dest;Dismiss();Draw();
            }
        };
        var tools=new DockPanel();
        if(editing)Dock(tools,Btn("trash",series?"删系列":"删除",()=>{
            if(Ask(group?"确定删除整组 "+Group(gid).Count+" 条日程？":series?"删除整个重复系列？":"删除这条日程？")&&Write(()=>{if(group)Group(gid).ForEach(i=>book.Drop(i));else book.Drop(old);})){Dismiss();Draw();}
        },"",3,38),D.Left,8);
        if(series)Dock(tools,Btn("","跳过当天",()=>{
            if(Ask("仅跳过所选日期？")&&Write(()=>Book.ToggleDay(old.R,"studio_skip",day))){Dismiss();Draw();}
        },"",1,38),D.Left,8);
        tools.Children.Add(Btn("check","保存",saveAction,"Ctrl+Enter",2,38));
        var dock=(DockPanel)scroller.Parent;dock.Children.Remove(scroller);
        var bottom=new StackPanel{Margin=M(18,10,18,13)};
        bottom.Children.Add(tools);
        if(!editing)Stack(bottom,Btn("list","每日总结",()=>{DateTime d;if(!Book.Parse(date.Text,out d))d=day;if(title.Text!=""&&!Ask("尚未保存的日程内容将丢失，仍切换到每日总结？"))return;Journal(d);},"",4,30),6);
        if(H>=600)Info(bottom,"Ctrl + Enter 保存    ·    Esc 取消",6);
        Dock(dock,bottom,D.Bottom);dock.Children.Add(scroller);
    }

    void EntryCard(StackPanel g,Item item,Action again,bool date=false){
        var line=new DockPanel();
        string c=TagColor(item);
        var tick=Btn(item.Done?"check":"circle","",()=>{if(Write(()=>Book.Toggle(item))){Draw();again();}},item.Done?"标为未完成":"标为完成",item.Done?4:0,28);
        Dock(line,tick,D.Left,7);
        bool marked=ResearchLogic46.Marked(item);
        var starButton=Btn("",marked?"★":"☆",()=>{
            if(Write(()=>ResearchLogic46.Mark(item.R,item.Series,item.Day,!marked))){Draw();again();}
        },marked?"取消组会标星":"组会标星 · 只标当天",marked?4:0,28,17);
        starButton.Width=30;starButton.Padding=new Thickness(0);Dock(line,starButton,D.Right,5);
        var body=new StackPanel();
        var t=T(item.Title,item.Done?p.Dim:p.Ink,14,true);t.TextWrapping=TextWrapping.Wrap;
        if(item.Done)t.TextDecorations=TextDecorations.Strikethrough;body.Children.Add(t);
        var s=(date?Book.Key(item.Day)+"   ":"")+item.Time+(item.Series?"   "+Book.RuleName(item.R):"");
        if(!string.IsNullOrWhiteSpace(s))Stack(body,T(s.Trim(),p.Sub,12),4);
        if(!date&&Progress48(item)!="")Info(body,"进度  ·  "+Progress48(item),3);
        line.Children.Add(body);var b=Box(line,p.Tint(c,.095),8,9);
        Click(b,()=>Edit(item.Day,item));Hover(b,p.Tint(c,.17));Stack(g,b,7);
    }
    void Agenda(DateTime d){
        var g=Open(d.ToString("M月d日")+"  周"+days[(int)d.DayOfWeek]);
        var list=book.On(d).OrderBy(x=>x.Done).ThenBy(x=>x.Time).ToList();
        Stack(g,Btn("plus","新建日程",()=>Edit(d,null),"",2,36));
        Info(g,list.Count==0?"这一天还没有安排。":"共 "+list.Count+" 项    已完成 "+list.Count(i=>i.Done));
        Stack(g,Btn("list","每日总结",()=>Journal(d),"",4),8);
        if(list.Count>0)Stack(g,Choice(new[]{"全部完成","全部取消","刷新"},-1,j=>{if(j<2)Complete(list,j==0);Agenda(d);}),9);
        foreach(var v in list)EntryCard(g,v,()=>Agenda(d));
    }

    void Files(){
        var g=Open("日程文件");
        LocationPanel(g);
        Stack(g,Btn("calendar","导出手机日历  .ics",Ics,"",1),9);
        Stack(g,Btn("chat","导入原版聊天记录",ImportChat,"",1),9);
        Stack(g,Btn("four","导入原版四象限草稿",ReadDraft,"",1),9);
        Label(g,"快捷操作",22);
        Info(g,"滚轮翻页    ·    Home 回到今天\nCtrl + N 新建    ·    Ctrl + F 搜索\n点击日程编辑，点击左侧色条勾选完成。\n右键点击日程可查看当天清单。");
    }
    void Import(){
        var dialog=new OpenFileDialog{Title="选择原版日程文件 calendar_data.json 或日程备份",Filter="日程文件|*.json",CheckFileExists=true,Multiselect=false};
        if(dialog.ShowDialog(this)!=true)return;
        var name=Path.GetFileName(dialog.FileName).ToLowerInvariant();
        if(new[]{"calendar_config.json","owl_chat.json","quadrant_draft.json","appearance.json"}.Contains(name)){Warn("请选择 calendar_data.json 或从高清版导出的日程。");return;}
        try{
            var source=Book.Load(dialog.FileName);
            var candidate=new Book{Rows=book.Rows.ToDictionary(pair=>pair.Key,pair=>pair.Value.ToList())};
            var added=candidate.Merge(source);
            if(added==0){Warn("没有新的日程需要导入。");return;}
            int unknown=source.ContainsKey("__repeat__")?source["__repeat__"].Count(i=>Book.RuleName(i)=="重复日程"):0;
            bool remote=source.Values.SelectMany(rows=>rows).Any(r=>Book.Str(r,"remind_datetime")!=""&&
                (Book.Str(r,"remind_method").Contains("邮件")||Book.Str(r,"remind_method").Contains("微信")));
            string network=remote?"\n这份文件包含邮件或微信提醒。已启用对应推送时，日程到点会发送至本机配置的接收方。请确认文件来源与收件人。":"";
            if(!Ask("将新增 "+added+" 条记录。原文件会保留在原处。"+(unknown>0?"\n其中 "+unknown+" 条重复规则暂时只能在搜索里查看。":"")+network+"\n继续导入到本机日程库？"))return;
            if(Write(()=>book.Rows=candidate.Rows)){Dismiss();Draw();Warn("已导入 "+added+" 条记录。可通过右上角搜索查看其他日期。");}
        }catch{Warn("无法导入。请选择有效的日程 JSON 文件（不超过 24 MB）。");}
    }
    void Export(){
        var dialog=new SaveFileDialog{Title="另存日程副本",FileName="Owlendar-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".json",Filter="日程文件|*.json",OverwritePrompt=false};
        if(dialog.ShowDialog(this)!=true)return;
        if(File.Exists(dialog.FileName)){Warn("为保护已有文件，请换一个新文件名。");return;}
        try{Store.Export(dialog.FileName,book.Rows);Warn("已保存日程副本。");}catch{Warn("导出失败。请更换文件名或保存位置。");}
    }
}
}
