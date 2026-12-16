using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    static void Butterfly(DrawingContext d,double x,double y,double size){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(size,size));
        foreach(int m in new[]{1,-1}){
            d.PushTransform(new ScaleTransform(m,1));
            V.Shape(d,"#7EAAEE","M0 0 Q-17 -19 -14 -2 Q-13 3 -8 3 Q-15 11 -6 11 Q-1 10 0 3Z");
            V.Oval(d,"#D4F6FF",-8,-2,3,2);V.Oval(d,"#464695",-5,6,2,2);d.Pop();
        }
        V.Oval(d,"#FFE2A2",0,2,1.8,6);d.Pop();d.Pop();
    }
    void SeasonClothes(DrawingContext d,int n){
        const string white="#FFF5DD",gold="#FFDA73",red="#CE4351";
        switch(n){
            case 9:
                V.Shape(d,"#D78426","M16 55 L46 68 76 55 Q85 65 84 78 Q46 91 8 78 Q7 65 16 55Z");
                V.Shape(d,"#FFCA48","M15 55 Q46 69 77 55 L83 75 Q46 86 9 75Z");
                V.Shape(d,white,"M13 59 Q25 52 46 64 Q34 75 13 59 M79 59 Q67 52 46 64 Q58 75 79 59Z");
                V.Line(d,"#E9932D",46,65,46,81,2);
                foreach(int y in new[]{69,76})V.Oval(d,"#96653C",50,y,2,2);
                V.Line(d,white,16,72,25,74,2.5);V.Line(d,white,67,74,76,72,2.5);break;
            case 10:
                V.Shape(d,"#7454B0","M18 57 Q46 68 74 57 L65 68 Q76 69 85 79 Q76 87 66 82 Q46 90 26 82 Q16 87 7 79 Q16 69 27 68Z");
                V.Shape(d,"#AC8CE8","M16 56 Q46 70 76 56 L64 65 L82 77 Q75 84 62 78 Q46 87 30 78 Q17 84 10 77 L28 65Z");
                V.Shape(d,"#E4D6FF","M16 77 L29 66 27 78Z M76 77 L63 66 65 78Z M36 79 L42 66 51 66 56 79Z");
                V.Line(d,"#7C66AF",26,67,66,67,3);Butterfly(d,46,67,.64);
                Shine(d,20,73,3,white);Shine(d,71,74,3,white);break;
            case 11:
                V.Shape(d,"#814B33","M14 56 Q46 68 78 56 L84 74 67 81 46 79 25 81 8 74Z");
                V.Shape(d,"#517AB2","M24 58 L46 68 68 58 72 78 46 84 20 78Z");
                V.Shape(d,"#94C6DA","M22 58 L44 68 34 74 22 64Z M70 58 L48 68 58 74 70 64Z");
                V.Line(d,"#D9AB74",24,77,68,77,3);V.Oval(d,gold,46,77,5,4);
                foreach(double x in new[]{15,19,73,77})V.Line(d,"#CB9255",x,67,x-2,74,2);break;
            case 12:
                V.Shape(d,"#81534B","M19 60 H73 L83 79 Q46 89 9 79Z");
                V.Shape(d,"#B8836C","M18 57 Q46 66 74 57 L79 77 Q46 86 13 77Z");
                foreach(int x in new[]{22,33,44,55,66})V.Line(d,"#DEB497",x,63,x+3,78,2.8);
                V.Line(d,"#F8DBBC",16,72,76,72,2);V.Line(d,"#805D51",17,68,75,68,2);
                V.Shape(d,white,"M18 58 Q36 59 46 63 Q30 77 18 58Z M74 58 Q56 59 46 63 Q62 77 74 58Z");
                break;
            case 13:
                V.Shape(d,"#AC712E","M18 57 Q46 66 74 57 L77 75 Q46 89 15 75Z");
                V.Shape(d,"#FEBE39","M21 58 Q46 66 71 58 L84 76 Q76 83 66 78 Q58 86 46 80 Q34 86 26 78 Q16 83 8 76Z");
                V.Shape(d,"#799047","M18 60 Q46 65 74 60 L70 67 Q46 72 22 67Z");
                Flower(d,46,67,9,"#FFEA88");V.Oval(d,"#964D32",46,67,4,4);
                foreach(int x in new[]{16,29,63,76})V.Oval(d,white,x,74,1.6,1.6);break;
            case 14:
                V.Shape(d,"#2D7770","M18 56 Q46 66 74 56 L86 76 68 82 61 75 V83 H31 V75 L24 82 6 76Z");
                V.Shape(d,"#76BEA5","M19 56 Q46 66 73 56 L81 74 67 77 61 72 H31 L25 77 11 74Z");
                V.Shape(d,"#E1F4DB","M22 58 L30 59 46 67 62 59 70 58 48 74Z");
                V.Shape(d,"#395B61","M27 71 H65 V78 H27Z");V.Line(d,gold,28,74,64,74,1.2);
                V.Oval(d,"#92F0CF",46,74,4,4);
                V.Shape(d,"#347B61","M14 70 Q19 64 23 65 Q20 70 14 70 M18 73 Q21 68 26 69 Q25 73 18 73Z");break;
            case 15:
                V.Shape(d,"#374A78","M14 55 Q46 68 78 55 Q87 64 82 77 Q46 91 10 77 Q5 64 14 55Z");
                V.Shape(d,"#7793C3","M15 58 Q46 71 77 58 L81 73 Q46 88 11 73Z");
                V.Shape(d,"#F0F7FF","M18 55 Q46 67 74 55 L71 63 Q46 76 21 63Z");
                V.Shape(d,"#2D3A68","M35 67 H57 V79 H35Z");V.Line(d,"#84F4E6",39,71,52,71,2);
                V.Oval(d,gold,41,75,1.6,1.6);V.Oval(d,"#FF8D96",49,75,1.6,1.6);
                V.Line(d,white,11,66,22,68,3);V.Line(d,white,70,68,81,66,3);break;
            case 16:
                V.Shape(d,"#8C2539","M17 56 Q46 65 75 56 L83 74 70 80 64 77 Q46 88 28 77 L22 80 9 74Z");
                V.Shape(d,red,"M18 56 L46 64 74 56 80 72 67 76 61 72 60 80 H32 L31 72 25 76 12 72Z");
                V.Shape(d,gold,"M21 57 Q46 67 71 57 L68 62 Q46 72 24 62Z");
                V.Line(d,"#87283B",46,65,46,81,2);V.Line(d,gold,17,69,24,72,3);V.Line(d,gold,68,72,75,69,3);
                Flower(d,31,73,4,white);Flower(d,61,73,4,white);break;
        }
    }
    void SeasonPiece(DrawingContext d,int n){
        const string white="#FFF7E7",gold="#FFCD58",red="#CE4351";
        switch(n){
            case 31:
                V.Shape(d,"#FFCA48","M20 10 C17 -16 73 -16 72 10 Q46 15 20 10Z");
                V.Oval(d,"#FFE290",46,11,32,5);V.Oval(d,"#F48433",46,7,9,4);
                foreach(int x in new[]{37,55})V.Oval(d,"#493535",x,0,2.2,3);break;
            case 32:
                V.Shape(d,"#684DAB","M19 -1 L35 4 46 -13 57 4 73 -1 65 12 H27Z");
                V.Shape(d,"#AC8CE8","M22 1 L38 7 46 -8 54 7 70 1 63 10 H29Z");
                V.Oval(d,white,46,5,4,6);Shine(d,46,5,3,gold);break;
            case 33:
                V.Shape(d,"#A96D45","M21 9 L28 -9 Q34 -15 46 -8 Q58 -15 64 -9 L71 9Z");
                V.Shape(d,"#553546","M24 1 H68 L70 8 H22Z");
                V.Shape(d,"#C98B5B","M9 0 Q46 15 83 0 Q82 15 46 14 Q10 15 9 0Z");
                Shine(d,46,6,7,gold);break;
            case 34:
                V.Oval(d,"#65463B",46,9,23,7);V.Oval(d,"#B8836C",46,3,30,12);
                foreach(int x in new[]{29,39,49,59})V.Line(d,"#E1B095",x,-5,x+4,11,2);
                V.Line(d,"#815048",17,2,75,2,3);V.Oval(d,"#684534",46,-9,4,3);break;
            case 35:
                V.Shape(d,"#559B65","M11 17 Q20 -14 46 0 Q72 -14 81 17 Q46 3 11 17Z");
                for(int i=0;i<5;i++){double x=18+14*i,y=1+Math.Abs(2-i)*4;
                    Flower(d,x,y,9,i%2==0?"#FFD15B":white);V.Oval(d,"#AE672F",x,y,3,3);}
                break;
            case 36:
                V.Shape(d,"#438476","M7 13 L46 -13 85 13 Q46 21 7 13Z");
                V.Shape(d,"#77B996","M7 12 L46 -13 85 12 Q46 11 7 12Z");
                for(int x=18;x<=76;x+=14)V.Line(d,"#ABE3BA",46,-11,x,11,1.6);
                V.Oval(d,"#ECD489",46,-11,5,2.7);break;
            case 37:
                V.Shape(d,"#465E8D","M13 19 C12 -21 80 -21 79 19 L70 19 Q46 -1 22 19Z");
                V.Oval(d,"#7793C3",46,4,28,11);
                V.Shape(d,"#EFFFFF","M41 -8 H51 L54 14 46 12 38 14Z");
                foreach(int x in new[]{13,79}){V.Oval(d,"#B6CEED",x,22,7,11);V.Oval(d,"#354D80",x,22,4,6);}
                break;
            case 38:
                V.Oval(d,"#CE4351",46,3,29,13);V.Oval(d,gold,46,-10,6,5);
                V.Shape(d,"#792F41","M17 5 Q46 9 75 5 V14 Q46 17 17 14Z");
                V.Shape(d,gold,"M46 1 L54 9 46 17 38 9Z");V.Oval(d,red,46,9,3,3);break;
            case 39:
                for(int i=0;i<4;i++){d.PushTransform(new RotateTransform(90*i,70,16));Heart(d,70,11,6,"#67AE78");d.Pop();}
                V.Oval(d,gold,70,16,2,2);break;
            case 40:Butterfly(d,71,13,.86);break;
            case 41:
                V.Shape(d,"#AC4F5F","M41 61 H51 L48 67 52 77 46 81 40 77 44 67Z");
                V.Line(d,white,43,73,49,70,1.5);break;
            case 42:
                d.DrawGeometry(null,new Pen(Paint.B(gold),2),Geometry.Parse("M46 64 C33 50 28 74 46 65 C64 74 59 50 46 64Z M46 64 L52 70 46 76 40 70Z"));
                V.Line(d,gold,46,76,46,81,2.4);V.Oval(d,gold,46,64,3,3);break;
        }
    }
}
}
