using System;
using System.Linq;

namespace OwlStudio {
public sealed class Visit46Script {
    public readonly string Title;
    public readonly int[] Pets,Actions;
    public readonly int Prop,Mode,Lead;
    public Visit46Script(string title,int prop,int mode,int lead,int[] pets,params int[] actions){
        Title=title;Prop=prop;Mode=mode;Lead=lead;Pets=pets;Actions=actions;
    }
}
public struct Visit46Frame {
    public double X,Y,Opacity,Motion,GestureProgress,Facing;
    public double FocusX,Nod,Energy,Blink,Stretch,Wing,Reach,HandX,HandY;
    public int Hand,Partner;
    public int Gesture;
}
public static partial class Visit46Director {
    internal const int Gift=1,Relay=2,Inspect=3,Story=4,Steps=5,Follow=6,Cover=7,Mimic=8,Stars=9,Board=10,Think=11,Fireworks=12,Tap=13,Photo=14,Yawn=15;
    static readonly int[] HamMouse={1,2},HamOwl={0,1},MouseOwl={0,2},All={0,1,2};
    static readonly Visit46Script[] scripts={
        new Visit46Script("分你一颗瓜子",1,Gift,0,HamMouse,16,23),new Visit46Script("奶酪换瓜子",2,Relay,1,HamMouse,23,16),
        new Visit46Script("一起闻闻新发现",3,Inspect,0,HamMouse,14,26),new Visit46Script("偷看小本子",4,Story,1,HamMouse,15,27),
        new Visit46Script("并排晃晃脚",5,Steps,1,HamMouse,20,14),new Visit46Script("等等后面的小伙伴",6,Follow,1,HamMouse,30,30),
        new Visit46Script("听一页故事",4,Story,0,HamOwl,22,25),new Visit46Script("翅膀借你躲一下",7,Cover,0,HamOwl,16,19),
        new Visit46Script("把果子给你",8,Gift,0,HamOwl,21,23),new Visit46Script("学扇小翅膀",6,Mimic,0,HamOwl,16,20),
        new Visit46Script("一起看星星",9,Stars,0,HamOwl,32,32),
        new Visit46Script("你念书，我记下来",4,Story,0,MouseOwl,22,27),new Visit46Script("研究迷你黑板",10,Board,0,MouseOwl,29,26),
        new Visit46Script("推推眼镜，歪歪脑袋",3,Inspect,1,MouseOwl,17,15),new Visit46Script("找一颗熟悉的星",9,Stars,1,MouseOwl,32,32),
        new Visit46Script("想到了吗？还没有",5,Think,1,MouseOwl,17,25),
        new Visit46Script("迷你组会",10,Board,0,All,29,22,27),new Visit46Script("野餐便当",8,Relay,0,All,23,16,23),
        new Visit46Script("把小烟花留给自己",11,Fireworks,1,All,32,21,32),new Visit46Script("排队散步",6,Follow,0,All,30,30,30),
        new Visit46Script("给今天盖个完成章",12,Tap,0,All,21,20,18),new Visit46Script("拍一张合照",13,Photo,1,All,21,21,21),
        new Visit46Script("一个哈欠带动全班",7,Yawn,0,All,25,17,19)
    };
    public static Visit46Script[] Scenes(int current,int other){
        if(other<0)return scripts.Where(x=>x.Pets.Length==3).ToArray();
        return scripts.Where(x=>x.Pets.Length==2&&x.Pets.Contains(current)&&x.Pets.Contains(other)).ToArray();
    }
    public static Visit46Script Pick(int current,int other,int scene){
        var chosen=Scenes(current,other);
        return chosen.Length==0?null:chosen[((scene%chosen.Length)+chosen.Length)%chosen.Length];
    }
    static double Unit(double x){return Math.Max(0,Math.Min(1,x));}
    static double Ease(double x){x=Unit(x);return x*x*(3-2*x);}
    public static bool ShouldFinish(double elapsed,double duration,bool allowed){return !allowed||elapsed>=duration;}
    public static Visit46Frame Frame(Visit46Script s,int actor,double width,double height,double side,double progress){
        return Compose(s,width,height,side,progress).Actors[actor];
    }
    public static Visit46Frame PropFrame(Visit46Script s,double width,double height,double side,double progress){
        var prop=Compose(s,width,height,side,progress);
        return new Visit46Frame{X=prop.PropX,Y=prop.PropY,Opacity=prop.PropAlpha};
    }
}
}
