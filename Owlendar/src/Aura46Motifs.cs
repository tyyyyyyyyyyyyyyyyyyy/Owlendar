using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    // Each silhouette is drawn at around 14 design units, in the local frame
    // of its path. Keep paths short enough for a 42-DIP desktop companion.
    void AuraMotif46(DrawingContext d,int e,int i,double b,string c,string l,string dark){
        double s=Math.Sin(b),q=Math.Cos(b);
        switch(e){
            case 1:
                Soft46(d,c,0,0,7);
                Shine(d,0,0,5.3+.55*s,c);Shine(d,0,0,2.8,l);
                V.Oval(d,l,6,-4,1.15,1.15);V.Oval(d,c,-5,5,.82,.82);break;
            case 2:
                d.PushTransform(new RotateTransform(-24+8*q));
                V.Oval(d,dark,0,0,6.5,6.5);V.Oval(d,c,-.7,-.6,5.8,5.7);
                V.Oval(d,l,-2.8,-2.3,1.8,1.2);V.Oval(d,dark,2.8,1.8,1.3,1.2);
                if(i%2==0){Stroke(d,l,1.55,"M-6 -2 C-22 5 17 4 10 0 L7 -1");}
                else{V.Oval(d,dark,-2.7,2,1.1,.95);V.Oval(d,l,1.7,-3,1,.8);}
                d.Pop();break;
            case 3:
                d.PushTransform(new ScaleTransform(1,.88+.18*s));
                V.Shape(d,c,"M0 -10 Q1 -2 5 0 Q1 2 0 10 Q-1 2 -5 0 Q-1 -2 0 -10Z");
                V.Oval(d,l,0,0,1.4,3.6);d.Pop();break;
            case 4:
            case 15:
                if(e==4&&i%2!=0){Shine(d,0,0,4.7,c);break;}
                V.Oval(d,dark,0,2,10,4.2);V.Oval(d,c,-5,.5,6,4.6);
                V.Oval(d,c,1,-2,6,6.8);V.Oval(d,c,6,1,5,4.2);V.Oval(d,c,0,2,9.5,3.5);
                V.Oval(d,l,-1,-4.8,2.9,1.6);V.Line(d,l,-8,1,-5,1,1.5);
                if(e==15){V.Line(d,l,-2,9,1,9,1.8);V.Oval(d,l,5,7,1,1);}
                break;
            case 5:
                Soft46(d,c,0,-3,8);
                V.Line(d,dark,0,-1,3,8,1.45);
                for(int k=0;k<8;k++){
                    double a=k*Math.PI/4;
                    V.Line(d,c,0,-3,6*Math.Cos(a),-3+6*Math.Sin(a),.9);
                    V.Oval(d,l,6*Math.Cos(a),-3+6*Math.Sin(a),1.35,1.35);
                }
                V.Oval(d,l,0,-3,2,2);break;
            case 6:
                V.Shape(d,c,"M-4 6 C-10 -4 -3 -11 6 -12 Q10 -7 4 -1 L7 -2 Q6 5 -4 6Z");
                V.Shape(d,l,"M-4 5 Q-8 -4 5 -10Z");
                Stroke(d,dark,1.15,"M-6 9 Q-1 0 4 -7 M-1 2 L3 1 M1 -2 L0 -5");break;
            case 7:
                d.PushTransform(new ScaleTransform(1+.06*s,1-.07*s));
                for(int k=-1;k<=1;k++){
                    d.PushTransform(new RotateTransform(12*Math.Sin(b+k),k*4,0));
                    d.PushTransform(new TranslateTransform(k*4,0));
                    Stroke(d,k==0?c:l,1.45,"M0 0 Q-2 4 0 6 Q2 8 0 11");
                    d.Pop();d.Pop();
                }
                V.Shape(d,dark,"M-9 1 C-9 -13 9 -13 9 1 Q6 6 3 2 Q0 6 -3 2 Q-6 6 -9 1Z");
                V.Shape(d,c,"M-8 0 C-8 -11 8 -11 8 0 Q6 4 3 1 Q0 5 -3 1 Q-6 4 -8 0Z");
                V.Oval(d,l,-3,-4,2,1.2);V.Oval(d,Night46,-2,0,.8,.9);V.Oval(d,Night46,2,0,.8,.9);d.Pop();break;
            case 8:
                if(i%2==0){
                    V.Shape(d,c,"M0 8 L-9 0 Q-10 -6 -5 -6 Q0 -11 5 -6 Q10 -6 9 0Z");
                    Stroke(d,l,1.25,"M0 6 L-6 -3 M0 6 L0 -6 M0 6 L6 -3");
                    V.Oval(d,dark,0,7,3.4,1.4);
                }else{
                    Stroke(d,c,2.2,"M-9 2 Q-4 -7 0 0 Q4 7 9 0 M-6 7 Q-2 4 3 8");
                    V.Oval(d,l,3,-5,1.7,1.7);
                }break;
            case 9:
                d.PushTransform(new RotateTransform(7*s));
                V.Line(d,"#5FA67D",0,4,1,12,1.8);
                V.Shape(d,"#81C391","M0 10 Q7 4 9 8 Q7 12 0 10Z");
                for(int k=0;k<8;k++){
                    d.PushTransform(new RotateTransform(k*45));V.Oval(d,k%2==0?c:l,0,-5.9,2.65,4.1);d.Pop();
                }
                V.Oval(d,"#8E604F",0,0,4.4,4.4);V.Oval(d,"#BB774D",-.6,-.6,3,3);
                V.Oval(d,l,-1.4,-1.8,1,.8);d.Pop();break;
            case 10:
                V.Line(d,dark,0,4,2,10,1.45);
                V.Shape(d,c,"M0 6 Q-4 1 -10 -1 Q-9 -7 -2 -8 L0 -3 2 -8 Q9 -7 10 -1 Q4 1 0 6Z");
                Stroke(d,l,1.1,"M0 4 L-6 -4 M0 4 L0 -1 M0 4 L6 -4");break;
            case 11:
                V.Shape(d,c,"M0 7 L-7 6 -5 3 -11 -1 -7 -2 -8 -6 -3 -4 -4 -9 -1 -8 0 -12 3 -7 5 -8 4 -3 9 -5 8 -2 11 0 5 3 7 6Z");
                Stroke(d,dark,1.25,"M0 10 V-6 M0 3 L-5 -1 M0 3 L5 -1");break;
            case 12:
                d.PushTransform(new ScaleTransform(.72+.24*q,1));
                V.Shape(d,c,"M0 9 C-9 2 -9 -8 -3 -9 Q-1 -9 0 -6 Q5 -12 8 -6 Q10 2 0 9Z");
                V.Shape(d,l,"M-1 7 Q-8 0 -5 -6 Q-1 -4 -1 7Z");d.Pop();break;
            case 13:
                Soft46(d,c,0,0,9.5+s);
                d.PushTransform(new ScaleTransform(1,.65+.23*Math.Cos(3*b)));
                V.Oval(d,l,-3,-3,3.8,2.6);V.Oval(d,l,3,-3,3.8,2.6);d.Pop();
                V.Oval(d,c,0,0,4,4.2);V.Oval(d,Cloud46,-.7,-.8,2,2);break;
            case 14:
                if(i%3==2){
                    V.Shape(d,c,"M0 -10 Q9 0 5 5 Q0 10 -5 5 Q-9 0 0 -10Z");
                    V.Oval(d,l,-2,1,1.4,2.5);
                }else{
                    d.PushTransform(new ScaleTransform(i%2==0?1:-1,1));
                    d.PushTransform(new RotateTransform(18*Math.Cos(3*b),0,-2));
                    V.Oval(d,Ice46,-3,-6,4,4.5);V.Oval(d,Cloud46,2,-6,3,4.4);d.Pop();
                    V.Shape(d,Night46,"M-6 -1 L-11 1 -6 3Z");V.Oval(d,c,0,1,8,5.5);
                    Stroke(d,Night46,2,"M-4 -3 Q-2 1 -4 5 M0 -4 Q2 1 0 6");
                    V.Oval(d,Night46,5,0,1.2,1.2);V.Oval(d,l,5,2,.95,.85);d.Pop();
                }break;
            case 16:
                d.PushTransform(new RotateTransform(21*s));
                V.Shape(d,c,"M-8 1 L-3 -8 6 -5 8 2 0 10Z");V.Shape(d,l,"M-8 1 L-3 -8 1 1Z");
                V.Shape(d,dark,"M1 1 L6 -5 8 2 0 10Z");V.Shape(d,i%2==0?"#F4B3C9":"#D5B2E8","M-8 1 L1 1 0 10Z");
                Stroke(d,Cloud46,.8,"M-8 1 L1 1 6 -5 M1 1 L0 10");d.Pop();break;
            case 17:
                d.PushTransform(new RotateTransform(22*Math.Sin(b*.7)));
                V.Line(d,l,-7,-5,0,0,2.2);V.Line(d,l,0,0,7,-5,2.2);V.Line(d,l,0,0,2,8,2.2);
                V.Oval(d,dark,0,0,4,4);V.Oval(d,c,-.6,-.65,3.2,3.2);V.Oval(d,l,-1,-1,1.4,1.3);
                V.Oval(d,Rose46,-7,-5,2.8,2.8);V.Oval(d,l,7,-5,3,3);V.Oval(d,Honey46,2,8,2.5,2.5);d.Pop();break;
            case 18:
                V.Shape(d,dark,"M-9 -6 Q-5 -7 0 -4 Q5 -7 9 -6 V6 Q4 5 0 8 Q-4 5 -9 6Z");
                V.Shape(d,l,"M-8 -6 Q-5 -8 0 -5 Q5 -8 8 -6 V4 Q5 3 0 6 Q-5 3 -8 4Z");
                d.PushTransform(new ScaleTransform(Math.Cos(b*.8),1));
                V.Shape(d,c,"M0 -5 Q4 -9 7 -7 V3 Q3 3 0 6Z");d.Pop();V.Line(d,dark,0,-5,0,6,1);break;
            case 19:
                switch(i%5){
                    case 0:Stroke(d,c,2.2,"M7 -7 H-6 L1 0 -6 7 H7");break;
                    case 1:Stroke(d,c,2.2,"M-8 0 H-5 L-1 7 3 -7 H9");break;
                    case 2:Stroke(d,c,2.2,"M-7 -3 Q-7 -6 -3 -6 H7 M-3 -6 V6 M3 -6 V3 Q3 7 6 6");break;
                    case 3:Stroke(d,c,2.2,"M-7 -3 H7 M0 -9 V3 M-7 7 H7");break;
                    default:Stroke(d,c,2.2,"M0 0 C-12 -17 -12 17 0 0 C12 -17 12 17 0 0Z");break;
                }break;
            case 20:
                Soft46(d,c,0,0,i%2==0?6:4);
                Shine(d,0,0,i%2==0?4.6:3.2,c);
                V.Oval(d,Cloud46,0,0,i%2==0?1.8:1.25,i%2==0?1.8:1.25);break;
        }
    }
}
}
