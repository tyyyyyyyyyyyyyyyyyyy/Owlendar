// FlowChecks
#if CHECK
namespace OwlStudio {
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
partial class Main {
    void FlowChecks(){
        Dismiss();opt=new Options();opt.Clamp();Demo();ResetScroll();
        book.Add(today,Book.New("整理这周的会议纪要，把需要下周确认的事项逐条标出来，再发给大家核对。",colors[5]));
        book.Add(today,Book.New("给阳台的植物浇水",colors[4]));
        Render("flow",1120,684,1.5);
        Views();Render("modes",962,540);Dismiss();Settings();Render("format",1120,684);Dismiss();
        Edit(today,book.On(today).First());Render("wheel",1120,784);Dismiss();
        RestSettings();Render("restSettings",1120,684);Dismiss();
        Border meter;var tip=RestContent(1,()=>{},()=>{},out meter);
        tip.Measure(new Size(362,double.PositiveInfinity));
        System.IO.File.WriteAllBytes("break.png",Pixels(tip,362,(int)Math.Ceiling(tip.DesiredSize.Height),2));
        Must(Book.LunarName(today,true)=="冬月初四","lunar day");
        Must(Book.LunarName(new DateTime(2025,7,25),true)=="闰六月初一","leap month");
        Must(Book.Holiday(new DateTime(2027,2,6))=="春节"&&Book.Holiday(new DateTime(2026,4,5))=="清明","festivals");
        Must(Spin("2028-02-29",false,0,1)=="2029-02-28"&&Spin("2026-01-31",false,1,1)=="2026-02-28"&&Spin("2026-12-31",false,2,1)=="2027-01-01","wheel calendar");
        Must(Spin("23:59",true,1,1)=="00:00"&&Spin("00:01",true,0,-1)=="23:01"&&Spin("09:00",true,1,5)=="09:05","wheel clock");
        var seen=new System.Collections.Generic.HashSet<int>();int last=-1;
        for(int i=0;i<72;i++){
            if(i%72==0)seen.Clear();if(i==12)bag=null;
            int id=NextTip();Must(seen.Add(id)&&id/6!=last,"tip repetition");last=id/6;
        }
        lastTip=today.AddHours(9);Must(TimeForRest(today.AddHours(10))&&!TimeForRest(today.AddHours(23))&&!TimeForRest(today.AddHours(9.4)),"rest times");
        Console.WriteLine("PASS wheel date/time, lunar month, holidays, 72 tips and persistence");
        opt=new Options();opt.Clamp();opt.Stream=false;opt.Weeks=3;Demo();
        ResetScroll();Render("weeks",1120,684);
        Must(bands.Count==3&&Math.Abs(AvailableAhead())<=3,"sparse three weeks");
        opt.Stream=true;opt.AutoRows=true;opt.LimitChars=50;
        opt.Size=14;opt.Tracking=1;opt.Leading=151;opt.CardGap=5;
        var text=new string('探',100)+"这是标题的最后几个字";
        book.Add(today,Book.New(text,colors[4]));
        for(int i=0;i<15;i++)book.Add(today,Book.New("任务 "+i+" · 需要逐条确认的事项与安排\n第二行详情",colors[i%8]));
        ResetScroll();Render("stress",962,540);
        var dense=Band(Week(today));
        var titles=Desc(dense.Grid).OfType<TextBlock>().Where(t=>t.Tag is Item).ToArray();
        Must(titles.Count(t=>((Item)t.Tag).Day==today)==19,"lost events");
        Must(titles.Any(t=>t.Text==text&&t.ActualHeight>140&&t.IsMeasureValid),"wrapped full");
        foreach(var caption in titles){
            var xy=caption.TranslatePoint(new Point(0,caption.ActualHeight),dense.Grid);
            Must(xy.Y<=dense.Height+.01,"text below measured height "+xy.Y+" > "+dense.Height);
            Must(caption.ActualWidth<viewW/7,"title too wide");
        }
        Must(dense.Height>viewH*3&&Band(Week(today).AddDays(7)).Height<viewH,"week growth");
        var origin=topWeek;
        double travelled=dense.Height;
        Nudge(79);SmoothStep(.012);Must(topInset>0&&topInset<79,"fractional input");
        for(int i=0;i<120&&animating;i++)SmoothStep(1.0/60);
        Must(!animating&&Math.Abs(topInset-79)<.01,"settling");
        Draw();Must(Math.Abs(topInset-79)<.01,"retained after redraw");
        Must(dayTags[6].Text.Contains("12/12"),"pinned date tag");
        Advance(travelled-79+12);Must(topWeek==origin.AddDays(7)&&Math.Abs(topInset-12)<.1,"passing tall week");
        Advance(-13);Must(topWeek==origin&&Math.Abs(topInset-travelled+1)<.1,"back");
        Advance(-topInset);
        for(int i=0;i<110;i++)Advance(111);
        Must(topWeek.Year==2028&&bands.Count<11,"long scroll "+topWeek+" cache "+bands.Count);
        for(int i=0;i<110;i++)Advance(-111);
        Must(topWeek==origin&&Math.Abs(topInset)<.01,"round trip");
        opt.Stream=false;opt.Weeks=3;opt.AutoRows=false;ResetScroll();anchor=today;Draw();Advance(50000);
        Must(Math.Abs(AvailableAhead())<.01,"fixed scroll end");
        Advance(-50000);Must(topWeek==baseWeek&&topInset==0,"fixed scroll start");
        Console.WriteLine("PASS dense day full titles, 3-week, pixel motion, bounded cache, long scroll round trip, fixed view boundaries");
    }
    static System.Collections.Generic.IEnumerable<DependencyObject> Desc(DependencyObject v){
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(v);i++){
            var child=VisualTreeHelper.GetChild(v,i);yield return child;
            foreach(var x in Desc(child))yield return x;
        }
    }
}
}
#endif


