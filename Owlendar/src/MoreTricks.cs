using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;
namespace OwlStudio {
partial class Main {
    string[] AllTricks(){
        var basic=IsMouse?new[]{"啃奶酪","洗洗脸","挥挥爪","打个盹","送你一颗心"}:IsHam?HamTricks:OwlTricks;
        var signature=IsMouse?new[]{"甩甩尾巴","推推眼镜","抱奶酪","敲键盘","举小牌子","背小书包"}:
            IsHam?new[]{"鼓腮帮","搓脸洗泡泡","抱大瓜子","趴成鼠饼","翻个身","抱被子"}:
            new[]{"整理羽毛","单脚站立","扇翅伸展","歪头思考","抱书","戴睡帽"};
        return basic.Concat(new[]{"写笔记","喝热茶","追蝴蝶","听音乐","摇铃铛","抛星星","拍张照","举牌加油"})
            .Concat(signature).Concat(new[]{"伸个懒腰","击个掌","标注文献",IsHam?"藏零食":IsMouse?"啃苹果":"尝蓝莓","吸管喝水","抱枕午睡","观察实验","整理稿纸","看数据","做汇报","拉行李箱","给花浇水","望远镜观星","放纸飞机",IsHam?"嗑瓜子陪读":IsMouse?"电脑前专注":"灯下读书"}).ToArray();
    }
}
partial class Bird {
    void NewPose(int number,double t){
        switch(number){
            case 6:Dip=.18*power;Look=1.3*Beat*power;tilt=3*Beat*power;Twitch=power*Math.Cos(7*Cycle);break;
            case 7:Blink=t>.28&&t<.71;Dip=.25*power;tilt=4*power;Bounce=-1.7*power*(1+Beat);break;
            case 8:Look=power*2*Math.Cos(Cycle);tilt=power*10*Math.Cos(Cycle);Bounce=7*power*Math.Pow(Math.Sin(Cycle),2);Spread=.8*power;break;
            case 9:Blink=power>.4;tilt=9*power*Beat;Bounce=power*5*Math.Abs(Beat);Twitch=power*Beat;break;
            case 10:tilt=power*Beat*6;Look=power*1.7;Spread=power*.55;Twitch=power*Beat;break;
            case 11:tilt=power*9*Math.Cos(Cycle*2);Look=2*power*Math.Cos(Cycle*2);Spread=.55*power;break;
            case 12:Blink=t>.46&&t<.55;tilt=-power*6;Bounce=power*4*Math.Pow(Math.Sin(Cycle*2),2);break;
            case 13:Blink=Beat>.8;Bounce=power*5*(1+Beat);tilt=Beat*power*4;Spread=power*.8;break;
        }
        if(Coat>=0)Spread=0;
    }
    void MorePaws(int m,ref double x,ref double y){
        if(Trick==8||Trick==11){
            x-=m*12*power;y-=power*(17-10*m*Math.Cos(Cycle*(Trick==8?1:2)));
        }else if(Trick==9){x-=m*17*power;y-=power*(21-7*m*Beat);}
        else if(Trick==10){if(m==-1){x+=16*power;y-=power*(16-5*Beat);}}
        else if(Trick==6){y-=power*(m==-1?6+4*Beat:3);x+=m*5*power;}
        else{y-=power*(Trick==13?6+6*Beat:8);x+=m*3*power;}
    }
    void MoreProps(DrawingContext d){
        string gold="#FFC657",cream="#FFF5D9",mint="#61BCB0",navy="#38395A";
        double a=Cycle,x=46+36*Math.Cos(a),y=16-19*Math.Sin(a*2);
        if(Trick==6){
            V.Shape(d,mint,"M23 63 L65 60 72 78 26 82Z");
            V.Shape(d,cream,"M26 61 L63 58 69 76 29 79Z");
            for(int i=0;i<3;i++)V.Line(d,"#8D9CBD",34,65+4*i,42+13*Smooth(Progress*4-i),64+4*i,1.5);
            d.PushTransform(new TranslateTransform(48+7*Beat,69+4*Twitch));
            V.Line(d,navy,0,0,4,-5,2.5);V.Line(d,gold,3,-4,14,-17,5);V.Line(d,"#FB8A9D",14,-17,16,-19,5);d.Pop();
        }else if(Trick==7){
            d.PushTransform(new TranslateTransform(0,5*Math.Cos(Cycle)));
            d.DrawEllipse(null,new Pen(Paint.B(mint),3.5),new Point(59,66),6,5);
            V.Shape(d,mint,"M32 60 H60 Q60 77 46 77 Q32 77 32 60Z");
            V.Oval(d,cream,46,60,14,4);V.Oval(d,"#B06B41",46,60,11,2.7);Heart(d,46,68,4,cream);d.Pop();
            for(int j=0;j<3;j++){
                double u=(Progress*2+j/3.0)%1;d.PushOpacity(.8*Math.Sin(u*Math.PI));
                V.Oval(d,"#FFFFFE",41+j*5+2*Math.Sin(Cycle*3),57-17*u,1.5,4);d.Pop();
            }
        }else if(Trick==8){
            d.PushTransform(new ScaleTransform(.75+.24*Math.Cos(9*a),1,x,y));
            Butterfly(d,x,y,.88);d.Pop();Shine(d,x+7,y+10,3,gold);
        }else if(Trick==9){
            NoteMark(d,7+4*Beat,17+8*Math.Cos(a*3),"#EF92AC");NoteMark(d,87-4*Beat,15+9*Beat,mint);
            d.PushTransform(new TranslateTransform(0,3*Beat));NoteMark(d,47,70,gold);d.Pop();
        }else if(Trick==10){
            d.PushTransform(new TranslateTransform(77,49+5*Beat));d.PushTransform(new RotateTransform(Beat*33));
            V.Oval(d,navy,0,7,3.4,3);V.Shape(d,gold,"M-10 5 Q-6 0 -6 -5 Q0 -14 6 -5 Q6 0 10 5Z");
            V.Oval(d,cream,0,-9,2.7,2.7);V.Line(d,"#DC8433",-9,5,9,5,2);d.Pop();d.Pop();
            NoteMark(d,85,24-6*Beat,gold);
        }else if(Trick==11){
            double u=Math.Cos(a*2);
            x=46+30*u;y=45-49*(1-u*u);Shine(d,x,y,11,gold);Shine(d,x-5,y-4,3,cream);
        }else if(Trick==12){
            d.PushTransform(new TranslateTransform(0,-15*Math.Sin(a*.5)));
            V.Shape(d,navy,"M27 59 H36 L39 55 H53 L56 59 H65 V78 H27Z");
            V.Oval(d,cream,46,68,9,9);V.Oval(d,"#629CCC",46,68,7,7);V.Oval(d,navy,46,68,5,5);V.Oval(d,cream,43,66,2,2);
            V.Line(d,"#F18D78",30,62,34,62,2.3);
            if(Progress>.44&&Progress<.57)Shine(d,62,58,13*Math.Sin(Math.PI*(Progress-.44)/.13),cream);d.Pop();
        }else if(Trick==13){
            d.PushTransform(new TranslateTransform(0,-5*Beat));
            V.Line(d,navy,46,74,46,84,3);
            V.Shape(d,"#F77187","M22 56 H70 V78 H22Z");V.Shape(d,cream,"M24 58 H68 V76 H24Z");
            Stroke(d,"#BC364D",1.9,"M27 64 H34 L33 73 H31 M30 61 Q30 70 27 73 M37 63 H42 V72 H37Z M49 61 L51 63 M48 65 L51 67 M48 73 L51 69 M54 64 H63 V73 H54Z M54 69 H63 M58 61 V73");
            d.Pop();Shine(d,12,43,5,gold);Shine(d,80,43,5,gold);
        }
    }
}
}
