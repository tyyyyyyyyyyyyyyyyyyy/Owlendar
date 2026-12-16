using System;
using System.Windows;

namespace OwlStudio {
partial class Bird {
    int visitHand462;
    bool visiting47;
    bool VisitShowPaw462(int mirror){return visitHand462==0||mirror==visitHand462;}
    public void VisitPose462(Visit46Frame q,double seconds,bool still=false){
        // Each visitor is its own prefabricated wardrobe/avatar. These fields
        // only affect its temporary drawing, not the saved outfit or main pet.
        visiting47=true;visitHand462=q.Reach>.18?q.Hand:0;
        ClearPose46();Glint=0;Trick=0;Progress=0;power=0;Animated=true;
        double ss=still?0:seconds,face=q.Facing;
        Motion=still?0:q.Motion;Turn=face;
        Cycle=ss*11.5+(Coat+1)*.998;
        Beat=Math.Sin(Cycle);Twitch=still?0:.22*q.Energy*Math.Sin(ss*12+Coat);
        double look=q.FocusX-q.X;
        Look=Math.Abs(look)<.1?0:Math.Sign(look)*(1.1+1.3*Math.Abs(face));
        Dip=Math.Max(0,Math.Min(.59,q.Nod));
        head46=face*7.2+Math.Max(0,-q.Nod)*face*16;
        tilt=3.1*face+3.1*q.Stretch*Beat;
        shift46=1.8*face;stretch46=.093*q.Stretch;
        Bounce=Motion*(Coat>=0?3.7*Beat*Beat:4.3*Beat)+Math.Max(0,q.Stretch)*1.2;
        Spread=Coat<0?.91*q.Wing:0;Blink=q.Blink>.55||!still&&(seconds+(Coat+2)*.13)%3.42>3.30;
        if(!still){
            double rhythm=Math.Sin(ss*5.3+Coat)*q.Energy;
            tilt+=3.8*rhythm;head46+=4.2*rhythm;
            Bounce+=1.9*rhythm;Dip=Math.Max(0,Dip+rhythm*.14);
        }
        InvalidateVisual();
    }
}
}