// FusionChecks
#if CHECK
namespace OwlStudio {
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Windows;
class Wire:MemoryStream{
    MemoryStream responses=new MemoryStream(Encoding.ASCII.GetBytes("250-Demo\r\n250 AUTH LOGIN\r\n334 user\r\n334 pass\r\n235 ok\r\n250 ok\r\n250 ok\r\n354 go\r\n250 ok\r\n221 bye\r\n"));
    public override int ReadByte(){return responses.ReadByte();}
}
partial class Main {
    void FusionChecks(){
        opt=new Options();Demo();Draw();
        var v=DraftEvent.Parse("我明天下午三点要开会",today);
        Must(v.Title=="开会"&&v.Time=="15:00"&&v.Start==today.AddDays(1),"tomorrow");
        v=DraftEvent.Parse("每周三下午三点半要开会",today);
        Must(v.Time=="15:30"&&v.Start.DayOfWeek==DayOfWeek.Wednesday&&v.Rule=="weekly","weekly");
        v=DraftEvent.Parse("明天到后天每天下午2点要出差",today);
        Must(v.End==today.AddDays(2)&&v.Title=="出差"&&v.Time=="14:00","range");
        v=DraftEvent.Parse("每月1号交房租",today);Must(v.Rule=="monthly"&&v.Start==new DateTime(2027,1,1),"monthly");
        v=DraftEvent.Parse("每个工作日要打卡",today);Must(v.Rule=="workday"&&v.Start.DayOfWeek==DayOfWeek.Monday,"workdays");
        Must(!Ready("仅发邮件"),"disabled mail");
        uint mod,key;Must(Shortcut("Ctrl+Alt+O",out mod,out key)&&key==79&&mod==3,"hotkey");
        Console.WriteLine("PASS language dates, disabled mail, hotkeys");
        Render("fusion",1120,684,1.5);
        Respond("今天完成多少了");
        Respond("每隔两天上午9点去散步");
        Must(proposal.Step==3,"interval");Render("chat",1120,684);
        ConfirmChat();Must(book.On(today.AddDays(3)).Any(i=>i.Title=="散步"&&i.Time=="09:00"),"created repeat");
        Must(!book.On(today.AddDays(2)).Any(i=>i.Title=="散步"),"wrong repeat");

        Dismiss();ChatLog();Wizard();Edit(today,null,proposal);Dismiss();
        tasks=EmptyBoard();
        tasks["eiu"].AddRange(new[]{"确认会议时间","提交设计稿"});tasks["einu"].Add("回复活动邀请");
        tasks["neiu"].AddRange(new[]{"整理年度相册","制订阅读计划"});tasks["neinu"].Add("逛逛二手书店");
        Board();Render("board",1120,684);PreviewPlan();Dismiss();
        Must(Planned(today,2,1)==today.AddDays(4)&&Planned(today,3,1)==today.AddDays(17),"schedule");
        Store.Save(BoardFile,tasks);Must(ReadBoard(BoardFile)["eiu"].Count==2,"draft");
        Wardrobe();Render("wardrobe",1120,684);Dismiss();
        Hub();DesktopOptions();DeliveryPanel();Render("delivery",962,540);Dismiss();
        Edit(today,null);Render("create",1120,684);Dismiss();
        Edit(today,null,DraftEvent.Parse("今天到明天下午2点开会",today));Render("span",962,540);Dismiss();
        Edit(today,null,DraftEvent.Parse("每3天去散步",today));Dismiss();
        Views();Dismiss();
        opt.Outfit=1;opt.Skin=1;Draw();
        for(int n=0;n<=6;n++){opt.Outfit=n;Wardrobe();Pixels(root,950,530,1);Dismiss();}
        var row=Book.New("连日测试","#AABBCC");
        row["remind_datetime"]=Book.Key(today)+" 21:00";SaveRange(row,today,today.AddDays(2));
        var entry=book.On(today).First(i=>i.Title=="连日测试");
        string id=Book.Str(entry.R,"group_id");Must(Group(id).Count==3,"group");
        var updated=Book.New("组测试","#FFEEDD");updated["remind_datetime"]=Book.Key(today)+" 20:30";
        UpdateGroup(id,updated);
        Must(Group(id).All(i=>i.Stamp==Book.Key(i.Day)+" 20:30"),"stamp");
        Must(Due(today.AddHours(20),today.AddHours(21)).Count==1,"due window");
        Must(Due(today.AddDays(3).AddHours(8),today.AddDays(3).AddHours(10)).Any(i=>i.Series&&i.Title=="散步"),"repeat alarm");
        Must(IcsText().Contains("RRULE:FREQ=DAILY;INTERVAL=3"),"ics");
        Must(Photo("normal.png",42)==null,"relative blocked");
        Must(Photo(Path.GetFullPath("normal.png"),42)!=null,"local thumbnail");
        Console.WriteLine("PASS chat to calendar, draft planning, interval, group, notification, export, images");
        var test=new Delivery{User="no-reply@example.invalid",To="self@example.invalid",Enabled=true,Secret=Delivery.Protect("dummy-sample-token")};
        Must(test.Valid()&&test.Secret!="dummy-sample-token"&&!Store.Json().Serialize(test).Contains("dummy-sample-token"),"encryption");
        var wire=new Wire();test.Compose(wire,"样例提醒");
        string content=Encoding.ASCII.GetString(wire.ToArray());
        Must(content.Contains("AUTH LOGIN")&&content.Contains(Delivery.Base("样例提醒"))&&content.Contains("QUIT"),"smtp");
        Console.WriteLine("PASS local DPAPI and offline SMTP");
        Dismiss();clock.Start();petTimer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMinutes(1)};petTimer.Start();
        Change(false);
        var wait=new System.Windows.Threading.DispatcherFrame();
        var stopper=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(540)};
        stopper.Tick+=delegate{stopper.Stop();wait.Continue=false;};stopper.Start();
        System.Windows.Threading.Dispatcher.PushFrame(wait);
        Must(!saveTimer.IsEnabled&&clock.IsEnabled&&petTimer.IsEnabled,"window change disabled notifications");
        EndExtras();Must(!clock.IsEnabled&&!petTimer.IsEnabled,"shutdown");Console.WriteLine("PASS live timer and close");
    }
}
}
#endif


