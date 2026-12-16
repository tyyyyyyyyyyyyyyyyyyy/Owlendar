using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using D=System.Windows.Controls.Dock;
using V=OwlStudio.SkyScene;

namespace OwlStudio {
partial class Main {
    DateTime nextDesk46,deskStart46,deskUntil46,finishStart46,previewStart46,nextPaint46;
    Desk46 activeDesk46,previewDesk46;
    Bird previewBird46;
    double finishSecond46;
    bool ResearchAnimating46 {get{return Focusing||previewBird46!=null||finishStart46!=DateTime.MinValue||deskUntil46!=DateTime.MinValue;}}
    static double EaseDesk46(double u){
        double t=Math.Max(0,Math.Min(1,u));return t*t*(3-2*t);
    }
    void BindResearchPreview46(Bird preview,Desk46 scene){
        previewBird46=preview;previewDesk46=scene;previewStart46=DateTime.UtcNow;
        preview.Unloaded+=delegate{if(previewBird46==preview)previewBird46=null;};
        preview.DeskPose46(scene,1.45,1);
    }
    // Never overwrite PetType, tint arrays or the main companion's saved holiday rotation.
    Bird ResearchDisplay46(double size){
        return (Focusing||finishStart46!=DateTime.MinValue)&&focusPet46>=0&&focusPet46<3?
            MakeBirdFor(focusPet46,size):MakeBird(size);
    }
    void ResearchHeader46(Bird header){
        if(Focusing&&focusPet46>=0&&focusPet46<3&&LifeVisualAllowed(true)){
            double elapsed=session46.Elapsed(DateTime.UtcNow).TotalSeconds;
            header.DeskPose46(Desk46.Focus,life.Reduced?1.45:elapsed,life.Reduced?1:EaseDesk46(elapsed/.55));
        }else if(finishStart46!=DateTime.MinValue)header.DeskPose46(Desk46.Focus,finishSecond46,1);
    }
    void ScheduleDesk46(DateTime now){
        if(now<nextDesk46||testing||!researcher46.Match||opt.TrickRate==0||life.Reduced||WeatherLifeQuiet||Focusing||
           finishStart46!=DateTime.MinValue||bird==null||player!=null||alerts.Count!=0||rest!=null||
           !LifeVisualAllowed())return;
        var scene=ResearchLogic46.Context(book.On(now.Date),now);
        if(scene==Desk46.Idle||life.Profiles[opt.PetType].Dislikes.Contains(Bird.DeskMoves46[(int)scene])){nextDesk46=now.AddSeconds(55);return;}
        activeDesk46=scene;deskStart46=DateTime.UtcNow;deskUntil46=deskStart46.AddSeconds(9.8);
        int wait=opt.TrickRate==1?480:opt.TrickRate==2?230:100;
        nextDesk46=now.AddSeconds(wait*LifeTempoFactor(opt.PetType)+mix.Next(15,50));
    }
    void ResearchMotion46(){
        if(!ResearchAnimating46&&(bird==null||bird.ResearchScene46==Desk46.Idle))return;
        var utc=DateTime.UtcNow;
        bool finishing=finishStart46!=DateTime.MinValue;
        double finish=finishing?(utc-finishStart46).TotalSeconds:0;
        if(finishing&&(finish>=3.7||finish<0)){
            finishStart46=DateTime.MinValue;finishing=false;
            // Replace the temporary companion after its outro, restoring the original bird.
            if(WindowState!=WindowState.Minimized)Draw();
        }
        if(deskUntil46!=DateTime.MinValue&&(utc>=deskUntil46||utc<deskStart46))deskUntil46=DateTime.MinValue;
        if(WindowState==WindowState.Minimized||utc<nextPaint46&&nextPaint46-utc<TimeSpan.FromSeconds(1))return;
        nextPaint46=utc.AddMilliseconds(life.LowPower?440:finishing?70:116);
        bool allowed=LifeVisualAllowed(true);
        bool hasPreview=previewBird46!=null&&previewBird46.IsVisible;
        bool focus=Focusing&&focusPet46>=0&&focusPet46<3;
        bool visible=bird!=null&&bird.IsVisible&&player!=bird&&!OnTrip;
        if(bird!=null&&player==bird){bird.ResearchScene46=Desk46.Idle;deskUntil46=DateTime.MinValue;}
        if(deskUntil46!=DateTime.MinValue&&(WeatherLifeQuiet||!LifeVisualAllowed()||life.Reduced))
            deskUntil46=DateTime.MinValue;
        if(!allowed){
            if(visible)bird.ReleaseDesk46();
            return;
        }
        // Use the already existing main UI beat. No animation timer, per-particle clocks or
        // retained CompositionTarget.Rendering handler. An inactive preview becomes a still.
        if(life.Reduced){
            if(visible){if(focus)bird.DeskPose46(Desk46.Focus,1.45,1);else bird.ReleaseDesk46();}
            return;
        }
        if(hasPreview&&IsActive){
            if(finishing&&previewDesk46==Desk46.Focus)FinishDesk46(previewBird46,finish);
            else if(previewDesk46==Desk46.Focus&&focus){
                double active=session46.Elapsed(utc).TotalSeconds;
                previewBird46.DeskPose46(Desk46.Focus,active,EaseDesk46(active/.55));
            }else{
                double seconds=Math.Max(0,(utc-previewStart46).TotalSeconds+1.45);
                previewBird46.DeskPose46(previewDesk46,seconds,1);
            }
        }
        if(!visible)return;
        if(finishing){FinishDesk46(bird,finish);return;}
        if(focus){
            double active=session46.Elapsed(utc).TotalSeconds;
            if(IsActive||bird.ResearchScene46==Desk46.Idle)
                bird.DeskPose46(Desk46.Focus,active,EaseDesk46(active/.55));
            return;
        }
        if(deskUntil46!=DateTime.MinValue&&researcher46.Match&&opt.TrickRate!=0&&LifeVisualAllowed()){
            double elapsed=(utc-deskStart46).TotalSeconds;
            double weight=EaseDesk46(elapsed/.6)*EaseDesk46((deskUntil46-utc).TotalSeconds/.7);
            bird.DeskPose46(activeDesk46,elapsed,weight);
        }else bird.ReleaseDesk46();
    }
    void FinishDesk46(Bird target,double t){
        if(t<.65)target.DeskPose46(Desk46.Focus,finishSecond46+t,1-EaseDesk46(t/.65));
        else target.DeskPose46(Desk46.Finish,t-.65,EaseDesk46((t-.65)/.50)*EaseDesk46((3.7-t)/.55));
    }
    int deskPick46=0;
    void ResearchGallery46(){
        var g=Open("日程互动 · 本机预览",ResearchGallery46,false,442);
        var examples=new[]{"组会、汇报","文献、paper、阅读","实验、实验室","数据、统计、分析","PPT、答辩","写作、论文、综述","考试、复习","回家、旅行","放假、休息"};
        var captions=new[]{"摊开组会笔记","给书页做标记","观察桌上小仪器","和曲线图对视","拿起小教鞭","整理稿纸","抱书思考","带着行李出门","在吊床上晃一会儿"};
        var header=new StackPanel{Margin=M(17,5,17,1)};
        Stack(header,Btn("back","返回科研陪伴",Suggestions,"",0,28));
        var row=new DockPanel();
        var preview=MakeBird(H<570?90:124);BindResearchPreview46(preview,(Desk46)(deskPick46+1));
        Dock(row,preview,D.Left,17);
        var label=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        Stack(label,T(PetName,p.Ink,16,true));Info(label,captions[deskPick46],5);Info(label,examples[deskPick46],2);
        row.Children.Add(label);Stack(header,Box(row,p.Tint(p.Accent,.09),12,10),6);PinResearch46(header);
        var found=ResearchLogic46.Context(book.On(today),DateTime.Now);
        Info(g,found==Desk46.Idle?"今天没有匹配的待办。选个词，看看伙伴会怎么做。":"今天匹配到的场景："+captions[(int)found-1]+"。",3);
        Stack(g,Choice(examples,deskPick46,i=>{deskPick46=i;ResearchGallery46();},2),9);
        Info(g,"只看当天待办的关键词，优先临近提醒时间的一项。这里展示的是场景示例，不会创建计划。若关闭随机动作、暂停活动或启动专注，将停止自动表演。",12);
    }
}

partial class Bird {
    public Desk46 ResearchScene46;
    double researchPhase46,researchWeight46;
    internal static readonly int[] DeskMoves46={0,6,22,26,28,29,27,22,30,25,34,20};
    public void ReleaseDesk46(){
        if(ResearchScene46==Desk46.Idle)return;
        int previous=DeskMoves46[(int)ResearchScene46];ResearchScene46=Desk46.Idle;
        if(Trick==previous)Perform(0,0);else InvalidateVisual();
    }
    public void DeskPose46(Desk46 scene,double seconds,double envelope){
        if(scene==Desk46.Idle||envelope<=.001){ReleaseDesk46();return;}
        if(scene==ResearchScene46&&Math.Abs(seconds-researchPhase46)<.0001&&Math.Abs(envelope-researchWeight46)<.0001)return;
        ResearchScene46=scene;researchPhase46=Math.Max(0,seconds);researchWeight46=Math.Min(1,envelope);
        LifeLoop46(DeskMoves46[(int)scene],researchPhase46,researchWeight46);
    }
    static void DeskSpark46(DrawingContext d,double x,double y,double size,string color){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(size,size));
        V.Shape(d,color,"M0,-5 Q1,-1 4,0 Q1,1 0,5 Q-1,1 -4,0 Q-1,-1 0,-5 Z");
        d.Pop();d.Pop();
    }
    // Called after the normal pose is balanced, before leaving the bird's local coordinates.
    // All paths are fixed invariant XAML geometry. Never parse user content as drawing code.
    void DrawResearch46(DrawingContext d){
        if(ResearchScene46==Desk46.Idle||Trick!=DeskMoves46[(int)ResearchScene46]||researchWeight46<=0)return;
        double t=researchPhase46,sway=Math.Sin(2.4*t),lift=Math.Cos(2*t);
        d.PushOpacity(researchWeight46);
        switch(ResearchScene46){
            case Desk46.Meeting:
                d.PushTransform(new TranslateTransform(0,1.2*lift));
                d.DrawRoundedRectangle(Paint.B("#A57249"),null,new Rect(65,-9,30,24),3,3);
                d.DrawRoundedRectangle(Paint.B("#32635B"),null,new Rect(67,-7,26,19),2,2);
                for(int i=0;i<3;i++){
                    V.Oval(d,i==1?"#FFD780":"#BCE7D7",71,-3+i*5,1.2,1.2);
                    V.Line(d,"#ECF7E8",75,-3+i*5,84+((i+1)%3)*2,-3+i*5,1.3);
                }
                V.Line(d,"#FFF9DC",83,12.5,88,12.5,1.7);
                d.Pop();
                break;
            case Desk46.Paper:
                d.PushTransform(new TranslateTransform(0,lift));
                V.Shape(d,"#E77D71","M69 69 L72 68 L76 81 L73 79 L71 82 Z");
                V.Line(d,"#FFE7A4",71,72,72,75,1.1);
                d.Pop();break;
            case Desk46.Study:
                for(int j=0;j<3;j++){
                    double x=j%2==1?2:-1,y=79-j*6.3;
                    d.DrawRoundedRectangle(Paint.B(j==0?"#367D91":j==1?"#F3AB65":"#A884C5"),null,new Rect(x,y,21,6.1),1.6,1.6);
                    d.DrawRoundedRectangle(Paint.B("#FFF3D7"),null,new Rect(x+3,y+1.4,17,3.1),.8,.8);
                    V.Line(d,"#FFE1A5",x+1.4,y+1.6,x+1.4,y+4.2,1);
                }
                V.Oval(d,"#FFECBB",81,16+lift,1.7,1.7);V.Oval(d,"#FFECBB",85,10+lift,2.3,2.3);
                DeskSpark46(d,88,1+2*lift,1.1+.16*sway,"#FFCC6D");break;
            case Desk46.Rest:
                d.PushTransform(new RotateTransform(2*sway,46,75));
                V.Shape(d,"#40817E","M-2 52 Q8 77 46 76 Q83 77 94 52 Q92 87 46 87 Q0 87 -2 52 Z");
                V.Shape(d,"#91D2BD","M0 57 Q11 79 46 79 Q81 79 92 57 Q84 83 46 83 Q8 83 0 57 Z");
                for(int k=0;k<5;k++)V.Line(d,"#FCE2A5",28+k*9,82,27+k*9,86,1.6);
                V.Line(d,"#927354",-2,51,3,57,2.2);V.Line(d,"#927354",94,51,89,57,2.2);
                d.Pop();
                if(Dress[1]==0){
                    d.PushTransform(new RotateTransform(-8+2*sway,46,9));
                    V.Shape(d,"#E9B865","M28 6 Q26 -11 40 -11 H54 Q66 -9 65 6 Z");
                    V.Oval(d,"#F6CD76",46,7,31,5);V.Line(d,"#DE7467",29,2,64,2,3.7);
                    V.Line(d,"#FFF1B6",19,7,69,8,1.2);d.Pop();
                }
                V.Shape(d,"#FFF4D5","M78 61 H91 L89 78 H80 Z");
                V.Shape(d,"#F3A240","M79 65 H90 L88 77 H81 Z");
                V.Line(d,"#70C7BD",85,69,88,56,1.8);V.Line(d,"#70C7BD",88,56,92,54+sway,1.8);
                V.Oval(d,"#FFDA74",79,60,3.7,3.7);V.Oval(d,"#FF9459",79,60,2.3,2.3);
                break;
            case Desk46.Finish:
                for(int q=0;q<7;q++){
                    double f=Math.Min(1,Math.Max(0,(t-.08*q)/2.2));
                    if(f<=0||f>=1)continue;
                    double sign=q%2==0?1:-1,x=46+sign*(17+22*f+3*Math.Sin(t*3+q));
                    double y=62-60*f+4*(q%3)+Math.Sin(q)*3;
                    DeskSpark46(d,x,y,(.6+.25*(q%3))*Math.Sin(Math.PI*f),q%3==0?"#FFCC74":q%3==1?"#92D6CC":"#F4959C");
                }
                break;
        }
        d.Pop();
    }
}
}
