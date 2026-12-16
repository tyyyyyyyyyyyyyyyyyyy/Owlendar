using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Threading;
using System.Windows.Shapes;
using Path=System.Windows.Shapes.Path;
using B=System.Windows.Media.SolidColorBrush;
namespace OwlStudio {
partial class Main : Window {
    static readonly Dictionary<string,string> paths=new Dictionary<string,string>{
        {"dockLeft47","M4 4 H20 Q22 4 22 6 V18 Q22 20 20 20 H4 Q2 20 2 18 V6 Q2 4 4 4Z M9 4 V20 M17 9 L14 12 L17 15"},
        {"dockRight47","M4 4 H20 Q22 4 22 6 V18 Q22 20 20 20 H4 Q2 20 2 18 V6 Q2 4 4 4Z M15 4 V20 M7 9 L10 12 L7 15"},
        {"sun47","M17 12 A5 5 0 1 0 7 12 A5 5 0 1 0 17 12 M12 1 V4 M12 20 V23 M1 12 H4 M20 12 H23 M4 4 L6 6 M18 18 L20 20 M4 20 L6 18 M18 6 L20 4"},
        {"heart","M12 21 L3.5 12 Q-1 6 5 3.8 Q9 2.5 12 7 Q15 2.5 19 3.8 Q25 6 20.5 12 Z"},
        {"chat","M5 4 H19 Q22 4 22 7 V15 Q22 18 19 18 H10 L5 21 V18 Q2 18 2 15 V7 Q2 4 5 4 M7 11 H7.3 M12 11 H12.3 M17 11 H17.3"},
        {"four","M3 3 H10 V10 H3Z M14 3 H21 V10 H14Z M3 14 H10 V21 H3Z M14 14 H21 V21 H14Z"},
        {"lock","M5 10 H19 V21 H5Z M8 10 V7 A4 4 0 0 1 16 7 V10 M12 14 V17"},
        {"unlock","M5 10 H19 V21 H5Z M8 10 V7 A4 4 0 0 1 16 7 M12 14 V17"},
        {"mail","M2 5 H22 V19 H2 Z M2 5 L12 13 22 5"},
        {"photo","M3 3 H21 V21 H3 Z M3 17 L10 10 16 16 19 13 21 15 M16 7 H17"},
        {"prev","M15,5 L8,12 15,19"},{"next","M9,5 L16,12 9,19"},{"down","M6,9 L12,15 18,9"},
        {"plus","M12,4 V20 M4,12 H20"},{"minus","M5 12 H19"},{"max","M5 5 H19 V19 H5Z"},
        {"restore","M5 9 H15 V19 H5Z M9 9 V5 H19 V15 H15"},
        {"close","M5,5 L19,19 M5,19 L19,5"},{"check","M4 12 L10 18 20 6"},
        {"pin","M8 3 H16 L15 5 L16 11 L19 14 V15 H5 V14 L8 11 L9 5Z M12 15 V21"},
        {"search","M18 10.5 A7.5 7.5 0 1 0 3 10.5 A7.5 7.5 0 1 0 18 10.5 M16 16 L21 21"},
        {"tune","M3 7 H8 M13 7 H21 M3 17 H12 M17 17 H21 M13 7 A2.5 2.5 0 1 0 8 7 A2.5 2.5 0 1 0 13 7 M17 17 A2.5 2.5 0 1 0 12 17 A2.5 2.5 0 1 0 17 17"},
        {"grid","M3 7 Q3 5 5 5 H19 Q21 5 21 7 V19 Q21 21 19 21 H5 Q3 21 3 19Z M3 10 H21 M8 3 V7 M16 3 V7 M9 10 V21 M15 10 V21 M3 15 H21"},
        {"calendar","M3 7 Q3 5 5 5 H19 Q21 5 21 7 V19 Q21 21 19 21 H5 Q3 21 3 19Z M3 10 H21 M8 3 V7 M16 3 V7 M8 15 H11"},
        {"list","M3 6 L5 8 8 4 M12 6 H21 M3 13 L5 15 8 11 M12 13 H21 M4 20 H7 M12 20 H21"},
        {"circle","M21 12 A9 9 0 1 0 3 12 A9 9 0 1 0 21 12 M8 12 L11 15 16 9"},
        {"folder","M2.5 6 Q2.5 4 4.5 4 H10 L13 7 H20 Q22 7 22 9 V18 Q22 20 20 20 H4.5 Q2.5 20 2.5 18Z M3 10 H22"},
        {"upload","M12 15 V3 M7 8 L12 3 17 8 M4 14 V19 Q4 21 6 21 H18 Q20 21 20 19 V14"},
        {"download","M12 3 V15 M7 10 L12 15 17 10 M4 14 V19 Q4 21 6 21 H18 Q20 21 20 19 V14"},
        {"trash","M3 6 H21 M9 6 V3 H15 V6 M6 6 L7 21 H17 L18 6 M10 10 V17 M14 10 V17"},
        {"reset","M3 5 V11 H9 M3 11 A9 9 0 1 1 5 18"},
        {"clock","M21 12 A9 9 0 1 0 3 12 A9 9 0 1 0 21 12 M12 6 V12 L16 14"},
        {"repeat","M4 11 V9 Q4 5 8 5 H20 L17 2 M20 5 L17 8 M20 13 V15 Q20 19 16 19 H4 L7 22 M4 19 L7 16"},
        {"back","M10 5 L3 12 10 19 M3 12 H21"},
        {"bell","M4 18 H20 L18 14 V10 Q18 4 12 4 Q6 4 6 10 V14Z M10 21 H14 M12 2 V4"}
    };
    static B Brush(string c){return Paint.B(c);}
    static Thickness M(double a,double b=0,double c=0,double d=0){return new Thickness(a,b,c,d);}
    static StackPanel RowPanel(){return new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};}
    static TextBlock T(string text,string c,double size=13,bool bold=false){
        return new TextBlock{Text=text,Foreground=Brush(c),FontSize=size,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};}
    static Border Box(UIElement u,string bg,double radius=0,double pad=0){
        return new Border{Child=u,Background=bg==null?Brush("#00FFFFFF"):Brush(bg),CornerRadius=new CornerRadius(radius),Padding=new Thickness(pad)};}
    static new FrameworkElement Icon(string id,string c,double size=16) {
        var canvas=new Canvas{Width=24,Height=24};
        canvas.Children.Add(new Path{Data=Geometry.Parse(paths[id]),Stroke=Brush(c),StrokeThickness=id=="check"?2.6:1.85,StrokeLineJoin=PenLineJoin.Round,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round});
        return new Viewbox{Width=size,Height=size,Child=canvas,VerticalAlignment=VerticalAlignment.Center};
    }
    static void Tip(FrameworkElement b,string msg){
        b.ToolTip=new ToolTip{Content=new TextBlock{Text=msg,TextWrapping=TextWrapping.Wrap,MaxWidth=340,FontSize=13,LineHeight=21},Padding=new Thickness(10,6,10,6)};
        ToolTipService.SetInitialShowDelay(b,330);ToolTipService.SetShowDuration(b,24000);}
    static void Dock(DockPanel g,FrameworkElement el,Dock side=System.Windows.Controls.Dock.Left,double gap=0){
        DockPanel.SetDock(el,side);if(gap>0)el.Margin=side==System.Windows.Controls.Dock.Left?M(0,0,gap):M(gap);g.Children.Add(el);}
    static void Put(Grid g,UIElement el,int col=0,int row=0){Grid.SetColumn(el,col);Grid.SetRow(el,row);g.Children.Add(el);}
    static Grid Matrix(int cols,int rows=1){
        var g=new Grid();for(int i=0;i<cols;i++)g.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        for(int i=0;i<rows;i++)g.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
        return g;
    }
    static void Click(FrameworkElement el,Action act){
        el.Cursor=Cursors.Hand;
        el.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;el.CaptureMouse();};
        el.MouseLeftButtonUp+=(s,e)=>{
            if(e.Handled||!el.IsMouseCaptured)return;
            e.Handled=true;var pos=e.GetPosition(el);el.ReleaseMouseCapture();
            if(pos.X>=0&&pos.Y>=0&&pos.X<=el.ActualWidth&&pos.Y<=el.ActualHeight)act();
        };
    }
    static void Hover(Border b,string c){
        var old=b.Background;
        b.MouseEnter+=delegate{b.Background=Brush(c);};b.MouseLeave+=delegate{b.Background=old;};}
    Border Btn(string id,string label,Action act,string tip="",int style=0,int height=34,double font=13) {
        string color=style==2?Paint.On(p.Accent):style==3?p.Coral:style==4?p.Accent:p.Ink;
        var row=RowPanel();row.HorizontalAlignment=HorizontalAlignment.Center;
        if(id!="")row.Children.Add(Icon(id,color,label==""?16:16));
        if(label!=""){
            var t=T(label,color,font,style==2);if(id!="")t.Margin=M(6);row.Children.Add(t);}
        var b=Box(row,style==2?p.Accent:style==1?p.Hover:style==4?p.Tint(p.Accent,.14):null,8);
        b.Height=height;b.VerticalAlignment=VerticalAlignment.Center;
        b.Padding=M(label==""?0:11,0,label==""?0:11);
        if(label=="")b.Width=height;
        Hover(b,style==2?Paint.Mix(p.Accent,p.Ink,.12):style==3?p.Tint(p.Coral,.17):p.Tint(p.Ink,style==1?.14:.09));Click(b,act);
        if(tip!="")Tip(b,tip);
        b.Focusable=true;b.KeyDown+=(s,e)=>{if(e.Key==Key.Space||e.Key==Key.Enter){e.Handled=true;act();}};
        System.Windows.Automation.AutomationProperties.SetName(b,label==""?tip:label);
        return b;
    }
    static void Add(Panel g,FrameworkElement el,double gap=0) {if(gap>0)el.Margin=M(gap);g.Children.Add(el);}
    static void Stack(Panel g,FrameworkElement el,double gap=0){if(gap>0)el.Margin=M(0,gap);g.Children.Add(el);}
    void Info(Panel g,string value,int gap=10){
        var t=T(value,p.Sub,12);t.TextWrapping=TextWrapping.Wrap;t.LineHeight=20;Stack(g,t,gap);}
    Border Field(TextBox field){
        field.Foreground=Brush(p.Ink);field.Background=Brush("#00FFFFFF");field.BorderThickness=new Thickness(0);
        field.CaretBrush=Brush(p.Ink);field.SelectionBrush=Brush(p.Accent);field.SelectionOpacity=.38;field.FontSize=14;
        field.VerticalContentAlignment=VerticalAlignment.Center;field.FocusVisualStyle=null;
        var b=Box(field,p.Base,7,7);b.BorderBrush=Brush(p.Line);b.BorderThickness=new Thickness(1);
        field.GotKeyboardFocus+=delegate{b.BorderBrush=Brush(p.Accent);};
        field.LostKeyboardFocus+=delegate{b.BorderBrush=Brush(p.Line);};
        return b;
    }
}
}
