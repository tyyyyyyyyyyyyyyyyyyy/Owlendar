using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    static readonly string[] ReaderFaces48={"Segoe UI, Microsoft YaHei UI, Microsoft YaHei","Microsoft YaHei UI, Microsoft YaHei","SimSun, Microsoft YaHei","KaiTi, Microsoft YaHei"};
    static void Space48(FrameworkElement element,Options style){
        if(element==null)return;
        var container=element as Panel;
        if(container!=null&&!(container is Canvas)){
            foreach(UIElement child in container.Children){
                var part=child as FrameworkElement;if(part==null)continue;
                var m=part.Margin;
                if(container is Grid&&part is Border&&m.Left>=1&&m.Left<=6&&m.Left==m.Right){
                    double x=Math.Max(.5,m.Left+style.TileGap48*.5);
                    double y=Math.Max(.5,m.Top+style.TileGap48*.5+style.RowGap48*.35);
                    part.Margin=new Thickness(x,y,x,y);
                }
                if(container is StackPanel&&((StackPanel)container).Orientation==Orientation.Vertical&&m.Top>=3)
                    part.Margin=new Thickness(m.Left,Math.Max(1,m.Top+style.RowGap48),m.Right,m.Bottom);
                if(container is StackPanel&&((StackPanel)container).Orientation==Orientation.Horizontal&&part is TextBlock&&m.Left==6)
                    part.Margin=M(Math.Max(2,6+style.TileGap48));
                Space48(part,style);
            }
        }
        var box=element as Border;
        if(box!=null)Space48(box.Child as FrameworkElement,style);
        var label=element as TextBlock;
        if(label!=null&&label.TextWrapping==TextWrapping.Wrap&&style.Line48!=0)
            label.LineHeight=Math.Max(label.FontSize*1.28,(double.IsNaN(label.LineHeight)?label.FontSize*1.5:label.LineHeight)+style.Line48);
    }
    Action spacing48;
    void Style48(Border sheet,StackPanel contents){
        if(opt.ReaderFace48!=0)TextBlock.SetFontFamily(sheet,new FontFamily(ReaderFaces48[opt.ReaderFace48]));
        double zoom=opt.Zoom48/100.0;
        zoom=Math.Min(zoom,(W-24)/sheet.Width);
        if(zoom!=1)sheet.LayoutTransform=new ScaleTransform(zoom,zoom);
        spacing48=null;
        if(opt.TileGap48==0&&opt.RowGap48==0&&opt.Line48==0)return;
        bool done=false;
        Action apply=()=>{if(done)return;done=true;Space48(contents,opt);};
        spacing48=apply;sheet.Loaded+=delegate{apply();};
    }
    void Spacing48(){
        var g=Open("设置页排版",Spacing48,false,440);
        Action refresh=()=>{opt.Clamp();saveTimer.Stop();saveTimer.Start();Spacing48();};
        Info(g,"只调整设置和伙伴面板。日历里的计划字号仍在「调整外观」里单独设置。",0);
        Label(g,"快捷搭配",10);
        Stack(g,Choice(new[]{"紧凑","默认","大字舒展"},-1,k=>{
            opt.Zoom48=new[]{90,100,116}[k];opt.RowGap48=new[]{-3,0,3}[k];opt.TileGap48=new[]{-2,0,2}[k];opt.Line48=new[]{-2,0,2}[k];
            if(k==1)opt.ReaderFace48=0;refresh();
        }),4);
        Label(g,"界面字体",11);
        Stack(g,Choice(new[]{"系统","微软雅黑","宋体","楷体"},opt.ReaderFace48,k=>{opt.ReaderFace48=k;refresh();}),5);
        Action<string,int,int,int,int,string,Action<int>> adjust=(label,v,low,high,step,unit,set)=>{
            var row=new DockPanel();
            Action<int> bump=n=>{set(Options.Limit(n,low,high));refresh();};
            var plus=Btn("plus","",()=>bump(v+step),"增加"+label,1,30);plus.IsEnabled=v<high;
            Dock(row,plus,D.Right);
            var value=T((v>0&&unit!="%"?"+":"")+v+unit,p.Accent,13,true);value.Width=74;value.TextAlignment=TextAlignment.Center;
            Dock(row,value,D.Right);
            var minus=Btn("minus","",()=>bump(v-step),"减小"+label,1,30);minus.IsEnabled=v>low;
            Dock(row,minus,D.Right);row.Children.Add(T(label,p.Ink,13,true));Stack(g,row,10);
        };
        adjust("字号与界面缩放",opt.Zoom48,84,126,2,"%",v=>opt.Zoom48=v);
        adjust("正文行距",opt.Line48,-3,6,1," px",v=>opt.Line48=v);
        adjust("选项上下间距",opt.RowGap48,-4,6,1," px",v=>opt.RowGap48=v);
        adjust("图标与卡片间距",opt.TileGap48,-3,6,1," px",v=>opt.TileGap48=v);
        Label(g,"实时预览",13);
        var sample=new StackPanel();
        Info(sample,PetName+"带着一本小书来找你了。\n今天想接着上次的进度往下读吗？",0);
        Stack(sample,Choice(new[]{"查记录","打开衣柜","回到设置"},-1,i=>{if(i==0)Search();else if(i==1)OpenTab(0);else Hub();}),8);
        Stack(g,Box(sample,p.Tint(p.Accent,.09),10,12),7);
        Info(g,"调整会自动保存。点「默认」恢复本页全部选项。",9);
    }
}
}
