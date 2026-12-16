// AtelierChecks
#if CHECK
namespace OwlStudio {
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Main {
    void CheckRoller(bool time){
        var initial=time?"09:00":"2028-02-29";
        var source=new TextBox{Text=initial};var roller=Rollers(source,time);
        var row=(Grid)((Border)roller.Child).Child;
        var stack=new StackPanel();stack.Children.Add(roller);stack.Children.Add(new Border{Height=550});
        var host=new ScrollViewer{Content=stack,CanContentScroll=false,Height=130};
        Pixels(host,318,130,1);
        foreach(Border cell in row.Children){
            var wheel=new MouseWheelEventArgs(Mouse.PrimaryDevice,1000,-120){RoutedEvent=UIElement.PreviewMouseWheelEvent};
            cell.RaiseEvent(wheel);
            Must(!wheel.Handled&&source.Text==initial,"plain wheel changed input");
            wheel.RoutedEvent=UIElement.MouseWheelEvent;cell.RaiseEvent(wheel);
            host.UpdateLayout();
            Must(wheel.Handled&&host.VerticalOffset>0&&source.Text==initial,"scroll host did not receive wheel");
        }
        opt.RollerMode=2;
        row.Children[row.Children.Count-1].RaiseEvent(new MouseWheelEventArgs(Mouse.PrimaryDevice,1100,240){RoutedEvent=UIElement.PreviewMouseWheelEvent});
        Must(source.Text==(time?"09:01":"2028-03-01"),"hover wheel clamp");
        opt.RollerMode=0;
    }
    void AtelierChecks(){
        Dismiss();opt=new Options();opt.Clamp();Demo();ResetScroll();
        var gate=new WheelGate();int step;
        Must(!gate.Read(0,false,false,false,120,20,out step)&&step==0,"page");
        Must(gate.Read(0,true,false,false,60,50,out step)&&step==0,"precision");
        Must(gate.Read(0,true,false,false,60,80,out step)&&step==1,"hold");
        Must(gate.Read(0,false,true,true,-240,100,out step)&&step==-5,"ctrl shift");
        Must(!gate.Read(1,true,true,true,-120,130,out step)&&step==0,"page only");
        CheckRoller(false);CheckRoller(true);
        Console.WriteLine("PASS real WPF year/month/day/hour/minute wheel routing, precision, page-only, Ctrl and Shift");
        for(int i=1;i<=11;i++){
            var legacy=Closet.Read(null,i);Must(legacy.Count(v=>v!=0)==1&&legacy.Contains(i),"old look "+i);
        }
        opt.PetType=1;opt.HamAccessory=2;ToggleLayer(0,2);ToggleLayer(2,17);ToggleLayer(3,9);ToggleLayer(4,24);ToggleLayer(5,28);
        var fitted=CurrentLook();Must(fitted.All(v=>v>0)&&fitted[1]==2,"six layers");
        ToggleLayer(2,17);Must(CurrentLook()[2]==0&&CurrentLook()[3]==9,"remove one");
        Wear(fitted);opt.PetType=0;Wear(Closet.Sets[4]);opt.PetType=1;
        Store.Save(store.ConfigFile,opt);opt=Store.Read<Options>(store.ConfigFile);opt.Clamp();
        Must(CurrentLook().SequenceEqual(fitted)&&opt.OwlLook.SequenceEqual(Closet.Sets[4]),"independent look persistence");
        closetTab=0;Wardrobe();Render("atelier",1120,840);
        closetTab=2;Wardrobe();Render("gestures",1120,725);
        closetTab=1;Wardrobe();Pixels(root,740,464,1);closetTab=3;Wardrobe();Pixels(root,740,464,1);
        Dismiss();DesktopOptions();Render("wheel-options",1120,700);Dismiss();
        Edit(today,book.On(today).First());Render("safe-date",1120,760);Dismiss();
        surprise.Clear();lastTrick=0;
        for(int n=0;n<10;n++){
            int last=lastTrick;var bag=Enumerable.Range(0,TrickCount).Select(i=>PickTrick()).ToArray();
            Must(bag.Distinct().Count()==TrickCount&&bag[0]!=last,"trick shuffle");
        }
        foreach(int type in new[]{0,1,2}){
            opt.PetType=type;
            for(int v=0;v<8;v++){
                var model=MakeBird(118);
                model.Dress=Closet.Items.Select(options=>options[v%options.Length]).ToArray();
                for(int i=1;i<=TrickCount;i++){
                    model.Perform(i,.4);var a=Pixels(model,118,118,1);
                    model.Perform(i,.65);var b=Pixels(model,118,118,1);
                    Must(!a.SequenceEqual(b),"unchanged animation");
                    model.Perform(0,0);Must(!model.Animated&&model.Trick==0,"clear pose");
                }
            }
        }
        Console.WriteLine("PASS 11 legacy items, independent wardrobes, 6 layers, base wardrobe, 39 gestures, shuffle");
        ShowLooks();
    }
    void ShowLooks(){
        int w=544,h=260;
        var stage=new Canvas{Width=w,Height=h,Background=Brush("#181F34")};
        var pets=new Bird[2];var labels=new TextBlock[2];
        for(int i=0;i<2;i++){
            opt.PetType=1-i;var pet=MakeBird(165);pets[i]=pet;
            var tile=Box(null,i==0?"#34334B":"#263552",18);tile.Width=254;tile.Height=236;
            stage.Children.Add(tile);Canvas.SetLeft(tile,12+i*266);Canvas.SetTop(tile,12);
            stage.Children.Add(pet);Canvas.SetLeft(pet,56+i*266);Canvas.SetTop(pet,25);
            var caption=T("",i==0?"#FFDBBB":"#CFDFFF",16,true);
            caption.Width=248;caption.TextAlignment=TextAlignment.Center;
            stage.Children.Add(caption);labels[i]=caption;Canvas.SetLeft(caption,15+i*266);Canvas.SetTop(caption,202);
        }
        int[] ham={2,1,0,5,6},owl={4,0,3,5,2};
        using(var output=new BinaryWriter(File.Create("atelier.gif"))){
            output.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));output.Write((ushort)w);output.Write((ushort)h);
            output.Write(new byte[]{112,0,0,33,255,11});output.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));
            output.Write(new byte[]{3,1,0,0,0});
            for(int k=0;k<5;k++){
                pets[0].Dress=Closet.Sets[ham[k]];pets[1].Dress=Closet.Sets[owl[k]];
                labels[0].Text="团子   ·   "+HamTricks[k];labels[1].Text="小咕   ·   "+OwlTricks[k];
                for(int f=0;f<46;f++){
                    foreach(var pet in pets)pet.Perform(k+1,f/45.0);
                    stage.Measure(new Size(w,h));stage.Arrange(new Rect(0,0,w,h));stage.UpdateLayout();
                    var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
                    bmp.Render(stage);GifFrame(output,bmp);
                    if(f==19)File.WriteAllBytes("moment"+k+".png",Pixels(stage,w,h,1));
                }
            }
            output.Write((byte)59);
        }
        using(var input=File.OpenRead("atelier.gif")){
            var gif=new GifBitmapDecoder(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
            Must(gif.Frames.Count==230,"gif");
        }
        Console.WriteLine("PASS atelier preview 230 frames");
    }
}
}
#endif


