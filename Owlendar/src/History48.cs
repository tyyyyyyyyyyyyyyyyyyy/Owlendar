using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Text.RegularExpressions;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    sealed class Match48 {
        public DateTime Day;
        public string Summary,Note="";
        public Item Entry;
    }
    static string ProgressKey48(bool recurring,DateTime day){return recurring?"progress_"+Book.Key(day):"progress_note";}
    static string Progress48(Item item){return Book.Str(item.R,ProgressKey48(item.Series,item.Day));}
    static string Next48(string title,string memo){
        var rx=new Regex(@"(?:读到|看到|看在|读至|看至|读完|看完|已读|已到)\s*第?\s*(\d{1,6})\s*页");
        var m=rx.Match(memo);
        if(!m.Success)m=Regex.Match(memo,@"^\s*第?\s*(\d{1,6})\s*页\s*$");
        if(!m.Success)m=rx.Match(title);
        if(!m.Success)return title;
        string clean=rx.Replace(title,"").TrimEnd(' ','，','·','。','、','：');
        clean=Regex.Replace(clean,@"\s*·?\s*从第\s*\d{1,6}\s*页继续$","").TrimEnd();
        return (clean==""?"阅读":clean)+" · 从第 "+(int.Parse(m.Groups[1].Value)+1)+" 页继续";
    }
    List<Match48> Records48(string query,int filter){
        var terms=query.Split((char[])null,StringSplitOptions.RemoveEmptyEntries);
        Func<string,bool> hit=text=>terms.Length==0||terms.All(t=>text.IndexOf(t,StringComparison.OrdinalIgnoreCase)>=0||text.Replace(" ","").IndexOf(t,StringComparison.OrdinalIgnoreCase)>=0);
        Func<DateTime,bool> allowed=d=>filter==1?d<=today:filter==2?d>today:true;
        var all=new List<Match48>();
        if(filter!=3)foreach(var seed in book.All()){
            var item=seed;
            Action<Item> add=x=>{
                if(!allowed(x.Day))return;
                string note=Progress48(x);
                if(hit(x.Title+"\n"+note+"\n"+Book.Key(x.Day)))
                    all.Add(new Match48{Day=x.Day,Summary=x.Title,Note=note,Entry=x});
            };
            if(!item.Series||Book.RuleName(item.R)=="重复日程"){add(item);continue;}
            if(terms.Any(t=>!t.Any(char.IsDigit)&&item.Title.Replace(" ","").IndexOf(t,StringComparison.OrdinalIgnoreCase)<0)&&!item.R.Keys.Any(k=>k.StartsWith("progress_")))continue;
            var start=item.Day;
            if(start.Year<1901)start=new DateTime(1901,1,1);
            if(start.Year>2199)continue;
            var end=filter==1?today:today.AddYears(1);
            if(start>end&&filter!=1)end=start.AddDays(366);
            if(filter==2&&start<=today)start=today.AddDays(1);
            int yr;
            foreach(var term in terms)if(term.Length>=4&&int.TryParse(term.Substring(0,4),out yr)&&yr>today.Year&&yr<=2199&&yr>end.Year)
                end=new DateTime(yr,12,31);
            if(end.Year>2199)end=new DateTime(2199,12,31);
            for(var d=start;d<=end;d=d.AddDays(1)){
                if(Book.Matches(item.R,d))add(new Item{Day=d,R=item.R,Series=true});
            }
        }
        foreach(var pair in journal){
            DateTime d;
            if(!Book.Parse(pair.Key,out d)||!allowed(d))continue;
            var n=pair.Value;
            var lines=new[]{n.Work,n.Findings,n.Plan,n.Issues,n.NextWeek}.Where(x=>!string.IsNullOrWhiteSpace(x)).SelectMany(x=>x.Split('\n')).ToArray();
            if(!hit(pair.Key+"\n"+string.Join("\n",lines)))continue;
            string firstLine=lines.FirstOrDefault(x=>terms.Any(t=>x.IndexOf(t,StringComparison.OrdinalIgnoreCase)>=0))??lines.FirstOrDefault()??"";
            all.Add(new Match48{Day=d,Summary=firstLine.Trim()});
        }
        return all.OrderBy(x=>x.Day>today).ThenBy(x=>x.Day>today?x.Day.Ticks:-x.Day.Ticks).ThenByDescending(x=>x.Entry==null?"":x.Entry.Time).ToList();
    }
    void Search(){Find("");}
    void Find(string query,int filter=0,int page=0){
        var list=Open("查记录 · 接着安排",null,false,450);
        var wrap=(DockPanel)scroller.Parent;
        var top=new StackPanel{Margin=M(18,10,18,0)};
        wrap.Children.Remove(scroller);Dock(wrap,top,D.Top);wrap.Children.Add(scroller);
        var input=new TextBox{Text=query,MaxLength=200};
        var bar=new DockPanel();
        Dock(bar,Btn("close","",()=>{input.Clear();input.Focus();},"清空关键词",1,32),D.Right,6);
        bar.Children.Add(Field(input));Stack(top,bar);
        var tabs=new Border();Stack(top,tabs,6);
        var count=T("",p.Sub,12);Stack(top,count,5);
        var scroll=scroller;
        const int batch=24;
        Action refresh=null;
        refresh=()=>{
            string q=input.Text.Trim();list.Children.Clear();scroll.ScrollToTop();
            var matches=Records48(q,filter);
            int pages=Math.Max(1,(matches.Count+batch-1)/batch);page=Options.Limit(page,0,pages-1);
            count.Text=matches.Count+" 条  ·  "+matches.Select(x=>x.Day).Distinct().Count()+" 天    "+(filter==2?"按日期从近到远":"最近记录优先")+(pages>1?"    第 "+(page+1)+" / "+pages+" 页":"");
            tabs.Child=Choice(new[]{"全部","截至今天","未来","每日总结"},filter,i=>{filter=i;page=0;refresh();});
            if(q==""||matches.Count==0)Info(list,q==""?"输入书名、进度或「回家」。空格可组合关键词，例如「回家 2025」。不用提前分类。":"没有找到，试试缩短关键词或切换到「全部」。",0);
            if(matches.Any(x=>x.Entry!=null&&x.Entry.Series)&&filter!=1)Info(list,"重复日程保留全部历史，未来通常展开一年。可输入年份查更远的日期。",3);
            if(pages>1){
                var nav=Choice(new[]{"上一页","下一页"},-1,i=>{page+=i==0?-1:1;refresh();});
                nav.Children[0].IsEnabled=page>0;nav.Children[1].IsEnabled=page<pages-1;Stack(list,nav,5);
            }
            int year=-1;
            foreach(var x in matches.Skip(page*batch).Take(batch)){
                if(x.Day.Year!=year){year=x.Day.Year;Label(list,year+" 年",9);}
                var card=new StackPanel();var row=new DockPanel();
                var next=Btn("plus","接着安排",()=>Edit(today,null,null,x),"新日程可改日期，保留原记录",4,28,12);
                Dock(row,next,D.Right,5);
                var date=Btn("calendar",Book.Key(x.Day)+"  周"+days[(int)x.Day.DayOfWeek],()=>Go(x.Day),"跳到这一天",0,28,12);
                Dock(row,date,D.Left,3);
                row.Children.Add(T(x.Entry==null?"每日总结":(x.Entry.Series?"重复 · ":"")+(x.Entry.Done?"已完成":"计划"),p.Sub,11));
                Stack(card,row);
                if(x.Entry!=null){
                    EntryCard(card,x.Entry,()=>Find(q,filter,page));
                }else{
                    var note=Box(LifeCaptionText46(x.Summary),p.Tint(p.Sub,.08),7,9);
                    Click(note,()=>Journal46(x.Day,()=>Find(q,filter,page)));Stack(card,note,5);
                }
                Stack(list,Box(card,p.Tint(p.Sub,.07),11,9),7);
            }
            if(page+1<pages)Stack(list,Btn("next","下一页",()=>{page++;refresh();},"",1,32),10);
        };
        var delay=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(180)};
        delay.Tick+=delegate{delay.Stop();if(scroller==scroll)refresh();};
        input.TextChanged+=delegate{delay.Stop();page=0;delay.Start();};
        input.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){delay.Stop();refresh();e.Handled=true;}};
        input.Unloaded+=delegate{delay.Stop();};
        refresh();
        if(!testing)Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>{if(scroll==scroller){input.Focus();input.CaretIndex=input.Text.Length;}}));
    }
}
}
