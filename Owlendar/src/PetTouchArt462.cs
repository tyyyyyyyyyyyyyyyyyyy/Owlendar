using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;

namespace OwlStudio {
partial class Bird {
    TapStory462 tapPose462;
    double tapAlpha462,tapLift462,tapSway462;
    public void SetTapStory462(TapStory462 story,double t,bool still){
        tapPose462=story;Angry=false;
        if(story==null){Perform(0,0);return;}
        double f=still?.52:Math.Max(0,Math.Min(1,t));
        double s=still?.83:Smooth(f*6+.14)*Smooth((1-f)*6+.06);
        if(still)LifeTime46(0);
        SetGesture46(story.Trick,f,s);
        tapAlpha462=still?1:Smooth(f*7+.20)*Smooth((1-f)*8+.12);
        tapLift462=still?0:-Math.Sin(f*5.8)*2.4;
        tapSway462=still?0:Math.Sin(f*5.1)*7;
        switch(story.Mood){
        case TapMood462.Curious:Look=1.6*s;head46+=3.1*s;break;
        case TapMood462.Smile:Blink=still||f>.26&&f<.79;Bounce+=1.8*s;break;
        case TapMood462.Pout:Angry=s>.19;Blink=false;Dip+=.06*s;Look=-1.4*s;if(Coat>=0)Twitch+=.10*s;break;
        case TapMood462.Bashful:Blink=still||f>.31&&f<.66;head46-=5*s;Dip+=.08*s;break;
        case TapMood462.Startled:Blink=false;Bounce+=3.6*s;head46+=5*s;if(Coat>=0)Twitch+=.17*s;break;
        case TapMood462.Snooze:Blink=true;Dip+=.13*s;head46-=4*s;break;
        case TapMood462.SideEye:Blink=false;Look=-2.0*s;head46-=2.5*s;break;
        }
        InvalidateVisual();
    }
    void DrawTapStory462(DrawingContext d){
        if(tapPose462==null)return;
        // The small sticker sits outside the expression, including on dark
        // fur and at compact 42-DIP size. It never takes mouse input.
        const string ink="#343D5E",cream="#FFF1D3",pink="#F8A6B5",gold="#FFCB62",mint="#B3E5D2",blue="#ACCBFF";
        int prop=tapPose462.Prop;
        string paper=prop%3==0?cream:prop%3==1?blue:mint;
        if(prop==9||prop==12||prop==14)paper="#FFE1DF";
        d.PushOpacity(tapAlpha462);
        d.PushTransform(new TranslateTransform(83,13+tapLift462));
        d.PushTransform(new RotateTransform(tapSway462));
        V.Oval(d,ink,0,0,11.7,11.3);V.Oval(d,paper,0,-.4,10.3,9.8);
        switch(prop){
        case 0:
            V.Shape(d,ink,"M-7 -4 H7 V5 H-7Z");V.Shape(d,cream,"M-6 -3 H6 V4 H-6Z");
            V.Line(d,ink,-6,-3,0,1,1.2);V.Line(d,ink,6,-3,0,1,1.2);
            V.Oval(d,pink,0,1.6,2.2,2.2);Shine(d,0,1.6,1.9,ink);break;
        case 1:
            Shine(d,-.4,-.3,7,ink);Shine(d,-.4,-.3,5.4,gold);
            V.Oval(d,cream,5,-4,1.1,1.1);V.Oval(d,cream,-5,5,1.05,1.05);break;
        case 2:
            V.Shape(d,ink,"M-5 -4 H5 V5 Q5 7 3 7 H-3 Q-5 7 -5 5Z");
            V.Shape(d,"#CAE9FC","M-4 -2 H4 V5 Q4 6 3 6 H-3 Q-4 6 -4 5Z");
            V.Line(d,ink,-4,-5,4,-5,2.3);
            V.Oval(d,cream,-1,2.2,2.2,1.7);V.Oval(d,cream,1.5,2.7,2.1,1.35);break;
        case 3:
            d.PushTransform(new RotateTransform(26));
            V.Shape(d,ink,"M0 -8 Q6 -5 5 0 Q5 6 0 8 Q-5 5 -5 0 Q-5 -4 0 -8Z");
            V.Shape(d,"#C58A63","M0 -6 Q4 -3 4 1 Q3 5 0 6 Q-3 4 -3 -1 Q-3 -4 0 -6Z");
            V.Line(d,cream,1,-4,-1,4,1.55);d.Pop();
            V.Line(d,pink,-6,0,6,0,2.4);V.Oval(d,pink,-4,-1.7,2.6,1.75);V.Oval(d,pink,4,-1.7,2.6,1.75);break;
        case 4:
            V.Oval(d,ink,0,3,5.1,3.7);
            for(int i=0;i<4;i++)V.Oval(d,ink,i*3.2-4.8,-3+Math.Abs(i-1.5),1.5,2.1);
            V.Oval(d,pink,0,2.5,3.6,2.3);break;
        case 5:
            V.Shape(d,ink,"M-7 -3 H7 V4 Q7 6 5 6 H-5 Q-7 6 -7 4Z");
            V.Shape(d,gold,"M-6 -2 H6 V3 Q6 5 4 5 H-4 Q-6 5 -6 3Z");
            V.Line(d,ink,-7,-2,7,-2,1.4);V.Line(d,pink,-2,-5,-2,4,2.2);
            Shine(d,4,-4,2.7,cream);break;
        case 6:
            V.Shape(d,ink,"M-5 -7 H5 V6 L3 5 1 6 -1 5 -3 6 -5 5Z");
            V.Shape(d,cream,"M-4 -6 H4 V4 L2 3.5 0 5 -2 4 -4 5Z");
            V.Line(d,"#639D92",-2,2,0,-1,1.4);V.Line(d,"#639D92",0,-1,1.5,.5,1.4);V.Line(d,"#639D92",1.5,.5,3,-3,1.4);
            V.Oval(d,pink,-2,-3,1,1);break;
        case 7:
            V.Shape(d,ink,"M-7 0 L5 -6 7 1 6 5 H-7Z");V.Shape(d,gold,"M-6 .7 L5 -4.6 5.7 3.6 H-6Z");
            V.Line(d,cream,-6,.7,5,-3.3,1.3);V.Oval(d,"#C98752",1.6,2,1.1,1.05);V.Oval(d,"#C98752",-3,2.7,1.2,.7);break;
        case 8:
            V.Shape(d,ink,"M-6 -6 L6 0 1 1 3 5 0 7 -3 3 -6 6Z");V.Shape(d,cream,"M-4.8 -4 L3 -.4 -1 .2 1.2 4.3 .4 5 -2.6 1 -4.8 3.2Z");break;
        case 9:
            V.Oval(d,pink,-3.6,1.7,3.1,3.0);V.Oval(d,pink,3.6,1.7,3.1,3.0);
            V.Line(d,ink,-5,-4,-2,-2,1.65);V.Line(d,ink,2,-2,5,-4,1.65);V.Line(d,ink,-1,3,1,3,1.35);break;
        case 10:
            V.Line(d,ink,0,-5,0,1,2.0);V.Oval(d,ink,0,4.0,1.25,1.2);Shine(d,-4,-2,2.45,"#F7FBFF");Shine(d,5,1.5,2.5,"#F7FBFF");break;
        case 11:
            for(int i=-1;i<=1;i++)V.Oval(d,ink,i*4,0,1.33,1.33);break;
        case 12:
            V.Oval(d,pink,-3.5,2,3.2,2.2);V.Oval(d,pink,3.5,2,3.2,2.2);
            V.Line(d,"#AC596D",-5,3,-3,-1,1);V.Line(d,"#AC596D",2,3,4,-1,1);V.Line(d,ink,-3,-3,-1,-4,1.35);V.Line(d,ink,1,-4,3,-3,1.35);break;
        case 13:
            Stroke(d,ink,1.6,"M-5 -3 H-.5 L-5 2 H-.5 M1 -5 H5.9 L1 1 H5.9");break;
        case 14:
            Heart(d,0,-.1,6.3,"#BB516B");Heart(d,0,-.5,4.9,pink);break;
        }
        d.Pop();d.Pop();d.Pop();
    }
}
}
