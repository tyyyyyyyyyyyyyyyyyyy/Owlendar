using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using V=OwlStudio.SkyScene;

namespace OwlStudio {
public static class Visit46Art {
    public static void Draw(DrawingContext d,int prop,double x,double y,double t,bool pinned=false){
        double f=Math.Max(0,Math.Min(1,t)),fade=Math.Min(1,Math.Min(f*6,(1-f)*6));
        if(fade<=0)return;
        const string warm="#F6BD74",blue="#8CB7DB",rose="#F2A6B9",mint="#9ACCB5",paper="#FFF1CE";
        double phase=f*Math.PI*2;
        d.PushOpacity(.86*fade);d.PushTransform(new TranslateTransform(x,y+(pinned?0:Math.Sin(phase*2)*1.7)));
        switch(prop){
        case 1:
            d.PushTransform(new RotateTransform(14*Math.Cos(phase*2)));
            V.Shape(d,"#4F3146","M0 -11 C-7 -4 -7 2 0 3 C7 2 7 -4 0 -11Z");
            V.Shape(d,"#F8CC84","M0 -10 Q-4 -3 -2 1 Q-3 -4 0 -10Z M1 -8 Q6 -2 2 1 Q4 -3 1 -8Z");
            V.Oval(d,"#FFF2CA",-1.8,-4,1.05,1.4);d.Pop();break;
        case 2:
            V.Shape(d,warm,"M-10 0 L7 -8 12 4 8 8 -11 5Z");V.Shape(d,paper,"M-10 0 L7 -8 12 4Z");
            V.Oval(d,"#C27B44",6,1,1.7,1.2);V.Oval(d,"#C27B44",-4,2,2.2,1.6);break;
        case 3:
            V.Shape(d,mint,"M0 7 C-8 -1 -10 -10 0 -6 C7 -14 14 -6 8 -1Z");V.Line(d,"#5C8D77",1,5,3,-7,1.1);break;
        case 4:
            V.Shape(d,blue,"M-12 -5 Q-5 -8 0 -3 Q7 -8 13 -5 V5 Q5 4 0 8 Q-7 5 -12 6Z");
            V.Shape(d,paper,"M-11 -6 Q-5 -9 0 -4 Q6 -9 12 -6 V4 Q6 3 0 7 Q-6 4 -11 5Z");
            V.Line(d,"#9D7866",0,-5,0,6,1.1);for(int i=0;i<3;i++){V.Line(d,"#CBAA84",-8,-4+i*2,-2,-3+i*2,.4);V.Line(d,"#CBAA84",3,-3+i*2,8,-4+i*2,.4);}break;
        case 5:
            for(int i=0;i<3;i++)V.Oval(d,paper,-7+i*7,-2+Math.Sin(phase*3+i)*2,1.8,1.8);break;
        case 6:
            for(int i=0;i<3;i++){double a=(f*3+i*.31)%1;V.Oval(d,paper,-11+a*24,4-Math.Abs(Math.Sin(a*8))*3,1.4,1.2);}break;
        case 7:
            V.Shape(d,blue,"M-10 2 Q-12 -5 -5 -6 Q2 -12 7 -6 Q13 -5 10 2Q5 8 -10 2Z");V.Shape(d,paper,"M-5 0 Q-1 -4 6 -3 Q4 3 -5 2Z");break;
        case 8:
            if(pinned){
                V.Shape(d,"#B66575","M0 -3 C-7 -7 -11 -1 -8 5 Q-5 11 0 8 Q7 11 9 4 C11 -3 5 -8 0 -3Z");
                V.Shape(d,rose,"M0 -2 C-7 -6 -10 -1 -7 4 Q-4 9 0 7 Q6 9 8 3 C10 -2 5 -6 0 -2Z");
                V.Shape(d,mint,"M0 -3 Q2 -10 8 -9 Q7 -4 0 -3Z");V.Oval(d,paper,-3,0,1.75,1.28);
            }else{
                V.Oval(d,rose,-6,1,5,5);V.Oval(d,warm,6,1,5,5);V.Shape(d,mint,"M-5 -4 Q1 -12 1 -4Z M5 -4 Q9 -11 12 -4Z");
            }
            break;
        case 9:case 11:
            for(int i=0;i<(prop==11?7:4);i++){
                double a=i*Math.PI*2/(prop==11?7:4)+.4,r=(prop==11?15:9)*(1+.23*Math.Sin(phase));
                d.PushTransform(new TranslateTransform(Math.Cos(a)*r,Math.Sin(a)*r));
                V.Shape(d,i%2==0?paper:rose,"M0 -4 L1 -1 4 0 1 1 0 4 -1 1 -4 0 -1 -1Z");d.Pop();
            }break;
        case 10:
            V.Shape(d,"#355A59","M-15 -11 H15 V5 H-15Z");V.Line(d,mint,-15,5,15,5,1.7);V.Line(d,paper,-10,2,-4,-2,1);
            V.Line(d,paper,-4,-2,2,0,1);V.Line(d,paper,2,0,9,-7,1);V.Line(d,"#987358",-9,5,-12,10,1.5);V.Line(d,"#987358",9,5,12,10,1.5);break;
        case 12:
            V.Oval(d,warm,0,0,9,9);V.Shape(d,"#814D54","M-5 0 -1 4 6 -4 5 -5 -1 1 -4 -2Z");break;
        case 13:
            V.Shape(d,blue,"M-13 -6 H-3 L-1 -9 H6 L8 -6 H13 V6 H-13Z");V.Oval(d,"#384462",0,0,5,5);V.Oval(d,paper,0,0,2.4,2.4);
            V.Oval(d,"#76BDD0",-8,-3,1.4,1.2);break;
        }
        d.Pop();d.Pop();
    }
}
partial class Main {
    sealed class LifeVisitCanvas : FrameworkElement {
        public Visit46Script Script;
        public Visit462Beat Beat;
        public Paint[] Colors;
        protected override void OnRender(DrawingContext dc){Visit462Ink.Draw(dc,Script,Beat,Colors);}
    }
    Grid lifeHeader;
    StackPanel visitMonth47,visitButtons47;
    Canvas lifeVisitCanvas;
    readonly Stopwatch lifeVisitWatch=new Stopwatch();
    DispatcherTimer lifeVisitTimer;
    Bird[] lifeVisitors;
    LifeVisitCanvas lifeVisitProp;
    Visit46Script lifeVisitScript;
    TextBlock lifeVisitTitle;
    DateTime lifeNextVisit=DateTime.MinValue;
    Visit46Script lifeLastVisit;
    bool lifeVisitStaticDrawn462;
    double lifeVisitDuration462;
    bool LifeVisiting {get{return lifeVisitCanvas!=null;}}
    int visitChoice47=-1;
    void LifeVisitsPanel(){
        var g=Open("伙伴串门",LifeVisitsPanel);
        Label(g,"现在邀请  ·  选一组伙伴",0);
        var rows=new[]{new[]{1,2},new[]{1,0},new[]{2,0},new[]{0,-1}};
        if(visitChoice47<0)visitChoice47=opt.PetType==0?1:0;
        Func<int,string> nick=i=>NicknameFor(i).Length>4?NicknameFor(i).Substring(0,3)+"…":NicknameFor(i);
        var names=rows.Select(r=>r[1]<0?"三位一起":nick(r[0])+" 和 "+nick(r[1])).ToArray();
        Stack(g,Choice(names,visitChoice47,i=>{visitChoice47=i;LifeVisitsPanel();},2),6);
        int a=rows[visitChoice47][0],b=rows[visitChoice47][1];
        var scenes=Visit46Director.Scenes(a,b);
        var blocked=life.Dnd||life.Presentation||Focusing||!opt.Artwork||lifeFullScreen;
        if(blocked)Info(g,!opt.Artwork?"先在「调整外观」开启伙伴和风景。":Focusing?"专注期间暂停串门。":"请先关闭勿扰或演示保护，再邀请伙伴。",6);
        else Info(g,life.Reduced?"已减少动态。点下方场景只在这里播放一次动画，日历仍用静态合影。":"点下方场景，在上方看 6 秒动画。可重播或移到日历顶部。",6);
        Action<Visit46Script> play=null;if(!blocked)play=Theatre48(g,scenes[0]);else play=q=>{};
        var picks=Choice(scenes.Select(x=>x.Title).ToArray(),-1,i=>play(scenes[i]),2);
        picks.IsEnabled=!blocked;picks.Opacity=blocked?.5:1;Stack(g,picks,6);
        var random=Btn("heart","随机演一幕",()=>play(scenes[mix.Next(scenes.Length)]),"",2,34);
        random.IsEnabled=!blocked;random.Opacity=blocked?.5:1;Stack(g,random,6);
        Stack(g,Btn("reset","召回伙伴",()=>{Recall();LifeEndVisit();LifeEndCompanionVisuals();LifeVisitsPanel();},"Esc 也可以收起正在进行的动作",1,32),6);
        Label(g,"自动串门",15);
        Switch(g,"允许自动双伙伴串门",life.Pair,v=>{life.Pair=v;LifePresetCustom();LifeSave();LifeVisitsPanel();},7);
        Switch(g,"允许自动三伙伴串门",life.Trio,v=>{life.Trio=v;LifePresetCustom();LifeSave();LifeVisitsPanel();});
        Gauge(g,"串门大概间隔",life.VisitMinutes,10,240,5," 分钟",v=>{life.VisitMinutes=v;lifeNextVisit=DateTime.Now.AddMinutes(v);LifePresetCustom();LifeSave();});
        Gauge(g,"每次停留",life.VisitSeconds,6,32,1," 秒",v=>{life.VisitSeconds=v;LifePresetCustom();LifeSave();});
        Info(g,"自动串门跟随各自的动作偏好。专注、勿扰、演示或日历不在前台时暂停。",8);
    }
    void LifeVisitPulse(DateTime now){
        if(!life.Pair&&!life.Trio)return;
        if(lifeNextVisit==DateTime.MinValue){lifeNextVisit=now.AddMinutes(life.VisitMinutes);return;}
        if(now<lifeNextVisit||WeatherLifeQuiet||ResearchAnimating46||player!=null||animating)return;
        bool trio=life.Trio&&(!life.Pair||mix.Next(4)==0);
        int other=trio?-1:LifePrefs.NextPet(opt.PetType,mix.Next(2));LifeInvite(other,false);
    }
    void LifeInvite(int other,bool manual){
        LifeStartVisit462(other,manual,false);
    }
    bool LifeTryHiddenVisit462(int other){
        // A voluntary click may open one scene even if automatic visits are
        // off. Do not dismiss a panel, pre-empt research, or override reduced
        // motion/focus/reminders.
        if(ResearchAnimating46||!LifeVisualAllowed())return false;
        return LifeStartVisit462(other,true,true);
    }
    bool LifeStartVisit462(int other,bool manual,bool hidden,Visit46Script selected=null){
        if(testing||!LifeVisualAllowed(manual)||Focusing||lifeHeader==null||!IsActive)return false;
        var list=selected==null?Visit46Director.Scenes(opt.PetType,other):new[]{selected};
        if(!manual||hidden)list=list.Where(q=>q.Pets.Select((actor,i)=>!life.Profiles[actor].Dislikes.Contains(q.Actions[i])).All(ok=>ok)).ToArray();
        if(list.Length==0){if(!manual)lifeNextVisit=DateTime.Now.AddMinutes(life.VisitMinutes);return false;}
        if(list.Length>1)list=list.Where(q=>q!=lifeLastVisit).ToArray();
        var chosen=list[mix.Next(list.Length)];
        lifeLastVisit=chosen;
        if(manual&&!hidden)Dismiss();
        StopGesture();Recall();LifeEndCompanionVisuals();LifeEndVisit();
        lifeNextVisit=DateTime.Now.AddMinutes(life.VisitMinutes*(.78+.44*mix.NextDouble()));
        lifeVisitScript=chosen;
        lifeVisitDuration462=hidden?Math.Min(life.VisitSeconds,life.Reduced?4.8:8.0):life.VisitSeconds;
        double left=visitMonth47==null?408:visitMonth47.TranslatePoint(new Point(visitMonth47.ActualWidth,0),lifeHeader).X+5;
        double right=visitButtons47==null?W-304:visitButtons47.TranslatePoint(new Point(0,0),lifeHeader).X-5;
        double width=Math.Min(332,right-left),height=Math.Max(50,Math.Min(88,lifeHeader.ActualHeight-18));
        bool tiny=width<137;
        if(tiny){left=3;right=105;width=102;height=lifeHeader.ActualHeight-5;}
        var stage=new Canvas{Width=width,Height=height,HorizontalAlignment=HorizontalAlignment.Left,
            VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness((left+right-width)*.5,0,0,2),IsHitTestVisible=false,ClipToBounds=true};
        lifeVisitCanvas=stage;
        lifeVisitors=chosen.Pets.Select(pet=>MakeBirdFor(pet,VisitSide(width,height,chosen.Pets.Length))).ToArray();
        foreach(var pet in lifeVisitors)stage.Children.Add(pet);
        lifeVisitProp=new LifeVisitCanvas{Script=chosen,Colors=lifeVisitors.Select(x=>x.Palette).ToArray(),Width=width,Height=height};
        stage.Children.Add(lifeVisitProp);
        string names=string.Join(" · ",chosen.Pets.Select(NicknameFor));
        lifeVisitTitle=T(chosen.Title+(width>=228?"  ·  "+names:""),p.Sub,10,true);
        lifeVisitTitle.Width=width-7;lifeVisitTitle.TextAlignment=TextAlignment.Center;
        Canvas.SetLeft(lifeVisitTitle,3.5);Canvas.SetTop(lifeVisitTitle,height-13);stage.Children.Add(lifeVisitTitle);
        // Install behind the real calendar navigation buttons and only in the banner.
        lifeHeader.Children.Insert(Math.Min(2,lifeHeader.Children.Count),stage);
        lifeVisitTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(life.Reduced?360:life.LowPower?83:46)};
        lifeVisitTimer.Tick+=LifeVisitFrame;lifeVisitWatch.Restart();LifeVisitFrame(null,EventArgs.Empty);if(LifeVisiting)lifeVisitTimer.Start();
        return LifeVisiting;
    }
    static double VisitSide(double width,double height,int count=3){return Math.Min(height-14,width/(count==2?2.75:3.85));}
    void LifeVisitFrame(object sender,EventArgs e){
        if(!LifeVisiting)return;
        double t=lifeVisitWatch.Elapsed.TotalSeconds;
        if(Visit46Director.ShouldFinish(t,lifeVisitDuration462,!Focusing&&IsActive&&LifeVisualAllowed(true))){
            LifeEndVisit();return;
        }
        if(life.Reduced&&lifeVisitStaticDrawn462)return;
        lifeVisitStaticDrawn462=life.Reduced;
        double f=life.Reduced?Visit46Director.StillProgress(lifeVisitScript):t/lifeVisitDuration462,side=VisitSide(lifeVisitCanvas.Width,lifeVisitCanvas.Height,lifeVisitors.Length);
        var model=Visit46Director.Compose(lifeVisitScript,lifeVisitCanvas.Width,lifeVisitCanvas.Height,side,f);
        for(int i=0;i<lifeVisitors.Length;i++){
            var q=model.Actors[i];
            var pet=lifeVisitors[i];
            Canvas.SetLeft(pet,q.X-side*.5);Canvas.SetTop(pet,q.Y);pet.Opacity=q.Opacity;
            pet.VisitPose462(q,t,life.Reduced);
        }
        if(bird!=null)bird.Opacity=1-Math.Min(1,Math.Min(f*7,(1-f)*7));
        lifeVisitProp.Beat=model;lifeVisitProp.InvalidateVisual();
        lifeVisitTitle.Opacity=Math.Min(1,Math.Min(f*5,(1-f)*5));
    }
    void LifeEndVisit(){
        if(lifeVisitTimer!=null){lifeVisitTimer.Stop();lifeVisitTimer.Tick-=LifeVisitFrame;lifeVisitTimer=null;}
        lifeVisitWatch.Reset();
        lifeVisitStaticDrawn462=false;
        if(lifeVisitCanvas==null)return;
        if(lifeHeader!=null)lifeHeader.Children.Remove(lifeVisitCanvas);lifeVisitCanvas.Children.Clear();
        lifeVisitCanvas=null;lifeVisitors=null;lifeVisitProp=null;lifeVisitScript=null;lifeVisitTitle=null;
        if(bird!=null)bird.Opacity=1;
    }
}
}
