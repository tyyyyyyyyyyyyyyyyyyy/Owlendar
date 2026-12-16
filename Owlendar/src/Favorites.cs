using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using D=System.Windows.Controls.Dock;

namespace OwlStudio {
public class OutfitDay {
    public bool Daily,Festival=true;
    public string SkipFestival="";
    public string Date="",Last="";
    public string[] Tints=new string[6],Bag=new string[0];
    public LifeAuraStyle[] Auras;
    public static string[] Copy(string[] values){
        return Enumerable.Range(0,6).Select(i=>values!=null&&i<values.Length&&Book.ColorOK(values[i])?values[i].ToUpperInvariant():"").ToArray();
    }
    public void Validate(){
        Tints=Copy(Tints);if(Bag==null)Bag=new string[0];
        if(Auras!=null&&Auras.Length>0)Auras=LifeAuraStyle.Pair(Auras);
    }
}
public class Favorite {
    public string Name="",Id="";
    public int[] Layers;
    public string[] Tints;
    public LifeAuraStyle[] Auras;
    public bool Same(Favorite item){
        return item!=null&&Layers.SequenceEqual(item.Layers)&&Tints.SequenceEqual(item.Tints)&&
            LifeAuraStyle.Equal(LifeAuraStyle.Pair(Auras,Layers[5],Tints[5]),LifeAuraStyle.Pair(item.Auras,item.Layers[5],item.Tints[5]));
    }
    public static Favorite Snapshot(int[] layers,string[] tints,LifeAuraStyle[] auras=null){
        var look=Closet.Read(layers,0);var colors=OutfitDay.Copy(tints);
        for(int i=0;i<look.Length;i++)if(look[i]==0)colors[i]="";
        var pair=LifeAuraStyle.Pair(auras,look[5],colors[5]);
        // Mirror the first classic into its 4.5 slot; never insert a new effect ID there.
        look[5]=pair[0].Effect<0?-pair[0].Effect:0;
        colors[5]=look[5]==0?"":pair[0].Color;
        return new Favorite{Layers=look,Tints=colors,Auras=pair};
    }
}
public class WardrobeCollection {
    public List<Favorite> Mouse=new List<Favorite>(),Ham=new List<Favorite>(),Owl=new List<Favorite>();
    public void Validate(){
        foreach(var items in new[]{Ham,Owl,Mouse}){
            if(items==null||items.Any(f=>f==null||f.Layers==null||f.Layers.Length!=6||string.IsNullOrWhiteSpace(f.Name)||string.IsNullOrWhiteSpace(f.Id))||items.Select(f=>f.Id).Distinct().Count()!=items.Count)throw new InvalidDataException();
            foreach(var f in items){
                var copy=Favorite.Snapshot(f.Layers,f.Tints,f.Auras);
                f.Layers=copy.Layers;f.Tints=copy.Tints;f.Auras=copy.Auras;
            }
        }
    }
}
partial class Main {
    string CollectionFile {get{return Path.Combine(store.Root,"outfits.json");}}
    WardrobeCollection collection=new WardrobeCollection();
    bool collectionError;
    List<Favorite> ListFor(int pet){return pet==2?collection.Mouse:pet==1?collection.Ham:collection.Owl;}
    OutfitDay DayFor(int pet){return pet==2?opt.MouseDay:pet==1?opt.HamDay:opt.OwlDay;}
    int[] LayersFor(int pet){return Closet.Read(pet==2?opt.MouseLook:pet==1?opt.HamLook:opt.OwlLook,pet==2?0:pet==1?opt.HamAccessory:opt.Outfit);}
    List<Favorite> Favorites {get{return ListFor(opt.PetType);}}
    OutfitDay DayStyle {get{return DayFor(opt.PetType);}}
    Favorite[] previousStyle=new Favorite[3];
    Favorite CurrentStyle(){return Favorite.Snapshot(CurrentLook(),DayStyle.Tints,DayStyle.Auras);}
    void LoadCollection(){
        try{
            var file=File.Exists(CollectionFile)?Store.Read<WardrobeCollection>(CollectionFile):new WardrobeCollection();
            file.Validate();collection=file;collectionError=false;
        }catch{collectionError=true;loadProblems+="穿搭收藏 ";}
    }
    bool WriteCollection(List<Favorite> replacement){
        if(collectionError)return false;
        if(!testing&&!lifeBackupReady){Warn("升级前备份没有完成，暂不写入收藏。请检查空间与写入权限，重启后重试。");return false;}
        var value=new WardrobeCollection{Ham=IsHam?replacement:collection.Ham,Owl=opt.PetType==0?replacement:collection.Owl,Mouse=IsMouse?replacement:collection.Mouse};
        try{value.Validate();Store.Save(CollectionFile,value);}
        catch{if(!testing)Warn("收藏没有保存，请检查本机目录的写入权限和剩余空间。");return false;}
        collection=value;return true;
    }
    void ApplyStyle(int pet,Favorite item){
        var fresh=Favorite.Snapshot(item.Layers,item.Tints,item.Auras);
        var day=DayFor(pet);
        previousStyle[pet]=Favorite.Snapshot(LayersFor(pet),day.Tints,day.Auras);
        int legacy=fresh.Layers.Skip(1).FirstOrDefault(v=>v>0&&v<=11);
        if(pet==2)opt.MouseLook=fresh.Layers;
        else if(pet==1){opt.HamLook=fresh.Layers;opt.HamAccessory=legacy;}
        else{opt.OwlLook=fresh.Layers;opt.Outfit=legacy;}
        day.Tints=fresh.Tints;day.Auras=fresh.Auras;
    }
    void PutOn(Favorite item){
        if(TodayCostume>=0)DayStyle.SkipFestival=Book.Key(today);
        ApplyStyle(opt.PetType,item);
        if(!string.IsNullOrEmpty(item.Id))DayStyle.Last=item.Id;
        DayStyle.Date=Book.Key(today);Change();
    }
    bool ChooseFavorite(int pet,DateTime date,bool manual){
        var day=DayFor(pet);var items=ListFor(pet);
        if(!manual&&CostumeFor(day,date)>=0)return false;
        if(collectionError||items.Count==0||(!manual&&(!day.Daily||day.Date==Book.Key(date))))return false;
        var old=Favorite.Snapshot(LayersFor(pet),day.Tints,day.Auras);
        var pending=items.Where(f=>day.Bag.Contains(f.Id)).ToList();
        if(pending.Count==0||pending.All(f=>f.Same(old))&&items.Any(f=>!f.Same(old)))pending=items.ToList();
        var candidates=pending.Where(f=>!f.Same(old)).ToList();
        if(candidates.Count==0)candidates=pending;
        var pick=candidates[mix.Next(candidates.Count)];
        day.Bag=pending.Where(f=>f.Id!=pick.Id).Select(f=>f.Id).ToArray();
        day.Date=Book.Key(date);day.Last=pick.Id;
        if(manual&&CostumeFor(day,date)>=0)day.SkipFestival=Book.Key(date);
        ApplyStyle(pet,pick);return true;
    }
    bool RotateToday(DateTime date){
        bool changed=false;
        for(int pet=0;pet<3;pet++)changed|=ChooseFavorite(pet,date,false);
        return changed;
    }
    string FreshName(){
        int i=1;string name;
        do{name=PetName+"的穿搭 "+(i++).ToString("00");}while(Favorites.Any(x=>x.Name==name));
        return name;
    }
    void SaveLook(string title,Favorite rename=null){
        var copy=rename??CurrentStyle();
        if(rename==null&&!copy.Layers.Any(i=>i!=0)&&!copy.Auras.Any(a=>a.Effect!=0)){Warn("先选一件衣服、配饰或氛围吧。");return;}
        string name=(title??"").Trim();
        if(name.Length==0)name=rename==null?FreshName():rename.Name;
        var named=Favorites.FirstOrDefault(f=>f.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
        if(named!=null&&named!=rename){
            if(rename!=null){Warn("这个名字已经用过了，换个名字吧。");return;}
            if(!Ask("用当前穿搭更新「"+name+"」？"))return;
        }
        if(rename==null){
            var repeat=Favorites.FirstOrDefault(f=>f.Same(copy)&&f!=named);
            if(repeat!=null){Warn("这套已经收藏为「"+repeat.Name+"」了。");return;}
        }
        var toReplace=rename??named;
        var entry=Favorite.Snapshot(copy.Layers,copy.Tints,copy.Auras);
        entry.Id=toReplace==null?Guid.NewGuid().ToString("N"):toReplace.Id;entry.Name=name;
        var list=Favorites.ToList();
        if(toReplace==null)list.Insert(0,entry);else list[list.IndexOf(toReplace)]=entry;
        if(!WriteCollection(list))return;
        if(rename==null){
            DayStyle.Date=Book.Key(today);DayStyle.Last=entry.Id;DayStyle.Bag=new string[0];
        }
        editingId="";Change();
    }
    void RemoveLook(Favorite item){
        if(!Ask("从"+PetName+"的收藏中移除「"+item.Name+"」？当前穿搭仍会保留。"))return;
        if(!WriteCollection(Favorites.Where(f=>f!=item).ToList()))return;
        DayStyle.Bag=DayStyle.Bag.Where(id=>id!=item.Id).ToArray();
        if(DayStyle.Last==item.Id)DayStyle.Last="";
        editingId="";Change();
    }
    string editingId="";
    void FavoritesPage(StackPanel g){
        if(collectionError){Info(g,"无法打开收藏文件，已暂停换装并保留原文件。请检查 outfits.json 及其备份。");return;}
        var current=CurrentStyle();var saved=TodayCostume>=0?null:Favorites.FirstOrDefault(f=>f.Same(current));
        var edit=Favorites.FirstOrDefault(f=>f.Id==editingId);
        if(TodayCostume>=0&&edit==null){
            Info(g,"今天穿的是节日限定，不会占用收藏。想保存日常穿搭，先点上方「今天穿回常服」。",0);
        }else{
        var box=new TextBox{MaxLength=24,Text=edit!=null?edit.Name:saved!=null?saved.Name:FreshName()};
        var strip=new DockPanel();Action submit=()=>SaveLook(box.Text,edit);
        box.GotKeyboardFocus+=delegate{box.SelectAll();};
        box.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;submit();}};
        Label(g,edit!=null?"修改套装名称":saved==null?"给这套穿搭取个名字":"当前穿搭已收藏",0);
        if(edit!=null)Dock(strip,Btn("close","",()=>{editingId="";Wardrobe();},"取消改名",0,32),D.Right);
        Dock(strip,Btn(edit==null?"heart":"check",edit==null?"保存套装":"确定",submit,"",2,34),D.Right,6);
        strip.Children.Add(Field(box));Stack(g,strip,6);
        }
        var tools=new StackPanel();
        HolidaySwitch(tools);
        Switch(tools,"每天从收藏里随机换一套",DayStyle.Daily,v=>{
            DayStyle.Daily=v;DayStyle.Date=Book.Key(today);Change();
        },11);
        Info(tools,Favorites.Count<2?"收藏至少两套，就能每天穿得不一样。":
            DayStyle.Daily?"每天首次打开或跨过零点时换装。今天手动换的会保留到明天。":"已暂停自动换装，仍可手动挑选。",6);
        Stack(g,Box(tools,p.Tint(p.Accent,.09),10,11),10);
        var header=new DockPanel();
        if(Favorites.Count>0)Dock(header,Btn("reset","现在抽一套",()=>{if(ChooseFavorite(opt.PetType,today,true))Change();},"",4,30,12),D.Right);
        header.Children.Add(T(PetName+"的收藏  ·  "+Favorites.Count,p.Ink,14,true));Stack(g,header,12);
        Info(g,"收藏包含衣服、配饰、单品颜色和两层氛围。换装不会改变毛色或花纹。",4);
        foreach(var item in Favorites){
            var f=item;
            var row=new DockPanel();
            var avatar=MakeBird(68);avatar.Dress=f.Layers;avatar.Tints=f.Tints;avatar.Aura46=LifeAuraStyle.Pair(f.Auras,f.Layers[5],f.Tints[5]);
            var icon=Box(avatar,p.Base,9,1);Click(icon,()=>PutOn(f));Dock(row,icon,D.Left,10);
            var info=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            var label=T(f.Name,p.Ink,14,true);label.TextTrimming=TextTrimming.CharacterEllipsis;Tip(label,f.Name);Stack(info,label);
            var toolbar=RowPanel();
            Add(toolbar,Btn("",f==saved?"穿着中":"穿上",()=>PutOn(f),"",f==saved?4:1,27,12));
            Add(toolbar,Btn("","改名",()=>{editingId=f.Id;Wardrobe();scroller.ScrollToTop();},"",0,27,12),2);
            Add(toolbar,Btn("trash","",()=>RemoveLook(f),"移除收藏",3,27),3);
            Stack(info,toolbar,6);row.Children.Add(info);
            var tile=Box(row,f==saved?p.Tint(p.Accent,.15):p.Hover,11,9);
            Stack(g,tile,8);
        }
    }
}
}
