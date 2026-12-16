// PetClick462Checks
#if CHECK || PET462_LOGIC_CHECK
namespace OwlStudio {
using System;
using System.Linq;
using System.Collections.Generic;

internal static class PetClick462Checks {
    static void Verify(bool ok,string id){if(!ok)throw new InvalidOperationException("pet input: "+id);}
    static PetClickResult462 Tap(PetClick462 c,double at){
        Verify(c.Down(at)==PetClickResult462.None,"unexpired press");
        return c.Up(at+25);
    }
    public static int Run(){
        int cases=0;
        foreach(int os in new[]{1,300,500,900,5000}){
            var c=new PetClick462(os);
            double gap=Math.Max(250,Math.Min(5000,os)),quick=Math.Max(325,Math.Min(415,gap*.82));
            Verify(Tap(c,0)==PetClickResult462.None&&c.Poll(25+gap-.1)==PetClickResult462.None,"single waits for next click");
            Verify(c.Poll(25+gap)==PetClickResult462.Chat&&c.Poll(25+2*gap)==PetClickResult462.None,"single goes to chat exactly once");cases+=4;
            c.Clear();Tap(c,0);
            Verify(c.Down(24+gap)==PetClickResult462.None&&c.Poll(30+gap)==PetClickResult462.None,"in-time next press suspends timeout");
            Verify(c.Up(64+gap)==PetClickResult462.None&&c.Poll(64+gap+quick-.1)==PetClickResult462.None,"double waits for following taps");
            Verify(c.Poll(64+gap+quick)==PetClickResult462.Double&&c.Poll(64+gap+quick*2)==PetClickResult462.None,"double exactly once");cases+=6;
            for(int total=3;total<=24;total++){
                c.Clear();int five=0;
                for(int i=0;i<total;i++){
                    var r=Tap(c,i*114);
                    Verify(r==PetClickResult462.None||r==PetClickResult462.Five,"no intermediate chat or double");
                    if(r==PetClickResult462.Five)five++;
                    Verify(c.Poll(i*114+52)==PetClickResult462.None,"no background dispatch in the burst");cases+=2;
                }
                var trailing=c.Poll(total*114+6000);
                Verify(total>=5?five==1&&trailing==PetClickResult462.None:five==0&&trailing==PetClickResult462.Three,"five owns full burst");
                Verify(Tap(c,total*114+7000)==PetClickResult462.None&&c.Poll(total*114+7000+25+gap)==PetClickResult462.Chat,"next separate burst works");cases+=3;
            }
            c.Clear();Tap(c,0);c.Down(100);c.Clear();
            Verify(c.Up(125)==PetClickResult462.None&&c.Poll(9999)==PetClickResult462.None,"cancel while held drops any pending single");cases++;
        }
        Verify(PetClick462.Release(false,true,false,false,50)==PetRelease462.Tap,"ordinary");
        Verify(PetClick462.Release(false,true,false,false,580)==PetRelease462.Hold,"pat");
        Verify(PetClick462.Release(false,true,true,false,80)==PetRelease462.Nose,"shift nose");
        Verify(PetClick462.Release(false,true,true,true,80)==PetRelease462.Paw,"shift paw");
        Verify(PetClick462.Release(true,true,true,true,700)==PetRelease462.Drag,"drags cannot fire clicks");
        Verify(PetClick462.Release(false,false,false,true,600)==PetRelease462.Cancel,"outside cannot fire clicks");cases+=6;
        for(int mask=0;mask<64;mask++){
            Verify(TapDeck462.Allowed((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0,(mask&16)!=0,(mask&32)!=0)==(mask==3),
                "manual guard "+mask);cases++;
        }
        for(int seed=0;seed<25;seed++){
            var deck=new TapDeck462(new Random(seed));
            foreach(bool five in new[]{false,true})for(int pet=0;pet<3;pet++){
                int last=-1,n=TapDeck462.Size(pet,five);Verify(n==(five?6:3),"authored story counts");cases++;
                for(int turn=0;turn<12;turn++){
                    var drawn=new HashSet<int>();
                    for(int i=0;i<n;i++){
                        var tile=deck.Next(pet,five);
                        Verify(tile.Prop!=last&&drawn.Add(tile.Prop)&&tile.Line.Length>8&&tile.Trick>=1&&tile.Trick<=34,"distinct stories and no back-to-back repeats");
                        last=tile.Prop;cases++;
                    }
                }
            }
        }
        return cases;
    }
}
}
#endif


// PetTouch462Checks
#if CHECK
namespace OwlStudio {
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

partial class Main {
    void DiagnosticTap462(double t){BeginPetPress462(t);EndPetPress462(PetRelease462.Tap,t+25);}
    void PetTouch462Checks(){
        int pure=PetClick462Checks.Run();
        Dismiss();Demo();opt=new Options();opt.Clamp();life=new LifePrefs{Reduced=true,Exploration=false,Pointer=false,LowPower=true};
        opt.TrickRate=0;
        string synthetic=Book.Key(today);int before=book.Rows.Count;
        for(int pet=0;pet<3;pet++){
            opt.PetType=pet;
            life.Profiles[pet].Dislikes=Enumerable.Range(1,34).ToArray();
            Draw();Pixels(root,1120,862,1);
            Must(petHit462!=null&&bird!=null&&lifeHeader!=null,"actual avatar visible");
            petClicks462=new PetClick462(500);
            DiagnosticTap462(1000);
            DrainPetClicks462(1524);
            Must(pane==null&&petMoment462==null,"no premature chat");
            DrainPetClicks462(1525);Pixels(root,1120,862,1);
            Must(pane!=null&&petMoment462==null,"one tap opens chat");
            Dismiss();
            DiagnosticTap462(2100);DiagnosticTap462(2225);DrainPetClicks462(2659);
            Must(pane==null&&petStory462==null,"double waits before showing");
            DrainPetClicks462(2660);
            Must(pane==null&&petMoment462==bird&&petStory462.Prop<9&&petMomentStill462&&lifeCaption!=null,"direct double shows a static scene with automatic actions disabled");
            var tile=petStory462;
            var rest=Pixels(bird,(int)bird.Width,(int)bird.Height,1);
            ShowPetMomentFrame462(3200);
            Must(rest.SequenceEqual(Pixels(bird,(int)bird.Width,(int)bird.Height,1)),"reduced motion is visually static");
            ShowPetMomentFrame462(7000);
            Must(petMoment462==null&&lifeCaption==null&&bird.Trick==0&&!bird.Angry,"scene cleanup");
            for(int streak=0;streak<7;streak++){
                double start=9000+streak*6000;
                for(int i=0;i<4;i++){
                    DiagnosticTap462(start+i*85);DrainPetClicks462(start+i*85+44);
                    Must(pane==null&&petStory462==null,"no double during five");
                }
                int prev=testWalks48;
                for(int i=4;i<10;i++)DiagnosticTap462(start+i*85);
                DrainPetClicks462(start+1500);
                Must(testWalks48==prev+1&&pane==null&&petStory462==null,"five and ten share one walk");
                start+=2000;
                for(int i=0;i<3;i++)DiagnosticTap462(start+i*85);
                DrainPetClicks462(start+650);
                Must(petMoment462==bird&&petStory462.Prop>=9&&petMomentStill462&&tile.Line!=petStory462.Line,"three has a distinct static expression");
                tile=petStory462;
                Pixels(bird,(int)bird.Width,(int)bird.Height,1);
                DrainPetClicks462(start+1000);
                Must(petStory462==tile&&pane==null,"tail cannot win a second time");
                ShowPetMomentFrame462(start+5000);
            }
            life.Reduced=false;
            double regular=60000;
            DiagnosticTap462(regular);DiagnosticTap462(regular+100);DrainPetClicks462(regular+600);
            Must(petMoment462==bird&&petStory462.Prop<9&&!petMomentStill462,"normal double starts animated scene");
            ShowPetMomentFrame462(regular+1350);var pose1=Pixels(bird,(int)bird.Width,(int)bird.Height,1);
            ShowPetMomentFrame462(regular+3000);var pose2=Pixels(bird,(int)bird.Width,(int)bird.Height,1);
            Must(!pose1.SequenceEqual(pose2),"normal pose progresses");
            CancelPetInteraction462();life.Reduced=true;
            life.Dnd=true;DiagnosticTap462(67000);DiagnosticTap462(67100);DrainPetClicks462(67800);
            Must(petStory462==null&&lifeCaption==null&&pane==null,"DND suppresses surprise only");
            DiagnosticTap462(69000);DrainPetClicks462(69600);Must(pane!=null,"DND retains chat");
            Dismiss();life.Dnd=false;life.Presentation=true;
            for(int i=0;i<5;i++)DiagnosticTap462(71000+i*86);
            Must(petStory462==null&&lifeCaption==null&&pane==null,"presentation suppresses five");
            life.Presentation=false;
            DiagnosticTap462(73000);EndPetPress462(PetRelease462.Hold,73100);DrainPetClicks462(74100);
            Must(pane==null&&petStory462==null&&lifeCaption!=null,"hold keeps existing response and cancels prior tap");
            LifeClearCaption();
            DiagnosticTap462(75000);EndPetPress462(PetRelease462.Paw,75100);DrainPetClicks462(76100);
            Must(pane==null&&petStory462==null&&lifeCaption!=null,"Shift response remains separate");
            LifeClearCaption();
            DiagnosticTap462(77000);EndPetPress462(PetRelease462.Drag,77100,new Point(150,150));DrainPetClicks462(78100);
            Must(pane==null&&petStory462==null&&book.Rows.Count==before&&Book.Key(today)==synthetic,"drag classification neither schedules click nor touches agenda");
        }
        LifeActionPanel();Pixels(root,1120,862,1);
        var labels=TextIn(pane);
        Must(labels.Contains("双击是惊喜")&&labels.Contains("五连")&&!labels.Contains("第五星"),"no hidden pattern in settings");
        Hub();Pixels(root,1120,862,1);
        labels=TextIn(pane);
        Must(labels.Contains("双击看小惊喜")&&labels.Contains("五连"),"no obsolete or hidden patterns in settings home");
        Dismiss();Must(petClickTimer462==null&&petMomentTimer462==null,"no idle gesture timers");
        Console.WriteLine("PASS "+pure+" pure clock/selection cases and WPF avatar click-route, 3 companions across DND, quiet and motion modes.");
    }
}
}
#endif


// RoamChecks
#if CHECK
namespace OwlStudio {
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using System.Linq;
using System.Collections.Generic;

partial class Main {
    static string TextIn(DependencyObject el){
        if(el is TextBlock)return ((TextBlock)el).Text+"\n";
        var label="";
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(el);i++)label+=TextIn(VisualTreeHelper.GetChild(el,i));
        return label;
    }
    void RoamChecks(){
        Dismiss();history.Clear();proposal=null;opt=new Options();opt.Clamp();Demo();ResetScroll();
        opt.PetType=1;opt.HamAccessory=11;
        Chat();Render("ham-chat",1120,684);
        var labels=TextIn(root);
        Must(labels.Contains("我是团子")&&labels.Contains("团子  ·  日程助手")&&!labels.Contains("小咕"),"chat identity");
        Must(Answer("团子走一圈").Contains("哒哒")&&Answer("你叫什么").Contains("团子"),"walk command");
        Must(Answer("身体换成蓝色").Contains("蓝色")&&opt.HamParts[0]!=null&&opt.Parts[0]==null,"color isolation");
        Answer("换成虎纹金熊");Must(opt.PetType==1&&opt.HamSkin==0,"ham coat");
        Wardrobe();Render("ham-outfit",1120,820);
        Must(TextIn(pane).Contains("让团子走一圈")&&!TextIn(pane).Contains("飞一圈"),"walk button");
        Hub();Pixels(root,1120,800,1);Must(!TextIn(root).Contains("小咕")&&TextIn(root).Contains("GPT 的建议"),"hub labels");
        RestSettings();Pixels(root,1120,800,1);Must(!TextIn(root).Contains("小咕"),"ham break labels");
        Must(Enumerable.Range(0,72).All(k=>!TipText(k).Contains("小咕")),"ham rest");
        Answer("换成小咕");Chat();Pixels(root,1120,800,1);
        Must(TextIn(root).Contains("我是小咕")&&Answer("飞一圈").Contains("咕咕")&&Enumerable.Range(0,72).All(k=>!TipText(k).Contains("团子")),"owl chat");
        Wardrobe();Pixels(root,1120,800,1);Must(TextIn(pane).Contains("让小咕飞一圈"),"owl button");
        Answer("换成小墨");Chat();Pixels(root,1120,800,1);
        Must(TextIn(root).Contains("我是墨豆")&&Answer("跑一圈").Contains("哒哒")&&Enumerable.Range(0,72).All(k=>!TipText(k).Contains("团子")&&!TipText(k).Contains("小咕")),"mouse chat");
        Wardrobe();Pixels(root,1120,800,1);Must(TextIn(pane).Contains("让墨豆跑一圈"),"run button");
        Answer("换回团子");Dismiss();Render("route-home",1120,684);
        var cells=CellSpots(78);
        Must(cells.Count>=2&&cells.All(q=>q.X>=0&&q.X<viewW&&q.Y<=viewH),"visible spots");
        var home=new Point(56,95);var rect=new Rect(45,80,1030,550);var icons=new List<Point>{new Point(82,540)};
        var targets=new HashSet<Point>();
        foreach(int type in new[]{0,1,2}){
            opt.PetType=type;
            for(int i=0;i<60;i++){
                opt.TwoStops=i%3==0;
                var path=Route(home,cells,i%2==0?icons:new List<Point>(),rect,78,true);
                Must(path.Count==(opt.TwoStops?3:2)&&path.Last().B==home,"visits");
                if(i%2==0)Must(path[0].B==icons[0],"desktop stop");
                targets.Add(path[0].B);
                var pet=TravelingBird(78);
                double duration=path.Sum(x=>x.Wait+x.Seconds);
                for(double sec=0;sec<duration;sec+=.04)Must(rect.Contains(Place(pet,path,rect,sec)),"outside route");
                Must(Place(pet,path,rect,duration+1)==home,"return");
                if(i<12){
                    pet.Dress=Closet.Read(null,i);
                    for(double sec=.1;sec<path[0].Seconds+path[0].Wait;sec+=.24){
                        Place(pet,path,rect,sec);Pixels(pet,146,102,1);
                    }
                }
            }
        }
        Must(targets.Count>3,"random targets");
        Console.WriteLine("PASS 3 identities, 72 prompts each, 180 bounded routes, icon fallback and animated outfits");
        opt.TwoStops=true;opt.PetType=1;
        Suggestions();Render("gpt-tips",1120,790);
        Must(MissingReviews().Count()==3&&FocusItems().First().Time=="09:00","check-in and focus");
        SetFocus("读书");Must(Focusing&&!TimeForRest(today.AddHours(10)),"focus quiet");
        focusEnd=DateTime.Now.AddSeconds(-1);FocusTick();Must(!Focusing&&FocusItems().Count==3,"focus finish");
        Dismiss();opt.PetType=1;opt.VisitIcons=false;opt.RoamMinutes=9;
        Store.Save(store.ConfigFile,opt);var after=Store.Read<Options>(store.ConfigFile);
        Must(!after.VisitIcons&&after.PetType==1&&after.RoamMinutes==9,"motion persistence");
        Console.WriteLine("PASS suggestions, focus, per-pet preferences");
        // Exercise the actual WPF host off-screen without showing a window.
        var testRoute=Route(home,cells,icons,rect,78,true);
        ShowTraveler(78,1,testRoute,rect);
        Must(OnTrip&&bird.Opacity==0,"hide header pet");
        Recall();Must(!OnTrip&&bird.Opacity==1,"recall");
        Console.WriteLine("PASS native roaming host and recall");
        AnimationSample();
    }
    // Use a per-frame palette built from the rendered pixels so solid fills stay crisp.
    static void GifFrame(BinaryWriter file,BitmapSource image){
        int w=image.PixelWidth,h=image.PixelHeight;
        file.Write(new byte[]{33,249,4,4,5,0,0,0,44,0,0,0,0});
        file.Write((ushort)w);file.Write((ushort)h);file.Write((byte)135);
        var pixels=new int[w*h];image.CopyPixels(pixels,w*4,0);
        var histogram=new Dictionary<int,int>();
        foreach(int c in pixels){int n;histogram.TryGetValue(c,out n);histogram[c]=n+1;}
        var frequent=histogram.OrderByDescending(x=>x.Value).Take(256).Select(x=>x.Key).ToArray();
        var colors=frequent.Select(c=>Color.FromRgb((byte)(c>>16),(byte)(c>>8),(byte)c)).ToList();
        var indices=new Dictionary<int,byte>();
        foreach(int c in histogram.Keys){
            int best=int.MaxValue;
            for(int i=0;i<colors.Count;i++){
                var p=colors[i];
                int r=p.R-((c>>16)&255),g=p.G-((c>>8)&255),b=p.B-(c&255);
                int distance=r*r+g*g+b*b;
                if(distance<best){best=distance;indices[c]=(byte)i;if(best==0)break;}
            }
        }
        for(int i=0;i<256;i++){
            Color color=i<colors.Count?colors[i]:Colors.Black;
            file.Write(color.R);file.Write(color.G);file.Write(color.B);
        }
        byte[] data=new byte[w*h];
        for(int i=0;i<data.Length;i++)data[i]=indices[pixels[i]];
        file.Write((byte)8);
        var lookup=new Dictionary<int,int>();var packed=new List<byte>();
        int bits=9,next=258,amount=0,stream=0;
        Action<int> write=n=>{
            stream|=n<<amount;amount+=bits;
            while(amount>=8){packed.Add((byte)stream);stream>>=8;amount-=8;}
        };
        write(256);
        int current=data[0];
        for(int i=1;i<data.Length;i++){
            int key=(current<<8)|data[i],match;
            if(lookup.TryGetValue(key,out match)){current=match;continue;}
            write(current);
            if(next==(1<<bits)&&bits<12)bits++;
            if(next<4096)lookup.Add(key,next++);
            else{write(256);lookup.Clear();next=258;bits=9;}
            current=data[i];
        }
        write(current);
        if(next==(1<<bits)&&bits<12)bits++;
        write(257);if(amount>0)packed.Add((byte)stream);
        var bytes=packed.ToArray();
        for(int i=0;i<bytes.Length;i+=255){
            int n=Math.Min(255,bytes.Length-i);file.Write((byte)n);file.Write(bytes,i,n);
        }
        file.Write((byte)0);
    }
    void AnimationSample(){
        const int w=600,h=324;
        var stage=new Canvas{Width=w,Height=h,Background=Brush("#151B30")};
        var scene=Box(null,"#1E2845",12);scene.Height=145;scene.Width=w;stage.Children.Add(scene);
        for(int row=0;row<2;row++){
            var floor=Box(null,"#3A4766",3);floor.Width=552;floor.Height=2;
            stage.Children.Add(floor);Canvas.SetLeft(floor,24);Canvas.SetTop(floor,143+row*146);
        }
        var pets=new Bird[2];
        for(int row=0;row<2;row++){
            opt.PetType=1-row;opt.Outfit=3;opt.HamAccessory=10;
            pets[row]=TravelingBird(106);stage.Children.Add(pets[row]);
            var label=T(row==0?"团子   ·   散步与嗅闻":"小咕   ·   飞行与轻啄","#DDE4FF",14,true);
            stage.Children.Add(label);Canvas.SetLeft(label,24);Canvas.SetTop(label,12+row*150);
        }
        using(var output=new BinaryWriter(File.Create("partners.gif"))){
        output.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));
        output.Write((ushort)w);output.Write((ushort)h);output.Write(new byte[]{112,0,0,33,255,11});
        output.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));
        output.Write(new byte[]{3,1,0,0,0});
        var box=new Rect(65,105,470,200);
        for(int i=0;i<120;i++){
            double time=i*.05;
            for(int row=0;row<2;row++){
                var pet=pets[row];
                Point start=new Point(98,142+row*146),end=new Point(497,142+row*146);
                var path=new List<Leg>{new Leg{A=start,B=end,Seconds=2,Wait=2,Heading=1,Bend=0},
                                       new Leg{A=end,B=start,Seconds=2,Heading=-1,Bend=0}};
                Point pos=Place(pet,path,box,time);
                Canvas.SetLeft(pet,pos.X-pet.Width*.5);Canvas.SetTop(pet,pos.Y-106.0*120/104);
            }
            stage.Measure(new Size(w,h));stage.Arrange(new Rect(0,0,w,h));stage.UpdateLayout();
            var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
            bmp.Render(stage);bmp.Freeze();
            GifFrame(output,bmp);
            if(i==19||i==47||i==76)File.WriteAllBytes("pose"+i+".png",Pixels(stage,w,h,1));
        }
        output.Write((byte)59);
        }
        using(var input=File.OpenRead("partners.gif")){
            var gif=new GifBitmapDecoder(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
            Must(gif.Frames.Count==120,"animation count");
            Must(gif.Frames.All(f=>Convert.ToInt32(((BitmapMetadata)f.Metadata).GetQuery("/grctlext/Delay"))==5),"frame duration");
            Console.WriteLine("PASS 120 motion frames, 50ms each");
        }
    }
}
}
#endif


