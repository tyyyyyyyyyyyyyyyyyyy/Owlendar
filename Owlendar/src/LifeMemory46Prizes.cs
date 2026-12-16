using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using S=OwlStudio.SkyScene;

namespace OwlStudio {
// Album mementos use original illustrations. Wearable colorways reuse the validated wardrobe
// slots, so no saved ID can collide with temporary festival clothing or future aura IDs.
sealed class MemoryPrize46 {
    public string Title,Note,Gift,Dye;
    public int Icon,Layer,Item;
    MemoryPrize46(string title,string note,int icon,string gift,string dye="",int layer=-1,int item=0){
        Title=title;Note=note;Icon=icon;Gift=gift;Dye=dye;Layer=layer;Item=item;
    }
    public static MemoryPrize46 For(string id){
        string n=id.Split('.').Last();
        if(id.StartsWith("met.",StringComparison.Ordinal))
            return new MemoryPrize46("第一次见面","见到你真好。以后的日子里，我们慢慢熟起来。",7,"第一封手写笺");
        if(id=="task")return new MemoryPrize46("第一次完成计划","把刚才那一小步，别在衣领上。",0,"晨星徽章","#E3A445",4,11);
        if(id=="journal")return new MemoryPrize46("第一次写完每日总结","这一天落在纸上，也落进了我们的故事里。",2,"晚樱星月夹","#C580A9",3,23);
        if(id=="focus")return new MemoryPrize46("第一次完成专注","当你把一小段时间留给一件事，我也悄悄坐在旁边。",3,"专注学者眼镜","#6275A7",2,17);
        if(id=="meeting")return new MemoryPrize46("第一次组会汇报","把想法说给别人听，也给自己留一枚小流苏。",4,"墨蓝小博士帽","#394D82",1,43);
        if(id=="full")return new MemoryPrize46("一整天的计划都完成了","来，挤一挤。给今天留一张我们仨的合照。",8,"下班合照");
        if(id.StartsWith("days.",StringComparison.Ordinal)){
            string title="一起度过 "+n+" 天";
            if(n=="7")return new MemoryPrize46(title,"第一个星期，围巾织好了。把喜欢的颜色绕在颈边吧。",1,"雾松针织围巾","#387D79",4,7);
            if(n=="30")return new MemoryPrize46(title,"一个月左右的光景，刚好够我们学会一起看镜头。",8,"月光合照");
            if(n=="100")return new MemoryPrize46(title,"把这些天的细碎星光连起来，正好绕一圈。",6,"薄暮星轨","#B096E3",5,50);
            return new MemoryPrize46(title,"过完春夏秋冬，留一个小爪印作纪念。",5,"四季金爪印");
        }
        if(id.StartsWith("tasks.",StringComparison.Ordinal)){
            string title="累计完成 "+n+" 项日程";
            if(n=="10")return new MemoryPrize46(title,"十个小勾排在一起，像一排歪歪扭扭的星星。",0,"潮蓝小星章","#436FB9",4,11);
            if(n=="50")return new MemoryPrize46(title,"五十件大大小小的事。今天换一条有晚霞颜色的围巾。",1,"落日莓果围巾","#C65F62",4,7);
            if(n=="100")return new MemoryPrize46(title,"请收好这一枚认真的小爪印。",5,"百格金爪印");
            return new MemoryPrize46(title,"五百次落笔，今天我们把帽穗拨到另一边。",4,"星紫小博士帽","#635090",1,43);
        }
        if(id.StartsWith("birthday.",StringComparison.Ordinal))
            return new MemoryPrize46("祝你生日快乐","愿今天有一点时间，只用来做你偏爱的事。生日快乐。",8,"生日限定合照");
        if(id.StartsWith("petday.",StringComparison.Ordinal))
            return new MemoryPrize46("伙伴的生日","今天的愿望是，再和你一起翻开好多页日历。",2,"蜂蜜限定发夹","#EE9B45",3,22);
        if(id.StartsWith("anniversary.",StringComparison.Ordinal))
            return new MemoryPrize46("又一个相遇纪念日","记得初见那一页吗？又到了一年里同样的一天。",7,"周年手写笺");
        if(id.StartsWith("year.",StringComparison.Ordinal))
            return new MemoryPrize46("新年第一次打开日历","新的一年，不必急着填满。我们先点几颗星吧。",6,"新年琥珀流星","#F3B752",5,55);
        return new MemoryPrize46("伙伴纪念日","这一页，留给我们。",7,"纪念手写笺");
    }
}
sealed class MemoryMedallion46:FrameworkElement {
    readonly int kind;
    readonly string dye;
    public MemoryMedallion46(MemoryPrize46 prize,double size){
        Width=Height=size;kind=prize.Icon;dye=Book.ColorOK(prize.Dye)?prize.Dye:"#DD934A";IsHitTestVisible=false;
    }
    static void Star(DrawingContext d,double x,double y,double z,string color){
        d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(z,z));
        S.Shape(d,color,"M0 -14 L4 -5 14 -4 7 3 9 13 0 8 -9 13 -7 3 -14 -4 -4 -5 Z");
        d.Pop();d.Pop();
    }
    static void Stroke(DrawingContext d,string c,double width,string path){
        d.DrawGeometry(null,new Pen(Paint.B(c),width){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round},Geometry.Parse(path));
    }
    protected override void OnRender(DrawingContext d){
        double z=Math.Min(ActualWidth,ActualHeight)/64;
        if(z<=0)return;
        d.PushTransform(new ScaleTransform(z,z));
        string paper="#FFFAEF",gold="#E7A64B",ink="#455075",deep=Paint.Mix(dye,"#242B4A",.4),light=Paint.Mix(dye,"#FFFFFF",.46);
        S.Oval(d,"#27A27555",32,34,29,28);
        S.Oval(d,paper,32,31,29,28);
        d.DrawEllipse(null,new Pen(Paint.B("#F1D6A9"),1.1),new Point(32,31),26.5,25.5);
        switch(kind){
            case 0:
                S.Shape(d,deep,"M21 31 L32 38 43 31 42 53 32 47 23 54 Z");
                S.Shape(d,dye,"M25 33 L32 38 39 33 38 49 32 45 26 50 Z");
                S.Oval(d,"#BB793B",32,28,17,17);S.Oval(d,"#FFDA7C",32,26,17,17);
                S.Oval(d,dye,32,26,14,14);Star(d,32,25,.82,"#FFF3B9");Star(d,32,25,.60,"#FFCC68");
                S.Oval(d,"#FFFFFF",28,23,1.7,1.7);break;
            case 1:
                S.Shape(d,deep,"M24 27 Q26 41 19 49 L31 54 Q36 47 35 30 Z");
                S.Shape(d,dye,"M31 27 Q31 42 39 52 L50 47 Q43 36 44 27 Z");
                S.Shape(d,light,"M17 17 Q31 9 47 17 L47 26 19 27Z");
                S.Shape(d,deep,"M13 21 Q31 25 49 18 Q55 26 50 34 Q33 42 14 35 Q8 27 13 21Z");
                S.Shape(d,dye,"M12 20 Q33 26 49 18 L51 28 Q35 38 13 31 Z");
                for(int i=0;i<5;i++)S.Line(d,light,17+i*6,26,19+i*6,30,1.6);
                S.Line(d,paper,38,46,45,43,2.3);S.Line(d,paper,25,45,32,47,2.2);break;
            case 2:
                Stroke(d,deep,5,"M17 44 L44 26 Q51 23 51 31 Q48 37 19 47Z");
                Stroke(d,light,2,"M17 44 L44 26 Q51 23 51 31 Q48 37 19 47Z");
                S.Shape(d,dye,"M34 14 C8 16 9 42 31 41 C21 34 21 22 34 14Z");
                Star(d,37,23,.68,"#F3B95D");Star(d,45,16,.25,light);S.Oval(d,paper,36,21,1.5,1.4);break;
            case 3:
                S.Line(d,ink,13,32,18,20,3);S.Line(d,ink,51,32,46,20,3);
                Stroke(d,deep,3,"M27 33 Q32 27 37 33");
                foreach(double x in new[]{20.5,43.5}){
                    d.DrawEllipse(Paint.B("#D4F2F4"),new Pen(Paint.B(deep),3.2),new Point(x,34),10.2,10.2);
                    d.DrawEllipse(null,new Pen(Paint.B(dye),1.6),new Point(x,33.6),9.5,9.5);
                    S.Line(d,"#FFFFFF",x-5,34,x,29,2.5);
                }
                Star(d,43,17,.36,gold);break;
            case 4:
                S.Shape(d,deep,"M19 29 H45 V42 Q32 50 19 42Z");
                S.Shape(d,dye,"M18 27 H46 V39 Q32 46 18 39Z");
                S.Shape(d,deep,"M8 27 L32 16 56 27 32 39Z");
                S.Shape(d,dye,"M8 24 L32 13 56 24 32 35Z");
                S.Line(d,gold,32,24,49,30,1.9);S.Line(d,gold,49,30,49,41,1.9);
                S.Oval(d,gold,32,24,3,2);S.Shape(d,"#F4C76B","M49 37 L45 45 Q49 48 53 45 Z");break;
            case 5:
                S.Oval(d,"#FBE4A5",32,31,19,19);S.Oval(d,"#FFF0C8",32,30,17,17);
                S.Shape(d,"#D59340","M19 40 Q19 33 26 31 C29 25 35 25 38 31 Q46 35 44 41 Q41 46 33 43 Q26 46 19 40Z");
                S.Shape(d,"#F5BE52","M20 38 Q25 27 32 28 Q39 29 43 38 Q42 42 32 40 Q23 43 20 38Z");
                for(int i=0;i<4;i++){
                    double x=17+i*10,y=i==0||i==3?27:21;
                    S.Oval(d,"#D88F38",x,y,4.1,5.7);S.Oval(d,"#FFC865",x,y-1,3.9,4.5);
                }
                Star(d,43,41,.32,paper);Star(d,15,15,.34,gold);break;
            case 6:
                S.Oval(d,"#343654",32,31,21,21);S.Oval(d,dye,32,31,9,9);S.Oval(d,light,30,29,6,6);
                d.PushTransform(new RotateTransform(-26,32,31));
                d.DrawEllipse(null,new Pen(Paint.B("#F9D179"),2.2),new Point(32,31),24,7);
                d.Pop();Star(d,21,21,.46,paper);Star(d,46,38,.32,paper);S.Oval(d,light,28,43,1.3,1.3);break;
            case 7:
                S.Shape(d,"#EDB573","M12 24 L32 10 52 24 V46 H12Z");
                S.Shape(d,paper,"M18 15 H46 V39 H18Z");
                S.Line(d,"#AB7C59",24,21,38,21,1.8);S.Line(d,"#AB7C59",24,26,34,26,1.6);
                S.Shape(d,"#F5CB91","M12 24 L32 37 52 24 V47 H12Z");
                S.Shape(d,"#F8DCB0","M12 47 L32 32 52 47 Z");S.Oval(d,"#C86765",32,36,6,6);
                Star(d,32,36,.28,"#FFE6B2");break;
            default:
                d.PushTransform(new RotateTransform(-9,32,32));
                d.DrawRoundedRectangle(Paint.B("#FFFFFF"),new Pen(Paint.B("#CFAD8E"),1.4),new Rect(14,13,36,39),2,2);
                d.DrawRectangle(Paint.B("#B8D6E7"),null,new Rect(17,16,30,27));
                S.Oval(d,"#FFDA82",39,22,4,4);
                for(int i=0;i<3;i++){
                    double x=23+i*9,y=i==1?30:34;
                    string shade=i==0?"#885F46":i==1?"#E4A450":"#46465B";
                    S.Oval(d,shade,x-3,y-4,2,2);S.Oval(d,shade,x+3,y-4,2,2);
                    S.Oval(d,shade,x,y,5,5);S.Oval(d,paper,x-2,y,.95,1.3);S.Oval(d,paper,x+2,y,.95,1.3);
                }
                S.Line(d,"#D39A74",25,47,39,47,1.5);d.Pop();break;
        }
        d.Pop();
    }
}
}
