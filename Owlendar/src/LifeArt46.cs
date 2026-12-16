using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;

namespace OwlStudio {
partial class Bird {
    // One clock from the host, never one timer or storyboard per pet or effect.
    // A zero timestamp freezes an idle avatar. All continuous loops use elapsed seconds.
    double lifeSeconds46,air46,ear46,whisk46,shift46,swell46,stretch46,roll46,head46;
    bool blink46,timed46,loop46;
    internal bool LifeBlink46 {get{return !ActivePose&&blink46;}}
    internal bool Breathing46 {get{return timed46&&!ActivePose;}}
    internal bool UsesHead46 {get{return ActivePose;}}
    public void LifeTime46(double seconds){
        if(double.IsNaN(seconds)||double.IsInfinity(seconds))seconds=0;
        timed46=seconds>0;
        lifeSeconds46=Math.Max(0,seconds);
        if(timed46){
            double u=seconds+(Coat+1)*.731;
            // Irregular intervals and occasional paired blinks; no Random() in a frame.
            double block=Math.Floor(u/6.4),local=u-block*6.4;
            double jitter=Math.Sin(17.13*block+Coat*2.12);
            double b=local-2.7-1.7*jitter;
            blink46=b>=0&&(b<.17||(jitter>.65&&b>.36&&b<.51));
            air46=.78*Math.Sin(u*(Coat<0?1.38:RodentMouse?1.86:1.69))+.22*Math.Sin(.73*u);
            double tiny=Math.Pow(Math.Max(0,Math.Cos(1.08*u+Math.Sin(.57*u))),8);
            ear46=2.5*air46+10*tiny*Math.Sin(11*u);
            whisk46=.12*air46+.64*Math.Sin(15.7*u)*tiny;
        }else{blink46=false;air46=ear46=whisk46=0;}
        InvalidateVisual();
    }
    // A focused companion / visitor can keep a pose without subscribing to the
    // gesture player. Envelope controls entry and exit, not the cycle boundary.
    public void LifeLoop46(int action,double seconds,double envelope){
        if(action<1||action>34||envelope<=0||double.IsNaN(envelope)||double.IsNaN(seconds)||double.IsInfinity(seconds)){
            Perform(0,0);return;
        }
        double duration=action==34?5.8:action==25?6.2:4.2;
        double q=Math.Max(0,seconds)/duration;
        LifeTime46(seconds);
        loop46=true;
        try{SetGesture46(action,q-Math.Floor(q),Smooth(envelope));}
        finally{loop46=false;}
    }
    void ClearPose46(){
        shift46=swell46=stretch46=roll46=head46=0;
    }
    double Ear46(int side){
        if(Trick==0)return Animated?4*Motion*Math.Sin(Cycle+side*.8):ear46*(side==1?1:-.62);
        return power*(3.4*Math.Sin(2*Cycle+side*.95)+6*Twitch*side+(Trick==20?8:0));
    }
    double Whisk46(int side){return !ActivePose?whisk46*(side==1?.92:1.1):.21*power*Math.Sin(7*Cycle+side*.76);}
    double Cheek46(int side){
        if(Trick==14)return power*(.78+.22*Math.Cos(3*Cycle+.3*side));
        if(Trick==23)return power*(side==1?.16:.94)*Smooth((Progress-.4)*5);
        return Trick==34||Trick==16?power*(.22+.13*Twitch):0;
    }
    double Tail46 {get{
        if(Trick==14)return power*(27*Math.Sin(2*Cycle)-13*Math.Cos(3*Cycle)-14);
        if(Trick==19)return -power*22;
        return Breathing46?6*Math.Sin(lifeSeconds46*1.5):power*4*Math.Sin(Cycle*2+.7);
    }}
    internal double Wing46(int side){
        if(Trick==16)return power*(side*13*Math.Cos(3*Cycle)-6*Math.Cos(Cycle));
        if(Trick==20)return power*side*8*Math.Sin(Cycle);
        return Motion*side*3.2*Math.Cos(Cycle);
    }
    internal double LiftFoot46 {get{return Trick==15?power*(.94+.06*Math.Sin(2*Cycle)):0;}}
    bool LiveHam46 {get{return Coat>=0&&!RodentMouse;}}
    double Raise46 {get{return .5-.5*Math.Cos(Cycle);}}
    double Key46(int side){return Math.Max(0,Math.Sin((RodentMouse?6:4)*Cycle+side*1.57));}
    double Water46 {get{return Math.Sin(2*Cycle-.5);}}
    double Plane46 {get{return Smooth((Progress-.34)/.49);}}
    double Game46 {get{return Math.Sin(2*Cycle+.28);}}
    double Glass46 {get{return 4.8*(1-Smooth((Progress-.15)*4))+1.6*Math.Cos(2*Cycle);}}
    double Seed46 {get{return Trick==34?64-1.8*Math.Sin(7*Cycle):66-2*Game46;}}
    double Nap46 {get{return 1.3*Math.Sin(2*Cycle);}}
    double Study46 {get{return 3.6*Math.Sin(Cycle);}}
    double WaterX46 {get{return 69+3*Math.Cos(Cycle);}}
    double PointerY46 {get{return 66+5*Math.Cos(2*Cycle);}}
    double SignY46 {get{return 65-5*Raise46;}}
    void LifePose46(){
        double t=Progress,w=power,a=Cycle,u=Math.Sin(a),v=Math.Cos(a),q=Math.Cos(2*a),s=Game46;
        bool mouse=RodentMouse,ham=LiveHam46,owl=Coat<0;
        // Anticipation settles first; the head and limbs follow on their own arcs.
        double prep=loop46?0:Smooth(t*15)*(1-Smooth((t-.08)*8));
        double weight=owl?.86:ham?1.12:1;
        stretch46=-.041*prep*weight;
        shift46=(owl?.8:ham?1.45:1.1)*w*Math.Sin(a+.24);
        head46=w*(mouse?-2.5:owl?2.8:1.7)*Math.Sin(a+.45);
        Blink=t>.68&&t<.72;
        switch(Trick){
            case 14:
                if(owl){head46=w*(-10+3*q);Look=-1.9*w;Dip=w*(.16+.06*q);Blink=q<-.28;tilt=-3*w;}
                else if(ham){swell46=.048*w;stretch46-=.045*w*(1+.35*q);Twitch=w*Math.Sin(5*a);Look=1.6*u;Blink=t>.43&&t<.56;}
                else{tilt=-w*(5+3*v);head46=8*w;Look=1.95*w;Twitch=w*.6*q;shift46-=4*w;}
                break;
            case 15:
                if(owl){tilt=w*(-8+3*u);head46=w*(11-4*u);shift46-=6*w;Look=w*1.7*q;Blink=t>.57&&t<.68;}
                else if(ham){head46=w*5*s;Blink=w>.33;Dip=w*(.13+.13*q);Twitch=w*Math.Sin(6*a);}
                else{head46=w*(-4+4*s);Look=1.2*w;Dip=.14*w*(1+q);Blink=t>.27&&t<.36;}
                break;
            case 16:
                if(owl){Spread=.98*w;Bounce=w*(3+2.6*Beat);stretch46+=.055*w;Blink=t>.32&&t<.61;tilt=2*w*u;}
                else{tilt=w*(mouse?4:-4)*q;head46=w*(mouse?-5:6)*s;Blink=ham?t>.38&&t<.66:t>.5&&t<.57;
                    Dip=w*(.12+.08*q);Twitch=w*Math.Sin((mouse?3:5)*a);swell46=.023*w*(1+.3*q);}
                break;
            case 17:
                if(owl){head46=w*(17-30*Smooth((t-.4)*5));Look=-w*1.9*Math.Cos(a);tilt=w*3.8*u;Blink=t>.41&&t<.49;}
                else if(ham){stretch46-=w*(.41+.041*q);swell46=w*(.108+.012*s);Blink=w>.44;Twitch=.5*w*Math.Sin(4*a);tilt=w*2*q;}
                else{Dip=.17*w*(1+.27*q);Twitch=w*.45*Math.Sin(6*a);Look=1.7*w*s;head46=2.8*w*s;}
                break;
            case 18:
                if(owl){tilt=3*w*u;Blink=t>.33&&t<.67;Dip=.14*w*(1+.33*q);head46=5*w*s;}
                else if(ham){roll46=360*Smooth((t-.11)/.76);shift46-=7*w*Math.Sin(a);Bounce=3*w*Math.Sin(a)*Math.Sin(a);
                    swell46=-.045*w;stretch46-=.045*w;Blink=t>.32&&t<.69;Twitch=w*Beat;}
                else{tilt=4*w*u;Bounce=3.6*w*Raise46;Look=w*1.6*v;Blink=t>.48&&t<.62;}
                break;
            case 19:
                if(owl){Blink=t>.3&&t<.89;head46=-8*w;Dip=w*(.21+.064*q);tilt=w*(-4+1.8*s);}
                else if(ham){Blink=t>.27&&t<.86;Dip=w*(.22+.06*q);tilt=w*(5+2*s);stretch46-=.055*w;}
                else{head46=8*w*s;shift46-=4*w;Look=1.9*w;Twitch=.5*w*Beat;Bounce=w*3.2*Math.Abs(s);tilt=-6*w;}
                break;
            case 20:
                stretch46+=w*(.061+.016*q);swell46=-.036*w;tilt=w*(owl?6:5)*u;head46=-w*4*u;
                Blink=w>.42;Twitch=.4*w*s;if(owl)Spread=.86*w;break;
            case 21:
                tilt=-w*(4+4*s);head46=7*w*s;Look=-w*1.75;Bounce=w*3.8*Raise46;Blink=t>.46&&t<.55;break;
            case 22:
                head46=4*w*u;Look=1.9*w*Math.Sin(a*2-.64);Dip=w*(.16+.065*s);Twitch=.4*w*q;break;
            case 23:
                tilt=w*(ham?5:-3)*u;Dip=w*(.21+.06*q);Twitch=w*Math.Sin(7*a);Blink=t>.49&&t<.65;Look=w*(ham?1.8:1.1)*s;break;
            case 24:
                head46=w*(-3+3*u);tilt=w*2;Dip=w*(.11+.05*q);Blink=t>.29&&t<.67;
                swell46=.021*w*(1+.8*s);Twitch=.36*w*q;break;
            case 25:
                Blink=w>.2;head46=w*(-8+1.8*s);tilt=w*(-4+1.2*v);stretch46-=w*(.075+.02*q);
                Dip=w*(.18+.03*s);Twitch=.15*w*q;break;
            case 26:
                head46=w*(-6+2.5*s);Dip=w*(.21+.065*q);Look=w*1.65;tilt=4*w;Twitch=w*.4*s;break;
            case 27:
                Look=w*1.5*s;Dip=w*(.18+.046*q);tilt=w*3*u;head46=-4*w*s;Twitch=w*.3*Beat;break;
            case 28:
                Look=w*1.9*Math.Sin(a-.7);head46=w*6*u;Dip=w*(.12+.045*q);Blink=t>.58&&t<.67;break;
            case 29:
                shift46-=6*w;Look=w*1.8;tilt=-w*(4+1.8*s);head46=6*w*q;Twitch=.5*w*Beat;break;
            case 30:
                shift46-=4*w;tilt=w*(-5+2*Beat);Bounce=w*weight*3.5*Math.Abs(Beat);
                Look=-w*1.8;Twitch=.7*w*Beat;head46=w*3.1*Beat;break;
            case 31:
                Look=1.7*w;head46=6*w*Water46;Dip=w*(.11+.065*s);tilt=w*2.5;shift46-=4*w;break;
            case 32:
                shift46-=4*w;head46=-w*(7+3*u);tilt=-w*(3+2*q);Look=1.95*w;Blink=t>.74&&t<.78;break;
            case 33:
                shift46-=4*w*v;tilt=w*(6-13*Plane46);head46=w*3*s;Look=w*(-.9+2.8*Plane46);Twitch=.34*w*Beat;break;
            case 34:
                head46=w*(owl?3.4:mouse?1.9:2.3)*u;Dip=w*(.08+.03*q);
                Look=w*(mouse?1.55:owl?1.85:.68)*Math.Sin(2*a-.5);
                Twitch=w*(ham?.72:.26)*Math.Sin((ham?7:4)*a);Blink=t>.68&&t<.715;break;
        }
        // Keep action entry/exit continuous, including rare non-looped reaction poses.
        if(w<.14)Blink=false;
    }
    // Geometric anchors are shared by the prop and the contact point. m=+1 is left.
    void Contact46(int m,ref double x,ref double y){
        double a=Cycle,w=power,tx=46-m*14,ty=69;
        bool left=m==1,ham=LiveHam46,mouse=RodentMouse;
        switch(Trick){
            case 14:
                if(ham){tx=46-m*(24+Cheek46(m)*4);ty=59+2*Game46;}
                else if(mouse){tx=46-m*15;ty=68+m*3*Math.Sin(2*a);}
                break;
            case 15:
                if(ham){tx=46-m*(22+4*Math.Sin(4*a+.77*m));ty=50+5*Math.Cos(4*a+.77*m);}
                else if(mouse&&!left){tx=69-2*Math.Cos(2*a);ty=44+Glass46;}
                break;
            case 16:tx=46-m*(mouse?16:12);ty=Seed46+3+m*Game46;break;
            case 17:
                if(ham){tx=46-m*26;ty=76+2*Math.Sin(a+m);}
                else{tx=46-m*(12+2*Math.Cos(3*a));ty=66+4*Key46(m);}
                break;
            case 18:tx=46-m*(mouse?15:ham?10:14);ty=mouse?SignY46+8:ham?64+2*m*Beat:69+Game46;break;
            case 19:
                if(mouse){tx=46-m*21;ty=61-2*m*Beat;}
                else{tx=46-m*18;ty=66+Nap46+m;}
                break;
            case 20:case 21:
                if(Trick==21&&!left)break;
                if(Coat<0){tx=Trick==21?13+3*Math.Sin(2*a):46-m*(34+4*Raise46);ty=Trick==21?41-12*Raise46:39-12*Raise46+6*m*Math.Sin(a);}
                else{
                    double up=Trick==20?Raise46:.52+.48*Math.Sin(3*Cycle);
                    tx=46-m*((RodentMouse?33:37)+3.1*up);
                    ty=53.9-6.5*up-1.35*m*Math.Sin(Cycle);
                }
                break;
            case 22:tx=left?25:62+Study46;ty=left?70:66-3*Game46;break;
            case 23:
                tx=46-m*10+(ham?14*Smooth((Progress-.32)*4):0);ty=63+1.6*Twitch;break;
            case 24:tx=47-m*10;ty=68+Water46;break;
            case 25:tx=46-m*21;ty=69+Nap46+2*m;break;
            case 26:tx=left?31:62;ty=left?70:67+2*Game46;break;
            case 27:tx=left?27:65+3*Math.Cos(a);ty=left?69+2*Beat:68-3*Game46;break;
            case 28:tx=46-m*23;ty=71+m*Game46;break;
            case 29:tx=left?32:65;ty=left?68:PointerY46;break;
            case 30:tx=left?29:69;ty=left?66+4*Beat:61-1.2*Beat;break;
            case 31:tx=left?38:WaterX46-9;ty=left?69:66-2*Water46;break;
            case 32:tx=left?44:69;ty=left?67:57-2*Math.Cos(a);break;
            case 33:tx=left?31:56+16*Plane46;ty=left?69:64-16*Plane46;break;
            case 34:tx=46-m*(mouse?12:ham?8:22);ty=mouse?67+3.2*Key46(m):ham?Seed46+1:72+Game46*m;break;
        }
        x+=(tx-x)*w;y+=(ty-y)*w;
    }
}
}
