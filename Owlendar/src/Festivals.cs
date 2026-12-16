using System;
using System.Windows;
using System.Windows.Controls;
namespace OwlStudio {
partial class Main {
    static readonly string[] HolidayNames={"圣诞","春节","元宵","端午","七夕","中秋","万圣夜","跨年"};
    static readonly string[] HolidayDates={"12 月 24、25 日","除夕至正月初三","正月十五","五月初五","七月初七","八月十五","10 月 31 日","12 月 31 日、1 月 1 日"};
    static readonly string[] HolidaySuits={"雪夜圣诞服","醒狮小唐装","汤圆灯会","青竹粽子","鹊桥星纱","桂花月兔","南瓜小魔法师","金星小礼服"};
    // Holiday costumes are transient. They never enter the daily shuffle bag.
    static readonly int[][] HolidayLooks=WardrobeIds.HolidayLooks;
    static int Occasion(DateTime date){
        switch(Book.Holiday(date)){
            case "平安夜":case "圣诞节":return 0;
            case "春节":case "除夕":return 1;
            case "元宵节":return 2;
            case "端午节":return 3;
            case "七夕":return 4;
            case "中秋节":return 5;
            case "跨年夜":case "元旦":return 7;
        }
        if(date.Month==10&&date.Day==31)return 6;
        if(date.Month<=2){
            var lunar=Book.LunarName(date,true);
            if(lunar=="正月初二"||lunar=="正月初三")return 1;
        }
        return -1;
    }
    static int CostumeFor(OutfitDay day,DateTime date){
        return !day.Festival||day.SkipFestival==Book.Key(date)?-1:Occasion(date);
    }
    int TodayCostume {get{return CostumeFor(DayStyle,today);}}
    bool IsFestivalDay {get{return Occasion(today)>=0;}}
    void HolidaySwitch(Panel g){
        Switch(g,"节日自动穿限定套装",DayStyle.Festival,v=>{
            DayStyle.Festival=v;DayStyle.SkipFestival="";
            if(!v)ChooseFavorite(opt.PetType,today,false);
            Change();
        },6);
    }
    string PreviewHoliday(Bird preview,int look){
        StopGesture();preview.Dress=HolidayLooks[look];preview.Tints=new string[6];preview.Aura46=null;preview.InvalidateVisual();
        return HolidaySuits[look]+"   ·   "+HolidayDates[look];
    }
    void HolidayPage(StackPanel g,Bird preview){
        HolidaySwitch(g);
        Info(g,"点卡片试穿，不改收藏。节日优先穿限定，节后按「收藏」里的设置继续换装。",6);
        var note=T("选一件，看看"+PetName+"的节日造型",p.Accent,13,true);
        var grid=Matrix(4,2);
        for(int k=0;k<HolidayLooks.Length;k++){
            int i=k;var demo=MakeBird(68);demo.Dress=HolidayLooks[i];demo.Tints=new string[6];demo.Aura46=null;
            var style=new StackPanel();style.Children.Add(demo);
            var name=T(HolidayNames[i],p.Ink,13,true);name.HorizontalAlignment=HorizontalAlignment.Center;style.Children.Add(name);
            var card=Box(style,TodayCostume==i?p.Tint(p.Accent,.25):p.Hover,10,4);
            card.Margin=new Thickness(2);Hover(card,p.Tint(p.Accent,.32));Tip(card,HolidaySuits[i]+"  ·  "+HolidayDates[i]);
            Click(card,()=>{note.Text=PreviewHoliday(preview,i);});Put(grid,card,k%4,k/4);
        }
        Stack(g,grid,8);Stack(g,note,10);
        Stack(g,Btn("reset","结束试穿",()=>{StopGesture();Wardrobe();},"",1,31,12),8);
        Info(g,"春节、元宵、端午、七夕和中秋按农历换装。手动换回常服只影响当天。",8);
    }
}
}
