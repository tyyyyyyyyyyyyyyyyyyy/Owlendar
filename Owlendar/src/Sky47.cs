using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using D=System.Windows.Controls.Dock;

namespace OwlStudio {
public sealed class SkyCity47 {
    public string Name="",Region="";
    public double Lat,Lon;
    public long Updated;
    public int Sky;
    public double Temp;
    public bool Valid(){return !string.IsNullOrWhiteSpace(Name)&&Name.Length<=80&&Math.Abs(Lat)<=90&&Math.Abs(Lon)<=180;}
    public double Age(DateTime utc){return (utc.Ticks-Updated)/(double)TimeSpan.TicksPerMinute;}
    public bool Fresh(DateTime utc){return Sky>0&&Sky<=8&&Updated>0&&Age(utc)>=0&&Age(utc)<360&&Math.Abs(Temp)<100;}
    public string Summary(DateTime utc){
        return Name+(Fresh(utc)?"  "+Weather46Time.WeatherNames[Sky]+"  "+Temp.ToString("0.#",CultureInfo.InvariantCulture)+"°":"  暂无实况");
    }
}
static class SkyService47 {
    static readonly CultureInfo Invariant=CultureInfo.InvariantCulture;
    static string Fetch(string url){
        var req=(HttpWebRequest)WebRequest.Create(url);
        req.Method="GET";req.AllowAutoRedirect=false;req.UserAgent="Owlendar/4.9";
        req.Timeout=9500;req.ReadWriteTimeout=9000;req.Headers[HttpRequestHeader.AcceptEncoding]="identity";
        using(var res=(HttpWebResponse)req.GetResponse()){
            if(res.StatusCode!=HttpStatusCode.OK)throw new InvalidDataException();
            using(var reader=new StreamReader(res.GetResponseStream(),Encoding.UTF8)){
                var buf=new char[65536];int size=reader.ReadBlock(buf,0,buf.Length);
                if(size==buf.Length)throw new InvalidDataException();
                return new string(buf,0,size);
            }
        }
    }
    static double Number(Dictionary<string,object> row,string key){
        object raw;
        if(row==null||!row.TryGetValue(key,out raw)||raw==null||raw is bool)throw new InvalidDataException();
        var n=Convert.ToDouble(raw,Invariant);
        if(double.IsInfinity(n)||double.IsNaN(n))throw new InvalidDataException();
        return n;
    }
    static string Text(Dictionary<string,object> row,string key){
        object val;return row.TryGetValue(key,out val)?(val as string??"").Trim():"";
    }
    public static SkyCity47[] Places(string json){
        var obj=Store.Json().Deserialize<Dictionary<string,object>>(json);
        var found=new List<SkyCity47>();
        if(!obj.ContainsKey("results"))return found.ToArray();
        foreach(var row in ((System.Collections.IEnumerable)obj["results"]).Cast<Dictionary<string,object>>()){
            string name=Text(row,"name");
            string area=string.Join(" · ",new[]{"admin2","admin1","country"}.Select(x=>Text(row,x)).Where(x=>x!=""&&x!=name).Distinct());
            var c=new SkyCity47{Name=name,Region=area,Lat=Math.Round(Number(row,"latitude"),2),Lon=Math.Round(Number(row,"longitude"),2)};
            if(c.Valid())found.Add(c);
        }
        return found.Take(6).ToArray();
    }
    public static SkyCity47[] Search(string name){
        if(name.Length>2&&name.EndsWith("市"))name=name.Substring(0,name.Length-1);
        return Places(Fetch("https://geocoding-api.open-meteo.com/v1/search?name="+Uri.EscapeDataString(name)+"&count=6&language=zh&format=json"));
    }
    public static int Kind(int code,double temp,double wind){
        if(code>=71&&code<=77||code==85||code==86||code==56||code==57||code==66||code==67)return 4;
        if(code>=95||code==65||code==82)return 3;
        if(code>=51&&code<=69||code==80||code==81)return 2;
        if(wind>=10.8)return 5;
        if(temp>=35)return 7;
        if(temp<=0)return 8;
        return code<=1?1:6;
    }
    public static SkyCity47 Parse(SkyCity47 city,string json,DateTime utc){
        var root=Store.Json().Deserialize<Dictionary<string,object>>(json);
        var row=root["current"] as Dictionary<string,object>;
        double temp=Number(row,"temperature_2m"),code=Number(row,"weather_code"),wind=Number(row,"wind_speed_10m");
        if(code<0||code>99||code!=Math.Floor(code)||Math.Abs(temp)>=100||wind<0||wind>200)throw new InvalidDataException();
        return new SkyCity47{Name=city.Name,Region=city.Region,Lat=city.Lat,Lon=city.Lon,Sky=Kind((int)code,temp,wind),Temp=temp,Updated=utc.Ticks};
    }
    public static SkyCity47 Current(SkyCity47 city){
        string url="https://api.open-meteo.com/v1/forecast?latitude="+city.Lat.ToString("F2",Invariant)+"&longitude="+city.Lon.ToString("F2",Invariant)+"&current=temperature_2m,weather_code,wind_speed_10m&wind_speed_unit=ms";
        return Parse(city,Fetch(url),DateTime.UtcNow);
    }
}
partial class Main {
    sealed class Badge48:FrameworkElement{
        public int Sky;
        protected override void OnRender(System.Windows.Media.DrawingContext dc){
            dc.PushTransform(new System.Windows.Media.TranslateTransform(14,11));
            Weather46Ink.Sky(dc,Sky,0);dc.Pop();
        }
    }
    Badge48 badge48;
    TextBlock skyMark47;
    Action skyRefresh47;
    bool skyBusy47,skyFailed47;
    DateTime retry47;
    int skyOrder47;
    void StopSky47(){
        ++skyOrder47;skyBusy47=skyFailed47=false;retry47=DateTime.MinValue;
    }
    string SkyLine47(){
        var w=weather46;
        if(!w.Enabled)return "已关闭";
        if(!w.Online||w.City==null)return "手动 · "+Weather46Time.WeatherNames[w.Weather];
        return w.City.Summary(DateTime.UtcNow)+(skyFailed47&&w.City.Fresh(DateTime.UtcNow)?" · 缓存":"");
    }
    void SkyUpdate47(){
        if(skyMark47!=null){
            bool show=weather46.Enabled&&(weather46.Effective>0||weather46.Online&&weather46.City!=null)&&!life.Presentation;
            skyMark47.Text=show?SkyLine47():"";
            skyMark47.Visibility=show?Visibility.Visible:Visibility.Collapsed;
            badge48.Sky=weather46.Effective;badge48.InvalidateVisual();
            badge48.Visibility=show&&badge48.Sky>0?Visibility.Visible:Visibility.Collapsed;
            if(show)Tip(skyMark47,SkyLine47()+(weather46.Online?"  ·  Open-Meteo":"")+"   点击管理天气");
        }
        if(panelState==WeatherLifePanel&&skyRefresh47!=null)skyRefresh47();
    }
    void HeaderSky47(Grid g,double left,double h){
        badge48=new Badge48{Width=29,Height=30,VerticalAlignment=VerticalAlignment.Top,HorizontalAlignment=HorizontalAlignment.Left,Margin=M(left+78,h<100?6:13)};
        g.Children.Add(badge48);Click(badge48,WeatherLifePanel);
        skyMark47=T("",p.Accent,13,true);
        skyMark47.HorizontalAlignment=HorizontalAlignment.Left;skyMark47.VerticalAlignment=VerticalAlignment.Top;
        skyMark47.MaxWidth=Math.Min(202,Math.Max(127,W*.5-left-145));
        skyMark47.Margin=M(left+112,h<100?11:18);
        Click(skyMark47,WeatherLifePanel);g.Children.Add(skyMark47);SkyUpdate47();
    }
    async void PollSky47(bool force=false){
        var w=weather46;var city=w.City;
        if(testing||!w.Enabled||!w.Online||city==null||skyBusy47)return;
        var now=DateTime.UtcNow;
        if(!city.Fresh(now)&&skyFailed47&&skyMark47!=null&&skyMark47.Text.Contains("缓存"))SkyUpdate47();
        if(!force&&(city.Fresh(now)&&city.Age(now)<30&&!skyFailed47||retry47>now&&retry47<=now.AddMinutes(10)))return;
        int ticket=++skyOrder47;skyBusy47=true;SkyUpdate47();
        SkyCity47 result=null;
        try{result=await Task.Run(()=>SkyService47.Current(city));}catch(Exception){}
        if(ticket!=skyOrder47||!w.Enabled||!w.Online||w.City!=city)return;
        skyBusy47=false;skyFailed47=result==null;
        retry47=skyFailed47?DateTime.UtcNow.AddMinutes(10):DateTime.MinValue;
        if(!skyFailed47){
            w.City=result;
            if(lifeBackupReady&&!weatherReadOnly46)try{Store.Save(WeatherFile46,w);weatherWarning46=false;}catch{weatherWarning46=true;}
        }
        SkyUpdate47();
        if(bird!=null&&LifeVisualAllowed(true)&&!OnTrip&&player==null&&!LifeVisiting&&!ResearchAnimating46)
            bird.Weather46Set(w.Effective,w.SeasonAt(DateTime.Now),weatherClock46.Napping,null);
    }
    void CityPanel47(StackPanel g,Bird avatar,TextBlock caption,StackPanel fallback){
        var w=weather46;
        var status=T("",p.Sub,12);status.TextWrapping=TextWrapping.Wrap;status.LineHeight=19;
        var link=new StackPanel();var header=new DockPanel();
        var name=T("",p.Ink,15,true);
        var fresh=Btn("reset","刷新",()=>PollSky47(true),"更新天气",4,28,12);
        Dock(header,fresh,D.Right,6);header.Children.Add(name);Stack(link,header);Stack(link,status,3);
        var change=Btn("","更换城市",()=>{cityPick47=true;WeatherLifePanel();},"",1,30,12);
        var search=new StackPanel();
        var bar=new DockPanel();
        var input=new TextBox{MaxLength=48};var results=new StackPanel();
        input.TextChanged+=delegate{searchOrder47++;results.Children.Clear();};
        var query=Btn("search","查找",()=>FindCity47(input,results),"搜城市名或拼音",2,34,12);
        input.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;FindCity47(input,results);}};
        Dock(bar,query,D.Right,6);bar.Children.Add(Field(input));Stack(search,bar,8);Stack(search,results);
        Info(search,"输入城市名或拼音，点选匹配的城市即可。仅向 Open-Meteo 发送查询词和所选城市的中心坐标，不读取设备位置。",5);
        bool connected=w.Online&&w.City!=null;
        Stack(link,search);
        var actions=new DockPanel();
        if(connected){
            Dock(actions,Btn("","清除城市",()=>{
                StopSky47();w.Online=false;w.City=null;cityPick47=false;WeatherSave46();
            },"清除当前选择并切回手动模式",0,30,12),D.Right,4);
            if(cityPick47)actions.Children.Add(Btn("","取消更换",()=>{cityPick47=false;WeatherLifePanel();},"",1,30,12));
            else actions.Children.Add(change);
            Stack(link,actions,6);
        }
        change.Visibility=connected&&!cityPick47?Visibility.Visible:Visibility.Collapsed;
        search.Visibility=change.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;
        fresh.Visibility=connected?Visibility.Visible:Visibility.Collapsed;
        skyRefresh47=()=>{
            name.Text=connected?SkyLine47():"选择城市后自动更新";
            var c=w.City;var now=DateTime.UtcNow;
            fallback.Visibility=connected&&c.Fresh(now)?Visibility.Collapsed:Visibility.Visible;
            string stamp=connected&&c.Fresh(now)?new DateTime(c.Updated,DateTimeKind.Utc).ToLocalTime().ToString("MM/dd HH:mm")+" 更新 · ":"";
            status.Text=!connected?"只需设置一次。天气会改变伙伴身边的风景和动作。":stamp+(skyBusy47?"正在更新…":skyFailed47?"连接失败，10 分钟后重试"+(c.Fresh(now)?"":"，暂用手动天气"):"每 30 分钟更新 · Open-Meteo");
            fresh.IsEnabled=!skyBusy47;fresh.Opacity=skyBusy47?.5:1;
            if(connected&&player!=avatar){
                caption.Text=Weather46Time.WeatherNames[w.Effective]+"  /  "+(w.SeasonAt(DateTime.Now)>0?Weather46Time.SeasonNames[w.SeasonAt(DateTime.Now)+1]+"季":"无季节");
                avatar.Weather46Set(w.Effective,w.SeasonAt(DateTime.Now),false,null);
            }
        };
        skyRefresh47();Stack(g,Box(link,p.Tint(p.Accent,.07),11,12),7);
    }
    bool cityPick47;
    int searchOrder47;
    async void FindCity47(TextBox input,StackPanel results){
        string word=input.Text.Trim();int ticket=++searchOrder47;
        results.Children.Clear();
        if(word.Length<2){Info(results,"请至少输入两个字，或用拼音。",5);return;}
        Info(results,"正在查找…",5);
        var matches=new SkyCity47[0];
        try{matches=await Task.Run(()=>SkyService47.Search(word));}catch{matches=null;}
        if(ticket!=searchOrder47||!input.IsLoaded)return;
        results.Children.Clear();
        if(matches==null||matches.Length==0){
            Info(results,matches==null?"暂时无法连接，请稍后再试或使用手动天气。":"没找到城市，试试拼音或附近的大城市。",6);return;
        }
        foreach(var item in matches){
            var city=item;
            var label=city.Name+"  "+city.Region;
            var b=Btn("",label.Length>20?label.Substring(0,20)+"…":label,()=>{
                StopSky47();weather46.City=city;weather46.Online=true;cityPick47=false;
                WeatherSave46();PollSky47(true);
            },label,4,32,12);
            Stack(results,b,5);
        }
    }
}
}
