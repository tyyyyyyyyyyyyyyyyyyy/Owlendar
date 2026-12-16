// Life46Checks
#if CHECK
namespace OwlStudio {
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

partial class Main {
    void Life46Checks(){
        LifeLogic46Checks.Run();Dismiss();Demo();opt=new Options();opt.Clamp();life=new LifePrefs();
        life.Profiles[1].Nickname="芝麻";life.Profiles[2].Nickname="墨小豆";
        Must(Answer("换成团子").Contains("芝麻")&&opt.PetType==1,"old alias switches to nickname");
        Must(Answer("换成墨小豆").Contains("墨小豆")&&opt.PetType==2,"new alias");
        Must(Answer("换成C57").Contains("墨小豆")&&Answer("你是谁").Contains("墨小豆"),"old C57 and nickname query");
        Must(Enumerable.Range(48,6).All(i=>TipText(i).StartsWith("墨小豆")),"nickname carries into all personalized mouse rest copy");
        Must(Visit46Director.Scenes(0,1).All(q=>!q.Title.Contains("团子")),"visit titles leave names to current profiles");
        var old=opt.PetType;
        opt.MouseLook=new[]{21,37,0,0,0,0};opt.HamLook=new[]{6,15,0,0,7,29};
        var h=MakeBirdFor(1,84);var m=MakeBirdFor(2,84);var o=MakeBirdFor(0,84);
        Must(opt.PetType==old&&h.Dress[0]==6&&m.Dress[0]==21&&o.Coat==-1&&m.Coat>=12,"construct other companion without profile change");
        Dismiss();Draw();LifeCenter();Render("Owlendar-4.6-伙伴生活",1120,862,1.5);
        string labels=TextIn(pane);
        Must(new[]{"伙伴生活","伙伴档案","穿搭与衣柜","动作与漫游","伙伴串门","时间与天气","科研陪伴","伙伴纪念册","勿扰与性能","GPT 的惊喜建议"}.All(labels.Contains),"settings landing-page destinations");
        LifeProfilePanel();Pixels(root,760,520,1.5);Must(TextIn(pane).Contains("返回伙伴生活"),"profile compact HiDPI return");
        LifeVisitsPanel();Pixels(root,800,562,1.5);Must(TextIn(pane).Contains("允许自动三伙伴串门"),"compact visits controls");
        LifeSurprisePanel();Pixels(root,1120,862,1);Must(SurpriseNames46.All(TextIn(pane).Contains),"five individually toggled surprises");
        LifeQuietPanel();Pixels(root,1120,862,1);Must(TextIn(pane).Contains("这些开关只管伙伴表演"),"gentle plan independence text");
        life.Dnd=true;Must(!LifeVisualAllowed(true)&&PlanCardWidth==344&&RestCardWidth==326,"visual mute independent reminder geometry");
        life.Dnd=false;WindowState=WindowState.Minimized;Must(!LifeVisualAllowed(true),"minimized visual gate");WindowState=WindowState.Normal;
        Dismiss();Draw();
        LifeEndVisit();LifeEndCompanionVisuals();
        Must(!LifeVisiting&&lifeVisitTimer==null&&lifeExploreTimer==null&&lifeCaptionTimer==null,"no orphan timers");
        Console.WriteLine("PASS WPF life center, profiles, independent appearance, compact views, DND and release.");
        LifeArt46Checks();
    }
}
}
#endif


