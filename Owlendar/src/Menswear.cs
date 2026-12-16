using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Bird {
    void Menswear(DrawingContext d,int item){
        const string white="#F3E9D4",dark="#202B3B",stitch="#D9BF85";
        string baseTone=Primary(0,item);
        const string body="M20 56 Q46 64 72 56 L80 66 82 75 72 79 67 73 66 82 Q46 87 26 82 L25 73 20 79 10 75 12 66Z";
        switch(item){
        case 21:
            V.Shape(d,dark,body);
            V.Shape(d,baseTone,"M23 57 Q46 62 69 57 L70 73 66 81 Q46 85 26 81 L22 73Z");
            V.Shape(d,"#CFD4DE","M21 57 L12 67 11 74 20 77 25 69Z M71 57 L80 67 81 74 72 77 67 69Z");
            V.Shape(d,"#A6B9D5","M24 58 Q46 66 68 58 L66 63 Q46 70 26 63Z");
            V.Line(d,"#A6B9D5",46,67,46,81,2);
            V.Line(d,white,27,80,65,80,1.2);
            V.Line(d,white,12,72,20,75,1.3);V.Line(d,white,80,72,72,75,1.3);
            for(int i=0;i<3;i++)V.Oval(d,white,45,69+i*4,1,1);
            V.Shape(d,"#D6A96F","M57 67 L65 67 64 74 58 74Z");break;
        case 22:
            V.Shape(d,"#2C3C32",body);
            V.Shape(d,baseTone,"M20 58 Q46 63 72 58 L77 68 79 74 70 76 66 70 65 81 Q46 85 27 81 L26 70 22 76 13 74 15 68Z");
            V.Shape(d,"#71866A","M24 59 L38 62 41 68 29 66Z M68 59 L54 62 51 68 63 66Z");
            foreach(int x in new[]{33,59}){
                V.Oval(d,"#B79D64",x,71,5.6,2.3);
                V.Shape(d,"#87946D",x==33?"M27 72 H39 V78 H27Z":"M53 72 H65 V78 H53Z");
                V.Oval(d,white,x,73,1.1,1.1);
            }
            V.Line(d,"#9EAD82",46,65,46,82,1.8);V.Line(d,"#9EAD82",27,80,65,80,1.4);break;
        case 23:
            V.Shape(d,"#242836",body);
            V.Shape(d,baseTone,"M20 57 Q46 64 72 57 L80 74 70 77 66 73 65 82 Q46 85 27 82 L26 73 22 77 12 74Z");
            V.Shape(d,white,"M32 58 Q46 64 60 58 L55 72 46 80 37 72Z");
            V.Shape(d,"#69778A","M26 58 L43 78 28 69 32 67 23 62Z M66 58 L49 78 64 69 60 67 69 62Z");
            V.Line(d,"#91A5B9",58,70,64,70,2.1);
            V.Oval(d,"#CCAD7B",46,77,1.6,1.6);V.Oval(d,"#CCAD7B",46,82,1.3,1.2);
            if(Dress[4]==0)V.Shape(d,"#58768B","M43 63 H49 L48 67 50 73 46 76 42 73 44 67Z");
            break;
        case 24:
            V.Shape(d,"#233D57",body);
            V.Shape(d,baseTone,"M22 57 Q46 65 70 57 L77 68 80 74 72 77 66 72 65 81 Q46 85 27 81 L26 72 20 77 12 74 15 67Z");
            V.Shape(d,"#5985A4","M22 58 L40 62 43 70 31 67Z M70 58 L52 62 49 70 61 67Z");
            V.Shape(d,"#85A5B8","M26 70 H39 V75 L33 77 27 75Z M53 70 H66 L65 75 59 77 53 75Z");
            V.Line(d,stitch,46,65,46,82,1.2);V.Line(d,stitch,27,80,65,80,1.2);
            V.Line(d,stitch,13,72,21,74,1.1);V.Line(d,stitch,79,72,71,74,1.1);
            for(int i=0;i<3;i++)V.Oval(d,"#E8C995",46,67+i*5,1.2,1.2);
            break;
        }
    }
}
}
