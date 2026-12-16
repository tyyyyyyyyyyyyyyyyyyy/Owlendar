using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
// Coordinates are in the pet's 104-unit drawing space. Only the elbow curve
// changes length. The paw, fingertips and the feather tips keep their shape.
static class Limb47 {
    static void Fill(DrawingContext d,string fill,string line,double width,Geometry shape){
        d.DrawGeometry(Paint.B(fill),new Pen(Paint.B(line),width){LineJoin=PenLineJoin.Round},shape);
    }
    static readonly Geometry Fingers=Geometry.Parse("M-4.2 -3.4 C-2.3 -4.65 .3 -4.75 2.1 -3.8 Q4.7 -3 4.1 -1.45 Q5.8 -.2 4.1 1.45 Q4.35 3.4 1.2 4 C-1.4 4.55 -4.8 3.2 -5 1 Q-5.5 -1.8 -4.2 -3.4Z");
    static readonly Geometry Wing=Geometry.Parse("M-3 -2 C1 -8 10 -9 18 -5 Q22 -3 17 -.9 Q21 1 15 3 Q16 6 9 6 Q-1 6 -3 -2Z");
    public static void WingTip(DrawingContext d,Paint p,double x,double y,double tx,double ty,double flip){
        double len=Math.Min(30,Math.Sqrt((tx-x)*(tx-x)+(ty-y)*(ty-y)));
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(Math.Atan2(ty-y,tx-x)*180/Math.PI));
        d.PushTransform(new ScaleTransform(Math.Max(.55,len/19.5),flip));
        Fill(d,p.Face,p.Dark,1.05,Wing);
        V.Shape(d,Paint.Mix(p.Face,p.Dark,.33),"M-2 0 Q6 4 13 0 Q16 0 18 -1 Q21 1 14 3 Q15 6 9 5 Q0 5 -2 0Z");
        V.Shape(d,Paint.Mix(p.Face,p.Light,.55),"M1 -3 Q7 -8 15 -5 Q8 -5 4 -2Z M7 -2 Q11 -4 14 -2 Q11 -2 9 0Z");
        d.Pop();d.Pop();d.Pop();
    }
    public static void Curl(DrawingContext d,Paint p,bool mouse,double sx,double sy,double x,double y,double bend){
        double dx=x-sx,dy=y-sy,L=Math.Sqrt(dx*dx+dy*dy);
        if(L<3)return;
        double r=mouse?3.88:4.64,arc=Math.Min(4.4,L*.32)*bend;
        var geo=new StreamGeometry();
        using(var b=geo.Open()){
            b.BeginFigure(new Point(0,-r*.88),true,true);
            b.BezierTo(new Point(L*.2,-r*1.42+arc),new Point(L*.63,-r*1.14+arc),new Point(L,-r*.64),true,true);
            b.QuadraticBezierTo(new Point(L+2,0),new Point(L,r*.64),true,true);
            b.BezierTo(new Point(L*.68,r*1.17+arc),new Point(L*.1,r*1.45+arc),new Point(0,r*.89),true,true);
            b.QuadraticBezierTo(new Point(-6.0,0),new Point(-1,-r*.66),true,true);
        }
        d.PushTransform(new TranslateTransform(sx,sy));
        d.PushTransform(new RotateTransform(Math.Atan2(dy,dx)*180/Math.PI));
        string line=Paint.Mix(p.Face,p.Dark,.52),glow=Paint.Mix(p.Face,p.Light,.54);
        var gradient=new LinearGradientBrush(Paint.C(glow),Paint.C(p.Face),new Point(.97,.2),new Point(.09,.8));
        d.DrawGeometry(gradient,new Pen(Paint.B(line),.82),geo);
        if(L>8)V.Oval(d,glow,L*.56,arc*.8-r*.39,Math.Min(2.8,L*.19),.88);
        d.Pop();d.Pop();
    }
    public static void Mitten(DrawingContext d,Paint p,bool mouse,double x,double y,double angle,double size){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(angle));
        double s=(mouse?.89:1)*size;d.PushTransform(new ScaleTransform(s,s));
        string fur=Paint.Mix(p.Light,"#FFF7E9",mouse?.76:.42);
        string shell=Paint.Mix(fur,p.OwlBeak,.19),edge=Paint.Mix(p.OwlBeak,p.Dark,.30);
        Fill(d,shell,edge,.88,Fingers);
        V.Oval(d,fur,-1.4,-.48,2.9,2.61);
        V.Oval(d,"#FFFBF3",-.4,-2.1,1.35,.63);
        string shade=Paint.Mix(edge,shell,.4);
        V.Line(d,shade,4.05,-1.38,2.6,-1,.65);V.Line(d,shade,4.05,1.35,2.7,1.1,.65);
        d.Pop();d.Pop();d.Pop();
    }
}
partial class Bird {
    void SoftPaws47(DrawingContext d){
        foreach(int m in new[]{1,-1}){
            if(!VisitShowPaw462(m))continue;
            double swing=m*Beat*Motion,x=46-m*(14+4*swing+3*Motion),y=69+6*swing-4*Dip;
            AdjustPaw(m,ref x,ref y);
            bool rub=Trick==2||Trick==15&&!RodentMouse;
            bool lift=Trick==20||Trick==21&&m>0||Trick==3&&m<0;
            if(rub){
                double u=Cycle*(Trick==2?3:4)+m*.84;
                x=46-m*(14+power*((RodentMouse?5:8)+2.85*Math.Sin(u)));
                y=69-power*(17.3+3.5*Math.Cos(u));
            }else if(Trick==3&&lift){
                double reach=.52+.48*Math.Sin(3*Cycle);
                x=46-m*(14+power*((RodentMouse?19:23)+3.1*reach));
                y=69-power*(15.1+6.5*reach+1.35*m*Math.Sin(Cycle));
            }else if(Trick==8||Trick==9||Trick==11){
                y=Math.Max(47,y);
            }
            // For face washes the elbows stay tucked beneath the cheeks.
            double start=RodentMouse?19:22;
            if(lift)start+=power*(RodentMouse?7:9);
            if(rub)start+=power*3;
            double bx=46-m*start,by=69-Math.Min(1,Math.Max(0,(69-y)/16))*5.4;
            double dx=x-bx,dy=y-by,dist=Math.Sqrt(dx*dx+dy*dy);
            if(dist>13.6){bx=x-13.6*dx/dist;by=y-13.6*dy/dist;}
            double angle=Math.Atan2(dy,dx)*180/Math.PI;
            if(dist<4){double home=m>0?-18:198;angle=home+Smooth(dist/4)*((angle-home+540)%360-180);}
            Limb47.Curl(d,Palette,RodentMouse,bx,by,x,y,m*(lift?-1:1));
            Limb47.Mitten(d,Palette,RodentMouse,x,y,angle, .94+.055*power*(lift||rub?1:0));
        }
    }
}
}