// PlusChecks
#if CHECK
namespace OwlStudio {
using System;
using System.IO;
using System.Linq;
using System.Windows;
partial class Main{
    void PlusChecks(){
        Dismiss();opt=new Options();opt.Clamp();opt.PetType=1;opt.HamAccessory=10;Demo();ResetScroll();
        Render("golden",1120,684);Wardrobe();Render("costume",1120,790);Dismiss();
        journal[Book.Key(today)]=new Daily{Work="完成本周材料的第一轮整理。",Findings="列出了三个有待确认的问题。",Plan="下次讨论时确认分工和时间。"};
        Store.Save(store.Journal,journal);
        Journal(today);Render("journal",1120,684);Dismiss();Weekly(today);Render("report",1120,684);Dismiss();
        Must(Report(today).Contains("第一轮整理")&&!Report(today).Contains("图书馆自习"),"report");
        Hub();Useful();DesktopOptions();Settings();Views();Files();Dismiss();
        Must(PointsHere("\"C:\\A B\\App.exe\"","C:\\A B\\App.exe")&&!PointsHere("old.exe","new.exe"),"startup path");
        var old=store.Library;
        store.Relocate(store.Root,book,journal);var test=new Store(store.Root);
        Must(test.Library!=old&&File.Exists(Path.Combine(old,"journal.json"))&&ReadNotes(test.Journal).Count==1&&Book.Load(test.DataFile).Count==book.Rows.Count,"move");
        for(int i=0;i<12;i++){opt.HamSkin=i;opt.HamAccessory=i;Pixels(MakeBird(90),100,100,1);}
        Console.WriteLine("PASS notes, report, startup command, library migration, hamster");
    }
}
}
#endif


