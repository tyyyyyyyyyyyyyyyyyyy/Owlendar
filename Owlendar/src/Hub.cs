using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;
namespace OwlStudio {
partial class Main {
    [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr hwnd,int id,uint modifiers,uint key);
    [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr hwnd,int id);
    IntPtr handle;
    string conflict="";
    const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
    const string RunName="OwlendarFusion";
    bool startup,registered,disabled;
    string launchProblem="";
    static string LaunchPath(){return "\""+System.Reflection.Assembly.GetExecutingAssembly().Location+"\"";}
    static bool PointsHere(string cmd,string target){
        return !string.IsNullOrWhiteSpace(cmd)&&string.Equals(cmd.Trim().Trim('"'),target.Trim('"'),StringComparison.OrdinalIgnoreCase);
    }
    void CheckRun(){
        if(testing)return;
        launchProblem="";disabled=false;registered=false;startup=false;
        try{
            using(var key=Registry.CurrentUser.OpenSubKey(RunKey,false)){
                var cmd=key==null?null:key.GetValue(RunName) as string;
                registered=!string.IsNullOrEmpty(cmd);startup=PointsHere(cmd,LaunchPath());
            }
            using(var state=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run",false)){
                var data=state==null?null:state.GetValue(RunName) as byte[];
                disabled=data!=null&&data.Length>0&&(data[0]==3||data[0]==7);
            }
        }catch{launchProblem="无法读取启动项，请检查 Windows 权限。";}
    }
    void SetRun(bool enable){
        if(testing||!Ask(enable?"将当前版本登记为登录启动程序？\n"+LaunchPath():"移除本程序的登录启动项？"))return;
        try{
            if(enable&&LaunchPath().Length>260){Warn("程序路径太长，请移到较短的固定路径后重新启用。");return;}
            using(var key=Registry.CurrentUser.CreateSubKey(RunKey)){
                if(enable)key.SetValue(RunName,LaunchPath(),RegistryValueKind.String);
                else key.DeleteValue(RunName,false);
                key.Flush();
            }
            CheckRun();
            if(enable?!startup:registered)Warn("写入后的校验未通过，请检查 Windows 启动设置。");
            DesktopOptions();
        }catch{Warn("没有写入启动项，请检查 Windows 权限。");}
    }
    string loadProblems="";
    bool boardLocked49,chatLocked49,mailLocked49;
    void Recovery49(){
        if(!testing)Warn("部分本机文件无法读取，相关保存已暂停。请先备份原文件和同名 .bak 文件，再检查文件内容并重启。\n\n日程与总结\n"+store.Library+"\n\n配置与聊天\n"+store.Root);
    }
    void LoadExtras(){
        tasks=EmptyBoard();
        try{if(File.Exists(BoardFile))tasks=ReadBoard(BoardFile);}catch{boardLocked49=true;loadProblems+="四象限草稿 ";}
        try{
            if(File.Exists(HistoryFile)){
                var entries=Store.Read<List<Talk>>(HistoryFile);
                if(entries==null||entries.Any(x=>x==null||x.text==null))throw new InvalidDataException();
                history=entries;
            }
        }catch{chatLocked49=true;loadProblems+="聊天 ";}
        try{
            if(File.Exists(MailFile))mail=Store.Read<Delivery>(MailFile);
            if(mail==null)throw new InvalidDataException();
            if(!mail.Valid()){
                mail.Enabled=mail.Push=false;
                loadProblems+="推送凭据（请在计划提醒中重新填写） ";
            }
        }catch{mail=new Delivery();mailLocked49=true;loadProblems+="提醒配置 ";}
        if(testing)return;
        CheckRun();
    }

