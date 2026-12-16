using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    void SpecialClothes(DrawingContext d,int kind){
        string cream="#FFF8E3",gold="#FFCF67",red="#C22841",navy="#323253",jade="#34786C";
        string[] cloth={"#EFEFF9",navy,"#B58762","#363971","#C33149",red,"#FF8D91","#71B89A","#AB83CD","#83C1DD","#FF932F","#3D426D"};
        string main=cloth[kind-17],shadow=Paint.Mix(main,"#2D183A",.32);
        bool cape=kind==20||kind==25||kind==27;
        string outline=cape?"M16 57 Q46 64 76 57 L86 78 Q68 86 46 83 Q24 86 6 78Z":"M18 57 Q46 64 74 57 L81 73 68 80 Q46 88 24 80 L11 73Z";
        V.Shape(d,shadow,outline);
        d.PushTransform(new TranslateTransform(0,-1.7));V.Shape(d,main,outline);d.Pop();
        if(kind==17){
            V.Shape(d,"#94BBCE","M34 58 L46 78 58 58 L46 61Z");
            V.Shape(d,"#FFFFFF","M18 56 L34 56 46 76 27 66 31 63Z M74 56 L58 56 46 76 65 66 61 63Z");
            V.Line(d,"#ACB4D3",46,76,46,81,1.2);
            V.Oval(d,"#5581A1",50,73,1.7,1.7);V.Oval(d,"#5581A1",50,79,1.7,1.7);
            V.Shape(d,"#75A0C9","M14 66 H26 V74 L20 76 14 74Z");
            if(RodentMouse){
                Stroke(d,cream,1.2,"M19 68 H16 V70 H19 V73 H16 M21 68 H24 L22 73");
                V.Line(d,"#62A6A7",67,64,67,69,2);V.Line(d,"#DB7478",71,63,71,69,2);
                V.Shape(d,"#BBCDE4","M63 68 H75 L73 74 H63Z");
            }else if(Coat>=0)Flower(d,20,70,4,gold);
            else V.Shape(d,cream,"M17 73 Q18 66 24 67 Q24 73 17 73Z");
        }else if(kind==18||kind==19){
            string edge=kind==18?gold:"#F4D6A5";
            V.Shape(d,cream,"M25 57 Q46 61 67 57 L46 76Z");
            V.Shape(d,kind==18?"#BD5A6F":"#457775","M42 60 H50 L48 63 51 69 46 74 41 69 44 63Z");
            Stroke(d,edge,3.6,"M23 58 L46 77 69 58");
            if(kind==18){
                V.Shape(d,"#6B7195","M13 68 L19 60 26 79 20 77Z M79 68 L73 60 66 79 72 77Z");
                V.Oval(d,gold,46,80,2,2);
            }else{
                for(int i=0;i<4;i++){
                    double x=18+i*17;
                    d.PushTransform(new TranslateTransform(x,72));V.Shape(d,i%2==0?edge:shadow,"M-4 0 L0 -5 4 0 0 5Z");d.Pop();
                }
                Stroke(d,cream,1.4,"M25 78 Q46 85 67 78");
            }
        }else if(kind==20||kind==25){
            Stroke(d,gold,2.1,"M12 76 Q46 85 80 76 M18 57 Q46 70 74 57");
            V.Shape(d,shadow,"M14 56 Q46 62 78 56 L71 65 46 68 21 65Z");
            for(int i=0;i<5;i++)Shine(d,18+14*i,72+3*(i%2),i%2==0?4:2.5,cream);
            if(kind==25)Heart(d,46,64,6,"#FFA4B7");else Shine(d,46,64,6,gold);
        }else if(kind==21){
            Stroke(d,cream,5.4,"M46 61 V81 M21 76 Q46 85 71 76");
            Stroke(d,"#4E2839",5,"M16 69 Q46 76 76 69");
            V.Shape(d,gold,"M39 69 H53 V77 H39Z");V.Shape(d,"#4E2839","M42 71 H50 V75 H42Z");
            for(int i=0;i<9;i++)V.Oval(d,cream,18+7*i,57+5*Math.Sin(i*Math.PI/8),5,4);
        }else if(kind==22){
            V.Shape(d,"#9B182F","M25 55 Q46 59 67 55 V61 Q46 67 25 61Z");
            Stroke(d,gold,1.9,"M25 56 Q46 62 67 56 M25 61 Q46 67 67 61 M46 59 V82");
            for(int i=0;i<3;i++){
                double y=65+i*6;V.Line(d,gold,40,y,52,y,1.8);
                V.Oval(d,gold,40,y,2,1.8);V.Oval(d,gold,52,y,2,1.8);V.Oval(d,cream,46,y,1.7,1.7);
            }
            foreach(double x in new[]{20.0,72})Flower(d,x,69,4.7,gold);
        }else if(kind==23||kind==26){
            Stroke(d,cream,4,"M20 57 Q45 65 59 80 M72 57 Q53 63 33 79");
            Stroke(d,gold,2,"M20 56 Q45 64 59 79 M72 56 Q53 62 33 78");
            V.Shape(d,kind==23?"#D44B57":"#456F9B","M23 71 Q46 76 69 71 V77 Q46 83 23 77Z");
            Flower(d,46,76,5,kind==23?cream:gold);Flower(d,21,68,4,gold);Flower(d,70,65,3,cream);
        }else if(kind==24){
            V.Shape(d,jade,"M12 63 Q54 64 70 79 Q46 89 13 73Z");
            V.Shape(d,"#9FDA91","M80 59 Q51 62 27 80 Q61 84 80 72Z");
            Stroke(d,cream,2,"M24 57 L56 81 M69 57 L35 81 M14 69 Q46 76 78 69");
            V.Oval(d,gold,46,73,4,4);
        }else if(kind==27){
            V.Shape(d,navy,"M10 54 Q46 66 82 54 L70 69 60 62 46 73 32 62 22 69Z");
            V.Shape(d,"#78A271","M39 59 L46 64 53 59 51 68 41 68Z");V.Oval(d,gold,46,66,3,3);
            StitchPumpkin(d,46,76,.63);
        }else{
            V.Shape(d,cream,"M29 56 L46 82 63 56 Q46 62 29 56Z");
            Stroke(d,gold,1.8,"M24 58 L32 65 29 67 42 80 M68 58 L60 65 63 67 50 80");
            V.Shape(d,"#D65764","M46 63 L36 58 V69 L46 65 56 69 V58Z");V.Oval(d,gold,46,64,3,3);
            V.Oval(d,navy,46,71,1.7,1.7);V.Oval(d,navy,46,76,1.7,1.7);
        }
    }
    static void StitchPumpkin(DrawingContext d,double x,double y,double z){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(z,z));
        V.Shape(d,"#442237","M-11 -5 L-5 -2 -9 0Z M11 -5 L5 -2 9 0Z M-9 2 L-4 4 -1 2 4 4 9 2 Q0 11 -9 2Z");d.Pop();d.Pop();
    }
    void SpecialPiece(DrawingContext d,int n){
        string ivory="#FFF8E5",gold="#FFD575",ink="#323253",red="#C22841";
        switch(n){
            case 43:
                V.Shape(d,ink,"M26 0 H66 V14 Q46 9 26 14Z");V.Shape(d,"#4A4971","M11 0 L46 -12 81 0 46 11Z");
                Stroke(d,gold,1.9,"M46 -1 L72 2 V15");V.Oval(d,gold,46,-1,3,2);V.Line(d,gold,72,13,72,19,4.5);break;
            case 44:
                V.Shape(d,"#363971","M17 11 Q38 -21 66 -7 L56 -3 74 11Z");V.Oval(d,"#59538E",46,11,34,5);
                Stroke(d,gold,2,"M24 7 Q46 4 68 7");Shine(d,44,0,5,gold);Shine(d,67,-7,4,ivory);break;
            case 45:
                V.Line(d,"#447A9A",9,36,83,36,6);
                foreach(double x in new[]{31.0,61}){
                    V.Oval(d,"#86DFF3",x,38,14,13);
                    V.Oval(d,"#28516B",x,38,11,10);V.Oval(d,"#557F99",x,37,10,8);
                    V.Line(d,"#E8FFFF",x-6,38,x-1,32,2.2);V.Line(d,"#E8FFFF",x-1,40,x+4,34,1.5);
                }break;
            case 46:Atom(d,70,16,12,"#81CFD7",0);break;
            case 47:
                d.PushTransform(new RotateTransform(36,71,17));V.Shape(d,"#FFE069","M68 5 H74 V26 L71 31 68 26Z");
                V.Line(d,"#EA8490",68,5,74,5,4);V.Line(d,ink,71,30,71,31,2);d.Pop();break;
            case 48:
                Stroke(d,"#FFCA67",1.9,"M23 57 Q46 76 69 57");V.Oval(d,"#FFCA67",46,70,9,9);V.Oval(d,ivory,46,70,6.5,6.5);
                Stroke(d,ink,1.5,"M46 65 V70 L50 71");break;
            case 49:
                Stroke(d,"#75A0C9",2.6,"M27 56 L46 69 65 56");V.Shape(d,ivory,"M37 65 H55 V78 H37Z");
                V.Line(d,"#75A0C9",38,66,54,66,3);V.Oval(d,"#75A0C9",42,72,3,3);
                Stroke(d,ink,1,"M47 71 H52 M47 74 H51");break;
            case 62:
                V.Shape(d,"#C33149","M18 11 Q34 -22 60 -10 Q80 -4 80 11 L60 2 74 13Z");
                V.Shape(d,"#971B39","M56 -4 Q70 -4 79 11 L61 4Z");
                Stroke(d,ivory,9,"M17 12 Q46 6 73 12");V.Oval(d,ivory,80,12,7,7);
                V.Shape(d,"#4D9060","M30 9 Q23 7 24 0 Q32 2 30 9Z M30 9 Q35 0 40 4 Q37 11 30 9Z");
                V.Oval(d,red,30,10,3,3);break;
            case 63:
                V.Shape(d,red,"M16 15 Q17 -10 46 -8 Q75 -10 76 15 L64 20 46 14 28 20Z");
                Stroke(d,gold,3.6,"M17 15 Q33 18 46 11 Q59 18 75 15");
                for(int m=-1;m<=1;m+=2){
                    double x=46+m*15;
                    V.Oval(d,red,x,2,13,13);V.Oval(d,ivory,x,2,10,10);V.Oval(d,ink,x-m,3,6.5,6.5);V.Oval(d,ivory,x-2,1,2,2);
                    V.Oval(d,gold,x+m*12,12,5,5);V.Oval(d,ivory,x+m*14,16,3,3);
                }
                V.Oval(d,gold,46,-6,6,6);V.Oval(d,red,46,-6,3,3);
                V.Oval(d,"#EE5250",46,10,9,6);V.Oval(d,ivory,42,10,2,1.6);V.Oval(d,ivory,50,10,2,1.6);break;
            case 64:
                V.Shape(d,"#FF8793","M20 4 H72 Q69 18 46 17 Q23 18 20 4Z");
                V.Oval(d,"#FFB8BD",46,4,26,5);
                for(int i=0;i<3;i++){
                    double x=31+i*15,y=i==1?-2:2;V.Oval(d,i==0?"#BFE7BB":i==1?ivory:"#FFD6CA",x,y,9,8);
                    V.Oval(d,ink,x-3,y,1,1.6);V.Oval(d,ink,x+3,y,1,1.6);
                }Stroke(d,gold,2,"M22 8 Q46 14 70 8");break;
            case 65:
                V.Shape(d,"#71B89A","M12 12 Q22 0 45 -10 L79 12 Q46 17 12 12Z");
                V.Shape(d,"#40896F","M12 12 L45 -10 39 14Z M48 -8 L79 12 61 13Z");
                Stroke(d,"#CBDF8B",2.3,"M16 10 Q46 15 76 10 M45 -8 L55 12");
                V.Line(d,red,71,12,71,22,2);V.Oval(d,gold,71,22,3,3);break;
            case 66:
                Stroke(d,gold,2.8,"M15 14 Q46 -3 77 14 M21 11 Q46 29 71 11");
                for(int i=0;i<5;i++)Shine(d,22+12*i,8-6*Math.Sin(i*Math.PI/4),i==2?8:4,gold);
                Heart(d,46,17,5,"#EE94B3");break;
            case 67:
                foreach(int m in new[]{-1,1}){
                    d.PushTransform(new RotateTransform(m*23,46+m*10,9));
                    V.Oval(d,"#FFF3E0",46+m*10,0,7,15);V.Oval(d,"#F9ACAA",46+m*10,0,3,10);d.Pop();
                }
                Stroke(d,"#FFF3E0",7,"M20 13 Q46 3 72 13");Flower(d,65,9,7,gold);break;
            case 68:
                V.Line(d,"#5BA588",46,0,50,-12,6);V.Oval(d,"#DD602D",46,6,27,12);
                V.Oval(d,"#FF932F",46,5,17,13);StitchPumpkin(d,46,5,1.24);
                V.Oval(d,"#563269",46,17,33,3);break;
            case 69:
                V.Shape(d,"#3D426D","M23 -10 H69 L65 11 H27Z");V.Oval(d,ink,46,-10,23,3);
                V.Line(d,"#DE5A6C",28,6,64,6,6);V.Oval(d,"#3D426D",46,11,31,4);
                Shine(d,57,5,6,gold);Shine(d,64,-3,3,ivory);break;
        }
    }
}
}