// LifeArt46Checks
#if CHECK
namespace OwlStudio {
using System;
using System.Linq;
using System.Windows;
using System.Web.Script.Serialization;

partial class Main {
    void LifeArt46Checks(){
        Dismiss();Demo();opt=new Options();opt.Clamp();life=new LifePrefs();today=new DateTime(2027,3,11);
        var serializer=new JavaScriptSerializer();
        var old=serializer.Deserialize<Favorite>("{\"Name\":\"旧套装\",\"Id\":\"one\",\"Layers\":[21,2,0,0,0,50],\"Tints\":[null,null,null,null,null,\"#42ADCE\"]}");
        var actualLoad=new WardrobeCollection();actualLoad.Owl.Add(old);actualLoad.Validate();
        var frozen=Favorite.Snapshot(old.Layers,old.Tints,old.Auras);
        Must(frozen.Same(old)&&frozen.Auras[0].Effect==-50&&frozen.Auras[0].Color=="#42ADCE","classic into 4.6 via native migration");
        var corrupt=LifeAuraStyle.Pair(new[]{new LifeAuraStyle{Effect=-101},new LifeAuraStyle{Effect=17,Speed=-1,Particles=500,Color="bad"}});
        Must(corrupt[0].Effect==0&&corrupt[1].Color==""&&corrupt[1].Particles==8&&corrupt[1].Speed==0,"aura input bounds");
        var options=new[]{new LifeAuraStyle{Effect=2,Particles=3,Range=85},new LifeAuraStyle{Effect=17,Foreground=true,Opacity=65,Color="#67D0CB"}};
        var pair=Favorite.Snapshot(old.Layers,old.Tints,options);
        var roundtrip=serializer.Deserialize<Favorite>(serializer.Serialize(pair));
        Must(pair.Same(roundtrip)&&pair.Layers[5]==0&&pair.Layers[0]==21,"double aura and original jacket");
        options[1].Color="#FFFFFF";roundtrip.Auras[0].Range=100;
        Must(!pair.Same(roundtrip)&&pair.Auras[1].Color=="#67D0CB","no shared style references");
        for(int pet=0;pet<3;pet++){
            opt.PetType=pet;ApplyStyle(pet,pair);var avatar=MakeBird(134);
            Must(avatar.Aura46Count==2&&CurrentStyle().Same(pair)&&LifeAurasFor(pet,true)==null,"independent and festival-safe double aura");
            Must(AllTricks().Length==34&&AllTricks().Distinct().Count()==34,"34 names for every pet");
            for(int k=1;k<=TrickCount;k++){
                avatar.Perform(k,.37);var before=Pixels(avatar,134,134,1);
                avatar.Perform(k,.61);var after=Pixels(avatar,134,134,1);
                Must(!before.SequenceEqual(after),"movement "+pet+" / "+k);
                avatar.Perform(0,0);Must(avatar.Trick==0&&!avatar.Animated,"clear movement "+k);
            }
            foreach(int id in Enumerable.Range(1,20).Concat(Closet.Items[5].Select(x=>-x))){
                avatar.Aura46=new[]{new LifeAuraStyle{Effect=id,Particles=8,Foreground=true,Range=115,Color="#679CB8"},
                    new LifeAuraStyle{Effect=id==20?3:20,Particles=3}};
                avatar.LifeTime46(1.2);avatar.Perform(34,.42);
                Must(Pixels(avatar,134,134,1).Length>0,"aura "+pet+" / "+id);
            }
            avatar.LifeLoop46(34,1.2,1);Must(avatar.Trick==34,"focus");
            avatar.LifeLoop46(34,1.3,0);Must(avatar.Trick==0,"focus reset");
            var avoid=life.Profiles[pet];avoid.Dislikes=Enumerable.Range(1,33).ToArray();
            Must(PickTrick()==34&&PickTrick()==34,"one-action bag");
            avoid.Dislikes=Enumerable.Range(1,34).ToArray();Must(PickTrick()==0,"all disabled");
            avoid.Dislikes=new int[0];
        }
        closetTab=6;Wardrobe();Pixels(root,760,512,1.5);
        Must(TextIn(pane).Contains("双层氛围")&&TextIn(pane).Contains("返回伙伴生活"),"aura controls and return");
        Dismiss();Console.WriteLine("PASS 102 rendered actions, 114 paired effect cases, classic migration, deep copy, focus reset, preference exclusions.");
    }
}
}
#endif


