using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    public LifeAuraStyle[] Aura46;
    bool Slot46(int i){
        return Aura46!=null&&i>=0&&i<2&&i<Aura46.Length&&Aura46[i]!=null&&LifeAuraStyle.Valid(Aura46[i].Effect)
            &&(i==0||Aura46[0]==null||Aura46[0].Effect!=Aura46[i].Effect);
    }
    public int Aura46Count {get{return (Slot46(0)?1:0)+(Slot46(1)?1:0);}}
    public bool HasAura46 {get{return Slot46(0)||Slot46(1);}}
    void Aura46Before(DrawingContext d){RenderAura46(d,false);}
    void Aura46After(DrawingContext d){RenderAura46(d,true);}
    // Soft backplates always stay behind the body. Only individual outer
    // motifs can move to the foreground, clear of the face and headwear.
    void RenderAura46(DrawingContext d,bool front){
        int total=Aura46Count;
        if(total==0)return;
        for(int slot=0;slot<2;slot++){
            if(!Slot46(slot))continue;
            LifeAuraStyle a=Aura46[slot];
            int e=a.Effect;
            bool backplate=e==1||e==2||e==3||e==4||e==8||e==20||e==-50;
            if(a.Foreground!=front&&(front||!backplate))continue;
            int n=Math.Max(2,Math.Min(8,a.Particles));
            double spread=Math.Max(75,Math.Min(115,a.Range))/100.0;
            double rate=Math.Max(0,Math.Min(180,a.Speed))/100.0;
            double clock=timed46?lifeSeconds46:Animated||Trick!=0?Cycle:0;
            double t=clock*rate+slot*2.137;
            double alpha=Math.Max(5,Math.Min(100,a.Opacity))*.01*(total==2?.83:1);
            d.PushOpacity(alpha);
            if(e<0){
                double size=.97+.36*(spread-1);
                if(front)size=Math.Max(.98,size);
                d.PushTransform(new ScaleTransform(size,size,46,38));
                if(!front&&a.Foreground&&e==-50){
                    d.PushTransform(new RotateTransform(-31,46,37));
                    d.DrawEllipse(null,new Pen(Paint.B(Book.ColorOK(a.Color)?a.Color:"#9FADFF"),1.8),new Point(46,37),55,31);
                    d.Pop();
                }else if(a.Foreground==front)DrawLegacyAura46(d,-e,a.Color,n,t,front);
                d.Pop();
            }else{
                string baseColor=Book.ColorOK(a.Color)?a.Color:LifeAuraStyle.Colors[e];
                string light=Paint.Mix(baseColor,"#FFFEF4",.56),dark=Paint.Mix(baseColor,"#35425C",.34);
                if(!front&&backplate)AtmospherePlate46(d,e,t,spread,n,baseColor,light,dark);
                if(a.Foreground==front){
                    for(int i=0;i<n;i++)Orbit46(d,e,i,n,t,spread,front,baseColor,light,dark);
                }
            }
            d.Pop();
        }
    }
    static void Soft46(DrawingContext d,string c,double x,double y,double r){
        d.PushOpacity(.14);V.Oval(d,c,x,y,r,r);d.Pop();
        d.PushOpacity(.23);V.Oval(d,c,x,y,.62*r,.62*r);d.Pop();
    }
    static void StarPath46(int i,int n,double t,double radius,out double x,out double y){
        double a=Math.PI*(.08+.83*i/Math.Max(1,n-1));
        x=46-(39+7*radius)*Math.Cos(a)+1.7*Math.Sin(t*.44+i);
        y=29-(30+5*radius)*Math.Sin(a)+5*Math.Sin(i*4.27)+1.1*Math.Cos(t*.71+i);
    }
    void AtmospherePlate46(DrawingContext d,int e,double t,double radius,int n,string c,string l,string dark){
        double u=Math.Cos(t*.43),v=Math.Sin(t*.52);
        d.PushTransform(new ScaleTransform(.97+.20*(radius-1),.99+.16*(radius-1),46,38));
        if(e==1){
            d.PushTransform(new RotateTransform(-32+3*u,46,37));
            d.PushOpacity(.18);
            V.Shape(d,c,"M-11 28 C19 44 73 12 102 34 Q76 54 14 41 Q1 37 -11 28Z");d.Pop();
            d.PushOpacity(.39);Stroke(d,l,1.3,"M-10 29 C18 45 71 13 101 34");d.Pop();
            for(int k=0;k<n*2;k++){
                double a=k*2.398+t*.19;
                V.Oval(d,k%2==0?c:l,46+51*Math.Cos(a),34+(k%4+2)*Math.Sin(a),1.2,.98);
            }
            d.Pop();
        }else if(e==2){
            d.PushTransform(new RotateTransform(-13+4*v,46,39));
            d.PushOpacity(.48);d.DrawEllipse(null,new Pen(Paint.B(c),1.3),new Point(46,39),49,39);d.Pop();
            d.Pop();
        }else if(e==3){
            for(int j=0;j<3;j++){
                d.PushTransform(new TranslateTransform(0,2*v+j*3));
                d.PushTransform(new RotateTransform(6*Math.Sin(t*.32+j),46,20));
                d.PushOpacity(.27-.04*j);
                V.Shape(d,j==0?c:j==1?"#91AEF3":l,"M-5 8 C6 27 17 -13 35 0 S70 26 96 0 L95 39 Q79 68 40 28 Q18 5 -4 55Z");
                d.Pop();d.Pop();d.Pop();
            }
            d.PushOpacity(.58);Stroke(d,l,1.4,"M-3 20 C18 -9 28 -9 46 8 S77 25 94 7");d.Pop();
        }else if(e==4){
            d.PushTransform(new TranslateTransform(13+2*u,7+1.6*v));
            Soft46(d,c,0,0,17);
            V.Shape(d,c,"M4 -12 C-13 -13 -16 13 2 12 Q9 12 12 5 Q7 9 1 5 Q-6 -1 4 -12Z");
            V.Shape(d,l,"M0 -10 Q-9 -6 -7 3 Q-12 -5 0 -10Z");d.Pop();
        }else if(e==8){
            d.PushTransform(new TranslateTransform(0,1.6*v));
            d.PushOpacity(.72);
            V.Shape(d,c,"M-5 64 Q3 53 15 64 Q31 81 48 68 Q70 54 82 69 Q93 75 96 64 L96 82 Q51 90 -5 80Z");
            V.Shape(d,l,"M-5 64 Q4 55 13 63 Q19 70 13 72 Q11 67 5 68 Q-2 69 -5 77Z M78 66 Q86 55 96 60 V70 Q88 65 78 66Z");
            d.Pop();d.Pop();
        }
        d.Pop();
        if(e==20){
            double lastX=0,lastY=0;
            d.PushOpacity(.58);
            for(int i=0;i<n;i++){
                double x,y;StarPath46(i,n,t,radius,out x,out y);
                if(i!=0)V.Line(d,c,lastX,lastY,x,y,1.1);
                lastX=x;lastY=y;
            }
            d.Pop();
        }
    }
    void Orbit46(DrawingContext d,int e,int i,int n,double t,double radius,bool front,string c,string l,string dark){
        double seed=i*2.399963,side=i%2==0?-1:1;
        double a=i*2*Math.PI/n+t*(e==2?.38:.27);
        double b=t*.77+seed;
        double x=46+Math.Cos(a)*(42+5.5*radius),y=38+Math.Sin(a)*(39+5*radius);
        double r=(.72+.16*Math.Cos(seed)+.08*Math.Sin(b*.62))*(n>=7?.85:1);
        double alpha=1,turn=13*Math.Sin(b);
        if(e==3||e==4||e==5||e==6||e==7||e==10||e==11||e==12||e==15||e==18){
            double u=(i*.61803399+t*(e==3?.044:e==7?.069:.084))%1;
            x=46+side*(35+7.1*radius+4.3*Math.Sin(b*.71));
            y=(e==6||e==10||e==11||e==12)?-7+90*u:83-90*u;
            if(e==3)y=-6+53*u;
            alpha=Smooth(Math.Min(u,1-u)*7);
            if(e==6||e==10||e==11||e==12)turn=57*Math.Sin(b)+14*Math.Cos(b*.6);
        }else if(e==8||e==9){
            double j=(i/2)/(double)Math.Max(1,(n-1)/2);
            x=46+side*(38+6*radius-j*6+1.6*Math.Cos(b));
            y=e==8?76-j*18+2*Math.Sin(b):73-j*59+2*Math.Sin(b);
        }else if(e==20){StarPath46(i,n,t,radius,out x,out y);turn=0;}
        else if(e==14){
            x=46+side*(38+5*radius+5*Math.Sin(b));y=33+34*Math.Sin(seed+.69*t);
            turn=7*Math.Sin(b);
        }else if(e==17||e==19||e==16){
            x=46+side*(38+6*radius+3.5*Math.Cos(b));
            y=2+68*(i/2)/(double)Math.Max(1,(n-1)/2)+5*Math.Sin(b);
        }
        // Never let a foreground ornament drift over the expression.
        if(y>16&&y<61&&Math.Abs(x-46)<(front?41:37))x=46+(x<46?-1:1)*(front?41:37);
        if(front&&y>=61&&y<=80&&Math.Abs(x-46)<30)y=Math.Max(y,80);
        d.PushOpacity(alpha);
        d.PushTransform(new TranslateTransform(x,y));
        d.PushTransform(new RotateTransform(turn));
        d.PushTransform(new ScaleTransform(r,r));
        AuraMotif46(d,e,i,b,c,l,dark);
        d.Pop();d.Pop();d.Pop();d.Pop();
    }
}
}
