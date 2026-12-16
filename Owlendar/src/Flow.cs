using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
namespace OwlStudio {
partial class Main {
    sealed class WeekStrip {
        public Grid Grid;
        public int Count,Done;
        public double Height;
        public TranslateTransform Offset=new TranslateTransform();
    }
    Canvas viewport;
    readonly TextBlock[] dayTags=new TextBlock[7];
    DateTime? taggedWeek;
    TextBlock progressText,periodText,monthText;
    Border progressLine;
    readonly Dictionary<DateTime,WeekStrip> bands=new Dictionary<DateTime,WeekStrip>();
    DateTime topWeek,baseWeek,lastWeek;
    double topInset,viewW,viewH,floorH,remaining;
    bool animating,previousStream;
    int previousMode=-1;
    long frameAt;
    void ResetScroll(){StopMotion();topInset=0;topWeek=DateTime.MinValue;}
    void StopMotion(){
        if(animating)CompositionTarget.Rendering-=ScrollFrame;
        animating=false;remaining=0;
    }
    void BuildAgendaSurface(double chrome){
        if(first!=baseWeek||previousStream!=opt.Stream||previousMode!=opt.Weeks)topInset=0;
        if(opt.Stream&&topWeek!=first)topInset=0;
        if(opt.Stream||first!=baseWeek||previousStream!=opt.Stream||previousMode!=opt.Weeks)topWeek=first;
        previousStream=opt.Stream;previousMode=opt.Weeks;
        baseWeek=first;lastWeek=opt.Stream?Week(new DateTime(2199,12,31)):first.AddDays((rows-1)*7);
        if(topWeek>lastWeek||topWeek<baseWeek)topWeek=first;
        taggedWeek=null;viewport=new Canvas{Background=Brush(p.Panel),ClipToBounds=true};
        var frame=Box(viewport,p.Panel,10);
        frame.BorderThickness=new Thickness(1);frame.BorderBrush=Brush(p.Line);frame.Margin=M(16,0,16);
        viewport.SizeChanged+=(s,e)=>{
            if(s!=viewport||e.NewSize.Width<100||e.NewSize.Height<20)return;
            viewport.Clip=new RectangleGeometry(new Rect(e.NewSize),9,9);
            if(Math.Abs(viewW-e.NewSize.Width)>.9||Math.Abs(viewH-e.NewSize.Height)>.9)Reflow(e.NewSize.Width,e.NewSize.Height);
        };
        layout.PreviewMouseWheel+=(s,e)=>{
            if(pane!=null||e.Delta==0)return;
            e.Handled=true;Nudge(-e.Delta/120.0*Math.Max(50,Math.Min(110,viewH*.185)));
        };
        Put(layout,frame,0,2);
        Reflow(Math.Max(100,W-34-root.Margin.Left*2),Math.Max(24,H-chrome-root.Margin.Top*2));
    }
    void Reflow(double width,double height){
        viewport.Children.Clear();bands.Clear();
        viewW=width;viewH=height;
        floorH=opt.Stream?Math.Min(220,Math.Max(98,Math.Floor(viewH/3))):Math.Floor(viewH/rows);
        if(!opt.Stream)for(int i=0;i<rows;i++)Band(baseWeek.AddDays(7*i));
        topInset=Math.Max(0,Math.Min(topInset,Band(topWeek).Height-1));
        PositionWeeks();
    }

