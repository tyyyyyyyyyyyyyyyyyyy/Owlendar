using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Linq;
using System.IO;
using System.Diagnostics;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    static readonly string[] groups={"喝点水","走动一下","看看远处","放松肩背","慢慢呼吸","水果时间","小小成就","观察游戏","毛茸茸来信","快乐片刻","灵感便签","温柔暂停"};
    static readonly string[][] lines={
        new[]{"杯子还在手边吗？喝两口水吧。","给自己倒杯水，顺便换换姿势。","小咕来碰杯啦。先喝口水再继续？","趁这一页看完，给水杯续上水吧。","把杯子放到伸手就能拿到的地方。","停一小会儿，慢慢喝几口温水。"},
        new[]{"站起来，到窗边看一眼外面的天。","起来走一圈再回来，进度还在这儿。","让椅子休息一下，去门口走几步吧。","下一件事开始前，站起来伸个懒腰。","把脚踩稳，起身换个地方站一会儿。","去看看窗边的植物，顺便活动活动。"},
        new[]{"把目光移到窗外，找找最远的那棵树。","离开屏幕一小会儿，眨几下眼睛。","看看房间另一端，慢慢数到二十。","找一找远处有什么绿色的东西。","闭眼歇一会儿，听听周围的声音。","放下鼠标，看看远处天空的颜色。"},
        new[]{"肩膀是不是又抬高了？轻轻放下来。","松开握鼠标的手，把手指慢慢张开。","调整一下坐姿，让后背靠一靠椅背。","手离开键盘，轻轻甩甩手腕吧。","把双脚放平，找个舒服的坐姿。","下巴松一松，肩膀也一起放松。"},
        new[]{"慢慢吸气，再轻轻呼出来。休息一下。","留半分钟，安静地听一听自己的呼吸。","不用赶，做两次舒服的深呼吸吧。","吸气时放松双手，呼气时放松肩膀。","暂停一下，跟着自己的节奏慢慢呼吸。","先伸个懒腰，再自在地呼吸几次。"},
        new[]{"有喜欢的水果吗？洗一点当作小休。","起身去看看，今天有没有新鲜水果。","想吃点东西的话，切几片苹果吧。","给自己留个水果时间，离开屏幕慢慢吃。","来点当季水果？顺便去洗个手吧。","抽一分钟，准备一小份喜欢的水果。"},
        new[]{"回想一下今天的小进展，哪件让你最开心？","做完一件小事也算数。还记得刚刚做完的那件吗？","给今天的自己留一句很短的表扬吧。","有个问题比早上更清楚了吗？那就是进展。","划掉一件已经完成的小事，欣赏一下那个勾。","今天学到的一个新词，也值得收藏。"},
        new[]{"如果给今天拍张照片，你会选哪一幕？","找一件圆滚滚的东西，和我的脸比一比。","看看窗外，给今天的天空取个名字。","挑一个你最喜欢的颜色，找找它藏在哪里。","找找桌面上最有故事的小物件。","听一听，现在离你最远的声音是什么？"},
        new[]{"团子把一颗瓜子藏进了今天的口袋。","小咕刚巡完一圈，批准你发会儿呆。","团子正在洗脸，你也休息一小会儿吧。","一只毛茸茸的小家伙来送你一颗星。","团子举起小爪子，想和你击个掌。","小咕把今天的好心情寄到你桌面啦。"},
        new[]{"放一首喜欢的歌，听完再继续。","有空给喜欢的人发一句问候吧。","给自己安排一件下班后的小期待。","想想最近一次让你笑出声的事。","把桌边一件物品放回原位，小小地清爽一下。","挑一张喜欢的照片，看上几秒。"},
        new[]{"先做最小的一步，剩下的稍后再想。","卡住的地方可以先记下，带到组会上讨论。","趁还记得，写下刚才发现的一个细节。","给今天的发现起个小标题吧。","记录一句下次从哪里继续，再放心休息。","留一个问题给明天的自己，不用现在全解决。"},
        new[]{"眼前这件事可以慢慢做。","这一刻只管休息，不必把休息也变成任务。","忙了一阵了，给自己一点空白。","现在没有答案的事，可以先放一放。","今天辛苦啦。给自己一个小小的拥抱。","休息不用等到所有事情都做完。"}
    };
    public class TipBag {public int[] Order=new int[0];public int Index=0;}
    TipBag bag;
    readonly Random mix=new Random();
    int NextTip(){
        string file=Path.Combine(store.Root,"rest-cycle.json");
        if(bag==null){
            try{if(File.Exists(file))bag=Store.Read<TipBag>(file);}catch{}
            if(bag==null||bag.Order==null||bag.Order.Length!=72||bag.Index<0||bag.Order.Distinct().Count()!=72||bag.Order.Any(i=>i<0||i>=72))bag=new TipBag();
        }
        if(bag.Index>=bag.Order.Length){
            int last=bag.Order.Length==0?-1:bag.Order.Last()/6;
            var pools=groups.Select(g=>Enumerable.Range(0,6).OrderBy(i=>mix.Next()).ToArray()).ToArray();
            bag=new TipBag{Order=new int[72]};
            for(int i=0;i<6;i++){
                int[] ids=Enumerable.Range(0,12).OrderBy(j=>mix.Next()).ToArray();
                if(ids[0]==last){ids[0]=ids[1];ids[1]=last;}
                for(int j=0;j<12;j++)bag.Order[12*i+j]=6*ids[j]+pools[ids[j]][i];
                last=ids[11];
            }
        }
        int next=bag.Order[bag.Index++];
        try{Store.Save(file,bag);}catch{}
        return next;
    }

    const double RestCardWidth=326;
    Window rest;
    void PlaceRest(){
        if(rest==null)return;
        Rect work=SystemParameters.WorkArea;
        var face=(FrameworkElement)rest.Content;
        face.Measure(new Size(RestCardWidth,double.PositiveInfinity));
        bool side=alerts.Count>0&&work.Width>=PlanCardWidth+RestCardWidth+44;
        rest.Left=Math.Max(work.Left+8,work.Right-RestCardWidth-18-(side?PlanCardWidth+12:0));
        // On a narrow display, use the top-right to keep the lower plan card clear.
        rest.Top=alerts.Count>0&&!side?work.Top+12:Math.Max(work.Top+12,work.Bottom-face.DesiredSize.Height-18);
    }
    DateTime deferred=DateTime.MinValue;
    bool TimeForRest(DateTime now){
        if(Focusing||!opt.Tips||rest!=null||now.Hour<8||now.Hour>=23)return false;
        return deferred!=DateTime.MinValue?now>=deferred:(now-lastTip).TotalMinutes>=opt.TipMinutes;
    }
    string TipText(int k){
        if(IsMouse&&k/6==8)return PetName+new[]{"夹好书签，等你休息回来。","转了转耳朵，想听你说一件今天的好事。","探出脑袋，陪你一起看向窗外。","把一颗新发现的小星星送给你。","抱着一颗玉米粒，邀请你一起歇一会儿。","在本子上给你盖了个小爪印。"}[k%6];
        if(!IsHam&&k/6==8){
            if(k%6==0)return PetName+"叼来一片星光，送给认真工作的你。";
            if(k%6==2)return PetName+"在梳羽毛，你也放松一下肩膀吧。";
            if(k%6==4)return PetName+"伸出小翅膀，想和你击个掌。";
        }
        return System.Text.RegularExpressions.Regex.Replace(lines[k/6][k%6],"团子|小咕",m=>PetName);
    }
    Border RestContent(int k,Action close,Action later,out Border meter){
        var stack=new StackPanel();
        int style=opt.RestStyle==3?k%3:opt.RestStyle;
        string accent=style==0?p.Accent:style==1?(p.Night?"#FFB7C6":"#A53C63"):(p.Night?"#7CE0BF":"#1C7360");
        var head=new DockPanel();
        Dock(head,Btn("close","",close,"关闭",0,24),D.Right);
        Dock(head,MakeBird(42),D.Left,8);
        var copy=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        Stack(copy,T(PetName+"  ·  "+groups[k/6],accent,12,true));
        var line=T(TipText(k),p.Ink,14,true);line.TextWrapping=TextWrapping.Wrap;line.LineHeight=21;
        Stack(copy,line,5);head.Children.Add(copy);stack.Children.Add(head);
        var tools=RowPanel();tools.HorizontalAlignment=HorizontalAlignment.Right;
        Add(tools,Btn("clock","10 分钟后",later,"稍后再提醒",0,28,12));
        Add(tools,Btn("check","好呀",close,"",4,28,12),6);Stack(stack,tools,9);
        var track=Box(null,p.Line,2);track.Height=3;meter=Box(null,p.Accent,2);
        meter.RenderTransformOrigin=new Point(0,.5);track.Child=meter;Stack(stack,track,10);
        var tile=Box(stack,p.Panel,style==1?23:13,11);tile.Background=new LinearGradientBrush(Paint.C(p.Tint(accent,.14)),Paint.C(p.Panel),30);meter.Background=Brush(accent);tile.BorderThickness=new Thickness(1);tile.BorderBrush=Brush(p.Tint(p.Accent,.46));
        return tile;
    }
    void RestNotice(bool demo){
        if(testing)return;
        if(rest!=null)rest.Close();
        if(!demo){lastTip=DateTime.Now;deferred=DateTime.MinValue;}
        var popup=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brush("#00000000"),
            Topmost=true,ShowActivated=false,ShowInTaskbar=false,FontFamily=FontFamily,Width=RestCardWidth,SizeToContent=SizeToContent.Height};
        rest=popup;
        Border meter;
        var face=RestContent(demo?mix.Next(72):NextTip(),popup.Close,()=>{
            deferred=DateTime.Now.AddMinutes(10);popup.Close();
        },out meter);
        var bar=new ScaleTransform(1,1);meter.RenderTransform=bar;popup.Content=face;
        PlaceRest();
        var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(45)};
        int seconds=opt.TipSeconds;double left=seconds,prior=0;
        var elapsed=Stopwatch.StartNew();
        timer.Tick+=delegate{
            double now=elapsed.Elapsed.TotalSeconds;
            if(!popup.IsMouseOver)left-=now-prior;
            prior=now;
            if(left<=0){popup.Close();return;}
            bar.ScaleX=left/seconds;
        };
        popup.Closed+=delegate{timer.Stop();elapsed.Stop();rest=null;};
        popup.Show();face.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(120)));timer.Start();
    }
    void RestSettings(){
        var g=Open(PetName+"  ·  休息提醒",RestSettings);
        Stack(g,Btn("back","返回休息与情绪陪伴",LifeRestPanel,"",0,28),3);
        Switch(g,"开启桌面置顶提醒",opt.Tips,v=>{
            opt.Tips=v;lastTip=DateTime.Now;deferred=DateTime.MinValue;
            if(!v&&rest!=null)rest.Close();Change();
        });
        Info(g,"每天 08:00 至 23:00，日历最小化也能看到。卡片不会抢走正在输入的焦点，倒计时结束自动关闭；悬停时暂停倒计时，不影响计划提醒。");
        Gauge(g,"提醒间隔",opt.TipMinutes,5,120,5," 分钟",v=>{opt.TipMinutes=v;lastTip=DateTime.Now;});
        Gauge(g,"卡片停留",opt.TipSeconds,Options.RestSecondsMin,Options.RestSecondsMax,1," 秒",v=>opt.TipSeconds=v);
        Label(g,"卡片样式");Stack(g,Choice(new[]{"跟随主题","樱桃","薄荷","轮换"},opt.RestStyle,i=>{opt.RestStyle=i;Change();}),6);
        Stack(g,Btn("bell","试一条提醒",()=>RestNotice(true),"预览不会占用这一轮内容",2,38),18);
        Info(g,"身体放松、好心情、宠物来信、灵感等共 72 条，轮完再换一轮。暂时忙可以点「10 分钟后」。",15);
    }
}
}
