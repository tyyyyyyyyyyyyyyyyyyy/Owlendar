using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    MemoryMark46 memorySelected46;
    int memorySection46,memorySheet46;
    void Memory46Album(){
        Memory46Load();
        if(!memoryReadOnly46&&lifeBackupReady&&memory46.Album){
            var now=DateTime.Now;
            bool changed=Memory46Calendar(now,false);
            changed|=Memory46Review(now);
            if(changed)Memory46Save();
        }
        var g=Open("伙伴纪念册",Memory46Album,false,438);
        int pet=opt.PetType;
        var head=new StackPanel{Margin=M(16,6,16,4)};
        var row=new DockPanel();
        Dock(row,Btn("","生日与相遇日",LifeProfilePanel,"在伙伴档案里设置",1,29,12),D.Right);
        row.Children.Add(new Border());Stack(head,row);
        var banner=new DockPanel();
        Dock(banner,MakeBirdFor(pet,62),D.Left,10);
        var summary=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        var met=memory46.Pages.FirstOrDefault(x=>x.Id=="met."+pet);DateTime start;
        string note="想来就来，不用每天签到。";
        if(met!=null&&MemoryBook46.Parse(met.Day,out start)&&start<=DateTime.Today){
            int days=(DateTime.Today-start).Days;
            note=days==0?"这是我们相遇的第一天。":"从 "+met.Day+" 到今天，一起走过 "+days+" 天。";
        }
        Stack(summary,T(NicknameFor(pet)+"的纪念册",p.Ink,16,true));
        Info(summary,note,3);banner.Children.Add(summary);Stack(head,Box(banner,p.Tint(p.Accent,.10),11,8),7);
        Memory46Pin(head);
        bool edit=Memory46Status(g);
        if(edit){
            Switch(g,"在本机记录新的纪念日",memory46.Album,v=>{
                memory46.Album=v;
                if(v){var now=DateTime.Now;Memory46Calendar(now,false);Memory46Review(now);}
                Memory46Save();Memory46Album();
            },2);
        }
        Info(g,memory46.Album?"只有纪念类型、日期和伙伴编号会记在这里。错过几天也没有关系，纪念不会清零。":"已暂停记入新纪念，旧卡片还在。重新开启时会核对已有的日程和总结。",6);
        Label(g,"翻一翻我们的故事",13);
        Stack(g,Choice(new[]{"全部","当前伙伴","可佩戴","信与合照"},memorySection46,i=>{
            memorySection46=i;memorySheet46=0;Memory46Album();
        }),5);
        var list=memory46.Pages.AsEnumerable().Reverse().Where(x=>{
            if(memorySection46==1)return x.Pet==pet;
            if(memorySection46==2)return MemoryPrize46.For(x.Id).Layer>=0;
            if(memorySection46==3)return MemoryPrize46.For(x.Id).Icon>=7;
            return true;
        }).OrderByDescending(x=>x.Day,StringComparer.Ordinal).ToList();
        int per=7,pages=Math.Max(1,(list.Count+per-1)/per);memorySheet46=Options.Limit(memorySheet46,0,pages-1);
        if(list.Count==0)Info(g,"这里还是一页空白。等故事发生，再慢慢添上。",12);
        if(pages>1){
            var pager=new DockPanel();
            if(memorySheet46>0)Dock(pager,Btn("prev","较新",()=>{memorySheet46--;Memory46Album();},"",1,29,12));
            if(memorySheet46+1<pages)Dock(pager,Btn("next","更早",()=>{memorySheet46++;Memory46Album();},"",1,29,12),D.Right);
            var n=T((memorySheet46+1)+"  /  "+pages,p.Sub,12,true);n.HorizontalAlignment=HorizontalAlignment.Center;
            pager.Children.Add(n);Stack(g,pager,8);
        }
        foreach(var item in list.Skip(memorySheet46*per).Take(per)){
            var page=item;var reward=MemoryPrize46.For(page.Id);
            var tile=new DockPanel();
            Dock(tile,new MemoryMedallion46(reward,55),D.Left,9);
            Dock(tile,Btn("next","",()=>{memorySelected46=page;Memory46Card();},"打开"+reward.Title+"纪念卡",4,29),D.Right,6);
            var body=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            Stack(body,T(reward.Title,p.Ink,14,true));
            var sub=T(page.Day+"  ·  "+NicknameFor(page.Pet)+"  ·  "+reward.Gift,p.Sub,12);
            sub.TextTrimming=TextTrimming.None;sub.TextWrapping=TextWrapping.Wrap;sub.LineHeight=19;
            Stack(body,sub,3);tile.Children.Add(body);
            var card=Box(tile,p.Base,11,8);Hover(card,p.Tint(p.Accent,.10));
            Click(card,()=>{memorySelected46=page;Memory46Card();});Stack(g,card,8);
        }
        Label(g,"这些日期是怎么来的？",16);
        Info(g,"相遇日优先使用伙伴档案里的日期，留空则从首次选择这位伙伴起算。满 7、30、100、365 天会留下纪念，不要求连续登录。生日只记真实打开或使用日历时遇到的当天。",4);
        Info(g,"按已勾选的日程核对，重复日程一天只算一次。累计 10、50、100、500 项各记一页。取消勾选不会使已获得的纪念消失。过往记录只有日程日期，不会假装知道具体完成时间。",6);
        Info(g,"专注以实际结束为准，汇报需在组会周报里亲自确认。没有读过你的日程正文或聊天来猜测。",6);
    }
    Favorite Memory46Style(int pet,MemoryPrize46 reward){
        var day=DayFor(pet);
        return Memory46Dress(LayersFor(pet),day.Tints,day.Auras,reward);
    }
    static Favorite Memory46Dress(int[] layers,string[] tints,LifeAuraStyle[] auras,MemoryPrize46 reward){
        var look=Favorite.Snapshot(layers,tints,auras);
        if(reward.Layer<0||reward.Layer>=6||!Closet.Items[reward.Layer].Contains(reward.Item))return look;
        if(reward.Layer==5){
            // Recolor an existing match, otherwise fill an empty slot before replacing slot one.
            // Favorite.Snapshot makes deep copies. Never mutate the user's wearable or a saved look.
            int slot=Array.FindIndex(look.Auras,a=>a.Effect==-reward.Item);
            if(slot>=0)look.Auras[slot].Color=reward.Dye;
            else{
                slot=look.Auras[0].Effect!=0&&look.Auras[1].Effect==0?1:0;
                look.Auras[slot]=LifeAuraStyle.Legacy(reward.Item,reward.Dye);
            }
            return Favorite.Snapshot(look.Layers,look.Tints,look.Auras);
        }
        look.Layers[reward.Layer]=reward.Item;look.Tints[reward.Layer]=reward.Dye;
        return look;
    }
    Bird Memory46WearPreview(int pet,MemoryPrize46 reward,double size){
        var portrait=MakeBirdFor(pet,size);
        if(reward.Layer>=0){
            var look=Memory46Style(pet,reward);portrait.Dress=look.Layers;portrait.Tints=look.Tints;portrait.Aura46=look.Auras;
        }
        return portrait;
    }
    FrameworkElement Memory46Letter(MemoryMark46 mark){
        var prize=MemoryPrize46.For(mark.Id);
        var letter=new StackPanel{Width=348};
        var heading=new DockPanel();
        Dock(heading,T(mark.Day,"#877058",12,true),D.Right);
        heading.Children.Add(T("Owlendar   /   伙伴来信","#895E43",13,true));Stack(letter,heading);
        var photo=RowPanel();photo.HorizontalAlignment=HorizontalAlignment.Center;
        if(prize.Icon==8){
            for(int i=0;i<3;i++){
                var actor=MakeBirdFor(i,i==mark.Pet?97:86);actor.VerticalAlignment=VerticalAlignment.Bottom;
                Add(photo,actor,6);
            }
        }else{
            Add(photo,Memory46WearPreview(mark.Pet,prize,94));
            Add(photo,new MemoryMedallion46(prize,66),14);
        }
        var sky=Box(photo,"#F8E6CD",11,2);
        sky.Background=new LinearGradientBrush(Paint.C("#D9E9EE"),Paint.C("#F9E5C6"),70);
        Stack(letter,sky,8);
        var heading2=T(prize.Title,"#4B4151",17,true);
        heading2.HorizontalAlignment=HorizontalAlignment.Center;Stack(letter,heading2,9);
        var note=T(prize.Note,"#53445B",17);
        note.TextWrapping=TextWrapping.Wrap;note.LineHeight=25;note.TextTrimming=TextTrimming.None;
        note.FontFamily=new FontFamily("KaiTi, STKaiti, 楷体, Microsoft YaHei UI, Microsoft YaHei");
        Stack(letter,note,6);
        var seal=new DockPanel();
        Dock(seal,T("写给你  ·  "+NicknameFor(mark.Pet),"#695375",12,true),D.Right);
        seal.Children.Add(T(prize.Gift,"#926241",12,true));
        Stack(letter,seal,9);
        var frame=Box(letter,"#FFF9EE",14,16);
        frame.BorderBrush=Brush("#E5CEAB");frame.BorderThickness=new Thickness(1);
        return frame;
    }
    static byte[] Memory46Pixels(FrameworkElement letter){
        letter.Measure(new Size(382,double.PositiveInfinity));
        int w=(int)Math.Ceiling(letter.DesiredSize.Width),h=(int)Math.Ceiling(letter.DesiredSize.Height);
        letter.Arrange(new Rect(0,0,w,h));letter.UpdateLayout();
        var bitmap=new RenderTargetBitmap(w*3,h*3,288,288,PixelFormats.Pbgra32);
        bitmap.Render(letter);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));
        using(var output=new MemoryStream()){png.Save(output);return output.ToArray();}
    }
    void Memory46Export(MemoryMark46 page){
        var dialog=new SaveFileDialog{Title="保存纪念卡片",FileName="Owlendar-"+page.Day+"-"+MemoryPrize46.For(page.Id).Title+".png",
            AddExtension=true,DefaultExt=".png",Filter="PNG 图片|*.png",OverwritePrompt=false};
        if(dialog.ShowDialog(this)!=true)return;
        try{
            var bytes=Memory46Pixels(Memory46Letter(page));
            using(var file=new FileStream(dialog.FileName,FileMode.CreateNew,FileAccess.Write))file.Write(bytes,0,bytes.Length);
            Warn("纪念卡片已保存到你选的位置。");
        }catch{Warn("没有保存成功。请换个新文件名，并确认目标位置可写。");}
    }
    void Memory46Card(){
        var page=memorySelected46;if(page==null){Memory46Album();return;}
        var prize=MemoryPrize46.For(page.Id);
        var g=Open("纪念卡片",Memory46Card,false,438);
        var top=new StackPanel{Margin=M(16,6,16,4)};
        Stack(top,Btn("back","返回伙伴纪念册",Memory46Album,"",4,29,12));
        var card=new Viewbox{Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly,Child=Memory46Letter(page),MaxHeight=H<550?176:266};
        Stack(top,card,6);Memory46Pin(top);
        Stack(g,T(prize.Title,p.Ink,15,true));
        Info(g,page.Day+"  ·  "+NicknameFor(page.Pet)+(page.FromRecord?"  ·  按原有日程或总结日期记入":""),5);
        Info(g,prize.Note,8);
        Stack(g,Btn("photo","保存纪念卡片  ·  PNG",()=>Memory46Export(page),"仅在你选择的位置另存，不覆盖同名文件",2,35),12);
        Info(g,"纪念图使用伙伴目前的昵称和造型，不包含日程、聊天或总结正文。",6);
        if(prize.Layer>=0){
            Label(g,"纪念配色  ·  "+prize.Gift);
            int pet=opt.PetType;
            var sample=new DockPanel();Dock(sample,Memory46WearPreview(pet,prize,82),D.Left,12);
            var action=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            if(TodayCostume>=0){
                Info(action,"今天穿的是节日限定。这里只试戴，不会换掉限定套装。",0);
            }else{
                var look=Memory46Style(pet,prize);
                if(look.Same(CurrentStyle()))Info(action,"当前伙伴正在佩戴这件纪念配色。",0);
                else Stack(action,Btn("check","给当前伙伴戴上",()=>{
                    if(opt.PetType!=pet||TodayCostume>=0){Memory46Card();return;}
                    PutOn(Memory46Style(pet,prize));
                },"只改变当前伙伴的一个日常穿搭部件，不修改收藏。",4,34));
                Info(action,(prize.Layer==5?"优先使用空氛围层；都已戴上时替换第一层。":"仅替换"+Closet.Layers[prize.Layer]+"。")+"不修改收藏，可在衣柜撤销。",4);
            }
            sample.Children.Add(action);Stack(g,Box(sample,p.Base,9,8),6);
        }
    }
}
}