// PlannerChecks
#if CHECK
namespace OwlStudio {
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

partial class Main {
    void PlannerChecks(){
        PlannerLogicChecks.Run();
        Dismiss();opt=new Options();opt.Clamp();today=anchor=new DateTime(2026,12,14);book=new Book();history.Clear();proposal=null;Draw();
        string result=Answer("4天后提醒我1.2mM Mg 可以拍FM了");
        Must(result.Contains("2026-12-18")&&result.Contains("09:00")&&result.Contains("1.2mM")&&book.All().Count()==0,"preview does not write");
        ConfirmChat();
        var first=book.On(today.AddDays(4)).Single();
        Must(first.Stamp=="2026-12-18 09:00"&&first.Title=="1.2mM Mg 可以拍FM了"&&Book.Str(first.R,"remind_method")=="仅弹窗","chat writes actual reminder");
        Must(Book.Load(store.DataFile)["2026-12-18"].Count==1,"chat schedule persisted on disk");
        opt.PlanDefaultTime="14:20";
        result=Answer("隔2.5个月去查看细胞间的二氧化碳气瓶");
        Must(result.Contains("2027-03-01")&&result.Contains("14:20"),"configured default preview");
        var seed=proposal;proposal=null;Edit(seed.Start,null,seed);saveAction();
        var next=book.On(new DateTime(2027,3,1)).Single();
        Must(next.Stamp=="2027-03-01 14:20","editor alternative saves same reminder");
        result=Answer("4天后有什么");
        Must(proposal==null&&result.Contains(first.Title),"relative query does not propose new plan");
        Must(Answer("4小时后提醒我测试").Contains("不支持")&&proposal==null,"unsupported date not written");

        RestSettings();Pixels(root,1120,740,1);
        Must(TextIn(pane).Contains("休息提醒")&&Options.RestSecondsMin==1&&Options.RestSecondsMax==6&&opt.TipSeconds==3,"rest settings");
        PlanSettings();Pixels(root,1120,740,1);
        Must(TextIn(pane).Contains("计划提醒")&&!TextIn(pane).Contains("卡片停留")&&PlanCardWidth==344&&RestCardWidth==326,"plan settings and widths");
        var old=Store.Json().Deserialize<Options>("{\"TipSeconds\":14,\"Tips\":false,\"TipRevision\":1,\"MouseLook\":[17,0,17,46,0,51]}");
        old.Clamp();
        Must(old.TipSeconds==6&&!old.Tips&&old.PlanDefaultTime=="09:00"&&old.MouseLook.SequenceEqual(new[]{17,0,17,46,0,51}),"upgrade existing preferences and look");
        lastTip=today.AddHours(10);alerts.Add(new Window());
        Must(TimeForRest(lastTip.AddMinutes(opt.TipMinutes)),"standing plan does not starve rest reminders");
        alerts.Clear();Dismiss();

        Must(Answer("换成C57").Contains("墨豆")&&Answer("换成小墨").Contains("墨豆"),"new name and backwards aliases");
        opt.MouseSkin=0;
        for(int i=0;i<3;i++){
            opt.PetType=i;
            var pet=MakeBird(104);pet.Dress=new int[6];pet.Tints=new string[6];var baseline=Pixels(pet,104,104,1);
            for(int id=21;id<=24;id++){
                pet.Dress=new[]{id,0,0,0,0,0};pet.InvalidateVisual();
                var natural=Pixels(pet,104,104,1);
                Must(!baseline.SequenceEqual(natural),"render clothing "+id+" on pet "+i);
                pet.Tints[0]="#718FC2";pet.InvalidateVisual();
                Must(!natural.SequenceEqual(Pixels(pet,104,104,1)),"color new clothing "+id+" on pet "+i);
                pet.Tints[0]="";
            }
        }
        var newLook=Closet.Sets[24];Must(Closet.Read(newLook,0).SequenceEqual(newLook),"new outfit persistence");
        Console.WriteLine("PASS stored local alarms, split reminders, migration, existing aliases, 4 outfits x 3 pets and tinting");
    }
}
}
#endif


