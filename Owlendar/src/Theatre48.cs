using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace OwlStudio {
partial class Main {
    void TouchHelp48(Panel g){
        var guide=new StackPanel();
        Stack(guide,T("关闭面板后，点日历左上角的"+PetName+"试一试",p.Accent,13,true));
        Info(guide,"单击聊天，右键换装，双击是惊喜。\n三连点看小表情，五连点让"+PetName+TripVerb+"。",5);
        Info(guide,"长按约 0.6 秒摸摸头，拖到日历里让它停一停。按 Esc 召回。",5);
        Info(guide,"Shift ＋ 点脸　碰鼻子\nShift ＋ 点身体下半部　击掌\n不用键盘也能直接点下面的按钮。",5);
        Stack(g,Box(guide,p.Tint(p.Accent,.085),10,11));
    }
#if CHECK
    Action<double> frame48;
    Canvas canvas48;
#endif
    DispatcherTimer showClock48;
    void StopShow48(){
        if(showClock48!=null)showClock48.Stop();
        showClock48=null;
    }
    static string Cue48(Visit46Script sc,double f){
        if(f<.155)return "伙伴入场";
        if(f>.853)return "挥挥手，下次见";
        string[] cues={"","递过去 / 碰碰爪 / 收好啦","轮到你了 / 传给下一位 / 交换完成","凑近看看 / 轻轻嗅一嗅 / 有发现","摊开书 / 讲到这里 / 把它记下","抬左脚 / 换右脚 / 一起摇","领队出发 / 停下来等一等 / 跟上啦","展开翅膀 / 靠过来 / 躲好啦","看我示范 / 跟着扇一扇 / 学会了","抬头找星星 / 看那边 / 许个愿","画出曲线 / 举爪提问 / 点头回应","想一想 / 歪歪头 / 再琢磨一下","看天空 / 烟花开了 / 一起许愿","准备 / 碰个爪 / 盖章成功","靠近点 / 看镜头 / 咔嚓","有点困 / 哈欠传染了 / 一起休息"};
        return cues[sc.Mode].Split('/')[f<.40?0:f<.61?1:2].Trim();
    }
    Action<Visit46Script> Theatre48(Panel host,Visit46Script first){
        var wrap=(DockPanel)scroller.Parent;
        var display=new StackPanel{Margin=M(18,7,18,0)};
        var header=new DockPanel();
        var caption=T("",p.Accent,12,true);header.Children.Add(caption);
        var view=new Viewbox{Height=H<560?91:151,Stretch=Stretch.Uniform};
        var stage=new Canvas{Width=390,Height=154,ClipToBounds=true};view.Child=stage;
        var strip=new Border{Background=Brush(p.Accent),Height=3,HorizontalAlignment=HorizontalAlignment.Left};
        var progress=Box(strip,p.Line,2);
        Stack(display,header);Stack(display,Box(view,p.Tint(p.Accent,.075),12),5);Stack(display,progress,3);
        wrap.Children.Remove(scroller);Dock(wrap,display,System.Windows.Controls.Dock.Top);wrap.Children.Add(scroller);
        Visit46Script current=first;Action<Visit46Script,bool> play=(script,run)=>{
            StopShow48();current=script;stage.Children.Clear();
            double side=VisitSide(390,154,script.Pets.Length);
            var guests=script.Pets.Select(x=>MakeBirdFor(x,side)).ToArray();
            foreach(var guest in guests)stage.Children.Add(guest);
            var ink=new LifeVisitCanvas{Script=script,Width=390,Height=154,Colors=guests.Select(x=>x.Palette).ToArray()};
            stage.Children.Add(ink);
            Action<double> render=f=>{
                var model=Visit46Director.Compose(script,390,154,side,f);
                for(int i=0;i<guests.Length;i++){
                    var actor=model.Actors[i];var pet=guests[i];
                    Canvas.SetLeft(pet,actor.X-side*.5);Canvas.SetTop(pet,actor.Y);
                    pet.Opacity=actor.Opacity;pet.VisitPose462(actor,6*f);
                }
                ink.Beat=model;ink.InvalidateVisual();
                caption.Text=script.Title+"   ·   "+(run?Cue48(script,f):"点下方场景播放");
                strip.Width=progress.ActualWidth*f;
            };
#if CHECK
            frame48=render;canvas48=stage;
#endif
            if(!run){render(Visit46Director.StillProgress(script));return;}
            var watch=Stopwatch.StartNew();
            var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(life.LowPower?66:33)};
            timer.Tick+=delegate{
                if(timer!=showClock48||panelState!=LifeVisitsPanel||!LifeVisualAllowed(true)||Focusing||!IsActive){timer.Stop();return;}
                double f=watch.Elapsed.TotalSeconds/6;
                if(f>=1){StopShow48();render(Visit46Director.StillProgress(script));caption.Text=script.Title+"   ·   已播完";strip.Width=progress.ActualWidth;}
                else render(f);
            };
            render(.025);showClock48=timer;timer.Start();
        };
        play(first,false);
        var actions=new DockPanel();
        Dock(actions,Btn("repeat","重播",()=>play(current,true),"重播本幕",4,30,12),System.Windows.Controls.Dock.Right,5);
        actions.Children.Add(Btn("grid","在日历顶部播放",()=>LifeStartVisit462(-2,true,false,current),"按 Esc 结束",1,30,12));Stack(host,actions,6);
        return sc=>play(sc,true);
    }
}
}
