using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Globalization;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    public static string Spin(string value,bool isTime,int part,int direction){
        DateTime dt;
        if(isTime){
            if(!DateTime.TryParseExact(value,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out dt))dt=DateTime.Today.AddHours(9);
            return (part==0?dt.AddHours(direction):dt.AddMinutes(direction)).ToString("HH:mm");
        }
        if(!Book.Parse(value,out dt))dt=DateTime.Today;
        try{
            var next=part==0?dt.AddYears(direction):part==1?dt.AddMonths(direction):dt.AddDays(direction);
            if(next.Year>=1901&&next.Year<=2199)dt=next;
        }catch(ArgumentOutOfRangeException){}
        return Book.Key(dt);
    }
    string WheelHelp {get{return opt.RollerMode==1?"滚轮只滚页面。":opt.RollerMode==2?"悬停数字滚动调整。":opt.RollerMode==3?"按住数字滚动调整，松手滚动页面。":"悬停 "+(opt.HoverDelay==1000?"1":"0.5")+" 秒，数字亮起后滚动调整。";}}
    sealed class WheelGate {
        int remainder,last,since;
        bool inside;
        public void Enter(int stamp){inside=true;since=stamp;Reset();}
        public bool Armed(int now,int wait){return inside&&unchecked((uint)(now-since))>=wait;}
        public void Leave(){inside=false;Reset();}
        public void Reset(){remainder=0;last=0;}
        public bool Read(int mode,bool pressed,bool ctrl,bool coarse,int delta,int stamp,out int step,int wait=500){
            step=0;
            if(mode==1||(!pressed&&!ctrl&&(mode==3||mode==0&&!Armed(stamp,wait)))){
                if(inside)since=stamp;
                Reset();return false;
            }
            if(unchecked((uint)(stamp-last))>450||Math.Sign(remainder)!=Math.Sign(delta))remainder=0;
            last=stamp;
            remainder+=Math.Max(-120,Math.Min(120,delta));
            if(Math.Abs(remainder)>=120){step=Math.Sign(remainder)*(coarse?5:1);remainder%=120;}
            return true;
        }
    }
    Border Rollers(TextBox source,bool time=false){
        var outer=new Border();
        var grid=Matrix(time?2:3);
        if(!time)grid.ColumnDefinitions[0].Width=new GridLength(1.38,GridUnitType.Star);
        var names=time?new[]{"时","分"}:new[]{"年","月","日"};
        var parts=new TextBlock[names.Length];
        Action refresh=()=>{
            var s=source.Text.Split(time?':':'-');
            for(int k=0;k<parts.Length;k++)parts[k].Text=s.Length==parts.Length?s[k]:"—";
        };
        var raw=Field(source);
        var normal=Box(grid,p.Base,8,2);normal.BorderThickness=new Thickness(1);normal.BorderBrush=Brush(p.Line);
        outer.Child=normal;
        Action finish=()=>{
            DateTime dt;
            bool ok=time?DateTime.TryParseExact(source.Text,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out dt):Book.Parse(source.Text,out dt);
            if(ok&&outer.Child!=normal)outer.Child=normal;
        };
        source.LostKeyboardFocus+=delegate{finish();};
        source.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;finish();}};
        for(int j=0;j<parts.Length;j++){
            int i=j;
            var text=T("",p.Ink,14,true);parts[j]=text;
            var line=RowPanel();line.HorizontalAlignment=HorizontalAlignment.Center;
            Add(line,text);Add(line,T(names[i],p.Sub,11),2);
            var arrows=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=M(3)};
            Action<int> rotate=steps=>{
                source.Text=Spin(source.Text,time,i,steps);
                refresh();
            };
            var up=Icon("down",p.Sub,12);up.RenderTransformOrigin=new Point(.5,.5);up.RenderTransform=new System.Windows.Media.RotateTransform(180);
            var bigger=Box(up,null,3);bigger.Width=16;bigger.Height=16;
            var smaller=Box(Icon("down",p.Sub,12),null,3);smaller.Width=16;smaller.Height=16;
            Hover(bigger,p.Tint(p.Accent,.25));Hover(smaller,p.Tint(p.Accent,.25));
            Click(bigger,()=>rotate(1));Click(smaller,()=>rotate(-1));
            arrows.Children.Add(bigger);arrows.Children.Add(smaller);line.Children.Add(arrows);
            var cell=Box(line,null,5);cell.Focusable=true;cell.Margin=M(1,0,1);
            Hover(cell,p.Tint(p.Accent,.13));
            Tip(cell,WheelHelp+"点数字可输入"+(time?"时间":"日期")+"，箭头微调。"+(opt.RollerMode==1?"":"也可按 Ctrl 滚动。"+(time&&i==1?"加按 Shift 每次调 5 分钟。":"")));
            var gate=new WheelGate();bool turned=false;
            var glow=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(opt.HoverDelay)};
            Action off=()=>{glow.Stop();gate.Leave();text.Foreground=Brush(p.Ink);cell.Background=Brush("#00FFFFFF");};
            Action arm=()=>{
                glow.Stop();gate.Enter(Environment.TickCount);
                if(opt.RollerMode!=0)return;
                text.Foreground=Brush(p.Ink);
                cell.Background=Brush(p.Tint(p.Accent,.08));glow.Interval=TimeSpan.FromMilliseconds(opt.HoverDelay);glow.Start();
            };
            glow.Tick+=delegate{
                if(!cell.IsMouseOver||!cell.IsVisible||!IsActive){off();return;}
                if(!gate.Armed(Environment.TickCount,opt.HoverDelay)){glow.Interval=TimeSpan.FromMilliseconds(16);return;}
                glow.Stop();cell.Background=Brush(p.Tint(p.Accent,.24));text.Foreground=Brush(p.Accent);
            };
            ToolTipService.SetInitialShowDelay(cell,1750);
            cell.MouseEnter+=delegate{arm();};
            cell.Unloaded+=delegate{off();};
            cell.IsVisibleChanged+=delegate{if(!cell.IsVisible)off();};
            var host=scroller;
            if(host!=null)host.ScrollChanged+=(s,e)=>{
                if(e.VerticalChange!=0&&cell.IsMouseOver&&!cell.IsMouseCaptured&&opt.RollerMode==0)arm();
            };
            cell.Cursor=Cursors.Hand;
            cell.MouseLeftButtonDown+=(s,e)=>{
                if(e.Handled)return;
                e.Handled=true;gate.Reset();turned=false;
                if(cell.CaptureMouse())cell.Background=Brush(p.Tint(p.Accent,.26));
            };
            cell.LostMouseCapture+=delegate{if(cell.IsMouseOver)arm();else off();};
            cell.MouseLeave+=delegate{off();};
            cell.PreviewMouseWheel+=(s,e)=>{
                var keys=Keyboard.Modifiers;int step;
                bool pressed=cell.IsMouseCaptured&&Mouse.LeftButton==MouseButtonState.Pressed;
                if(pressed)turned=true;
                if(!gate.Read(opt.RollerMode,pressed,(keys&ModifierKeys.Control)!=0,time&&i==1&&(keys&ModifierKeys.Shift)!=0,e.Delta,Environment.TickCount,out step,opt.HoverDelay)){
                    if(opt.RollerMode==0&&cell.IsMouseOver)arm();
                    return;
                }
                e.Handled=true;if(step!=0)rotate(step);
            };
            cell.KeyDown+=(s,e)=>{if(e.Key==Key.Up||e.Key==Key.Down){e.Handled=true;rotate(e.Key==Key.Up?1:-1);}};
            cell.MouseLeftButtonUp+=(s,e)=>{
                if(e.Handled||!cell.IsMouseCaptured)return;
                e.Handled=true;var pos=e.GetPosition(cell);cell.ReleaseMouseCapture();
                if(turned||pos.X<0||pos.Y<0||pos.X>cell.ActualWidth||pos.Y>cell.ActualHeight)return;
                outer.Child=raw;source.Focus();source.SelectAll();
            };
            Put(grid,cell,i);
        }
        source.TextChanged+=delegate{refresh();};refresh();
        return outer;
    }
    DockPanel DateRoll(TextBox box,bool shortcut=false){
        var line=new DockPanel();
        Border picker=null;
        picker=Btn("calendar","",()=>DatePick(box,picker),"选择日期",1,34);
        Dock(line,picker,D.Right,6);
        if(shortcut)Dock(line,Btn("","今天",()=>box.Text=Book.Key(today),"回到今天",1,34,12),D.Right,6);
        line.Children.Add(Rollers(box));
        return line;
    }
}
}
