using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using Row=System.Collections.Generic.Dictionary<string,object>;

namespace OwlStudio {
// Only preferences and date stamps are kept here. No titles, report text or summaries.
public sealed class ResearchPrefs46 {
    public bool Match=true,Enabled=false,Once=false,CountUp=false;
    public int Weekday=1,Companion=-1; // -1 follows current pet; 3 is timer only
    public string Date="",Time="10:00",Checked="",Prompted="",Reported="";
    public void Validate(){
        if(Companion< -1||Companion>3)Companion=-1;
        if(Weekday<0||Weekday>6){Weekday=1;Enabled=false;}
        DateTime dt;
        if(!ResearchLogic46.Clock(Time,out dt)){Time="10:00";Enabled=false;}
        if(!ResearchLogic46.Day(Date,out dt)){Date="";if(Once)Enabled=false;}
        if(!ResearchLogic46.Day(Checked,out dt))Checked="";
        if(!ResearchLogic46.Day(Prompted,out dt))Prompted="";
        if(Reported==null||Reported.Length>24)Reported="";
    }
    public ResearchPrefs46 Copy(){return (ResearchPrefs46)MemberwiseClone();}
}

internal enum Desk46 {Idle,Meeting,Paper,Lab,Data,Talk,Writing,Study,Trip,Rest,Focus,Finish}

internal sealed class ResearchClock46 {
    // UTC instants avoid DST ambiguity. A negative jump never yields a negative interval.
    public bool Running {get;private set;}
    public bool Paused {get;private set;}
    public bool CountUp {get;private set;}
    public TimeSpan Duration {get;private set;}
    DateTime segment;
    TimeSpan accrued;
    public void Start(DateTime utc,bool up,int minutes){
        if(Running)throw new InvalidOperationException("已在专注中。");
        Running=true;Paused=false;CountUp=up;segment=utc;accrued=TimeSpan.Zero;
        Duration=TimeSpan.FromMinutes(Math.Max(1,Math.Min(90,minutes)));
    }
    public DateTime Deadline {
        get{return !Running?DateTime.MinValue:CountUp||Paused?DateTime.MaxValue:segment.Add(Duration-accrued);}
        set{
            // Kept writable for the legacy accelerated-clock regression suite.
            if(Running&&!CountUp&&!Paused)segment=value.Subtract(Duration-accrued);
        }
    }
    public TimeSpan Elapsed(DateTime utc){
        var elapsed=accrued+(Running&&!Paused&&utc>segment?utc-segment:TimeSpan.Zero);
        return !CountUp&&elapsed>Duration?Duration:elapsed;
    }
    public bool Due(DateTime utc){return Running&&!CountUp&&!Paused&&utc>=Deadline;}
    public void Toggle(DateTime utc){
        if(!Running||Due(utc))return;
        accrued=Elapsed(utc);segment=utc;Paused=!Paused;
    }
    public TimeSpan Finish(DateTime utc){
        accrued=Elapsed(utc);Running=Paused=false;return accrued;
    }
    public string Label(DateTime utc){
        var span=Elapsed(utc);
        return Format(CountUp?span:Duration-span,!CountUp);
    }
    public static string Format(TimeSpan span,bool roundUp=false){
        long total=(long)Math.Max(0,roundUp?Math.Ceiling(span.TotalSeconds):Math.Floor(span.TotalSeconds));
        return (total>=3600?(total/3600).ToString("00")+":":"")+((total/60)%60).ToString("00")+":"+(total%60).ToString("00");
    }
}

internal sealed class ResearchDigest46 {
    public DateTime Start,End;
    public int Completed,Notes,Starred,Upcoming;
    public readonly List<DateTime> Missing=new List<DateTime>();
    public string Text="";
    public string Range {get{return Book.Key(Start)+" 至 "+Book.Key(End);}}
    public string Key {get{return Book.Key(Start)+"/"+Book.Key(End);}}
}

internal static class ResearchLogic46 {
    const string Star="studio_report_star",Days="studio_report_days";
    public static bool Marked(Item item){
        return item!=null&&(item.Series?Book.HasDay(item.R,Days,item.Day):Book.Yes(item.R,Star));
    }
    public static void Mark(Row row,bool series,DateTime day,bool enabled){
        if(series){
            if(Book.HasDay(row,Days,day)!=enabled)Book.ToggleDay(row,Days,day);
            if(Book.Str(row,Days)=="")row.Remove(Days);
        }else if(enabled)row[Star]=true;else row.Remove(Star);
    }
    public static bool Clock(string value,out DateTime dt){
        return DateTime.TryParseExact(value,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out dt);
    }
    public static bool Day(string value,out DateTime dt){
        return Book.Parse(value,out dt)&&dt.Year>=1901&&dt.Year<=2199;
    }
    public static bool ValidRange(DateTime start,DateTime end){
        return start.Year>=1901&&end.Year<=2199&&end.Date>=start.Date&&(end.Date-start.Date).Days<366;
    }
    public static DateTime Meeting(ResearchPrefs46 prefs,DateTime now){
        DateTime time,date;
        if(!prefs.Enabled||!Clock(prefs.Time,out time))return DateTime.MinValue;
        if(prefs.Once){
            if(!Day(prefs.Date,out date))return DateTime.MinValue;
            var single=date+time.TimeOfDay;
            return single>now?single:DateTime.MinValue;
        }
        var next=now.Date.AddDays((prefs.Weekday-(int)now.DayOfWeek+7)%7)+time.TimeOfDay;
        return next>now?next:next.AddDays(7);
    }
    public static DateTime PrepDue(ResearchPrefs46 prefs,DateTime now){
        DateTime when=Meeting(prefs,now);
        return when!=DateTime.MinValue&&now.Date>=when.Date.AddDays(-1)?when:DateTime.MinValue;
    }
    public static bool Newer(DateTime meeting,string stamp){
        return meeting!=DateTime.MinValue&&String.CompareOrdinal(Book.Key(meeting),stamp)>0;
    }
    static bool Latin46(char c){return (c>='a'&&c<='z')||(c>='A'&&c<='Z');}
    static bool Contains(string title,params string[] words){
        foreach(string w in words){
            int pos=title.IndexOf(w,StringComparison.OrdinalIgnoreCase);
            // Avoid false English fragments such as "wallpaper" and "example".
            while(pos>=0){
                if(!Latin46(w[0])||((pos==0||!Latin46(title[pos-1]))&&
                   (pos+w.Length==title.Length||!Latin46(title[pos+w.Length]))))return true;
                pos=title.IndexOf(w,pos+1,StringComparison.OrdinalIgnoreCase);
            }
        }
        return false;
    }
    public static Desk46 Match(string title){
        if(String.IsNullOrWhiteSpace(title))return Desk46.Idle;
        if(Contains(title,"答辩","PPT","PPTX","幻灯片","演讲","presentation"))return Desk46.Talk;
        if(Contains(title,"组会","汇报","例会","lab meeting"))return Desk46.Meeting;
        if(Contains(title,"考试","复习","备考","测验","exam","exams"))return Desk46.Study;
        if(Contains(title,"回家","旅行","出行","出差","车票","机票","travel"))return Desk46.Trip;
        if(Contains(title,"放假","休息","度假","午休","vacation"))return Desk46.Rest;
        if(Contains(title,"写作","撰写","写论文","改论文","综述","稿件","投稿","manuscript"))return Desk46.Writing;
        if(Contains(title,"文献","paper","papers","reading","阅读","读书","精读","看论文","读论文","期刊","journal club"))return Desk46.Paper;
        if(Contains(title,"数据","统计","分析","作图","绘图","data","statistics","analysis"))return Desk46.Data;
        if(Contains(title,"实验","实验室","experiment","experiments"))return Desk46.Lab;
        if(Contains(title,"论文","文章修改","开题报告"))return Desk46.Writing;
        return Desk46.Idle;
    }
    // Prefer near reminders, then undated tasks, then the next timed one; ignore finished tasks.
    public static Desk46 Context(IEnumerable<Item> items,DateTime now){
        int best=Int32.MaxValue;Desk46 result=Desk46.Idle;
        foreach(Item i in items){
            if(i.Done||i.Day.Date!=now.Date)continue;
            var kind=Match(i.Title);if(kind==Desk46.Idle)continue;
            DateTime t;int rank=200;
            if(Clock(i.Time,out t)){
                int delta=(int)(t.TimeOfDay-now.TimeOfDay).TotalMinutes;
                rank=delta>=-60&&delta<=90?Math.Abs(delta):(delta>90?300+delta:2000-delta);
            }
            if(rank<best){result=kind;best=rank;}
        }
        return result;
    }
    sealed class Block {
        public readonly StringBuilder Lines=new StringBuilder();
        public void Add(string line){
            if(line.Length+Lines.Length>1800000)throw new InvalidDataException("记录较多，请缩短统计区间。");
            Lines.Append("- ").AppendLine(line.Replace("\r\n","\n").Replace('\r','\n').Replace("\n",Environment.NewLine+"  "));
        }
        public void Field(string key,string label,string text){
            if(!String.IsNullOrWhiteSpace(text))Add(key+" · "+label+"  "+text.Trim());
        }
        public void AppendTo(StringBuilder target,string title){
            target.AppendLine().Append("## ").AppendLine(title);
            if(Lines.Length==0)target.AppendLine("（暂无记录）");else target.Append(Lines.ToString());
        }
    }
    public static ResearchDigest46 Digest(Book book,Dictionary<string,Daily> notes,DateTime start,DateTime end,bool withText=true){
        start=start.Date;end=end.Date;
        if(!ValidRange(start,end))throw new ArgumentOutOfRangeException("end","区间需在 1901 至 2199 年之间，最长 366 天。");
        var result=new ResearchDigest46{Start=start,End=end};
        var star=new Block();var done=new Block();var work=new Block();var issues=new Block();var intended=new Block();var next=new Block();
        for(DateTime date=start;date<=end;date=date.AddDays(1)){
            string key=Book.Key(date);Daily n;bool hasJournal=notes.TryGetValue(key,out n)&&n!=null&&!n.Empty();
            int count=0;
            foreach(var item in book.On(date)){
                bool finished=item.Done,marked=Marked(item);
                if(finished){count++;result.Completed++;if(withText)done.Add(key+"  "+item.Title);}
                if(marked){result.Starred++;if(withText)star.Add(key+(finished?" · 已完成  ":" · 未完成  ")+item.Title);}
            }
            if(count>0&&!hasJournal)result.Missing.Add(date);
            if(!hasJournal)continue;
            result.Notes++;
            if(withText){
                work.Field(key,"实际工作",n.Work);work.Field(key,"结果、发现或卡点",n.Findings);
                issues.Field(key,"遗留问题",n.Issues);
                intended.Field(key,"下一步 / 想讨论",n.Plan);
                intended.Field(key,"下周计划",n.NextWeek);
            }
        }
        if(!withText)return result;
        for(DateTime date=end.AddDays(1);date<=end.AddDays(7);date=date.AddDays(1)){
            foreach(var item in book.On(date)){
                if(item.Done)continue;
                result.Upcoming++;
                next.Add(Book.Key(date)+(item.Time==""?"":" "+item.Time)+(Marked(item)?" ★":"")+"  "+item.Title);
            }
        }
        var text=new StringBuilder();
        text.AppendLine("# 组会汇报提纲  "+result.Range);
        text.AppendLine("勾选完成 "+result.Completed+" 项 · 每日总结 "+result.Notes+" 篇 · 标星 "+result.Starred+" 项");
        star.AppendTo(text,"值得汇报 · 来自标星日程");
        done.AppendTo(text,"已完成事项 · 按日程日期");
        work.AppendTo(text,"每日总结 · 原文");
        issues.AppendTo(text,"遗留问题 · 手动记录");
        intended.AppendTo(text,"下一步与下周计划 · 总结原文");
        next.AppendTo(text,"随后七天的待办 · "+Book.Key(end.AddDays(1))+" 至 "+Book.Key(end.AddDays(7)));
        if(result.Missing.Count>0){
            text.AppendLine().AppendLine("## 有完成事项但尚未写总结");
            text.AppendLine(String.Join("、",result.Missing.Select(Book.Key)));
        }
        result.Text=text.ToString();return result;
    }
}
}