// LifeLogic46Checks
#if CHECK || LIFE_LOGIC_CHECK
namespace OwlStudio {
using System;
using System.IO;
using System.Linq;

public static class LifeLogic46Checks {
    static int count;
    static void Good(bool ok,string what){if(!ok)throw new Exception("Life46: "+what);count++;}
    public static int Run(){
        count=0;var p=new LifePrefs();
        Good(p.Name(2)=="墨豆"&&p.Who("C57")==2&&p.Who("小墨")==2&&p.Who("团子")==1&&p.Who("小咕")==0,"canonical and old aliases");
        p.Profiles[1].Nickname="瓜瓜";Good(p.Name(1)=="瓜瓜"&&p.Who("瓜瓜")==1&&p.Who("团子")==1,"nickname overrides just display");
        Good(!p.ValidName(2,"团子")&&!p.ValidName(0,"瓜瓜")&&!p.ValidName(1,"a\nb"),"conflicts and control characters");
        string birthday;Good(LifePrefs.TryBirthday("02-29",out birthday)&&birthday=="02-29"&&!LifePrefs.TryBirthday("02-30",out birthday),"valid calendar date only");
        Good(LifePrefs.RotationKey(new DateTime(2026,12,13),2)=="2026-12-07"&&LifePrefs.RotationKey(new DateTime(2026,12,14),2)=="2026-12-14","week keys, Monday boundary");
        Good(LifePrefs.RotationKey(new DateTime(2026,12,14,23,59,59),1)=="2026-12-14"&&LifePrefs.RotationKey(new DateTime(2026,12,15),1)=="2026-12-15","local day rotation");
        for(int q=0;q<3;q++)Good(LifePrefs.NextPet(q,0)!=q&&LifePrefs.NextPet(q,1)!=q&&LifePrefs.NextPet(q,0)!=LifePrefs.NextPet(q,1),"alternate pet choices "+q);
        p.Profiles[2].Dislikes=new[]{4,6,6,91};p.Profiles[2].Likes=new[]{4,15,91};
        p.VisitMinutes=2;p.VisitSeconds=120;p.SurpriseMask=117;
        p.Validate(34);
        Good(p.VisitMinutes==10&&p.VisitSeconds==32&&p.SurpriseMask==(117&31),"persistent assertions clamp inputs without touching old options");
        Good(p.ActionPool(2,34).Length==32&&!p.ActionPool(2,34).Contains(4)&&p.Profiles[2].Likes.SequenceEqual(new[]{15}),"sound independent action filters");
        Good(p.ActionPool(0,34).Length==34,"do not mix pet preferences");
        var day=new DateTime(2026,12,14);
        Good(!Visit46Director.ShouldFinish(2.2,12,true)&&!Visit46Director.ShouldFinish(11.99,12,true)
            &&Visit46Director.ShouldFinish(12,12,true)&&Visit46Director.ShouldFinish(1,12,false),
            "visits honor full configured duration unless explicitly suppressed");
        foreach(int nominal in new[]{0,1,2})foreach(int alternate in new[]{0,1,2,-1}){
            if(nominal==alternate)continue;
            var scenes=Visit46Director.Scenes(nominal,alternate);
            Good(scenes.Length>=5&&scenes.All(s=>s.Pets.Contains(nominal)&&s.Actions.Length==s.Pets.Length&&s.Actions.All(k=>k>=1&&k<=34)),"complete scenes "+nominal+"/"+alternate);
            foreach(var scene in scenes){
                foreach(double width in new[]{211.0,232,286}){
                    double height=width<220?37:62,side=Math.Min(height-10,width/4.9);
                    for(int k=0;k<=100;k++){
                        double f=k*.01;
                        var frames=Enumerable.Range(0,scene.Pets.Length).Select(i=>Visit46Director.Frame(scene,i,width,height,side,f)).ToArray();
                        Good(frames.All(x=>x.X-side*.5>=-0.001&&x.X+side*.5<=width+.001&&x.Y>=0&&x.Y+side<=height+.001&&x.Opacity>=0&&x.Opacity<=1),"bounded viewports");
                        Good(frames.Zip(frames.Skip(1),(a,b)=>b.X-a.X).All(gap=>gap>=side*.93),"no actor cycles overlap");
                        var prop=Visit46Director.PropFrame(scene,width,height,side,f);
                        Good(prop.X>=0&&prop.X<=width&&prop.Y>=0&&prop.Y<=height&&prop.Opacity>=0&&prop.Opacity<=1,"bounded handoff");
                        if(k==0||k==100)Good(frames.All(q=>q.Opacity<.01),"fade and cleanup at both ends");
                    }
                }
            }
        }
        string sandbox=Path.Combine(Path.GetTempPath(),"owl46-logic-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(sandbox);
        try{
            File.WriteAllText(Path.Combine(sandbox,"appearance.json"),"synthetic appearance");
            File.WriteAllText(Path.Combine(sandbox,"outfits.json"),"synthetic outfit");
            File.WriteAllText(Path.Combine(sandbox,"library-path.json"),"synthetic path");
            File.WriteAllText(Path.Combine(sandbox,"delivery.json"),"not opened");
            File.WriteAllText(Path.Combine(sandbox,"agenda.json"),"not opened");
            File.WriteAllText(Path.Combine(sandbox,"conversation.json"),"not opened");
            Good(LifeUpgrade46.Backup(sandbox),"automatic configuration backup");
            string dest=Path.Combine(sandbox,"backup-before-4.9");
            Good(Directory.GetFiles(dest).Select(Path.GetFileName).OrderBy(x=>x).SequenceEqual(new[]{
                "appearance.json","backup-complete.txt","library-path.json","outfits.json"}),"scoped allowlist, no private files copied");
            File.WriteAllText(Path.Combine(sandbox,"appearance.json"),"new after upgrade");
            Good(LifeUpgrade46.Backup(sandbox)&&File.ReadAllText(Path.Combine(dest,"appearance.json"))=="synthetic appearance","backup retained across repeated startup");
        }finally{Directory.Delete(sandbox,true);}
        Console.WriteLine("PASS Owlendar Life46: "+count+" assertions (script sweep, profile compatibility, local rotation and upgrade scope).");
        return count;
    }
}
}
#endif


// LifeMemory46Checks
#if CHECK
namespace OwlStudio {
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Row=System.Collections.Generic.Dictionary<string,object>;

internal static class MemoryProof46 {
    static void Need(bool ok,string s){if(!ok)throw new Exception("Memory46: "+s);}
    public static void Run(){
        var corpus=MemoryLines46.Catalog;
        Need(corpus.Count>=150&&corpus.Select(x=>x.Text).Distinct().Count()==corpus.Count&&
            corpus.Select(x=>x.Id).Distinct().Count()==corpus.Count,"unique authored lines and persistence IDs");
        Need(corpus.All(x=>!x.Text.Contains("团子")&&!x.Text.Contains("小咕")&&!x.Text.Contains("墨豆")&&
            x.Text.Length<=60&&x.Text.Count(c=>c=='！')<=1),"literal name or excessive length");
        int loops=0;
        var random=new Random(92811);
        foreach(var scene in MemoryLines46.Scenes)for(int pet=0;pet<3;pet++)for(int voice=0;voice<4;voice++){
            var shelf=new MemoryShelf46{Voice=voice};
            var pool=shelf.Eligible(scene,pet).ToArray();
            Need(pool.Length>=4&&pool.Any(x=>x.Pet==pet),"voice / personality coverage");
            string previous="";
            for(int cycle=0;cycle<5;cycle++){
                var drawn=new HashSet<string>();
                for(int i=0;i<pool.Length;i++){
                    var chosen=shelf.Next(scene,pet,random);
                    Need(pool.Contains(chosen)&&drawn.Add(chosen.Id)&&previous!=chosen.Id,"shuffle bag / cycle boundary");
                    previous=chosen.Id;
                }
            }
            foreach(var entry in pool)shelf.Mute(entry.Id);
            Need(shelf.Next(scene,pet,random)==null,"fully muted category has no fallback");
            shelf.Like(pool[0].Id);
            Need(shelf.Next(scene,pet,random)==pool[0]&&!shelf.Muted.Contains(pool[0].Id),"like after mute");
            shelf.Validate();loops++;
        }
        var state=new MemoryShelf46();
        Need(state.AddLine("research","{我}陪你喝杯茶。",2,1),"custom");
        Need(!state.AddLine("research","{我}陪你喝杯茶。",2,1)&&!state.AddLine("research",new string('a',61),2,1)&&
            !state.AddLine("research","a\nb",2,1)&&!state.AddLine("other","hello",2,1),"custom validation");
        string id=state.Own.Single().Id;state.Like(id);
        Need(state.Next("research",2,random).Say("雨点")=="雨点陪你喝杯茶。","favorite and nickname replacement");
        Need(!state.Eligible("research",1).Any(x=>x.Id==id),"wrong profile");
        state.Mute(id);Need(!state.Hearts.Contains(id)&&state.Muted.Contains(id),"mute removes favorite");
        state.RemoveLine(id);Need(state.Own.Count==0&&state.Muted.Count==0&&state.Last=="","delete");
        state.Lines=false;Need(state.Next("idle",1,random)==null,"master switch");
        var noon=new DateTime(2026,12,31,12,0,0);
        Need(MemoryBook46.Scene("idle",noon,false)=="noon"&&MemoryBook46.Scene("idle",noon.AddHours(8),true)=="open"&&
            MemoryBook46.Scene("idle",noon.AddHours(11),true)=="night"&&MemoryBook46.Scene("idle",noon.AddHours(-5),true)=="morning","temporal context");
        Console.WriteLine("PASS Memory46 "+corpus.Count+" distinct authored lines; "+loops+" pet/scene/voice pools x 5 cycles; favorites, mute, custom, context");

        state=new MemoryShelf46();
        var meet=noon.Date.AddDays(-365);
        string[] birth={"12-31","02-29","01-01"},met={MemoryBook46.Stamp(meet),"",""};
        Need(MemoryBook46.Calendar(state,noon,0,"12-31",birth,met,true),"first open");
        Need(state.Pages.Count(x=>x.Id.StartsWith("days."))==4&&state.Pages.Count(x=>x.Id.StartsWith("met."))==1&&
            state.Pages.Any(x=>x.Id=="birthday.2026")&&state.Pages.Any(x=>x.Id=="petday.0.2026"),"anniversaries and birthdays");
        Need(!MemoryBook46.Calendar(state,noon.AddHours(9),0,"12-31",birth,met,true),"same-day reopen");
        var january=noon.AddHours(12);
        MemoryBook46.Calendar(state,january,0,"",birth,met,false);
        Need(!state.Pages.Any(x=>x.Id.StartsWith("year.")),"no fake Jan 1 open on background tick");
        Need(MemoryBook46.Calendar(state,january,0,"",birth,met,true)&&!MemoryBook46.Calendar(state,january,0,"",birth,met,true),"year reopened exactly once");
        Need(!MemoryBook46.Calendar(state,noon,0,"12-31",birth,met,true),"clock rollback");
        var leap=new DateTime(2028,2,29);
        MemoryBook46.Calendar(state,leap,1,"",birth,met,true);
        Need(state.Pages.Count(x=>x.Id=="petday.1.2028")==1&&state.Pages.Count(x=>x.Id=="met.1")==1,"leap and profile switch");
        state.Album=false;Need(!MemoryBook46.Confirm(state,1,noon,"meeting")&&!MemoryBook46.Calendar(state,leap.AddYears(1),1,"",birth,met,true),"album off");
        state.Album=true;
        Need(!MemoryBook46.Confirm(state,0,noon,"cancel")&&MemoryBook46.Confirm(state,0,noon,"focus")&&
            !MemoryBook46.Confirm(state,2,noon,"focus")&&MemoryBook46.Confirm(state,1,noon,"meeting"),"explicit events only");
        Need(!MemoryBook46.RecordJournal(state,0,noon,new[]{"x","2027-12-01"},true)&&
             MemoryBook46.RecordJournal(state,0,noon,new[]{"2026-10-15","2026-10-10"},true)&&
             state.Pages.Single(x=>x.Id=="journal").Day=="2026-10-10","first verifiable journal");
        state.Validate();
        var observed=new MemoryShelf46();
        var empty=new[]{"","",""};
        MemoryBook46.Calendar(observed,noon,0,"",birth,met,true);
        MemoryBook46.Calendar(observed,noon.AddDays(1),0,"",birth,empty,true);
        Need(observed.Pages.Single(x=>x.Id=="met.0").Day==MemoryBook46.Stamp(noon),"clearing configured date preserves actual observation");
        Console.WriteLine("PASS Memory46 first meeting, calendar-day thresholds, birthday, leap day, sleep, year, rollback, restart dedupe, explicit events only");

        var target=new Book();var now=noon.Date;var series=Book.New("synthetic recurrence","#AABBCC");
        series["repeat"]=new Row{{"from","2026-12-30"},{"type","daily"}};
        series["studio_done"]="2026-12-29|2026-12-30|2026-12-31|2026-12-31|bad|2027-01-01";
        series["studio_skip"]="2026-12-30";target.Add(now,series);
        var pending=Book.New("synthetic pending","#AABBCC");target.Add(now,pending);
        var ledger=new MemoryShelf46();
        Need(MemoryLedger46.Check(target,ledger,0,now,true)&&ledger.High==1&&!ledger.Pages.Any(x=>x.Id=="full"),"future, skipped, invalid, duplicate, pre-origin excluded");
        pending["done"]=true;MemoryLedger46.Check(target,ledger,0,now,false);
        Need(ledger.High==2&&ledger.Pages.Any(x=>x.Id=="full"),"nonempty complete day");
        pending["done"]=false;MemoryLedger46.Check(target,ledger,0,now,false);
        pending["done"]=true;MemoryLedger46.Check(target,ledger,0,now,false);
        Need(ledger.High==2&&ledger.Pages.Count==2,"re-check is not new progress");
        for(int n=0;n<498;n++){var done=Book.New("synthetic","#AABBCC");done["done"]=true;target.Add(now,done);}
        MemoryLedger46.Check(target,ledger,0,now,false);
        Need(ledger.High==500&&ledger.Pages.Count(x=>x.Id.StartsWith("tasks."))==4&&
            !MemoryLedger46.Check(target,ledger,0,now,false),"10/50/100/500 thresholds once");
        ledger.Validate();
        var stress=new Book();var daily=Book.New("synthetic daily","#AABBCC");
        daily["repeat"]=new Row{{"from",Book.Key(now.AddDays(-30000))},{"type","daily"}};
        var dates=Enumerable.Range(0,30000).Select(i=>Book.Key(now.AddDays(-i))).ToArray();
        daily["studio_done"]=string.Join("|",dates);
        daily["studio_skip"]=string.Join("|",dates.Where((x,i)=>i%3==0));
        stress.Add(now,daily);
        var longShelf=new MemoryShelf46();
        Need(MemoryLedger46.Check(stress,longShelf,1,now,true)&&longShelf.High==20000,"30k stored dates / 10k skips");
        Console.WriteLine("PASS Memory46 ledger: actual checked occurrences, skipped / repeated / invalid dates, no duplicate credit, milestones through 500");
    }
}
#if !MEMORY_PURE
partial class Main {
    void Memory46Checks(){
        if(!testing)throw new InvalidOperationException("Use a synthetic test directory.");
        MemoryProof46.Run();
        var state=new MemoryShelf46();var now=DateTime.Today;
        var dates=new[]{"","",""};var rng=new Random(46);
        MemoryBook46.Calendar(state,now,0,"",dates,dates,true);
        state.AddLine("done","{我}的小星星。",-1,-1);
        var first=state.Next("done",1,rng);
        string file=Path.Combine(store.Root,"memory46-synthetic.json");Store.Save(file,state);
        var read=Store.Read<MemoryShelf46>(file);read.Validate();
        Must(read.Next("done",1,rng).Id!=first.Id&&!MemoryBook46.Calendar(read,now,0,"",dates,dates,true),"Memory46 shuffle / award persistence");
        memory46=state;memoryLoaded46=true;memoryReadOnly46=false;
        string[] testIds={"task","journal","focus","meeting","full","days.0.7","days.0.100","tasks.100","met.0"};
        foreach(var key in testIds){
            var item=new MemoryMark46{Id=key,Pet=0,Day=Book.Key(now)};
            var r=MemoryPrize46.For(key);
            for(int pet=0;pet<3;pet++){
                item.Pet=pet;
                if(r.Layer==5)Must(Memory46Style(pet,r).Auras.Any(a=>a.Effect==-r.Item&&a.Color==r.Dye),"Memory46 valid aura");
                else if(r.Layer>=0)Must(Memory46Style(pet,r).Layers[r.Layer]==r.Item,"Memory46 valid wardrobe ID");
                Must(Memory46Pixels(Memory46Letter(item)).Length>1000,"Memory46 raster letter");
            }
        }
        var dual=new[]{new LifeAuraStyle{Effect=3,Range=96},new LifeAuraStyle{Effect=-50,Foreground=true,Speed=65,Color="#FF00FF"}};
        var hat=Memory46Dress(new int[6],null,dual,MemoryPrize46.For("meeting"));
        Must(LifeAuraStyle.Equal(hat.Auras,dual)&&hat.Layers[1]==43,"Memory46 normal reward preserves both atmospheres");
        var sky=Memory46Dress(new int[6],null,dual,MemoryPrize46.For("days.1.100"));
        Must(sky.Auras[0].Matches(dual[0])&&sky.Auras[1].Effect==-50&&sky.Auras[1].Speed==65&&
             sky.Auras[1].Color=="#B096E3"&&dual[1].Color=="#FF00FF","Memory46 recolor only matching layer, no mutation");
        Memory46Settings();Must(Pixels(root,740,464,1.5).Length>1000,"Memory46 words small");
        Memory46Album();Must(Pixels(root,1120,684,2).Length>1000,"Memory46 album high DPI");
        memorySelected46=state.Pages.First();Memory46Card();Must(Pixels(root,740,464,1).Length>1000,"Memory46 card small");
        Dismiss();
        Console.WriteLine("PASS Memory46 WPF album, letter, 9 award types x 3 partners, settings, .NET Framework serializer");
    }
}
#endif
}
#endif
