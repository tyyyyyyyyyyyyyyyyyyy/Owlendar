using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    public int Coat=-1;
    public string Stripe="";
    public static bool IsTiger(int c){return c==0||c==6||c==9;}
    void Hamster(DrawingContext d){
        var p=Palette;string fur=p.Face,skin=p.OwlBeak,bib=p.Light,stripe=p.Dark,ink=p.OwlPupil;
        V.Oval(d,stripe,46,61,36,25);
        V.Oval(d,fur,46,59,35,26);
        V.Oval(d,bib,46,65,24,20);
        foreach(int mirror in new[]{1,-1}){
            d.PushTransform(new ScaleTransform(mirror,1,46,38));
            if(!Animated)V.Oval(d,skin,27,83,8,4);
            else{
                double step=mirror*Beat*Motion;
                double lift=Motion*Math.Max(0,mirror*Math.Cos(Cycle));
                double x=27-7*step,y=82-7*lift+Bounce;
                d.PushTransform(new RotateTransform(step*23,x,y));
                V.Oval(d,stripe,x,y+.4,9,5.3);
                V.Oval(d,skin,x,y,8.6,5.1);
                V.Oval(d,"#FFD7C2",x-2,y-1,4.7,2.5);
                V.Line(d,"#DA7A68",x-4,y+1,x-3,y+3,1.1);
                d.Pop();
            }
            d.Pop();
        }
        if(ActivePose)FacePose(d);
        foreach(int mirror in new[]{1,-1}){
            d.PushTransform(new ScaleTransform(mirror,1,46,38));
            d.PushTransform(new RotateTransform(Ear46(mirror),25,25));
            V.Oval(d,stripe,19,16,14,15);V.Oval(d,fur,19,16,13,14);
            V.Oval(d,skin,19,16,9,10);
            d.Pop();d.Pop();
        }
        V.Oval(d,fur,46,36,37,32);
        V.Oval(d,fur,46,45,42,24);
        V.Oval(d,bib,46,54,37,17);
        string markings=Book.ColorOK(Stripe)?Stripe:stripe;
        if(IsTiger(Coat)){
            V.Shape(d,markings,"M40 5 Q46 3 52 5 Q51 16 46 21 Q41 15 40 5Z M29 8 L36 5 L37 18Z M63 8 L56 5 L55 18Z");
        }else if(Coat==2||Coat==4||Coat==7){
            V.Shape(d,bib,"M46 6 Q58 20 51 29 L60 49 H32 L41 29 Q34 20 46 6Z");
        }

        foreach(int mirror in new[]{1,-1}){
            d.PushTransform(new ScaleTransform(mirror,1,46,38));
            if(IsTiger(Coat))V.Shape(d,markings,"M9 31 L20 34 8 37Z M6 39 L17 42 4 46Z");
            double puff=Cheek46(mirror);
            V.Oval(d,bib,23-3*puff,51,18+3*puff,13+3.5*puff);
            V.Oval(d,"#FFA398",19-4*puff,50,6+puff,3+.5*puff);
            V.Oval(d,bib,39,47,10,8);
            if(Blink||LifeBlink46)V.Line(d,ink,24,39,35,39,2.8);
            else {
                V.Oval(d,p.OwlEye,30,37,7.5,8.9);
                V.Oval(d,p.Hill,30,37,6.9,8.1);
                V.Oval(d,ink,30+Look*mirror,36,5.9,7);
                V.Oval(d,"#FFFFFF",28,33,2.5,2.5);
                V.Oval(d,"#FFFFFF",33,39,1,1);
            }
            if(Angry)V.Line(d,ink,24,25,36,30,2.6);
            double whisk=Twitch+Whisk46(mirror);
            V.Line(d,stripe,17-3*puff,52,1-4*puff,49+whisk*4,1.1);V.Line(d,stripe,17-3*puff,55,2-4*puff,58+whisk*3,1.1);
            d.Pop();
        }
        d.PushTransform(new ScaleTransform(1+.18*Twitch,1+.22*Twitch,46,46));
        V.Shape(d,skin,"M41 43 Q46 40 51 43 Q48 49 46 49 Q44 49 41 43Z");
        d.Pop();
        d.DrawGeometry(null,new Pen(Paint.B(ink),1.45),Geometry.Parse("M46 48 V51 Q42 56 39 51 M46 51 Q50 56 53 51"));
        if(ActivePose)d.Pop();
    }
    void Extras(DrawingContext d,int item){
        switch(item){
            case 7:
                V.Shape(d,"#BB4F44","M23 58 Q46 66 69 58 L68 66 Q46 74 24 66Z M55 65 L65 63 72 79 62 82Z");
                V.Line(d,"#FAD0A3",61,73,68,71,2);break;
            case 8:
                V.Oval(d,"#974449",46,6,28,8);V.Oval(d,"#C85856",48,3,23,9);
                V.Line(d,"#7C3438",48,-5,52,-10,4);V.Oval(d,"#FFCE83",63,6,3,3);break;
            case 9:
                for(int j=0;j<6;j++)V.Oval(d,"#FFCACF",69+8*Math.Cos(j*Math.PI/3),15+8*Math.Sin(j*Math.PI/3),5,5);
                V.Oval(d,"#FFB345",69,15,5,5);break;
            case 10:
                d.PushTransform(new TranslateTransform(Dress[1]==0?0:19,Dress[1]==0?0:4));
                V.Line(d,"#608F53",46,8,47,-4,3);V.Shape(d,"#83BD72","M47 0 Q29 1 30 -12 Q45 -13 47 0Z M47 0 Q54 -15 67 -10 Q65 0 47 0Z");d.Pop();break;
            case 11:
                V.Shape(d,"#35688F","M25 58 L46 68 67 58 59 72 46 76 33 72Z");
                V.Shape(d,"#FFDE8A","M46 62 L49 67 55 68 50 72 52 78 46 75 40 78 42 72 37 68 43 67Z");break;
        }
    }
}
}
