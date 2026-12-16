using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace OwlStudio {
partial class Main {
    LifePrefs life=new LifePrefs();
    bool lifeBackupReady=true,lifeSaveWarned,lifePrefsUnreadable,lifeFullScreen;
    DateTime lifeNextPulse=DateTime.MinValue,lifeNextCaption=DateTime.MinValue;
    int lifeProfileIndex=-1;
    string lifeDoneCaption="";DateTime lifeDoneCaptionUntil=DateTime.MinValue,lifeLastDoneCaption=DateTime.MinValue;
    string LifeFile {get{return Path.Combine(store.Root,"companion-life.json");}}
    string NicknameFor(int pet){return life.Name(pet);}
    void LifeLoad(){
        if(!testing){lifeBackupReady=LifeUpgrade46.Backup(store.Root);if(!lifeBackupReady)loadProblems+="4.9 配置备份 ";}
        try{
            if(File.Exists(LifeFile))life=Store.Read<LifePrefs>(LifeFile)??new LifePrefs();
            else if(File.Exists(store.ConfigFile)){life.Preset=3;life.Pair=life.Trio=life.Exploration=life.Words=false;life.Pointer=opt.Artwork;}
            else life.Preset=1;
            life.Validate(TrickCount);
        }catch{
            life=new LifePrefs();lifePrefsUnreadable=true;
            loadProblems+="伙伴档案 ";
        }
        if(life.Presentation||life.Dnd)lifeFullScreen=false;
    }
    void LifeSave(){
        life.Validate(TrickCount);
        if(!lifeBackupReady||lifePrefsUnreadable)return;
        try{Store.Save(LifeFile,life);}
        catch{if(!testing&&!lifeSaveWarned){lifeSaveWarned=true;Warn("伙伴设置未保存，原文件没有重置。");}}
    }
    void LifePresetCustom(){if(life.Preset!=3){life.Preset=3;LifeSave();}}
    void LifeMilestone(string key){if(!testing)Memory46Event(key);}
    bool LifeVisualAllowed(bool manual=false){
        if(!opt.Artwork||life.Dnd||life.Presentation||lifeFullScreen||WindowState==WindowState.Minimized)return false;
        if(manual)return true;
        return IsActive&&pane==null&&!Focusing&&!OnTrip&&!LifeVisiting&&!ManualPetBusy462&&lifeExploreCanvas==null&&rest==null&&alerts.Count==0;
    }
    void LifeFocusPause(){
        CancelPetInteraction462();
        StopGesture();Recall();LifeEndVisit();LifeEndCompanionVisuals();WeatherLifeStop();lifeDoneCaption="";
        if(bird!=null){bird.LifeTime46(0);bird.InvalidateVisual();}
    }
    void LifePauseToggle(){
        life.Dnd=!life.Dnd;LifeSave();
        if(life.Dnd)LifeFocusPause();SkyUpdate47();
        if(panelState==LifeCenter||panelState==LifeQuietPanel)panelState();
        else LifeShowCaption(life.Dnd?"伙伴已暂停 · 计划提醒照常":"伙伴回来了",3.5);
    }
    void LifeSetPreset(int preset){
        if(preset<3){
            bool quiet=preset==0,loud=preset==2;
            opt.TrickRate=quiet?0:loud?3:2;opt.Calm=!loud;
            life.Pair=!quiet;life.Trio=loud;life.Exploration=loud;life.Words=!quiet;
            life.Reduced=quiet;life.LowPower=quiet;
            life.VisitMinutes=loud?28:65;life.VisitSeconds=loud?15:12;
            life.Dnd=false;life.Presentation=false;
            opt.Tips=!quiet;
            if(!opt.Tips&&rest!=null)rest.Close();
            if(quiet)LifeFocusPause();
            Memory46Preset(preset);PlanGesture();
        }
        life.Preset=preset;LifeSave();Change();
    }
    void LifeSwitch(int pet){
        if(pet<0||pet>2)return;
        LifeEndVisit();LifeEndCompanionVisuals();
        opt.PetType=pet;editingId="";lifeProfileIndex=pet;
        LifeRememberSelection();
        Change();LifeRefreshNoticeLabels();
    }
    void LifeRememberSelection(){
        if(life.Rotation!=0){life.LastRotation=LifePrefs.RotationKey(DateTime.Today,life.Rotation);LifeSave();}
    }
    bool LifeRotate(DateTime d){
        string key=LifePrefs.RotationKey(d,life.Rotation);
        if(key==""||string.CompareOrdinal(key,life.LastRotation)<=0||Focusing||LifeVisiting||pane!=null)return false;
        // A newly enabled cadence takes effect at its next boundary, not on this same day.
        bool changed=life.LastRotation!="";
        life.LastRotation=key;
        if(changed)opt.PetType=LifePrefs.NextPet(opt.PetType,mix.Next(2));
        LifeSave();return changed;
    }
    int[] LifeActionPool(int pet){return life.ActionPool(pet,TrickCount);}
    double LifeTempoFactor(int pet){return life.ActivityFactor(pet);}
    bool LifeActionLiked(int pet,int id){
        var q=life.Profiles[pet];
        if(q.Likes.Contains(id))return true;
        if(q.Likes.Length!=0)return false;
        if(q.Temperament==1)return id==7||id==22||id==25;
        if(q.Temperament==2)return id==26||id==28||id==32;
        if(q.Temperament==3)return id==8||id==11||id==21;
        return id>=14&&id<=19;
    }
    void LifePulse(DateTime now){
        if(testing)return;
        DateTime utc=DateTime.UtcNow;
        if(utc<lifeNextPulse)return;
        lifeNextPulse=utc.AddMilliseconds(life.LowPower?4000:2200);
        bool full=life.PauseFullScreen&&LifeForegroundFillsScreen();
        if(full&&!lifeFullScreen)LifeFocusPause();
        lifeFullScreen=full;
        Memory46Tick(now);
        ResearchLifePulse(now);
        WeatherLifePulse(now,LifeIdleSeconds());
        if(LifeVisiting&&(!LifeVisualAllowed(true)||Focusing||!IsActive))LifeEndVisit();
        if(!LifeVisualAllowed())return;
        if(lifeDoneCaption!=""){
            if(now<=lifeDoneCaptionUntil&&(now-lifeLastDoneCaption).TotalSeconds>=45){LifeShowCaption(lifeDoneCaption,5);lifeLastDoneCaption=now;}
            lifeDoneCaption="";
        }
        LifeVisitPulse(now);
        LifeExplorePulse(now);
        if(life.Words&&now>=lifeNextCaption&&!WeatherLifeQuiet){
            lifeNextCaption=now.AddMinutes(life.Preset==2?20:45);
            string note=Memory46Line("idle");
            if(!string.IsNullOrWhiteSpace(note)&&player==null&&!LifeVisiting)LifeShowCaption(note,5.5);
        }
    }
    [StructLayout(LayoutKind.Sequential)] struct LifeLastInput {public uint Size,Tick;}
    [StructLayout(LayoutKind.Sequential)] struct LifeRect {public int L,T,R,B;}
    [DllImport("user32.dll",EntryPoint="GetLastInputInfo")] static extern bool GetLifeLastInput(ref LifeLastInput value);
    [DllImport("user32.dll",EntryPoint="GetForegroundWindow")] static extern IntPtr GetLifeForeground();
    [DllImport("user32.dll",EntryPoint="GetWindowRect")] static extern bool GetLifeRect(IntPtr window,out LifeRect area);
    double LifeIdleSeconds(){
        if(testing)return 0;
        try{
            var v=new LifeLastInput{Size=(uint)Marshal.SizeOf(typeof(LifeLastInput))};
            return GetLifeLastInput(ref v)?unchecked((uint)Environment.TickCount-v.Tick)/1000.0:0;
        }catch{return 0;}
    }
    bool LifeForegroundFillsScreen(){
        if(testing||IsActive)return false;
        try{
            var other=GetLifeForeground();LifeRect rect;
            if(other==IntPtr.Zero||other==handle||!GetLifeRect(other,out rect))return false;
            var screen=System.Windows.Forms.Screen.FromHandle(other).Bounds;
            return rect.L<=screen.Left+2&&rect.T<=screen.Top+2&&rect.R>=screen.Right-2&&rect.B>=screen.Bottom-2;
        }catch{return false;}
    }
    void LifeCenter(){CompanionHome47();}
    void LifeLink(Panel g,string name,string detail,Action next){
        Stack(g,Card47(new Way47(name,detail,"list",next)),6);
    }
    void LifeProfilePanel(){
        var g=Open("伙伴档案",LifeProfilePanel);
        var pinned=new StackPanel{Margin=M(16,6,16,2)};
        if(lifeProfileIndex<0||lifeProfileIndex>2)lifeProfileIndex=opt.PetType;
        Stack(pinned,Choice(Enumerable.Range(0,3).Select(NicknameFor).ToArray(),lifeProfileIndex,k=>{lifeProfileIndex=k;LifeProfilePanel();}),7);
        int pet=lifeProfileIndex;var q=life.Profiles[pet];string original=LifePrefs.DefaultNames[pet];
        var show=new DockPanel();Dock(show,MakeBirdFor(pet,62),System.Windows.Controls.Dock.Left,8);
        var info=new StackPanel();
        Stack(info,T(original+(opt.PetType==pet?" · 当前伙伴":""),p.Ink,15,true));
        Info(info,new[]{"沉稳博学，会给读书的人留一盏灯。","软萌活泼，瓜子好吃也愿意分你。","好奇认真，认真到会忘记推眼镜。"}[pet],3);
        show.Children.Add(info);Stack(pinned,show,8);
        var holder=(DockPanel)scroller.Parent;
        holder.Children.Remove(scroller);Dock(holder,pinned,System.Windows.Controls.Dock.Top);holder.Children.Add(scroller);
        var nick=Value(g,"昵称（最多 12 字，留空恢复原名）",q.Nickname);nick.MaxLength=12;
        var birth=Value(g,"伙伴生日（MM-dd，可留空）",q.Birth);birth.MaxLength=5;
        var met=Value(g,"相遇纪念日（yyyy-MM-dd，可留空）",q.Met);met.MaxLength=10;
        var user=Value(g,"我的生日（MM-dd，可留空；仅保存在本机）",life.UserBirth);user.MaxLength=5;
        int temperament=q.Temperament,activity=q.Activity;
        Label(g,"性格倾向",9);
        var tone=new Border();Action<int> toneChange=null;
        toneChange=k=>{temperament=k;tone.Child=Choice(new[]{"原本性格","温柔","好奇","俏皮"},k,toneChange,2);};toneChange(temperament);Stack(g,tone,4);
        Label(g,"活跃程度",9);
        var pace=new Border();Action<int> paceChange=null;
        paceChange=k=>{activity=k;pace.Child=Choice(new[]{"极少","慢一点","适量","精神足"},k,paceChange,2);};paceChange(activity);Stack(g,pace,4);
        Stack(g,Btn("check","保存伙伴档案",()=>{
            string birthday,own;DateTime firstMet=DateTime.MinValue;var date=met.Text.Trim();
            if(!life.ValidName(pet,nick.Text)){Warn("请选择 12 字以内、不和其他伙伴重名的昵称。");return;}
            if(!LifePrefs.TryBirthday(birth.Text,out birthday)||!LifePrefs.TryBirthday(user.Text,out own)||date!=""&&!LifePrefs.TryDay(date,out firstMet)){
                Warn("生日填 03-05 这样的月日；纪念日填 2026-12-14 格式。也可以留空。");return;
            }
            if(firstMet.Date>DateTime.Today){Warn("相遇纪念日不能在未来。");return;}
            q.Nickname=nick.Text.Trim();q.Birth=birthday;q.Met=date;life.UserBirth=own;q.Temperament=temperament;q.Activity=activity;
            LifeSave();LifeMilestone("profile");PlanGesture();Change();LifeRefreshNoticeLabels();
        },"其他地方会即时使用新名字",2,37),12);
        if(opt.PetType!=pet)Stack(g,Btn("","请 "+NicknameFor(pet)+" 出来",()=>LifeSwitch(pet),"",4,34),8);
        Label(g,"主伙伴轮换",12);
        Stack(g,Choice(new[]{"仅手动","每天","每周"},life.Rotation,k=>{life.Rotation=k;life.LastRotation=LifePrefs.RotationKey(DateTime.Today,k);LifeSave();LifeProfilePanel();}),6);
        Info(g,"切换只改变当前陪伴者；三个伙伴各自的服装、配色、动作偏好和收藏不混用。",6);
    }
    void LifeQuietPanel(){
        var g=Open("勿扰与性能",LifeQuietPanel);
        Switch(g,"暂停伙伴活动 · Ctrl+Shift+P",life.Dnd,_=>LifePauseToggle());
        Switch(g,"演示 / 屏幕共享保护（手动）",life.Presentation,v=>{life.Presentation=v;LifePresetCustom();LifeSave();if(v)LifeFocusPause();SkyUpdate47();LifeQuietPanel();});
        Switch(g,"其他应用全屏时暂停伙伴",life.PauseFullScreen,v=>{life.PauseFullScreen=v;LifePresetCustom();LifeSave();LifeQuietPanel();});
        Switch(g,"减少动态效果",life.Reduced,v=>{life.Reduced=v;LifePresetCustom();LifeSave();if(v)LifeEndVisit();LifeQuietPanel();});
        Switch(g,"低功耗 · 降低后台刷新",life.LowPower,v=>{life.LowPower=v;LifePresetCustom();LifeSave();LifeQuietPanel();});
        Info(g,"这些开关只管伙伴表演，不关闭计划提醒或你的推送渠道。最小化后暂停动画；全屏检测只判断前台窗口尺寸，不读取标题或内容。共享屏幕请先打开手动演示保护。",12);
    }
    void LifeRestPanel(){
        var g=Open("休息与情绪陪伴",LifeRestPanel);
        LifeLink(g,"休息提醒","频率、1–6 秒停留与卡片样式",RestSettings);
        LifeLink(g,"情绪文案","选择风格、添加、收藏及屏蔽",Memory46Settings);
        Switch(g,"偶尔在顶部留一句话",life.Words,v=>{life.Words=v;LifePresetCustom();LifeSave();LifeRestPanel();});
        Info(g,"不根据你的日程推断情绪；不会因为没完成计划责备你。",9);
    }
}
}
