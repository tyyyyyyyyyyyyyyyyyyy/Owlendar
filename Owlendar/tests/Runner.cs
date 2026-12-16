// Check
#if CHECK
namespace OwlStudio {
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.IO;
using Row=System.Collections.Generic.Dictionary<string,object>;
partial class Main {
    static void Must(bool ok,string message){if(!ok)throw new Exception(message);}
    static byte[] Pixels(FrameworkElement root,int w,int h,double scale){
        root.Measure(new Size(w,h));root.Arrange(new Rect(0,0,w,h));root.UpdateLayout();
        var bmp=new RenderTargetBitmap((int)(w*scale),(int)(h*scale),96*scale,96*scale,PixelFormats.Pbgra32);
        bmp.Render(root);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
        using(var stream=new MemoryStream()){png.Save(stream);return stream.ToArray();}
    }
    void Render(string name,int w,int h,double scale=1){
        Width=w;Height=h;Draw();
        var data=Pixels(root,w,h,scale);File.WriteAllBytes(name+".png",data);
        double min=sheet.ColumnDefinitions.Min(x=>x.ActualWidth),max=sheet.ColumnDefinitions.Max(x=>x.ActualWidth);
        Must(max-min<=1.01,"Uneven columns");
        Console.WriteLine(name+" "+w+"x"+h+"   columns "+min+"-"+max);
    }
    static void IconFile(){
        int[] sizes={16,24,32,48,64,128,256};
        using(var binary=new BinaryWriter(File.Create("owl.ico"))){
            binary.Write((short)0);binary.Write((short)1);binary.Write((short)sizes.Length);
            int offset=6+16*sizes.Length;var frames=new List<byte[]>();
            foreach(int s in sizes){
                byte[] png=Pixels(new SkyScene(new Paint(new Options()),true),s,s,1);
                frames.Add(png);binary.Write((byte)s);binary.Write((byte)s);binary.Write((short)0);binary.Write((short)1);binary.Write((short)32);
                binary.Write(png.Length);binary.Write(offset);offset+=png.Length;
            }
            foreach(var frame in frames)binary.Write(frame);
        }
    }
    void Demo(){
        today=anchor=new DateTime(2026,12,12); book=new Book();
        Action<int,string,int,string,bool> put=(n,s,i,t,done)=>{
            var d=new DateTime(2026,12,n);var row=Book.New(s,colors[i]);row["done"]=done;
            if(t!="")row["remind_datetime"]=Book.Key(d)+" "+t;
            book.Add(d,row);
        };
        put(7,"周会 · 进度同步",0,"09:00",true);put(7,"整理本周计划",5,"",true);
        put(8,"借阅到期",4,"17:00",true);put(9,"读书会",1,"18:30",true);
        put(10,"预约展览",6,"",false);put(10,"确认出行时间",0,"",false);
        put(11,"整理照片",2,"",false);put(12,"图书馆自习",0,"09:00",false);
        put(12,"完成设计初稿",1,"14:00",false);put(12,"晚间散步",6,"19:30",false);
        put(13,"约朋友喝咖啡",4,"",false);put(14,"周会 · 进度同步",0,"",false);
        put(15,"交接项目资料",6,"",false);put(16,"瑜伽课",2,"",false);
        put(16,"更新阅读清单",1,"",false);put(18,"看新展",4,"",false);
        put(19,"城市漫步",5,"",false);put(21,"周会 · 进度同步",0,"",false);
        put(22,"提交月度总结",1,"",false);put(24,"准备小礼物",2,"",false);
        put(25,"晚餐聚会",4,"",false);put(26,"周末短途旅行",6,"",false);
    }
    static void Tests(string dir){
        var s=new Store(dir);var day=new DateTime(2026,12,12);
        var journal=new Book();var r=Book.New("多行\n日程","#B0A0CA");r["extension_new"]=3;journal.Add(day,r);
        var rep=Book.New("重复日程","#B0A0CA");rep["repeat"]=new Row{{"from","2026-12-01"},{"type","monthly"},{"month_day",1}};journal.Add(day,rep);
        var day2=new DateTime(2027,1,1);
        Must(journal.On(day2).Count()==1&&journal.On(day2.AddDays(1)).Count()==0,"repeat mismatch");
        Book.Toggle(journal.On(day2).First());
        Must(journal.On(day2).First().Done&&!journal.On(day2.AddMonths(1)).First().Done,"repeat toggle");
        Store.Save(s.DataFile,journal.Rows);var rows=Book.Load(s.DataFile);
        var imported=new Book();Must(imported.Merge(rows)==2&&imported.Merge(rows)==0,"merge duplicates");
        Must(Book.Str(imported.On(day).First().R,"extension_new")=="3","extra field lost");
        Book.Toggle(imported.On(day).First());Store.Save(s.DataFile,imported.Rows);
        Must(Book.Load(s.DataFile+".bak").Count==2,"backup");
        bool blocked=false;
        try{Store.Export(s.DataFile,imported.Rows);}catch(IOException){blocked=true;}
        Must(blocked,"overwrite");
        Must(Book.Holiday(new DateTime(2026,2,17))=="春节","Lunar date");
        Console.WriteLine("PASS save, load, merge, backup, no-overwrite, recurrence, lunar");
    }
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int StyleOf(IntPtr h,int index);
    void VerifyWindow(){
        var handle=new WindowInteropHelper(this).EnsureHandle();
        opt.Alpha=85;Change(false);UpdateLayout();
        bool layer=(StyleOf(handle,-20)&0x80000)!=0;
        var bmp=new RenderTargetBitmap(800,460,96,96,PixelFormats.Pbgra32);
        Pixels(root,962,540,1);bmp.Render(root);var color=new byte[4];
        bmp.CopyPixels(new Int32Rect(245,211,1,1),color,4,0);
        Console.WriteLine("Native layered window="+layer+" pixel alpha="+color[3]);
        Must(layer&&Math.Abs(217-(int)color[3])<=2,"translucent surface");
        opt.Alpha=100;Change(false);
        opt.Theme=3;opt.Size=16;Store.Save(store.ConfigFile,opt);
        var loaded=Store.Read<Options>(store.ConfigFile);
        Must(loaded.Size==16&&loaded.Theme==3,"preferences");
        opt=new Options();book=new Book();Draw();
        Edit(today,null);
        var section=(StackPanel)scroller.Content;var field=(TextBox)((Border)section.Children[1]).Child;
        field.Text="临时测试计划";saveAction();
        Must(book.On(today).Count()==1&&Book.Load(store.DataFile)[Book.Key(today)].Count==1,"saving editor");
        Edit(today,book.On(today).Single());
        field=(TextBox)((Border)((StackPanel)scroller.Content).Children[1]).Child;
        field.Text="修改后的计划";saveAction();
        Must(book.On(today).Single().Title=="修改后的计划","update");
        Console.WriteLine("PASS preferences, create and edit");
    }
    public static int Check(){
        string originalDirectory=Directory.GetCurrentDirectory();
        try{
            if(Environment.GetCommandLineArgs().Contains("-sky-probe")){var c=SkyService47.Search("北京市").First();var v=SkyService47.Current(c);Console.WriteLine("PASS " + v.Name+" / "+v.Fresh(DateTime.UtcNow)+" / weather "+v.Sky);return 0;}
            var reports=Path.Combine(originalDirectory,"checks","run-"+Guid.NewGuid().ToString("N").Substring(0,10));
            if(Environment.GetCommandLineArgs().Contains("-public"))reports=Path.Combine(originalDirectory,"checks","public");
            if(Environment.GetCommandLineArgs().Contains("-echo"))reports=Path.Combine(originalDirectory,"checks","echo");
            if(Environment.GetCommandLineArgs().Contains("-meadow"))reports=Path.Combine(originalDirectory,"checks","preview");
            Directory.CreateDirectory(reports);Directory.SetCurrentDirectory(reports);
            Console.WriteLine("Synthetic test output: "+reports);
            var app=new Application();
            string dir=Path.Combine("checks",Guid.NewGuid().ToString("N"));
            Tests(dir); IconFile();
            var m=new Main(dir,true);
            if(Environment.GetCommandLineArgs().Contains("-public")){m.PublicChecks49();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-echo")){m.EchoChecks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-meadow")){m.MeadowChecks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-pet-interaction")){m.PetTouch462Checks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-visit-interaction")){m.Visit462Checks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-aura-page")){m.AuraPage461Checks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-art")){m.LifeArt46Checks();return 0;}
            if(Environment.GetCommandLineArgs().Any(x=>x=="-life"||x=="-life46")){m.Life46Checks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-research")){m.Research46Checks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-weather")){m.Weather46Checks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-memory")){m.Memory46Checks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-planner")){m.PlannerChecks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-festival-tab")){m.FestivalTabChecks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-festival")){m.FestivalChecks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-boutique")){m.BoutiqueChecks();return 0;}
            if(Environment.GetCommandLineArgs().Contains("-atelier")){m.AtelierChecks();return 0;}
            m.book=new Book();m.Render("empty",962,540);
            m.Demo();m.Render("night",1120,684,1.5);m.Render("normal",962,540);
            m.Settings();m.Render("settings",1120,684);m.Dismiss();
            m.opt.Theme=1;m.Draw();m.Render("light",1120,684,1.5);
            m.opt.Theme=2;m.opt.Stream=false;m.opt.Weeks=0;m.opt.Start=1;m.Render("month",740,464);
            m.opt.Theme=3;m.opt.Weeks=6;m.opt.Size=20;m.opt.Time=true;m.Render("compact",740,464);
            m.opt=new Options();m.Draw();m.Edit(m.today,m.book.On(m.today).First());m.Render("editor",962,540);
            m.Dismiss();m.Search();m.Dismiss();m.Agenda(m.today);m.Dismiss();m.Files();m.Dismiss();
            m.Views();m.Dismiss();m.Months();m.Dismiss();
            Console.WriteLine("PASS render and panels");
            m.VerifyWindow();
            m.FusionChecks();
            m.FlowChecks();m.PlusChecks();m.RoamChecks();m.AtelierChecks();m.BoutiqueChecks();m.FestivalChecks();m.PlannerChecks();m.Life46Checks();m.PetTouch462Checks();m.Visit462Checks();m.Research46Checks();m.Weather46Checks();m.Memory46Checks();
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
        finally{Directory.SetCurrentDirectory(originalDirectory);}
    }
}
}
#endif


