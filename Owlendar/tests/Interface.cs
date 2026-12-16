// EchoChecks
#if CHECK
namespace OwlStudio {
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using System.Linq;
using Row=System.Collections.Generic.Dictionary<string,object>;
partial class Main {
    void EchoChecks(){
        Demo();opt=new Options{PetType=1,HamLook=new[]{8,16,0,20,0,0},MouseLook=new[]{17,0,17,46,0,0}};opt.Clamp();
        life=new LifePrefs();weather46=new Weather46Prefs{Enabled=true,Weather=2};Draw();
        today=anchor=new DateTime(2026,12,15);
        var start=today.AddDays(-7);var r=Book.New("读《小王子》",colors[1]);
        r["done"]=true;r["progress_note"]="读到第 55 页";book.Add(start,r);
        var path=Book.Signature(r);
        Must(Next48("读书","55页").Contains("56")&&Next48("读书 · 从第 56 页继续","读到第70页")=="读书 · 从第 71 页继续","numeric note and later chapter");
        book.Add(start.AddMonths(-1),Book.New("从书店取回《小王子》",colors[0]));
        for(int i=0;i<128;i++)book.Add(today.AddDays(-i*7),Book.New("回家",colors[0]));
        journal[Book.Key(today.AddDays(-9))]=new Daily{Work="读《小王子》的开头，写了一页笔记"};
        Must(Records48("回家",1).Count==128&&Records48("回家 2025",0).Count>20,"search historical dates");
        Must(Records48("小王子",3).Count==1&&Records48("55 页",1).Count==1,"journal progress");
        var rep=Book.New("周边散步",colors[2]);rep["repeat"]=new Row{{"type","daily"},{"from",Book.Key(start)}};
        rep["progress_"+Book.Key(start)]="公园 3 圈";Book.ToggleDay(rep,"studio_skip",start.AddDays(1));book.Add(start,rep);
        Must(Records48("周边散步",1).Count==7&&Records48("公园",1).Count==1,"repeat skip");
        book.Drop(book.All().First(x=>x.Series&&x.R==rep));
        foreach(var x in book.All().Where(x=>x.Title=="回家"&&x.Day.Year==2026).ToList())book.Drop(x);
        var src=Records48("小王子",1).First();
        Must(Records48("第55页",1).Count==1,"whitespace tolerant");
        Find("小王子");Render("records48",1140,815);
        Edit(today,null,null,src);Render("continue48",1140,840);
        var title=(TextBox)((Border)((StackPanel)scroller.Content).Children[1]).Child;
        Must(title.Text.Contains("56")&&title.Text.Contains("小王子"),"pre-filled");
        saveAction();
        Must(path==Book.Signature(r)&&book.On(today).Any(x=>!x.Done&&x.Title.Contains("56")&&x.Time==""&&Book.Str(x.R,"tag_color")==colors[1]),"fresh one off");
        Console.WriteLine("PASS 128 past events, book progress and next page, journal, skip, unchanged original");
        Edit(today.AddDays(2),null);
        var windowSource=System.Windows.Interop.HwndSource.FromHwnd(new System.Windows.Interop.WindowInteropHelper(this).EnsureHandle());
        ActivateAuraChoice("查以前的记录",windowSource);
        Must(TextIn(pane).Contains("点一条带入标题"),"inline history picker");
        LifeSurprisePanel();Render("tools48",1140,815);Must(!TextIn(pane).Contains("只分享数字"),"removed");
        Hub();Render("home48",1140,852);
        LifeActionPanel();Render("touch48",1140,820);Must(TextIn(pane).Contains("Shift")&&TextIn(pane).Contains("五连点"),"touch help");
        closetTab=2;Wardrobe();Render("wardrobe48",1140,820);
        visitChoice47=3;life.Reduced=true;LifeVisitsPanel();Render("show48",1140,821);
        var source=System.Windows.Interop.HwndSource.FromHwnd(new System.Windows.Interop.WindowInteropHelper(this).EnsureHandle());
        ActivateAuraChoice("迷你组会",source);Must(showClock48!=null&&showClock48.IsEnabled,"manual motion despite static auto");
        frame48(.32);var a=Pixels(canvas48,390,154,1);frame48(.57);Must(!a.SequenceEqual(Pixels(canvas48,390,154,1)),"real preview moves");
        Render("show48",1140,821);
        if(!Environment.GetCommandLineArgs().Contains("-still"))EchoGif();
        Dismiss();Must(showClock48==null,"no hidden timer");
        Console.WriteLine("PASS theatre manual animation, stop and click guide");
        opt.Zoom48=112;opt.RowGap48=1;opt.TileGap48=2;opt.Line48=1;Spacing48();spacing48();Render("reading48",1140,820);
        foreach(int z in new[]{84,126}){
            opt.Zoom48=z;opt.RowGap48=z==84?-4:6;opt.TileGap48=z==84?-3:6;opt.Line48=z==84?-3:6;
            var read=Store.Json().Deserialize<Options>(Store.Json().Serialize(opt));Must(read.Zoom48==z,"read zoom");
            Width=740;Height=464;Draw();
            foreach(Action panel in new Action[]{Hub,Wardrobe,LifeVisitsPanel,LifeActionPanel,Spacing48,LifeSurprisePanel,WeatherLifePanel}){
                panel();spacing48();Pixels(root,740,464,1.5);Must(scroller.ViewportHeight>40&&pane.ActualWidth*z/100<740,"small screen "+panel.Method.Name);
                if(panel==Wardrobe&&z==126)File.WriteAllBytes("tiny.png",Pixels(root,740,464,1));
            }
        }
        Console.WriteLine("PASS UI scale, 7 panels at extremes 740 x 464, HiDPI");
    }
    void EchoGif(){
        var gallery=new Canvas{Width=390,Height=154,Background=Brush("#212940")};
        var bitmap=new VisualBrush(canvas48){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(0,0,390,154),Stretch=Stretch.Fill};
        gallery.Children.Add(new Border{Width=390,Height=154,Background=bitmap});
        using(var output=new BinaryWriter(File.Create("meeting48.gif"))){
            output.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));output.Write((ushort)390);output.Write((ushort)154);
            output.Write(new byte[]{112,0,0,33,255,11});output.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));output.Write(new byte[]{3,1,0,0,0});
            for(int f=0;f<120;f++){
                frame48(((f+44)%120)/120.0);canvas48.UpdateLayout();
                gallery.Measure(new Size(390,154));gallery.Arrange(new Rect(0,0,390,154));gallery.UpdateLayout();
                var bmp=new RenderTargetBitmap(390,154,96,96,PixelFormats.Pbgra32);bmp.Render(gallery);GifFrame(output,bmp);
            }
            output.Write((byte)59);
        }
        using(var input=File.OpenRead("meeting48.gif")){
            var frames=new GifBitmapDecoder(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad).Frames;
            Must(frames.Count==120,"gif length");
            var left=new byte[390*154*4];var right=new byte[left.Length];
            frames[0].CopyPixels(left,390*4,0);frames[37].CopyPixels(right,390*4,0);
            Must(!left.SequenceEqual(right),"animation changed");
            var png=new PngBitmapEncoder();png.Frames.Add(frames[0]);using(var file=File.Create("meeting48.png"))png.Save(file);
        }
    }
}
}
#endif


