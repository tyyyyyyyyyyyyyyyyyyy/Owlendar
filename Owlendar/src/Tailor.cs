using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    static void Shine(DrawingContext d,double x,double y,double r,string color){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(r/5,r/5));
        V.Shape(d,color,"M0 -6 Q1 -1 5 0 Q1 1 0 6 Q-1 1 -5 0 Q-1 -1 0 -6Z");d.Pop();d.Pop();
    }
    static void Heart(DrawingContext d,double x,double y,double r,string color){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(r/8,r/8));
        V.Shape(d,color,"M0 -3 C-6 -11 -14 -2 0 8 C14 -2 6 -11 0 -3Z");d.Pop();d.Pop();
    }
    static void Flower(DrawingContext d,double x,double y,double r,string color){
        for(int k=0;k<6;k++)V.Oval(d,color,x+Math.Cos(k*Math.PI/3)*r*.6,y+Math.Sin(k*Math.PI/3)*r*.6,r*.42,r*.42);
        V.Oval(d,"#FFB341",x,y,r*.38,r*.38);
    }
    void Atmosphere(DrawingContext d,int effect,int amount=0,double phase=0,bool front=false){
        if(effect==0)return;
        if(effect>=50){FestivalAura(d,effect,amount,phase,front);return;}
        double wave=2*Math.Sin(amount==0?Trick*Progress*3+Cycle:phase);
        if(effect==6){
            double top=Dress[1]!=0?-12:-5;
            d.DrawEllipse(null,new Pen(Paint.B("#FFDA7F"),2.6),new Point(46,top),25,4);
            if(amount==0)Shine(d,69,top,4,"#FFFAC4");
            else for(int j=0;j<amount;j++){
                double u=phase*.44+j*Math.PI*2/amount;
                Shine(d,46+25*Math.Cos(u),top+4*Math.Sin(u),j==0?3.7:1.8,"#FFFAC4");
            }
        }
        if(effect==30){
            var colors=new[]{"#EE89A7","#FFC079","#FDEAA0","#84D7BD","#ABB6FF"};
            for(int i=0;i<colors.Length;i++)d.DrawEllipse(null,new Pen(Paint.B(colors[i]),3),new Point(46,35),49-i*3,47-i*3);
            for(int i=0;i<amount;i++){
                double u=phase*.28+i*Math.PI*2/amount;Shine(d,46+47*Math.Cos(u),35+45*Math.Sin(u),2.4,"#FFFAC4");
            }
        }
        if(effect>=27&&effect<=29){
            int n=amount==0?6:amount;
            for(int i=0;i<n;i++){
                double x=i%2==0?2+3*Math.Cos(i):90-3*Math.Sin(i),y=2+(i/2)*(amount==0?32:66.0/Math.Max(1,(n-1)/2))+i%2*9+(i%2==0?wave:-wave);
                if(effect==27){V.Oval(d,"#35FDDA73",x,y,7,7);Shine(d,x,y,3.8,"#FFE990");}
                if(effect==28)Heart(d,x,y,4+i%3,"#FF90B4");
                if(effect==29){V.Oval(d,"#EAF6FF",x,y,2.8,2.8);Shine(d,x+6,y+8,2.8,"#BBE6FF");}
            }
        }
    }
    void Garment(DrawingContext d,int kind){
        if(kind==0)return;
        string ivory="#FFF5DB",navy="#273B60",gold="#FFD272";
        d.PushTransform(new ScaleTransform(Coat<0?.87:1,1,46,68));
        d.PushTransform(new TranslateTransform(0,Coat<0?-1:0));
        int special=WardrobeIds.SpecialArtId(kind);
        if(special!=0)SpecialClothes(d,special);
        else if(WardrobeIds.IsMenswear(kind))Menswear(d,kind);
        else if(kind>=9&&kind<=16)SeasonClothes(d,kind);
        switch(kind){
            case 1:
                V.Shape(d,"#344F8A","M17 59 Q46 67 75 59 L82 73 68 80 Q46 88 24 80 L10 73Z");
                V.Shape(d,"#FAF9FF","M16 58 Q46 65 76 58 L71 66 46 77 21 66Z");
                V.Shape(d,"#719DDD","M24 61 L46 72 68 61 46 68Z");
                V.Shape(d,"#ED6475","M42 69 L50 69 54 82 46 79 38 82Z");V.Oval(d,"#FF97A1",46,70,5,3);
                foreach(double x in new[]{20.0,72})V.Line(d,ivory,x-4,71,x+4,73,2);break;
            case 2:
                V.Shape(d,"#C14E7E","M18 57 Q46 64 74 57 L68 67 Q72 70 82 78 Q64 88 46 83 Q28 88 10 78 Q20 70 24 67Z");
                V.Shape(d,"#FFB2CA","M17 58 Q46 66 75 58 L69 67 78 77 Q69 82 61 78 Q54 84 46 79 Q38 84 31 78 Q23 82 14 77 L23 67Z");
                V.Line(d,"#E66496",23,67,69,67,3);Heart(d,46,68,5,ivory);
                foreach(int x in new[]{21,32,45,59,71})V.Oval(d,ivory,x,75,1.5,1.5);
                Flower(d,21,61,5,ivory);Flower(d,71,61,5,ivory);break;
            case 3:
                V.Shape(d,"#E9AD50","M16 57 Q46 65 76 57 L80 72 59 78 33 78 12 72Z");
                V.Shape(d,"#326D68","M21 59 L29 60 33 66 59 66 63 60 71 59 67 70 72 79 Q46 88 20 79 L25 70Z");
                V.Shape(d,"#64A996","M36 70 H56 L55 78 Q46 83 37 78Z");
                V.Oval(d,gold,29,66,2.5,2.5);V.Oval(d,gold,63,66,2.5,2.5);Flower(d,46,75,4,ivory);break;
            case 4:
                V.Shape(d,"#433875","M18 56 Q46 66 74 56 Q80 70 88 79 Q64 87 46 80 Q28 87 4 79 Q12 70 18 56Z");
                V.Shape(d,"#7665B4","M17 56 Q46 67 75 56 L84 77 Q63 84 46 78 Q29 84 8 77Z");
                V.Shape(d,"#534690","M46 62 L57 80 35 80Z");
                d.DrawGeometry(null,new Pen(Paint.B(gold),2),Geometry.Parse("M9 76 Q32 84 46 77 Q60 84 83 76 M18 58 Q46 71 74 58"));
                foreach(int x in new[]{17,32,60,75})Shine(d,x,x==32||x==60?73:69,3,ivory);
                V.Oval(d,gold,46,63,5,5);V.Oval(d,"#89D9EB",46,63,3,3);break;
            case 5:
                V.Shape(d,navy,"M18 56 Q46 63 74 56 L80 73 67 80 Q46 85 25 80 L12 73Z");
                V.Shape(d,ivory,"M25 58 Q46 65 67 58 L59 69 46 78 33 69Z");
                V.Shape(d,"#AB4B52","M42 62 H50 L48 67 51 76 46 80 41 76 44 67Z");
                V.Shape(d,"#526890","M24 58 L42 78 25 70 29 67 21 64Z M68 58 L50 78 67 70 63 67 71 64Z");
                V.Oval(d,gold,66,73,3,3);break;
            case 6:
                V.Shape(d,"#8B4856","M17 58 Q46 66 75 58 L81 73 Q46 94 11 73Z");
                V.Shape(d,"#CA5661","M16 58 Q46 67 76 58 L78 72 Q46 89 14 72Z");
                V.Shape(d,ivory,"M16 65 L26 69 34 66 46 71 58 66 66 69 76 65 77 69 66 74 58 71 46 76 34 71 26 74 15 69Z");
                foreach(int x in new[]{23,38,53,68})V.Oval(d,ivory,x,64,1.4,1.4);break;
            case 7:
                V.Shape(d,"#BD6689","M16 56 Q46 67 76 56 L83 77 68 82 62 76 62 83 H30 V76 L24 82 9 77Z");
                V.Shape(d,"#F495AD","M17 57 L46 64 75 57 80 75 65 76 62 71 30 71 27 76 12 75Z");
                V.Shape(d,ivory,"M25 59 L34 60 46 66 58 60 67 59 45 73Z");
                V.Shape(d,"#7B609C","M26 70 H66 V80 H26Z");V.Line(d,gold,27,75,65,75,2);
                Flower(d,46,75,5,"#FFD1D8");Flower(d,19,69,4,ivory);Flower(d,73,69,4,ivory);break;
            case 8:
                V.Shape(d,"#A56743","M16 57 Q46 67 76 57 L81 74 Q46 90 11 74Z");
                V.Shape(d,"#FFD38C","M22 60 H30 L33 65 59 65 62 60 H70 L68 70 75 78 Q46 87 17 78 L24 70Z");
                V.Shape(d,ivory,"M30 68 H62 L64 78 Q46 83 28 78Z");
                Heart(d,46,74,5,"#D87458");break;
        }
        d.Pop();d.Pop();
    }
    void NewPiece(DrawingContext d,int n){
        const string gold="#FFD174",white="#FFF5DA",ink="#43325F";
        switch(n){
            case 12:
                V.Oval(d,"#FFFBF0",46,2,26,12);V.Shape(d,"#395DA2","M21 4 Q46 11 71 4 L67 13 Q46 17 25 13Z");
                V.Oval(d,gold,46,8,4,4);V.Line(d,white,44,8,48,8,1.6);break;
            case 13:
                V.Shape(d,"#E7A258","M22 10 Q23 -10 46 -10 Q69 -10 70 10Z");
                V.Oval(d,"#F8C673",46,9,37,7);V.Shape(d,"#779868","M23 1 Q46 6 69 1 L71 8 Q46 13 21 8Z");
                Flower(d,25,7,6,white);break;
            case 14:
                V.Shape(d,ink,"M21 9 Q30 -16 47 -14 L65 -8 50 -6 70 9Z");
                V.Shape(d,"#946BC7","M25 0 L63 0 68 7 H22Z");V.Oval(d,"#534383",46,10,35,7);
                Shine(d,48,1,6,gold);V.Oval(d,gold,65,-8,3,3);break;
            case 15:
                V.Shape(d,"#C75262","M19 10 Q20 -9 46 -9 Q72 -9 73 10Z");
                V.Oval(d,white,46,-9,7,6);V.Shape(d,white,"M16 4 Q46 0 76 4 V13 Q46 10 16 13Z");
                for(int x=20;x<76;x+=7)V.Line(d,"#F2BAAB",x,6,x,10,1.5);break;
            case 16:
                V.Oval(d,white,30,2,14,10);V.Oval(d,white,62,2,14,10);V.Oval(d,"#FFFDF5",46,-2,14,13);
                V.Shape(d,"#F4CBA8","M21 5 H71 L68 13 H24Z");Heart(d,46,8,4,"#E56D76");break;
            case 17:case 18:case 19:
                foreach(double x in new[]{31.5,60.5}){
                    if(n==19&&x<40)continue;
                    string rim=n==18?"#FF739A":"#DFAB51";
                    d.PushTransform(new TranslateTransform(x,38));
                    if(n==18)d.DrawGeometry(Paint.B("#22FF7EA9"),new Pen(Paint.B(rim),2.6),Geometry.Parse("M0 -9 C-14 -24 -25 -1 0 14 C25 -1 14 -24 0 -9Z"));
                    else d.DrawEllipse(Paint.B("#185CCEFF"),new Pen(Paint.B(rim),2.2),new Point(),13.8,13.8);
                    V.Line(d,white,-9,-7,-6,-10,1.8);d.Pop();
                }
                if(n==19){for(int k=0;k<9;k++)V.Oval(d,gold,74+4*Math.Sin(.5*k),40+3.3*k,1.25,1.25);}
                else V.Line(d,n==17?gold:"#FF739A",45,36,47,36,2.6);break;
            case 20:
                V.Shape(d,"#DD5157","M64 10 Q75 4 84 12 Q84 22 74 26 Q64 23 64 10Z");
                V.Shape(d,"#629B60","M74 10 Q71 3 66 6 L70 11 63 14 76 14 84 10 76 10 79 4Z");
                foreach(int x in new[]{69,74,79})V.Oval(d,white,x,x==74?21:17,1,1.5);break;
            case 21:V.Shape(d,"#E96896","M73 14 Q51 -6 59 20 L72 17 Q86 32 86 9Z");V.Oval(d,gold,72,15,4,4);break;
            case 22:Flower(d,72,15,11,white);Flower(d,82,21,5,"#FFDD8D");break;
            case 23:V.Shape(d,gold,"M76 6 C56 7 65 32 82 19 Q67 21 76 6Z");Shine(d,81,11,6,"#FFECAC");break;
            case 24:for(int i=0;i<=10;i++)V.Oval(d,white,22+i*4.8,59+10*Math.Sin(i*Math.PI/10),2.5,2.5);Heart(d,46,70,4,"#E1778D");break;
            case 25:
                V.Shape(d,"#CE5141","M20 58 Q46 67 72 58 L72 63 Q46 72 20 63Z");V.Oval(d,gold,46,68,7,7);
                V.Line(d,"#A56635",41,68,51,68,1.6);V.Oval(d,"#96522A",46,71,1.7,1.7);break;
            case 26:
                V.Shape(d,"#72B7A5","M20 57 Q46 68 72 57 L50 76Z");Flower(d,47,67,5,white);break;
        }
    }
}
}
