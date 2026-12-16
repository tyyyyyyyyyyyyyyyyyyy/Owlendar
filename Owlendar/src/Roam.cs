using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
namespace OwlStudio {
partial class Main {
    [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int width,int height,uint flags);
    Window traveler;
    bool choosing;
    int tripId;
    bool OnTrip {get{return traveler!=null||choosing;}}
    Task<List<Point>> iconProbe;
    void Recall(){
        tripId++;choosing=false;
        if(traveler!=null)traveler.Close();
    }
    static Point Inside(Point pt,Rect area){
        return new Point(Math.Max(area.Left,Math.Min(area.Right,pt.X)),Math.Max(area.Top,Math.Min(area.Bottom,pt.Y)));
    }
    // Coordinates are physical pixels, measured at the bottom centre of the feet.
    List<Point> CellSpots(double side){
        var clear=new List<Point>();var spare=new List<Point>();
        double edge=pane==null?0:pane.ActualWidth+16;
        foreach(var b in bands.Values){
            double y=b.Offset.Y+b.Height-2;
            if(y>viewH||y<side+4)continue;
            for(int i=0;i<7;i++){
                double x=(i+.5)*viewW/7;
                if(pane!=null&&(pane.HorizontalAlignment==HorizontalAlignment.Left?x<edge+side*.5:x>viewW-edge-side*.5))continue;
                var outer=b.Grid.Children[i] as Border;
                var tile=outer==null?null:outer.Child as Border;
                double used=tile==null||tile.Child==null?b.Height:tile.Child.DesiredSize.Height;
                var pt=new Point(x,y);
                if(b.Height-used>side+2)clear.Add(pt);else spare.Add(pt);
            }
        }
        if(clear.Count>0)return clear;
        if(spare.Count>0){
            // Even in a packed month the top grid line leaves the day entries visible.
            var head=spare.Select(pt=>new Point(pt.X,-2)).Distinct().ToList();
            return head;
        }
        for(int col=1;col<6;col++)spare.Add(new Point((col+.5)*viewW/7,-2));
        return spare;
    }
    sealed class Leg {
        internal Point A,B;
        internal double Seconds,Wait,Bend,Heading;
        internal int Trick;
        internal Point Position(double u,Rect limit,bool ham){
            double t=u*u*(3-2*u),arc=Math.Sin(Math.PI*t);
            var delta=B-A;
            var bend=new Vector(-delta.Y,delta.X)/Math.Max(1,delta.Length);
            var pt=A+delta*t+bend*(arc*Bend);
            pt.Y+=arc*(ham?Math.Sin(2*Math.PI*t)*Bend*.26:-delta.Length*.15);
            return Inside(pt,limit);
        }
    }
    List<Leg> Route(Point start,List<Point> cells,List<Point> icons,Rect area,double side,bool preferIcon){
        var path=new List<Leg>();
        var stops=new List<Point>();
        bool icon=icons.Count>0&&(preferIcon||mix.Next(2)==0);
        if(icon)stops.Add(icons[mix.Next(icons.Count)]);
        int count=opt.TwoStops?2:1;
        while(stops.Count<count){
            var available=cells.Where(q=>area.Contains(q)&&(q-start).Length>side*.9&&stops.All(pt=>(q-pt).Length>side*1.4)).ToList();
            if(available.Count==0)break;
            stops.Add(available[mix.Next(available.Count)]);
        }
        if(stops.Count==0)stops.Add(new Point(area.Left+area.Width*(.3+.5*mix.NextDouble()),area.Bottom));
        if(icon&&!preferIcon&&mix.Next(2)==0)stops.Reverse();
        stops.Add(start);
        int special=opt.TrickRate==0?-1:stops.Count>2?mix.Next(2):mix.Next(2)==0?0:-1;
        Point prev=start;
        for(int i=0;i<stops.Count;i++){
            var pt=stops[i];var delta=pt-prev;
            double seconds=Math.Max(1.05,Math.Min(4.6,delta.Length/(side*(IsMouse?3.8:IsHam?3.45:4.8))+.47));
            path.Add(new Leg{A=prev,B=pt,Seconds=seconds,Heading=delta.X<0?-1:1,
                Bend=(mix.NextDouble()-.5)*Math.Min(delta.Length*.6,side*2.8),
                Trick=i==special?PickTrick():0,Wait=i==stops.Count-1?0:i==special?2.75:1.65+mix.NextDouble()*.62});
            prev=pt;
        }
        return path;
    }
    static Point Place(Bird pet,List<Leg> legs,Rect area,double seconds){
        foreach(var leg in legs){
            if(seconds<leg.Seconds){
                double u=seconds/leg.Seconds;
                double strength=Math.Min(1,Math.Min(seconds,leg.Seconds-seconds)/.22);
                double cycle=2*Math.PI*seconds*(pet.RodentMouse?3.05:pet.Coat>=0?2.6:2.15);
                pet.Pose(strength,leg.Heading,cycle,0,0);
                return leg.Position(u,area,pet.Coat>=0);
            }
            seconds-=leg.Seconds;
            if(seconds<leg.Wait){
                if(leg.Trick>0)pet.Perform(leg.Trick,seconds/leg.Wait);else pet.Pose(0,leg.Heading,0,seconds,leg.Wait);return leg.B;
            }
            seconds-=leg.Wait;
        }
        pet.Pose(0,1,0,0,0);return legs.Last().B;
    }
    async void Roam(bool preferIcon=false,bool manual=true){
        if(testing||OnTrip||!IsVisible||!LifeVisualAllowed(manual)||Focusing||LifeVisiting)return;
        LifeEndCompanionVisuals();
        int id=++tripId;lastTrip=DateTime.Now;choosing=true;
        try{
            StopGesture();StopMotion();UpdateLayout();
            var start=bird!=null?bird.PointToScreen(new Point(bird.ActualWidth*.5,bird.ActualHeight*.98)):root.PointToScreen(new Point(64,90));
            var screen=System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((int)start.X,(int)start.Y)).WorkingArea;
            double unit=PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11;
            double side=bird!=null&&bird.ActualHeight>0?bird.ActualHeight:opt.OwlSize*1.15;
            double size=side*unit;
            if(screen.Width<2*size||screen.Height<1.5*size)return;
            var area=new Rect(screen.Left+size*.56,screen.Top+size*1.02,screen.Width-1.12*size,screen.Height-1.10*size);
            start=Inside(start,area);
            var cells=CellSpots(side).Select(q=>viewport.PointToScreen(q)).ToList();
            var icons=new List<Point>();
            if(opt.VisitIcons&&WindowState!=WindowState.Maximized&&(iconProbe==null||iconProbe.IsCompleted)){
                iconProbe=Task.Run(()=>DesktopSpots.Read(area,size));
                if(await Task.WhenAny(iconProbe,Task.Delay(450))==iconProbe&&iconProbe.Status==TaskStatus.RanToCompletion)icons=iconProbe.Result;
            }
            if(id!=tripId||!IsVisible||!LifeVisualAllowed(true)||Focusing)return;
            var path=Route(start,cells,icons,area,size,preferIcon);
            ShowTraveler(side,unit,path,area);
        }catch(Exception){if(tripId==id){Recall();if(!testing)Warn("这次没能出发。请把日历移到屏幕内再试一次。");}}
        finally{if(tripId==id)choosing=false;}
    }
    Bird TravelingBird(double side){
        var pet=MakeBird(side);pet.Width=side*188/104;pet.Height=side*132/104;pet.Animated=true;return pet;
    }
    void ShowTraveler(double side,double unit,List<Leg> path,Rect area){
        var pet=TravelingBird(side);
        Point home=path[0].A;
        var overlay=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false,ShowActivated=false,
            WindowStartupLocation=WindowStartupLocation.Manual,AllowsTransparency=true,Background=Brush("#00000000"),Topmost=true,
            Width=pet.Width,Height=pet.Height,Content=pet,Left=home.X/unit-pet.Width*.5,Top=home.Y/unit-side*120/104};
        var watch=new Stopwatch();
        double total=path.Sum(leg=>leg.Seconds+leg.Wait);
        IntPtr native=IntPtr.Zero;
        Action<Point> move=pt=>SetWindowPos(native,IntPtr.Zero,(int)Math.Round(pt.X-pet.Width*unit*.5),
            (int)Math.Round(pt.Y-side*unit*120/104),0,0,0x15);
        EventHandler frame=null;
        frame=(s,e)=>{
            double t=watch.Elapsed.TotalSeconds;
            if(t>=total||!LifeVisualAllowed(true)||Focusing){overlay.Close();return;}
            move(Place(pet,path,area,t));
        };
        Click(pet,()=>{overlay.Close();Wake(true);});
        overlay.Closed+=delegate{
            CompositionTarget.Rendering-=frame;watch.Stop();traveler=null;
            lastTrip=DateTime.Now;if(bird!=null)bird.Opacity=1;
        };
        traveler=overlay;
        native=new WindowInteropHelper(overlay).EnsureHandle();
        pet.Pose(0,1,0,0,0);if(!testing)overlay.Show();move(home);
        if(bird!=null)bird.Opacity=0;
        watch.Start();CompositionTarget.Rendering+=frame;
    }
}
}