// PublicChecks
#if CHECK
namespace OwlStudio {
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
partial class Main {
    void PublicChecks49(){
        Dismiss();opt=new Options{PetType=1,HamLook=new[]{8,16,0,20,0,0},MouseLook=new[]{17,0,17,46,0,0},Time=true};
        opt.Clamp();life=new LifePrefs();weather46=new Weather46Prefs{Enabled=true,Weather=4};
        Demo();Draw();
        Must(Authors49.Distinct().Count()==2&&!mail.Enabled&&!mail.Push&&!weather46.Online,"default privacy");
        for(int i=0;i<2;i++){
            var uri=new Uri(Letter49(i));
            Must(uri.Scheme=="mailto"&&uri.UserInfo+"@"+uri.Host==Authors49[i]&&uri.Query.StartsWith("?subject=")&&!uri.Query.Contains("&"),"no body, no added recipients");
        }
        Render("calendar49",1140,700,1.5);
        Hub();Render("settings49",1140,815);
        var src=System.Windows.Interop.HwndSource.FromHwnd(new System.Windows.Interop.WindowInteropHelper(this).EnsureHandle());
        ActivateAuraChoice("关于与反馈",src);
        Must(panelState==About49,"settings to authors");
        Render("about49",1140,800);
        int note=note49;ActivateAuraChoice("换一张",src);Must(note!=note49,"postcard");
        ActivateAuraChoice("返回设置",src);Must(panelState==Hub,"back");
        Dismiss();ActivateLogo49(src);Must(panelState==About49,"brand to authors");
        opt.Theme=2;opt.Zoom48=126;opt.ReaderFace48=1;opt.RowGap48=6;opt.TileGap48=6;Draw();
        About49();if(spacing48!=null)spacing48();Render("narrow49",740,464,1.25);
        Must(scroller.ViewportHeight>100&&scroller.ScrollableHeight>10,"narrow");
        foreach(var t in Fields49(pane))if(Authors49.Contains(t.Text))Must(t.ExtentWidth<=t.ViewportWidth+1,"email needs more room");
        Dismiss();opt.Zoom48=100;opt.TileGap48=opt.RowGap48=0;opt.Theme=1;Draw();About49();Render("light49",1120,816);
        Dismiss();Console.WriteLine("PASS creators, two private drafts, brand, postcard, small and light themes");
        book=new Book();DateTime day=new DateTime(2026,12,17);
        var req=Book.New("散步","#AABBCC");req["remind_datetime"]=Book.Key(day)+" 00:06";
        book.Add(day,req);var i1=book.On(day).First();opt.Early=true;
        Must(Early49(day.AddMinutes(-8)).Count==1&&Early49(day.AddMinutes(1)).Count==0,"early only once across midnight");
        waitingPlans.Put(day,At(i1),i1.Title,true,"");SyncNotices49();Must(waitingPlans.Count==1,"live");
        req["remind_datetime"]=Book.Key(day)+" 00:12";SyncNotices49();
        Must(waitingPlans.Count==0&&Early49(day.AddMinutes(1)).Count==1,"rescheduled");
        waitingPlans.Put(day,At(i1),i1.Title,false,"");req["reminded"]=true;SyncNotices49();Must(waitingPlans.Count==1,"due persists");
        req["done"]=true;SyncNotices49();Must(waitingPlans.Count==0,"done pruned");
        req["done"]=false;waitingPlans.Put(day,At(i1),i1.Title,true,"");book.Drop(i1);SyncNotices49();Must(waitingPlans.Count==0,"deleted pruned");
        Console.WriteLine("PASS rollover, edit, delete and complete reminders");
        string other=Path.Combine(store.Root,"broken");var files=new Store(other);
        foreach(string path in new[]{files.ConfigFile,files.Journal,Path.Combine(other,"conversation.json"),Path.Combine(other,"quadrants.json"),Path.Combine(other,"delivery.json")})File.WriteAllText(path,"{");
        var fault=new Main(other,true);
        Must(fault.appearanceLocked49&&fault.boardLocked49&&fault.chatLocked49&&fault.journalLocked49&&fault.mailLocked49,"fail closed");
        fault.Say("local only");fault.SaveOptions();fault.Journal(day);fault.DeliveryPanel();fault.Board();
        Must(File.ReadAllText(files.ConfigFile)=="{"&&File.ReadAllText(files.Journal)=="{"&&File.ReadAllText(fault.HistoryFile)=="{","preserve damaged data");
        string small=Path.Combine(other,"size-test.json");Store.Save(small,"OK");bool rejected=false;
        try{Store.Save(small,new string('猫',Store.MaxBytes49/3+1));}catch(InvalidDataException){rejected=true;}
        Must(rejected&&Store.Read<string>(small)=="OK","byte size, old file preserved");
        Console.WriteLine("PASS startup fallback, damaged file protection and UTF-8 size check");
    }
    void ActivateLogo49(System.Windows.Interop.HwndSource src){
        Pixels(root,1120,700,1);
        var item=FindAuraChoice(lifeHeader,"Owlendar");Must(item!=null,"brand");
        var key=new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice,src,0,System.Windows.Input.Key.Enter){RoutedEvent=System.Windows.Input.Keyboard.KeyDownEvent};
        item.RaiseEvent(key);
    }
    static IEnumerable<TextBox> Fields49(DependencyObject node){
        var text=node as TextBox;if(text!=null)yield return text;
        for(int i=0;i<System.Windows.Media.VisualTreeHelper.GetChildrenCount(node);i++)
            foreach(var x in Fields49(System.Windows.Media.VisualTreeHelper.GetChild(node,i)))yield return x;
    }
}
}
#endif
