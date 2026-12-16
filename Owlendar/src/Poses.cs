using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    public bool Animated;
    public double Motion,Cycle,Dip,Beat,Turn,Twitch,Bounce,Glint;
    public void Pose(double motion,double direction,double cycle,double wait,double duration){
        ClearPose46();Trick=0;Progress=Spread=tilt=power=0;
        Animated=true;Motion=motion;Turn=direction;Cycle=cycle;Beat=Math.Sin(cycle);
        double ease=Smooth(Math.Min(wait,duration-wait)*5);
        double nod=Coat>=0?.5+.5*Math.Sin(wait*13):Math.Pow(.5+.5*Math.Sin(wait*7.4-1.5),3);
        Dip=nod*ease;Twitch=Coat>=0?ease*Math.Sin(wait*29):0;
        Bounce=motion*(Coat>=0?3.5*Beat*Beat:3.8*Beat);
        Glint=ease*(.5+.5*Math.Sin(wait*6));
        Look=1.5*Turn*motion+Turn*ease*.65;
        Blink=Coat<0?Dip>.58:wait>.75&&wait<.87;
        InvalidateVisual();
    }
    void BeginPose(DrawingContext d){
        double a=Coat>=0?1:1-Motion;
        if(a>0)V.Oval(d,"#440E1627",46,86,29*a,3.6);
        double lean=Coat>=0?4*Beat*Motion+Turn*(3*Motion+6*Dip):Turn*(7*Motion+10*Dip);
        double breath=Breathing46?air46:0;
        d.PushTransform(new TranslateTransform(shift46,-Bounce));
        d.PushTransform(new RotateTransform(lean+tilt+roll46,46,roll46!=0?45:85));
        d.PushTransform(new ScaleTransform(1+.045*Dip+.004*breath+swell46,1-(Coat>=0?.06:.085)*Dip+.012*breath+stretch46,46,85));
    }
    internal void FacePose(DrawingContext d){
        double tiltRad=head46*Math.PI/180,co=Math.Cos(tiltRad),si=Math.Sin(tiltRad);
        double scale=1-(Coat>=0?.055:.22)*Dip,dx=Coat>=0?Turn*(3*Motion+4*Dip):0,dy=(Coat>=0?7:31)*Dip;
        d.PushTransform(new MatrixTransform(co,si,-si*scale,co*scale,dx+46*(1-co)+39*si,dy+39*(1-co)-46*si));
    }
    void EndPose(DrawingContext d){
        if(Glint<=0)return;
        d.PushOpacity(Glint);
        d.PushTransform(new ScaleTransform(Turn<0?-1:1,1,46,46));
        if(RodentMouse){
            V.Shape(d,"#FFAB37","M73 77 L87 70 92 76 V84 H73Z");
            V.Shape(d,"#FFDE77","M73 77 L87 70 92 76Z");
            V.Oval(d,"#DF8133",78,80,1.7,1.7);V.Oval(d,"#DF8133",87,79,2.4,2.4);
            V.Line(d,"#FFEFC7",82,64,88,60,2);V.Line(d,"#FFEFC7",85,68,94,67,1.7);
        }else if(Coat>=0){
            V.Shape(d,"#FFD792","M78 84 Q75 75 86 73 Q89 82 78 84Z");
            V.Line(d,"#AC612C",79,83,85,75,1.5);
            V.Shape(d,"#9AD49D","M85 74 Q85 65 95 66 Q94 73 85 74Z");
            V.Line(d,"#FFF3D6",86,57,94,54,1.9);
            V.Line(d,"#FFF3D6",86,61,92,63,1.5);
        }else{
            V.Oval(d,"#FFCB7D",56,84,3,2);V.Oval(d,"#FFECC0",64,82,2.2,1.5);
        }
        V.Shape(d,"#FFDC8A","M90 12 Q91 20 97 20 Q91 21 90 28 Q89 21 83 20 Q89 19 90 12Z");
        V.Oval(d,"#FFF6D2",99,10,1.8,1.8);d.Pop();d.Pop();
    }
}
}
