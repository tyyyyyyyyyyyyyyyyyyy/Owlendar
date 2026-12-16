using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace OwlStudio {
partial class Main {
    static readonly string[] SurpriseNames46={"日历书签","问题 · 证据 · 下一步","实验日期标签","查记录 · 接着安排","给未来留一句"};
    static readonly string[] SurpriseNotes46={"选一个常用日期，起个名字。下次点书签，直接回到那一天。最多保存 5 个。","把一个问题、已有发现和下一步写在一起。只有一张草稿，保存会更新原卡。","输入批次和名称，预览后复制到表格。示例　2026-12-15 · B02 · 观察记录","搜「回家」找所有日期，或搜书名找上次读到哪一页。","写一句话，选好日期后封存。到期回到这里拆开，不会弹窗。"};
    void LifeSurprisePanel(){
        var g=Open("GPT 的惊喜建议",LifeSurprisePanel,false,444);
        Info(g,"本机小工具  ·  点卡片就能用，无需账号",0);
        Action[] pages={LifeBookmarks46,LifeQuestionCard46,LifeLabels46,Search,LifeCapsule46};
        var actions=new[]{"收藏日期","写研究卡","制作标签","查找旧记录","写给未来"};
        actions[0]=life.Bookmarks.Length>0?"查看 "+life.Bookmarks.Length+" 个书签":actions[0];
        if(!string.IsNullOrWhiteSpace(life.ResearchQuestion))actions[1]="继续编辑";
        if(!string.IsNullOrWhiteSpace(life.CapsuleText))actions[4]=string.CompareOrdinal(Book.Key(today),life.CapsuleDate)>=0?"拆开留言":"已封存";
        foreach(int i in new[]{3,0,1,2,4}){
            var body=new StackPanel();var head=new DockPanel();
            Dock(head,T(actions[i]+"  ›",p.Accent,12,true),System.Windows.Controls.Dock.Right);
            head.Children.Add(T(SurpriseNames46[i],p.Ink,14,true));Stack(body,head);Info(body,SurpriseNotes46[i],5);
            var card=Box(body,p.Tint(i==3?p.Accent:p.Sub,i==3?.16:.08),11,12);
            card.Focusable=true;Action go=pages[i];Click(card,go);Hover(card,p.Tint(p.Accent,.24));
            card.KeyDown+=(sender,e)=>{if(e.Key==Key.Enter||e.Key==Key.Space){e.Handled=true;go();}};
            Stack(g,card,9);
        }
    }
    StackPanel SurprisePage46(int i,Action show){
        var g=Open(SurpriseNames46[i],show);
        Stack(g,Btn("back","返回惊喜建议",LifeSurprisePanel));
        return g;
    }
    void LifeCopy46(string value){
        try{Clipboard.SetText(value);Tip(scroller,"已复制到 Windows 剪贴板");}
        catch{Warn("剪贴板正被占用，稍后再试。");}
    }
    void LifeBookmarks46(){
        var g=SurprisePage46(0,LifeBookmarks46);
        Info(g,SurpriseNotes46[0],3);
        Label(g,"收藏哪一天");var when=new TextBox{Text=Book.Key(anchor)};Stack(g,DateRoll(when,true),5);
        var mark=Value(g,"名称（例如下次考核）","");mark.MaxLength=18;
        Stack(g,Btn("plus","添加书签",()=>{
            DateTime d;if(!LifePrefs.TryDay(when.Text,out d)){Warn("日期请用 2026-12-14 这种格式。");return;}
            string key=Book.Key(d);
            if(life.Bookmarks.Length>=5&&!life.Bookmarks.Any(x=>x.Date==key)){Warn("已保存五个不同日期；先移除一个再添加。");return;}
            life.Bookmarks=new[]{new LifeBookmark{Label=mark.Text,Date=key}}.Concat(life.Bookmarks.Where(x=>x.Date!=key)).ToArray();
            LifeSave();LifeBookmarks46();
        },"可更新同一天的名称",2,34),8);
        foreach(var b in life.Bookmarks){
            var slot=b;var row=new DockPanel();
            Dock(row,Btn("close","",()=>{life.Bookmarks=life.Bookmarks.Where(x=>x!=slot).ToArray();LifeSave();LifeBookmarks46();},"移除书签，不改日程",0,26),System.Windows.Controls.Dock.Right);
            row.Children.Add(Btn("calendar",slot.Label+"  "+slot.Date,()=>{DateTime d;if(LifePrefs.TryDay(slot.Date,out d))Go(d);},"",4,32,12));
            Stack(g,row,6);
        }
    }
    TextBox LifeMemo46(Panel g,string label,string start,int max){
        Label(g,label,8);var field=new TextBox{Text=start,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,MinHeight=52,
            MaxHeight=130,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxLength=max};
        Stack(g,Field(field),4);return field;
    }
    void LifeQuestionCard46(){
        var g=SurprisePage46(1,LifeQuestionCard46);
        Info(g,SurpriseNotes46[1],4);
        var a=LifeMemo46(g,"我真正想回答什么？",life.ResearchQuestion,1000);
        var b=LifeMemo46(g,"现在手上有什么证据？",life.ResearchEvidence,2000);
        var c=LifeMemo46(g,"接下来可以做的一步",life.ResearchNext,1000);
        Stack(g,Btn("check","保存在本机",()=>{life.ResearchQuestion=a.Text;life.ResearchEvidence=b.Text;life.ResearchNext=c.Text;LifeSave();LifeQuestionCard46();},"仅这张研究草稿",2,34),9);
        Stack(g,Btn("list","复制三格卡",()=>LifeCopy46("问题\n"+a.Text+"\n\n证据\n"+b.Text+"\n\n下一步\n"+c.Text),"只复制你填过的内容",1,32),6);
    }
    void LifeLabels46(){
        var g=SurprisePage46(2,LifeLabels46);
        Info(g,SurpriseNotes46[2],5);Label(g,"记录日期");var d=new TextBox{Text=Book.Key(today)};Stack(g,DateRoll(d,true),5);
        var batch=Value(g,"组别或批次","");batch.MaxLength=28;
        var code=Value(g,"你想写的标签","");code.MaxLength=40;
        Func<string> make=()=>{
            DateTime day;
            if(!LifePrefs.TryDay(d.Text,out day))return "";
            return string.Join(" · ",new[]{Book.Key(day),batch.Text.Trim(),code.Text.Trim()}.Where(x=>x!=""));
        };
        var preview=T(make(),p.Accent,15,true);Stack(g,preview,8);
        foreach(var form in new[]{d,batch,code})form.TextChanged+=(s,e)=>preview.Text=make();
        Stack(g,Btn("list","复制日期标签",()=>{string x=make();if(x==""){Warn("请填有效的日期。");return;}LifeCopy46(x);},"不保存标签内容",2,34),8);
    }
    void LifeCapsule46(){
        var g=SurprisePage46(4,LifeCapsule46);
        DateTime unlock;
        if(!string.IsNullOrWhiteSpace(life.CapsuleText)&&LifePrefs.TryDay(life.CapsuleDate,out unlock)){
            if(unlock.Date>today)Info(g,"这句话先收到 "+Book.Key(unlock)+"。到那天来这里打开就好。",0);
            else Stack(g,Box(LifeCaptionText46(life.CapsuleText),p.Tint(p.Accent,.14),11,10),8);
            Stack(g,Btn("trash","移除这句话",()=>{if(!Ask("移除这张时间胶囊？"))return;
                life.CapsuleText=life.CapsuleDate="";LifeSave();LifeCapsule46();},"不会影响日程",3,33),10);
            return;
        }
        Info(g,SurpriseNotes46[4],5);Label(g,"打开日期");var day=new TextBox{Text=Book.Key(today.AddDays(7))};Stack(g,DateRoll(day,true),5);
        var note=LifeMemo46(g,"给这一天的自己留一句话","",1500);
        Stack(g,Btn("check","收进本地小匣子",()=>{
            DateTime at;
            if(!LifePrefs.TryDay(day.Text,out at)||at<=today||string.IsNullOrWhiteSpace(note.Text)){Warn("请填写一句话和一个未来日期。");return;}
            life.CapsuleText=note.Text;life.CapsuleDate=Book.Key(at);LifeSave();LifeCapsule46();
        },"不自动弹窗，不增加待办",2,35),10);
    }
    TextBlock LifeCaptionText46(string s){var text=T(s,p.Ink,14);text.TextWrapping=TextWrapping.Wrap;text.TextTrimming=TextTrimming.None;return text;}
}
}
