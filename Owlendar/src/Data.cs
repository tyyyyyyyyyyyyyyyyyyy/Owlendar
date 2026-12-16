using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using Row = System.Collections.Generic.Dictionary<string,object>;
using Diary = System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<System.Collections.Generic.Dictionary<string,object>>>;

namespace OwlStudio {
public class Options {
    public int Zoom48=100,ReaderFace48=0,RowGap48=0,TileGap48=0,Line48=0;
    public int Theme=0, Size=13, Density=1, Weeks=3, Alpha=100, Start=0, Width=1120, Height=684;
    public bool Time=false, Holiday=true, Hide=false, Pin=false, Artwork=true, Lines=true;
    public int RollerMode=0,TrickRate=2,HoverDelay=500;
    public string HamStripe="";
    public int MouseSkin=0;
    public string[] MouseParts=new string[6];
    public string MousePatch="";
    public int[] MouseLook=new[]{17,0,17,46,0,51};
    public OutfitDay MouseDay=new OutfitDay{Daily=true};
    public OutfitDay HamDay=new OutfitDay{Daily=true},OwlDay=new OutfitDay();
    public int[] OwlLook,HamLook;
    public bool VisitIcons=true,TwoStops=true;
    public int RoamMinutes=4,FocusMinutes=25;
    public int PetType=0,HamSkin=0,HamAccessory=0,RestStyle=0;
    public bool MarkNotes=true,ShowWeekly=true,Evening=false;
    public string ReviewTime="21:30",PlanDefaultTime=DraftEvent.DefaultReminderTime;
    public string[] HamParts=new string[6];
    public string Accent="";
    public bool AutoRows=false,FixedMonth=false,Images=true,Remember=true,Locked=false,Calm=true,Early=true,Tips=true;
    public bool Stream=true,LunarDays=true,Condense=false;
    public const int RestSecondsMin=1,RestSecondsMax=6,RestSecondsDefault=3;
    public int Tracking=0,Leading=145,CardGap=-1,TipMinutes=45,TipSeconds=RestSecondsDefault,TipRevision=0;
    public int MinRow=108,LimitChars=0,OwlSize=68,Skin=0,Outfit=0,WinX=-99999,WinY=-99999;
    public string CalendarKey="Ctrl+Alt+C",ChatKey="Ctrl+Alt+O";
    public string[] Parts=new string[6];
    public void Clamp() {
        Zoom48=Limit(Zoom48,84,126);ReaderFace48=Limit(ReaderFace48,0,3);RowGap48=Limit(RowGap48,-4,6);TileGap48=Limit(TileGap48,-3,6);Line48=Limit(Line48,-3,6);
        if(TipRevision==0){Tips=true;TipRevision=1;}
        TipMinutes=Limit(TipMinutes,5,120);TipSeconds=Limit(TipSeconds,RestSecondsMin,RestSecondsMax);
        PlanDefaultTime=DraftEvent.StandardTime(PlanDefaultTime);
        RoamMinutes=Limit(RoamMinutes,1,30);FocusMinutes=Limit(FocusMinutes,5,90);
        Tracking=Limit(Tracking,0,1);Leading=Limit(Leading,125,200);CardGap=CardGap<0?2+2*Limit(Density,0,2):Limit(CardGap,1,14);
        if(Size>=20)Tracking=0;
        MinRow=Limit(MinRow,65,240);LimitChars=Limit(LimitChars,0,99);OwlSize=Limit(OwlSize,42,96);
        Skin=Limit(Skin,0,11);Outfit=Limit(Outfit,0,11);
        PetType=Limit(PetType,0,2);HamSkin=Limit(HamSkin,0,11);HamAccessory=Limit(HamAccessory,0,11);RestStyle=Limit(RestStyle,0,3); 
        HoverDelay=HoverDelay==1000?1000:500;
        if(!Book.ColorOK(HamStripe))HamStripe="";
        if(HamDay==null)HamDay=new OutfitDay{Daily=true};
        if(OwlDay==null)OwlDay=new OutfitDay();
        MouseSkin=Limit(MouseSkin,0,11);
        if(MouseParts==null||MouseParts.Length!=6)MouseParts=new string[6];
        if(!Book.ColorOK(MousePatch))MousePatch="";
        if(MouseDay==null)MouseDay=new OutfitDay{Daily=true};
        MouseLook=Closet.Read(MouseLook,0);MouseDay.Validate();
        HamDay.Validate();OwlDay.Validate();
        RollerMode=Limit(RollerMode,0,3);TrickRate=Limit(TrickRate,0,3);
        if(OwlLook!=null)OwlLook=Closet.Read(OwlLook,Outfit);
        if(HamLook!=null)HamLook=Closet.Read(HamLook,HamAccessory);
        if(HamParts==null||HamParts.Length!=6)HamParts=new string[6];
        if(Parts==null||Parts.Length!=6)Parts=new string[6];
        Theme=Limit(Theme,0,3); Size=Limit(Size,11,20); Density=Limit(Density,0,2);
        Weeks=Limit(Weeks,0,6); Alpha=Limit(Alpha,60,100); Start=Limit(Start,0,1);
        Width=Limit(Width,740,4800); Height=Limit(Height,464,2800);
        if(!Book.ColorOK(Accent)) Accent="";
    }
    public static int Limit(int x,int low,int high) {return Math.Max(low,Math.Min(high,x));}
}
public class Item {
    public DateTime Day;
    public Row R;
    public bool Series;
    public string Key {get{return Series ? "__repeat__":Book.Key(Day);}}
    public bool Done {get{return Series?Book.HasDay(R,"studio_done",Day):Book.Yes(R,"done");}}
    public string Title {get{return Book.Str(R,"text");}}
    public string Stamp {get{return Book.Str(R,"remind_datetime");}}
    public string Time {get{return Stamp.Length>=16?Stamp.Substring(11,5):"";}}
    public string Note {
        get{
            string s=Title;
            if(!string.IsNullOrEmpty(Stamp))s+="\n提醒  "+(Series?Time:Stamp);
            if(Series)s+="\n"+Book.RuleName(R);
            if(Book.Yes(R,"is_countdown"))s+="\n倒数日  "+Book.Str(R,"countdown_date");
            return s;
        }
    }
}
public partial class Store {
    public static JavaScriptSerializer Json(){return new JavaScriptSerializer{MaxJsonLength=24*1024*1024,RecursionLimit=40};}
    public string Root;
    public string DataFile {get{return Path.Combine(Library,"agenda.json");}}
    public string ConfigFile {get{return Path.Combine(Root,"appearance.json");}}
    public Store(string path){Root=path;Directory.CreateDirectory(path);Locate();}
    public const int MaxBytes49=24*1024*1024;
    internal static string Encode49(object value){
        string json=Json().Serialize(value);
        if(Encoding.UTF8.GetByteCount(json)>MaxBytes49)throw new InvalidDataException("数据超过 24 MB，请精简内容后再保存。");
        return json;
    }
    public static T Read<T>(string path) {
        if(new FileInfo(path).Length>MaxBytes49)throw new InvalidDataException("文件超过 24 MB。");
        return Json().Deserialize<T>(File.ReadAllText(path, Encoding.UTF8));
    }
    public static void Save(string path, object value) {
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllText(tmp,Encode49(value),new UTF8Encoding(false));
            if(File.Exists(path)){
                // A just-written settings file can still be held briefly by another reader.
                // Retry the same atomic replace only while both originals are still present.
                for(int attempt=0;;attempt++){
                    try{File.Replace(tmp,path,path+".bak");break;}
                    catch(IOException error){
                        int code=error.HResult&0xffff;
                        if((code!=32&&code!=33&&code!=1175)||attempt>=4||!File.Exists(tmp)||!File.Exists(path))throw;
                        System.Threading.Thread.Sleep(12<<attempt);
                    }
                }
            }
            else File.Move(tmp,path);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    public static void Export(string path,object value){
        string body=Encode49(value);
        using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write))
        using(var w=new StreamWriter(stream,new UTF8Encoding(false)))w.Write(body);
    }
}
public class Book {
    public Diary Rows=new Diary();
    public static string Key(DateTime day){return day.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);}
    public static bool Parse(string s,out DateTime day) {return DateTime.TryParseExact(s,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out day);}
    public static string Str(Row r,string key) {object val;return r!=null&&r.TryGetValue(key,out val)&&val!=null?val.ToString():"";}
    public static bool Yes(Row r,string key){return Str(r,key).Equals("True",StringComparison.OrdinalIgnoreCase);}
    public static int Num(Row r,string key,int fallback) {int n;return int.TryParse(Str(r,key),out n)?n:fallback;}
    public static bool ColorOK(string c){return c!=null && c.Length==7&&c[0]=='#'&&c.Skip(1).All(Uri.IsHexDigit);}
    public static Row Rule(Row r){object o;return r.TryGetValue("repeat",out o)?o as Row:null;}
    public static string RuleName(Row r){
        Row rule=Rule(r);
        switch(Str(rule,"type")){
            case "interval":return "每 "+Num(rule,"step",1)+" 天";
            case "daily":return "每天";
            case "weekdays":case "workday":case "weekday":case "workdays":return "每个工作日";
            case "weekly":return "每周";
            case "monthly":return "每月";
            default:return "重复日程";
        }
    }
    public static bool HasDay(Row r,string k,DateTime day){return ("|"+Str(r,k)+"|").Contains("|"+Key(day)+"|");}
    public static void ToggleDay(Row r,string k,DateTime day) {
        var list=Str(r,k).Split(new[]{'|'},StringSplitOptions.RemoveEmptyEntries).ToList();
        if(!list.Remove(Key(day)))list.Add(Key(day));
        r[k]=string.Join("|",list);
    }
    public static bool Matches(Row r,DateTime day) {
        Row rule=Rule(r); DateTime since;
        if(rule==null||!Parse(Str(rule,"from"),out since)||day<since||HasDay(r,"studio_skip",day))return false;
        int dow=((int)day.DayOfWeek+6)%7;
        switch(Str(rule,"type")){
            case "interval":return (day-since).Days%Math.Max(1,Num(rule,"step",1))==0;
            case "daily":return true;
            case "weekly":return dow==Num(rule,"weekday",((int)since.DayOfWeek+6)%7);
            case "monthly":return day.Day==Num(rule,"month_day",since.Day);
            case "weekdays":case "workday":case "weekday":case "workdays":return dow<5;
        }
        return false;
    }
    public static Diary Load(string path){
        Diary d=Store.Read<Diary>(path);
        if(d==null)throw new InvalidDataException();
        foreach(var entry in d){
            DateTime dt;
            if(entry.Value==null||(entry.Key!="__repeat__" && !Parse(entry.Key,out dt)))throw new InvalidDataException();
            foreach(Row r in entry.Value){
                if(r==null||!r.ContainsKey("text")||!(r["text"] is string))throw new InvalidDataException();
                if(entry.Key=="__repeat__"&&(Rule(r)==null||!Parse(Str(Rule(r),"from"),out dt)))throw new InvalidDataException();
            }
        }
        return d;
    }
    public static string Signature(Row r) {
        return Store.Json().Serialize(r.OrderBy(p=>p.Key).ToDictionary(p=>p.Key,p=>p.Value));
    }
    public int Merge(Diary incoming){
        int n=0;
        foreach(var pair in incoming){
            List<Row> list;
            if(!Rows.TryGetValue(pair.Key,out list))Rows[pair.Key]=list=new List<Row>();
            var seen=list.GroupBy(Signature).ToDictionary(g=>g.Key,g=>g.Count());
            foreach(Row r in pair.Value){
                string sig=Signature(r);
                if(seen.ContainsKey(sig)&&seen[sig]>0)seen[sig]--;
                else {list.Add(r);n++;}
            }
        }
        return n;
    }
    public IEnumerable<Item> On(DateTime day) {
        List<Row> list;
        if(Rows.TryGetValue(Key(day),out list))foreach(var r in list)yield return new Item{Day=day,R=r};
        if(Rows.TryGetValue("__repeat__",out list))foreach(var r in list)if(Matches(r,day))yield return new Item{Day=day,R=r,Series=true};
    }
    public IEnumerable<Item> All(){
        foreach(var pair in Rows)foreach(Row r in pair.Value){
            DateTime d; bool rep=pair.Key=="__repeat__";
            if(Parse(rep?Str(Rule(r),"from"):pair.Key,out d))yield return new Item{Day=d,R=r,Series=rep};
        }
    }
    public void Add(DateTime day,Row r) {
        string key=Rule(r)==null?Key(day):"__repeat__";
        if(!Rows.ContainsKey(key))Rows[key]=new List<Row>();
        Rows[key].Add(r);
    }
    public void Drop(Item i) {var list=Rows[i.Key];list.Remove(i.R);if(list.Count==0)Rows.Remove(i.Key);}
    public static void Toggle(Item i) {
        if(i.Series)ToggleDay(i.R,"studio_done",i.Day);
        else i.R["done"]=!i.Done;
    }
    public static Row New(string text,string color) {
        return new Row{{"text",text},{"tag_color",color},{"font","Microsoft YaHei"},{"size",10},{"color","#cad3f5"},{"remind_method","仅弹窗"},{"remind_datetime",""},{"reminded",false},{"done",false},{"group_id",""},{"image_path",""},{"is_countdown",false},{"countdown_date",""},{"repeat",null}};
    }
    public static string LunarName(DateTime d,bool full){
        if(d<Lunar.MinSupportedDateTime||d>Lunar.MaxSupportedDateTime)return "";
        int m=Lunar.GetMonth(d),leap=Lunar.GetLeapMonth(Lunar.GetYear(d)),day=Lunar.GetDayOfMonth(d);
        string[] months={"正","二","三","四","五","六","七","八","九","十","冬","腊"};
        string month=(m==leap?"闰":"")+months[m-1-(leap>0&&m>=leap?1:0)]+"月";
        string num=day==10?"初十":day==20?"二十":day==30?"三十":new[]{"初","十","廿"}[day/10]+"〇一二三四五六七八九"[day%10];
        return full?month+num:day==1?month:num;
    }
    public static string Holiday(DateTime d){
        string traditional=Traditional(d);
        if(traditional!="")return traditional;
        if(d.Year>=1901&&d.Year<=2099){
            int y=d.Year%100;
            if(d.Month==4&&d.Day==(int)(y*.2422+(d.Year>=2000?4.81:5.59))-y/4)return "清明";
        }
        switch(d.Month*100+d.Day) {
            case 101:return "元旦";case 214:return "情人节";case 308:return "妇女节";case 312:return "植树节";
            case 501:return "劳动节";case 504:return "青年节";case 601:return "儿童节";case 701:return "建党节";
            case 801:return "建军节";case 910:return "教师节";case 1001:return "国庆节";case 1213:return "国家公祭日";
            case 1224:return "平安夜";case 1225:return "圣诞节";case 1231:return "跨年夜";
        }
        return "";
    }
    static string Traditional(DateTime d){
        var cal=Lunar;
        if(d>=cal.MinSupportedDateTime&&d.AddDays(1)<=cal.MaxSupportedDateTime){
            int leap=cal.GetLeapMonth(cal.GetYear(d)),m=cal.GetMonth(d);
            if(m==leap)return "";
            if(leap>0&&m>leap)m--;
            if(cal.GetDayOfYear(d.AddDays(1))==1)return "除夕";
            switch(m*100+cal.GetDayOfMonth(d)){
                case 101:return "春节";case 115:return "元宵节";case 505:return "端午节";case 707:return "七夕";
                case 815:return "中秋节";case 909:return "重阳节";case 1208:return "腊八节";
            }
        }
        return "";
    }
    static readonly ChineseLunisolarCalendar Lunar=new ChineseLunisolarCalendar();
}
}
