using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;
using Row=System.Collections.Generic.Dictionary<string,object>;
namespace OwlStudio {
public class DraftEvent {
    public string Title="",Time="",Rule="",OffsetNote="";
    public bool DefaultedTime;
    public const string DefaultReminderTime="09:00";
    public string ReminderStamp(DateTime day){return Time==""?"":Book.Key(day)+" "+Time;}
    public bool HasElapsed(DateTime now){
        DateTime t;
        return DateTime.TryParseExact(ReminderStamp(Start),"yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out t)&&t<=now;
    }
    public static bool RequestsReminder(string line){
        return Regex.IsMatch(RelativeDate.Unquoted(line),@"提醒我|请提醒|提醒一下|通知我|叫我|不用提醒|不要提醒|不设提醒|别提醒");
    }
    public static string StandardTime(string time){
        DateTime t;
        return DateTime.TryParseExact(time,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out t)
            ?t.ToString("HH:mm",CultureInfo.InvariantCulture):DefaultReminderTime;
    }
    public int Step;
    public DateTime Start,End;
    public bool Count;
    public Row Repeat(){
        if(Rule=="")return null;
        return new Row{{"type",Rule},{"weekday",Rule=="weekly"?(object)(((int)Start.DayOfWeek+6)%7):null},{"month_day",Rule=="monthly"?(object)Start.Day:null},{"from",Book.Key(Start)},{"step",Step}};
    }
    public static readonly string DayPattern=@"\d{4}-\d{1,2}-\d{1,2}|(?:\d{4}年)?\d{1,2}月\d{1,2}[日号]?|大后天|后天|明天|明早|明晚|今晚|今天|昨天|(?:下下|下|这|本)?(?:周|星期)[一二三四五六日天]|(?<!\d)\d{1,2}[号日]";
    static int Digit(string s){
        int v;
        if(int.TryParse(s,out v))return v;
        string digits="零一二三四五六七八九";
        s=s.Replace('两','二');
        if(s.Contains('十')){
            var a=s.Split('十');return (a[0]==""?1:Digit(a[0]))*10+(a[1]==""?0:Digit(a[1]));
        }
        return digits.IndexOf(s);
    }
    public static DateTime Day(string s,DateTime now){
        if(s=="")return now;
        if(s=="昨天")return now.AddDays(-1);
        if(s.StartsWith("明"))return now.AddDays(1);
        if(s=="大后天")return now.AddDays(3);
        if(s=="后天")return now.AddDays(2);
        if(s.Contains("周")||s.Contains("星期")){
            int i="一二三四五六日".IndexOf(s.Replace('天','日').Last());
            int delta=i-((int)now.DayOfWeek+6)%7;
            if(s.StartsWith("下下"))delta+=14;
            else if(s.StartsWith("下")||(delta<0&&!s.StartsWith("本")&&!s.StartsWith("这")))delta+=7;
            return now.AddDays(delta);
        }
        if(s.StartsWith("今"))return now;
        int[] n=Regex.Matches(s,@"\d+").Cast<Match>().Select(m=>int.Parse(m.Value)).ToArray();
        if(n.Length==3)return new DateTime(n[0],n[1],n[2]);
        if(n.Length==2){
            int y=now.Year+(n[0]*100+n[1]<now.Month*100+now.Day?1:0);
            return new DateTime(y,n[0],n[1]);
        }
        var month=new DateTime(now.Year,now.Month,1);if(n[0]<now.Day)month=month.AddMonths(1);
        return new DateTime(month.Year,month.Month,n[0]);
    }
    public static DraftEvent Parse(string line,DateTime today,string defaultTime=DefaultReminderTime){
        today=today.Date;
        var v=new DraftEvent{Start=today,End=today};
        string s=line.Trim().Replace("明晚","明天晚上").Replace("明早","明天早上").Replace("今晚","今天晚上");
        string controls=RelativeDate.Unquoted(s);
        bool noReminder=Regex.IsMatch(controls,@"不(?:设|要|用)(?:再)?提醒|无提醒|别提醒");
        bool requestReminder=RequestsReminder(controls);
        var relative=RelativeDate.Match(s);
        if(RelativeDate.UnsupportedRecurrence(s)||(!relative.Success&&RelativeDate.NeedsPreciseDate(s))
            ||relative.Success&&RelativeDate.IncompletePrefix(relative,s))throw new FormatException();
        var span=Regex.Match(controls,@"("+DayPattern+@")\s*(?:到|至|~|～)\s*("+DayPattern+")");
        var interval=Regex.Match(controls,@"每(隔)?([零一二两三四五六七八九十\d]{1,3})天");
        if(relative.Success){
            v.Start=v.End=RelativeDate.Resolve(relative,today,out v.OffsetNote);
            s=s.Remove(relative.Index,relative.Length);
        }else if(span.Success){
            v.Start=Day(span.Groups[1].Value,today);
            var endWord=span.Groups[2].Value;
            v.End=Day(endWord,Regex.IsMatch(endWord,@"^\d")?v.Start:today);
            if(v.End<v.Start||v.End.Subtract(v.Start).Days>3659)throw new FormatException();
            s=s.Replace(span.Value,"").Replace("每天","");
        }else if(interval.Success){
            v.Step=Digit(interval.Groups[2].Value)+(interval.Groups[1].Success?1:0);
            if(v.Step<1||v.Step>999)throw new FormatException();
            v.Rule="interval";s=s.Replace(interval.Value,"");
        }else if(Regex.IsMatch(s,@"每个?工作日")){v.Rule="workday";s=Regex.Replace(s,"每个?工作日","");}
        else if(Regex.IsMatch(s,@"每(?:周|星期)[一二三四五六日天]")){v.Rule="weekly";s=s.Replace("每周","周").Replace("每星期","星期");}
        else if(Regex.IsMatch(s,@"每月\d{1,2}[日号]")){v.Rule="monthly";s=s.Replace("每月","");}
        else if(s.Contains("每天")){v.Rule="daily";s=s.Replace("每天","");}
        if(!span.Success&&!relative.Success){
            var d=Regex.Match(RelativeDate.Unquoted(s),DayPattern);if(d.Success){v.Start=Day(d.Value,today);s=s.Remove(d.Index,d.Length);}
            if(v.Rule=="workday")while(v.Start.DayOfWeek==DayOfWeek.Sunday||v.Start.DayOfWeek==DayOfWeek.Saturday)v.Start=v.Start.AddDays(1);
            v.End=v.Start;
        }
        var t=Regex.Match(RelativeDate.Unquoted(s),@"(凌晨|上午|早上|中午|下午|晚上|傍晚|晚|早)?\s*([零一二两三四五六七八九十\d]{1,3})\s*(?:[:：](\d{1,2})|点(?:(半|一刻|三刻|\d{1,2})分?)?)");
        if(t.Success){
            int h=Digit(t.Groups[2].Value);
            string part=t.Groups[4].Value+t.Groups[3].Value;
            int min=part==""?0:part=="半"?30:part=="一刻"?15:part=="三刻"?45:int.Parse(part);
            if(h<12&&(Regex.IsMatch(t.Groups[1].Value,"下午|晚")||t.Groups[1].Value=="中午"&&h<=6))h+=12;
            if(h==12&&Regex.IsMatch(t.Groups[1].Value,"凌晨|上午"))h=0;
            if(h<0||h>23||min>59)throw new FormatException();
            v.Time=h.ToString("00")+":"+min.ToString("00");s=s.Remove(t.Index,t.Length);
        }
        if(noReminder)v.Time="";
        else if(v.Time==""&&(relative.Success||requestReminder)){v.Time=StandardTime(defaultTime);v.DefaultedTime=true;}
        v.Count=s.Contains("倒数日")||s.Contains("倒计时");
        var quote=Regex.Match(s,"[『「“'\"【](.+?)[』」”'\"】]");
        s=Regex.Replace(s,@"倒数日|倒计时|不(?:设|要|用)(?:再)?提醒|无提醒|别提醒|帮我记一下|帮我记|帮我建|帮我加|请(?:你)?提醒(?:我|一下)?|提醒我|提醒一下|通知我|叫我|新建|新增|添加|记一下|创建|安排一下|安排一个|加一个|加个|创建一个|日程[:：]?","");
        s=Regex.Replace(s.Trim(' ','，',',','。','！','、','：'),@"^(?:请|我|从|在|到时候|记得|再|要|打算|需要|去|，|,|\s)+","");
        v.Title=quote.Success?quote.Groups[1].Value:s.Trim(' ','，',',','。','！');
        if(v.Start.Year<1901||v.End.Year>2199)throw new FormatException();
        return v;
    }
}
}
