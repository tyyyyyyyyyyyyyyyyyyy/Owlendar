using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.IO;

namespace OwlStudio {
// No calendar descriptions, chat logs or credentials are ever stored with these pages.
public sealed class MemoryMark46 {
    public string Id="", Day="", Observed="";
    public int Pet;
    public bool FromRecord;
}
public sealed class MemoryText46 {
    public string Id="", Scene="", Text="";
    public int Voice=-1, Pet=-1;
    public MemoryText46() {}
    public MemoryText46(string id,string scene,string text,int voice,int pet){
        Id=id;Scene=scene;Text=text;Voice=voice;Pet=pet;
    }
    public string Say(string name){return Text.Replace("{我}",name??"");}
}
public sealed class MemoryShelf46 {
    public int Version=1, Voice=1, High, LastYear;
    public bool Lines=true, Album=true, Prefer=true;
    public string Last="";
    public List<MemoryText46> Own=new List<MemoryText46>();
    public List<string> Hearts=new List<string>(),Muted=new List<string>();
    public List<MemoryMark46> Pages=new List<MemoryMark46>();
    public Dictionary<string,List<string>> Seen=new Dictionary<string,List<string>>();
    public void Validate(){
        if(Version!=1||Pages==null||Own==null||Own.Count>240||Hearts==null||Muted==null||Seen==null||
           High<0||LastYear<0||LastYear>9999||Voice<0||Voice>3||Last==null)throw new InvalidDataException();
        var ids=new HashSet<string>(StringComparer.Ordinal);
        DateTime d;
        foreach(var page in Pages){
            if(page==null||string.IsNullOrEmpty(page.Id)||page.Id.Length>64||page.Pet<0||page.Pet>2||
               !MemoryBook46.Parse(page.Day,out d)||(!string.IsNullOrEmpty(page.Observed)&&!MemoryBook46.Parse(page.Observed,out d))||!ids.Add(page.Id))throw new InvalidDataException();
        }
        var all=new HashSet<string>(MemoryLines46.Catalog.Select(x=>x.Id));
        foreach(var l in Own){
            if(l==null||l.Id==null||l.Id.Length>48||!l.Id.StartsWith("u.",StringComparison.Ordinal)||!all.Add(l.Id)||
               l.Pet< -1||l.Pet>2||l.Voice< -1||l.Voice>3||!MemoryLines46.Scenes.Contains(l.Scene)||
               string.IsNullOrWhiteSpace(l.Text)||l.Text.Length>60||l.Text.Any(char.IsControl))throw new InvalidDataException();
        }
        Muted=Muted.Where(all.Contains).Distinct().ToList();
        Hearts=Hearts.Where(id=>all.Contains(id)&&!Muted.Contains(id)).Distinct().ToList();
        if(Seen.Count>256)throw new InvalidDataException();
        foreach(var k in Seen.Keys.ToArray()){
            if(Seen[k]==null||k.Length>48)throw new InvalidDataException();
            Seen[k]=Seen[k].Where(all.Contains).Distinct().ToList();
        }
    }
    public IEnumerable<MemoryText46> Eligible(string scene,int pet){
        return MemoryLines46.Catalog.Concat(Own).Where(x=>
            x.Scene==scene&&(x.Pet<0||x.Pet==pet)&&(x.Voice<0||x.Voice==Voice));
    }
    public bool AddLine(string scene,string raw,int pet,int voice){
        string line=(raw??"").Trim();
        if(pet< -1||pet>2||voice< -1||voice>3||!MemoryLines46.Scenes.Contains(scene)||line.Length<1||
           line.Length>60||line.Any(char.IsControl)||Own.Count>=240||
           MemoryLines46.Catalog.Concat(Own).Any(x=>x.Text==line&&x.Scene==scene&&
            (x.Pet<0||pet<0||x.Pet==pet)&&(x.Voice<0||voice<0||x.Voice==voice)))return false;
        Own.Add(new MemoryText46("u."+Guid.NewGuid().ToString("N"),scene,line,voice,pet));return true;
    }
    public void RemoveLine(string id){
        if(Own.RemoveAll(x=>x.Id==id)==0)return;
        Hearts.Remove(id);Muted.Remove(id);
        foreach(var bag in Seen.Values)bag.Remove(id);
        if(Last==id)Last="";
    }
    public void Like(string id){if(!Hearts.Remove(id)){Muted.Remove(id);Hearts.Add(id);}}
    public void Mute(string id){if(!Muted.Remove(id)){Hearts.Remove(id);Muted.Add(id);}}
    public MemoryText46 Next(string scene,int pet,Random rng,bool preview=false){
        if((!Lines&&!preview)||pet<0||pet>2)return null;
        var available=Eligible(scene,pet).Where(x=>!Muted.Contains(x.Id)).ToList();
        if(available.Count==0)return null;
        string key=scene+"."+pet+"."+Voice;
        List<string> used;
        if(!Seen.TryGetValue(key,out used))Seen[key]=used=new List<string>();
        var rest=available.Where(x=>!used.Contains(x.Id)).ToList();
        if(rest.Count==0){used.Clear();rest=available;}
        if(rest.Count>1)rest=rest.Where(x=>x.Id!=Last).ToList();
        if(Prefer&&rest.Any(x=>Hearts.Contains(x.Id)))rest=rest.Where(x=>Hearts.Contains(x.Id)).ToList();
        var pick=rest[rng.Next(rest.Count)];
        used.Add(pick.Id);Last=pick.Id;return pick;
    }
}
static class MemoryBook46 {
    public static readonly int[] DayGoals={7,30,100,365},TaskGoals={10,50,100,500};
    public static string Stamp(DateTime now){return now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);}
    public static bool Parse(string raw,out DateTime d){
        return DateTime.TryParseExact(raw,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out d);
    }
    public static bool Award(MemoryShelf46 b,string id,int pet,DateTime day,bool fromRecord=false){
        if(!b.Album||pet<0||pet>2||b.Pages.Any(x=>x.Id==id))return false;
        b.Pages.Add(new MemoryMark46{Id=id,Day=Stamp(day),Pet=pet,FromRecord=fromRecord});return true;
    }
    // Observe birthdays only on the local month/day. Elapsed calendar days are not attendance streaks.
    public static bool Calendar(MemoryShelf46 b,DateTime now,int active,string userBirth,string[] births,string[] met,bool opened){
        if(!b.Album||active<0||active>2)return false;
        DateTime day=now.Date;string md=day.ToString("MM-dd",CultureInfo.InvariantCulture);
        int year=day.Year;bool changed=false;
        if(opened&&year>b.LastYear){
            // A December upgrade cannot tell if an earlier January open took place.
            if(b.LastYear>0||day.Month==1)changed|=Award(b,"year."+year,active,day);
            b.LastYear=year;changed=true;
        }
        if(md==userBirth)changed|=Award(b,"birthday."+year,active,day);
        for(int pet=0;pet<3;pet++){
            if(births!=null&&births.Length>pet&&births[pet]==md)changed|=Award(b,"petday."+pet+"."+year,pet,day);
            string key="met."+pet;
            var mark=b.Pages.FirstOrDefault(x=>x.Id==key);
            if(pet!=active&&mark==null)continue;
            DateTime start=day;
            bool configured=met!=null&&pet<met.Length&&Parse(met[pet],out start)&&start.Date<=day;
            if(!configured&&(mark==null||!Parse(string.IsNullOrEmpty(mark.Observed)?mark.Day:mark.Observed,out start)))start=day;
            if(mark==null){
                changed|=Award(b,key,pet,start);
                b.Pages[b.Pages.Count-1].Observed=Stamp(day);
            }else if(mark.Day!=Stamp(start)){mark.Day=Stamp(start);changed=true;}
            int days=(day-start).Days;
            foreach(int n in DayGoals)if(days>=n){
                string elapsedKey="days."+pet+"."+n;
                var old=b.Pages.FirstOrDefault(x=>x.Id==elapsedKey);
                var date=start.AddDays(n);
                if(old==null)changed|=Award(b,elapsedKey,pet,date);
                else if(old.Day!=Stamp(date)){old.Day=Stamp(date);changed=true;}
            }
            if(start.Year<year&&start.Month==day.Month&&start.Day==day.Day)
                changed|=Award(b,"anniversary."+pet+"."+year,pet,day);
        }
        return changed;
    }
    // Older books have neither action IDs nor completion timestamps.
    // Aggregate confirmed occurrences (never clicks) and never retract an award on undo.
    public static bool RecordTasks(MemoryShelf46 b,int pet,DateTime now,IDictionary<DateTime,int> completed,Func<DateTime,bool> fullyDone,bool historical){
        if(!b.Album)return false;
        bool changed=false,needFull=!b.Pages.Any(x=>x.Id=="full");
        int count=0,goal=0;
        foreach(var kv in completed.Where(x=>x.Value>0&&x.Key.Date<=now.Date).OrderBy(x=>x.Key)){
            DateTime date=historical?kv.Key:now.Date;
            if(count==0)changed|=Award(b,"task",pet,date,historical);
            if(needFull&&fullyDone(kv.Key)){
                changed|=Award(b,"full",pet,kv.Key,true);needFull=false;
            }
            count+=kv.Value;
            while(goal<TaskGoals.Length&&count>=TaskGoals[goal]){
                changed|=Award(b,"tasks."+TaskGoals[goal],pet,date,historical);goal++;
            }
        }
        if(count>b.High){b.High=count;changed=true;}
        return changed;
    }
    public static bool RecordJournal(MemoryShelf46 b,int pet,DateTime now,IEnumerable<string> saved,bool historical){
        if(!b.Album||b.Pages.Any(x=>x.Id=="journal"))return false;
        DateTime day,earliest=DateTime.MaxValue;
        foreach(string key in saved)if(Parse(key,out day)&&day<earliest&&day<=now.Date)earliest=day;
        return earliest!=DateTime.MaxValue&&Award(b,"journal",pet,historical?earliest:now.Date,historical);
    }
    public static bool Confirm(MemoryShelf46 b,int pet,DateTime now,string key){
        return (key=="focus"||key=="meeting")&&Award(b,key,pet,now);
    }
    public static string Scene(string scene,DateTime now,bool pending){
        if(scene=="idle"||scene=="auto"||string.IsNullOrEmpty(scene)){
            int h=now.Hour;
            return h<6||h>=23?"night":h<9?"morning":h<11?"idle":h<14?"noon":h<18?"afternoon":
                pending&&h>=20?"open":"evening";
        }
        if(scene=="task"||scene=="full-day")return "done";
        if(scene=="return"||scene=="back")return "welcome";
        if(scene=="unfinished"||scene=="pending")return "open";
        if(scene=="setback")return "research";
        if(scene=="break")return "rest";
        return MemoryLines46.Scenes.Contains(scene)?scene:"idle";
    }
}
}