// Visit462Checks
#if CHECK || VISIT462_LOGIC_CHECK
namespace OwlStudio {
using System;
using System.Linq;
#if CHECK
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
public static class Visit462LogicChecks {
    public static int Run(){
        int checks=0;
        Action<bool,string> need=(ok,where)=>{if(!ok)throw new Exception("Visit462 "+where);checks++;};
        var all=Visit46Director.Scenes(0,1).Concat(Visit46Director.Scenes(0,2)).Concat(Visit46Director.Scenes(1,2))
            .Concat(Visit46Director.Scenes(0,-1)).ToArray();
        need(all.Length==23&&all.Select(x=>x.Mode).Distinct().Count()==15,"catalogue");
        foreach(var s in all){
            var still=Visit46Director.Compose(s,286,62,52,Visit46Director.StillProgress(s));
            need(still.Actors.All(x=>x.Opacity>.99)&&(still.PropAlpha>.01||still.Accent>.01||still.Actors.Any(x=>x.Reach>.02||Math.Abs(x.Stretch)>.02||x.Wing>.02)),
                s.Title+" readable still moment");
            foreach(double width in new[]{211.0,232,286}){
                double height=width<220?37:62,side=Math.Min(height-10,width/4.8);
                bool sight=false,response=false;int contactFrames=0;
                int ownerMask=0,contactMask=0;
                for(int k=0;k<=240;k++){
                    double f=k/240.0;
                    var beat=Visit46Director.Compose(s,width,height,side,f);
                    for(int i=0;i<beat.Actors.Length;i++){
                        var q=beat.Actors[i];
                        need(q.X>=.5*side-1e-7&&q.X<=width-.5*side+1e-7&&q.Y>=0&&q.Y+side<=height+.001&&q.Opacity>=0&&q.Opacity<=1,s.Title+" avatar bounds");
                        if(i>0)need(q.X-beat.Actors[i-1].X>=.93*side-.0001,s.Title+" no body overlap");
                        if(q.Reach>0)need(Math.Abs(q.HandX-q.X)<=side*.5801&&q.HandY>=q.Y&&q.HandY<=q.Y+side,s.Title+" reach is anatomically bounded");
                        if(f>.25&&f<.75&&Math.Abs(q.Facing)>.15&&Math.Abs(q.FocusX-q.X)>.1)sight=true;
                        response|=q.Blink>.53||q.Stretch>.05||q.Nod>.2||q.Reach>.45;
                    }
                    need(beat.PropX>=0&&beat.PropX<=width&&beat.PropY>=0&&beat.PropY<=height&&beat.PropAlpha>=0&&beat.PropAlpha<=1,s.Title+" prop bounds");
                    if(k==0||k==240)need(beat.Actors.All(x=>x.Opacity==0)&&beat.PropAlpha==0,s.Title+" arrival/departure boundaries");
                    if(beat.Owner>=0)ownerMask|=1<<beat.Owner;
                    if(beat.ContactA>=0){
                        contactFrames++;contactMask|=1<<Math.Min(beat.ContactA,beat.ContactB);
                        var a=beat.Actors[beat.ContactA];var b=beat.Actors[beat.ContactB];
                        need(Math.Abs(a.HandX-b.HandX)<side*.029&&Math.Abs(a.HandY-b.HandY)<side*.029&&a.Hand==-b.Hand,s.Title+" wrists converge on physical contact");
                        if(s.Mode==Visit46Director.Gift||s.Mode==Visit46Director.Relay)
                            need(Math.Abs(a.HandX-beat.PropX)<side*.035&&Math.Abs(a.HandY-beat.PropY)<side*.035,s.Title+" prop held in paws at handoff");
                    }
                }
                need(sight&&response,s.Title+" both directed attention and visible reaction");
                if(s.Mode==Visit46Director.Gift||s.Mode==Visit46Director.Relay)
                    need(contactFrames>=4&&ownerMask==(1<<s.Pets.Length)-1,s.Title+" genuine multi-owner prop");
                if(s.Mode==Visit46Director.Relay&&s.Pets.Length==3||s.Mode==Visit46Director.Tap)
                    need(contactMask==3,s.Title+" both neighbor exchanges");
            }
        }
        Console.WriteLine("PASS Visit462: "+checks+" assertions, all 23 scenes / 15 types, body and wrist bounds, owner changes, quiet frame and loop boundaries.");
        return checks;
    }
}
#if CHECK
partial class Main {
    void Visit462Checks(){
        Visit462LogicChecks.Run();
        Dismiss();Demo();opt=new Options();opt.Clamp();life=new LifePrefs();
        var cases=new[]{Visit46Director.Pick(1,2,0),Visit46Director.Pick(1,2,1),Visit46Director.Pick(0,-1,1),Visit46Director.Pick(0,-1,4),Visit46Director.Pick(0,-1,6)};
        foreach(var q in cases)foreach(int width in new[]{211,286}){
            const int h=62;
            double side=VisitSide(width,h);
            var stage=new Canvas{Width=width,Height=h,ClipToBounds=true};
            var pets=q.Pets.Select(x=>MakeBirdFor(x,side)).ToArray();
            foreach(var b in pets)stage.Children.Add(b);
            var ink=new LifeVisitCanvas{Script=q,Colors=pets.Select(x=>x.Palette).ToArray(),Width=width,Height=h};
            stage.Children.Add(ink);
            Action<double,bool> set=(f,still)=>{
                ink.Beat=Visit46Director.Compose(q,width,h,side,f);
                for(int i=0;i<pets.Length;i++){
                    var a=ink.Beat.Actors[i];Canvas.SetLeft(pets[i],a.X-side*.5);Canvas.SetTop(pets[i],a.Y);
                    pets[i].Opacity=a.Opacity;pets[i].VisitPose462(a,10*f,still);
                }
                ink.InvalidateVisual();
            };
            double stable=Visit46Director.StillProgress(q);
            set(stable,true);var a0=Pixels(stage,width,h,1.5);
            set(stable,true);var a1=Pixels(stage,width,h,1.5);
            set(.70,false);var a2=Pixels(stage,width,h,1.5);
            Must(a0.SequenceEqual(a1)&&!a0.SequenceEqual(a2),"still and moving WPF visit "+q.Title);
        }
        life.Dnd=true;
        Must(!LifeTryHiddenVisit462(1)&&!LifeVisiting,"hidden visit honors DND");
        life.Dnd=false;
        Console.WriteLine("PASS production WPF visit compositor, static snapshots, DND and HiDPI.");
    }
}
#endif
}
#endif
