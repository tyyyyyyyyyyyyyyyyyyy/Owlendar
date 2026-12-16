using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Linq;
using System.Windows.Threading;
using System.Windows.Media.Effects;
using System.Collections.Generic;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    ScrollViewer scroller;
    void ScrollLook(ScrollViewer viewer){
        string xaml=@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='{x:Type ScrollBar}' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
        <Setter Property='Width' Value='10'/><Setter Property='Margin' Value='0,6,2,6'/>
        <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='{x:Type ScrollBar}'>
        <Grid Background='Transparent'>
        <Grid.Resources>
        <Style TargetType='{x:Type RepeatButton}'><Setter Property='Template'><Setter.Value>
        <ControlTemplate TargetType='{x:Type RepeatButton}'><Border Background='Transparent'/></ControlTemplate>
        </Setter.Value></Setter></Style></Grid.Resources>
        <Track x:Name='PART_Track' Orientation='Vertical' IsDirectionReversed='True'>
        <Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageUpCommand'/></Track.DecreaseRepeatButton>
        <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='{x:Type Thumb}'>
        <Border Background='@COLOR@' Margin='2,1' CornerRadius='3'/>
        </ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
        <Track.IncreaseRepeatButton><RepeatButton Command='ScrollBar.PageDownCommand'/></Track.IncreaseRepeatButton>
        </Track></Grid></ControlTemplate></Setter.Value></Setter></Style>";
        viewer.Resources[typeof(System.Windows.Controls.Primitives.ScrollBar)]=System.Windows.Markup.XamlReader.Parse(xaml.Replace("@COLOR@",p.Tint(p.Sub,.36)));
    }
    bool onLeft;
    void Dismiss(){
        CancelPetInteraction462();StopGesture();
        if(pane==null)return;
        StopShow48();spacing48=null;skyRefresh47=null;searchOrder47++;
        root.Children.Remove(shade);root.Children.Remove(pane);
        saveAction=null;panelState=null;pane=null;scroller=null;Keyboard.ClearFocus();
    }
    StackPanel Open(string title,Action again=null,bool light=false,int width=352){
        double previous=again!=null&&again==panelState&&scroller!=null?scroller.VerticalOffset:0;
        Dismiss();panelState=again;
        shade=Box(null,light?null:"#52101320");root.Children.Add(shade);
        shade.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;};
        shade.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;Dismiss();};
        var wrap=new DockPanel();
        var head=new DockPanel{Margin=M(18,13,12,12)};
        Dock(head,Btn("close","",Dismiss,"关闭  Esc",0,30),D.Right);
        if(light)Dock(head,Btn(onLeft?"dockRight47":"dockLeft47","",()=>{onLeft=!onLeft;if(again!=null)again();else Settings();},onLeft?"将面板移到右侧":"将面板移到左侧",0,30),D.Right);
        bool styled48=SetupHead47(head,title,again,ref width);Dock(wrap,head,D.Top);
        Dock(wrap,new Border{Height=1,Background=Brush(p.Line)},D.Top);
        var stack=new StackPanel{Margin=M(18,14,18,18)};
        scroller=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Content=stack};
        ScrollLook(scroller);
        wrap.Children.Add(scroller);
        pane=Box(wrap,p.Panel,14);
        pane.BorderBrush=Brush(p.Line);pane.BorderThickness=new Thickness(1);
        pane.Effect=new DropShadowEffect{BlurRadius=26,ShadowDepth=3,Color=Colors.Black,Opacity=.25};
        pane.HorizontalAlignment=light&&onLeft?HorizontalAlignment.Left:HorizontalAlignment.Right;
        pane.Margin=new Thickness(10);pane.Width=width;
        if(styled48)Style48(pane,stack);
        root.Children.Add(pane);
        if(previous>0)scroller.ScrollToVerticalOffset(previous);
        return stack;
    }

    void Label(Panel g,string text,int gap=15){Stack(g,T(text,p.Sub,12,true),gap);}
    Grid Choice(string[] items,int selected,Action<int> select,int columns=0){
        int n=columns==0?items.Length:columns;
        var g=Matrix(n,(items.Length+n-1)/n);
        for(int i=0;i<items.Length;i++){
            int j=i;
            var button=Btn("",items[j],()=>select(j),"",selected==j?2:1,31,12);
            button.Padding=new Thickness(0);button.Margin=new Thickness(2);
            Put(g,button,i%n,i/n);
        }
        return g;
    }
    void Switch(Panel stack,string label,bool enabled,Action<bool> action,int gap=14){
        var d=new DockPanel();var knob=Box(null,enabled?Paint.On(p.Accent):p.Sub,9);
        knob.Width=15;knob.HorizontalAlignment=enabled?HorizontalAlignment.Right:HorizontalAlignment.Left;
        var track=Box(knob,enabled?p.Accent:p.Tint(p.Ink,.15),11,3);
        track.Width=38;track.Height=21;Dock(d,track,D.Right);d.Children.Add(T(label,p.Ink));
        var b=Box(d,null,5);Click(b,()=>action(!enabled));Stack(stack,b,gap);
    }
    void Gauge(Panel stack,string label,int value,int min,int max,int step,string suffix,Action<int> set,Func<int,string> format=null){
        Func<int,string> display=n=>format==null?n+suffix:format(n);
        var d=new DockPanel();var number=T(display(value),p.Accent,13,true);Dock(d,number,D.Right);
        d.Children.Add(T(label,p.Ink));Stack(stack,d,15);
        var area=new Grid{Height=24,Background=Brush("#00FFFFFF"),Cursor=Cursors.Hand,Focusable=true};
        var off=Box(null,p.Line,3);off.Height=5;off.Margin=M(6,0,6);
        var fill=Box(null,p.Accent,3);fill.Height=5;fill.HorizontalAlignment=HorizontalAlignment.Left;fill.Margin=M(6);
        var knob=Box(null,p.Accent,9);knob.Width=15;knob.Height=15;knob.HorizontalAlignment=HorizontalAlignment.Left;
        area.Children.Add(off);area.Children.Add(fill);area.Children.Add(knob);
        Action sync=()=>{
            double x=Math.Max(0,(area.ActualWidth-16)*(value-min)/(max-min));
            knob.Margin=M(x);fill.Width=x;number.Text=display(value);
        };
        Action<int> change=n=>{n=Options.Limit(n,min,max);if(n==value)return;value=n;sync();set(value);Change(false);};
        Action drag=()=>{double t=(Mouse.GetPosition(area).X-8)/Math.Max(1,area.ActualWidth-16);change(min+(int)Math.Round(t*(max-min)/step)*step);};
        area.SizeChanged+=delegate{sync();};
        area.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;area.Focus();area.CaptureMouse();drag();};
        area.MouseMove+=delegate{if(area.IsMouseCaptured)drag();};
        area.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;area.ReleaseMouseCapture();};
        area.KeyDown+=(s,e)=>{if(e.Key==Key.Left||e.Key==Key.Right)change(value+step*(e.Key==Key.Left?-1:1));};
        area.PreviewMouseWheel+=(s,e)=>{e.Handled=true;change(value+Math.Sign(e.Delta)*step);};
        Stack(stack,area,3);
    }
    readonly string[] colors={"#93AFFB","#9E8BF5","#EF96C8","#F58E85","#F5B968","#8CCF9C","#54C7BC","#6ABFEA"};
    Grid Swatches(string color,Action<string> choose,bool auto=false){
        var g=Matrix(colors.Length+(auto?1:0));
        int i=0;
        if(auto){var reset=Btn("reset","",()=>choose(""),"跟随主题",color==""?4:0,28);Put(g,reset,i++);}
        foreach(string val in colors){
            string c=val;
            var b=Box(c==color?Icon("check",Paint.On(c),16):null,c,13);
            b.Width=24;b.Height=24;var wrap=Box(b,null,14);wrap.Height=32;Click(wrap,()=>choose(c));Tip(wrap,c);Put(g,wrap,i++);
        }return g;
    }
    void Settings(){
        var stack=Open("调整外观",Settings,true);
        Stack(stack,Btn("tune","设置页排版 · 字体和间距",Spacing48,"单独调整设置面板",4,31,12));
        var top=new DockPanel();
        Dock(top,Btn("reset","恢复默认",()=>{opt.Theme=0;opt.Accent="";opt.Size=13;opt.Tracking=0;opt.Density=1;opt.CardGap=4;opt.Leading=145;opt.Condense=false;opt.Stream=true;opt.LunarDays=true;opt.Alpha=100;opt.Weeks=3;opt.Start=0;opt.Time=opt.Hide=opt.AutoRows=false;opt.Holiday=opt.Artwork=opt.Lines=true;Change();},"恢复默认外观与视图",0,28,12),D.Right);
        top.Children.Add(T("配色主题",p.Sub,12,true));Stack(stack,top,8);
        var themes=Matrix(4);
        for(int i=0;i<4;i++){
            int j=i;var palette=new Paint(new Options{Theme=j});
            var visual=new StackPanel{Margin=M(0,5,0,6)};

            var thumb=new Viewbox{Child=new SkyScene(palette){Width=168,Height=112},Height=34};
            visual.Children.Add(thumb);
            var name=T(new[]{"夜航","晴空","薄荷","暮紫"}[j],palette.Ink,12,j==opt.Theme);
            name.HorizontalAlignment=HorizontalAlignment.Center;Stack(visual,name,4);
            var card=Box(visual,palette.Base,9);
            card.BorderThickness=new Thickness(2);card.BorderBrush=Brush(opt.Theme==i?p.Accent:p.Line);
            card.Margin=new Thickness(2);
            Click(card,()=>{opt.Theme=j;opt.Accent="";Change();});Put(themes,card,j);
        }
        Stack(stack,themes,5);
        Label(stack,"强调色");Stack(stack,Swatches(opt.Accent,s=>{opt.Accent=s;Change();},true),4);
        TypeControls(stack);
        Gauge(stack,"窗口不透明度",opt.Alpha,60,100,1,"%",v=>opt.Alpha=v);
        Label(stack,"显示范围");Modes(stack,false);
        Switch(stack,"显示农历日期",opt.LunarDays,v=>{opt.LunarDays=v;Change();});
        Switch(stack,"每周从周一开始",opt.Start==1,v=>{opt.Start=v?1:0;Change();});
        Switch(stack,"显示提醒时间",opt.Time,v=>{opt.Time=v;Change();});
        Switch(stack,"显示节日",opt.Holiday,v=>{opt.Holiday=v;Change();});
        Switch(stack,"隐藏已完成日程",opt.Hide,v=>{opt.Hide=v;Change();});
        Switch(stack,"显示日历分隔线",opt.Lines,v=>{opt.Lines=v;Change();});
        Switch(stack,"显示伙伴和风景",opt.Artwork,v=>{opt.Artwork=v;Change();});
        Info(stack,"外观会自动保存，按 Esc 关闭。",16);
    }

    void TypeControls(Panel g){
        Gauge(g,"日程字号",opt.Size*2+opt.Tracking,22,40,1,"",v=>{opt.Size=v/2;opt.Tracking=v%2;},v=>(v/2.0).ToString("0.#")+" px");
        Gauge(g,"文字行距",opt.Leading,125,200,1,"",v=>opt.Leading=v,v=>(v/100.0).ToString("0.00")+" 倍");
        Gauge(g,"日程之间的间距",opt.CardGap<0?4:opt.CardGap,1,14,1," px",v=>opt.CardGap=v);
        Label(g,"排版预设",6);
        Stack(g,Choice(new[]{"紧凑","适中","宽松"},opt.Density,i=>{opt.Density=i;opt.Leading=new[]{132,145,165}[i];opt.CardGap=2+i*2;Change();}),6);
    }
    void Modes(Panel g,bool close){
        Stack(g,Choice(new[]{"连续滚动","整月","1 周","2 周","3 周","4 周","5 周","6 周"},opt.Stream?0:opt.AutoRows?-1:opt.Weeks+1,i=>{
            ResetScroll();opt.Stream=i==0;
            if(i>0){opt.Weeks=i-1;opt.AutoRows=false;}
            if(close)Dismiss();Change();
        },4),6);
    }
    void Views(){
        var g=Open("日历视图",Views);
        Modes(g,true);
        Info(g,opt.Stream?"连续滚动可跨月查看。上下滚动日历，按 Home 回到今天。":"一周内的七天一起增高。内容超过一屏时，先滚动查看，再翻页。",8);
        Switch(g,"完整显示日程，自动换行",!opt.Condense,v=>{opt.Condense=!v;if(!v&&opt.LimitChars==0)opt.LimitChars=18;Change();});
        if(opt.Condense)Gauge(g,"摘要字数",opt.LimitChars,3,99,1," 字",v=>opt.LimitChars=v);
        Switch(g,"显示农历日期",opt.LunarDays,v=>{opt.LunarDays=v;Change();});
        Switch(g,"显示节日",opt.Holiday,v=>{opt.Holiday=v;Change();});
        Switch(g,"显示附件缩略图",opt.Images,v=>{opt.Images=v;Change();});
        Stack(g,Btn("tune","调整字号、行距和外观",Settings,"",4,36),16);
        Label(g,"固定视图设置",20);
        Switch(g,"整月固定显示 6 行",opt.FixedMonth,v=>{opt.FixedMonth=v;Change();});
        Switch(g,"根据窗口高度自动调整周数",opt.AutoRows&&!opt.Stream,v=>{opt.AutoRows=v;opt.Stream=false;if(v&&opt.Weeks==0)opt.Weeks=3;ResetScroll();Change();});
        if(opt.AutoRows&&!opt.Stream)Gauge(g,"自动模式最小行高",opt.MinRow,65,240,5," px",v=>opt.MinRow=v);
    }
    void Months(){Year(anchor.Year);}
    void Year(int year){
        if(year<1901||year>2199)return;
        var g=Open("跳转日期");
        var top=new DockPanel();
        Dock(top,Btn("prev","",()=>Year(year-1),"上一年",1));
        Dock(top,Btn("next","",()=>Year(year+1),"下一年",1),D.Right);
        var title=T(year+" 年",p.Ink,17,true);title.HorizontalAlignment=HorizontalAlignment.Center;top.Children.Add(title);Stack(g,top);
        Stack(g,Choice(Enumerable.Range(1,12).Select(v=>v+" 月").ToArray(),anchor.Year==year?anchor.Month-1:-1,i=>Go(new DateTime(year,i+1,1)),3),15);
        Stack(g,Btn("calendar","回到今天",()=>Go(today),"",4,38),16);
    }
}
}
