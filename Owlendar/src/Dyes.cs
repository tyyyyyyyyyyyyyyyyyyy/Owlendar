using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Bird {
    public string[] Tints=new string[6];
    readonly DrawingGroup[] tinted=new DrawingGroup[6];
    readonly string[] tintedKeys=new string[6];
    static readonly string[] fabrics={"000000","344F8A","FFB2CA","326D68","7665B4","273B60","CA5661","F495AD","FFD38C","FFCA48","AC8CE8","517AB2","B8836C","FEBE39","76BEA5","7793C3","CE4351","EFEFF9","323253","B58762","363971","304768","415B48","3C4150","355A7C"};
    static readonly string[] details={"000000","414464","F2C06D","F57B92","F57B92","8AA8FD","FFDA7F","BB4F44","C85856","FFCACF","83BD72","35688F",
        "395DA2","F8C673","534383","C75262","FFF5DA","DFAB51","FF739A","DFAB51","DD5157","E96896","FFB341","FFD174","FFF5DA","FFD174","72B7A5","FFE990","FF90B4","EAF6FF","FDEAA0",
        "FFCA48","AC8CE8","A96D45","B8836C","FFD15B","77B996","7793C3","CE4351","67AE78","7EAAEE","AC4F5F","FFCD58","323253","363971","86DFF3","81CFD7","FFE069","FFCA67","75A0C9",
        "9FADFF","81CFD7","9BDEFF","FFACCE","FEA1C1","FFDB83","FFAA73","93D5AC","FF9877","FFBC5D","96B4FF","FF6A61",
        "C33149","C22841","FFB8BD","71B89A","FFD575","FFF3E0","FF932F","3D426D","FFD579"};
    public static string Primary(int layer,int item){
        var colors=layer==0?fabrics:details;
        return item>=0&&item<colors.Length?"#"+colors[item]:"#7989A9";
    }
    void OriginalPiece(DrawingContext d,int layer,int item){
        if(layer==0)Garment(d,item);
        else if(layer==5)Atmosphere(d,item);
        else Piece(d,item);
    }
    static double Light(Color c){return .25*c.R+.65*c.G+.10*c.B;}
    static byte Tone(double component,double difference){
        double ratio=Math.Min(.89,Math.Abs(difference)/180);
        return (byte)Math.Round(component*(1-ratio)+(difference>=0?255:12)*ratio);
    }
    // Tint only the selected vector layer. Preserve original linework, shading and opacity.
    static Brush TintBrush(Brush brush,Color basis,Color dye){
        var solid=brush as SolidColorBrush;
        if(solid==null)return brush;
        var c=solid.Color;double diff=Light(c)-Light(basis);
        if(c==basis)return new SolidColorBrush(dye);
        double distance=Math.Abs(c.R-basis.R)+Math.Abs(c.G-basis.G)+Math.Abs(c.B-basis.B);
        if(distance>95&&Math.Abs(diff)<28)diff=diff>=0?48:-48;
        if(c.R>240&&c.G>237&&c.B>216&&Light(basis)<220)diff=Math.Max(130,diff);
        var tint=Color.FromArgb(c.A,Tone(dye.R,diff),Tone(dye.G,diff),Tone(dye.B,diff));
        if(distance>120&&c.A==255){
            tint.R=(byte)(.76*tint.R+.24*c.R);
            tint.G=(byte)(.76*tint.G+.24*c.G);
            tint.B=(byte)(.76*tint.B+.24*c.B);
        }
        return new SolidColorBrush(tint);
    }
    static void DyeGroup(DrawingGroup g,Color basis,Color dye){
        foreach(var child in g.Children){
            var sub=child as DrawingGroup;
            if(sub!=null){DyeGroup(sub,basis,dye);continue;}
            var geo=child as GeometryDrawing;
            if(geo==null)continue;
            if(geo.Brush!=null)geo.Brush=TintBrush(geo.Brush,basis,dye);
            if(geo.Pen!=null){
                var pen=geo.Pen.CloneCurrentValue();pen.Brush=TintBrush(pen.Brush,basis,dye);geo.Pen=pen;
            }
        }
    }
    void DrawLayer(DrawingContext d,int layer){
        int item=Dress[layer];if(item==0)return;
        bool temporary=(layer==1&&Trick==19&&Coat<0)||(layer==2&&Trick==26&&item!=5);
        bool push=layer==2&&Trick==15&&RodentMouse&&item!=5;
        if(temporary)d.PushOpacity(1-power);
        if(push)d.PushTransform(new TranslateTransform(0,Glass46*power));
        DrawPiece46(d,layer,item);
        if(push)d.Pop();if(temporary)d.Pop();
    }
    void DrawPiece46(DrawingContext d,int layer,int item){
        string tint=Tints[layer];
        if(!Book.ColorOK(tint)||layer==0&&WardrobeIds.IsFestival(item)){OriginalPiece(d,layer,item);return;}
        string key=item+"/"+tint+"/"+Dress[1]+"/"+Dress[4]+"/"+Coat;
        if(layer==5||tintedKeys[layer]!=key){
            var raw=new DrawingGroup();
            using(var dc=raw.Open())OriginalPiece(dc,layer,item);
            var group=raw.CloneCurrentValue();
            DyeGroup(group,Paint.C(Primary(layer,item)),Paint.C(tint));
            group.Freeze();tinted[layer]=group;tintedKeys[layer]=key;
        }
        d.DrawDrawing(tinted[layer]);
    }
    void DrawLegacyAura46(DrawingContext d,int item,string color,int count,double phase,bool front){
        if(!Book.ColorOK(color)){Atmosphere(d,item,count,phase,front);return;}
        var raw=new DrawingGroup();
        using(var dc=raw.Open())Atmosphere(dc,item,count,phase,front);
        var group=raw.CloneCurrentValue();
        DyeGroup(group,Paint.C(Primary(5,item)),Paint.C(color));group.Freeze();
        d.DrawDrawing(group);
    }
}
partial class Main {
    static readonly string[] pigments={"#F6718A","#F5975E","#EBC15B","#6FBF99","#51BCD0","#719DF1","#AD89EF","#704B44","#332D42","#FFF3D5"};
    static readonly string[] mutedPigments={"#283A59","#3F554A","#3C4051","#684837","#506782","#626A72"};
    void PaletteRow(Panel g,string current,string fallback,Action<string> set){
        var first=ColorChips(pigments,current,set);Stack(g,first,5);
        var row=ColorChips(mutedPigments,current,set);
        var custom=Btn("","自选",()=>PickColor(Book.ColorOK(current)?current:fallback,set),"打开颜色选择器",1,28,12);
        custom.Padding=new Thickness(7,0,7,0);Add(row,custom,5);
        Add(row,Btn("reset","",()=>set(""),"恢复原色",0,28),4);Stack(g,row,5);
    }
    Panel ColorChips(string[] colors,string current,Action<string> set){
        var row=RowPanel();
        foreach(var value in colors){
            string c=value;var mark=Box(current==c?Icon("check",Paint.On(c),12):null,c,12);
            mark.Width=21;mark.Height=21;
            var hit=Box(mark,null,12,2);Click(hit,()=>set(c));Tip(hit,c);Add(row,hit);
        }
        return row;
    }
    void DyePage(StackPanel g){
        var top=new DockPanel();
        Dock(top,Btn("heart","收藏这套",()=>OpenTab(4),"",4,30,12),D.Right);
        Dock(top,Btn("reset","全部原色",()=>{var look46=CurrentStyle();look46.Tints=new string[6];foreach(var s in look46.Auras)s.Color="";PutOn(look46);},"保留单品和氛围，清除染色",0,30,12),D.Right,5);
        top.Children.Add(T("单品调色",p.Ink,15,true));Stack(g,top);
        if(TodayCostume>=0)Info(g,"调色针对日常穿搭，修改后今天会换回常服。",5);
        var look=CurrentLook();
        if(CurrentStyle().Auras.Any(a=>a.Effect!=0))Stack(g,Btn("","去氛围页调整两层颜色",()=>OpenTab(6),"",4,31,12),8);
        if(look.All(i=>i==0)){
            Info(g,"先挑一件衣服或配饰，再来调颜色吧。");
            Stack(g,Btn("","去挑穿搭",()=>OpenTab(0),"",2),10);return;
        }
        Info(g,"点色块试色，也可以自选颜色。点右侧箭头恢复该件原色。",5);
        for(int k=0;k<look.Length;k++){
            int layer=k;int item=look[k];if(item==0)continue;
            string def=Bird.Primary(layer,item),current=DayStyle.Tints[layer];
            string shade=Book.ColorOK(current)?current:def;
            var header=new DockPanel();
            var sample=Box(null,shade,4);sample.Width=17;sample.Height=17;Dock(header,sample,D.Left,7);
            Dock(header,T(Book.ColorOK(current)?shade:"原色",p.Dim,12),D.Right);
            header.Children.Add(T(Closet.Layers[layer]+"  ·  "+(layer==0?Closet.Clothes[item]:Closet.Names[item]),p.Ink,13,true));
            Stack(g,header,17);
            PaletteRow(g,current,def,c=>{var changed=CurrentStyle();changed.Tints[layer]=c;if(layer==5)changed.Auras[0].Color=c;PutOn(changed);});
        }
    }
}
}
