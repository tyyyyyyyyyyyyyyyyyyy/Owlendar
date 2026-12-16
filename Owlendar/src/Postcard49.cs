using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    const string Release49="4.9.0";
    static readonly string[] Authors49={"yiiii.tan.1@gmail.com","xihaaa@163.com"};
    static readonly string[] Messages49={
        "今天的留白，也算一项安排。","一件大事，可以从一个很小的勾开始。",
        "月亮值夜班，你不用。","写下一个好问题，今天就有了收获。",
        "没写完的那页，明天还在等你。","日历翻了页，好奇心也跟着出发。",
        "先把肩膀放松，再去收集今天的灵感。","你负责慢慢长大，我负责记住小事。",
        "我们把今天最亮的一颗星留给了你。","忙完这一格，记得给自己留一格。"
    };
    int note49=-1;
    static string Letter49(int index){
        return "mailto:"+Authors49[index]+"?subject="+Uri.EscapeDataString("猫头鹰计划表 "+Release49+" · 使用反馈");
    }
    void Logo49(Grid g,double x,double h){
        var brand=Btn("","Owlendar",About49,"关于与反馈  ·  联系两位创作者  F1",0,24,14);
        brand.Padding=M(2,0,3);brand.Margin=M(x-2,h<100?6:13);
        brand.HorizontalAlignment=HorizontalAlignment.Left;brand.VerticalAlignment=VerticalAlignment.Top;
        var content=(StackPanel)brand.Child;
        var text=(TextBlock)content.Children[0];text.Foreground=Brush(p.Sub);text.FontWeight=FontWeights.SemiBold;
        Add(content,Icon("mail",p.Accent,14),6);
        g.Children.Add(brand);
    }
    sealed class Stationery49:FrameworkElement {
        public Paint Palette;
        protected override void OnRender(DrawingContext d){
            var p=Palette;
            d.PushTransform(new ScaleTransform(ActualWidth/400,ActualHeight/116));
            var ink=p.Night?"#FDF6CC":"#FFB262";
            d.DrawRectangle(new LinearGradientBrush(Paint.C(p.Sky),Paint.C(p.Hover),26),null,new Rect(0,0,400,116));
            SkyScene.Shape(d,p.Tint(p.Accent,.12),"M0 90 Q60 64 154 94 T307 82 Q353 61 400 80 V116 H0Z");
            SkyScene.Shape(d,p.Tint(p.Base,.54),"M0 104 Q75 82 158 100 T305 95 Q346 78 400 98 V116 H0Z");
            var trail=new Pen(Brush(p.Tint(p.Ink,.37)),1.3){DashStyle=new DashStyle(new double[]{2,4},0),DashCap=PenLineCap.Round};
            d.DrawGeometry(null,trail,Geometry.Parse("M204 93 C247 65 311 109 321 74 C332 44 281 60 309 82 Q331 99 367 44"));
            SkyScene.Shape(d,"#FFFCED","M337 32 L383 16 L367 55 L358 40 L348 46 L350 39 Z");
            SkyScene.Shape(d,"#ABBFFB","M348 46 L350 38 383 16 358 40Z");
            SkyScene.Shape(d,"#7D95DF","M348 46 L358 40 354 37Z");
            foreach(Point t in new[]{new Point(22,21),new Point(83,37),new Point(151,23),new Point(199,29),new Point(331,16),new Point(383,83)}){
                d.PushTransform(new TranslateTransform(t.X,t.Y));
                SkyScene.Shape(d,ink,"M0 -5 Q0 0 4 0 Q0 0 0 5 Q0 0 -4 0 Q0 0 0 -5Z");d.Pop();
            }
            d.Pop();
        }
    }
    void About49(){
        var g=Open("关于与反馈",About49,false,456);
        var card=new StackPanel();
        var backdrop=new Grid{Height=116,ClipToBounds=true};
        backdrop.Children.Add(new Stationery49{Palette=p});
        var lineup=new Canvas{Width=400,Height=116};
        var stamp=new Viewbox{Child=lineup,Stretch=Stretch.Uniform};
        backdrop.Children.Add(stamp);
        Stack(card,backdrop);
        var message=T("",p.Ink,12,true);message.TextWrapping=TextWrapping.Wrap;
        var under=new DockPanel{Margin=M(12,6,9,6)};
        Action shuffle=()=>{
            note49=note49<0?today.DayOfYear%Messages49.Length:(note49+1)%Messages49.Length;
            message.Text=Messages49[note49];lineup.Children.Clear();
            for(int i=0;i<3;i++){
                var who=(i+note49)%3;var body=MakeBirdFor(who,i==1?85:69);
                if(!life.Reduced&&i==1)body.Perform(new[]{15,16,21,20}[note49%4],.49);
                Canvas.SetLeft(body,new[]{9,67,139}[i]);Canvas.SetTop(body,i==1?17:33);lineup.Children.Add(body);
            }
            var logo=T("Owlendar",p.Ink,21,true);Canvas.SetLeft(logo,221);Canvas.SetTop(logo,27);lineup.Children.Add(logo);
            var version=T("猫头鹰计划表  "+Release49,p.Sub,12);Canvas.SetLeft(version,222);Canvas.SetTop(version,58);lineup.Children.Add(version);
        };
        int saved=note49;if(saved>=0)note49=(saved+Messages49.Length-1)%Messages49.Length;
        shuffle();
        Dock(under,Btn("repeat","换一张",shuffle,"下一张伙伴明信片",4,27,11.5),D.Right,6);
        under.Children.Add(message);Stack(card,under);
        Stack(g,Box(card,p.Tint(p.Accent,.08),10));
        Label(g,"写给两位创作者",17);
        Info(g,"想加个功能，遇到不好用的地方，或有新的伙伴点子？欢迎写信给我们，选下面任一邮箱就好。",5);
        var hint=T("「写邮件」会打开默认邮件应用，发送前由你检查内容。",p.Sub,11.8);hint.TextWrapping=TextWrapping.Wrap;
        for(int i=0;i<Authors49.Length;i++){
            int id=i;string address=Authors49[i];
            Action copy=()=>{
                if(testing)return;
                try{Clipboard.SetText(address);hint.Text="已复制  "+address;}
                catch{hint.Text="剪贴板暂时不可用，请选中邮箱地址后复制。";}
            };
            var line=new DockPanel();
            Dock(line,Btn("mail","写邮件",()=>{
                if(testing)return;
                try{Process.Start(new ProcessStartInfo(Letter49(id)){UseShellExecute=true});}
                catch{hint.Text="没有可用的邮件应用。点「复制」，再粘贴到网页邮箱即可。";}
            },"在默认邮件应用中新建草稿",4,31,12),D.Right,5);
            Dock(line,Btn("","复制",copy,"复制 "+address,1,31,12),D.Right,6);
            var tag=new TextBox{Text=address,IsReadOnly=true,BorderThickness=new Thickness(0),Background=Brush("#00000000"),
                Foreground=Brush(p.Ink),FontSize=14,FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center,
                FontFamily=new FontFamily("Segoe UI"),Padding=M(1),IsReadOnlyCaretVisible=true};
            line.Children.Add(tag);Stack(g,Box(line,p.Tint(p.Sub,.08),10,9),8);
        }
        Stack(g,hint,8);
        Info(g,"反馈不自动附带日程、聊天或配置。截图请先遮住私人信息，切勿发送邮箱授权码和密钥。",5);
        Label(g,"刚开始用？",14);
        Info(g,"Ctrl + N 新建日程，Ctrl + F 查旧记录。点击左侧色条勾选完成。想找回这页，按 F1 或点左上角的小信封。",4);
        Stack(g,Choice(new[]{"伙伴玩法","设置页排版","导入与备份"},-1,i=>{if(i==0)LifeActionPanel();else if(i==1)Spacing48();else Files();}),8);
        Label(g,"数据与服务",14);
        Info(g,"日程和聊天保存在本机。提醒需要程序保持运行。邮件、微信推送和联网天气均由你选择开启。",4);
        Info(g,"天气数据由 Open-Meteo 提供（CC BY 4.0），地名来自 GeoNames。伙伴天气由气温、风速及天气代码生成。",4);
    }
}
}