// PlannerLogicChecks
#if CHECK || LOGIC_CHECK
namespace OwlStudio {
using System;
using System.Globalization;
using System.Linq;

static class PlannerLogicChecks {
    static int passed;
    static void Check(bool ok,string name){
        if(!ok)throw new Exception("Planner regression: "+name);
        passed++;
        Console.WriteLine("PASS "+name);
    }
    static void Date(string text,DateTime baseDay,string expected,string title,string period="",bool editableDefault=false,string fallback="09:00"){
        var draft=DraftEvent.Parse(text,baseDay,fallback);
        Check(Book.Key(draft.Start)==expected.Substring(0,10)&&draft.Start==draft.End&&draft.Title==title&&draft.Rule==period
            &&draft.ReminderStamp(draft.Start)==(expected.Length>=16?expected:"")&&draft.DefaultedTime==editableDefault,text);
    }
    static void Reject(string text,DateTime day){
        bool refused=false;
        try{DraftEvent.Parse(text,day);}catch(FormatException){refused=true;}catch(ArgumentException){refused=true;}
        Check(refused,"reject ambiguous or unsupported: "+text);
    }
    internal static int Run(){
        passed=0;
        var day=new DateTime(2026,12,14);
        Date("4天后提醒我1.2mM Mg 可以拍FM了",day,"2026-12-18 09:00","1.2mM Mg 可以拍FM了","",true);
        Date("隔2.5个月去查看细胞间的二氧化碳气瓶",day,"2027-03-01 09:00","查看细胞间的二氧化碳气瓶","",true);
        Check(DraftEvent.Parse("隔2.5个月检查设备",day).OffsetNote.Contains("30 天/月"),"fractional month disclosed");
        Date("一个月零三天后下午三点提醒我整理实验台",day,"2027-01-17 15:00","整理实验台");
        Date("过四天再提醒我记下结果",day,"2026-12-18 08:30","记下结果","",true,"08:30");
        Date("隔一个半月检查设备",day,"2027-01-29 09:00","检查设备","",true);
        Date("半个月后检查设备",day,"2026-12-29 09:00","检查设备","",true);
        Date("２．５个月以后检查设备",day,"2027-03-01 09:00","检查设备","",true);
        Date("隔1个月做检查",new DateTime(2027,1,31),"2027-02-28 09:00","做检查","",true);
        Date("两周后提醒我查看计划",day,"2026-12-28 09:00","查看计划","",true);
        Date("4天后提醒我整理5号芯片",day,"2026-12-18 09:00","整理5号芯片","",true);
        Date("4天后提醒我「5号芯片，1.2mM」",day,"2026-12-18 09:00","5号芯片，1.2mM","",true);
        Date("4天后检查设备，不设提醒",day,"2026-12-18","检查设备");
        Date("明天 15:00 提交报告",day,"2026-12-15 15:00","提交报告");
        Date("明天跑步",day,"2026-12-15","跑步");
        Date("明天提醒我跑步",day,"2026-12-15 09:00","跑步","",true);
        var interval=DraftEvent.Parse("每隔两天去散步",day);
        Check(interval.Rule=="interval"&&interval.Step==3&&interval.Time=="","unchanged legacy recurrence");
        var span=DraftEvent.Parse("明天到后天每天上午九点开会",day);
        Check(span.Start==day.AddDays(1)&&span.End==day.AddDays(2)&&span.Time=="09:00","unchanged date ranges");
        var query="四天后有什么安排";
        Check(RelativeDate.IsQuery(query,RelativeDate.Match(query)),"relative query is not a write");
        Reject("4小时后提醒我检查设备",day);
        Reject("几个月后提醒我检查设备",day);
        Reject("隔两个月三小时后提醒我检查设备",day);
        Reject("每隔2个月提醒我检查设备",day);
        Reject("2.0天后提醒我检查设备",new DateTime(2199,12,31));
        Reject("负4天后提醒我检查设备",day);
        Reject("0天后提醒我检查设备",day);
        var past=DraftEvent.Parse("今天提醒我检查设备",day);
        Check(!past.HasElapsed(day.AddHours(8))&&past.HasElapsed(day.AddHours(10)),"don't confirm elapsed fallback");
        // This is the actual table that drives holiday previews and automatic outfits.
        var holiday=WardrobeIds.HolidayLooks;
        Check(holiday.Length==8&&holiday.Select(row=>row[0]).Distinct().Count()==8,"8 distinct festival garments");
        for(int n=0;n<holiday.Length;n++){
            int id=holiday[n][0];
            Check(WardrobeIds.IsFestival(id)&&!WardrobeIds.IsMenswear(id)&&WardrobeIds.SpecialArtId(id)==21+n,"festival routes to original art: "+n);
        }
        for(int id=21;id<=24;id++)Check(WardrobeIds.IsMenswear(id)&&!WardrobeIds.IsFestival(id)&&WardrobeIds.SpecialArtId(id)==0,"preserve saved menswear ID "+id);
        for(int id=17;id<=20;id++)Check(!WardrobeIds.IsMenswear(id)&&WardrobeIds.SpecialArtId(id)==id,"preserve campus garment "+id);
        Check(WardrobeIds.SpecialArtId(25)==0&&WardrobeIds.SpecialArtId(109)==0&&!WardrobeIds.IsMenswear(25),"unknown IDs cannot reach garment arrays");
        var card=new PlanCard();
        var a=day.AddDays(4).AddHours(9);
        card.Put(a.Date,a,"检查",true,"");
        Check(card.Text().Contains("即将开始")&&card.Count==1,"early card");
        card.Put(a.Date,a,"检查",false,"");
        Check(card.Text().Contains("到点提醒")&&!card.Text().Contains("即将开始")&&card.Count==1,"early promoted in place");
        card.Put(a.Date,a,"检查",true,"");
        Check(card.Text().Contains("到点提醒")&&card.Count==1,"no downgrade or duplicate");
        var b=a.AddDays(1);
        card.Put(b.Date,b,"整理",true,"");
        Check(card.Text().Contains("整理")&&card.Text().Contains("检查")&&card.Day(day)==a.Date,"multiple pending plans");
        card.Clear();
        Check(card.Count==0&&card.Text()==""&&card.Day(day)==day,"explicit clear");
        Console.WriteLine(passed+" planner logic checks passed");
        return passed;
    }
}
}
#endif
