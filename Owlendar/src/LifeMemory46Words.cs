using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    int memoryScene46,memoryTab46,memoryPage46;
    string memoryDraft46="";
    bool memoryOwnPet46,memoryOwnTone46;
    MemoryText46 memoryPreview46;
    readonly MemoryShelf46 memorySamples46=new MemoryShelf46();
    static readonly string[] memoryTabs46={"适用句子","同场景全部","已收藏","已屏蔽","我写的"};
    void Memory46Pin(FrameworkElement area){
        var dock=(DockPanel)scroller.Parent;
        dock.Children.Remove(scroller);Dock(dock,area,D.Top);dock.Children.Add(scroller);
    }
    bool Memory46Status(Panel g){
        if(memoryReadOnly46){
            Info(g,memoryBackup46?"本地纪念册读取失败。当前只读展示上次备份，原文件没有改动。":"纪念册暂时无法读取，已停止写入。请检查本地文件和备份，原文件没有改动。",3);
            return false;
        }
        if(!lifeBackupReady){Info(g,"升级前备份尚未完成，暂不写入文案或纪念册。",3);return false;}
        if(memoryWriteError46){
            Info(g,"上次修改只留在本次运行中。请检查本机剩余空间和写入权限。",4);
            Stack(g,Btn("reset","重试保存",()=>{Memory46Save();if(panelState!=null)panelState();},"",4,28),5);
        }
        return true;
    }
    string Memory46Say(MemoryText46 x){
        return x.Say(NicknameFor(x.Pet<0?opt.PetType:x.Pet));
    }
    void Memory46Sample(){
        string scene=MemoryLines46.Scenes[memoryScene46];
        // Previewing is local to this panel: it cannot consume an automatic phrase or write a file.
        var demo=memorySamples46;
        demo.Own=memory46.Own;demo.Voice=memory46.Voice;demo.Hearts=memory46.Hearts;
        demo.Muted=memory46.Muted;demo.Prefer=memory46.Prefer;
        if(memoryPreview46!=null)demo.Last=memoryPreview46.Id;
        var next=demo.Next(scene,opt.PetType,memoryRandom46,true);
        if(next!=null&&next==memoryPreview46)next=demo.Next(scene,opt.PetType,memoryRandom46,true);
        memoryPreview46=next;Memory46Settings();
    }
    void Memory46Toggle(MemoryText46 x,bool star){
        if(star)memory46.Like(x.Id);else memory46.Mute(x.Id);
        if(memory46.Muted.Contains(x.Id)&&memoryPreview46==x)memoryPreview46=null;
        Memory46Save();Memory46Settings();
    }
    void Memory46Settings(){
        Memory46Load();
        var g=Open("温柔情绪陪伴",Memory46Settings,false,438);
        var preview=new StackPanel{Margin=M(16,6,16,3)};
        var nav=new DockPanel();
        Dock(nav,Btn("back","返回休息与陪伴",LifeRestPanel,"",4,29,12));
        bool editable=!memoryReadOnly46&&lifeBackupReady;
        if(editable)Dock(nav,Btn("repeat","换一句",Memory46Sample,"仅预览，不弹窗",1,29,12),D.Right);
        nav.Children.Add(new Border());Stack(preview,nav);
        string kind=MemoryLines46.Scenes[memoryScene46];int pet=opt.PetType;
        var pool=memory46.Eligible(kind,pet).Where(x=>!memory46.Muted.Contains(x.Id)).ToList();
        if(!pool.Contains(memoryPreview46))memoryPreview46=pool.FirstOrDefault();
        var sample=new DockPanel();
        Dock(sample,MakeBirdFor(pet,60),D.Left,9);
        if(editable&&memoryPreview46!=null){
            var x=memoryPreview46;bool star=memory46.Hearts.Contains(x.Id);
            var icons=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            Stack(icons,Btn("heart","",()=>Memory46Toggle(x,true),star?"取消收藏":"收藏这一句",star?4:1,26));
            Stack(icons,Btn("minus","",()=>Memory46Toggle(x,false),"不再显示这一句",0,26),3);
            Dock(sample,icons,D.Right,5);
        }
        var text=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        Stack(text,T(NicknameFor(pet)+"  ·  "+MemoryLines46.Labels[memoryScene46]+"  /  预览",p.Accent,12,true));
        var phrase=T(memoryPreview46==null?"这一组已全部屏蔽。可以恢复一条或自己写一句。":Memory46Say(memoryPreview46),p.Ink,14);
        phrase.TextWrapping=TextWrapping.Wrap;phrase.TextTrimming=TextTrimming.None;phrase.LineHeight=21;
        Stack(text,phrase,2);sample.Children.Add(text);
        Stack(preview,Box(sample,p.Tint(p.Accent,.10),10,8),5);Memory46Pin(preview);
        Memory46Status(g);
        if(editable){
            Switch(g,"启用 4.6 陪伴文案",memory46.Lines,v=>{
                memory46.Lines=v;
                LifePresetCustom();Memory46Save();Memory46Settings();
            },2);
            Info(g,"关闭不影响计划提醒、原有休息卡或纪念册。不会猜测你的心情。",5);
            if(memory46.Lines&&!life.Words)Info(g,"顶部留话单独关闭了，可返回上一页开启。",4);
            Label(g,"说话风格",9);
            Stack(g,Choice(MemoryLines46.Voices,memory46.Voice,i=>{
                memory46.Voice=i;memoryPage46=0;memoryPreview46=null;
                LifePresetCustom();Memory46Save();Memory46Settings();
            }),5);
            Switch(g,"每轮优先播放收藏句",memory46.Prefer,v=>{memory46.Prefer=v;Memory46Save();Memory46Settings();},11);
            Info(g,"同一伙伴、场景和风格下，能用的句子轮流出现。收藏优先，不增加提示频率。",4);
            Stack(g,Btn("chat","科研卡住了，陪我坐一会儿",()=>{
                memoryScene46=2;memoryTab46=memoryPage46=0;Memory46Sample();
            },"只在你主动选择时给出这类陪伴。",4,34),9);
        }
        Label(g,"选一个场景  ·  "+MemoryLines46.Catalog.Count+" 条本地文案",11);
        Stack(g,Choice(MemoryLines46.Labels,memoryScene46,i=>{
            memoryScene46=i;memoryTab46=memoryPage46=0;memoryPreview46=null;Memory46Settings();
        },4),6);
        if(editable){
            Label(g,"写一句自己的话",12);
            var draft=new TextBox{Text=memoryDraft46,MaxLength=60,TextWrapping=TextWrapping.Wrap,MinHeight=24,MaxHeight=78,AcceptsReturn=false};
            draft.TextChanged+=delegate{memoryDraft46=draft.Text;};
            Stack(g,Field(draft),5);
            Info(g,"最多 60 字。写 {我} 会自动替换为伙伴昵称。只保存在本机，可能显示在日历顶部。",4);
            Switch(g,"只给当前伙伴",memoryOwnPet46,v=>{memoryOwnPet46=v;Memory46Settings();},8);
            Switch(g,"只用在当前风格",memoryOwnTone46,v=>{memoryOwnTone46=v;Memory46Settings();},8);
            Stack(g,Btn("plus","添加到「"+MemoryLines46.Labels[memoryScene46]+"」",()=>{
                if(!memory46.AddLine(kind,draft.Text,memoryOwnPet46?pet:-1,memoryOwnTone46?memory46.Voice:-1)){
                    Warn("请填写一条不重复的单行短句（最多 60 字，可存 240 条）。");return;
                }
                memoryPreview46=memory46.Own.Last();memoryDraft46="";memoryTab46=4;memoryPage46=0;
                Memory46Save();Memory46Settings();
            },"",2,32),8);
        }
        Label(g,"我的句子",15);
        Stack(g,Choice(memoryTabs46,memoryTab46,i=>{memoryTab46=i;memoryPage46=0;Memory46Settings();},3),5);
        Memory46List(g,kind,editable);
    }
    void Memory46List(Panel g,string kind,bool editable){
        var all=MemoryLines46.Catalog.Concat(memory46.Own);
        IEnumerable<MemoryText46> source;
        switch(memoryTab46){
            case 1:source=all.Where(x=>x.Scene==kind);break;
            case 2:source=all.Where(x=>memory46.Hearts.Contains(x.Id));break;
            case 3:source=all.Where(x=>memory46.Muted.Contains(x.Id));break;
            case 4:source=memory46.Own.AsEnumerable().Reverse();break;
            default:source=memory46.Eligible(kind,opt.PetType);break;
        }
        var list=source.ToList();int per=6,pages=Math.Max(1,(list.Count+per-1)/per);
        memoryPage46=Math.Min(Math.Max(0,memoryPage46),pages-1);
        Info(g,(memoryTab46<2?"所选场景":"所有场景")+"  ·  "+list.Count+" 条",7);
        if(list.Count==0){Info(g,"这里还没有句子。",6);return;}
        if(pages>1){
            var nav=new DockPanel();
            if(memoryPage46>0)Dock(nav,Btn("prev","上一页",()=>{memoryPage46--;Memory46Settings();},"",1,28,12));
            if(memoryPage46+1<pages)Dock(nav,Btn("next","下一页",()=>{memoryPage46++;Memory46Settings();},"",1,28,12),D.Right);
            var n=T((memoryPage46+1)+" / "+pages,p.Sub,12,true);n.HorizontalAlignment=HorizontalAlignment.Center;nav.Children.Add(n);Stack(g,nav,6);
        }
        foreach(var item in list.Skip(per*memoryPage46).Take(per)){
            var line=item;bool liked=memory46.Hearts.Contains(line.Id),muted=memory46.Muted.Contains(line.Id);
            var row=new StackPanel();var top=new DockPanel();
            if(editable){
                if(line.Id.StartsWith("u.",StringComparison.Ordinal))Dock(top,Btn("trash","",()=>{
                    if(!Ask("删除自己写的这句话？"))return;
                    memory46.RemoveLine(line.Id);Memory46Save();Memory46Settings();
                },"删除我写的文案",3,27),D.Right);
                Dock(top,Btn(muted?"reset":"minus",muted?"恢复":"屏蔽",()=>Memory46Toggle(line,false),
                    muted?"恢复显示":"不再自动显示这一句",muted?4:0,27,12),D.Right,3);
                Dock(top,Btn("heart",liked?"已收藏":"收藏",()=>Memory46Toggle(line,true),
                    liked?"取消收藏":"优先显示这一句",liked?4:0,27,12),D.Right);
            }
            string label=MemoryLines46.Labels[Array.IndexOf(MemoryLines46.Scenes,line.Scene)]+" · "+
                (line.Pet<0?"通用":NicknameFor(line.Pet))+" · "+(line.Voice<0?"不限":MemoryLines46.Voices[line.Voice]);
            var tag=T(label,p.Sub,11,true);tag.TextTrimming=TextTrimming.None;tag.TextWrapping=TextWrapping.Wrap;
            top.Children.Add(tag);Stack(row,top);
            var t=T(Memory46Say(line),muted?p.Sub:p.Ink,13);t.TextWrapping=TextWrapping.Wrap;t.TextTrimming=TextTrimming.None;t.LineHeight=21;
            Stack(row,t,4);Stack(g,Box(row,p.Base,9,9),7);
        }
    }
}
}
