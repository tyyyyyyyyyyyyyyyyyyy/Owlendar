using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Main {
    const string MouseName="墨豆";
    static readonly string[] mouseNames={"炭墨黑","小白鼠","花枝鼠","奶牛斑","焦糖花","银斑","雾灰","栗子","蜜桃","奶咖","丁香灰","雾蓝"};
    static readonly string[] mouseDetails={"身体","肚皮","眼眶","虹膜","瞳孔","鼻爪"};
    static readonly string[] mouseColors={
        "#454859 #9CA6B8 #BCC2D1 #645976 #1D2032 #E7A4A9","#F8F5F2 #FFFDFC #F1B6BC #C24361 #6D203E #F6959E",
        "#FFEDDA #FFFAF5 #926F68 #855843 #2B2027 #F79692","#F5F6FB #FFFFFF #77707B #583C43 #201825 #EF97A4",
        "#FFF2D9 #FFFFEB #89523C #9D5945 #37232A #FF938A","#E8EBFA #FFF8F7 #767082 #8B7086 #262033 #EF9BA7",
        "#9297B2 #F2E9F9 #715F78 #866081 #231E37 #E190A0","#915542 #FFE0B7 #814837 #8F5636 #271C25 #F69B88",
        "#F6BAAC #FFE9E3 #BE7C80 #B35D60 #462130 #E47883","#D9BCA6 #FFF3D8 #8C676B #765247 #241C28 #ED9990",
        "#AA99CC #F6E8FA #8A6A95 #795289 #251C3C #F39CAC","#799ABC #E5F4FD #626687 #5B6890 #181D34 #F69DA4"
    };
}
partial class Bird {
    public bool RodentMouse {get{return Coat>=12;}}
    public static bool Patched(int skin){return skin>=2&&skin<=5;}
    public static string MouseMark(int skin){return new[]{"#685252","#383845","#CD814C","#8B96B0"}[skin-2];}
    void MouseArt(DrawingContext d){
        var p=Palette;var fur=p.Face;var skin=p.OwlBeak;var bib=p.Light;var ink=p.OwlPupil;
        int kind=Coat-12;bool pied=Patched(kind);
        string mark=Book.ColorOK(Stripe)?Stripe:pied?MouseMark(kind):fur;
        string inner=Paint.Mix(skin,"#FFF8DC",.38);
        double wave=Motion*Beat*8+Twitch*4+power*Beat*4+Tail46;
        d.PushTransform(new RotateTransform(wave,69,78));
        var tail=Geometry.Parse("M57 80 C73 88 97 81 91 64 C87 51 76 66 87 66");
        d.DrawGeometry(null,new Pen(Paint.B(skin),4.1){EndLineCap=PenLineCap.Round},tail);
        d.DrawGeometry(null,new Pen(Paint.B(inner),1.6),tail);d.Pop();
        V.Oval(d,p.Dark,46,62,30,24);V.Oval(d,fur,46,61,29,24);
        if(kind==0)V.Oval(d,Paint.Mix(fur,bib,.23),46,60,25,20);
        V.Oval(d,bib,46,66,19,18);
        if(pied)V.Oval(d,mark,25,68,8,9);
        foreach(int m in new[]{-1,1}){
            double x=46+m*(15-6*m*Motion*Beat),y=83-7*Motion*Math.Max(0,m*Math.Cos(Cycle))+Bounce*Motion;
            d.PushTransform(new RotateTransform(m*(7+17*Motion*Beat),x,y));
            V.Oval(d,kind==0?Paint.Mix(fur,skin,.60):skin,x,y,7.5,3.7);
            V.Oval(d,inner,x+m*2,y-1,4.5,2);d.Pop();
        }
        if(ActivePose)FacePose(d);
        foreach(int m in new[]{-1,1}){
            double x=46+m*27,y=15+Twitch*m*2;
            d.PushTransform(new RotateTransform(Ear46(m),x-m*9,y+12));
            string ear=pied&&(kind!=3||m>0)?mark:fur;
            if(kind==0){
                x=46+m*25;y=16+Twitch*m*2;
                V.Oval(d,p.Dark,x,y,17.6,18);V.Oval(d,Paint.Mix(fur,bib,.25),x,y-.3,16.2,16.6);
                V.Oval(d,Paint.Mix(fur,skin,.62),x,y+.6,12.8,13.5);V.Oval(d,inner,x-m*2,y+2,9.7,10.2);
                V.Oval(d,"#FFF4ED",x-5,y-8,2.5,1.6);
            }else{
                V.Oval(d,p.Dark,x,y,18.8,19.4);V.Oval(d,ear,x,y,17.6,18.2);
                V.Oval(d,skin,x,y,13.6,14.1);V.Oval(d,inner,x+m,y+2,10.5,11);
                V.Oval(d,"#FFF4ED",x-6,y-8,3.2,1.8);
            }
            d.Pop();
        }
        if(kind==0){
            V.Shape(d,p.Dark,"M46 8 C25 7 11 22 12 42 C12 57 28 64 46 64 C64 64 80 57 80 42 C81 22 67 7 46 8Z");
            V.Shape(d,fur,"M46 9 C26 8 13 22 14 42 C14 57 29 62 46 62 C63 62 78 57 78 42 C79 22 66 8 46 9Z");
            V.Shape(d,Paint.Mix(fur,bib,.28),"M19 36 C17 22 30 12 42 13 Q46 8 50 13 Q61 11 70 24 C56 16 33 15 19 36Z");
            V.Oval(d,Paint.Mix(fur,bib,.18),46,48,28,12);
        }else V.Shape(d,fur,"M46 7 C23 7 12 24 14 44 Q16 56 37 61 Q46 67 55 61 Q76 56 78 44 C80 24 69 7 46 7Z");
        if(pied){
            if(kind==3){
                V.Shape(d,mark,"M74 28 Q83 50 66 50 Q50 45 55 34 Q63 20 74 28Z");V.Oval(d,mark,32,19,7,6);
            }else{
                V.Shape(d,mark,"M44 7 C27 7 12 19 14 43 Q23 55 34 46 Q43 43 41 31 Q38 18 44 7Z M50 7 Q72 9 77 32 Q70 48 59 40 Q51 36 53 27 Q55 15 50 7Z");
            }
        }
        V.Oval(d,kind==0?Paint.Mix(fur,bib,.7):bib,46,52,kind==0?14.5:16,kind==0?8:10);
        for(int m=-1;m<=1;m+=2){
            double x=46+m*15;
            if(Blink||LifeBlink46){
                d.DrawGeometry(null,new Pen(Paint.B(kind==0?bib:ink),2.4),new PathGeometry(new[]{new PathFigure(new Point(x-6,39),new PathSegment[]{new QuadraticBezierSegment(new Point(x,34),new Point(x+6,39),true)},false)}));
            }else{
                V.Oval(d,p.OwlEye,x,37,7.4,8.4);V.Oval(d,p.Hill,x,37,6.6,7.4);
                V.Oval(d,ink,x+Look*.72,36.4,5.6,6.6);
                V.Oval(d,"#FFFFFF",x-2.3+Look*.72,33.6,2.6,2.6);V.Oval(d,"#FFF2F0",x+2,39.4,1,1);
            }
            if(Angry)V.Line(d,ink,x-m*6,30,x+m*6,25,2.5);
            V.Oval(d,kind==0?Paint.Mix(fur,skin,.53):skin,46+m*21,46,5.7,2.7);
            for(int k=-1;k<=1;k++)V.Line(d,kind==0?Paint.Mix(fur,bib,.61):p.Dark,46+m*14,51+k*1.7,46+m*(39-Math.Abs(k)*4),51+6*k+(Twitch+Whisk46(m))*3,1.2);
        }
        d.DrawGeometry(null,new Pen(Paint.B(ink),1.6),Geometry.Parse("M46 51 L46 54 Q43 58 40 54 M46 54 Q49 58 52 54"));
        V.Oval(d,skin,46,49+Twitch,kind==0?4.4:5.1,kind==0?3.4:3.9);V.Oval(d,"#FFF0E8",44,48+Twitch,1.7,1.1);
        if(ActivePose)d.Pop();
    }
    void MouseSnack(DrawingContext d){
        d.PushTransform(new TranslateTransform(46,60-2*Twitch+(1-power)*9));
        d.PushTransform(new RotateTransform(5*Beat));
        V.Shape(d,"#FFB038","M-10 -2 L7 -8 Q6 -3 10 -4 L10 6 -10 6Z");
        V.Shape(d,"#FFDE74","M-10 -2 L7 -8 9 -2Z");
        V.Oval(d,"#D87A34",4,1,2,2);V.Oval(d,"#D87A34",-5,3,1.4,1.4);d.Pop();d.Pop();
    }
}
}
