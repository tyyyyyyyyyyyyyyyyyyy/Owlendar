// Weather46Checks
#if CHECK
namespace OwlStudio {
using System;
using System.Linq;
#if !TIMEONLY
using System.IO;
using System.Windows.Controls;
#endif
sealed partial class Weather46Time {
    static void Ensure(bool result,string id){if(!result)throw new InvalidOperationException("Weather 4.6 · "+id);}
    public static void Check(){
        var p=new Weather46Prefs();
        var day=new DateTime(2026,12,14);
        Ensure(p.Weather==0&&p.SeasonAt(day)==4,"offline defaults");
        int[] seasons={4,4,1,1,1,2,2,2,3,3,3,4};
        for(int m=1;m<=12;m++)Ensure(p.SeasonAt(new DateTime(2026,m,1))==seasons[m-1],"automatic season");
        p.Season=-1;Ensure(p.SeasonAt(day)==0,"season opt out");
        p.Season=3;Ensure(p.SeasonAt(day)==3,"manual season");
        int ranges=0;
        for(int start=0;start<1440;start+=15)for(int span=360;span<=1260;span+=15){
            p.Wake=start;p.Night=Weather46Prefs.Wrap(start+span);
            for(int part=0;part<7;part++){
                DateTime t=day.AddMinutes(p.Boundary(part));
                Ensure(p.Period(t)==part&&p.Period(t.AddSeconds(-1))==(part+6)%7,"shift boundary");ranges++;
            }
        }
        p.Wake=int.MaxValue;p.Night=int.MinValue;p.Idle=-5;p.Weather=91;p.Season=20;p.Validate();
        Ensure(p.Wake==420&&p.Night==1410&&p.Weather==0&&p.Season==0&&p.Idle==20,"corrupt settings");
        p.Wake=660;p.Night=210;
        Ensure(p.Period(day.AddMinutes(45))==5&&p.Period(day.AddMinutes(250))==6,"night owl");
        var clock=new Weather46Time(new Random(4614));var twin=new Weather46Time(new Random(4614));
        p=new Weather46Prefs{Weather=2,Season=2};
        int events=0,quiet=0,sky=0,season=0,daily=0;
        Weather46Beat before=null;
        DateTime previous=DateTime.MinValue;
        for(int sec=0;sec<86400;sec+=3){
            var t=day.AddSeconds(sec);
            var a=clock.Step(p,t,0,2,true,false);
            Ensure(a==twin.Step(p,t,0,2,true,false),"seeded replay");
            if(a==null)continue;
            Ensure(a!=before,"no adjacent repeats");before=a;events++;
            if(clock.Quiet){
                Ensure(Daily[6].Contains(a)&&(t-previous).TotalSeconds>=360,"quiet night cadence");quiet++;
            }else if(Sky[2].Contains(a))sky++;else if(Seasons[2].Contains(a))season++;else daily++;
            previous=t;
        }
        Ensure(events>300&&quiet>10&&daily>sky&&sky>season&&season>20,"context weights");
        int returns=0;
        for(int i=0;i<150;i++){
            var t=day.AddHours(10).AddSeconds(5*i);
            Ensure(clock.Step(p,t,1201,2,true,false)==Nap&&clock.Napping,"sleep once");
            Ensure(clock.Step(p,t.AddSeconds(1),1700,2,true,false)==null,"stay asleep");
            var wake=clock.Step(p,t.AddSeconds(2),0,2,true,false);
            if(wake!=null){Ensure(wake==Return,"return only");returns++;}
            Ensure(!clock.Napping&&clock.Step(p,t.AddSeconds(3),0,2,true,false)==null,"no repeat greeting");
        }
        Ensure(returns>20&&returns<100,"occasional greeting");
        p.Welcome=false;
        Ensure(clock.Step(p,day.AddHours(11),1600,3,true,false)==Nap&&clock.Step(p,day.AddHours(11).AddSeconds(5),0,3,true,false)==null,"opt out greeting");
        p.Idle=0;
        clock.Reset();Ensure(clock.Step(p,day.AddHours(11),5000,2,true,false)==null&&!clock.Napping,"opt out sleep");
        for(int i=0;i<600;i++){
            var t=day.AddHours(12).AddSeconds(i*2);
            Ensure(clock.Step(p,t,0,2,i%2==0,i%2==0)==null,"focus / busy suppression");
        }
        Ensure(clock.Step(p,day.AddHours(18),0,2,true,false)==null,"no catchup on resume");
        Ensure(clock.Step(p,day.AddHours(17),0,2,true,false)==null,"clock rollback");
        p.Enabled=false;Ensure(clock.Step(p,day,6000,2,true,false)==null&&!clock.Quiet,"master switch");
        p.Enabled=true;Ensure(clock.Step(p,day,6000,0,true,false)==null&&!clock.Quiet,"gestures off");
        p.Routine=false;p.Season=-1;
        for(int i=1;i<=8;i++){
            p.Weather=i;clock.Reset();int got=0;
            for(int t=0;t<1800;t+=3){
                var a=clock.Step(p,day.AddSeconds(t),0,3,true,false);
                if(a!=null){Ensure(Sky[i].Contains(a),"weather source");got++;}
            }
            Ensure(got>10,"weather never sampled");
        }
        p.Weather=0;
        for(int i=1;i<=4;i++){
            p.Season=i;clock.Reset();int got=0;
            for(int t=0;t<1800;t+=3){
                var a=clock.Step(p,day.AddSeconds(t),0,3,true,false);
                if(a!=null){Ensure(Seasons[i].Contains(a),"season source");got++;}
            }
            Ensure(got>10,"season never sampled");
        }
        clock.Preferences(new int[0],Enumerable.Range(1,34).ToArray(),1.2);
        for(int i=0;i<600;i++)Ensure(clock.Step(p,day.AddHours(12).AddSeconds(i*3),0,2,true,false)==null,"disliked poses");
        Console.WriteLine("PASS weather: {0} local boundaries, {1} deterministic scenes, {2} quiet, {3}/150 welcomes; 8 manual skies + 4 seasons; suppression/resume/preferences.",ranges,events,quiet,returns);
    }
}
#if !TIMEONLY
partial class Main {
    void Weather46Checks(){
        Weather46Time.Check();
        var old=weather46;int current=opt.PetType;
        var before=weatherReadOnly46;int total=0;
        try{
            Dismiss();weather46=new Weather46Prefs{Weather=2,Season=1,Wake=660,Night=210};
            var serialized=Store.Json().Serialize(weather46);
            var sample=Store.Json().Deserialize<Weather46Prefs>(serialized);
            Must(sample.Season==1&&sample.Weather==2&&sample.Night==210&&sample.Wake==660,"weather offline round trip");
            for(int pet=0;pet<3;pet++){
                opt.PetType=pet;WeatherLifePanel();
                Pixels(root,740,464,1);
                Must(TextIn(pane).Contains("返回伙伴生活")&&TextIn(pane).Contains("小雨"),"weather panel/back");
                Must(((DockPanel)scroller.Parent).Children.Count>=4,"weather fixed preview");
                Dismiss();
                var look=CurrentLook().ToArray();var view=MakeBird(115);
                var worn=view.Dress.ToArray();var tints=view.Tints.ToArray();
                for(int j=0;j<2;j++){
                    view.Dress=j==0?new int[6]:new[]{21,37,1,47,49,52};
                    var active=view.Dress.ToArray();
                    foreach(var set in Weather46Time.Daily.Concat(Weather46Time.Sky).Concat(Weather46Time.Seasons))
                        foreach(var a in set){
                            view.Weather46Set(1+total%8,1+total%4,false,a);
                            view.Perform(a.Gesture,.44);
                            Must(Pixels(view,115,115,j==0?1:1.5).Length>500,"weather vector "+a.Prop);
                            Must(view.Dress.SequenceEqual(active)&&view.Tints.SequenceEqual(tints),"props leave outfit intact");
                            total++;
                        }
                }
                view.Dress=worn;view.Perform(0,0);view.Weather46Set(0,0,true,null);
                Pixels(view,115,115,2);view.Weather46Set(0,0,false,null);
                Must(!view.Weather46Sleeping&&CurrentLook().SequenceEqual(look),"sleep cleared / favorite unchanged");
            }
        }finally{Dismiss();weather46=old;weatherReadOnly46=before;opt.PetType=current;WeatherLifeStop();Draw();}
        Console.WriteLine("PASS weather: pinned panel + {0} WPF weather/routine/season renders and undisturbed outfits",total);
    }
}
#endif
}
#endif