// AuraPage461Checks
#if CHECK
namespace OwlStudio {
using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

partial class Main {
    static UIElement FindAuraChoice(DependencyObject parent,string label){
        var element=parent as UIElement;
        if(element!=null&&AutomationProperties.GetName(element)==label)return element;
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(parent);i++){
            var hit=FindAuraChoice(VisualTreeHelper.GetChild(parent,i),label);
            if(hit!=null)return hit;
        }
        return null;
    }
    void ActivateAuraChoice(string label,PresentationSource source){
        // This is the same Btn callback as a mouse click; a routed key event avoids
        // relying on the physical cursor being over the test window.
        Pixels(root,1120,862,1);
        var item=FindAuraChoice(pane,label);
        Must(item!=null,"missing wardrobe choice: "+label);
        var activate=new KeyEventArgs(Keyboard.PrimaryDevice,source,0,Key.Enter){RoutedEvent=Keyboard.KeyDownEvent};
        item.RaiseEvent(activate);
        Must(activate.Handled,"wardrobe choice did not run: "+label);
    }
    void AuraPage461Checks(){
        Dismiss();Demo();opt=new Options();opt.Clamp();life=new LifePrefs{Reduced=true};
        today=anchor=new DateTime(2026,12,14);Draw();
        var source=HwndSource.FromHwnd(new WindowInteropHelper(this).EnsureHandle());
        Must(source!=null,"WPF test window source");
        for(int pet=0;pet<3;pet++){
            opt.PetType=pet;auraSlot46=0;auraBook46=0;
            ApplyStyle(pet,Favorite.Snapshot(new[]{21,2,0,0,0,59},new[]{"#84AADB","","","","","#D79742"}));
            OpenTab(0);ActivateAuraChoice("氛围",source);
            var original=CurrentStyle();
            Must(original.Auras[0].Effect==-59,"classic orange slice starting state");
            ActivateAuraChoice("银河与星尘",source);
            Must(CurrentStyle().Auras[0].Effect==1&&CurrentLook().Take(5).SequenceEqual(original.Layers.Take(5)),"galaxy in first slot with original clothing");
            var avatar=auraStage46.Target as Bird;
            Must(avatar!=null&&avatar.Aura46Count==1,"galaxy applied to preview");
            Pixels(avatar,(int)avatar.Width,(int)avatar.Height,1);
            ActivateAuraChoice("撤销",source);
            Must(CurrentStyle().Same(original),"undo restores orange slice and original clothing");
            ActivateAuraChoice("二 · 未佩戴",source);
            for(int id=1;id<=20;id++){
                if(id==9)ActivateAuraChoice("花叶与风",source);
                if(id==17)ActivateAuraChoice("书桌",source);
                string name=LifeAuraStyle.Names[id];
                ActivateAuraChoice(name,source);
                var look=CurrentStyle();
                Must(look.Auras[0].Matches(original.Auras[0])&&look.Auras[1].Effect==id&&look.Auras[1].Foreground,
                    "second-slot choice preserves orange slice: "+pet+" / "+name);
                Must(look.Layers.SequenceEqual(original.Layers)&&look.Tints.SequenceEqual(original.Tints),"clothes and colors unchanged: "+name);
                avatar=auraStage46.Target as Bird;
                Must(avatar!=null&&avatar.Aura46Count==2,"paired preview: "+name);
                Pixels(avatar,(int)avatar.Width,(int)avatar.Height,1);
                ActivateAuraChoice(name,source);
                Must(CurrentStyle().Same(original),"repeat selection removes only its own effect: "+name);
            }
            Dismiss();
        }
        Console.WriteLine("PASS 3 companions × 20 aura choices and removal through wardrobe tiles, first-slot Galaxy, classic orange slice pairing, undo and saved-look preservation.");
    }
}
}
#endif


