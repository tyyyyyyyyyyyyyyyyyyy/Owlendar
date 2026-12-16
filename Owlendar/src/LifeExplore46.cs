using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace OwlStudio {
partial class Main {
    Border lifeCaption;
    DispatcherTimer lifeCaptionTimer,lifeExploreTimer;
    Canvas lifeExploreCanvas;
    Bird lifeWanderer;
    Point lifeExploreFrom,lifeExploreTo;
    readonly Stopwatch lifeExploreClock=new Stopwatch();
    double lifeExploreDuration;
    int lifeExploreGesture,lifeExploreScene,lifeExploreActor;
    bool lifeExploreManual;
    DateTime nextExplore=DateTime.MinValue,nextPointer=DateTime.MinValue;
    readonly string[] lifeExploreNames={"格子边缘探头","坐在日期旁","沿着分隔线走一小段","从卡片后面探头","缩在窗口角落睡觉",
        "追一只小蝴蝶","捡起掉落的小星星","坐在进度条旁晃脚","观察指针","伸小爪子","装晕躲一躲","从边缘露半张脸"};
    readonly int[] lifeExploreTricks={0,0,0,0,25,8,11,0,0,21,4,0};
    void LifeActionPanel(){
        var g=Open("动作与漫游",LifeActionPanel);
        TouchHelp48(g);
        Stack(g,Choice(new[]{"摸摸头","轻碰鼻子","小爪击掌","投喂零食","随机惊喜","一键召回"},-1,i=>{
            Dismiss();
            if(i==5){Recall();LifeEndVisit();LifeEndCompanionVisuals();StopGesture();return;}
            PlayLifeGesture(new[]{"pat","nose","highfive","snack","surprise"}[i]);
        },2),8);
        LifeLink(g,"动作图鉴","查看 "+TrickCount+" 个动作，选择自动播放频率",()=>OpenTab(2));
        LifeLink(g,"桌面漫游","停靠、桌面图标与安分模式",()=>OpenTab(3));
        LifeLink(g,PetName+"的动作偏好","为当前伙伴增减喜欢或屏蔽的动作",LifeActionPreferences);
        Switch(g,"可以在日历的空白角落发现小东西",life.Exploration,v=>{life.Exploration=v;LifePresetCustom();LifeSave();LifeActionPanel();});
        Switch(g,"鼠标靠近时偶尔回应",life.Pointer,v=>{life.Pointer=v;LifePresetCustom();LifeSave();LifeActionPanel();});

        Stack(g,Btn("","示范一次日历探索",()=>{Dismiss();LifeStartExplore(mix.Next(lifeExploreNames.Length),true,null);},"没有留白时会去顶部角落",1,35),8);
    }
    void LifeActionPreferences(){
        var g=Open(PetName+" · 动作偏好",LifeActionPreferences);
        Stack(g,Btn("back","返回动作与漫游",LifeActionPanel));
        Info(g,"★ 喜欢：优先抽到。⊘ 屏蔽：不自动出现，但仍能手动试演。三个伙伴独立保存。",0);
        var q=life.Profiles[opt.PetType];
        var names=AllTricks();
        for(int k=0;k<names.Length;k++){
            int id=k+1;
            var row=new DockPanel();
            var favor=q.Likes.Contains(id);var off=q.Dislikes.Contains(id);
            Dock(row,Btn("",off?"⊘ 屏蔽":"屏蔽",()=>{
                q.Dislikes=off?q.Dislikes.Where(x=>x!=id).ToArray():q.Dislikes.Concat(new[]{id}).ToArray();
                if(!off)q.Likes=q.Likes.Where(x=>x!=id).ToArray();LifeSave();LifeActionPreferences();
            },"仅影响自动动作",off?3:0,27,11),System.Windows.Controls.Dock.Right);
            Dock(row,Btn("",favor?"★ 喜欢":"喜欢",()=>{
                q.Likes=favor?q.Likes.Where(x=>x!=id).ToArray():q.Likes.Concat(new[]{id}).ToArray();
                if(!favor)q.Dislikes=q.Dislikes.Where(x=>x!=id).ToArray();LifeSave();LifeActionPreferences();
            },"影响随机优先级",favor?4:0,27,11),System.Windows.Controls.Dock.Right,4);
            row.Children.Add(T(names[k],p.Ink,13));Stack(g,row,5);
        }
    }
    int LifeGestureId(string key,int pet){
        switch(key){
            case "greet":case "welcome":case "highfive":case "nose":return 21;
            case "pat":return pet==0?14:pet==1?15:14;
            case "snack":return pet==0?23:16;
            case "book":return 22;case "sleep":return 25;
            case "meeting":return 29;case "research":return 26;case "focus":return 34;
            case "stretch":return 20;case "note":return 27;case "star":return 11;
            default:return 21;
        }
    }
    void PlayLifeGesture(string key,int pet=-1){
        if(key=="surprise"){PresentPetMoment462(false,false,PetStamp462());return;}
        if(!LifeVisualAllowed(true)||bird==null||LifeVisiting)return;
        int which=pet<0?opt.PetType:pet;
        int id=LifeGestureId(key,which);if(id<=0)return;
        if(key=="highfive"||key=="snack"||key=="pat"||key=="nose"){
            string[] signs=key=="highfive"?new[]{"接住","你拍到我的小肉垫了","啪，给你盖个爪章"}:
                key=="snack"?new[]{"收下这颗小果实","这颗瓜子值得藏起来","先和你分一小块奶酪"}:
                key=="pat"?new[]{"羽毛会乖乖躺好","轻一点，头顶会痒","我把这一下记在小本子里"}:
                new[]{"被你发现了","鼻尖凉凉的","刚刚小胡须抖了一下"};
            LifeShowCaption(NicknameFor(which)+" · "+signs[which],4);
        }
        if(life.Reduced)return;
        if(which==opt.PetType)PreviewGesture(bird,id);
        else LifeStartExplore(-1,true,null,which,id);
    }
    void LifeAttachPet(FrameworkElement hit){
        Point origin=new Point();double pressed=0;
        bool dragging=false,pushed=false;
        petHit462=hit;hit.Cursor=Cursors.Hand;
        hit.MouseLeftButtonDown+=(s,e)=>{
            if(e.Handled)return;
            origin=e.GetPosition(root);pressed=PetStamp462();dragging=false;
            pushed=hit.CaptureMouse();
            e.Handled=true;
            if(!pushed){CancelPetClicks462();return;}
            if(Keyboard.Modifiers==ModifierKeys.Shift)CancelPetClicks462();
            else BeginPetPress462(pressed);
        };
        hit.MouseMove+=(s,e)=>{
            Point pt=e.GetPosition(root);
            if(!pushed||e.LeftButton!=MouseButtonState.Pressed){
                if(life.Pointer&&life.Exploration&&LifeVisualAllowed()&&player==null&&!WeatherLifeQuiet&&DateTime.Now>=nextPointer){
                    nextPointer=DateTime.Now.AddSeconds(65+mix.Next(95));
                    if(!life.Profiles[opt.PetType].Dislikes.Contains(21)&&mix.Next(4)==0)PlayLifeGesture(mix.Next(2)==0?"nose":"highfive");
                }
                return;
            }
            if(!dragging&&(Math.Abs(pt.X-origin.X)>SystemParameters.MinimumHorizontalDragDistance||
               Math.Abs(pt.Y-origin.Y)>SystemParameters.MinimumVerticalDragDistance)){
                dragging=true;CancelPetInteraction462();
                LifeStartExplore(-1,true,pt,opt.PetType,20);
            }
            if(dragging&&lifeWanderer!=null){
                lifeExploreTo=lifeExploreFrom=LifeSafePoint(pt,lifeWanderer.Width);
                Canvas.SetLeft(lifeWanderer,lifeExploreTo.X);Canvas.SetTop(lifeWanderer,lifeExploreTo.Y);
            }
            if(dragging)e.Handled=true;
        };
        hit.MouseLeftButtonUp+=(s,e)=>{
            if(!pushed)return;
            var here=e.GetPosition(hit);var at=e.GetPosition(root);double now=PetStamp462();
            bool moved=dragging||Math.Abs(at.X-origin.X)>SystemParameters.MinimumHorizontalDragDistance||
                Math.Abs(at.Y-origin.Y)>SystemParameters.MinimumVerticalDragDistance;
            bool inside=here.X>=0&&here.Y>=0&&here.X<=hit.ActualWidth&&here.Y<=hit.ActualHeight;
            var release=PetClick462.Release(moved,inside,Keyboard.Modifiers==ModifierKeys.Shift,
                here.Y>=hit.ActualHeight*.59,now-pressed);
            pushed=dragging=false;e.Handled=true;
            if(hit.IsMouseCaptured)hit.ReleaseMouseCapture();
            EndPetPress462(release,now,at);
        };
        hit.LostMouseCapture+=(s,e)=>{if(pushed)CancelPetClicks462();pushed=dragging=false;};
    }
    void LifeExplorePulse(DateTime now){
        if(!life.Exploration||life.Reduced||WeatherLifeQuiet||ResearchAnimating46)return;
        if(nextExplore==DateTime.MinValue){nextExplore=now.AddMinutes(7+mix.Next(7));return;}
        if(now>=nextExplore&&player==null&&lifeExploreCanvas==null){
            nextExplore=now.AddMinutes(8+mix.Next(13));
            var allowed=Enumerable.Range(0,lifeExploreNames.Length).Where(i=>(i!=8||life.Pointer)&&!life.Profiles[opt.PetType].Dislikes.Contains(lifeExploreTricks[i])).ToArray();
            if(allowed.Length>0)LifeStartExplore(allowed[mix.Next(allowed.Length)],false,null);
        }
    }
    Point LifeSafePoint(Point near,double side){
        return new Point(Math.Max(3,Math.Min(Math.Max(4,W-side-12),near.X-side*.5)),
             Math.Max(4,Math.Min(Math.Max(5,H-side-50),near.Y-side*.5)));
    }
    void LifeStartExplore(int scene,bool manual,Point? spot,int pet=-1,int action=-1){
        if(testing||!LifeVisualAllowed(manual)||LifeVisiting||Focusing||root==null||life.Reduced)return;
        if(!manual&&(pane!=null||player!=null))return;
        LifeEndCompanionVisuals();
        double size=W<770?35:43;
        int actor=pet<0?opt.PetType:pet;
        var canvas=new Canvas{IsHitTestVisible=false,ClipToBounds=true};lifeExploreCanvas=canvas;
        var wanderer=MakeBirdFor(actor,size);lifeWanderer=wanderer;
        canvas.Children.Add(wanderer);root.Children.Add(canvas);
        lifeExploreManual=manual;lifeExploreScene=scene;lifeExploreActor=actor;
        lifeExploreDuration=spot.HasValue?12:5.7;lifeExploreGesture=action<1?lifeExploreTricks[Math.Max(0,scene)]:action;
        if(spot.HasValue)lifeExploreTo=LifeSafePoint(spot.Value,size);
        else{
            // Work around headings/cards: select only a verified unoccupied cell, or stay in the banner.
            var candidates=viewport==null?new List<Point>():CellSpots(size+5).Where(pt=>pt.Y>size).ToList();
            if(candidates.Count>0&&scene!=4&&scene!=7&&scene!=8&&scene!=9&&scene!=11){
                var pos=viewport.TranslatePoint(candidates[mix.Next(candidates.Count)],root);
                lifeExploreTo=LifeSafePoint(new Point(pos.X,pos.Y-size*.53),size);
            }else{
                double x=scene==4||scene==11?Math.Max(30,W-33):W*.53;
                double y=scene==7?Math.Max(25,H-54):21;
                if(scene==7&&progressLine!=null&&progressLine.IsVisible){
                    var progressAt=progressLine.TranslatePoint(new Point(progressLine.ActualWidth*.5,0),root);
                    x=progressAt.X;y=progressAt.Y-size*.29;
                }
                lifeExploreTo=LifeSafePoint(new Point(x,y),size);
            }
        }
        if(scene==11)lifeExploreTo=new Point(Math.Max(4,W-size*.48),Math.Max(4,lifeExploreTo.Y));
        double room=Math.Max(0,(viewW/7-size-12)*.5);
        double step=Math.Min(room,scene==2?84:scene==5?37:scene==6?31:18);
        if(mix.Next(2)==1&&lifeExploreTo.X+size+step<W-12)step=-step;
        lifeExploreFrom=spot.HasValue?lifeExploreTo:new Point(Math.Max(3,lifeExploreTo.X-step),Math.Max(3,lifeExploreTo.Y-2));
        if(scene==3||scene==11){
            // Reveal a half-face through the edge rather than stopping on top of a task title.
            lifeExploreFrom=new Point(lifeExploreFrom.X,lifeExploreTo.Y+size*.29);
            wanderer.Clip=new RectangleGeometry(new Rect(0,0,size,size*.58));
        }
        if(scene>=0)
            Tip(wanderer,NicknameFor(actor)+" · "+lifeExploreNames[scene]);
        lifeExploreTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(life.LowPower?115:58)};
        lifeExploreTimer.Tick+=LifeExploreFrame;lifeExploreClock.Restart();LifeExploreFrame(null,EventArgs.Empty);if(lifeExploreTimer!=null)lifeExploreTimer.Start();
    }
    void LifeExploreFrame(object sender,EventArgs e){
        if(lifeWanderer==null||WindowState==WindowState.Minimized||Focusing||!LifeVisualAllowed(true)||!IsActive||!lifeExploreManual&&(pane!=null||OnTrip||LifeVisiting)){LifeEndCompanionVisuals();return;}
        double elapsed=lifeExploreClock.Elapsed.TotalSeconds;
        if(elapsed>=lifeExploreDuration){LifeEndCompanionVisuals();return;}
        double f=elapsed/lifeExploreDuration,landing=Math.Min(1,f*4.6);landing*=landing*(3-2*landing);
        double returning=Math.Min(1,(1-f)*5);landing*=returning*returning*(3-2*returning);
        double left=lifeExploreFrom.X+(lifeExploreTo.X-lifeExploreFrom.X)*landing;
        double top=lifeExploreFrom.Y+(lifeExploreTo.Y-lifeExploreFrom.Y)*landing;
        if(lifeExploreScene==5)top-=Math.Sin(Math.Min(1,f*1.4)*Math.PI)*7;
        if(lifeExploreScene==3||lifeExploreScene==11)top+=Math.Max(0,(f-.66)*27);
        Canvas.SetLeft(lifeWanderer,left);Canvas.SetTop(lifeWanderer,top);
        lifeWanderer.Opacity=Math.Min(1,Math.Min(f*10,(1-f)*8));
        if(bird!=null&&lifeExploreActor==opt.PetType)bird.Opacity=1-lifeWanderer.Opacity;
        double cycle=(elapsed*.34)%1;
        if(lifeExploreScene==0||lifeExploreScene==1||lifeExploreScene==2||lifeExploreScene==3||lifeExploreScene==7||lifeExploreScene==8||lifeExploreScene==11){
            double travel=(lifeExploreTo.X-lifeExploreFrom.X)*(f>.74?-1:1);
            double power=Math.Min(1,Math.Abs(travel)/24)*Math.Sin(Math.PI*landing);
            lifeWanderer.Pose(power,travel<0?-1:1,elapsed*(lifeWanderer.RodentMouse?18:14),elapsed,lifeExploreDuration);
            if(lifeExploreScene==8&&life.Pointer)lifeWanderer.Look=Math.Min(1.8,Math.Max(-1.8,(Mouse.GetPosition(root).X-left)*.02));
            else if(lifeExploreScene==0)lifeWanderer.Look=Math.Sin(elapsed*1.2)*1.2;
        }else if(lifeExploreScene==10){
            lifeWanderer.Perform(4,cycle);
            lifeWanderer.RenderTransformOrigin=new Point(.52,.81);
            lifeWanderer.RenderTransform=new RotateTransform(Math.Sin(elapsed*6)*Math.Min(15,12/f));
        }else lifeWanderer.Perform(lifeExploreGesture,cycle);
        lifeWanderer.LifeTime46(Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency);
    }
    void LifeEndCompanionVisuals(){
        if(lifeExploreTimer!=null){lifeExploreTimer.Stop();lifeExploreTimer.Tick-=LifeExploreFrame;lifeExploreTimer=null;}
        lifeExploreClock.Reset();
        if(lifeExploreCanvas!=null&&root!=null){
            root.Children.Remove(lifeExploreCanvas);lifeExploreCanvas.Children.Clear();
            if(!OnTrip&&!LifeVisiting&&bird!=null)bird.Opacity=1;
        }
        lifeExploreCanvas=null;lifeWanderer=null;
        LifeClearCaption();
    }
    void LifeShowCaption(string text,double seconds){
        if(lifeHeader==null||string.IsNullOrWhiteSpace(text)||WindowState==WindowState.Minimized)return;
        LifeClearCaption();
        var line=T(text,p.Ink,11,true);line.TextTrimming=TextTrimming.CharacterEllipsis;
        lifeCaption=Box(line,p.Tint(p.Accent,.18),10,4);lifeCaption.MaxWidth=Math.Min(390,W*.47);
        lifeCaption.HorizontalAlignment=HorizontalAlignment.Center;lifeCaption.VerticalAlignment=VerticalAlignment.Top;
        lifeCaption.Margin=M(0,5,0,0);lifeCaption.IsHitTestVisible=false;
        lifeHeader.Children.Insert(Math.Min(2,lifeHeader.Children.Count),lifeCaption);
        lifeCaptionTimer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(seconds)};
        lifeCaptionTimer.Tick+=LifeCaptionExpired;lifeCaptionTimer.Start();
    }
    void LifeCaptionExpired(object sender,EventArgs e){LifeClearCaption();}
    void LifeClearCaption(){
        if(lifeCaptionTimer!=null){lifeCaptionTimer.Stop();lifeCaptionTimer.Tick-=LifeCaptionExpired;lifeCaptionTimer=null;}
        if(lifeCaption!=null&&lifeHeader!=null)lifeHeader.Children.Remove(lifeCaption);
        lifeCaption=null;
    }
}
}
