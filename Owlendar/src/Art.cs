using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
namespace OwlStudio {
public class Paint {
    public string Base,Panel,Hover,Ink,Sub,Dim,Line,Accent,Coral,Sky,Hill,Peak,Face,Light,Dark,Gold;
    public string OwlEye="#242746",OwlPupil="#242746",OwlBeak="#F0AD64";
    public bool Night;
    public static Color C(string value){return (Color)ColorConverter.ConvertFromString(value);}
    public static SolidColorBrush B(string value){var a=new SolidColorBrush(C(value));a.Freeze();return a;}
    public static string Mix(string a,string b,double t){
        Color x=C(a),y=C(b);
        return string.Format("#{0:X2}{1:X2}{2:X2}",(byte)Math.Round(x.R+(y.R-x.R)*t),(byte)Math.Round(x.G+(y.G-x.G)*t),(byte)Math.Round(x.B+(y.B-x.B)*t));
    }
    public string Tint(string col,double f){return Mix(Panel,col,f);}
    public Paint(Options o) {
        string[] pal={
            "#111622 #191F2F #262E44 #F1F4FF #B3BDD5 #909DBB #2B3348 #A5B4FF #F29D99 #313A65 #414C77 #252D4C #BEC8FB #F7F3F1 #555F9E #FFDA91",
            "#F4F6FC #FFFFFF #E9EEFA #202C47 #536581 #687997 #E1E6F0 #4A61D4 #C15B63 #D8E7FF #B4CBF0 #D2DCF4 #A8BEF4 #FFFCF3 #455A9C #F5B85F",
            "#F1F7F5 #FCFFFE #E3F1EC #1A3939 #476B67 #607F79 #DBEAE4 #17786D #BD5758 #C8EDDF #93CFBE #BEE3D5 #8ACBB6 #FFFCF0 #32695F #F1AD58",
            "#211A2D #2B233A #3C324F #FCF3FF #D4BDDF #B199C2 #443552 #D7ACFC #F9A4B7 #633E6C #724D78 #472F55 #E5B6D5 #FFF4E5 #804E81 #FFD5A1"};
        Night=o.Theme==0||o.Theme==3;
        var p=pal[o.Theme].Split(' ');
        Base=p[0];Panel=p[1];Hover=p[2];Ink=p[3];Sub=p[4];Dim=p[5];Line=p[6];Accent=p[7];Coral=p[8];Sky=p[9];Hill=p[10];Peak=p[11];Face=p[12];Light=p[13];Dark=p[14];Gold=p[15];
        if(Book.ColorOK(o.Accent))Accent=o.Accent;
        if((Night&&Lum(Accent)<.48)||(!Night&&Lum(Accent)>.58))Accent=Mix(Accent,Ink,.49);
    }
    public static double Lum(string c){var v=C(c);return (.24*v.R+.68*v.G+.08*v.B)/255;}
    public static string On(string c){return Lum(c)>.61?"#161B32":"#FFFFFF";}
}
public class SkyScene : FrameworkElement {
    Paint p; bool logo,hideBird;
    public SkyScene(Paint p,bool icon=false,bool hide=false){hideBird=hide;this.p=p;logo=icon;IsHitTestVisible=false;ClipToBounds=true;}
    public static void Shape(DrawingContext d,string c,string s){d.DrawGeometry(Paint.B(c),null,Geometry.Parse(s));}
    public static void Oval(DrawingContext d,string c,double x,double y,double w,double h){
        d.DrawEllipse(Paint.B(c),null,new Point(x,y),w,h);}
    public static void Line(DrawingContext d,string c,double x,double y,double u,double v,double w){
        var pen=new Pen(Paint.B(c),w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
        d.DrawLine(pen,new Point(x,y),new Point(u,v));}
    static void Star(DrawingContext d,string c,double x,double y,double z){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(z,z));
        Shape(d,c,"M0,-5 Q0.6,-0.7 4,0 Q0.6,0.4 0,5 Q-0.6,0.5 -4,0 Q-0.6,-0.7 0,-5 Z");d.Pop();d.Pop();}
    public static void Owl(DrawingContext d,Paint p,bool blink=false,double look=0,bool mad=false,double motion=-1,double beat=0,double dip=0,double spread=0){
        Owl(d,p,blink,look,mad,motion,beat,dip,spread,null);
    }
    internal static void Owl(DrawingContext d,Paint p,bool blink,double look,bool mad,double motion,double beat,double dip,double spread,Bird rig){
        string night=p.OwlEye,head=p.Face,mask=p.Light,wing=p.Dark,foot=p.OwlBeak;
        if(dip>0)d.PushTransform(new MatrixTransform(1,0,0,1-.24*dip,0,20*dip));
        Shape(d,wing,"M16 24 Q9 10 13 3 Q25 5 33 11 Q46 8 59 11 Q67 5 79 3 Q82 11 76 24 C92 48 76 83 47 84 C14 84 0 50 16 24Z");
        Shape(d,head,"M17 28 Q13 15 15 9 Q24 12 29 16 Q43 10 62 16 Q69 11 77 9 L74 29 Q83 46 73 65 Q64 81 46 81 Q24 81 17 62 Q10 49 17 28Z");
        Shape(d,mask,"M24 69 C24 41 67 40 68 69 Q60 82 46 82 Q31 82 24 69Z");
        if(motion>0||spread>0){
            foreach(int sign in new[]{1,-1}){
                d.PushTransform(new ScaleTransform(sign,1,46,44));
                if(spread>0)d.PushTransform(new ScaleTransform(.68,.85,19,47));
                double sweep=rig==null?0:rig.Wing46(sign);
                d.PushTransform(new RotateTransform(-78+(spread>0?spread*(94+40*beat):motion*(90+51*beat))+sweep,19,47));
                Shape(d,wing,"M22 41 C6 28 -20 33 -33 39 Q-32 46 -22 47 Q-29 52 -14 54 Q-18 60 -6 60 C6 60 16 55 22 50Z");
                Shape(d,head,"M14 41 Q-2 33 -27 40 Q-21 44 -9 43 Q-19 48 -3 49 Q-4 54 10 49Z");
                Shape(d,mask,"M-10 40 Q0 39 7 42 Q1 44 -10 40Z");
                d.Pop();d.Pop();if(spread>0)d.Pop();
            }
        }else Shape(d,wing,"M18 41 Q5 50 10 72 Q17 70 24 56 L28 48Z M73 41 Q88 52 81 72 Q71 68 66 54 L62 48Z");
        if(dip>0)d.Pop();
        bool face=rig!=null&&rig.UsesHead46;
        if(face)rig.FacePose(d);
        else if(dip>0)d.PushTransform(new MatrixTransform(1,0,0,1-.22*dip,0,31*dip));
        Shape(d,mask,"M46 27 C23 4 5 32 20 50 Q27 58 46 54 Q64 58 72 50 C87 32 68 4 46 27Z");
        foreach(double x in new[]{31.7,60.3}) {
            if(blink){Line(d,p.OwlPupil,x-7,39,x,41,2.7);Line(d,p.OwlPupil,x,41,x+7,39,2.7);continue;}
            Oval(d,night,x,38,11.7,12.3);Oval(d,p.Hill,x+0.3,39,9.8,10.7);
            Oval(d,p.OwlPupil,x+look,37,8.5,9.6);Oval(d,"#FFFFFF",x-2.9+look,33.7,3.35,3.4);Oval(d,mask,x+4.3+look,40,1.35,1.5);
            if(mad)Line(d,wing,x-10,x<46?23:31,x+10,x<46?31:23,4);
            Oval(d,"#F6ADA3",x+(x<40?-6.5:6.5),51,4.6,2.15);
        }
        Shape(d,foot,"M41 47 Q46 43 51 47 L46 54Z");
        Shape(d,mask,"M35 17 L40 18 L42 22Z M43 15 L49 15 L46 20Z M50 22 L52 18 L57 17Z");
        if(dip>0||face)d.Pop();
        if(dip<.25)foreach(int x in new[]{32,42,52}){
            Line(d,head,x,63,x+3,65,2.2);Line(d,head,x+3,65,x+6,63,2.2);
            if(x<50){Line(d,head,x+5,70,x+8,72,2.2);Line(d,head,x+8,72,x+11,70,2.2);}
        }
        foreach(int x in new[]{29,34,39,53,58,63}){
            double fold=rig==null||x<46?0:rig.LiftFoot46;
            Oval(d,foot,x-4*fold,81-4*Math.Max(0,motion)-13*fold,2.1,4-fold);
        }
    }
    protected override void OnRender(DrawingContext d){
        double w=ActualWidth,h=ActualHeight;if(h<1||w<1)return;
        if(logo){double sc=Math.Min(w,h)/92;d.PushTransform(new ScaleTransform(sc,sc));Owl(d,p);d.Pop();return;}
        d.PushTransform(new ScaleTransform(1,h/112));
        var sky=new LinearGradientBrush(Paint.C(p.Sky),Paint.C(p.Base),new Point(0,.5),new Point(1,.5));
        sky.GradientStops.Insert(1,new GradientStop(Paint.C(Paint.Mix(p.Sky,p.Base,.70)),.50));
        d.DrawRectangle(sky,null,new Rect(0,0,w,112));
        var r=new Random(16);
        string star=p.Night?"#DADFFC":"#FFFFFF";
        for(int i=0;i<75;i++){
            double x=r.NextDouble()*Math.Min(w,830),y=r.NextDouble()*105;
            if((x>104&&x<390&&y>37)||x>w-390)continue;
            d.PushOpacity(.28+r.NextDouble()*.58);double s=.5+r.NextDouble()*.88;Oval(d,star,x,y,s,s);d.Pop();
        }
        double moon=Math.Min(w-408,635);
        if(moon>412){
            var transparentGold=Paint.C(p.Gold);transparentGold.A=0;
            var glow=new RadialGradientBrush(Paint.C(p.Gold),transparentGold);
            d.PushOpacity(.13);d.DrawEllipse(glow,null,new Point(moon,46),57,57);d.Pop();
            d.PushTransform(new TranslateTransform(moon,46));d.PushTransform(new ScaleTransform(h/112,1));
            if(p.Night)Shape(d,p.Gold,"M4,-14 A16,16 0 1 0 15,9 A16,16 0 0 1 4,-14Z");
            else Oval(d,p.Gold,0,0,14,14);
            d.Pop();d.Pop();Star(d,star,moon+20,33,.72);Star(d,star,moon-41,61,.65);
            d.PushOpacity(.5);Line(d,star,moon-118,39,moon-75,23,1);
            d.Pop();Star(d,star,moon-118,39,.72);
        }
        d.PushTransform(new ScaleTransform(Math.Min(1.32,w/980),1));
        Shape(d,p.Hill,"M0 72 Q47 40 101 80 Q143 95 192 93 Q278 89 349 107 Q428 103 478 88 Q538 66 580 85 Q610 97 653 76 Q708 47 765 86 L895 112 H0Z");
        Shape(d,p.Peak,"M0 84 Q45 54 114 94 Q166 109 235 107 Q326 90 411 101 Q498 124 557 93 Q611 62 676 90 Q748 112 816 78 L922 112 H0Z");
        Shape(d,p.Base,"M0 95 Q44 71 126 99 Q166 109 267 107 Q322 102 401 109 Q513 119 614 96 Q692 72 761 97 L970 112 H0Z");
        for(int i=0;i<43;i++){
            double x=455+r.NextDouble()*315,scale=.23+r.NextDouble()*.76;
            d.PushTransform(new TranslateTransform(x,110-19*Math.Exp(-Math.Pow((x-679)/66,2))));
            d.PushTransform(new ScaleTransform(scale,scale));
            Shape(d,p.Base,"M0 -29 L-5 -18 L-2 -19 L-8 -10 L-4 -12 L-10 -1 H-1 V6 H1 V-1 H10 L4 -12 L8 -10 L2 -19 L5 -18Z");d.Pop();d.Pop();
        }
        d.Pop();
        var clear=Paint.C(p.Base);clear.A=0;
        var veil=new LinearGradientBrush(clear,Paint.C(p.Base),0);
        veil.GradientStops.Add(new GradientStop(clear,w<300?.55:Math.Min(.84,Math.Max(.12,(w-420)/w))));
        veil.GradientStops.Add(new GradientStop(Paint.C(p.Base),w<300?1:(w-225)/w));
        d.DrawRectangle(veil,null,new Rect(0,0,w,112));
        Shape(d,p.Dark,"M0 96 Q50 83 102 96 L83 97 Q47 91 0 103Z M21 94 L4 83 L27 90Z");
        Star(d,p.Gold,18,49,.93); Star(d,star,98,64,.86); Star(d,p.Gold,85,27,.62);
        if(hideBird){d.Pop();return;}
        d.PushTransform(new TranslateTransform(58-36*h/112,28));d.PushTransform(new ScaleTransform(.79*h/112,.79));Owl(d,p);d.Pop();d.Pop();d.Pop();
    }
}
}