// BoutiqueChecks
#if CHECK
namespace OwlStudio {
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Main {
    void BoutiqueChecks(){
        Dismiss();opt=new Options();opt.Clamp();Demo();ResetScroll();Draw();collection=new WardrobeCollection();
        var gate=new WheelGate();int step;
        foreach(int delay in new[]{500,1000}){
            gate.Enter(50);
            Must(!gate.Armed(49+delay,delay)&&gate.Armed(50+delay,delay),"hover time");
            Must(!gate.Read(0,false,false,false,120,100,out step,delay),"pass early");
            Must(!gate.Read(0,false,false,false,120,99+delay,out step,delay),"scroll chain");
            Must(gate.Read(0,false,false,false,120,99+2*delay,out step,delay)&&step==1,"after dwell");
            gate.Leave();
            Must(!gate.Read(0,false,false,false,120,5000,out step,delay),"leave");
            gate.Enter(100);Must(!gate.Read(3,false,false,false,120,4000,out step,delay),"hold only");
        }
        CheckRoller(true);CheckRoller(false);
        Console.WriteLine("PASS 500/1000ms, scroll resets, leave and real WPF input");
        opt.PetType=1;opt.HamSkin=0;opt.HamStripe="#8C3939";
        var clothed=MakeBird(160);var a=Pixels(clothed,160,160,1);clothed.Stripe="#665EC5";clothed.InvalidateVisual();
        Must(!Pixels(clothed,160,160,1).SequenceEqual(a),"stripe");
        clothed.Coat=1;clothed.InvalidateVisual();var clean=Pixels(clothed,160,160,1);clothed.Stripe="#90A085";clothed.InvalidateVisual();
        Must(Pixels(clothed,160,160,1).SequenceEqual(clean),"plain fur");
        foreach(int pet in new[]{0,2,1}){
            opt.PetType=pet;
            for(int k=0;k<Closet.Items.Length;k++)foreach(int item in Closet.Items[k]){
                var avatar=MakeBird(110);avatar.Dress=new int[6];avatar.Dress[k]=item;
                var regular=Pixels(avatar,110,110,1);
                avatar.Tints[k]="#6C8FCA";avatar.InvalidateVisual();
                Must(!regular.SequenceEqual(Pixels(avatar,110,110,1)),"dye layer "+k+" item "+item);
                avatar.Perform(4,.4);Pixels(avatar,110,110,1);
            }
        }
        Console.WriteLine("PASS independent tiger markings and tint change on all "+Closet.Items.Sum(v=>v.Length)+" pieces per pet");
        Wear(Closet.Sets[8]);SaveLook("柠檬雨天");
        Wear(Closet.Sets[13]);SaveLook("竹林茶会");
        var t=Favorite.Snapshot(new[]{10,2,17,40,24,27},new[]{"#DF659A","#F6BD55","#AC6A44","#C694E5","#FFF3D5","#FFC35D"});
        PutOn(t);SaveLook("玫瑰糖霜");
        var style=CurrentStyle();style.Tints[0]="#000000";Must(Favorites.First().Tints[0]=="#DF659A","independent snapshot");
        SaveLook("蜜桃蝶梦",Favorites.First());LoadCollection();
        Must(!collectionError&&Favorites.Count==3&&Favorites[0].Name=="蜜桃蝶梦"&&Favorites[0].Same(t),"reload and rename");
        Must(!RotateToday(today),"saved today");
        closetTab=4;Wardrobe();Render("favorites",1120,884);Dismiss();
        closetTab=5;Wardrobe();Render("dye",1120,884);Dismiss();
        closetTab=1;Wardrobe();Render("stripe",1120,760);Dismiss();
        closetTab=0;seasonPage=1;Wardrobe();Render("boutique",1120,820);Dismiss();
        DesktopOptions();Render("dwell",1120,710);Dismiss();
        opt.PetType=0;Wear(Closet.Sets[11]);SaveLook("复古");
        Must(collection.Owl.Count==1&&collection.Ham.Count==3&&!opt.OwlDay.Daily,"separate collections");
        opt.PetType=1;
        opt.HamDay.Festival=false;
        var previous=CurrentStyle();
        var run=new System.Collections.Generic.HashSet<string>();
        for(int i=1;i<=33;i++){
            var date=today.AddDays(i);
            Must(RotateToday(date)&&!RotateToday(date),"once per day");
            var now=CurrentStyle();
            Must(!previous.Same(now)&&Favorites.Any(x=>x.Same(now)),"eligible looks and no repeats");
            Must(run.Add(DayStyle.Last),"shuffle");
            if(i%3==0)run.Clear();previous=now;
            Store.Save(store.ConfigFile,opt);opt=Store.Read<Options>(store.ConfigFile);opt.Clamp();LoadCollection();
            Must(!RotateToday(date)&&CurrentStyle().Same(now)&&opt.HamStripe=="#8C3939","same day reopen");
        }
        DayStyle.Daily=false;Must(!RotateToday(today.AddDays(35)),"off");
        var many=Favorites;Must(WriteCollection(many.Take(1).ToList()),"remove");
        DayStyle.Daily=true;Must(RotateToday(today.AddDays(36))&&CurrentStyle().Same(many[0]),"one");
        Must(WriteCollection(many.Take(0).ToList())&&!RotateToday(today.AddDays(37)),"empty");
        Console.WriteLine("PASS save, rename, independent wardrobes, 33 days with restarts, once per day, no repeats, empty/one/disabled");
        NewSetsPreview();
    }
    void NewSetsPreview(){
        const int w=620,h=334;
        var stage=new Canvas{Width=w,Height=h,Background=Brush("#161D31")};
        var pets=new Bird[8];opt.HamStripe="#794432";
        for(int i=0;i<8;i++){
            int x=i%4*152+6,y=i/4*162+6;
            var tile=Box(null,i%2==0?"#28304A":"#262C44",14);
            tile.Width=146;tile.Height=156;
            stage.Children.Add(tile);Canvas.SetLeft(tile,x);Canvas.SetTop(tile,y);
            opt.PetType=i%2==0?1:0;
            var pet=MakeBird(119);pet.Dress=Closet.Sets[i+8];pet.Tints=new string[6];
            pets[i]=pet;stage.Children.Add(pet);Canvas.SetLeft(pet,x+13.5);Canvas.SetTop(pet,y+4);
            var label=T(Closet.SetNames[i+8],i%2==0?"#FFDCAC":"#D0CFFF",14,true);label.Width=146;label.TextAlignment=TextAlignment.Center;
            stage.Children.Add(label);Canvas.SetTop(label,y+126);Canvas.SetLeft(label,x);
        }
        File.WriteAllBytes("new-sets.png",Pixels(stage,w,h,1.5));
        using(var output=new BinaryWriter(File.Create("new-sets.gif"))){
            output.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));output.Write((ushort)w);output.Write((ushort)h);
            output.Write(new byte[]{112,0,0,33,255,11});output.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));output.Write(new byte[]{3,1,0,0,0});
            for(int f=0;f<128;f++){
                for(int i=0;i<8;i++){
                    int local=f-((i*3)%8)*12;
                    var pet=pets[i];int trick=new[]{3,3,1,1,5,4,2,5}[i];
                    pet.Perform(local<0||local>=44?0:trick,Math.Max(0,Math.Min(1,local/43.0)));
                }
                stage.Measure(new Size(w,h));stage.Arrange(new Rect(0,0,w,h));stage.UpdateLayout();
                var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bmp.Render(stage);GifFrame(output,bmp);
            }
            output.Write((byte)59);
        }
        using(var input=File.OpenRead("new-sets.gif")){
            Must(new GifBitmapDecoder(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad).Frames.Count==128,"preview");
        }
        Console.WriteLine("PASS 8 new styles preview");
    }
}
}
#endif


