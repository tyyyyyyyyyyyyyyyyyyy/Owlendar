using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Bird:FrameworkElement{
    public Paint Palette;
    public int[] Dress=new int[6];
    public bool Blink,Angry;
    public double Look;
    protected override void OnRender(DrawingContext d){
        double z=visiting47?ActualHeight/114:Animated?ActualHeight/132:Math.Min(ActualWidth,ActualHeight)/104;
        if(z<=0)return;
        d.PushTransform(new ScaleTransform(z,z));
        d.PushTransform(new TranslateTransform(ActualWidth*.5/z-46,visiting47?22:Animated?120-(Coat>=0?87:85):16));
        bool inset=!Animated&&(Trick!=0||Dress[5]!=0||Dress[1]==15||HasAura46);
        if(inset){
            double pad=Dress[5]!=0||Dress[1]==15||HasAura46?.93:1;
            if(Trick!=0)pad-=power*(Spread>0?.14:.05);
            d.PushTransform(new ScaleTransform(pad,pad,46,85));
        }
        Aura46Before(d);
        if(ActivePose||Breathing46)BeginPose(d);
        if(!HasAura46)DrawLayer(d,5);
        if(RodentMouse)MouseArt(d);else if(Coat>=0)Hamster(d);else SkyScene.Owl(d,Palette,Blink||LifeBlink46,Look,Angry,ActivePose?Motion:-1,Beat,Dip,Spread,this);
        DrawLayer(d,0);
        if(ActivePose)FacePose(d);
        for(int layer=1;layer<=3;layer++)DrawLayer(d,layer);
        if(ActivePose)d.Pop();
        if(Dress[4]!=0){
            d.PushTransform(new TranslateTransform(0,Dip*4));DrawLayer(d,4);d.Pop();
        }
        if(Trick>=14)ActionProps(d);
        if(Coat>=0)SoftPaws47(d);
        if(Trick>0&&Trick<14)ActionProps(d);
        if(ActivePose||Breathing46){d.Pop();d.Pop();d.Pop();EndPose(d);}
        Aura46After(d);DrawWeather46(d);DrawResearch46(d);DrawTapStory462(d);
        if(inset)d.Pop();
        d.Pop();d.Pop();
    }
    void Piece(DrawingContext d,int item){
        string gold="#F2C06D",ink="#414464",rose="#F57B92";
        switch(item){
            case 1:
                foreach(double x in new[]{31.5,60.5})d.DrawEllipse(null,new Pen(Paint.B(ink),3),new Point(x,38),14,14);
                SkyScene.Line(d,ink,44,36,48,36,3);break;
            case 2:SkyScene.Shape(d,gold,"M29 14 L24 -6 39 3 46 -13 54 3 68 -6 63 14Z");SkyScene.Oval(d,rose,46,6,4,4);break;
            case 3:SkyScene.Shape(d,rose,"M46 61 L31 54 31 69 46 64 61 69 61 54Z");SkyScene.Oval(d,gold,46,62,4,4);break;
            case 4:
                SkyScene.Shape(d,rose,"M32 13 L45 -10 60 13Z");SkyScene.Oval(d,gold,45,-10,5,5);
                SkyScene.Line(d,"#FFFFFF",38,5,54,5,3);break;
            case 5:d.DrawGeometry(null,new Pen(Paint.B(ink),5),Geometry.Parse("M10 42 C-3 -9 95 -9 82 42"));
                foreach(double x in new[]{10.0,82.0})SkyScene.Oval(d,"#8AA8FD",x,41,7,12);break;
            case 6:d.DrawEllipse(null,new Pen(Paint.B(gold),3),new Point(46,-4),23,6);break;
        }
        if(item>=7&&item<=11)Extras(d,item);
        else if(item>42)SpecialPiece(d,item);
        else if(item>30)SeasonPiece(d,item);
        else if(item>11)NewPiece(d,item);
    }
}
partial class Main {
    string[] skins={"默认","雪鸮","谷仓","企鹅","幽灵","青瓷","莓果","暮金","樱雪","青柠","月海","丁香"};
    string[] hamNames={"虎纹金熊","蜜糖金","奶牛花","奶油白","银狐灰","巧克力","琥珀虎","布丁花","玫瑰金","银虎纹","雪团","蓝灰"};
    string[] parts={"身体","肚皮","眼白","虹膜","瞳孔","喙"};
    bool IsHam {get{return opt.PetType==1;}}
    bool IsMouse {get{return opt.PetType==2;}}
    string[] CustomParts {get{return IsMouse?opt.MouseParts:IsHam?opt.HamParts:opt.Parts;}}
    string PetName {get{return NicknameFor(opt.PetType);}}
    string TripVerb {get{return IsMouse?"跑一圈":IsHam?"走一圈":"飞一圈";}}
    string PartName(int i){return IsMouse?mouseDetails[i]:IsHam&&i==5?"鼻爪":IsHam&&i==2?"眼眶":parts[i];}
    Bird bird;
    int phase;DateTime lastTap=DateTime.MinValue,lastTrip=DateTime.Now;
    DispatcherTimer petTimer;
    string[] CoatPalette(string[] basic,int pet){
        if(pet==2)return mouseColors[opt.MouseSkin].Split(' ');
        if(pet==0&&opt.Skin<basic.Length)return basic[opt.Skin].Split(' ');
        if(pet==1){
            var coats=new[]{"#E9A149","#E7AE55","#71584E","#FFF0CA","#A1A7BE","#835A46","#D27A38","#F1C176","#EDB7A3","#B4B0B7","#F7F3ED","#8FABC9"};
            return new[]{coats[opt.HamSkin],"#FFF4DC","#53312B","#895745","#2C1D25","#F39689"};
        }
        var palette=new[]{"#64B8AE #F4EBC9 #225963","#9C445D #FFEADC #FBB6AB","#384565 #F4C473 #B56432","#F4B6C6 #FFF5F6 #9E4F65","#B3CE83 #FFF5D6 #457F54","#4D7A99 #E6F5FE #58999C","#B09AE7 #FFE5EF #613F83"};
        var x=palette[opt.Skin-5].Split(' ');
        return new[]{x[0],x[1],"#F9F9FF",x[2],"#222039","#EAA15C"};
    }
    Paint Feathers(int pet=-1){
        if(pet<0)pet=opt.PetType;
        var paint=new Paint(opt);
        var sets=new[]{paint.Face+" "+paint.Light+" #303151 "+paint.Hill+" #242746 #F0AD64",
            "#CFDFF3 #F9FCFF #FFFFFF #70BBEF #333354 #ECA054",
            "#C9936B #FFF2CB #FFFCED #D5864B #442D29 #F0AA58",
            "#38425C #F9FAFF #FFFFFF #AAC8EC #0C142A #FEB546",
            "#B6A0E5 #EADDFE #F4F0FF #8962D3 #39225D #E09EDA"};
        var s=CoatPalette(sets,pet);
        var selected=pet==2?opt.MouseParts:pet==1?opt.HamParts:opt.Parts;
        for(int j=0;j<6;j++)if(Book.ColorOK(selected[j]))s[j]=selected[j];
        paint.Face=s[0];paint.Light=s[1];paint.OwlEye=s[2];paint.Hill=s[3];paint.OwlPupil=s[4];paint.OwlBeak=s[5];
        if(opt.Skin>0)paint.Dark=Paint.Mix(s[0],"#171C37",.41);
        if(pet==2)paint.Dark=Paint.Mix(s[0],"#201B34",.55);
        if(pet==1)paint.Dark=Paint.Mix(s[0],"#3A201A",.65);
        return paint;
    }
    Bird MakeBird(double size){return MakeBirdFor(opt.PetType,size);}
    Bird MakeBirdFor(int pet,double size){
        var day=DayFor(pet);int style=CostumeFor(day,today);
        return new Bird{Width=size,Height=size,Palette=Feathers(pet),Coat=pet==2?12+opt.MouseSkin:pet==1?opt.HamSkin:-1,
            Dress=style>=0?HolidayLooks[style]:LayersFor(pet),Tints=style>=0?new string[6]:OutfitDay.Copy(day.Tints),
            Stripe=pet==2?opt.MousePatch:opt.HamStripe,Aura46=LifeAurasFor(pet,style>=0)};
    }
    void HeaderOwl(Grid g,double h){
        double side=Math.Min(opt.OwlSize*1.15,h*.94);
        bird=ResearchDisplay46(side);ResearchHeader46(bird);
        var hit=Box(bird,null);hit.Width=side;hit.Height=side;hit.HorizontalAlignment=HorizontalAlignment.Left;hit.VerticalAlignment=VerticalAlignment.Top;
        hit.Margin=M(58-side/2,h*.87-side*.97);
        string hint=Focusing&&focusPet46>=0&&focusPet46<3&&focusPet46!=opt.PetType?
            NicknameFor(focusPet46)+"陪你专注 · 聊天与换装仍用"+PetName:PetName+"  ·  单击聊天 · 双击惊喜 · 三连点看表情 · 五连点出门 · 右键换装";
        Tip(hit,hint);
        LifeAttachPet(hit);hit.MouseRightButtonUp+=(s,e)=>{e.Handled=true;CancelPetInteraction462();Wardrobe();};g.Children.Add(hit);
    }
    void PetTick(){
        var local=DateTime.Now;LifePulse(local);
        int rate=WindowState==WindowState.Minimized?1600:life.LowPower?450:190;
        if(petTimer!=null&&petTimer.Interval.TotalMilliseconds!=rate)petTimer.Interval=TimeSpan.FromMilliseconds(rate);
        phase++;GestureTick();
        bool motion=LifeVisualAllowed()&&!life.Reduced&&!WeatherLifeQuiet;
        double seconds=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
        if(bird!=null&&motion&&bird.Trick==0)bird.LifeTime46(seconds);
        if(LifeVisualAllowed(true)&&!life.Reduced)LifeWardrobeTick46(seconds);
        if(bird!=null&&bird.Dress[5]>=50&&bird.Trick==0&&opt.TrickRate!=0&&motion){
            bird.FxPhase=(bird.FxPhase+.15)%(Math.PI*2);bird.InvalidateVisual();
        }
        if(bird!=null&&bird.Trick==0&&WindowState!=WindowState.Minimized){
            bool close=bird.Weather46Sleeping||(opt.Calm&&!IsActive);
            double gaze=0;
            if(life.Pointer&&LifeVisualAllowed(true)&&!life.Reduced&&IsActive&&!Focusing){
                var a=Mouse.GetPosition(root);
                gaze=Math.Max(-1.5,Math.Min(1.5,(a.X-58)*.005));
            }
            if(bird.Blink!=close||Math.Abs(gaze-bird.Look)>.1){
                bird.Blink=close;bird.Look=gaze;bird.InvalidateVisual();
            }
        }
        FocusTick();
        if(!opt.Calm&&motion&&!animating&&!ResearchAnimating46&&lifeExploreCanvas==null&&(local-lastTrip).TotalMinutes>=opt.RoamMinutes)Roam(false,false);
    }
    readonly List<Window> alerts=new List<Window>();
    const double PlanCardWidth=344;
    void Notice(string msg,bool brief,Action open=null){
        if(testing)return;
        TextBlock ignored;
        var win=ReminderWindow(msg,brief,false,()=>today,out ignored,open);
        if(!brief)return;
        var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(14)};
        timer.Tick+=delegate{win.Close();};win.Closed+=delegate{timer.Stop();};timer.Start();
    }
    readonly Dictionary<Window,Tuple<int,bool,TextBlock>> lifeReminderNames=new Dictionary<Window,Tuple<int,bool,TextBlock>>();
    void LifeRefreshNoticeLabels(){
        foreach(var q in lifeReminderNames.Values)q.Item3.Text=NicknameFor(q.Item1)+(q.Item2?" · 计划提醒":"提醒");
    }
    Window ReminderWindow(string msg,bool brief,bool plan,Func<DateTime> day,out TextBlock copy,Action open=null){
        var a=SystemParameters.WorkArea;
        var panel=new StackPanel();
        var win=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false,ShowActivated=false,AllowsTransparency=true,Background=Brush("#00000000"),Topmost=true,SizeToContent=SizeToContent.Height,Width=PlanCardWidth,FontFamily=FontFamily};
        var wrap=Box(panel,p.Panel,16,16);wrap.BorderBrush=Brush(p.Accent);wrap.BorderThickness=new Thickness(1);win.Content=wrap;
        var head=new DockPanel();Dock(head,MakeBird(52),D.Left,10);Dock(head,Btn("close","",win.Close,"关闭",0,28),D.Right);
        var noticeName=T(plan?PetName+" · 计划提醒":PetName+"提醒",p.Accent,17,true);
        lifeReminderNames[win]=Tuple.Create(opt.PetType,plan,noticeName);head.Children.Add(noticeName);panel.Children.Add(head);
        copy=T(msg,p.Ink,15);copy.TextWrapping=TextWrapping.Wrap;copy.LineHeight=24;
        Stack(panel,new ScrollViewer{Content=copy,MaxHeight=180,VerticalScrollBarVisibility=ScrollBarVisibility.Auto},10);
        Stack(panel,Btn("list",open==null?"打开日历":"查看组会提纲",()=>{
            var date=day();win.Close();Wake(false);
            if(open!=null){if(pane==null)open();}else if(plan||pane==null)Agenda(date);
        },"已打开其他面板时先保留正在编辑的内容",4),12);
        win.Left=brief&&!opt.Calm?a.Left+(a.Width-PlanCardWidth)/2:a.Right-PlanCardWidth-18;
        win.Top=brief&&!opt.Calm?a.Top+a.Height*.28:Math.Max(a.Top+6,a.Bottom-350-42*alerts.Count);
        if(brief&&!opt.Calm)win.BeginAnimation(Window.LeftProperty,new DoubleAnimation(a.Right-PlanCardWidth-18,win.Left,TimeSpan.FromMilliseconds(480)){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}});
        alerts.Add(win);win.Closed+=delegate{alerts.Remove(win);lifeReminderNames.Remove(win);PlaceRest();};win.Show();PlaceRest();return win;
    }
    void ColorsPage(StackPanel g,Bird preview){
        bool ham=IsHam;
        if(IsMouse)Info(g,PetName+"  ·  小鼠    选择毛色和花纹，也可以自选颜色。",0);
        Stack(g,Choice(IsMouse?mouseNames:ham?hamNames:skins,IsMouse?opt.MouseSkin:ham?opt.HamSkin:opt.Skin,i=>{if(IsMouse){opt.MouseSkin=i;opt.MouseParts=new string[6];opt.MousePatch="";}else if(ham){opt.HamSkin=i;opt.HamParts=new string[6];}else{opt.Skin=i;opt.Parts=new string[6];}Change();},4),8);
        Gauge(g,"伙伴大小",opt.OwlSize,42,96,2," px",x=>{opt.OwlSize=x;preview.Width=preview.Height=x;});
        Label(g,"细节配色  ·  点选色块更换颜色",8);
        var grid=Matrix(3,2);var q=Feathers();string[] cols={q.Face,q.Light,q.OwlEye,q.Hill,q.OwlPupil,q.OwlBeak};
        for(int j=0;j<6;j++){
            int i=j;
            var line=RowPanel();var chip=Box(null,cols[i],6);chip.Width=22;chip.Height=22;
            Add(line,chip);Add(line,T(PartName(i),p.Ink),8);var b=Box(line,p.Hover,7,8);b.Margin=new Thickness(2);
            Click(b,()=>PickColor(cols[i],c=>{CustomParts[i]=c;Change();}));Put(grid,b,i%3,i/3);
        }
        Stack(g,grid,7);
        if(IsMouse){
            Label(g,PetName+"的花纹",12);
            if(Bird.Patched(opt.MouseSkin))PaletteRow(g,opt.MousePatch,Bird.MouseMark(opt.MouseSkin),c=>{opt.MousePatch=c;Change();});
            else Info(g,"选择花枝鼠、奶牛斑、焦糖花或银斑，即可单独调整花纹颜色。",6);
        }
        if(ham){
            Label(g,"虎纹颜色",14);
            if(Bird.IsTiger(opt.HamSkin)){
                Info(g,"单独改变额头和两颊的条纹，身体与胡须保持原色。",4);
                PaletteRow(g,opt.HamStripe,q.Dark,c=>{opt.HamStripe=c;Change();});
            }else Info(g,"选择虎纹金熊、琥珀虎或银虎纹后可调色。",5);
        }
    }
    void TravelPage(StackPanel g){
        bool ham=IsHam;
        Label(g,"出门玩",0);
        Switch(g,"安分模式  ·  只在你邀请时出发",opt.Calm,v=>{opt.Calm=v;lastTrip=DateTime.Now;Change();},8);
        if(!opt.Calm){
            Gauge(g,"自动出门间隔",opt.RoamMinutes,1,30,1," 分钟",x=>{opt.RoamMinutes=x;lastTrip=DateTime.Now;});
            Info(g,"在日历前台且没有打开面板时出发。专注期间暂停。");
        }
        Switch(g,"途中多停一站",opt.TwoStops,v=>{opt.TwoStops=v;Change();});
        Switch(g,"偶尔停在可见的桌面图标上",opt.VisitIcons,v=>{opt.VisitIcons=v;Change();});
        Info(g,"优先找空闲日历格"+(IsMouse?"让"+PetName+"探头嗅一嗅。":ham?"闻一闻。":"啄一啄。")+"桌面只取图标位置。点伙伴可提前叫回。");
        Stack(g,Btn("bell","休息提醒与间隔",RestSettings,"",1),12);
        if(opt.VisitIcons)Stack(g,Btn("","去桌面找图标",()=>{Dismiss();Roam(true);},"桌面被挡住时，改去日历格",4),14);

    }
    void PickColor(string c,Action<string> callback){
        using(var dialog=new System.Windows.Forms.ColorDialog{FullOpen=true,Color=System.Drawing.ColorTranslator.FromHtml(Book.ColorOK(c)?c:p.Accent)}){
            if(dialog.ShowDialog()==System.Windows.Forms.DialogResult.OK)callback("#"+(dialog.Color.ToArgb()&0xffffff).ToString("X6"));
        }
    }
}
}
