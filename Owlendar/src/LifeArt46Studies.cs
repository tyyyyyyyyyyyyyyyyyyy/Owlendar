using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    void DayPlay46(DrawingContext d){
        switch(Trick){
            case 20:
                d.PushTransform(new TranslateTransform(0,-4*Raise46));
                Stroke(d,Honey46,1.9,"M6 19 Q-1 26 0 34 M86 19 Q93 26 92 34");
                Stroke(d,Cream46,1.5,"M1 15 Q-5 20 -5 24 M91 15 Q97 20 97 24");
                d.Pop();break;
            case 21:
                d.PushTransform(new TranslateTransform(Coat<0?13+3*Math.Sin(2*Cycle):RodentMouse?11:6,Coat<0?41-12*Raise46:46-4*Beat));
                d.PushTransform(new ScaleTransform(.7+.35*Raise46,.7+.35*Raise46));
                for(int k=0;k<5;k++){
                    d.PushTransform(new RotateTransform(-92+45*k));
                    V.Line(d,k%2==0?Honey46:Cream46,0,-9,0,-12-3*Raise46,1.85);d.Pop();
                }
                d.Pop();d.Pop();break;
            case 22:
                Specs46(d,false);OpenStudy46(d,false);
                d.PushTransform(new TranslateTransform(62+Study46,66-3*Game46));
                V.Line(d,Night46,-4,7,2,-3,3);V.Line(d,Honey46,-2,4,6,-9,3.8);
                V.Line(d,Rose46,6,-9,7,-11,3.6);d.Pop();break;
            case 23:
                if(LiveHam46){
                    double u=Smooth((Progress-.32)*4);
                    d.PushOpacity(1-Smooth((Progress-.65)*4));
                    SunSeed46(d,46+14*u,63+1.6*Twitch,.79,32-50*u);d.Pop();
                    if(u>0){d.PushOpacity(u);Shine(d,79,43,4,Honey46);d.Pop();}
                }else{
                    d.PushTransform(new TranslateTransform(46,63+1.6*Twitch));
                    if(RodentMouse){
                        V.Shape(d,Rose46,"M0 -6 C-17 -14 -16 13 -4 10 Q0 9 5 11 C14 10 15 -11 0 -6Z");
                        V.Shape(d,Mint46,"M0 -6 Q2 -16 10 -12 Q7 -6 0 -6Z");V.Line(d,"#704052",0,-6,-1,-11,1.7);
                        V.Oval(d,"#FFD4B0",-6,-2,2.7,2);
                    }else{
                        for(int i=-1;i<=1;i++){
                            double x=5*i,y=i==0?3:-3;
                            V.Oval(d,Night46,x,y,6.1,6.1);V.Oval(d,"#7789C9",x,y-.7,5.3,5.1);
                            V.Oval(d,Ice46,x-1.7,y-2.5,1.6,1.1);
                        }
                        V.Shape(d,Mint46,"M0 -6 Q-10 -8 -8 -14 Q-2 -14 0 -6Z");
                    }d.Pop();
                }break;
            case 24:
                V.Line(d,Blue46,46,53,50,56,2.6);V.Line(d,Blue46,50,56,50,67+Water46,2.6);
                d.PushTransform(new TranslateTransform(47,68+Water46));
                V.Shape(d,Night46,"M-12 -8 H12 L9 11 H-9Z");
                V.Shape(d,Ice46,"M-10 -7 H10 L8 9 H-8Z");
                V.Shape(d,"#71B8D3","M-9 -2 Q-2 -5 9 -1 L8 9 H-8Z");
                V.Line(d,Cloud46,-6,-5,-5,3,1.6);V.Line(d,Mint46,-12,-8,12,-8,3.2);
                V.Oval(d,Cream46,4,4+Game46,2.1,2.1);d.Pop();break;
            case 25:
                d.PushTransform(new TranslateTransform(46,70+Nap46));
                d.PushTransform(new RotateTransform(5+2*Game46));
                V.Shape(d,"#AD6979","M-25 -9 Q-30 -16 -17 -11 Q0 -15 18 -10 Q29 -15 25 -6 Q30 0 24 6 Q30 16 18 11 Q0 15 -17 11 Q-30 16 -25 5 Q-29 0 -25 -9Z");
                V.Shape(d,"#FAC1B4","M-23 -8 Q-26 -12 -17 -8 Q0 -12 18 -7 Q26 -11 23 -5 Q27 1 21 7 Q24 12 16 9 Q0 12 -17 8 Q-25 12 -22 5 Q-26 1 -23 -8Z");
                V.Shape(d,Cream46,"M1 -6 Q-6 1 4 4 Q-5 10 -8 2 Q-9 -5 1 -6Z");
                Shine(d,7,-2,3,Cream46);d.Pop();d.Pop();SleepInk46(d);break;
        }
    }
    void OpenStudy46(DrawingContext d,bool lamp){
        double fold=Math.Cos(Cycle*(lamp?1:2));
        V.Shape(d,Night46,"M18 60 Q33 55 46 62 Q59 55 74 60 V81 Q57 77 46 84 Q34 77 18 81Z");
        V.Shape(d,Mint46,"M19 59 Q34 54 46 61 Q58 54 73 59 V79 Q57 76 46 82 Q35 75 19 79Z");
        V.Shape(d,Cream46,"M22 57 Q34 55 46 60 Q58 55 70 57 V76 Q58 74 46 80 Q34 74 22 76Z");
        for(int j=0;j<3;j++){
            double y=62+4*j;
            V.Line(d,"#B78A65",27,y,40,y+2,1.2);
            V.Line(d,"#B78A65",51,y+2,65,y,1.2);
        }
        if(!lamp){
            d.PushOpacity(.76);
            V.Line(d,Honey46,51,71,57+4*Study46/3.6,70,3.6);d.Pop();
            V.Shape(d,Rose46,"M29 57 L33 57 V67 L31 64 29 67Z");
        }else{
            d.PushTransform(new ScaleTransform(fold,1,46,68));
            V.Shape(d,"#FFEFBA","M46 60 Q57 52 68 54 V74 Q56 72 46 80Z");
            V.Line(d,"#CEAA77",51,62,63,60,1.2);V.Line(d,"#CEAA77",51,66,61,64,1.2);d.Pop();
        }
        V.Line(d,"#CB9867",46,61,46,80,1.4);
    }
    void Science46(DrawingContext d){
        switch(Trick){
            case 26:
                // A decorative toy scope, never an interactive experimental instruction.
                if(Dress[0]!=17)Garment(d,17);
                Specs46(d,true);
                d.PushTransform(new TranslateTransform(0,1.3*Game46));
                V.Line(d,Night46,49,78,67,78,4.4);
                Stroke(d,Blue46,5,"M56 76 Q68 67 59 60");
                V.Line(d,Night46,54,56,61,61,6.2);V.Line(d,Ice46,55,57,60,61,3.4);
                V.Line(d,Night46,50,68,62,68,2.4);
                V.Oval(d,Mint46,61,67,3.6,3.6);V.Oval(d,Cloud46,61,67,1,1);
                V.Shape(d,"#4CA6B8","M32 57 H39 V64 L45 73 Q47 78 42 78 H29 Q24 78 26 73 L32 64Z");
                V.Shape(d,"#B0ECD8","M31 69 Q36 66 40 69 L43 74 V76 H28 V74Z");
                V.Line(d,Cloud46,31,57,40,57,1.9);V.Oval(d,Cloud46,35,71+Game46,1.3,1.3);
                d.Pop();break;
            case 27:
                d.PushTransform(new RotateTransform(-8+3*Beat,45,70));
                V.Shape(d,Blue46,"M22 57 H63 L69 78 H27Z");V.Shape(d,Ice46,"M24 56 H63 L67 76 H28Z");
                d.Pop();
                d.PushTransform(new TranslateTransform(0,-1.3*Game46));
                V.Shape(d,"#DBB69D","M26 61 H68 L64 82 H25Z");
                V.Shape(d,Cream46,"M28 59 H68 L64 80 H26Z");
                for(int j=0;j<3;j++)V.Line(d,"#A48776",35,64+4*j,55-3*j,64+4*j,1.3);
                V.Line(d,Rose46,32,59,41,59,3.5);V.Line(d,Mint46,43,76,58,76,1.5);d.Pop();
                d.PushTransform(new TranslateTransform(65+3*Math.Cos(Cycle),68-3*Game46));
                Stroke(d,Night46,2.1,"M-4 6 L3 -6 Q5 -10 8 -7 Q10 -6 8 -3 L2 6 Q0 8 -2 6 L3 -3");
                d.Pop();break;
            case 28:
                V.Shape(d,Night46,"M22 56 H70 L68 80 H24Z");
                V.Shape(d,"#D9F2EA","M25 58 H67 L66 77 H26Z");
                V.Line(d,Night46,19,81,73,81,3.5);
                Stroke(d,"#8ABFB7",1,"M29 61 V74 H62 M29 67 H62");
                Stroke(d,"#3F8398",1.9,"M30 72 L36 68 41 70 48 62 55 65 62 60");
                double u=(.5-.5*Math.Cos(Cycle))*5;
                int a=Math.Min(4,(int)u);double b=u-a;
                int[] xs={30,36,41,48,55,62},ys={72,68,70,62,65,60};
                double x=xs[a]*(1-b)+xs[a+1]*b,y=ys[a]*(1-b)+ys[a+1]*b;
                V.Oval(d,Rose46,x,y,2.35,2.35);V.Oval(d,Cream46,x,y,.9,.9);break;
            case 29:
                d.PushTransform(new TranslateTransform(75,47+1.35*Game46));
                d.PushTransform(new ScaleTransform(.69,.74));
                d.PushTransform(new TranslateTransform(-63,-29));
                V.Line(d,"#744B52",78,59,72,82,2.6);V.Line(d,"#744B52",78,59,88,82,2.6);
                V.Shape(d,"#B67458","M63 29 H94 V59 H63Z");V.Shape(d,"#316473","M65 31 H92 V57 H65Z");
                V.Line(d,Ice46,70,36,88,36,1.4);
                for(int n=0;n<3;n++)V.Line(d,n==2?Honey46:Ice46,71+6*n,52,71+6*n,48-3*n,3.6);
                d.Pop();d.Pop();d.Pop();
                V.Line(d,Night46,65,PointerY46,88.8,58.8+2.5*Game46,2.5);V.Oval(d,Rose46,88.8,58.8+2.5*Game46,2,2);break;
            case 30:
                d.PushTransform(new TranslateTransform(0,-1.2*Beat));
                V.Line(d,Night46,67,59,76,59,3.5);V.Line(d,Night46,74,59,78,70,2.7);
                V.Oval(d,Night46,71,82,3.4,3.4);V.Oval(d,Night46,87,82,3.4,3.4);
                V.Shape(d,"#A65E50","M65 70 Q65 65 69 65 H88 Q92 65 92 70 V81 H65Z");
                V.Shape(d,Honey46,"M67 71 Q67 67 70 67 H87 Q90 67 90 71 V79 H67Z");
                V.Line(d,"#AD7254",72,67,72,79,2.3);V.Line(d,"#AD7254",85,67,85,79,2.3);
                V.Shape(d,Cloud46,"M75 71 L82 69 83 73 76 75Z");d.Pop();
                V.Line(d,"#91637A",26,54,29,71,4);V.Line(d,Honey46,26,55,29,68,1.5);break;
        }
    }
    void Daydream46(DrawingContext d){
        switch(Trick){
            case 31:
                V.Shape(d,"#B06451","M75 74 H92 L89 85 H78Z");V.Line(d,"#EFA475",74,74,93,74,3.8);
                V.Line(d,"#4F9B6B",84,74,84,62,2);
                V.Shape(d,"#8CCD87","M84 72 Q74 72 76 66 Q82 66 84 72Z M84 69 Q87 64 92 65 Q91 71 84 69Z");
                Flower(d,84,60-1.7*Water46,6.1,Rose46);
                d.PushTransform(new TranslateTransform(WaterX46-14,67-2*Water46));
                d.PushTransform(new RotateTransform(13+10*Water46));
                Stroke(d,Mint46,3.4,"M-9 -4 C-20 -10 -22 9 -8 5");
                V.Shape(d,Mint46,"M-11 -7 H8 V-3 L18 -12 21 -10 8 4 V9 H-11Z");
                V.Line(d,Ice46,-8,-4,5,-4,1.6);Heart(d,-2,2,3.2,Cream46);d.Pop();d.Pop();
                for(int i=0;i<2;i++){
                    double drop=(Progress*3+i*.5)%1;d.PushOpacity(Math.Sin(Math.PI*drop));
                    V.Oval(d,Blue46,76+3*drop,62+10*drop,1.1,1.8);d.Pop();
                }break;
            case 32:
                V.Line(d,Night46,59,59,47,82,3.1);V.Line(d,Night46,59,59,73,82,3.1);
                d.PushTransform(new TranslateTransform(0,3));
                d.PushTransform(new RotateTransform(-24+5*Math.Cos(Cycle),57,55));
                V.Line(d,Night46,44,55,80,55,11.8);V.Line(d,Blue46,49,55,76,55,9.6);
                V.Line(d,Honey46,71,51,71,59,2.6);V.Line(d,Ice46,82,50,82,60,3.3);
                V.Oval(d,Honey46,57,60,3,3);d.Pop();d.Pop();
                Shine(d,88,11+3*Game46,6,Honey46);Shine(d,72,4-2*Game46,3,Cream46);
                break;
            case 33:
                double fly=Plane46;
                d.PushTransform(new TranslateTransform(48+34*fly,64-59*fly+6*Math.Sin(2*Math.PI*fly)));
                d.PushTransform(new RotateTransform(-27-14*Math.Sin(fly*Math.PI)));
                d.PushTransform(new ScaleTransform(1-.35*fly,1-.35*fly));
                V.Shape(d,Blue46,"M-15 -8 L16 0 -15 11 -8 1Z");
                V.Shape(d,Ice46,"M-15 -8 L16 0 -9 -1Z");
                V.Shape(d,Cloud46,"M-15 11 L16 0 -9 3Z");
                d.Pop();d.Pop();d.Pop();
                if(fly>.08){d.PushOpacity(fly);Stroke(d,Ice46,1.5,"M69 29 Q75 26 76 20 M64 35 L66 33");d.Pop();}break;
            case 34:
                if(Coat<0){
                    V.Line(d,Night46,9,78,8,49,3.2);V.Line(d,Blue46,9,78,8,49,1.5);
                    V.Line(d,Night46,3,79,18,79,4);V.Line(d,Night46,8,49,14,47,2.8);
                    d.PushOpacity(.23+.024*Math.Sin(Cycle));
                    V.Shape(d,Honey46,"M10 50 L21 48 51 78 16 81Z");d.Pop();
                    V.Shape(d,"#D78852","M8 47 Q10 37 19 41 L24 50 H7Z");
                    V.Oval(d,Honey46,15,50,9,2.3);V.Oval(d,Cream46,16,50,4.9,1.8);
                    OpenStudy46(d,true);
                }else if(RodentMouse)Keyboard46(d,true);
                else{
                    SunSeed46(d,46,Seed46,.84,5*Game46);
                    V.Shape(d,"#BB7747","M65 74 H84 Q82 84 74 84 Q67 84 65 74Z");
                    V.Oval(d,Cream46,74,74,10,2.5);
                    for(int j=0;j<3;j++)SunSeed46(d,69+4*j,73,.3,-27+22*j);
                    for(int j=0;j<2;j++){
                        double crumb=(Progress*4+.5*j)%1;
                        d.PushOpacity(Math.Sin(Math.PI*crumb));
                        V.Oval(d,Honey46,49+9*crumb,55+10*crumb*crumb,1,1.1);d.Pop();
                    }
                }break;
        }
    }
}
}