// FestivalChecks
#if CHECK
namespace OwlStudio {
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Web.Script.Serialization;
partial class Main {
    void FestivalTabChecks(){
        Dismiss();opt=new Options();opt.Clamp();Demo();ResetScroll();Draw();
        for(int pet=0;pet<3;pet++){
            opt.PetType=pet;closetTab=0;seasonPage=1;Wardrobe();
            var regular=CurrentLook().ToArray();
            SelectWardrobePage(3); // Callback attached to the actual 节日限定 tab.
            Pixels(root,1120,862,1);
            var text=TextIn(pane);
            Must(HolidayNames.All(label=>text.Contains(label)),"holiday tab shows 8 cards, pet "+pet);
            var bird=MakeBird(148);
            for(int look=0;look<HolidayLooks.Length;look++){
                Must(PreviewHoliday(bird,look).Contains(HolidaySuits[look]),"holiday card click callback");
                var fixedPalette=Pixels(bird,148,148,1);
                bird.Tints[0]="#60A2CD";bird.InvalidateVisual();
                Must(fixedPalette.SequenceEqual(Pixels(bird,148,148,1)),"holiday palette not dyed");
            }
            Must(CurrentLook().SequenceEqual(regular),"preview leaves saved daily look unchanged");
            SelectWardrobePage(4);Pixels(root,1120,862,1);
            Must(TextIn(pane).Contains("山野工装"),"return to menswear, pet "+pet);
            Dismiss();
        }
        Console.WriteLine("PASS holiday tab and 8 try-ons for all 3 pets, fixed palettes, unchanged daily looks, menswear page");
    }
    void FestivalChecks(){
        Dismiss();opt=new Options();opt.Clamp();Demo();ResetScroll();Draw();collection=new WardrobeCollection();
        var legacy=new JavaScriptSerializer();
        var old=legacy.Deserialize<Options>("{\"PetType\":1,\"HamDay\":{\"Daily\":true,\"Last\":\"old1\"}}");old.Clamp();
        var list=legacy.Deserialize<WardrobeCollection>("{\"Ham\":[{\"Id\":\"old1\",\"Name\":\"Sunny\",\"Layers\":[3,13,0,22,25,27]}],\"Owl\":[]}");list.Validate();
        Must(old.HamDay.Festival&&old.HamDay.Last=="old1"&&old.MouseDay.Festival&&list.Ham.Count==1&&list.Mouse.Count==0,"4.3 fields");
        var d=new DateTime(2026,2,16);
        for(int i=-1;i<5;i++)Must(Occasion(d.AddDays(i))==(i>=0&&i<=3?1:-1),"lunar range "+i);
        var dates=new[]{new DateTime(2026,12,25),d,new DateTime(2026,3,3),new DateTime(2026,6,19),new DateTime(2026,8,19),new DateTime(2026,9,25),new DateTime(2026,10,31),new DateTime(2026,12,31)};
        for(int i=0;i<dates.Length;i++)Must(Occasion(dates[i])==i,"festival date "+i);
        Must(Occasion(dates[7].AddDays(1))==7&&Occasion(dates[7].AddDays(2))<0,"year change");
        Must(Occasion(new DateTime(2027,2,6))==1&&Occasion(new DateTime(2027,2,9))==-1,"next Spring Festival");
        for(int pet=0;pet<3;pet++){
            opt.PetType=pet;DayStyle.Daily=true;
            Wear(Closet.Sets[pet]);SaveLook("A");
            var dyed=Favorite.Snapshot(Closet.Sets[16+pet],new[]{"#AC9EF2",null,null,null,null,"#D9B58D"});
            PutOn(dyed);SaveLook("B");Must(CurrentStyle().Same(dyed),"saved tint");
        }
        LoadCollection();Must(collection.Mouse.Count==2&&collection.Owl.Count==2&&collection.Ham.Count==2,"separate wardrobes");
        today=dates[0].AddDays(-2);Must(RotateToday(today),"normal day");
        for(int i=-1;i<1;i++){
            today=dates[0].AddDays(i);
            Must(!RotateToday(today),"no festive shuffle");
            for(int pet=0;pet<3;pet++){
                opt.PetType=pet;
                Must(MakeBird(98).Dress.SequenceEqual(HolidayLooks[0])&&CurrentStyle().Same(Favorites[1])&&DayStyle.Bag.Length==1,"temporary festive look");
            }
            Store.Save(store.ConfigFile,opt);opt=Store.Read<Options>(store.ConfigFile);opt.Clamp();LoadCollection();
            Must(!RotateToday(today)&&TodayCostume==0,"reopen");
        }
        today=dates[0].AddDays(1);Must(RotateToday(today)&&!RotateToday(today),"resume once");
        for(int pet=0;pet<3;pet++){opt.PetType=pet;Must(CurrentStyle().Same(Favorites[0])&&MakeBird(98).Tints[0]=="#AC9EF2","back to favorite");}
        today=d;PutOn(Favorites[1]);Must(TodayCostume==-1&&!RotateToday(today),"manual override");
        Must(CostumeFor(DayStyle,today.AddDays(1))==1&&CostumeFor(opt.HamDay,today)==1,"per pet and one day");
        DayStyle.Festival=false;Must(CostumeFor(DayStyle,today.AddDays(1))<0,"switch off");
        Console.WriteLine("PASS 4.3 migration, 8 festivals, two lunar years, holiday pause, restart, no lost favorite, manual override");
        opt=new Options();opt.Clamp();Demo();collection=new WardrobeCollection();Draw();
        Must(Answer("换成C57").Contains("墨豆")&&Answer("你是谁").Contains("小鼠"),"name");
        Must(Answer("换成小白鼠").Contains("小白鼠")&&opt.MouseSkin==1,"white mouse");
        Must(Answer("换成花枝鼠").Contains("花枝鼠")&&opt.MouseSkin==2,"pied mouse");
        Answer("身体换成蓝色");Must(Book.ColorOK(opt.MouseParts[0])&&!Book.ColorOK(opt.HamParts[0]),"independent color");
        opt.MouseParts=new string[6];
        for(int i=0;i<12;i++){
            opt.MouseSkin=i;var pet=MakeBird(125);var natural=Pixels(pet,125,125,1);
            pet.Stripe="#3A9EEF";pet.InvalidateVisual();
            Must(Bird.Patched(i)!=Pixels(pet,125,125,1).SequenceEqual(natural),"mark "+i);
        }
        opt.MouseSkin=0;
        for(int i=0;i<3;i++){
            opt.PetType=i;Must(AllTricks().Distinct().Count()==TrickCount,"trick names");
            for(int k=0;k<8;k++){
                today=dates[k];var pet=MakeBird(148);
                Must(pet.Dress.SequenceEqual(HolidayLooks[k]),"holiday outfit");
                for(int n=1;n<=TrickCount;n++){pet.Perform(n,.36);Pixels(pet,148,148,1);}
            }
        }
        Demo();opt.PetType=2;opt.MouseSkin=0;
        closetTab=0;seasonPage=2;Wardrobe();Render("c57",1120,862);Dismiss();
        closetTab=1;opt.MouseSkin=2;Wardrobe();Render("mouse-colors",1120,815);Dismiss();
        closetTab=2;opt.MouseSkin=1;Wardrobe();Render("more-actions",1120,862);Dismiss();
        closetTab=0;opt.PetType=1;seasonPage=3;today=dates[0];Wardrobe();Render("holiday-page",1120,870);Dismiss();
        closetTab=4;Wardrobe();Pixels(root,1120,830,1);
        Must(TextIn(pane).Contains("节日自动穿限定套装")&&!TextIn(pane).Contains("保存套装"),"temporary holiday items are not saved");
        Dismiss();Demo();Console.WriteLine("PASS mouse chat, 12 coats, 3 pets x 8 holidays x 13 actions, panels");
        FestivalGallery(false);FestivalGallery(true);FestivalTabChecks();
    }
    void FestivalGallery(bool campus){
        const int w=676,h=370;
        var stage=new Canvas{Width=w,Height=h,Background=Brush("#131A2D")};
        var pets=new Bird[8];
        string[] tones={"#3D293D","#392B38","#35304C","#203D42","#382C4F","#233653","#383043","#222F4B"};
        for(int i=0;i<8;i++){
            int x=i%4*167+6,y=i/4*181+6;
            var tile=Box(null,tones[i],15);tile.Width=161;tile.Height=176;
            stage.Children.Add(tile);Canvas.SetLeft(tile,x);Canvas.SetTop(tile,y);
            opt.PetType=campus?new[]{2,1,0,2,1,2,0,2}[i]:new[]{1,1,2,0,2,1,0,2}[i];
            opt.MouseSkin=campus?new[]{0,0,0,1,0,2,0,4}[i]:i==4?1:0;
            var pet=MakeBird(137);pet.Dress=campus?Closet.Sets[i+16]:HolidayLooks[i];pet.Tints=new string[6];
            pets[i]=pet;stage.Children.Add(pet);Canvas.SetLeft(pet,x+12);Canvas.SetTop(pet,y+3);
            var label=T(campus?Closet.SetNames[i+16]:HolidaySuits[i],i%2==0?"#FFDFB0":"#EAE1FF",14,true);
            label.Width=161;label.TextAlignment=TextAlignment.Center;
            stage.Children.Add(label);Canvas.SetTop(label,y+144);Canvas.SetLeft(label,x);
        }
        string file=campus?"campus":"holiday-looks";
        File.WriteAllBytes(file+".png",Pixels(stage,w,h,1.5));
        if(campus)return;
        using(var output=new BinaryWriter(File.Create("holiday-looks.gif"))){
            output.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));output.Write((ushort)w);output.Write((ushort)h);
            output.Write(new byte[]{112,0,0,33,255,11});output.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));output.Write(new byte[]{3,1,0,0,0});
            for(int f=0;f<128;f++){
                for(int i=0;i<8;i++){
                    int local=f-((i*3)%8)*11;
                    var pet=pets[i];int trick=new[]{7,13,6,8,11,12,10,9}[i];
                    pet.FxPhase=Math.PI*f/64;pet.Perform(local<0||local>=50?0:trick,local<0||local>=50?0:local/49.0);
                }
                stage.Measure(new Size(w,h));stage.Arrange(new Rect(0,0,w,h));stage.UpdateLayout();
                var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bmp.Render(stage);GifFrame(output,bmp);
            }
            output.Write((byte)59);
        }
        using(var input=File.OpenRead("holiday-looks.gif")){
            Must(new GifBitmapDecoder(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad).Frames.Count==128,"holiday preview");
        }
        Console.WriteLine("PASS rendered holiday animation");
    }
}
}
#endif
