using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using D=System.Windows.Controls.Dock;
using Draft=System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<string>>;
namespace OwlStudio {
partial class Main {
    static readonly string[] Qid={"eiu","einu","neiu","neinu"}, Qname={"紧急且重要","紧急不重要","重要不紧急","不紧急不重要"}, Qwhen={"今天处理","明天处理","后天起，每隔 2 天","两周后起，每隔 3 天"};
    string BoardFile{get{return Path.Combine(store.Root,"quadrants.json");}}
    Draft tasks=new Draft();
    int picked=0;
    string pending="";
    static Draft EmptyBoard(){return Qid.ToDictionary(k=>k,k=>new List<string>());}
    static Draft ReadBoard(string path){
        var data=Store.Read<Draft>(path);
        if(data==null||Qid.Any(k=>!data.ContainsKey(k)||data[k]==null||data[k].Any(v=>string.IsNullOrWhiteSpace(v))))throw new InvalidDataException();
        return Qid.ToDictionary(k=>k,k=>data[k]);
    }
    bool Alter(Action action){
        if(boardLocked49){Recovery49();return false;}
        var old=tasks.ToDictionary(v=>v.Key,v=>v.Value.ToList());
        try{action();Store.Save(BoardFile,tasks);return true;}
        catch{tasks=old;Warn("无法保存四象限草稿。");return false;}
    }
    static DateTime Planned(DateTime from,int i,int j){
        return from.AddDays(new[]{0,1,2+j*2,14+j*3}[i]);
    }
    string Qcolor(int i){return colors[new[]{3,4,5,0}[i]];}
    void Board(){
        if(boardLocked49){Recovery49();return;}
        var g=Open("四象限  ·  任务收纳",null,false,(int)Math.Min(770,W-35));
        var entry=new DockPanel();
        var text=new TextBox{Text=pending,MaxLength=500,ToolTip="输入任务，选择象限后按 Enter"};
        text.TextChanged+=delegate{pending=text.Text;};
        Action collect=()=>{
            if(string.IsNullOrWhiteSpace(pending)){text.Focus();return;}
            if(Alter(()=>tasks[Qid[picked]].Add(pending.Trim()))){pending="";Board();}
        };
        text.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;collect();}};
        Dock(entry,Btn("plus","加入象限",collect,"Enter",2,38),D.Right,10);
        entry.Children.Add(Field(text));g.Children.Add(entry);
        Stack(g,Choice(Qname,picked,i=>{picked=i;Board();}),8);
        var cards=Matrix(2,0);
        for(int row=0;row<2;row++)cards.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        for(int index=0;index<4;index++){
            int i=index;var list=tasks[Qid[i]];
            var body=new StackPanel{MinHeight=118};
            var line=new DockPanel();
            Dock(line,Btn("plus","",()=>{picked=i;Board();},"收纳到这个象限",0,24),D.Right);
            string accent=p.Night?Qcolor(i):Paint.Mix(Qcolor(i),p.Ink,.48);
            line.Children.Add(T(Qname[i]+"   "+list.Count,accent,15,true));body.Children.Add(line);
            Info(body,Qwhen[i],2);
            if(list.Count==0)Info(body,"暂无任务",16);
            for(int j=0;j<list.Count;j++){
                int n=j;var task=new DockPanel();
                Dock(task,Btn("close","",()=>{if(Ask("移除这条草稿？")&&Alter(()=>list.RemoveAt(n)))Board();},"移除",3,23),D.Right);
                Dock(task,Btn("next","",()=>{if(Alter(()=>{tasks[Qid[(i+1)%4]].Add(list[n]);list.RemoveAt(n);}))Board();},"移到"+Qname[(i+1)%4],0,23),D.Right);
                var t=T(list[n],p.Ink);t.TextWrapping=TextWrapping.Wrap;task.Children.Add(t);
                Click(t,()=>Revise(i,n));Tip(t,"编辑或移动这条草稿");Stack(body,task,7);
            }
            var card=Box(body,p.Tint(Qcolor(i),.068),10,12);card.BorderThickness=new Thickness(1);card.BorderBrush=Brush(p.Tint(Qcolor(i),picked==i?.65:.15));
            card.Margin=new Thickness(3);Put(cards,card,i%2,i/2);
        }
        Stack(g,cards,10);
        var foot=new DockPanel();
        Dock(foot,Btn("download","导入草稿",ReadDraft,"可选择原版 quadrant_draft.json",1),D.Left,8);
        Dock(foot,Btn("upload","导出草稿",()=>SaveCopy(tasks,"quadrant_draft","json"),"",1),D.Left,8);
        Dock(foot,Btn("calendar","自动安排到日历",PreviewPlan,"先预览，确认后写入日历",2,36),D.Right);
        foot.Children.Add(T("草稿自动保存",p.Dim,12));Stack(g,foot,14);
        if(!testing)text.Focus();
    }
    void Revise(int i,int n){
        var g=Open("编辑草稿");var v=new TextBox{Text=tasks[Qid[i]][n],MaxLength=500};
        g.Children.Add(Field(v));var choose=new Border();int dest=i;
        Action<int> change=null;change=j=>{dest=j;choose.Child=Choice(Qname,j,change,2);};change(i);Stack(g,choose,10);
        Stack(g,Btn("check","保存",()=>{
            if(v.Text.Trim()=="" )return;
            if(Alter(()=>{tasks[Qid[i]].RemoveAt(n);tasks[Qid[dest]].Insert(dest==i?n:tasks[Qid[dest]].Count,v.Text.Trim());}))Board();
        },"",2),14);Stack(g,Btn("back","返回四象限",Board),8);
    }
    void ReadDraft(){
        string path=PickJson("quadrant_draft.json");if(path==null)return;
        try{
            var incoming=ReadBoard(path);
            if(!Ask("将草稿合并到四象限？同一象限中已有的任务会跳过。"))return;
            if(Alter(()=>{foreach(string k in Qid)tasks[k].AddRange(incoming[k].Except(tasks[k]).ToList());}))Board();
        }catch{Warn("无法识别草稿，请选择 quadrant_draft.json。");}
    }
    void PreviewPlan(){
        var plan=new List<Item>();
        for(int i=0;i<4;i++){
            int j=0;foreach(var title in tasks[Qid[i]])plan.Add(new Item{Day=Planned(today,i,j++),R=Book.New(title,Qcolor(i))});
        }
        if(plan.Count==0){Warn("请先添加任务。");return;}
        var g=Open("自动安排预览",null,false,420);
        Info(g,"确认后会移出草稿并加入日历。已有的同名同日任务会跳过。",0);
        foreach(var item in plan){
            var t=T(Book.Key(item.Day)+"    "+item.Title,p.Ink);t.TextWrapping=TextWrapping.Wrap;Stack(g,Box(t,p.Tint(TagColor(item),.1),8,10),7);
        }
        Stack(g,Btn("check","确认安排 "+plan.Count+" 项",()=>{
            if(Write(()=>{foreach(var item in plan)if(!book.On(item.Day).Any(o=>o.Title==item.Title))book.Add(item.Day,item.R);})){
                Alter(()=>tasks=EmptyBoard());Go(today);
            }
        },"",2,38),15);Stack(g,Btn("back","返回四象限",Board),6);
    }
}
}