// Research46Checks
#if CHECK || RESEARCH_TEST
namespace OwlStudio {
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Row=System.Collections.Generic.Dictionary<string,object>;

internal static class ResearchTests46 {
    public static int Verify(Action<bool,string> check){
        int n=0;Action<bool,string> ok=(pass,what)=>{check(pass,"research: "+what);n++;};
        DateTime day=new DateTime(2026,12,14);
        string[][] terms={
            new[]{"组会","下周汇报"},new[]{"精读文献","Paper","阅读"},new[]{"实验室","实验"},
            new[]{"数据","统计","分析"},new[]{"ppt","答辩"},new[]{"写作","论文","综述"},
            new[]{"考试","复习"},new[]{"回家","旅行"},new[]{"放假","休息"}
        };
        for(int k=0;k<terms.Length;k++)foreach(string word in terms[k])ok(ResearchLogic46.Match(word)==(Desk46)(k+1),"keyword "+word);
        ok(ResearchLogic46.Match(null)==Desk46.Idle&&ResearchLogic46.Match("买菜")==Desk46.Idle,"no invented match");
        ok(ResearchLogic46.Match("组会PPT")==Desk46.Talk&&ResearchLogic46.Match("实验数据分析")==Desk46.Data,"specific match");
        ok(ResearchLogic46.Match("wallpaper / example")==Desk46.Idle&&ResearchLogic46.Match("读 3 papers")==Desk46.Paper,"English word boundaries");
        var book=new Book();var notes=new Dictionary<string,Daily>();
        var none=ResearchLogic46.Digest(book,notes,day,day);
        ok(none.Completed==0&&none.Notes==0&&none.Missing.Count==0&&none.Upcoming==0&&none.Starred==0,"empty report");
        var todo=Book.New("未完成且未标星的日程","#999999");book.Add(day,todo);
        var done=Book.New("已核对 A 表","#547A9C");done["done"]=true;
        done["remind_datetime"]=Book.Key(day)+" 09:00";book.Add(day,done);
        var highlight=Book.New("组会待讨论","");highlight["remind_datetime"]=Book.Key(day)+" 10:30";book.Add(day,highlight);
        ResearchLogic46.Mark(highlight,false,day,true);
        var repeated=Book.New("阅读记录","");repeated["repeat"]=new Row{{"type","daily"},{"from",Book.Key(day)}};
        book.Add(day,repeated);
        Book.ToggleDay(repeated,"studio_done",day.AddDays(1));
        Book.ToggleDay(repeated,"studio_skip",day.AddDays(2));
        ResearchLogic46.Mark(repeated,true,day.AddDays(1),true);
        ok(!ResearchLogic46.Marked(book.On(day).Single(i=>i.Series))&&ResearchLogic46.Marked(book.On(day.AddDays(1)).Single()),"one occurrence only");
        ok(book.On(day.AddDays(2)).Count()==0,"skip preserved");
        ok(ResearchLogic46.Context(book.On(day),day.AddHours(10))==Desk46.Meeting,"near real reminder beats undated item");
        highlight["done"]=true;
        ok(ResearchLogic46.Context(book.On(day),day.AddHours(10))==Desk46.Paper,"completed reminder ignored");
        highlight["done"]=false;
        notes[Book.Key(day)]=new Daily{Work="只引用这一行",Findings="仍待确认",Plan="讨论可行性",Issues="未收齐反馈",NextWeek="先校对附录"};
        notes[Book.Key(day.AddDays(1))]=new Daily{Issues=" "};
        var upcoming=Book.New("下周实有计划","");book.Add(day.AddDays(5),upcoming);
        var outside=Book.New("范围外的计划","");book.Add(day.AddDays(10),outside);
        var report=ResearchLogic46.Digest(book,notes,day,day.AddDays(2));
        ok(report.Completed==2&&report.Notes==1&&report.Starred==2,"actual completions and stars");
        ok(report.Upcoming==8&&!report.Text.Contains("范围外的计划")&&report.Text.Contains("下周实有计划"),"next seven only");
        ok(!report.Text.Contains("未完成且未标星的日程")&&report.Text.Contains("未完成  组会待讨论"),"pending not reported as a result");
        ok(report.Missing.SequenceEqual(new[]{day.AddDays(1)}),"missing nonblank notes");
        ok(new[]{"只引用这一行","仍待确认","讨论可行性","未收齐反馈","先校对附录"}.All(report.Text.Contains),"verbatim notes and questions");
        var lean=ResearchLogic46.Digest(book,notes,day,day.AddDays(2),false);
        ok(lean.Text==""&&lean.Notes==1&&lean.Completed==2&&lean.Missing.Count==1,"privacy-preserving preflight");
        ResearchLogic46.Mark(repeated,true,day.AddDays(1),false);
        ResearchLogic46.Mark(highlight,false,day,false);
        ok(!highlight.ContainsKey("studio_report_star")&&!repeated.ContainsKey("studio_report_days")&&book.On(day.AddDays(1)).Single().Done,"unstar keeps old done flags");
        ok(!ResearchLogic46.ValidRange(day,day.AddDays(-1))&&ResearchLogic46.ValidRange(day,day.AddDays(365))&&!ResearchLogic46.ValidRange(day,day.AddDays(366)),"interval bounds");
        var prefs=new ResearchPrefs46{Enabled=true,Weekday=1,Time="10:30"};
        var meeting=day.AddHours(10.5);
        ok(ResearchLogic46.Meeting(prefs,day.AddDays(-3))==meeting&&ResearchLogic46.PrepDue(prefs,day.AddDays(-2))==DateTime.MinValue,"not earlier than day before");
        ok(ResearchLogic46.PrepDue(prefs,day.AddDays(-1))==meeting&&ResearchLogic46.PrepDue(prefs,meeting.AddMinutes(-1))==meeting,"day-before and catchup");
        ok(ResearchLogic46.Meeting(prefs,meeting)==meeting.AddDays(7)&&ResearchLogic46.PrepDue(prefs,meeting)==DateTime.MinValue,"no stale prep");
        ok(ResearchLogic46.Newer(meeting,"")&&!ResearchLogic46.Newer(meeting,Book.Key(day))&&!ResearchLogic46.Newer(meeting,Book.Key(day.AddDays(7))),"idempotent after restart/rollback");
        prefs.Once=true;prefs.Date=Book.Key(day);prefs.Validate();
        ok(ResearchLogic46.Meeting(prefs,day)==meeting&&ResearchLogic46.Meeting(prefs,meeting)==DateTime.MinValue,"single meeting");
        prefs.Time="29:98";prefs.Companion=77;prefs.Validate();
        ok(!prefs.Enabled&&prefs.Companion==-1,"invalid preferences safe fallback");
        DateTime newYear=new DateTime(2027,1,1);
        var weekly=new ResearchPrefs46{Enabled=true,Weekday=5,Time="00:00"};
        ok(ResearchLogic46.PrepDue(weekly,newYear.AddSeconds(-1))==newYear&&ResearchLogic46.PrepDue(weekly,newYear)==DateTime.MinValue,"midnight meeting at year boundary");
        var old=new Daily{Work="  ",Findings=null,Plan="独立记录",Issues=null,NextWeek=null};
        ok(!old.Empty()&&new Daily{Work=null,Plan="  "}.Empty(),"legacy and missing daily fields");
        var clock=new ResearchClock46();var t=day.AddHours(23.99);
        clock.Start(t,false,5);
        ok(clock.Label(t.AddMilliseconds(300))=="05:00"&&!clock.Due(t),"countdown starts rounded up");
        clock.Toggle(t.AddSeconds(45));
        ok(clock.Paused&&clock.Label(t.AddHours(4))=="04:15"&&!clock.Due(t.AddDays(1)),"pause across midnight");
        clock.Toggle(t.AddHours(4));
        ok(!clock.Paused&&!clock.Due(t.AddHours(4).AddSeconds(254))&&clock.Due(t.AddHours(4).AddSeconds(255)),"resume exact deadline");
        ok(clock.Finish(t.AddHours(9))==TimeSpan.FromMinutes(5)&&!clock.Running,"oversleep capped elapsed");
        clock.Start(t,true,25);clock.Toggle(t.AddSeconds(64));clock.Toggle(t.AddSeconds(240));
        ok(clock.Label(t.AddSeconds(240))=="01:04"&&!clock.Due(t.AddDays(1)),"countup excludes pause");
        ok(clock.Label(t.AddSeconds(3840))=="01:01:04"&&clock.Finish(t.AddSeconds(3840)).TotalSeconds==3664,"countup over one hour");
        clock.Start(t,false,25);
        ok(clock.Finish(t.AddSeconds(51)).TotalSeconds==51&&!clock.Due(t.AddDays(1)),"early exit never fires a stale notice");
        return n;
    }
}
#if CHECK
partial class Main {
    void Research46Checks(){
        if(!testing)throw new InvalidOperationException("Requires synthetic test mode.");
        int n=ResearchTests46.Verify(Must);
        var demo=new Main(Path.Combine("checks","research46-"+Guid.NewGuid().ToString("N")),true);
        demo.Demo();
        demo.journal[Book.Key(demo.today)]=new Daily{Work="核对三张图表",Issues="图注待确认",NextWeek="整理反馈"};
        demo.Suggestions();demo.Render("research-focus",1120,784);demo.Dismiss();
        demo.MeetingSettings46();demo.Render("research-meeting",962,540);demo.Dismiss();
        demo.ReportPanel46(demo.today.AddDays(-6),demo.today);demo.Render("research-outline",1120,784);demo.Dismiss();
        demo.ResearchGallery46();demo.Render("research-mini",740,464);demo.Dismiss();
        for(int pet=0;pet<3;pet++){
            var face=demo.MakeBirdFor(pet,128);
            for(int s=1;s<=(int)Desk46.Finish;s++){
                foreach(double sec in new[]{.10,.80,1.75,2.70,3.60,4.21,5.79,6.2}){
                    face.DeskPose46((Desk46)s,sec,Math.Min(1,sec/.5));
                    Must(Pixels(face,148,148,1).Length>100,"research real WPF pose");
                }
                face.ReleaseDesk46();Must(face.Trick==0,"research returns to idle");
            }
        }
        demo.researcher46.CountUp=true;demo.SetFocus("合成测试");
        demo.PauseFocus46();Must(demo.session46.Paused&&demo.Focusing,"pause");demo.PauseFocus46();
        demo.FinishFocus(false);Must(!demo.Focusing,"early finish");
        demo.Dismiss();demo.Close();
        Console.WriteLine("PASS "+n+" research logic + 264 real WPF frames + panels");
    }
}
#endif
}
#endif