    void StartExtras(){
        handle=new WindowInteropHelper(this).Handle;
        HwndSource.FromHwnd(handle).AddHook(Hook);
        Bind();
        lifeNextCaption=DateTime.Now.AddMinutes(12);Memory46Start(DateTime.Now);
        petTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(220)};
        petTimer.Tick+=delegate{PetTick();};petTimer.Start();
        if(loadProblems!="")Warn(loadProblems+"读取失败。请先检查本机数据文件与备份。");
    }
    void EndExtras(){
        if(handle!=IntPtr.Zero){UnregisterHotKey(handle,501);UnregisterHotKey(handle,502);}
        if(petTimer!=null)petTimer.Stop();clock.Stop();if(rest!=null)rest.Close();
        CancelPetInteraction462();StopGesture();Recall();LifeEndVisit();LifeEndCompanionVisuals();WeatherLifeStop();foreach(var w in alerts.ToList())w.Close();
    }
    void Wake(bool open){
        if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;
        Show();Activate();Topmost=true;Topmost=opt.Pin;Focus();
        if(open&&pane==null)Chat();
    }
    IntPtr Hook(IntPtr h,int msg,IntPtr wp,IntPtr lp,ref bool used){
        if(msg==0x312&&(wp.ToInt32()==501||wp.ToInt32()==502)){
            bool chat=wp.ToInt32()==502;used=true;
            Dispatcher.BeginInvoke(new Action(()=>Wake(chat)));
        }
        return IntPtr.Zero;
    }
    static bool Shortcut(string s,out uint mod,out uint key){
        mod=key=0;if(string.IsNullOrWhiteSpace(s))return true;
        string[] words=s.ToUpperInvariant().Split('+');
        for(int i=0;i<words.Length-1;i++){
            switch(words[i].Trim()){
                case "ALT":mod|=1;break;case "CTRL":mod|=2;break;case "SHIFT":mod|=4;break;
                case "WIN":mod|=8;break;default:return false;
            }
        }
        Key k;var last=words.Last().Trim();
        if(last.Length==1&&char.IsDigit(last[0]))last="D"+last;
        if(!Enum.TryParse<Key>(last,true,out k)||!Enum.IsDefined(typeof(Key),k)||mod==0||k==Key.None)return false;
        key=(uint)KeyInterop.VirtualKeyFromKey(k);return key!=0;
    }
    void Bind(){
        conflict="";
        if(testing||handle==IntPtr.Zero)return;
        for(int j=0;j<2;j++){
            string s=j==0?opt.CalendarKey:opt.ChatKey;uint mod,key;
            UnregisterHotKey(handle,501+j);
            if(!Shortcut(s,out mod,out key)||(key!=0&&!RegisterHotKey(handle,501+j,mod|0x4000,key)))conflict+=s+" 未生效，可能被占用。 ";
        }
    }
    void DesktopOptions(){
        var g=Open("快捷键与窗口",DesktopOptions);
        Label(g,"日期与时间滚轮");
        Stack(g,Choice(new[]{"悬停再滚","只滚页面","立即调整","按住再滚"},opt.RollerMode,i=>{opt.RollerMode=i;Change();}),6);
        if(opt.RollerMode==0)Stack(g,Choice(new[]{"停留 0.5 秒","停留 1 秒"},opt.HoverDelay==1000?1:0,i=>{opt.HoverDelay=i==0?500:1000;Change();}),4);
        Info(g,WheelHelp+(opt.RollerMode==1?"":"也可以按住 Ctrl 滚动，调整分钟时加按 Shift 每次调 5 分钟。")+"所有模式下都可点箭头，或点数字输入。",6);
        var calendar=Value(g,"唤醒日历",opt.CalendarKey);
        var chat=Value(g,"唤醒"+PetName,opt.ChatKey);
        Info(g,"输入组合键，如 Ctrl+Alt+C。留空停用。若原版同时运行，请使用不同组合键。");
        if(conflict!="")Info(g,conflict);
        Stack(g,Btn("check","检查并保存快捷键",()=>{
            uint mod,key;
            if(!Shortcut(calendar.Text,out mod,out key)||!Shortcut(chat.Text,out mod,out key)){Warn("请输入带 Ctrl、Alt、Shift 或 Win 的有效组合键。");return;}
            opt.CalendarKey=calendar.Text.Trim();opt.ChatKey=chat.Text.Trim();Bind();Change();
            Warn(conflict==""?"快捷键已更新。":conflict);
        },"",2),11);
        Switch(g,"锁定窗口大小和位置",opt.Locked,v=>{opt.Locked=v;Change();});
        Switch(g,"记住窗口大小和位置",opt.Remember,v=>{opt.Remember=v;Change();});
        CheckRun();
        Label(g,"开机自启动");
        Info(g,launchProblem!=""?launchProblem:!registered?"未设置。把 EXE 存到固定位置后再启用。":!startup?"启动项指向其他版本或旧位置，请修复。":disabled?"路径已登记，但 Windows 禁用了启动。请在系统启动应用中手动打开。":"当前 EXE 路径校验通过，登录时启动。",4);
        Switch(g,"登录时启动猫头鹰计划表",registered,SetRun);
        Stack(g,Btn("reset","修复为当前 EXE 路径",()=>SetRun(true),"",4),8);
        Stack(g,Btn("","打开 Windows 启动应用",()=>{
            try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("ms-settings:startupapps"){UseShellExecute=true});}catch{Warn("请在任务管理器的启动应用中检查 OwlendarFusion。");}
        },"",1),7);
        var w=Value(g,"窗口宽度（最小 740）",((int)W).ToString());
        var h=Value(g,"窗口高度（最小 464）",((int)H).ToString());
        Stack(g,Btn("","应用窗口尺寸",()=>{
            int x,y;if(!int.TryParse(w.Text,out x)||!int.TryParse(h.Text,out y)||x<740||y<464||opt.Locked){Warn("请先解锁并输入合适的尺寸。");return;}
            WindowState=WindowState.Normal;Width=Math.Min(x,SystemParameters.WorkArea.Width);Height=Math.Min(y,SystemParameters.WorkArea.Height);Change();
        },"",1),12);
    }
    void Hub(){Overview47();}
}
}