// MeadowChecks
#if CHECK
namespace OwlStudio {
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Main {
    void MeadowChecks(){
        Dismiss();Demo();opt=new Options{PetType=1,HamSkin=0,MouseSkin=0,HamLook=new[]{8,16,0,20,0,0},MouseLook=new[]{17,0,17,46,0,0}};
        opt.Clamp();life=new LifePrefs();weather46=new Weather46Prefs();Draw();
        var city=SkyService47.Places("{\"results\":[{\"name\":\"示例城\",\"admin1\":\"示例省\",\"latitude\":30.12,\"longitude\":110.61}]}").Single();
        var date=DateTime.UtcNow;
        var reading=SkyService47.Parse(city,"{\"current\":{\"temperature_2m\":17.5,\"weather_code\":61,\"wind_speed_10m\":3}}",date);
        Must(reading.Sky==2&&reading.Fresh(date.AddMinutes(359))&&!reading.Fresh(date.AddHours(6))&&!reading.Fresh(date.AddDays(-1)),"cache");
        Must(SkyService47.Kind(75,1,3)==4&&SkyService47.Kind(95,31,12)==3&&SkyService47.Kind(0,37,0)==7&&SkyService47.Kind(0,-2,1)==8&&SkyService47.Kind(3,20,12)==5,"weather groups");
        bool rejected=false;try{SkyService47.Parse(city,"{\"current\":{\"temperature_2m\":null}}",date);}catch{rejected=true;}Must(rejected,"reject null");
        weather46.Weather=6;weather46.Online=true;weather46.City=reading;
        var copy=Store.Json().Deserialize<Weather46Prefs>(Store.Json().Serialize(weather46));
        Must(copy.Effective==2&&copy.Weather==6,"keep manual separate");
        copy.Online=false;Must(copy.Effective==6,"offline");
        copy.Online=true;copy.City.Updated=date.AddHours(-7).Ticks;Must(copy.Effective==6,"offline fallback");
        Must(Store.Json().Deserialize<Weather46Prefs>("{\"Weather\":3}").Effective==3,"upgrade");
        Console.WriteLine("PASS city search parser, mapping, manual, cache, invalid responses, upgrade");
        Hub();Render("settings47",1120,820);Dismiss();
        LifeCenter();Render("companions47",1120,862);Dismiss();
        WeatherLifePanel();Render("weather47",1120,856);Dismiss();
        visitChoice47=0;LifeVisitsPanel();Render("visits47",1120,818);Dismiss();
        closetTab=2;Wardrobe();Render("wardrobe47",1120,815);
        var wrap=(DockPanel)scroller.Parent;
        scroller.ScrollToEnd();Pixels(root,740,464,1.5);
        Must(TextIn(wrap.Children[0]).Contains("返回伙伴生活")&&TextIn(wrap.Children[0]).Contains("返回设置")&&!TextIn(scroller).Contains("返回伙伴生活"),"both exits pinned");
        var source=System.Windows.Interop.HwndSource.FromHwnd(new System.Windows.Interop.WindowInteropHelper(this).EnsureHandle());
        ActivateAuraChoice("经典",source);Must(TextIn(pane).Contains("揉揉脸")&&!TextIn(pane).Contains("做汇报"),"category selection");
        ActivateAuraChoice("返回伙伴生活",source);Must(panelState==LifeCenter,"companion back");
        ActivateAuraChoice("返回设置",source);Must(panelState==Hub,"settings back");
        Pixels(root,1120,820,1);
        var find=(TextBox)((Border)((Grid)((DockPanel)((DockPanel)scroller.Parent).Children[2]).Children[1]).Children[0]).Child;
        find.Text="自启";ActivateAuraChoice("快捷键与窗口",source);Must(panelState==DesktopOptions,"startup search");
        Hub();Pixels(root,1120,820,1);
        find=(TextBox)((Border)((Grid)((DockPanel)((DockPanel)scroller.Parent).Children[2]).Children[1]).Children[0]).Child;
        find.Text="天气";ActivateAuraChoice("时间与天气",source);Must(panelState==WeatherLifePanel,"weather search");
        ActivateAuraChoice("手动选择",source);Must(!weather46.Online&&weather46.Effective==6,"switch offline");
        ActivateAuraChoice("联网 · 随城市更新",source);Must(weather46.Online&&weather46.Effective==2,"switch connected");
        ActivateAuraChoice("清除城市",source);Must(!weather46.Online&&weather46.City==null,"clear selection");
        Dismiss();
        foreach(var w in LifeWays47()){w.Go();Pixels(root,740,464,1.25);Must(TextIn(pane).Contains("返回伙伴生活"),w.Title);Dismiss();}
        Console.WriteLine("PASS all companion entry points and sticky return buttons");
        if(!Environment.GetCommandLineArgs().Contains("-no-art"))Gallery47();
    }
    void Gallery47(){
        const int w=676,h=204;
        var stage=new Canvas{Width=w,Height=h,Background=Brush("#151C30")};
        Action<FrameworkElement,double,double> put=(el,x,y)=>{stage.Children.Add(el);Canvas.SetLeft(el,x);Canvas.SetTop(el,y);};
        var pets=new[]{MakeBirdFor(1,152),MakeBirdFor(1,152)};
        for(int i=0;i<3;i++){
            int x=8+166*i;double width=i==2?328:160;
            var block=Box(null,i==2?"#28304A":"#262D44",14);block.Width=width;block.Height=h-16;put(block,x,8);
            if(i<2)put(pets[i],x+4,13);
            var label=T(new[]{"伸个懒腰","揉揉脸","分你一颗瓜子"}[i],i==2?"#BDC9FF":"#FFD4AF",14,true);
            label.TextAlignment=TextAlignment.Center;label.Width=width;put(label,x,166);
        }
        const int cell=328,side=138;
        var duo=new Canvas{Width=cell,Height=154,ClipToBounds=true};put(duo,340,11);
        var script=Visit46Director.Pick(1,2,0);
        var both=script.Pets.Select(x=>MakeBirdFor(x,side)).ToArray();
        foreach(var pet in both)duo.Children.Add(pet);
        var ink=new LifeVisitCanvas{Script=script,Colors=both.Select(x=>x.Palette).ToArray(),Width=cell,Height=154};
        duo.Children.Add(ink);
        Action<double> update=u=>{
            pets[0].Perform(20,u);pets[1].Perform(15,u);
            ink.Beat=Visit46Director.Compose(script,cell,154,side,u);
            for(int i=0;i<both.Length;i++){
                var a=ink.Beat.Actors[i];Canvas.SetLeft(both[i],a.X-side*.5);Canvas.SetTop(both[i],a.Y);
                both[i].Opacity=a.Opacity;both[i].VisitPose462(a,5*u);
            }
            ink.InvalidateVisual();
        };
        update(.475);File.WriteAllBytes("paws47.png",Pixels(stage,w,h,1.5));
        if(Environment.GetCommandLineArgs().Contains("-still"))return;
        using(var output=new BinaryWriter(File.Create("paws47.gif"))){
            output.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));output.Write((ushort)w);output.Write((ushort)h);
            output.Write(new byte[]{112,0,0,33,255,11});output.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));output.Write(new byte[]{3,1,0,0,0});
            for(int f=0;f<100;f++){
                update((f+47)%100/100.0);
                stage.Measure(new Size(w,h));stage.Arrange(new Rect(0,0,w,h));stage.UpdateLayout();
                var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bmp.Render(stage);GifFrame(output,bmp);
            }
            output.Write((byte)59);
        }
        using(var input=File.OpenRead("paws47.gif")){
            Must(new GifBitmapDecoder(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad).Frames.Count==100,"preview frames");
        }
        Console.WriteLine("PASS 100-frame WPF preview");
    }
}
}
#endif
