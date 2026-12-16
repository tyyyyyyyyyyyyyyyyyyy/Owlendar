using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
static class Closet {
    public static readonly string[] Layers={"衣服","帽子","眼镜与耳机","发饰","领饰","氛围"};
    public static readonly string[] Clothes={"无","海盐水手","莓果纱裙","森林背带","星夜披风","学院制服","雪花毛衣","樱花和服","蜂蜜围裙","柠檬雨衣","蝴蝶礼裙","西部牛仔","奶茶格裙","向日葵裙","竹影汉服","星际制服","锦鲤唐装","白大褂","学士服","针织背心","观星斗篷","藏蓝棒球夹克","墨绿工装","炭灰西装","深海牛仔"};
    public static readonly string[] Names={"无","圆眼镜","皇冠","领结","生日帽","耳机","光环","围巾","贝雷帽","樱花","小芽","星章",
        "水手帽","草帽","巫师帽","毛线帽","奶油帽","金丝镜","爱心镜","单片镜","草莓","丝带","雏菊","星月夹","珍珠链","铃铛","花领巾","萤火","桃心","飘雪","彩虹","小鸭帽","蝶舞冠","牛仔帽","格纹帽","花环","竹叶笠","飞行帽","福气帽","幸运草","蓝蝴蝶","小领带","如意结","学士帽","星月帽","护目镜","原子夹","铅笔夹","怀表","工牌","星轨","原子","泡泡","樱雨","音符","流星","彩屑","竹叶","小鱼","橘片","蝴蝶","灯笼","圣诞帽","醒狮帽","元宵帽","竹叶帽","星簪","月兔帽","南瓜帽","礼帽","烟花"};
    public static readonly int[][] Items={
        Enumerable.Range(1,Clothes.Length-1).ToArray(),new[]{2,8,4,12,13,14,15,16,31,32,33,34,35,36,37,38,43,44},
        new[]{1,5,17,18,19,45},new[]{9,10,20,21,22,23,39,40,46,47},new[]{3,7,11,24,25,26,41,42,48,49},new[]{6,27,28,29,30,50,51,52,53,54,55,56,57,58,59,60,61,70}
    };
    public static readonly int[][] Sets={
        new[]{1,12,0,23,0,0},new[]{2,8,0,20,24,28},new[]{3,13,0,22,25,27},new[]{4,14,19,0,11,27},
        new[]{5,8,17,0,3,0},new[]{6,15,0,0,7,29},new[]{7,0,0,9,0,28},new[]{8,16,0,20,0,0},
        new[]{9,31,0,0,0,0},new[]{10,32,0,40,24,27},new[]{11,33,0,0,26,0},new[]{12,34,17,0,41,0},
        new[]{13,35,0,0,0,27},new[]{14,36,0,39,0,0},new[]{15,37,0,23,0,29},new[]{16,38,0,0,42,0},
        new[]{17,0,17,46,0,51},new[]{18,43,0,0,0,56},new[]{19,34,1,47,0,57},new[]{20,44,19,0,0,50},
        new[]{17,0,45,0,49,52},new[]{19,8,0,46,48,54},new[]{20,0,0,23,11,55},new[]{18,0,17,47,41,53},
        new[]{21,37,0,0,0,0},new[]{22,0,0,0,49,0},new[]{23,0,17,0,41,0},new[]{24,33,0,0,48,0}
    };
    public static readonly string[] SetNames={"海风","莓莓","郊游","星术师","书院","初雪","花见","甜点师","雨天","蝶梦","西部","奶茶","向阳","竹林","星际","锦鲤","研究员","毕业啦","读书日","看星星","实验课","钟楼","天文台","答辩日","球场夜风","山野工装","墨灰正装","深海牛仔"};
    public static int[] Read(int[] values,int old){
        var result=new int[Items.Length];
        for(int i=0;i<result.Length;i++){
            int value=values!=null&&values.Length==result.Length?values[i]:i>0?old:0;
            if(Items[i].Contains(value))result[i]=value;
        }
        return result;
    }
}
partial class Main {
    int closetTab;
    int seasonPage=1;
    void SelectWardrobePage(int page){seasonPage=page;Wardrobe();}
    int[] CurrentLook(){
        return LayersFor(opt.PetType);
    }
    void Wear(int[] chosen){
        PutOn(Favorite.Snapshot(chosen,null));
    }
    void ToggleLayer(int layer,int item){
        var look=CurrentStyle();look.Layers[layer]=look.Layers[layer]==item?0:item;look.Tints[layer]="";
        if(layer==5)look.Auras[0]=LifeAuraStyle.Legacy(look.Layers[5],"");
        PutOn(look);
    }
    void LayerPage(StackPanel g,Bird preview){
        var look=CurrentLook();
        var row=new DockPanel();
        if(seasonPage!=3){
            Dock(row,Btn("heart",TodayCostume>=0?"我的收藏":"收藏这套",()=>OpenTab(4),TodayCostume>=0?"管理日常穿搭":"连同当前配色一起保存",4,28,12),D.Right);
            Dock(row,Btn("","清空",()=>Wear(new int[6]),"脱下全部衣服和配饰",1,26,12),D.Right);
            if(previousStyle[opt.PetType]!=null)Dock(row,Btn("reset","撤销",()=>PutOn(previousStyle[opt.PetType]),"切换到上一次搭配",0,26,12),D.Right,6);
        }
        row.Children.Add(T(seasonPage==3?"节日试衣间":"一键搭配",p.Ink,14,true));Stack(g,row);
        Stack(g,Choice(new[]{"经典","四季","校园","节日限定","利落衣橱"},seasonPage,SelectWardrobePage,3),6);
        if(seasonPage==3){HolidayPage(g,preview);return;}
        int start=seasonPage==4?24:seasonPage*8;
        int count=Math.Min(8,Closet.Sets.Length-start);
        var grid=Matrix(4,(count+3)/4);
        for(int k=0;k<count;k++){
            int i=k+start;var demo=MakeBird(52);demo.Dress=Closet.Sets[i];demo.Tints=new string[6];demo.Aura46=null;
            var style=new StackPanel();style.Children.Add(demo);
            var name=T(Closet.SetNames[i],p.Ink,12);name.HorizontalAlignment=HorizontalAlignment.Center;style.Children.Add(name);
            var sample=Box(style,CurrentStyle().Same(Favorite.Snapshot(Closet.Sets[i],null))?p.Tint(p.Accent,.25):p.Hover,9,4);
            sample.Margin=new Thickness(2);Hover(sample,p.Tint(p.Accent,.33));
            Click(sample,()=>Wear(Closet.Sets[i]));Put(grid,sample,k%4,k/4);
        }
        Stack(g,grid,8);Info(g,"单品可叠穿，再点取下。点「调色」改变单品颜色。",8);
        for(int k=0;k<Closet.Items.Length;k++){
            int layer=k;var group=Closet.Items[layer];
            Label(g,layer==5?"经典氛围 · 第一层":Closet.Layers[layer],10);
            if(layer==5)Stack(g,Btn("","双层搭配与 20 款新氛围",()=>OpenTab(6),"调色、透明度、速度和环绕范围",4,31,12),4);
            int cols=group.Length%4==0?4:group.Length==10?5:group.Length==18?6:3;
            Stack(g,Choice(group.Select(n=>layer==0?Closet.Clothes[n]:Closet.Names[n]).ToArray(),
                Array.IndexOf(group,look[layer]),idx=>ToggleLayer(layer,group[idx]),cols),4);
        }
    }
    void OpenTab(int tab){
        closetTab=tab;editingId="";Dismiss();Wardrobe();
    }
    void Wardrobe(){
        var g=Open("伙伴装扮",Wardrobe,true,414);
        var wrap=(DockPanel)scroller.Parent;
        var pinned=new StackPanel{Margin=M(16,10,16,0)};
        wrap.Children.Remove(scroller);Dock(wrap,pinned,D.Top);wrap.Children.Add(scroller);
        var preview=MakeBird(H<550?80:116);auraStage46=new WeakReference(preview);
        var display=new DockPanel{LastChildFill=true};
        var stage=Box(preview,p.Tint(p.Accent,.07),12,5);stage.Width=H<550?108:146;
        Dock(display,stage,D.Left,10);
        var commands=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        var names=new[]{NicknameFor(0),NicknameFor(1),NicknameFor(2)};
        var pets=Choice(names.Select(n=>n.Length>4?n.Substring(0,3)+"…":n).ToArray(),opt.PetType,i=>{if(seasonPage<3)seasonPage=i==2?2:1;LifeSwitch(i);});
        for(int i=0;i<3;i++)Tip((FrameworkElement)pets.Children[i],names[i]);Stack(commands,pets);
        Stack(commands,Btn("","让"+PetName+TripVerb,()=>{Recall();Dismiss();Roam();},"",4,33),6);
        if(H>=550)Stack(commands,Btn("","随机小动作",()=>PreviewGesture(preview,PickTrick()),"",1,30,12),6);
        display.Children.Add(commands);pinned.Children.Add(display);
        Stack(pinned,Btn("heart","双击惊喜  ·  三连点表情  ·  五连点出门   ›   操作指南",LifeActionPanel,"长按、拖动与 Shift 点击说明",4,26,11.8),5);
        int[] tabs={0,6,5,4,1,2,3};
        Stack(pinned,Choice(new[]{"穿搭","氛围","调色","收藏","毛色","动作","漫游"},Array.IndexOf(tabs,closetTab),i=>OpenTab(tabs[i])),10);
        if(TodayCostume>=0||IsFestivalDay&&DayStyle.Festival){
            bool active=TodayCostume>=0;
            Stack(pinned,Btn("",active?HolidayNames[TodayCostume]+"限定  ·  今天穿回常服":"恢复今天的节日限定",()=>{
                DayStyle.SkipFestival=active?Book.Key(today):"";if(active)DayStyle.Date=Book.Key(today);Change();
            },"",4,27,12),4);
        }
        if(closetTab==0)LayerPage(g,preview);
        else if(closetTab==1)ColorsPage(g,preview);
        else if(closetTab==2)TricksPage(g,preview);
        else if(closetTab==4)FavoritesPage(g);
        else if(closetTab==5)DyePage(g);
        else if(closetTab==6)AuraPage46(g,preview);
        else TravelPage(g);
    }
}
}
