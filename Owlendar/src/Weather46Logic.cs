using System;
using System.Globalization;
namespace OwlStudio {
// Online weather uses only a city chosen by the user.
public sealed class Weather46Prefs {
    public bool Enabled=true, Routine=true, Welcome=true;
    public bool Online=false;
    public SkyCity47 City;
    [System.Web.Script.Serialization.ScriptIgnore]
    public int Effective {get{return Online&&City!=null&&City.Fresh(DateTime.UtcNow)?City.Sky:Weather;}}
    public int Wake=420, Night=1410, Idle=20, Weather=0, Season=0;
    public static int Wrap(int m){return (m%1440+1440)%1440;}
    public static string Clock(int m){m=Wrap(m);return (m/60).ToString("00",CultureInfo.InvariantCulture)+":"+(m%60).ToString("00",CultureInfo.InvariantCulture);}
    public void Validate(){
        if(City!=null&&!City.Valid())City=null;
        if(Wake<0||Wake>=1440)Wake=420;
        if(Night<0||Night>=1440||!Valid(Wake,Night))Night=Wrap(Wake+990);
        if(Array.IndexOf(Weather46Time.IdleOptions,Idle)<0)Idle=20;
        if(Weather<0||Weather>8)Weather=0;
        if(Season< -1||Season>4)Season=0;
    }
    // Local time of day, not elapsed UTC. A shift can start at 19:00 and end at 11:30.
    public static bool Valid(int wake,int night){int span=Wrap(night-wake);return span>=360&&span<=1260;}
    public int SeasonAt(DateTime local){
        return Season<0?0:Season>0?Season:1+((local.Month+9)%12)/3;
    }
    public int Boundary(int part){
        int span=Wrap(Night-Wake);
        return Wrap(Wake+(span*Weather46Time.Offset[part]+989)/990);
    }
    public int Period(DateTime local){
        int since=Wrap(local.Hour*60+local.Minute-Wake),span=Wrap(Night-Wake);
        for(int i=6;i>0;i--)if(since*990>=span*Weather46Time.Offset[i])return i;
        return 0;
    }
}
sealed class Weather46Beat {
    public readonly string Label,Prop;
    public readonly int Gesture,Weight;
    public Weather46Beat(string label,string prop,int pose,int weight=3){
        Label=label;Prop=prop;Gesture=pose;Weight=weight;
    }
}
sealed partial class Weather46Time {
    public static readonly int[] Offset={0,120,300,420,600,720,990};
    public static readonly int[] IdleOptions={0,5,10,20,30,45,60};
    public static readonly string[] Periods={"早晨","上午","中午","午后","傍晚","晚上","深夜"};
    public static readonly string[] WeatherNames={"无天气","晴天","小雨","大雨","下雪","大风","多云","高温","寒冷"};
    public static readonly string[] SeasonNames={"关闭","随月份","春","夏","秋","冬"};
    public static readonly Weather46Beat[][] Daily={
        new[]{new Weather46Beat("揉揉眼睛","eyes",20,2),new Weather46Beat("晨起伸个懒腰","dawn",20,4),new Weather46Beat("洗脸的水花","wash",24),new Weather46Beat("吃早餐","toast",23)},
        new[]{new Weather46Beat("看两页书","leafmark",22),new Weather46Beat("记下一个想法","pencil",27,4),new Weather46Beat("认真工作","focus",28,4),new Weather46Beat("冲杯咖啡","coffee",24,2)},
        new[]{new Weather46Beat("打开午餐盒","bento",23,4),new Weather46Beat("捧一只苹果","apple",23),new Weather46Beat("晒一会儿太阳","dawn",20,2)},
        new[]{new Weather46Beat("趴着打盹","nap",25),new Weather46Beat("找来小靠枕","pillow",25),new Weather46Beat("吹泡泡","bubbles",24,2)},
        new[]{new Weather46Beat("沿着小路散步","walk",30),new Weather46Beat("停下来看看夕阳","sunset",32,4),new Weather46Beat("整理小书包","pack",30,2)},
        new[]{new Weather46Beat("点亮小台灯","lamp",22,4),new Weather46Beat("睡前读几页","moonbook",22),new Weather46Beat("喝一杯温牛奶","milk",24)},
        new[]{new Weather46Beat("悄悄打个哈欠","yawn",25),new Weather46Beat("取来软睡帽","nightcap",25),new Weather46Beat("钻进小被窝","blanket",25,4),new Weather46Beat("抱着小熊入睡","bear",25)}
    };
    public static readonly Weather46Beat[][] Sky={
        new Weather46Beat[0],
        new[]{new Weather46Beat("拿出太阳镜","shades",20),new Weather46Beat("晒太阳","dawn",20),new Weather46Beat("追逐光斑","sunspot",30)},
        new[]{new Weather46Beat("撑起透明小伞","umbrella",30,4),new Weather46Beat("踩一脚水洼","puddle",30),new Weather46Beat("接住小雨滴","drop",21)},
        new[]{new Weather46Beat("带上小雨衣","coat",30),new Weather46Beat("躲在伞下看雨","umbrella",32,4)},
        new[]{new Weather46Beat("接住小雪花","flake",21),new Weather46Beat("堆雪人","snowman",31),new Weather46Beat("搓搓爪子","warm",24)},
        new[]{new Weather46Beat("护住帽子","hat",20),new Weather46Beat("围巾随风飘","scarf",21),new Weather46Beat("迎风小跑","gust",30)},
        new[]{new Weather46Beat("看云变形","cloud",32),new Weather46Beat("追一朵棉花云","cloudlet",30)},
        new[]{new Weather46Beat("摇一摇小扇子","fan",21),new Weather46Beat("吃冰淇淋","ice",23),new Weather46Beat("抱着一杯冰饮","iced",24)},
        new[]{new Weather46Beat("裹起小毯子","blanket",25),new Weather46Beat("抱暖手袋","warm",24),new Weather46Beat("呼出一团白气","breath",24)}
    };
    public static readonly Weather46Beat[][] Seasons={
        new Weather46Beat[0],
        new[]{new Weather46Beat("樱花落在身边","petal",21),new Weather46Beat("跟着蝴蝶散步","butterfly",30),new Weather46Beat("照顾新芽","sprout",31)},
        new[]{new Weather46Beat("萤火虫点灯","firefly",32),new Weather46Beat("分一片西瓜","melon",23),new Weather46Beat("开小风扇","breeze",20)},
        new[]{new Weather46Beat("接一片银杏叶","ginkgo",21),new Weather46Beat("拾起枫叶","maple",30),new Weather46Beat("收好栗子","chestnut",23),new Weather46Beat("找到小松果","cone",30)},
        new[]{new Weather46Beat("接一片落雪","flake",21),new Weather46Beat("抖开小围巾","scarf",21),new Weather46Beat("留一盏暖灯","lamp",22)}
    };
    public static readonly Weather46Beat Nap=new Weather46Beat("在窗边打盹","nap",25);
    public static readonly Weather46Beat Return=new Weather46Beat("欢迎回来","welcome",21);
    readonly Random random;
    static readonly int[] None=new int[0];
    int[] liked=None,skipped=None;
    double factor=1;
    public void Preferences(int[] likes,int[] dislikes,double tempo){
        liked=likes??None;skipped=dislikes??None;factor=double.IsNaN(tempo)?1:Math.Max(.6,Math.Min(5,tempo));
    }
    int Weight(Weather46Beat a){
        if(Array.IndexOf(skipped,a.Gesture)>=0)return 0;
        return Array.IndexOf(liked,a.Gesture)>=0?a.Weight*2:a.Weight;
    }
    DateTime next,last;
    Weather46Beat previous;
    bool wasNight,nap,enabled;
    int lastRate;
    public bool Napping {get{return nap;}}
    public bool Quiet {get{return enabled&&(nap||wasNight);}}
    public Weather46Time(Random rng){random=rng;}
    public void Reset(){
        next=last=DateTime.MinValue;previous=null;wasNight=nap=enabled=false;lastRate=0;
    }
    void Schedule(DateTime now,int rate){
        int seconds=wasNight?random.Next(360,721):rate==1?random.Next(180,341):rate==3?random.Next(45,101):random.Next(85,166);
        next=now.AddSeconds(seconds*(wasNight?Math.Max(1,factor):factor));
    }
    Weather46Beat Pick(Weather46Beat[] set){
        if(set.Length==0)return null;
        int sum=0;
        foreach(var a in set)if(previous!=a)sum+=Weight(a);
        if(sum==0)return previous!=null&&Array.IndexOf(set,previous)>=0&&Weight(previous)>0?previous:null;
        int ticket=random.Next(sum);
        foreach(var a in set)if(previous!=a&&(ticket-=Weight(a))<0)return a;
        return set[0];
    }
    Weather46Beat Choose(Weather46Prefs p,DateTime now,int period){
        if(wasNight)return Pick(Daily[6]); // No daytime props, travel or fanfare during quiet hours.
        int season=p.SeasonAt(now);
        int routine=p.Routine?100:0,weather=p.Effective>0?68:0,leaf=season>0?30:0;
        if(routine+weather+leaf==0)return null;
        int ticket=random.Next(routine+weather+leaf);
        if(ticket<routine)return Pick(Daily[period]);
        if(ticket<routine+weather)return Pick(Sky[p.Effective]);
        return Pick(Seasons[season]);
    }
    // Invoked by the existing low-rate heartbeat. No catch-up loop after sleep, clock adjustment or DND.
    public Weather46Beat Step(Weather46Prefs p,DateTime local,double idleSeconds,int rate,bool allowed,bool busy){
        if(!p.Enabled||rate<=0||(!p.Routine&&p.Effective==0&&p.Season<0)){
            if(enabled)Reset();return null;
        }
        int period=p.Period(local);
        bool night=p.Routine&&period==6;
        bool asleep=p.Routine&&p.Idle>0&&idleSeconds>=p.Idle*60.0&&idleSeconds<4294967.3;
        bool entering=asleep&&!nap;
        bool back=nap&&!asleep&&idleSeconds>=0&&idleSeconds<30;
        bool reset=!enabled||night!=wasNight||rate!=lastRate||local<last||(local-last).TotalSeconds>90;
        wasNight=night;enabled=true;nap=asleep;last=local;lastRate=rate;
        if(reset||back||entering)Schedule(local,rate);
        if(!allowed){if(local>=next)Schedule(local,rate);return null;}
        if(busy)return null;
        if(entering)return previous=Weight(Nap)>0?Nap:null;
        if(asleep)return null;
        if(back){
            if(p.Welcome&&!night&&Weight(Return)>0&&random.Next(100)<38)return previous=Return;
            return null;
        }
        if(local<next)return null;
        Schedule(local,rate);
        return previous=Choose(p,local,period);
    }
}
}
