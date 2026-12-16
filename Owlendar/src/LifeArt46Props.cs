using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;

namespace OwlStudio {
partial class Bird {
    const string Night46="#374264",Blue46="#6289BB",Ice46="#C2ECF4",Cream46="#FFF6D8",
        Honey46="#FFCA67",Rose46="#F48487",Mint46="#55AF9D",Cloud46="#FFFDF5";
    // The same artwork serves the desktop, the wardrobe and visitors. Props are
    // rendered inside the body transform and underneath the front paws.
    void LifeProps46(DrawingContext d){
        if(Weather46Props(d)){if(Coat<0&&Trick!=20)OwlContact46(d);return;}
        if(Trick<=19){
            if(RodentMouse)MousePlay46(d);
            else if(Coat>=0)HamsterPlay46(d);
            else OwlPlay46(d);
        }else if(Trick>=26&&Trick<=30)Science46(d);
        else if(Trick>=31)Daydream46(d);
        else DayPlay46(d);
        if(Coat<0&&Trick>=18&&Trick!=19&&Trick!=20)OwlContact46(d);
    }
    void OwlContact46(DrawingContext d){
        for(int m=-1;m<=1;m+=2){
            if(Trick==21&&m<0)continue;
            double x=46-17*m,y=66;
            Contact46(m,ref x,ref y);
            Limb47.WingTip(d,Palette,46-26*m,58,x,y,m);
        }
    }
    void OwlPlay46(DrawingContext d){
        switch(Trick){
            case 14:
                // Wing folds over the bib, tips brushing the beak from below.
                d.PushTransform(new TranslateTransform(0,11));
                d.PushTransform(new RotateTransform(-2.5+7*Game46,17,59));
                V.Shape(d,Palette.Dark,"M11 60 C14 77 36 74 43 60 Q47 55 41 56 Q47 50 41 48 Q23 46 11 60Z");
                V.Shape(d,Palette.Face,"M14 59 Q22 49 40 50 Q34 56 31 56 L40 55 Q32 63 25 62 L33 63 Q21 70 14 59Z");
                V.Shape(d,Palette.Light,"M21 57 Q25 53 32 53 Q27 57 21 57Z");d.Pop();d.Pop();
                d.PushTransform(new TranslateTransform(13+4*Math.Cos(Cycle),47-15*Progress));
                d.PushTransform(new RotateTransform(19+16*Beat));
                V.Shape(d,Cream46,"M0 5 Q-11 -6 1 -12 Q6 -2 0 5Z");V.Line(d,Honey46,-1,-6,0,7,1.2);
                d.Pop();d.Pop();break;
            case 15:
                d.PushTransform(new TranslateTransform(-3,2*Game46));
                V.Oval(d,Palette.OwlBeak,58,68,7,4);
                for(int i=0;i<3;i++)V.Oval(d,Honey46,53+i*4.6,66.5,2.3,3.3);
                d.Pop();
                V.Shape(d,Mint46,"M31 85 Q17 86 13 79 Q25 76 31 85Z");
                V.Line(d,Palette.Dark,29,84,20,81,1.2);break;
            case 16:
                d.PushTransform(new TranslateTransform(0,4*Beat));
                Stroke(d,Cream46,1.7,"M9 21 Q-2 25 -3 13 M84 21 Q94 22 96 13");
                Stroke(d,Honey46,1.4,"M3 29 Q-4 29 -8 24 M86 28 Q95 31 100 23");
                d.Pop();break;
            case 17:
                d.PushTransform(new TranslateTransform(81+3*Game46,8-3*Math.Cos(Cycle)));
                d.PushTransform(new RotateTransform(15*Math.Sin(Cycle)));
                Stroke(d,Honey46,3.1,"M-5 -3 C-5 -12 8 -11 6 -4 Q6 -1 2 1 Q0 2 0 5");
                V.Oval(d,Honey46,0,10,1.9,1.9);d.Pop();d.Pop();break;
            case 18:
                d.PushTransform(new TranslateTransform(45,68+Game46));
                d.PushTransform(new RotateTransform(4*Math.Sin(Cycle)));
                V.Shape(d,"#563C58","M-17 -12 Q-17 -15 -13 -15 H13 L17 -10 V13 H-13 Q-17 13 -17 10Z");
                V.Shape(d,Cream46,"M-13 -14 H13 L16 -11 H-13 Q-16 -12 -13 -14Z");
                V.Shape(d,"#90618B","M-12 -10 H17 V11 H-12Z");
                V.Line(d,Honey46,-10,-6,14,-6,1.1);V.Line(d,Honey46,-10,8,14,8,1.1);
                V.Shape(d,Rose46,"M8 -13 V0 L11 -2 14 0 V-13Z");Shine(d,0,1,4.5,Honey46);
                d.Pop();d.Pop();break;
            case 19:
                FacePose(d);
                d.PushTransform(new RotateTransform(5*Math.Sin(2*Cycle),46,11));
                V.Shape(d,"#555784","M16 13 Q21 -7 43 -8 Q72 -11 81 14 Q75 8 64 8 L67 14Z");
                V.Shape(d,"#8388C7","M18 12 Q32 -10 55 -5 Q45 -2 65 12Z");
                V.Shape(d,Ice46,"M15 10 Q43 3 68 9 Q75 12 69 17 Q43 11 17 17 Q11 15 15 10Z");
                V.Oval(d,Cream46,81,14+1.3*Game46,5.8,5.4);Shine(d,42,2,4,Honey46);
                d.Pop();d.Pop();SleepInk46(d);break;
        }
    }
    void SleepInk46(DrawingContext d){
        for(int i=0;i<2;i++){
            double u=(Progress*1.0+i*.5)%1;
            d.PushOpacity(.82*Math.Sin(u*Math.PI));
            d.PushTransform(new TranslateTransform(80+7*u,30-24*u));
            d.PushTransform(new ScaleTransform(.62+u*.45,.62+u*.45));
            Stroke(d,Ice46,2.2,"M-4 -4 H4 L-4 4 H4");d.Pop();d.Pop();d.Pop();
        }
    }
    void HamsterPlay46(DrawingContext d){
        switch(Trick){
            case 14:
                for(int m=-1;m<=1;m+=2){
                    d.PushTransform(new ScaleTransform(m,1,46,45));
                    d.PushTransform(new TranslateTransform(-2*Cheek46(m),0));
                    Stroke(d,Honey46,1.9,"M3 40 L-1 37 M1 45 H-4 M4 61 L0 65");
                    d.Pop();d.Pop();
                }break;
            case 15:
                for(int j=0;j<8;j++){
                    double u=(Progress*2+j*.23)%1,x=(j%2==0?18:74)+5*Math.Cos(j+Cycle),y=55-37*u;
                    double r=(j%3==0?4.2:3.2)*(.84+.16*Math.Sin(Cycle+j));
                    d.PushOpacity(Math.Sin(Math.PI*u));
                    d.DrawEllipse(Paint.B("#7F8FEFEF"),new Pen(Paint.B(Ice46),1.2),new Point(x,y),r,r);
                    V.Oval(d,Cloud46,x-1.2,y-1.5,1,.85);d.Pop();
                }break;
            case 16:SunSeed46(d,46,Seed46,1.35,7*Game46);break;
            case 17:
                V.Oval(d,"#424A3242",46,84,44,4);
                V.Line(d,Honey46,9,70,4,68,1.8);V.Line(d,Honey46,83,70,89,68,1.8);
                SleepInk46(d);break;
            case 18:
                d.PushTransform(new RotateTransform(-18-27*Math.Sin(Cycle),46,43));
                Stroke(d,Honey46,2,"M6 65 Q-4 44 7 26 M80 74 Q88 65 89 56");
                Stroke(d,Cream46,1.5,"M7 16 Q15 6 27 5 M83 28 Q90 36 89 45");
                d.Pop();break;
            case 19:
                d.PushTransform(new TranslateTransform(0,Nap46));
                V.Shape(d,"#616795","M13 61 Q23 54 46 61 Q68 54 78 61 L81 81 Q60 89 44 84 Q28 90 10 80Z");
                V.Shape(d,"#8E9BD4","M15 61 Q28 58 46 64 Q70 57 76 62 L79 79 Q65 85 45 82 Q28 85 13 79Z");
                Stroke(d,"#BCCBEA",1.4,"M20 64 L36 81 M36 63 L54 81 M55 62 L71 79 M72 64 L56 81 M55 64 L38 81 M38 64 L22 81");
                V.Shape(d,Ice46,"M13 58 Q24 53 46 58 Q70 52 78 58 V64 Q65 60 46 65 Q25 60 13 64Z");
                Shine(d,46,73,5,Honey46);d.Pop();SleepInk46(d);break;
        }
    }
    void SunSeed46(DrawingContext d,double x,double y,double size,double angle){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(angle));
        d.PushTransform(new ScaleTransform(size,size));
        V.Shape(d,"#493448","M0 -11 Q16 1 6 10 Q0 15 -6 10 Q-16 1 0 -11Z");
        V.Shape(d,"#A67351","M0 -10 Q-6 4 -2 11 Q-12 6 0 -10Z");
        V.Shape(d,"#F9D098","M1 -9 Q7 2 3 10 Q-1 14 -1 5 Q3 0 1 -9Z");
        V.Line(d,Cream46,-5,2,-4,6,1.1);d.Pop();d.Pop();d.Pop();
    }
    void Specs46(DrawingContext d,bool lab){
        if(Dress[2]!=0&&Dress[2]!=5&&!lab)return;
        FacePose(d);d.PushTransform(new TranslateTransform(0,Trick==15?Glass46:0));
        string edge=lab?"#479FA9":Night46;
        if(lab){
            V.Shape(d,"#477DDCEB","M13 29 Q25 26 41 29 Q46 31 51 29 Q66 26 79 29 L77 43 Q68 54 51 46 L46 42 L41 46 Q25 54 15 43Z");
            Stroke(d,edge,2.1,"M13 29 Q25 26 41 29 Q46 31 51 29 Q66 26 79 29 L77 43 Q68 54 51 46 L46 42 L41 46 Q25 54 15 43Z");
            Stroke(d,Cloud46,1.5,"M18 32 L24 30 M55 32 L61 30");
        }else{
            foreach(int x in new[]{31,61}){
                d.DrawEllipse(null,new Pen(Paint.B(edge),2.2),new Point(x,38),13,12.5);
                V.Line(d,Cloud46,x-10,33,x-6,29,1.4);
            }
            V.Line(d,edge,44,37,48,37,2.4);V.Line(d,edge,14,34,18,36,2);V.Line(d,edge,74,36,78,34,2);
        }
        d.Pop();d.Pop();
    }
    void MousePlay46(DrawingContext d){
        switch(Trick){
            case 14:
                d.PushTransform(new RotateTransform(Tail46*.55,69,78));
                Stroke(d,Honey46,1.7,"M87 55 Q94 53 97 60 M93 50 L98 53");d.Pop();break;
            case 15:Specs46(d,false);Shine(d,74,32+Glass46,3.6,Honey46);break;
            case 16:
                d.PushTransform(new TranslateTransform(46,Seed46));d.PushTransform(new RotateTransform(4*Game46));
                V.Shape(d,"#BE6D33","M-19 -2 L6 -13 Q4 -8 16 -10 L20 -2 V12 H-19Z");
                V.Shape(d,"#FFDF7E","M-18 -2 L6 -13 Q5 -8 16 -10 L19 -2Z");
                V.Shape(d,"#F9B644","M-17 -1 H19 V10 H-17Z");
                V.Oval(d,"#C57837",-7,4,3,2.8);V.Oval(d,"#C57837",9,6,2.4,2.1);V.Oval(d,"#E99A3B",5,-6,4,1.7);
                V.Line(d,Cream46,-12,-2,1,-2,1.3);d.Pop();d.Pop();break;
            case 17:Keyboard46(d,false);break;
            case 18:
                d.PushTransform(new TranslateTransform(46,SignY46));
                V.Line(d,"#A35B46",-15,5,-15,17,3);V.Line(d,"#A35B46",15,5,15,17,3);
                V.Shape(d,"#357C76","M-20 -6 Q-20 -10 -16 -10 H16 Q20 -10 20 -6 V7 Q20 10 16 10 H-16 Q-20 10 -20 7Z");
                V.Shape(d,"#D0F3DB","M-17 -7 H17 V7 H-17Z");
                Stroke(d,"#287B6B",2.7,"M-7 0 L-2 4 6 -4");Shine(d,12,-3,2.6,Honey46);
                d.Pop();break;
            case 19:Bag46(d);break;
        }
    }
    void Bag46(DrawingContext d){
        d.PushTransform(new TranslateTransform(0,1.25*Beat));
        V.Shape(d,Night46,"M67 50 Q74 40 84 49 Q91 50 91 68 V77 Q87 81 73 78 L67 71Z");
        V.Shape(d,Blue46,"M70 52 Q82 42 88 55 V75 Q76 78 70 73Z");
        V.Shape(d,Mint46,"M74 61 H88 V74 H74Z");
        V.Line(d,Honey46,76,64,85,64,1.8);V.Line(d,Honey46,80,64,80,67,2);
        Stroke(d,"#6B4760",5.2,"M21 53 Q17 66 26 73 M70 53 Q74 65 67 73");
        Stroke(d,"#DA8669",3.4,"M21 53 Q17 66 26 73 M70 53 Q74 65 67 73");d.Pop();
    }
    void Keyboard46(DrawingContext d,bool computer){
        if(computer){
            V.Shape(d,Night46,"M23 59 Q23 56 26 56 H66 Q69 56 69 59 L66 76 H26Z");
            V.Shape(d,"#8BBFCA","M26 59 H66 L64 73 H28Z");
            Stroke(d,Cream46,1.3,"M31 62 H43 M31 66 L34 68 31 70 M38 69 H46");
            V.Line(d,Honey46,50,69,52,69,1.5);
            V.Oval(d,Mint46,59,64+Game46,3.5,3.5);
        }
        V.Shape(d,Night46,"M23 65 H69 L74 79 Q74 82 71 82 H21 Q18 82 18 79Z");
        V.Shape(d,computer?Blue46:"#8F9AB9","M24 66 H68 L72 79 H20Z");
        for(int j=0;j<2;j++)for(int i=0;i<7;i++){
            double x=27+6.2*i-j*.6,y=69+j*4;
            V.Line(d,(i==1&&Key46(1)>.64||i==5&&Key46(-1)>.64)?Honey46:Cloud46,x-1.3,y,x+1.3,y,2.1);
        }
        V.Line(d,Ice46,38,77,54,77,1.9);
        if(!computer){
            d.PushTransform(new TranslateTransform(2*Math.Cos(3*Cycle),0));
            Stroke(d,Honey46,1.6,"M22 61 L18 57 M69 62 L74 58");d.Pop();
        }
    }
}
}
