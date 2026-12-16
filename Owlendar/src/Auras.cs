using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    public double FxPhase;
    static void Stroke(DrawingContext d,string color,double width,string path){
        d.DrawGeometry(null,new Pen(Paint.B(color),width){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round},Geometry.Parse(path));
    }
    static void Atom(DrawingContext d,double x,double y,double r,string c,double phase){
        for(int i=0;i<3;i++){
            d.PushTransform(new RotateTransform(i*60+phase*18,x,y));
            d.DrawEllipse(null,new Pen(Paint.B(c),r*.12),new Point(x,y),r,r*.38);
            if(i==0)V.Oval(d,"#FFCF65",x+r,y,r*.2,r*.2);d.Pop();
        }
        V.Oval(d,"#FFE894",x,y,r*.28,r*.28);
    }
    static void Lantern(DrawingContext d,double x,double y,double size){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(size,size));
        V.Line(d,"#FFD578",0,-11,0,12,2.5);V.Oval(d,"#FF6A61",0,0,8,7);
        V.Oval(d,"#FFB04A",0,0,4,7);V.Line(d,"#FFE183",-4,-7,4,-7,2);
        V.Line(d,"#FFE183",-4,7,4,7,2);d.Pop();d.Pop();
    }
    static void NoteMark(DrawingContext d,double x,double y,string c){
        V.Oval(d,c,x-2,y+4,4,3);V.Line(d,c,x+1,y+4,x+1,y-7,2.5);
        V.Line(d,c,x+1,y-7,x+6,y-4,2.5);
    }
    void FestivalAura(DrawingContext d,int effect,int amount=0,double phase=0,bool front=false){
        double a=amount==0?FxPhase+Cycle:phase;
        int n=amount==0?4:amount;
        string gold="#FFD579";
        for(int i=0;i<n;i++){
            double side=i%2==0?-1:1,s=a+i*1.65,q=(a/(2*Math.PI)+i/(double)n)%1;
            double x=46+side*(42+2.4*Math.Cos(s)),y=(amount==0?(i<2?10:58):8+(i/2)*60.0/Math.Max(1,(n-1)/2))+6*Math.Sin(s);
            double r=i==0||i==3?1:.73;
            if(effect==50){
                if(i==0&&!front){
                    d.PushTransform(new RotateTransform(-31,46,37));
                    d.DrawEllipse(null,new Pen(Paint.B("#9FADFF"),1.8),new Point(46,37),55,31);
                    d.Pop();
                }
                Shine(d,x,y,6*r,i%2==0?gold:"#9FADFF");V.Oval(d,"#9FADFF",x,y+12,1.9,1.9);
            }else if(effect==51){
                if(i==0||i==3)Atom(d,x-side*1.5,y,10,"#81CFD7",s);
                else Shine(d,x,y,r*6,"#81CFD7");
            }else if(effect==52){
                double yy=81-89*((q*2+i*.07)%1);
                d.DrawEllipse(Paint.B("#4055BDF2"),new Pen(Paint.B("#9BDEFF"),1.5),new Point(x,yy),7*r,7*r);
                V.Oval(d,"#FFFCFA",x-2*r,yy-3*r,1.8,1.6);
                V.Oval(d,"#EAB2FE",x+5,yy+12,2.8,2.8);
            }else if(effect==53){
                Flower(d,x,y,r*7,"#FFACCE");V.Oval(d,"#FFDAE9",x+3,82-90*q,2.5,3.3);
            }else if(effect==54){
                d.PushTransform(new RotateTransform(13*Math.Cos(s),x,y));NoteMark(d,x,y,i==0||i==3?"#FEA1C1":"#93CCFF");d.Pop();
            }else if(effect==55){
                double yy=83*q-4,xx=x+6-12*q;
                V.Line(d,"#FFDB83",xx+10,yy-12,xx,yy,1.8);Shine(d,xx,yy,r*5,"#FFDB83");
            }else if(effect==56){
                for(int j=0;j<3;j++){
                    double yy=89*((q+j*.31)%1)-6,xx=x+j*3-3;
                    d.PushTransform(new RotateTransform(s*65+j*31,xx,yy));
                    V.Line(d,j==0?"#FFAA73":j==1?"#FF87A3":"#6AE1EE",xx,yy,xx,yy+5,3.6);d.Pop();
                }
            }else if(effect==57){
                d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(Math.Cos(s)*28));
                V.Shape(d,"#93D5AC","M0 3 Q-11 1 -8 -10 Q-1 -6 0 3Z M0 3 Q2 -7 9 -6 Q7 1 0 3Z");
                V.Line(d,"#5EAB8B",0,3,1,9,1.6);d.Pop();d.Pop();
            }else if(effect==58){
                d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(-side*r,r));
                V.Shape(d,"#FF9877","M-3 0 L-9 -5 -9 5Z");V.Oval(d,"#FF9877",1,0,6.6,4.9);
                V.Line(d,"#FFECBC",0,-3,0,3,2);V.Oval(d,"#432942",4,-1,1,1);d.Pop();d.Pop();
            }else if(effect==59){
                V.Oval(d,"#FFBC5D",x,y,7*r,7*r);V.Oval(d,"#FFF6CB",x,y,5.4*r,5.4*r);
                V.Oval(d,"#FFBC5D",x,y,4.6*r,4.6*r);
                for(int j=0;j<6;j++)V.Line(d,"#FFF6CB",x,y,x+5*r*Math.Cos(s+j*1.047),y+5*r*Math.Sin(s+j*1.047),.9);
            }else if(effect==60){
                d.PushTransform(new ScaleTransform(.75+.23*Math.Cos(4*s),1,x,y));
                Butterfly(d,x,y,.56*r);d.Pop();Shine(d,x,y+12,2.4,"#96B4FF");
            }else if(effect==61){
                Lantern(d,x,y,.91*r);
            }else if(effect==70){
                double u=(q*1.5)%1;
                d.PushOpacity(.36+.64*Math.Sin(Math.PI*u));
                for(int j=0;j<9;j++){
                    double b=j*Math.PI*2/9,dx=Math.Cos(b),dy=Math.Sin(b);
                    V.Line(d,j%2==0?gold:"#FF8877",x+dx*6*u,y+dy*6*u,x+dx*(5+6*u),y+dy*(5+6*u),1.9);
                }
                d.Pop();Shine(d,x,y,2.4,gold);
            }
        }
    }
}
}
