using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Controls;
using System.Collections.Generic;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    UIElement Cell(DateTime date,List<Item> events,int j,double w,double h){
        bool now=date==today, weekend=date.DayOfWeek==DayOfWeek.Saturday||date.DayOfWeek==DayOfWeek.Sunday;
        bool other=!opt.Stream&&opt.Weeks==0&&date.Month!=anchor.Month;
        int x=j%7;
        var outer=new Border{BorderBrush=Brush(p.Line),BorderThickness=new Thickness(0,0,opt.Lines&&x!=6?1:0,opt.Lines?1:0)};
        bool shortRow=h<116,mini=h<72;
        int pad=w<118?4:7, head=mini?23:shortRow?26:h<145?29:36;
        var list=new StackPanel{Margin=M(pad,mini?0:shortRow?2:4,pad,events.Count==0?2:6)};
        var cell=Box(list,now?p.Tint(p.Accent,p.Night?.103:.078):other?Paint.Mix(p.Panel,p.Base,.48):null,now?9:10);
        cell.BorderThickness=new Thickness(1);cell.BorderBrush=Brush(now?p.Accent:"#00000000");cell.ClipToBounds=true;
        if(!now)Hover(cell,p.Tint(p.Accent,.052));
        Click(cell,()=>{if(events.Count==0)Edit(date,null);else Agenda(date);});
        var heading=new DockPanel{LastChildFill=true,Height=head};
        var day=T(date.Day.ToString(),now?Paint.On(p.Accent):other?p.Dim:weekend?p.Coral:p.Ink,mini?13:shortRow?14:16,true);
        day.HorizontalAlignment=HorizontalAlignment.Center;
        var badge=Box(day,now?p.Accent:null,15);
        badge.Height=mini?21:shortRow?24:27;badge.Width=now?badge.Height:date.Day<10?18:25;
        badge.VerticalAlignment=VerticalAlignment.Center;
        Dock(heading,badge);
        if(opt.MarkNotes&&journal.ContainsKey(Book.Key(date))){
            var marker=Btn("list","",()=>Journal(date),"查看每日总结",4,18);Dock(heading,marker,D.Right);
        }
        var plus=Btn("plus","",()=>Edit(date,null),"新建日程",0,mini?19:22);
        plus.Visibility=Visibility.Collapsed;Dock(heading,plus,D.Right);
        cell.MouseEnter+=delegate{plus.Visibility=Visibility.Visible;};
        cell.MouseLeave+=delegate{plus.Visibility=Visibility.Collapsed;};
        string lunar=opt.LunarDays?Book.LunarName(date,false):"";
        string festival=opt.Holiday?Book.Holiday(date):"";
        var caption=festival==""?lunar:festival;
        if(festival!=""&&lunar!=""&&w>=(now?76:69)+(lunar.Length+festival.Length)*11)caption=lunar+" · "+festival;
        if(now&&caption.Length<=3&&w>=133)caption="今天  "+caption;
        if(now&&caption=="")caption="今天";
        var subtitle=T(caption,now?p.Accent:festival!=""?(p.Night?"#EAC68C":"#995224"):p.Dim,11,now||festival!="");
        subtitle.Margin=M(4);
        string details=(now?"今天  ":"")+date.ToString("yyyy年M月d日")+"  "+Book.LunarName(date,true)+(festival==""?"":"  "+festival);
        Tip(heading,details);
        heading.Children.Add(subtitle);list.Children.Add(heading);
        foreach(Item ev in events)Stack(list,Chip(ev,w),opt.CardGap<0?4:opt.CardGap);
        outer.Child=cell;return outer;
    }
    string TagColor(Item ev){
        string c=Book.Str(ev.R,"tag_color");
        if(!Book.ColorOK(c))c=p.Accent;
        if(!p.Night&&Paint.Lum(c)>.65)c=Paint.Mix(c,p.Ink,.28);
        if(p.Night&&Paint.Lum(c)<.44)c=Paint.Mix(c,"#FFFFFF",.37);
        return ev.Done?p.Dim:c;
    }
    Border Chip(Item ev,double w){
        bool done=ev.Done;
        string c=TagColor(ev);
        var g=new DockPanel();
        var mark=Box(null,c,2);mark.Width=3;mark.Margin=M(0,2,0,2);mark.VerticalAlignment=VerticalAlignment.Stretch;
        var tick=Box(done?(UIElement)Icon("check",c,13):mark,null,4);tick.Width=14;
        var check=Icon("check",c,13);if(!done){
            tick.MouseEnter+=delegate{tick.Child=check;};tick.MouseLeave+=delegate{tick.Child=mark;};}
        Click(tick,()=>{if(Write(()=>Book.Toggle(ev)))Draw();});
        Tip(tick,done?"恢复为未完成":"标记完成");Dock(g,tick);
        var notes=new StackPanel();
        if(opt.Time&&ev.Time!=""||Book.Yes(ev.R,"is_countdown")||ev.Series||opt.Images&&Book.Str(ev.R,"image_path")!=""){
            var meta=new WrapPanel{Orientation=Orientation.Horizontal};
            if(opt.Time&&ev.Time!="")Add(meta,T(ev.Time+"  ",c,11,true));
            DateTime target;
            if(Book.Yes(ev.R,"is_countdown")&&Book.Parse(Book.Str(ev.R,"countdown_date"),out target)&&target>=today&&!done)
                Add(meta,T((target-today).Days==0?"今日":"D-"+(target-today).Days+"  ",c,11,true));
            if(ev.Series)Add(meta,Icon("repeat",c,12));
            if(opt.Images&&Book.Str(ev.R,"image_path")!=""){
                var pic=Photo(Book.Str(ev.R,"image_path"),56);
                if(pic!=null)Add(meta,new Image{Source=pic,Width=23,Height=20,Stretch=Stretch.UniformToFill},3);
            }
            if(meta.Children.Count>0){meta.Margin=M(1,0,0,2);notes.Children.Add(meta);}
        }
        string fg=done?p.Dim:p.Night?p.Tint(c,.91):Paint.Mix(c,p.Ink,.58);
        string caption=ResearchMark46(ev)+ev.Title.Replace("\r\n","\n").Replace('\r','\n');
        if(opt.Condense&&opt.LimitChars>0&&caption.Length>opt.LimitChars){
            var si=new System.Globalization.StringInfo(caption);
            if(si.LengthInTextElements>opt.LimitChars)caption=si.SubstringByTextElements(0,opt.LimitChars)+"…";
        }
        double size=opt.Size+opt.Tracking*.5;
        var title=T(caption,fg,size);
        title.Tag=ev;title.TextWrapping=TextWrapping.Wrap;title.TextTrimming=TextTrimming.None;
        title.LineHeight=Math.Round(size*opt.Leading/100.0,2);
        title.LineStackingStrategy=LineStackingStrategy.BlockLineHeight;
        TextOptions.SetTextFormattingMode(title,TextFormattingMode.Ideal);
        title.Margin=M(1);if(done)title.TextDecorations=TextDecorations.Strikethrough;
        notes.Children.Add(title);g.Children.Add(notes);
        var b=Box(g,p.Tint(c,done?.07:p.Night?.14:.135),6);
        double pad=2+opt.Density;
        b.Padding=M(0,pad,6,pad);
        Hover(b,p.Tint(c,.24));Tip(b,ev.Note);
        Click(b,()=>Edit(ev.Day,ev));
        b.MouseRightButtonUp+=(s,e)=>{e.Handled=true;Agenda(ev.Day);};
        return b;
    }
    int LifeCountCompleted(){
        int n=0;
        foreach(var pair in book.Rows){
            if(pair.Key!="__repeat__"){foreach(var row in pair.Value)if(Book.Yes(row,"done"))n++;continue;}
            foreach(var row in pair.Value){
                string marks=Book.Str(row,"studio_done");
                if(marks.Length>0)n+=1+marks.Count(ch=>ch=='|');
            }
        }
        return n;
    }
    bool Write(Action apply){
        string snapshot=Store.Json().Serialize(book.Rows);
        int previous=testing?0:LifeCountCompleted();
        try{apply();Store.Save(store.DataFile,book.Rows);}
        catch{
            book.Rows=Store.Json().Deserialize<Dictionary<string,List<Dictionary<string,object>>>>(snapshot);
            Dismiss();Draw();Warn("本次操作没有保存。请检查磁盘空间和本地文件夹权限。");return false;
        }
        SyncNotices49();
        if(!testing){
            var done=LifeCountCompleted();
            if(done!=previous)LifeMilestone("task");
            if(done>previous&&life.Words&&LifeVisualAllowed()&&!WeatherLifeQuiet&&(DateTime.Now-lifeLastDoneCaption).TotalSeconds>=45){
                lifeDoneCaption=Memory46Line("done");lifeDoneCaptionUntil=DateTime.Now.AddSeconds(8);
            }
        }
        return true;
    }
}
}
