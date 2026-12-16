using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
namespace OwlStudio {
partial class Bird {
    // These fields are intentionally per-view. A catalog preview never mutates Pet.Dress or favorites.
    int weatherSky46,weatherSeason46;
    Weather46Beat weatherAction46;
    public bool Weather46Sleeping;
    public void Weather46Set(int sky,int season,bool asleep,Weather46Beat action){
        if(weatherSky46==sky&&weatherSeason46==season&&Weather46Sleeping==asleep&&weatherAction46==action)return;
        weatherSky46=sky;weatherSeason46=season;Weather46Sleeping=asleep;weatherAction46=action;
        InvalidateVisual();
    }
    // Called within the normal action layer, before the front paws. Use the same pose solver
    // as the hands/wingtips so an ice cream travels with the paw instead of floating nearby.
    bool Weather46Props(DrawingContext d){
        if(weatherAction46==null||Trick!=weatherAction46.Gesture)return false;
        string key=weatherAction46.Prop;
        bool freeHead=Dress[1]==0&&Dress[2]==0&&Dress[3]==0;
        bool freeBody=Dress[0]==0&&Dress[4]==0;
        if(Weather46Ink.Attached(key)){
            double x=32,y=67,u=60,v=67;
            Contact46(1,ref x,ref y);Contact46(-1,ref u,ref v);
            if((key=="nightcap"||key=="shades"||key=="hat")&&freeHead){
                FacePose(d);Weather46Ink.Head(d,key,Progress);d.Pop();
            }else Weather46Ink.Grip(d,key,Progress,x,y,u,v,freeBody);
            return true;
        }
        // Walking or watching weather borrows the body pose, not its usual suitcase or telescope.
        return Trick==30||Trick==32||key=="snowman"||key=="breath"||key=="bubbles";
    }
    public void DrawWeather46(DrawingContext d){
        if(weatherSky46==0&&weatherSeason46==0&&!Weather46Sleeping&&weatherAction46==null)return;
        bool play=weatherAction46!=null&&Trick==weatherAction46.Gesture;
        Weather46Ink.Frame(d,weatherSky46,weatherSeason46,Weather46Sleeping,play?weatherAction46.Prop:null,play?Progress:0);
    }
}
// Hand-drawn miniatures, reused on both the pinned preview and header. The clip is inside the
// original Bird's 104-unit box. Idle frames have no animation or independent render callback.
static class Weather46Ink {
    const string Ink="#3C526D",Blue="#60AFD7",Mint="#63B9A5",Aqua="#B4E9F1",Milk="#FFF8E8";
    const string Pink="#F68B98",Gold="#F5B454",Lemon="#FFE091",Lilac="#9C98D6",Leaf="#5D9873";
    static readonly Dictionary<string,SolidColorBrush> colors=new Dictionary<string,SolidColorBrush>();
    static readonly Dictionary<string,Geometry> paths=new Dictionary<string,Geometry>();
    static readonly Dictionary<string,Pen> lines=new Dictionary<string,Pen>();
    static readonly RectangleGeometry bounds=new RectangleGeometry(new Rect(-5,-14,102,101));
    static Weather46Ink(){bounds.Freeze();}
    static SolidColorBrush B(string c){
        SolidColorBrush b;
        if(!colors.TryGetValue(c,out b)){b=Paint.B(c);colors.Add(c,b);}return b;
    }
    static void P(DrawingContext d,string c,string path){
        Geometry g;if(!paths.TryGetValue(path,out g)){g=Geometry.Parse(path);g.Freeze();paths.Add(path,g);}
        d.DrawGeometry(B(c),null,g);
    }
    static void O(DrawingContext d,string c,double x,double y,double rx,double ry){
        d.DrawEllipse(B(c),null,new Point(x,y),rx,ry);
    }
    static void L(DrawingContext d,string c,double x,double y,double xx,double yy){
        Pen pen;if(!lines.TryGetValue(c,out pen)){
            pen=new Pen(B(c),1.42){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            pen.Freeze();lines.Add(c,pen);
        }
        d.DrawLine(pen,new Point(x,y),new Point(xx,yy));
    }
    static void At(DrawingContext d,double x,double y,double scale=1,double angle=0){
        double a=angle*Math.PI/180,h=Math.Cos(a)*scale,v=Math.Sin(a)*scale;
        d.PushTransform(new MatrixTransform(h,v,-v,h,x,y));
    }
    static void Spark(DrawingContext d,string c,double x,double y,double z){
        At(d,x,y,z);P(d,c,"M0 -5 Q1 -1 4 0 Q1 1 0 5 Q-1 1 -4 0 Q-1 -1 0 -5Z");d.Pop();
    }
    static void Snow(DrawingContext d,double x,double y,double z,double angle){
        At(d,x,y,z,angle);
        for(int i=0;i<6;i++){
            At(d,0,0,1,i*60);L(d,Aqua,0,0,0,-7);L(d,Milk,-2,-5,0,-3.5);L(d,Milk,2,-5,0,-3.5);d.Pop();
        }
        O(d,Blue,0,0,1.4,1.4);d.Pop();
    }
    static void Cloud(DrawingContext d,bool heavy){
        P(d,heavy?"#6C7EA3":Blue,"M-6 5 C-13 5 -12 -4 -6 -4 C-4 -12 7 -10 7 -3 C14 -3 13 5 7 5Z");
        P(d,heavy?"#A7B6D5":"#F5FCFF","M-6 3 C-11 3 -10 -3 -5 -3 C-3 -10 6 -8 6 -2 C12 -2 11 3 6 3Z");
        L(d,Milk,-5,-2,-3,-4);
    }
    static void Sun(DrawingContext d,double theta){
        At(d,0,0,1,theta);
        for(int i=0;i<8;i++){At(d,0,0,1,i*45);L(d,Gold,0,-7.5,0,-10);d.Pop();}
        O(d,Gold,0,0,6,6);O(d,Lemon,-.8,-1,5,4.5);O(d,Milk,-2,-2.5,1.5,1.2);d.Pop();
    }
    static void Wind(DrawingContext d,double sway){
        At(d,1.8*sway,0);
        P(d,Blue,"M-10 -3 H4 Q8 -3 7 -5 Q6 -7 4 -6 L3 -5 Q2 -8 6 -8 Q10 -8 10 -5 Q10 -1 5 -1 H-10Z");
        P(d,Aqua,"M-12 1 H5 Q9 1 8 5 Q7 8 3 6 L4 4 Q6 6 6 4 Q6 3 4 3 H-12Z");
        L(d,Mint,-7,6,-1,6);d.Pop();
    }
    public static void Sky(DrawingContext d,int sky,double t){
        double a=Math.Sin(t*Math.PI*2);
        switch(sky){
            case 1:Sun(d,t*45);break;
            case 2:case 3:case 4:
                Cloud(d,sky==3);
                if(sky==4){for(int i=0;i<3;i++)Snow(d,-6+i*6,8+(i%2)*4+a,.42,60*t+15*i);}
                else for(int i=0;i<(sky==3?5:3);i++){
                    double x=-7+i*(sky==3?3.7:7),y=7+((t*2+i*.42)%1)*6;
                    L(d,sky==3?Blue:Aqua,x,y,x-1.6,y+(sky==3?4:2.7));
                }
                break;
            case 5:Wind(d,a);break;
            case 6:At(d,-3,-1,.76);Cloud(d,true);d.Pop();At(d,3+1.8*a,3,.76);Cloud(d,false);d.Pop();break;
            case 7:
                At(d,-4,0,.73);Sun(d,t*45);d.Pop();
                P(d,Milk,"M4 -5 Q4 -9 9 -8 Q11 -8 11 -5 V3 C16 8 10 13 5 10 C1 8 2 5 4 3Z");
                L(d,Pink,7.5,-4+a,7.5,5);O(d,Pink,7.5,6,3,3);break;
            case 8:Snow(d,0,0,1.16,60*t);Spark(d,Milk,8,7,.77);break;
        }
    }
    static void Stem(DrawingContext d,double a){
        L(d,Leaf,-1,8,1,-2);
        At(d,0,0,1,a*8);
        P(d,Mint,"M0 1 Q-9 3 -9 -7 Q-2 -7 0 1Z");P(d,"#A7D66E","M0 0 Q0 -8 9 -9 Q9 -1 0 0Z");L(d,Leaf,0,1,5,-4);d.Pop();
        O(d,"#C58C5F",-1,8,6,1.5);
    }
    static void Flower(DrawingContext d,double x,double y,double z,double angle){
        At(d,x,y,z,angle);for(int i=0;i<5;i++){
            At(d,0,0,1,72*i);P(d,"#FFB8C9","M0 0 Q-6 -4 -2 -7 L0 -6 L2 -7 Q6 -4 0 0Z");d.Pop();
        }O(d,Gold,0,0,2.2,2.2);d.Pop();
    }
    static void Season(DrawingContext d,int season,double t){
        double a=Math.Sin(t*Math.PI*2);
        switch(season){
            case 1:At(d,0,1,.85);Stem(d,a);d.Pop();Flower(d,5,-6,.65,10*a);break;
            case 2:
                At(d,-1,2,.8);Prop(d,"melon",t);d.Pop();
                O(d,"#6FFFF194",5+a*2,-7,4,4);O(d,Lemon,5+a*2,-7,1.7,1.7);break;
            case 3:At(d,-1,1,.76,a*7);Prop(d,"ginkgo",t);d.Pop();At(d,5,-4,.62,-18);Prop(d,"maple",t);d.Pop();break;
            case 4:At(d,0,1,.79);Prop(d,"lamp",t);d.Pop();Snow(d,5,-7,.63,t*60);break;
        }
    }
    static void Mug(DrawingContext d,string c,double a,bool iced){
        if(iced)L(d,Pink,3,-3,5,-11);
        else {L(d,Milk,-3,-7,-2+a,-10);L(d,Milk,2,-8,3-a,-11);}
        O(d,Ink,6,0,4,4);O(d,Aqua,6,0,2,2);
        P(d,Ink,"M-7 -5 H7 L6 5 Q5 8 0 8 Q-6 8 -6 5Z");
        P(d,c,"M-6 -4 H6 L5 5 Q0 9 -5 5Z");
        O(d,iced?Aqua:c==Milk?"#E5DDC1":"#87543B",0,-4,5.9,1.7);
        if(iced){L(d,Milk,-3,-2,-1,-3);L(d,Milk,1,-3,3,-2);}
        else Spark(d,Gold,0,2,.65);
    }
    static void Cap(DrawingContext d,bool night){
        if(night){
            P(d,Lilac,"M-9 3 Q-1 -12 7 -7 L11 -3 Q5 -6 6 4Z");
            O(d,Milk,10,-3,2.2,2.2);Spark(d,Lemon,0,-2,.63);
            P(d,Milk,"M-10 2 Q0 -1 7 3 L7 6 Q0 3 -10 6Z");
        }else{
            P(d,Gold,"M-9 3 Q-7 -9 1 -8 Q8 -7 8 3Z");O(d,Lemon,2,4,11,3);L(d,Ink,-6,1,7,1);
        }
    }
    static void Prop(DrawingContext d,string key,double t){
        double a=Math.Sin(t*2*Math.PI),b=Math.Sin(t*4*Math.PI),u=Math.Sin(t*Math.PI);
        switch(key){
            case "eyes":
                O(d,Aqua,0,-1,2,3);O(d,Milk,-.6,-1.5,.65,1.2);
                Spark(d,Milk,5,-6,.68);break;
            case "yawn":
                P(d,Lemon,"M4 -9 C-9 -8 -10 7 0 9 Q6 10 9 4 Q1 6 -1 -1 Q-2 -5 4 -9Z");
                Spark(d,Milk,5,-4,.7);break;
            case "nap":
                At(d,-3,3-a,1);P(d,Lilac,"M-5 -2 H4 V0 L-1 4 H5 V6 H-5 V4 L0 0 H-5Z");d.Pop();
                At(d,5,-5+a,.7);P(d,Milk,"M-5 -2 H4 V0 L-1 4 H5 V6 H-5 V4 L0 0 H-5Z");d.Pop();break;
            case "dawn":case "sunspot":Sun(d,45*t);Spark(d,Milk,-8+a*4,-7,.72);break;
            case "drop":case "wash":
                P(d,Blue,"M0 -10 Q2 -6 6 0 C13 11 -12 12 -6 0Z");
                P(d,Aqua,"M0 -7 Q3 -4 5 1 Q8 7 0 7 Q-8 7 -4 0Z");O(d,Milk,-2,1,1.5,2);
                if(key=="wash")for(int i=0;i<3;i++)O(d,Aqua,-7+i*6,-8-b*2+i%2*3,1.7,1.7);break;
            case "toast":
                P(d,"#C88C56","M-7 8 V-1 Q-13 -10 0 -10 Q13 -10 7 -1 V8Z");
                P(d,Lemon,"M-5 6 V-2 Q-9 -8 0 -8 Q9 -8 5 -2 V6Z");O(d,Milk,0,-1,4,3.4);O(d,Gold,0,-1,2,2);break;
            case "moonbook":Prop(d,"yawn",t);break;
            case "leafmark":
                P(d,Mint,"M-4 -9 H4 V8 L0 5 L-4 8Z");L(d,Milk,-2,-6,2,-6);Spark(d,Lemon,0,0,.63);break;
            case "pencil":
                At(d,0,0,1,28+12*b);P(d,Gold,"M-2 -8 H2 V6 L0 10 L-2 6Z");L(d,Milk,-1,-5,-1,5);
                O(d,Pink,0,-8,2,1.5);O(d,Ink,0,9,1,1);d.Pop();L(d,Blue,-9,8,-3,8);break;
            case "focus":
                Spark(d,Lemon,0,0,1.15);Spark(d,Milk,5,-5,.65);break;
            case "coffee":Mug(d,"#DCA26F",a,false);break;
            case "milk":Mug(d,Milk,a,false);break;
            case "iced":Mug(d,Blue,a,true);break;
            case "bento":
                P(d,Pink,"M-10 -6 H10 V6 Q0 9 -10 6Z");P(d,Milk,"M-8 -4 H8 V4 H-8Z");
                O(d,Mint,-5,-1,2.8,2.5);O(d,Gold,-3,2,2,2);O(d,Pink,4,0,2.5,2.5);break;
            case "apple":
                O(d,Pink,-2,1,5.6,6.6);O(d,"#EA697F",2,1,5.6,6.6);L(d,Leaf,0,-5,2,-10);
                P(d,Mint,"M0 -6 Q-6 -5 -7 -10 Q-2 -11 0 -6Z");O(d,Milk,-4,-1,1.4,2);break;
            case "pillow":case "blanket":
                P(d,Lilac,"M-10 -8 Q0 -5 10 -8 Q8 0 10 8 Q0 5 -10 8 Q-8 0 -10 -8Z");
                P(d,"#D8CDEE","M-8 -6 Q0 -3 8 -6 Q6 0 8 6 Q0 3 -8 6 Q-6 0 -8 -6Z");
                if(key=="blanket")for(int i=-1;i<=1;i++)L(d,Milk,-5,i*3,5,i*3);
                else Spark(d,Milk,0,0,.85);break;
            case "breath":case "bubbles":
                for(int i=0;i<3;i++){
                    double z=(t+i*.32)%1,x=-5+i*5+2*Math.Sin(z*Math.PI),y=7-z*17,r=2+i*.8;
                    O(d,key=="breath"?"#ADFAFFFF":Blue,x,y,r,r);if(key!="breath")O(d,Aqua,x,y,r-.8,r-.8);
                    O(d,Milk,x-.65,y-.9,.7,.7);
                }break;
            case "walk":
                for(int i=0;i<3;i++){
                    double xx=-7+i*7,yy=4-i*4+b;
                    O(d,Gold,xx,yy,2.6,2);
                    for(int j=-1;j<=1;j++)O(d,Lemon,xx+j*2.1,yy-3+(j==0?-.7:0),1,1.2);
                }break;
            case "sunset":
                O(d,"#EF8C72",0,1,8,8);O(d,Lemon,0,1,6,6);
                P(d,Blue,"M-11 2 Q-4 0 0 2 Q5 4 11 1 V5 Q5 8 -4 6 L-11 5Z");L(d,Milk,-5,4,1,4);L(d,Aqua,1,8,7,8);break;
            case "pack":
                L(d,Ink,-3,-7,0,-10);L(d,Ink,0,-10,3,-7);
                P(d,Mint,"M-8 7 V-3 Q-8 -8 0 -8 Q8 -8 8 -3 V7 Q0 10 -8 7Z");
                P(d,Lemon,"M-6 0 H6 V5 Q0 7 -6 5Z");L(d,Ink,-5,1,5,1);O(d,Gold,4,2,1.2,1.5);break;
            case "lamp":
                O(d,"#6EFFDC76",0,0,11,10);L(d,Ink,0,1,0,7);L(d,Ink,-5,8,5,8);
                O(d,Lemon,0,1,3,3);P(d,Gold,"M-5 -8 H5 L9 1 H-9Z");P(d,Lemon,"M-3 -8 H1 L3 0 H-5Z");
                L(d,Ink,6,1,6,4);O(d,Gold,6,5,1,1);break;
            case "nightcap":case "hat": Cap(d,key=="nightcap");break;
            case "bear":
                O(d,"#BB8758",-6,-6,3.5,3.5);O(d,"#BB8758",6,-6,3.5,3.5);O(d,"#DDAB7D",0,0,8,8);
                O(d,Milk,0,3,4,3);O(d,Ink,-3,-1,1,1.3);O(d,Ink,3,-1,1,1.3);O(d,Ink,0,2,1.4,1);break;
            case "shades":
                O(d,Ink,-5,0,5,4.3);O(d,Ink,5,0,5,4.3);L(d,Ink,-11,-3,11,-3);
                L(d,Aqua,-8,0,-6,-2);L(d,Aqua,2,0,4,-2);break;
            case "umbrella":
                L(d,Ink,0,-11,0,7);L(d,Ink,0,7,-2,9);L(d,Ink,-2,9,-4,7);
                P(d,"#C996D8F0","M-12 0 C-11 -13 11 -13 12 0 Q9 -2 6 1 Q3 -2 0 1 Q-3 -2 -6 1 Q-9 -2 -12 0Z");
                P(d,"#C2EFFFFF","M-6 0 Q-5 -6 0 -10 Q5 -6 6 0 Q3 -2 0 0 Q-3 -2 -6 0Z");
                L(d,Blue,-11,0,-7,-2);L(d,Blue,11,0,7,-2);O(d,Gold,0,-10,1.7,1.7);break;
            case "puddle":
                O(d,Blue,0,4,10,3);O(d,Aqua,0,4,8,2);O(d,Milk,2,4,3,1);
                for(int i=0;i<3;i++)O(d,Blue,-5+i*5,2-u*(i%2==0?6:10),1.5,2);break;
            case "coat":
                P(d,Gold,"M-3 -8 H3 L11 -3 L8 2 L5 0 L8 8 H-8 L-5 0 L-8 2 L-11 -3Z");
                P(d,Lemon,"M-4 -8 L0 -3 L4 -8 L6 -4 L0 -2 L-6 -4Z");
                L(d,Milk,0,-2,0,7);L(d,Milk,2,3,5,3);break;
            case "flake":Snow(d,0,0,1.3,60*t);break;
            case "snowman":
                O(d,Aqua,0,3,8,7);O(d,Milk,0,-5,6,6);O(d,Ink,-2,-6,1,1);O(d,Ink,2,-6,1,1);
                P(d,Gold,"M0 -5 L7 -4 L0 -3Z");L(d,Pink,-6,0,6,0);L(d,Pink,3,0,6,4);O(d,Ink,0,4,1,1);break;
            case "warm":
                P(d,Pink,"M-4 -9 H4 L3 -5 Q8 -4 7 2 V6 Q0 10 -7 6 V-1 Q-7 -4 -3 -5Z");
                L(d,Milk,-3,-6,3,-6);P(d,Milk,"M0 5 L-3 2 Q-5 -2 0 0 Q5 -2 3 2Z");break;
            case "scarf":
                P(d,Pink,"M-10 -6 Q0 -2 9 -7 L11 -1 Q1 5 -11 -1Z");
                At(d,3,-2,1,-10+12*b);P(d,"#D6657E","M0 0 H5 L5 10 H0Z");L(d,Lemon,0,7,5,7);
                for(int i=0;i<3;i++)L(d,Pink,i*2,9,i*2,11);d.Pop();L(d,Lemon,-7,-4,-7,0);break;
            case "gust":Wind(d,a);break;
            case "cloud":case "cloudlet":Cloud(d,false);if(key=="cloudlet")Spark(d,Lemon,7,-6,.7);break;
            case "fan":
                At(d,0,7,1,b*24);L(d,Ink,0,-10,0,2);O(d,Mint,0,-10,7,7);O(d,Aqua,0,-10,5.6,5.6);
                Flower(d,0,-10,.49,b*6);d.Pop();break;
            case "ice":
                P(d,Gold,"M-6 -1 H6 L0 10Z");L(d,Lemon,-3,1,2,4);L(d,Lemon,3,1,-2,4);
                O(d,Pink,0,-4,6,5);O(d,Milk,-2,-7,3,2.3);O(d,"#F16769",2,-9,2,2);break;
            case "petal":
                Flower(d,-1,-2+a*3,.92,a*18);At(d,4,5+2*b,.8,28+a*35);P(d,Pink,"M0 2 Q-6 -4 0 -6 Q6 -4 0 2Z");d.Pop();break;
            case "butterfly":
                for(int i=-1;i<=1;i+=2){
                    d.PushTransform(new ScaleTransform(i*(.72+.24*b),1));
                    P(d,Lilac,"M0 1 Q4 -11 10 -7 Q14 -2 5 1 Q11 2 7 7 Q2 10 0 1Z");
                    O(d,"#F6C4E4",7,-3,2.4,2.4);O(d,Lemon,5,4,1.5,1.5);d.Pop();
                }
                L(d,Ink,0,-3,0,6);L(d,Ink,0,-2,3,-6);L(d,Ink,0,-2,-3,-6);break;
            case "sprout":Stem(d,a);break;
            case "firefly":
                O(d,"#70FFDD72",0,0,8+u*2,8+u*2);O(d,Gold,0,0,3,4);O(d,Lemon,0,1,2.6,2.6);
                O(d,Ink,0,-3,2,2);O(d,Aqua,4,-3+b,3,1.6);O(d,Aqua,-4,-3+b,3,1.6);
                Spark(d,Lemon,7,3,.73);break;
            case "melon":
                P(d,Leaf,"M-11 -4 H11 C9 11 -9 11 -11 -4Z");P(d,"#ADED8D","M-10 -4 H10 C8 8 -8 8 -10 -4Z");
                P(d,Pink,"M-8 -4 H8 C6 6 -6 6 -8 -4Z");O(d,Ink,-4,-2,.65,1);O(d,Ink,0,.5,.65,1);O(d,Ink,4,-2,.65,1);break;
            case "breeze":
                L(d,Ink,0,0,0,9);L(d,Ink,-5,9,5,9);O(d,Blue,0,-2,9,9);O(d,Aqua,0,-2,8,8);
                for(int i=0;i<3;i++){
                    At(d,0,-2,1,t*480+i*120);P(d,Mint,"M0 0 Q-7 -5 -2 -7 Q5 -7 0 0Z");d.Pop();
                }O(d,Milk,0,-2,1.5,1.5);break;
            case "ginkgo":
                L(d,"#B88242",0,1,2,10);
                P(d,Lemon,"M0 5 Q-3 -1 -10 -4 Q-9 -10 -2 -9 L0 -4 L2 -9 Q9 -10 10 -4 Q3 -1 0 5Z");
                L(d,Gold,0,4,-5,-5);L(d,Gold,0,4,5,-5);break;
            case "maple":
                P(d,"#DB6F48","M0 -10 L3 -4 L6 -6 L6 -2 L10 -3 L8 1 L10 3 L4 4 L5 7 L0 5 L-5 7 L-4 4 L-10 3 L-8 1 L-10 -3 L-6 -2 L-6 -6 L-3 -4Z");
                L(d,Gold,0,-5,0,10);L(d,Gold,0,4,6,0);L(d,Gold,0,4,-6,0);break;
            case "chestnut":
                P(d,"#A16A45","M0 -10 C-3 -5 -10 -3 -8 4 C-7 11 8 11 8 4 Q10 -2 0 -10Z");
                O(d,"#DDB684",0,5,7,3);L(d,Lemon,-4,-2,-5,1);break;
            case "cone":
                O(d,"#82533F",0,0,6.5,9);
                for(int i=0;i<3;i++)for(int j=0;j<2;j++){
                    O(d,"#B58054",-3+6*j,-4+i*5,3.3,2.7);L(d,"#DBAA71",-4+6*j,-5+i*5,-2+6*j,-5+i*5);
                }
                P(d,Leaf,"M0 -7 Q-6 -6 -9 -10 Q-3 -12 0 -7Z");break;
            case "welcome":
                P(d,Pink,"M0 8 L-8 0 C-13 -8 -2 -12 0 -5 C2 -12 13 -8 8 0Z");
                O(d,Milk,-5,-4,1.6,1.2);Spark(d,Lemon,8,-7,.85);break;
        }
    }
    public static bool Attached(string key){
        switch(key){
            case "toast":case "bento":case "apple":case "melon":case "ice":case "chestnut":
            case "milk":case "coffee":case "iced":case "wash":case "warm":
            case "bear":case "umbrella":case "coat":case "pack":case "scarf":case "blanket":
            case "nightcap":case "hat":case "shades":case "fan":case "drop":case "flake":
            case "petal":case "ginkgo":case "maple":case "puddle":case "cone":case "snowman":case "pillow":
                return true;
        }
        return false;
    }
    public static void Head(DrawingContext d,string key,double t){
        // On top of the head, never over the pupils. The whole transform follows ear/head motion.
        double wiggle=Math.Sin(t*4*Math.PI);
        At(d,46,key=="shades"?12:4,key=="shades"?1.38:1.86,3*wiggle);
        Prop(d,key,t);d.Pop();
    }
    public static void Grip(DrawingContext d,string key,double t,double x,double y,double xx,double yy,bool freeBody){
        double a=Math.Sin(t*2*Math.PI),b=Math.Sin(t*4*Math.PI),u=Math.Sin(t*Math.PI);
        double mx=(x+xx)*.5,my=(y+yy)*.5;
        switch(key){
            case "umbrella":
                // Tilt a transparent canopy slightly over the right ear. The hook lands on the grip.
                double cx=79+1.2*a,cy=8+1.4*b;
                L(d,Ink,cx,cy+7,82,Math.Max(58,yy));L(d,Ink,82,Math.Max(58,yy),xx,yy);L(d,Gold,xx,yy,xx-2,yy+3);
                At(d,cx,cy,1.49,5*a);Prop(d,key,t);d.Pop();return;
            case "pack":case "cone":
                At(d,xx+4,yy+7,key=="pack"?1.25:1.07,5*b);Prop(d,key,t);d.Pop();return;
            case "puddle":
                At(d,57+4*a,78,1.32);Prop(d,key,t);d.Pop();return;
            case "pillow":
                At(d,mx,my+2,1.9,5*a);Prop(d,key,t);d.Pop();return;
            case "coat":case "blanket":case "scarf":
                if(freeBody){At(d,46,key=="scarf"?65:70,key=="scarf"?1.35:1.78,a*1.7);}
                else {At(d,Math.Min(74,xx+3),Math.Max(59,yy+3),.99,a*6);}
                Prop(d,key,t);d.Pop();return;
            case "nightcap":case "hat":case "shades":
                // Fold the spare hat beside an already occupied slot, outside even the owl's wider glasses.
                At(d,Math.Max(81,Math.Min(84,xx+5)),Math.Max(34,yy),.83,a*8);Prop(d,key,t);d.Pop();return;
            case "fan":
                At(d,x,y-7,1);Prop(d,key,t);d.Pop();return;
            case "drop":case "flake":case "petal":case "ginkgo":case "maple":
                double path=Math.Min(1,t*1.75);path=path*path*(3-2*path);
                // Keep the falling object on the outer side of the face; never cross the eye line.
                At(d,Math.Min(14,x)+2*a*(1-path),y-7-29*(1-path),.83,60*(1-path));
                Prop(d,key,t);d.Pop();return;
            case "snowman":
                At(d,74,68,1.49*(.8+.2*u),-4*b);Prop(d,key,t);d.Pop();
                O(d,Milk,xx,yy-2,3.8,3.8);return;
            case "wash":
                O(d,Blue,mx,my,12,5);O(d,Aqua,mx,my-1.5,11,3.5);
                At(d,mx+2*a,my-7-2*b,.73);Prop(d,key,t);d.Pop();return;
            case "bear":
                O(d,"#C28E64",mx,73,13,9);
                O(d,Milk,mx,73,8,7);O(d,"#D9AC80",mx-13,72,5,4.5);O(d,"#D9AC80",mx+13,72,5,4.5);
                At(d,mx,65+1.25*b,1.09,4*a);Prop(d,key,t);d.Pop();return;
        }
        bool drink=key=="coffee"||key=="iced"||key=="milk";
        double size=drink?1.34:key=="ice"||key=="apple"?1.19:1.08;
        At(d,mx,my+(drink?0:2.5),size,(drink?2:5)*b);Prop(d,key,t);d.Pop();
        if(!drink&&key!="warm"&&t>.37&&t<.83){
            double q=(t-.37)/.46;
            d.PushOpacity(Math.Sin(Math.PI*q));Spark(d,Lemon,mx+11+5*q,my-5-8*q,.72);d.Pop();
        }
    }
    // A tiny prop enters and exits along an eased arc. No write to outfit layers:
    // free head/neck slots allow hats & coats; an occupied slot moves the prop to the side.
    public static void Frame(DrawingContext d,int sky,int season,bool asleep,string key,double t){
        t=Math.Max(0,Math.Min(1,t));
        double a=Math.Sin(t*2*Math.PI),b=Math.Sin(t*4*Math.PI),u=Math.Sin(t*Math.PI);
        d.PushClip(bounds);
        if(sky!=0){
            bool nearLeft=key=="fan"||key=="drop"||key=="flake"||key=="petal"||key=="ginkgo";
            if(nearLeft)d.PushOpacity(1-.84*u);
            At(d,10,1,1.26);Sky(d,sky,t);d.Pop();
            if(nearLeft)d.Pop();
        }
        if(season!=0){At(d,7,73,.96);Season(d,season,t);d.Pop();}
        if(asleep&&key==null){
            At(d,81,0,.91);Prop(d,"nap",0);d.Pop();
            At(d,81,74,.86);Prop(d,"pillow",0);d.Pop();
        }
        if(key!=null){
            double alpha=Math.Min(1,Math.Min(t,1-t)*6);alpha=alpha*alpha*(3-2*alpha);
            d.PushOpacity(alpha);
            if(sky==2||sky==3||sky==4||season==1||season==3){
                for(int i=0;i<4;i++){
                    double f=(t+i*.25)%1,x=i%2==0?1:91,y=10+f*52;
                    x+=2*Math.Sin(2*Math.PI*f);
                    if(sky==2||sky==3)L(d,sky==3?Blue:Aqua,x,y,x-1.7,y+4);
                    else if(sky==4)Snow(d,x,y,.41,120*f);
                    else if(season==1)Flower(d,x,y,.38,72*f);
                    else{At(d,x,y,.38,120*f);Prop(d,i%2==0?"ginkgo":"maple",t);d.Pop();}
                }
            }
            if((key=="dawn"||key=="sunspot")&&sky==1){
                Spark(d,Lemon,85+4*a,16+6*b,1.14);Spark(d,Milk,79+2*a,6+3*b,.79);
                d.Pop();d.Pop();return;
            }
            if(Attached(key)){d.Pop();d.Pop();return;}
            double px=84+1.5*a,py=70-5*u+1.4*b,scale=.96,angle=4*a;
            switch(key){
                case "breath":case "bubbles":px=80+6*u;py=43-16*u;break;
                case "walk":px=76+4*a;py=79;scale=1.08;break;
                case "welcome":case "eyes":case "yawn":case "nap":case "cloud":case "gust":case "dawn":case "moonbook":case "focus":
                    px=82+2*a;py=6+3*b;break;
                case "firefly":case "butterfly":case "cloudlet":case "sunspot":
                    px=82+5*a;py=36-23*u+4*b;break;
            }
            At(d,px,py,scale*(.75+.25*alpha),angle);Prop(d,key,t);d.Pop();
            d.Pop();
        }
        d.Pop();
    }
}
}
