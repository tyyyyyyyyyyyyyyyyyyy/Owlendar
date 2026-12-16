using System;
using System.Linq;

namespace OwlStudio {
// Effect is a separate namespace: 1..20 are new, negative numbers refer
// only to verified classic atmosphere IDs. No clothing/festival array indexing.
public sealed class LifeAuraStyle {
    public int Effect,Opacity=85,Particles=5,Speed=100,Range=100;
    public bool Foreground;
    public string Color="";
    public static readonly string[] Names={
        "无","银河与星尘","环绕的小行星","极光","月光与云朵","发光的蒲公英",
        "飘浮的羽毛","小水母","海浪和贝壳","向日葵","银杏叶","枫叶","飘落的小花瓣",
        "小精灵光点","蜜蜂与蜂蜜","棉花糖云","彩色玻璃碎光","科研分子模型","漂浮的小书本","数学符号","星座连线"};
    public static readonly string[] Colors={
        "#E0E8FF","#ADB4FF","#DA9F7D","#62DFCB","#FFE0A0","#FBE6A5","#B3E1E7","#A5BBFF","#59BECD","#F1B74B","#EFBE54",
        "#EE8B61","#F1A3B3","#94E1B9","#FFBA42","#F8BBCC","#8CCFE1","#6BCAC3","#6499CC","#A994EC","#A3C4F9"};
    public static bool Valid(int effect){
        return effect>0?effect<Names.Length:effect>=-70&&effect<0&&Array.IndexOf(Closet.Items[5],-effect)>=0;
    }
    public static LifeAuraStyle Legacy(int id,string color){
        if(id<=0||!Valid(-id))return new LifeAuraStyle();
        return new LifeAuraStyle{Effect=-id,Color=Book.ColorOK(color)?color.ToUpperInvariant():"",
            Opacity=100,Particles=id==27||id==28||id==29?6:4};
    }
    public static LifeAuraStyle Copy(LifeAuraStyle style){
        if(style==null||!Valid(style.Effect))return new LifeAuraStyle();
        return new LifeAuraStyle{
            Effect=style.Effect,Foreground=style.Foreground,
            Color=Book.ColorOK(style.Color)?style.Color.ToUpperInvariant():"",
            Opacity=Math.Max(5,Math.Min(100,style.Opacity)),Particles=Math.Max(2,Math.Min(8,style.Particles)),
            Speed=Math.Max(0,Math.Min(180,style.Speed)),Range=Math.Max(75,Math.Min(115,style.Range))
        };
    }
    public static LifeAuraStyle[] Pair(LifeAuraStyle[] input,int legacy=0,string tint=""){
        var a=input!=null&&input.Length>0?Copy(input[0]):Legacy(legacy,tint);
        var b=input!=null&&input.Length>1?Copy(input[1]):new LifeAuraStyle();
        if(a.Effect==b.Effect)b=new LifeAuraStyle();
        return new[]{a,b};
    }
    public bool Matches(LifeAuraStyle b){
        return b!=null&&Effect==b.Effect&&(Effect==0||
            (Color==b.Color&&Foreground==b.Foreground&&Particles==b.Particles&&Opacity==b.Opacity&&Speed==b.Speed&&Range==b.Range));
    }
    public static bool Equal(LifeAuraStyle[] a,LifeAuraStyle[] b){
        var x=Pair(a);var y=Pair(b);
        return x[0].Matches(y[0])&&x[1].Matches(y[1]);
    }
}
}
