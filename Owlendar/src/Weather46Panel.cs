using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    Weather46Prefs weather46=new Weather46Prefs();
    readonly Weather46Time weatherClock46=new Weather46Time(new Random(Guid.NewGuid().GetHashCode()));
    bool weatherReadOnly46,weatherWarning46;
    int weatherPreview46,weatherVariant46,weatherPeriod46=-1;
    Bird weatherActor46;
    string WeatherFile46 {get{return Path.Combine(store.Root,"companion-weather.json");}}
    bool WeatherLifeQuiet {get{return weatherClock46.Quiet;}}
    void WeatherLifeLoad(){
        weatherReadOnly46=false;weatherClock46.Reset();
        try{
            weather46=File.Exists(WeatherFile46)?Store.Read<Weather46Prefs>(WeatherFile46):new Weather46Prefs();
            if(weather46==null)throw new InvalidDataException();
            weather46.Validate();
        }catch{
            weather46=new Weather46Prefs();weatherReadOnly46=true;
            loadProblems+="时间与天气 ";
        }
    }
    void WeatherLifeStop(){
        weatherClock46.Reset();
        if(weatherActor46!=null&&player==weatherActor46)StopGesture();
        weatherActor46=null;
        if(bird!=null)bird.Weather46Set(0,0,false,null);
    }
    void WeatherLifePulse(DateTime now,double idleSeconds){
        PollSky47();
        if(!weather46.Enabled||bird==null){
            if(weatherActor46!=null||weatherClock46.Quiet)WeatherLifeStop();return;
        }
        bool ambient=LifeVisualAllowed(true)&&!ResearchAnimating46&&!OnTrip&&!LifeVisiting;
        bool allow=!life.Reduced&&LifeVisualAllowed()&&(now-lastTap).TotalSeconds>=3;
        var profile=life.Profiles[opt.PetType];
        weatherClock46.Preferences(profile.Likes,profile.Dislikes,LifeTempoFactor(opt.PetType)*(life.LowPower?1.7:1));
        var beat=weatherClock46.Step(weather46,now,idleSeconds,opt.TrickRate,allow,player!=null||animating||ResearchAnimating46||bird.Trick!=0);
        if(weatherActor46!=null&&(player!=weatherActor46||bird!=weatherActor46))weatherActor46=null;
        if(!ambient){
            bird.Weather46Set(0,0,false,null);return;
        }
        if(weatherActor46!=null&&player==weatherActor46)return;
        // Keep the sleeping pose still if the user is away. The ordinary blink timer uses this flag.
        bool sleep=weatherClock46.Napping&&Array.IndexOf(profile.Dislikes,Weather46Time.Nap.Gesture)<0;
        bird.Weather46Set(weather46.Effective,weather46.SeasonAt(now),sleep,beat);
        if(beat==null)return;
        PreviewGesture(bird,beat.Gesture);
        if(player==bird)weatherActor46=bird;
    }
    void WeatherSave46(int preview=0){
        weather46.Validate();WeatherLifeStop();
        if(!testing){
            LifePresetCustom();
            if(lifeBackupReady&&!weatherReadOnly46)try{
                Store.Save(WeatherFile46,weather46);weatherWarning46=false;
            }catch{weatherWarning46=true;}
        }
        weatherPreview46=preview;weatherVariant46=0;weatherPeriod46=-1;
        WeatherLifePanel();SkyUpdate47();
    }
    static string Weather46PeriodName(Weather46Prefs prefs,int slot){
        return Weather46Time.Periods[slot]+"   "+Weather46Prefs.Clock(prefs.Boundary(slot));
    }
    void Weather46ClockRow(Panel g,string title,bool start){
        var line=new DockPanel();
        var tools=RowPanel();
        int current=start?weather46.Wake:weather46.Night;
        Action<int> change=delta=>{
            int next=Weather46Prefs.Wrap(current+delta);
            if(start)weather46.Wake=next;else weather46.Night=next;
            WeatherSave46();
        };
        Func<int,Border> button=delta=>{
            int next=Weather46Prefs.Wrap(current+delta);
            bool valid=start?Weather46Prefs.Valid(next,weather46.Night):Weather46Prefs.Valid(weather46.Wake,next);
            var b=Btn(delta<0?"minus":"plus","",()=>change(delta),delta<0?"提前半小时":"推迟半小时",1,30);
            b.IsEnabled=valid;b.Opacity=valid?1:.32;return b;
        };
        tools.Children.Add(button(-30));
        var clock=T(Weather46Prefs.Clock(current),p.Accent,15,true);clock.TextAlignment=TextAlignment.Center;clock.Width=76;
        tools.Children.Add(clock);tools.Children.Add(button(30));
        Dock(line,tools,D.Right);line.Children.Add(T(title,p.Ink));Stack(g,line,9);
    }
    void WeatherLifePanel(){
        skyRefresh47=null;searchOrder47++;
        if(panelState!=WeatherLifePanel){cityPick47=false;weatherPreview46=weatherVariant46=0;weatherPeriod46=-1;}
        var g=Open("时间与天气",WeatherLifePanel,false,440);
        var w=weather46;DateTime local=DateTime.Now;
        if(w.Enabled&&w.Online&&w.City!=null&&weatherPreview46==0)weatherPreview46=2;
        int period=w.Period(local),season=w.SeasonAt(local);
        var wrap=(DockPanel)scroller.Parent;
        var pinned=new DockPanel{Margin=M(16,9,16,5)};
        var preview=MakeBird(H<550?87:108);
        preview.Weather46Set(w.Enabled?w.Effective:0,w.Enabled?season:0,false,null);
        var stage=Box(preview,p.Tint(p.Accent,.08),12,5);stage.Width=H<550?103:124;Dock(pinned,stage,D.Left,12);
        var controls=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        var label=T(w.Enabled?NicknameFor(opt.PetType)+" · "+Weather46Time.Periods[period]:"已关闭 · 仍可手动预览",p.Ink,14,true);
        var caption=T(w.Enabled?(Weather46Time.WeatherNames[w.Effective]+"  /  "+(season>0?Weather46Time.SeasonNames[season+1]+"季":"无季节")):"预览不会更改穿搭",p.Sub,12);
        Stack(controls,label);Stack(controls,caption,4);
        Action<int,int> sample=(kind,index)=>{
            if(!LifeVisualAllowed(true)){caption.Text="伙伴已暂停，恢复后可预览";return;}
            if(kind!=weatherPreview46||index!=weatherPeriod46)weatherVariant46=0;
            weatherPreview46=kind;weatherPeriod46=index;
            int group=index<0?w.Period(DateTime.Now):index;
            var pool=kind==2&&w.Effective!=0?Weather46Time.Sky[w.Effective]:
                     kind==3&&season!=0?Weather46Time.Seasons[season]:Weather46Time.Daily[group];
            var beat=kind==4?Weather46Time.Nap:kind==5?Weather46Time.Return:pool[weatherVariant46%pool.Length];
            weatherVariant46=(weatherVariant46+1)%pool.Length;
            label.Text=NicknameFor(opt.PetType)+" · "+beat.Label;
            caption.Text=kind==2&&w.Effective>0?Weather46Time.WeatherNames[w.Effective]+"  /  仅作预览":
                kind==3&&season>0?Weather46Time.SeasonNames[season+1]+"季  /  仅作预览":
                kind==4||kind==5?"离开与回来  /  仅作预览":Weather46PeriodName(w,group)+"  /  仅作预览";
            preview.Weather46Set(w.Effective,season,false,beat);PreviewGesture(preview,beat.Gesture);
        };
        var commands=new DockPanel();
        commands.Children.Add(Btn("repeat","播放预览",()=>sample(weatherPreview46==0?1:weatherPreview46,weatherPeriod46),"轮流预览这一组的小动作",1,30,12));
        Stack(controls,commands,8);pinned.Children.Add(controls);
        wrap.Children.Remove(scroller);Dock(wrap,pinned,D.Top);wrap.Children.Add(scroller);
        if(weatherReadOnly46||weatherWarning46||!lifeBackupReady)
            Info(g,"当前更改只在本次使用中生效。请检查本地文件与备份，原配置未被重置。",0);
        Switch(g,"启用时间与天气",w.Enabled,v=>{w.Enabled=v;StopSky47();WeatherSave46();if(v)PollSky47();},4);
        if(!w.Enabled){Info(g,"关闭后不再显示天气和四季，也不会自动触发作息动作。日程提醒不受影响。");return;}
        Label(g,"天气来源",11);
        Stack(g,Choice(new[]{"手动选择","联网 · 随城市更新"},w.Online?1:0,v=>{
            StopSky47();w.Online=v==1;cityPick47=false;WeatherSave46();if(w.Online)PollSky47();
        }),5);
        var fallback=new StackPanel();
        if(w.Online){
            CityPanel47(g,preview,caption,fallback);
            Label(fallback,"未取得天气时显示",8);
        }
        Stack(fallback,Choice(Weather46Time.WeatherNames,w.Weather,v=>{w.Weather=v;WeatherSave46(v==0?0:2);},3),5);
        if(!w.Online)Info(fallback,"手动模式不联网。选「联网」并设置一次城市，以后自动更新。",5);
        Stack(g,fallback);
        Label(g,"四季风景",14);
        Stack(g,Choice(Weather46Time.SeasonNames,w.Season+1,v=>{w.Season=v-1;WeatherSave46(v==0?0:3);},3),5);
        Info(g,"随月份：3 月入春、6 月入夏、9 月入秋、12 月入冬。也可以留住喜欢的季节。",5);
        Switch(g,"跟随电脑本地时间作息",w.Routine,v=>{w.Routine=v;WeatherSave46();});
        if(w.Routine){
            int preset=w.Night==Weather46Prefs.Wrap(w.Wake+990)?Array.IndexOf(new[]{420,540,660,1140},w.Wake):-1;
            Stack(g,Choice(new[]{"早起","晚睡","夜猫","夜班"},preset,v=>{
                w.Wake=new[]{420,540,660,1140}[v];w.Night=Weather46Prefs.Wrap(w.Wake+990);WeatherSave46();
            }),8);
            Weather46ClockRow(g,"一天开始",true);Weather46ClockRow(g,"进入深夜",false);
            Info(g,"支持跨零点，清醒时段可调 6 至 21 小时。深夜只保留偶尔的轻柔动作，不弹窗催睡。",7);
            Label(g,"点按时段预览  ·  实际动作会随机出现",13);
            var daily=Matrix(2,4);
            for(int i=0;i<7;i++){
                int slot=i;
                var b=Btn("",Weather46PeriodName(w,i),()=>sample(1,slot),string.Join("、",Weather46Time.Daily[i].Select(x=>x.Label)),i==period?4:1,31,12);
                b.Margin=new Thickness(2);Put(daily,b,i%2,i/2);
            }
            var nap=Btn("","离开时打盹",()=>sample(4,-1),"预览",1,31,12);nap.Margin=new Thickness(2);Put(daily,nap,1,3);Stack(g,daily,5);
            Label(g,"电脑多久没有操作后打盹",14);
            Stack(g,Choice(Weather46Time.IdleOptions.Select(x=>x==0?"关闭":x+" 分钟").ToArray(),
                Array.IndexOf(Weather46Time.IdleOptions,w.Idle),v=>{w.Idle=Weather46Time.IdleOptions[v];WeatherSave46();},4),5);
            if(w.Idle>0){
                Switch(g,"回来时偶尔挥手欢迎",w.Welcome,v=>{w.Welcome=v;WeatherSave46(v?5:0);},10);
                Info(g,"只看系统报告的空闲时长，不记录输入内容，也不保存使用轨迹。",6);
            }
        }
        if(opt.TrickRate==0||life.Reduced)Info(g,"自动小动作已暂停，静态风景与手动预览仍可用。",12);
        if(weatherPreview46>0&&!(weatherPreview46==2&&w.Online))sample(weatherPreview46,weatherPeriod46);
    }
}
}
