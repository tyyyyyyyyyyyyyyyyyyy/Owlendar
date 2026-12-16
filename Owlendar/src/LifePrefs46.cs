using System;
using System.Globalization;
using System.Linq;
using System.IO;
using System.Text;

namespace OwlStudio {
public class LifeProfile {
    public string Nickname="",Birth="",Met="";
    // 0 species default, 1 gentle, 2 curious, 3 playful.
    public int Temperament,Activity=2;
    public int[] Likes=new int[0],Dislikes=new int[0];
}
public class LifeBookmark {
    public string Label="",Date="";
}
public class LifePrefs {
    public LifeProfile[] Profiles={new LifeProfile(),new LifeProfile(),new LifeProfile()};
    public int Preset=3,Rotation=0,VisitMinutes=65,VisitSeconds=12;
    public bool Pair=true,Trio=false,Exploration=true,Pointer=true,Words=true;
    public bool Reduced=false,LowPower=false,Dnd=false,PauseFullScreen=true,Presentation=false;
    public string LastRotation="",UserBirth="";
    public int SurpriseMask=31;
    public LifeBookmark[] Bookmarks=new LifeBookmark[0];
    public string ResearchQuestion="",ResearchEvidence="",ResearchNext="";
    public string CapsuleText="",CapsuleDate="";
    public static readonly string[] DefaultNames={"小咕","团子","墨豆"};
    public static readonly string[][] NameAliases={new[]{"小咕","猫头鹰"},new[]{"团子","金丝熊"},new[]{"墨豆","小墨","小鼠","C57"}};
    public static string Day(DateTime date){return date.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);}
    public static bool TryDay(string text,out DateTime date){
        return DateTime.TryParseExact((text??"").Trim(),"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out date)&&date.Year>=1901&&date.Year<=2199;
    }
    public static bool TryBirthday(string text,out string date){
        text=(text??"").Trim();date="";
        if(text=="")return true;
        DateTime parsed;
        if(!DateTime.TryParseExact("2000-"+text,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out parsed))return false;
        date=parsed.ToString("MM-dd",CultureInfo.InvariantCulture);return true;
    }
    public string Name(int pet){return string.IsNullOrEmpty(Profiles[pet].Nickname)?DefaultNames[pet]:Profiles[pet].Nickname;}
    public int Who(string name){
        name=(name??"").Trim();
        for(int i=0;i<3;i++)if(NameAliases[i].Contains(name,StringComparer.OrdinalIgnoreCase))return i;
        for(int i=0;i<3;i++)if(string.Equals(Name(i),name,StringComparison.OrdinalIgnoreCase))return i;
        return -1;
    }
    public bool ValidName(int pet,string name){
        var n=(name??"").Trim();
        if(n=="")return true;
        if(n.Length>12||n.IndexOfAny(new[]{'\\','/',':','\n','\r','\t'})>=0||n.Any(char.IsControl)||string.Equals(n,"你",StringComparison.Ordinal))return false;
        for(int i=0;i<3;i++)if(i!=pet&&(NameAliases[i].Contains(n,StringComparer.OrdinalIgnoreCase)||string.Equals(Name(i),n,StringComparison.OrdinalIgnoreCase)))return false;
        return true;
    }
    public static string RotationKey(DateTime d,int mode){
        if(mode==1)return Day(d);
        if(mode==2)return Day(d.AddDays(-((int)d.DayOfWeek+6)%7));
        return "";
    }
    public static int NextPet(int current,int draw){
        if(draw<0||draw>1||current<0||current>2)throw new ArgumentOutOfRangeException();
        return draw>=current?draw+1:draw;
    }
    static int Limit(int n,int lo,int hi){return Math.Min(hi,Math.Max(lo,n));}
    static string Text(string s,int maximum){
        s=(s??"").Trim();return s.Length<=maximum?s:s.Substring(0,maximum);
    }
    public void Validate(int actionCount){
        if(Profiles==null||Profiles.Length!=3)Profiles=new[]{new LifeProfile(),new LifeProfile(),new LifeProfile()};
        for(int i=0;i<3;i++)if(Profiles[i]==null)Profiles[i]=new LifeProfile();
        for(int i=0;i<3;i++){
            var profile=Profiles[i];string birthday;DateTime met;
            profile.Nickname=Text(profile.Nickname,12);
            if(!ValidName(i,profile.Nickname))profile.Nickname="";
            profile.Birth=TryBirthday(profile.Birth,out birthday)?birthday:"";
            profile.Met=TryDay(profile.Met,out met)?Day(met):"";
            profile.Temperament=Limit(profile.Temperament,0,3);profile.Activity=Limit(profile.Activity,0,3);
            profile.Dislikes=(profile.Dislikes??new int[0]).Where(id=>id>=1&&id<=actionCount).Distinct().ToArray();
            profile.Likes=(profile.Likes??new int[0]).Where(id=>id>=1&&id<=actionCount&&!profile.Dislikes.Contains(id)).Distinct().ToArray();
        }
        string userBirth;UserBirth=TryBirthday(UserBirth,out userBirth)?userBirth:"";
        Preset=Limit(Preset,0,3);Rotation=Limit(Rotation,0,2);
        VisitMinutes=Limit(VisitMinutes,10,240);VisitSeconds=Limit(VisitSeconds,6,32);
        DateTime unused;LastRotation=TryDay(LastRotation,out unused)?Day(unused):"";
        SurpriseMask&=31;
        Bookmarks=(Bookmarks??new LifeBookmark[0]).Where(b=>b!=null&&TryDay(b.Date,out unused))
            .GroupBy(b=>b.Date).Select(g=>g.First()).Take(5).ToArray();
        foreach(var b in Bookmarks){b.Label=Text(b.Label,18);if(b.Label=="")b.Label=b.Date;}
        ResearchQuestion=Text(ResearchQuestion,1000);ResearchEvidence=Text(ResearchEvidence,2000);ResearchNext=Text(ResearchNext,1000);
        CapsuleText=Text(CapsuleText,1500);if(!TryDay(CapsuleDate,out unused))CapsuleDate="";
    }
    public int[] ActionPool(int pet,int count){
        return Enumerable.Range(1,count).Where(i=>!Profiles[pet].Dislikes.Contains(i)).ToArray();
    }
    public double ActivityFactor(int pet){
        var q=Profiles[pet];
        double v=new[]{3.2,1.6,1.0,.74}[q.Activity];
        return v*(q.Temperament==1?1.35:q.Temperament==3?.79:1);
    }
}

static class LifeUpgrade46 {
    static readonly string[] Files={"appearance.json","outfits.json","library-path.json","companion-life.json","companion-weather.json","companion-memory-v46.json","research46.json"};
    // Copy only configuration files verbatim. No agenda, chats, credentials, or message text.
    public static bool Backup(string root){
        string dest=Path.Combine(root,"backup-before-4.9");
        string marker=Path.Combine(dest,"backup-complete.txt");
        if(File.Exists(marker))return true;
        try{
            Directory.CreateDirectory(dest);
            foreach(string name in Files){
                string from=Path.Combine(root,name),to=Path.Combine(dest,name);
                if(!File.Exists(from)||File.Exists(to))continue;
                string tmp=to+"."+Guid.NewGuid().ToString("N")+".partial";
                try{File.Copy(from,tmp,false);File.Move(tmp,to);}
                finally{if(File.Exists(tmp))File.Delete(tmp);}
            }
            string pending=marker+".tmp";
            File.WriteAllText(pending,"Owlendar 4.9 configuration backup, "+DateTime.UtcNow.ToString("o",CultureInfo.InvariantCulture),new UTF8Encoding(false));
            File.Move(pending,marker);
            return true;
        }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
    }
}
}
