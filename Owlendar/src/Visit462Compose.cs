using System;

namespace OwlStudio {
public sealed class Visit462Beat {
    public readonly Visit46Frame[] Actors;
    public double PropX,PropY,PropAlpha,Accent,AccentX,AccentY,Progress,CostumeScale;
    public int Prop,Owner=-1,ContactA=-1,ContactB=-1;
    public Visit462Beat(int n){Actors=new Visit46Frame[n];}
}
public static partial class Visit46Director {
    static double Window(double x,double a,double b,double ramp=.11){
        return Ease((x-a)/ramp)*Ease((b-x)/ramp);
    }
    static double Mix462(double a,double b,double n){return a+(b-a)*n;}
    static double Sign462(double v){return Math.Sign(v)==0?1:Math.Sign(v);}
    static double Range462(double a,double floor,double ceiling){return Math.Min(Math.Max(a,floor),ceiling);}
    static void Face(Visit462Beat b,int actor,double x,double energy,double nod=0){
        var p=b.Actors[actor];
        p.FocusX=x;p.Facing=Sign462(x-p.X)*energy;p.Nod=nod;p.Energy=energy;
        b.Actors[actor]=p;
    }
    static void Respond(Visit462Beat b,int actor,double energy,double nod=0,double spring=0,double blink=0,double wing=0){
        var p=b.Actors[actor];
        p.Energy=Math.Max(p.Energy,energy);p.Nod+=nod;p.Stretch=spring;p.Blink=blink;p.Wing=wing;
        b.Actors[actor]=p;
    }
    static void ReachTo(Visit462Beat b,int actor,double x,double y,double strength,int receiver=-1){
        var pi=b.Actors[actor];
        if(strength<=0||pi.Reach>strength)return;
        pi.Hand=Math.Sign(x-pi.X);
        if(pi.Hand==0)pi.Hand=pi.Facing>=0?1:-1;
        pi.Reach=strength;
        pi.HandX=Range462(x,pi.X-b.CostumeScale*.58,pi.X+b.CostumeScale*.58);
        pi.HandY=Range462(y,pi.Y+b.CostumeScale*.17,pi.Y+b.CostumeScale*.89);
        pi.Partner=receiver;
        b.Actors[actor]=pi;
    }
    static double OwnX(Visit46Frame q,int direction,double side){return q.X+direction*.304*side;}
    static double OwnY(Visit46Frame q,double side){return q.Y+.728*side;}
    static void Pass(Visit462Beat b,int a,int c,int prop,double u,double side,double fade){
        var p=b.Actors[a];var q=b.Actors[c];
        double direction=Sign462(q.X-p.X);
        double ax=OwnX(p,(int)direction,side),cx=OwnX(q,(int)-direction,side);
        double ay=OwnY(p,side),cy=OwnY(q,side);
        double x=(p.X+q.X)*.5,y=(ay+cy)*.5-side*.045;
        double send=Ease((u-.11)/.29),take=Ease((u-.50)/.31);
        double propX=Mix462(Mix462(ax,x,send),cx,take),propY=Mix462(Mix462(ay,y,send),cy,take);
        double armA=(1-Ease((u-.52)/.18))*fade,armB=Ease((u-.17)/.24)*fade;
        ReachTo(b,a,u<.50?propX:x,u<.50?propY:y,armA,c);
        ReachTo(b,c,u<.50?Mix462(cx,x,Ease((u-.18)/.21)):propX,u<.50?Mix462(cy,y,Ease((u-.18)/.21)):propY,armB,a);
        Face(b,a,propX,.88*fade,Window(u,.13,.58)*.30);
        Face(b,c,propX,.94*fade,Window(u,.20,.75)*.35);
        Respond(b,c,Window(u,.70,1.0),-.26*Window(u,.73,1.0),.23*Window(u,.66,.97),Window(u,.82,.94,.04));
        b.Owner=u<.41?a:u>.52?c:-1;
        if(u>=.410&&u<=.520){b.ContactA=a;b.ContactB=c;}
        b.Prop=prop;b.PropX=propX;b.PropY=propY;b.PropAlpha=fade;
        b.Accent=Window(u,.40,.62,.045);b.AccentX=x;b.AccentY=y;
    }
    public static Visit462Beat Compose(Visit46Script s,double width,double height,double side,double progress){
        double f=Unit(progress),v=Unit((f-.16)/.68);
        int count=s.Pets.Length,lead=s.Lead,peer=lead==0?1:0;
        var b=new Visit462Beat(count){Prop=s.Prop,PropX=width*.5,PropY=height*.36,Progress=f,CostumeScale=side};
        double fade=Ease(f/.148)*Ease((1-f)/.148),settled=Window(f,.125,.89,.076);
        // Spread changes continuously. Minimum .94 × actor tile, leaves a real
        // space between bodies; only the articulated reaches cross that gap.
        double near=Window(v,.015,.99,.125);
        double gap=(s.Mode==Gift||s.Mode==Relay||s.Mode==Tap||s.Mode==Cover||s.Mode==Photo)?Mix462(1.35,.945,near):
            (s.Mode==Inspect||s.Mode==Story||s.Mode==Board||s.Mode==Think)?Mix462(1.35,.998,near):1.34;
        gap=Math.Min(side*gap,(width-side)/(count-1));
        double walkSlide=side*.49*(1-fade),floor=Math.Max(0,(height-side-10)*.56);
        double group=s.Mode==Follow?side*(.54*Ease((v-.14)*1.4)-.22)*settled:
            s.Mode==Steps?side*.17*Math.Sin(Math.PI*2*v)*settled:0;
        double mid=width*.5+group;
        for(int i=0;i<count;i++){
            double rank=i-(count-1)*.5,dir=Math.Sign(rank);
            int toward=i==lead?peer:lead;
            double px=mid+rank*gap+dir*walkSlide;
            if(s.Mode==Follow&&count==2&&i!=lead)px-=side*.22*Window(v,.14,.63);
            var q=new Visit46Frame{
                X=Range462(px,side*.5,width-side*.5),Y=floor,Opacity=fade,
                Gesture=settled<=0?0:s.Actions[i],GestureProgress=v,
                Motion=Math.Max((1-settled)*(.20+.63*Math.Sin(Math.PI*fade))*fade,Math.Abs(dir)*near*(1-near)*2.3),
                Facing=f<.5?-dir:dir,FocusX=width*.5,Energy=.20*settled,Partner=toward
            };
            if(i==0&&s.Mode==Cover)q.Y=Math.Max(0,floor-side*.06*near);
            else if(i!=0&&s.Mode==Cover)q.Y=Math.Min(height-side,floor+side*.10*near);
            if(i==1&&count==3)q.Y=Math.Max(0,q.Y-side*.03*settled);
            b.Actors[i]=q;
        }
        if(settled<=0)return b;
        for(int i=0;i<count;i++){
            int match=i==lead?peer:lead;
            double aim=b.Actors[match].X;
            Face(b,i,aim,.40*settled,0);
        }
        double entry=Window(v,.0,.30,.07),close=Window(v,.67,1,.09);
        Respond(b,lead,entry,.08*entry,.18*entry);
        Respond(b,peer,Window(v,.12,.39),-.15*Window(v,.12,.39));
        Respond(b,lead,close,.16*close,0,Window(v,.87,.95,.02));
        switch(s.Mode){
            case Gift:
                Pass(b,lead,peer,s.Prop,v,side,Window(v,.07,.97,.11));break;
            case Relay:
                if(count==2){
                    if(v<.53)Pass(b,lead,peer,2,Unit((v-.02)/.51),side,Window(v,.025,.52,.075));
                    else Pass(b,peer,lead,1,Unit((v-.52)/.47),side,Window(v,.535,.99,.07));
                }else{
                    if(v<.54)Pass(b,0,1,8,Unit(v/.56),side,Window(v,.03,.90,.12));
                    else Pass(b,1,2,8,Unit((v-.629)/.35),side,Window(v,.03,.96,.12));
                    // The centre animal does not teleport the berry between its
                    // hands: bridge the left and right wrist across its bib.
                    double bridge=Window(v,.475,.629,.065);
                    if(bridge>0){
                        var midPet=b.Actors[1];double u=Ease((v-.475)/.154);
                        double bx=midPet.X+side*.31*(u*2-1),by=midPet.Y+side*(.726-.052*Math.Sin(u*Math.PI));
                        b.PropX=bx;b.PropY=by;b.PropAlpha=1;b.Owner=1;b.ContactA=b.ContactB=-1;
                        midPet.Reach=0;b.Actors[1]=midPet;ReachTo(b,1,bx,by,1,u<.55?0:2);
                    }
                }break;
            case Inspect:
                b.PropAlpha=Window(v,.10,.89);b.PropX=(b.Actors[lead].X+b.Actors[peer].X)*.5;
                b.PropY=(OwnY(b.Actors[lead],side)+OwnY(b.Actors[peer],side))*.5;
                for(int i=0;i<count;i++){
                    double w=Window(v,i==lead?.20:.43,i==lead?.55:.78,.10);
                    Face(b,i,b.PropX,.90,.43*w);Respond(b,i,w,.13*w*Math.Sin(v*43),-.10*w,Window(v,.52+.06*i,.59+.06*i,.035));
                    if(i==lead)ReachTo(b,i,b.PropX,b.PropY,.93*w,peer);
                }break;
            case Story:
            case Board:
                b.PropAlpha=Window(v,.07,.96);
                int speaker=count==3?RangeIndex(v<.47?0:v<.77?1:2,count):v<.61?lead:peer;
                double cite=Window(v,.21,.77,.11);
                b.PropX=count==3?b.Actors[1].X:(b.Actors[lead].X+b.Actors[peer].X)*.5;
                b.PropY=OwnY(b.Actors[peer],side)+(s.Mode==Board?.084:.04)*side;
                for(int i=0;i<count;i++){
                    double to=i==speaker?b.PropX:b.Actors[speaker].X;
                    Face(b,i,to,.72,i==speaker?.12*Window(v,.18,.71):.41*Window(v,.43+.06*i,.67+.06*i));
                    if(i==speaker||s.Mode==Story&&i==lead)
                        ReachTo(b,i,b.PropX+side*(i==0?-.11:.11),b.PropY+side*.04,.87*cite,i==speaker?peer:speaker);
                    if(i!=speaker)Respond(b,i,.68,.10*Math.Sin(13*v+i)*Window(v,.29,.72),0,Window(v,.54+.08*i,.60+.08*i,.025));
                }
                if(s.Mode==Board){
                    double active=Window(v,.06,.95);
                    for(int j=0;j<count;j++){
                        var z=b.Actors[j];double pulse48=.5+.5*Math.Sin(v*35-j*2.3);
                        if(j==speaker){
                            z.Nod+=.26*pulse48*active;z.Stretch+=.40*pulse48*active;
                            z.Wing=.63*active;z.Y=Math.Max(0,z.Y-side*.068*pulse48*active);
                            z.HandY-=side*.10*pulse48;
                        }else{
                            z.Nod+=.30*pulse48*active;z.Blink=Math.Max(z.Blink,Window(v,.19+j*.22,.26+j*.22,.03));
                        }
                        b.Actors[j]=z;
                    }
                }
                b.Owner=speaker;b.Accent=s.Mode==Board?.65*Window(v,.43,.74):.45*Window(v,.43,.71);b.AccentX=b.PropX;b.AccentY=b.PropY-side*.19;
                break;
            case Steps:
                b.Prop=0;
                for(int i=0;i<count;i++){
                    double rhythm=Math.Sin(17*v-(i==lead?0:2.0))*Window(v,.18,.82);
                    Face(b,i,i==lead?b.Actors[peer].X:b.Actors[lead].X,.70);
                    Respond(b,i,.52,.09*rhythm,.64*rhythm);
                }
                double beat=Window(v,.43,.61,.05);
                b.Accent=beat;b.AccentX=b.PropX;b.AccentY=height*.57;break;
            case Follow:
                b.Prop=0;
                for(int i=0;i<count;i++){
                    var q=b.Actors[i];double order=count==2?(i==lead?0:.17):(count-1-i)*.09;
                    double w=Window(v,.05+order,.49+order)+.71*Window(v,.68+order*.4,.96);
                    q.Facing=v<.69&&w<.35&&i==lead?-1:1;q.Motion=Math.Max(q.Motion,.84*w);
                    q.FocusX=q.X+side*q.Facing; b.Actors[i]=q;
                    Respond(b,i,w,Window(v,.47+order*.4,.66+order*.4)*.26);
                }
                double wait=Window(v,.43,.72,.06);
                ReachTo(b,lead,b.Actors[lead].X-side*.36,OwnY(b.Actors[lead],side)-side*.14,wait,peer);
                b.Accent=wait*.65;b.AccentX=b.Actors[lead].X-side*.39;b.AccentY=b.Actors[lead].Y+.34*side;break;
            case Cover:
                b.Prop=0;
                double shelter=Window(v,.17,.83,.13);
                double coverX=Mix462(b.Actors[lead].X,b.Actors[peer].X,.60);
                double coverY=b.Actors[peer].Y+side*.29;
                ReachTo(b,lead,coverX,coverY,shelter,peer);
                Face(b,lead,b.Actors[peer].X,.70);
                Face(b,peer,b.Actors[lead].X,.68,.43*shelter);
                Respond(b,peer,.88,.17*shelter,-.34*shelter,Window(v,.43,.77));
                b.Accent=shelter*.72;b.AccentX=coverX;b.AccentY=coverY-side*.19;break;
            case Mimic:
                b.Prop=0;
                for(int i=0;i<count;i++){
                    double lift=Window(v,i==lead?.12:.40,i==lead?.58:.87,.12),fan=lift*(.69+.31*Math.Sin(v*49));
                    var q=b.Actors[i];Respond(b,i,.63,-.11*fan,.41*fan,0,i==lead?fan:0);
                    if(i!=lead)ReachTo(b,i,q.X-(i==0?-1:1)*.39*side,OwnY(q,side)-.29*side,fan,lead);
                }break;
            case Stars:
            case Fireworks:
                b.PropAlpha=Window(v,.15,.91);
                b.PropX=width*.5+(.18+.06*Math.Sin(v*8))*side;
                b.PropY=height*.16;
                for(int i=0;i<count;i++){
                    double of=.115*Math.Abs(i-lead);
                    double myst=Window(v,.12+of,.91,.13);
                    Face(b,i,b.PropX,.63*myst,-.32*myst);
                    Respond(b,i,.80,-.10*myst,.25*Window(v,.47+of,.68+of),Window(v,.71+of,.78+of,.035));
                    double there=Window(v,.26+of,.66+of);
                    if(i==lead||s.Mode==Fireworks)ReachTo(b,i,Mix462(b.Actors[i].X,b.PropX,i==lead?.36:.32),b.Actors[i].Y+.5*side,there,peer);
                }break;
            case Think:
                b.Prop=0;
                for(int i=0;i<count;i++){
                    double nod=Window(v,i==lead?.22:.41,i==lead?.59:.79,.12);
                    Face(b,i,b.Actors[i==lead?peer:lead].X,.76,.38*nod);
                    Respond(b,i,nod,.12*nod,-.18*nod,Window(v,.44+.07*i,.59+.07*i,.065));
                }
                b.Accent=.68*Window(v,.49,.80);b.AccentX=b.PropX;b.AccentY=height*.28;break;
            case Tap:
                b.Prop=0;
                int a=v<.56?0:1,c=a+1;
                double wv=Unit((v-(a==0?.07:.55))/(a==0?.45:.39)),hit=Window(wv,0,1,.23);
                var q1=b.Actors[a];var q2=b.Actors[c];
                double tx=(q1.X+q2.X)*.5,ty=(OwnY(q1,side)+OwnY(q2,side))*.5-.12*side;
                ReachTo(b,a,tx,ty,hit,c);ReachTo(b,c,tx,ty,hit,a);
                Face(b,a,tx,.80,-.13*hit);Face(b,c,tx,.85,-.18*hit);
                if(hit>=.99){b.ContactA=a;b.ContactB=c;}
                b.Accent=Window(wv,.42,.67,.08);b.AccentX=tx;b.AccentY=ty;break;
            case Photo:
                b.PropAlpha=Window(v,.17,.88);
                b.PropX=width*.5;b.PropY=height*.65;
                for(int i=0;i<count;i++){
                    double n=Window(v,.24,.85,.12);
                    Face(b,i,b.PropX,.22*n,-.07*n);
                    Respond(b,i,n,.05*n*Math.Sin(16*v),.15*n,Window(v,.45,.55,.041));
                }
                b.Accent=Window(v,.54,.76,.07)*.62;b.AccentX=b.PropX;b.AccentY=b.PropY-side*.31;break;
            case Yawn:
                b.Prop=0;
                for(int i=0;i<count;i++){
                    double a0=.10+i*.195,ya=Window(v,a0,a0+.44,.12);
                    var p=b.Actors[i];Face(b,i,i==0?b.Actors[1].X:b.Actors[i-1].X,.65,.45*ya);
                    Respond(b,i,ya,.14*ya,-.40*ya,ya);
                    ReachTo(b,i,p.X+(i==0?1:-1)*side*.18,p.Y+side*.59,.68*ya,i==0?1:i-1);
                }
                b.Accent=.70*Window(v,.58,.94);b.AccentX=b.Actors[count-1].X+side*.25;b.AccentY=height*.29;break;
        }
        return b;
    }
    static int RangeIndex(int n,int max){return Math.Min(max-1,Math.Max(0,n));}
    public static double StillProgress(Visit46Script s){
        double local=s.Mode==Gift?.465:s.Mode==Relay?.248:s.Mode==Tap?.32:s.Mode==Yawn?.74:s.Mode==Photo?.61:.52;
        return .16+.68*local;
    }
}
}
