using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shell;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Threading;

using D=System.Windows.Controls.Dock;
using Row=System.Collections.Generic.Dictionary<string,object>;
[assembly:System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
[assembly:System.Reflection.AssemblyTitle("Owlendar · 猫头鹰计划表")]
[assembly:System.Reflection.AssemblyProduct("猫头鹰计划表 · 高清日历")]
[assembly:System.Reflection.AssemblyVersion("4.9.0.0")]
[assembly:System.Reflection.AssemblyFileVersion("4.9.0.0")]
namespace OwlStudio {
partial class Main : Window {

    Store store;
    Book book=new Book();
    Options opt=new Options();
    Paint p;
    DateTime today=DateTime.Today,anchor,first;
    Grid root,layout,sheet;
    Border shade,pane;
    DispatcherTimer saveTimer,resizeTimer,clock;
    int rows;
    Action panelState,saveAction;
    bool compact,testing;
    string[] days={"日","一","二","三","四","五","六"};
    public Main(string folder,bool test=false){
        testing=test;store=new Store(folder);
        if(File.Exists(store.DataFile))book.Rows=Book.Load(store.DataFile);
        try{
            if(File.Exists(store.ConfigFile))opt=Store.Read<Options>(store.ConfigFile);
            if(opt==null)throw new InvalidDataException();
            opt.Clamp();
        }catch{
            opt=new Options();opt.Clamp();appearanceLocked49=true;
            loadProblems+="外观设置（仅临时使用默认值） ";
        }
        Title="猫头鹰计划表  ·  Owlendar 4.9.0";FontFamily=new FontFamily("Segoe UI, Microsoft YaHei UI, Microsoft YaHei");
        Language=System.Windows.Markup.XmlLanguage.GetLanguage("zh-CN");
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        UseLayoutRounding=true;SnapsToDevicePixels=true;
        TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(this,TextRenderingMode.ClearType);
        RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
        WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brush("#00000000");ResizeMode=ResizeMode.CanResize;MinWidth=740;MinHeight=464;
        Width=Math.Min(opt.Remember?opt.Width:1120,SystemParameters.WorkArea.Width-24);Height=Math.Min(opt.Remember?opt.Height:684,SystemParameters.WorkArea.Height-20);
        if(opt.Remember&&opt.WinX!=-99999&&SystemParameters.WorkArea.Contains(new Point(opt.WinX+90,opt.WinY+32))){
            WindowStartupLocation=WindowStartupLocation.Manual;Left=opt.WinX;Top=opt.WinY;
        }
        LoadExtras();LoadJournal();LoadCollection();
        LifeLoad();ResearchLifeLoad();WeatherLifeLoad();
        WindowChrome.SetWindowChrome(this,new WindowChrome{CaptionHeight=0,ResizeBorderThickness=new Thickness(6),GlassFrameThickness=new Thickness(0),UseAeroCaptionButtons=false,CornerRadius=new CornerRadius(0)});
        root=new Grid{ClipToBounds=true};root.PreviewMouseDown+=PetOutsidePress462;Content=root;
        anchor=today;
        saveTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(350)};
        saveTimer.Tick+=delegate{saveTimer.Stop();SaveOptions();};
        resizeTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(65)};
        resizeTimer.Tick+=delegate{resizeTimer.Stop();if(WindowState!=WindowState.Minimized)Draw();};
        SizeChanged+=delegate{resizeTimer.Stop();resizeTimer.Start();};
        StateChanged+=delegate{if(WindowState!=WindowState.Minimized)Draw();else LifeFocusPause();};
        LocationChanged+=delegate{Recall();};
        Deactivated+=delegate{CancelPetInteraction462();};
        Closing+=(s,e)=>{
            if(testing)return;
            if(sending>0&&!Ask("仍有提醒正在发送，退出可能中断发送。确定退出？")){e.Cancel=true;return;}
            StopMotion();saveTimer.Stop();SaveOptions();EndExtras();
        };
        PreviewKeyDown+=Keys;
        clock=new DispatcherTimer{Interval=TimeSpan.FromSeconds(12)};
        clock.Tick+=delegate{Tick();};
        if(!testing)clock.Start();

        Loaded+=delegate{Draw();if(!testing){StartExtras();Tick();}};
        Draw();
    }
    internal bool appearanceLocked49;
    void SaveOptions(){
        if(testing||!lifeBackupReady||appearanceLocked49)return;
        if(WindowState==WindowState.Normal&&ActualWidth>=MinWidth){opt.Width=(int)ActualWidth;opt.Height=(int)ActualHeight;if(!double.IsNaN(Left)){opt.WinX=(int)Left;opt.WinY=(int)Top;}}
        try{Store.Save(store.ConfigFile,opt);}catch{Warn("无法保存外观设置。请检查本地存储空间和写入权限。");}
    }
    void Change(bool reopen=true){
        opt.Clamp();saveTimer.Stop();saveTimer.Start(); Draw();
        if(reopen&&panelState!=null)panelState();
    }
    void Warn(string s){MessageBox.Show(this,s,"猫头鹰计划表",MessageBoxButton.OK,MessageBoxImage.Information);}
    bool Ask(string s){return MessageBox.Show(this,s,"猫头鹰计划表",MessageBoxButton.OKCancel,MessageBoxImage.Question,MessageBoxResult.Cancel)==MessageBoxResult.OK;}
    void Keys(object sender,KeyEventArgs e){
        if(e.Key==Key.P&&Keyboard.Modifiers==(ModifierKeys.Control|ModifierKeys.Shift)){e.Handled=true;LifePauseToggle();return;}
        if(e.Key==Key.Escape&&pane!=null){e.Handled=true;Dismiss();return;}
        if(e.Key==Key.Escape&&ManualPetBusy462){e.Handled=true;CancelPetInteraction462();return;}
        if(e.Key==Key.Escape&&(OnTrip||LifeVisiting||lifeExploreCanvas!=null||player!=null)){
            e.Handled=true;Recall();LifeEndVisit();LifeEndCompanionVisuals();StopGesture();return;
        }
        if(Keyboard.Modifiers==ModifierKeys.Control&&e.Key==Key.Enter&&saveAction!=null){e.Handled=true;saveAction();return;}
        if(pane!=null)return;
        bool ctrl=Keyboard.Modifiers==ModifierKeys.Control;
        if(e.Key==Key.F1&&Keyboard.Modifiers==ModifierKeys.None){e.Handled=true;About49();return;}
        if(e.Key==Key.Up||e.Key==Key.Down){Nudge(e.Key==Key.Up?-56:56);e.Handled=true;return;}
        if(ctrl&&e.Key==Key.N)Edit(today,null);
        else if(ctrl&&e.Key==Key.Q)Board();
        else if(ctrl&&e.Key==Key.O)Chat();
        else if(ctrl&&e.Key==Key.F)Search();
        else if(ctrl&&e.Key==Key.OemComma)Settings();
        else if(e.Key==Key.Home)Go(today);
        else if(e.Key==Key.PageDown)Move(1);
        else if(e.Key==Key.PageUp)Move(-1);
        else return;
        e.Handled=true;
    }
    double W {get{return ActualWidth>0?ActualWidth:Width;}}
    double H {get{return ActualHeight>0?ActualHeight:Height;}}
    DateTime Week(DateTime d){return d.AddDays(-((int)d.DayOfWeek+7-opt.Start)%7);}
    void Dates(){
        if(opt.Stream){first=Week(anchor);rows=3;return;}
        first=Week(opt.Weeks==0?new DateTime(anchor.Year,anchor.Month,1):anchor);
        rows=opt.Weeks==0? (int)Math.Ceiling((new DateTime(anchor.Year,anchor.Month,1).AddMonths(1)-first).Days/7.0):opt.Weeks;
        if(opt.Weeks==0&&opt.FixedMonth)rows=6;
        if(opt.Weeks>0&&opt.AutoRows)rows=Options.Limit((int)((H-(H<570?159:198))/opt.MinRow),1,6);
    }
    void Move(int n){Go(!opt.Stream&&opt.Weeks==0?anchor.AddMonths(n):anchor.AddDays(n*7));}
    void Go(DateTime d){if(d.Year<1901||d.Year>2199)return;ResetScroll();anchor=d.Date;Dismiss();Draw();}
    void ToggleMax(){WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;}

    void Draw(){
        CancelPetInteraction462();StopGesture();Recall();LifeEndVisit();LifeEndCompanionVisuals();bird=null;lifeHeader=null;petHit462=null;
        StopMotion();p=new Paint(opt);Dates();compact=W<930;
        Topmost=opt.Pin;
        WindowChrome.GetWindowChrome(this).ResizeBorderThickness=new Thickness(opt.Locked?0:6);
        if(layout!=null)root.Children.Remove(layout);
        layout=new Grid{Background=Brush(p.Base),Opacity=opt.Alpha/100.0};
        RenderOptions.SetClearTypeHint(layout,ClearTypeHint.Enabled);
        root.Children.Insert(0,layout);
        root.Margin=WindowState==WindowState.Maximized?new Thickness(7):new Thickness(0);
        bool small=H<570;
        double hh=small?90:112;
        foreach(double rh in new[]{hh,small?32:40,-1,small?35:44})
            layout.RowDefinitions.Add(new RowDefinition{Height=rh<0?new GridLength(1,GridUnitType.Star):new GridLength(rh)});
        Put(layout,Header(hh));
        var labels=Matrix(7);labels.Margin=M(16,0,16);
        for(int i=0;i<7;i++){
            int dow=(i+opt.Start)%7;
            var t=T("周"+days[dow],dow==6||dow==0?p.Coral:p.Sub,13,true);
            t.HorizontalAlignment=HorizontalAlignment.Center;
            dayTags[i]=t;Put(labels,t,i);
        }
        Put(layout,labels,0,1);
        Put(layout,Footer(0,0),0,3);
        BuildAgendaSurface(hh+(small?67:84)+2);
    }
    Grid Header(double h){
        var g=new Grid{Background=Brush(p.Base)};lifeHeader=g;
        if(opt.Artwork){
            g.Children.Add(new SkyScene(p,false,true));
            HeaderOwl(g,h);
        }
        g.MouseLeftButtonDown+=(s,e)=>{if(!opt.Locked&&e.ChangedButton==MouseButton.Left){if(e.ClickCount==2)ToggleMax();else if(e.LeftButton==MouseButtonState.Pressed)DragMove();}};
        double left=opt.Artwork?108:24;
        Logo49(g,left,h);HeaderSky47(g,left+26,h); 
        var window=RowPanel();window.VerticalAlignment=VerticalAlignment.Top;window.HorizontalAlignment=HorizontalAlignment.Right;
        window.Margin=M(0,6,9);
        Add(window,Btn(opt.Locked?"lock":"unlock","",()=>{opt.Locked=!opt.Locked;Change();},opt.Locked?"解锁位置和大小":"锁定位置和大小",opt.Locked?4:0,28),5);
        Add(window,Btn("pin","",()=>{opt.Pin=!opt.Pin;Change();},opt.Pin?"取消置顶":"窗口置顶",opt.Pin?4:0,28));
        Add(window,Btn("minus","",()=>WindowState=WindowState.Minimized,"最小化",0,28),8);
        Add(window,Btn(WindowState==WindowState.Maximized?"restore":"max","",ToggleMax,"最大化 / 还原",0,28),6);
        Add(window,Btn("close","",Close,"退出日历",3,28),6);
        g.Children.Add(window);
        var month=RowPanel();month.HorizontalAlignment=HorizontalAlignment.Left;
        month.Margin=M(left,h<100?29:31);
        var title=RowPanel();monthText=T(anchor.ToString("yyyy 年 M 月"),p.Ink,compact?22:26,true);Add(title,monthText);Add(title,Icon("down",p.Sub,15),7);
        var target=Box(title,null,7);Click(target,Months);Tip(target,"跳转到其他月份");Add(month,target);
        var nav=RowPanel();
        Add(nav,Btn("prev","",()=>Move(-1),!opt.Stream&&opt.Weeks==0?"上一月":"上一周",0,30));
        Add(nav,Btn("","今天",()=>Go(today),"回到今天  Home",0,30,13));
        Add(nav,Btn("next","",()=>Move(1),!opt.Stream&&opt.Weeks==0?"下一月":"下一周",0,30));
        var pill=Box(nav,Paint.Mix(p.Panel,p.Sky,.26),9,1);
        pill.BorderBrush=Brush(p.Tint(p.Ink,.15));pill.BorderThickness=new Thickness(1);
        Add(month,pill,compact?12:22);g.Children.Add(month);
        var actions=RowPanel();actions.HorizontalAlignment=HorizontalAlignment.Right;
        actions.Margin=M(0,h<100?29:31,18);
        Add(actions,Btn("search",W>=1120?"查记录":"",Search,"查日程、进度、每日总结并接着安排  Ctrl+F",0,35));
        var choose=Btn("grid",opt.Stream?"连续":opt.Weeks==0?"整月":opt.AutoRows?"自动":opt.Weeks+" 周",Views,"连续滚动、周数与整月视图",1,36);
        Add((StackPanel)choose.Child,Icon("down",p.Sub,12),8);
        Add(actions,choose,compact?4:10);
        Add(actions,Btn("tune",compact?"":"外观",Settings,"调整外观  Ctrl+,",1,36),compact?6:10);
        Add(actions,Btn("plus",compact?"新建":"新建日程",()=>Edit(today,null),"新建日程  Ctrl+N",2,36),compact?6:10);
        visitMonth47=month;visitButtons47=actions;
        g.Children.Add(actions);return g;
    }
    UIElement Footer(int done,int total){
        var bar=new DockPanel{LastChildFill=false,Margin=M(16,0,16)};
        var left=RowPanel();
        Add(left,Icon("circle",p.Accent,16),4);
        progressText=T("已完成  0 / 0",p.Sub,12,true);Add(left,progressText,8);
        var progress=Box(null,p.Line,3);progress.Width=compact?55:85;progress.Height=5;
        var inner=Box(null,p.Accent,3);inner.HorizontalAlignment=HorizontalAlignment.Left;
        inner.Width=total==0?0:Math.Round(progress.Width*done/total);progressLine=inner;progress.Child=inner;Add(left,progress,10);
        periodText=T("",p.Dim,12);if(!compact)Add(left,periodText,17);
        Dock(bar,left);
        Dock(bar,Btn("folder",book.Rows.Count==0?"导入日程":"日程文件",Files,"导入或导出日程",book.Rows.Count==0?4:0,30,12),D.Right);
        Dock(bar,Btn("list","今日清单",()=>Agenda(today),"查看今天的日程",0,30,12),D.Right,5);
        Dock(bar,Btn("four","四象限",Board,"任务收纳  Ctrl+Q",0,30,12),D.Right);
        Dock(bar,Btn("chat",PetName.Length>5?PetName.Substring(0,4)+"…":PetName,Chat,PetName+"聊天  Ctrl+O",0,30,12),D.Right);
        if(opt.ShowWeekly&&W>=985)Dock(bar,Btn("calendar","周报",()=>Weekly(today),"组会周报",0,30,12),D.Right);
        if(Focusing&&W>=1080){focusBadge=T("",p.Accent,12,true);RefreshFocus();var chip=Box(focusBadge,p.Tint(p.Accent,.14),8,5);Click(chip,Suggestions);Dock(bar,chip,D.Right,5);}else focusBadge=null;
        Dock(bar,Btn("bell",compact?"":"设置",Hub,"伙伴生活、提醒与快捷键",0,30,12),D.Right);
        return bar;
    }
}
public class Entry {
    [STAThread] public static int Main(){
#if CHECK
        return OwlStudio.Main.Check();
#else
        bool primary;
        using(var gate=new Mutex(true,@"Local\OwlendarStudio_6E8719",out primary)){
            if(!primary){MessageBox.Show("高清日历已经打开，请从任务栏切换到原窗口。","Owlendar Studio");return 0;}
            try{
                string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"OwlendarStudio");
                var app=new Application{ShutdownMode=ShutdownMode.OnMainWindowClose};
                return app.Run(new Main(folder));
            }catch(DirectoryNotFoundException){MessageBox.Show("找不到选定的日程库。请重新连接磁盘或恢复原文件夹后再打开。未创建空库。","猫头鹰计划表");return 1;}catch(InvalidDataException){
                MessageBox.Show("有一项本地数据没有读成功。请先保留原文件和备份，不要清空数据。","Owlendar 4.9.0");return 1;
            }catch(Exception e){
                MessageBox.Show("Owlendar 4.9.0 遇到了程序错误（"+e.GetType().Name+"）。不需要清空或重导日程；如果再次出现，请记下打开的页面和此错误类型。","Owlendar 4.9.0");return 1;
            }
        }
#endif
    }
}
}