    WeekStrip Band(DateTime start){
        WeekStrip strip;
        if(bands.TryGetValue(start,out strip))return strip;
        strip=new WeekStrip{Grid=Matrix(7,0)};
        var grid=strip.Grid;
        grid.Width=viewW;grid.MinHeight=floorH;
        grid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto,MinHeight=floorH});
        grid.RenderTransform=strip.Offset;
        for(int col=0;col<7;col++){
            var d=start.AddDays(col);
            var events=book.On(d).OrderBy(i=>i.Done).ThenBy(i=>i.Time==""?"99":i.Time).ToList();
            strip.Count+=events.Count;strip.Done+=events.Count(i=>i.Done);
            if(opt.Hide)events.RemoveAll(i=>i.Done);
            Put(grid,Cell(d,events,col,viewW/7,floorH),col);
        }
        viewport.Children.Add(grid);
        grid.Measure(new Size(viewW,double.PositiveInfinity));
        strip.Height=Math.Max(1,Math.Ceiling(grid.DesiredSize.Height));
        grid.Height=strip.Height;
        grid.RowDefinitions[0].Height=new GridLength(1,GridUnitType.Star);
        bands.Add(start,strip);
        return strip;
    }
    DateTime Earliest(){return opt.Stream?Week(new DateTime(1901,1,1)):baseWeek;}
    double AvailableAhead(){
        double space=-topInset;
        for(var d=topWeek;d<=lastWeek&&space<viewH+1;d=d.AddDays(7))space+=Band(d).Height;
        return space-viewH;
    }
    void Shift(double distance){
        topInset+=distance;
        while(topInset<0&&topWeek>Earliest()){topWeek=topWeek.AddDays(-7);topInset+=Band(topWeek).Height;}
        while(topWeek<lastWeek&&topInset>=Band(topWeek).Height){
            topInset-=Band(topWeek).Height;topWeek=topWeek.AddDays(7);
        }
        topInset=Math.Max(0,topInset);
    }
    void PositionWeeks(){
        double excess=AvailableAhead();
        if(excess<0)Shift(excess);
        DateTime? tag=topInset>=30&&Band(topWeek).Height-topInset>=20?(DateTime?)topWeek:null;
        if(tag!=taggedWeek){
            taggedWeek=tag;
            for(int i=0;i<7;i++){
                var dt=topWeek.AddDays(i);
                dayTags[i].Text="周"+days[(int)dt.DayOfWeek]+(tag.HasValue?"   "+dt.ToString("M/d",System.Globalization.CultureInfo.InvariantCulture):"");
            }
        }
        var end=topWeek;double pos=-topInset;int done=0,total=0,n=0;
        for(var date=topWeek;date<=lastWeek&&pos<viewH-.01;date=date.AddDays(7)){
            var b=Band(date);b.Offset.Y=pos;
            if(n==0)sheet=b.Grid;
            end=date;pos+=b.Height;n++;
            done+=b.Done;total+=b.Count;
        }
        if(opt.Stream){
            first=topWeek;rows=Math.Max(n,1);baseWeek=topWeek;
            if(Week(anchor)!=first)anchor=first.AddDays(3);
            string next=anchor.ToString("yyyy 年 M 月");
            if(monthText.Text!=next)monthText.Text=next;
        }
        foreach(var key in bands.Keys.ToArray()){
            if(key>=topWeek&&key<=end)continue;
            var b=bands[key];
            if(opt.Stream&&(key<topWeek.AddDays(-7)||key>end.AddDays(7))){viewport.Children.Remove(b.Grid);bands.Remove(key);}
            else b.Offset.Y=key<topWeek?-b.Height-2:viewH+2;
        }
        if(!opt.Stream){
            done=bands.Values.Sum(x=>x.Done);total=bands.Values.Sum(x=>x.Count);
        }
        string msg=string.Format("已完成  {0} / {1}",done,total);
        if(progressText.Text!=msg)progressText.Text=msg;
        progressLine.Width=total==0?0:Math.Round((compact?55.0:85.0)*done/total);
        var range=first.ToString("M月d日")+"  –  "+first.AddDays(rows*7-1).ToString("M月d日");
        if(periodText.Text!=range)periodText.Text=range;
    }
    void Advance(double amount){
        Shift(amount);
        PositionWeeks();
    }
    void Nudge(double amount){
        if(amount==0||viewport==null)return;
        Recall();
        if(!opt.Stream&&!animating){
            bool before=amount<0&&topWeek==baseWeek&&topInset<.05;
            bool after=amount>0&&AvailableAhead()<=.05;
            if(before||after){
                Move(amount<0?-1:1);
                if(before){topWeek=lastWeek;topInset=Band(lastWeek).Height;PositionWeeks();}
                return;
            }
        }
        if(Math.Sign(remaining)!=Math.Sign(amount))remaining=0;
        remaining=Math.Max(-viewH*2.5,Math.Min(viewH*2.5,remaining+amount));
        if(!animating){
            frameAt=Stopwatch.GetTimestamp();animating=true;
            CompositionTarget.Rendering+=ScrollFrame;
        }
    }
    void ScrollFrame(object sender,EventArgs args){
        long now=Stopwatch.GetTimestamp();
        double dt=Math.Min(.05,Math.Max(.001,(now-frameAt)/(double)Stopwatch.Frequency));
        frameAt=now;
        SmoothStep(dt);
    }
    void SmoothStep(double dt){
        if(pane!=null||WindowState==WindowState.Minimized){StopMotion();return;}
        double step=remaining*(1-Math.Exp(-dt*21));
        if(Math.Abs(remaining)<.5)step=remaining;
        var prev=topWeek;double y=topInset;
        remaining-=step;Advance(step);
        if(Math.Abs(remaining)<.001||prev==topWeek&&Math.Abs(y-topInset)<.0001)StopMotion();
    }
}
}
