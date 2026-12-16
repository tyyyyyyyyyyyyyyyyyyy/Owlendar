using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Diagnostics;
using System.Collections.Generic;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Main {
    static readonly string[] HamTricks={"捧瓜子","揉揉脸","挥爪打招呼","打个盹","送你一颗心"};
    static readonly string[] OwlTricks={"翻书看","伸伸翅膀","歪头看星星","打个盹","送你一颗心"};
    const int TrickCount=34;
    readonly Queue<int> surprise=new Queue<int>();
    int lastTrick,bagPet46=-1;
    int[] bagChoices46=new int[0];
    int PickTrick(){
        var options=LifeActionPool(opt.PetType)??new int[0];
        if(bagPet46!=opt.PetType||!options.SequenceEqual(bagChoices46)){
            surprise.Clear();bagPet46=opt.PetType;bagChoices46=options.ToArray();
        }
        if(surprise.Count==0){
            int[] bag=options.Where(x=>x>=1&&x<=TrickCount).Distinct()
                .OrderBy(x=>-Math.Log(1-mix.NextDouble())/(LifeActionLiked(opt.PetType,x)?3.2:1.0)).ToArray();
            if(bag.Length==0)return 0;
            if(bag.Length>1&&bag[0]==lastTrick){bag[0]=bag[1];bag[1]=lastTrick;}
            foreach(int k in bag)surprise.Enqueue(k);
        }
        lastTrick=surprise.Dequeue();return lastTrick;
    }
    Bird player;
    int playing;
    DateTime nextTrick;
    readonly Stopwatch actClock=new Stopwatch();
    void PlanGesture(){
        int[] min={0,90,35,12},max={0,180,75,25};
        nextTrick=opt.TrickRate==0?DateTime.MaxValue:DateTime.UtcNow.AddSeconds(LifeTempoFactor(opt.PetType)*mix.Next(min[opt.TrickRate],max[opt.TrickRate]+1));
    }
    void StopGesture(){
        if(player==null)return;
        CompositionTarget.Rendering-=GestureFrame;actClock.Reset();
        player.Perform(0,0);player=null;PlanGesture();
    }
    void PreviewGesture(Bird target,int number){
        if(target==null||number<1||number>TrickCount||!LifeVisualAllowed(true))return;
        StopGesture();player=target;playing=number;
        nextFrame46=0;actClock.Restart();CompositionTarget.Rendering+=GestureFrame;
    }
    double nextFrame46;
    void GestureFrame(object sender,EventArgs e){
        double now=actClock.Elapsed.TotalSeconds;
        if(now<nextFrame46)return;
        nextFrame46=now+(life.LowPower?.078:life.Reduced?.058:.030);
        double t=now/(playing<14?2.75:playing==34?5.8:3.65);
        if(t>=1||player==null||!player.IsVisible||WindowState==WindowState.Minimized||
            !LifeVisualAllowed(true)||(player==bird&&(pane!=null||!IsActive||OnTrip||Focusing))){StopGesture();return;}
        player.LifeTime46(Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency);
        player.Perform(playing,t);
    }
    void GestureTick(){
        if(nextTrick==DateTime.MinValue)PlanGesture();
        if(opt.TrickRate==0||life.Reduced||testing||ResearchAnimating46||player!=null||bird==null||bird.Trick!=0||pane!=null||!IsActive||WeatherLifeQuiet||!LifeVisualAllowed()||
           WindowState==WindowState.Minimized||Focusing||OnTrip||animating||rest!=null||alerts.Count>0||
           (DateTime.Now-lastTap).TotalSeconds<3||DateTime.UtcNow<nextTrick)return;
        int next=PickTrick();if(next>0)PreviewGesture(bird,next);else PlanGesture();
    }
    int group47;
    void TricksPage(StackPanel g,Bird preview){
        var row=new DockPanel();
        Dock(row,Btn("tune","动作偏好",LifeActionPreferences,"设置喜欢和屏蔽的动作",4,29,12),System.Windows.Controls.Dock.Right);
        row.Children.Add(T("随机小动作",p.Ink,15,true));Stack(g,row);
        Stack(g,Choice(new[]{"关闭","偶尔","适中","活泼"},opt.TrickRate,i=>{opt.TrickRate=i;LifePresetCustom();PlanGesture();Change();}),8);
        Info(g,life.Reduced?"已减少动态效果，仅可手动预览。":new[]{"关闭后仍可手动预览，也可以邀请伙伴出门。","基准间隔 90 至 180 秒。","基准间隔 35 至 75 秒。","基准间隔 12 至 25 秒。"}[opt.TrickRate]+(opt.TrickRate>0?"实际频率受性格和活跃程度影响。":""),6);
        var choices=AllTricks();
        if(!LifeVisualAllowed(true))Info(g,"预览已暂停。请检查「勿扰与性能」和「调整外观」里的伙伴显示开关。",6);
        else Info(g,"点动作即可试演。每轮自动表演不重复，专注时暂停。",6);
        var area=new StackPanel();
        Action<int> fill=null;
        fill=selected=>{
            group47=selected;area.Children.Clear();
            Stack(area,Choice(new[]{"全部","专属","生活科研","经典"},selected,fill),4);
            Action<int,int,string> group=(begin,count,label)=>{
                Label(area,label+"   ·   "+count,10);
                Stack(area,Choice(choices.Skip(begin).Take(count).ToArray(),-1,i=>PreviewGesture(preview,begin+i+1),3),5);
            };
            if(selected==0||selected==1)group(13,6,PetName+"的专属动作");
            if(selected==0||selected==2)group(19,15,"生活与科研");
            if(selected==0||selected==3)group(0,13,"经典动作");
        };
        fill(group47);Stack(g,area,6);
        if(H<550)Stack(g,Btn("","随机来一个",()=>PreviewGesture(preview,PickTrick()),"",4,34),10);
    }
}
partial class Bird {
    public int Trick;
    public double Progress,Spread;
    double power,tilt;
    bool ActivePose {get{return Animated||Trick!=0;}}
    static double Smooth(double value){
        double v=Math.Min(1,Math.Max(0,value));return v*v*(3-2*v);
    }
    public void Perform(int number,double t){
        t=Math.Max(0,Math.Min(1,t));
        SetGesture46(number,t,Smooth(t*6)*Smooth((1-t)*6));
    }
    void SetGesture46(int number,double t,double strength){
        Trick=number;Progress=t;
        power=number==0?0:strength;
        ClearPose46();
        Motion=Dip=Twitch=Bounce=Glint=Look=Spread=tilt=0;
        Turn=1;Cycle=t*Math.PI*2;Beat=Math.Sin(3*Cycle);Blink=false;
        bool ham=Coat>=0;
        switch(number){
            case 1:
                if(ham){Twitch=Math.Sin(Cycle*10)*power;Dip=power*(.23+.11*Twitch);Blink=t>.65&&t<.73;}
                else{Look=1.9*Math.Sin(Cycle*2)*power;tilt=4*power*Beat;Blink=t>.45&&t<.50;}
                break;
            case 2:
                if(ham){Blink=power>.5;tilt=7*Beat*power;Twitch=power*Math.Cos(Cycle*8);}
                else{Spread=.96*power;Bounce=3*power*(1+Beat);Blink=t>.34&&t<.54;}
                break;
            case 3:
                tilt=(ham?-6:13)*power*Math.Cos(Cycle);
                Look=ham?1.3*power:1.9*power*Math.Cos(Cycle);
                Blink=t>.64&&t<.70;break;
            case 4:
                Blink=power>.18;tilt=-10*power;Dip=(.14+.08*Math.Cos(Cycle*2))*power;Bounce=-2.4*power*(1+Math.Sin(Cycle*2));break;
            case 5:
                Bounce=Math.Pow(Math.Sin(Cycle*1.5),2)*power*6;
                Blink=t>.35&&t<.62;tilt=3*Beat*power;
                if(!ham)Spread=.45*power;break;
        }
        if(number>=14)LifePose46();else if(number>=6)NewPose(number,t);
        InvalidateVisual();
    }
    void AdjustPaw(int mirror,ref double x,ref double y){
        if(Trick>=14){Contact46(mirror,ref x,ref y);return;}
        if(Trick>=6)MorePaws(mirror,ref x,ref y);
        if(Trick==1){x+=mirror*6*power;y-=power*(10+2*Twitch);}
        if(Trick==2){x-=mirror*6*power;y-=power*(20+7*Math.Sin(Cycle*4+mirror*.55));}
        if(Trick==3&&mirror<0){x+=power*(20+5*Beat);y-=power*(18+5*Math.Cos(3*Cycle));}
        if(Trick==4){x+=mirror*5*power;y-=power*4;}
        if(Trick==5){x+=mirror*6*power;y-=power*7;}
    }
    void ActionProps(DrawingContext d){
        if(power<=0)return;
        bool ham=Coat>=0;
        d.PushOpacity(power);
        if(Trick>=14)LifeProps46(d);
        else if(Trick>=6)MoreProps(d);
        else if(Trick==1&&RodentMouse)MouseSnack(d);
        else if(Trick==1&&ham){
            double y=58-Twitch*2+(1-power)*11;
            d.PushTransform(new TranslateTransform(46,y));d.PushTransform(new RotateTransform(-8+Twitch*6));
            V.Shape(d,"#754C3C","M0 -8 Q13 9 0 10 Q-12 7 0 -8Z");
            V.Shape(d,"#FFE2AA","M0 -7 Q4 3 0 10 Q-4 3 0 -7Z");
            d.Pop();d.Pop();
            for(int i=0;i<3;i++){double q=(Progress*3+i*.33)%1;V.Oval(d,"#DFB476",49+q*10,52+q*q*15,1,1);}
        }else if(Trick==1){
            d.PushTransform(new TranslateTransform(0,9*(1-power)));
            V.Shape(d,"#237276","M18 60 Q32 55 46 62 Q61 55 74 60 L74 80 Q62 76 46 83 Q30 76 18 80Z");
            V.Shape(d,"#FFF4CA","M21 57 Q36 54 46 61 Q57 54 71 57 L71 76 Q58 73 46 80 Q34 73 21 76Z");
            for(int j=0;j<3;j++){
                V.Line(d,"#BD976C",26,62+j*4,40,64+j*4,1.4);V.Line(d,"#BD976C",52,64+j*4,66,62+j*4,1.4);
            }
            double leaf=Math.Cos(Cycle*2);
            d.PushTransform(new ScaleTransform(leaf,1,46,67));V.Shape(d,"#FFE29A","M46 61 Q55 51 68 54 V73 Q56 70 46 80Z");d.Pop();
            V.Line(d,"#C29361",46,61,46,80,1.5);d.Pop();
        }else if(Trick==2){
            Shine(d,4,32+4*Beat,4,"#FFDA80");Shine(d,88,24-3*Beat,3,"#FFF6CD");
        }else if(Trick==3){
            if(ham){
                V.Line(d,"#FFDA8C",85,34+2*Beat,91,27+2*Beat,2);
                V.Line(d,"#FFDA8C",89,40+2*Beat,96,38+2*Beat,2);
            }else{
                double x=46+39*Math.Cos(Cycle);
                Shine(d,x,-7+4*Math.Sin(Cycle),7,"#FFE27F");Shine(d,x-9,0,3,"#FFFFD4");
            }
        }else if(Trick==4){
            for(int k=0;k<3;k++){
                double q=(k/3.0+Progress*1.6)%1;
                d.PushOpacity(Math.Sin(q*Math.PI));d.PushTransform(new TranslateTransform(71+q*14,28-37*q));
                d.PushTransform(new ScaleTransform(.6+.8*q,.6+.8*q));
                d.DrawGeometry(null,new Pen(Paint.B("#92AAFF"),2.4),Geometry.Parse("M0 0 H7 L0 7 H7"));d.Pop();d.Pop();d.Pop();
            }
        }else if(Trick==5){
            Heart(d,46,64-15*(1-power),power*11,"#F7618A");V.Oval(d,"#FFD4DE",42,60,2.1,1.5);
            for(int k=0;k<2;k++){
                double q=(Progress*1.6+k*.5)%1;
                d.PushOpacity(Math.Sin(q*Math.PI));
                Heart(d,k==0?10-6*q:82+6*q,34-41*q,5+q*2,"#FF8BAF");d.Pop();
            }
        }
        d.Pop();
    }
}
}
