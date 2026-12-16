using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OwlStudio {
partial class Main {
    readonly PlanCard waitingPlans=new PlanCard();
    Window planNotice;
    TextBlock planCopy;
    static string AlertKey49(Item i){
        return Book.Key(i.Day)+"|"+At(i).Ticks+"|"+i.Title;
    }
    static bool Local49(Item i){
        string way=Book.Str(i.R,"remind_method");
        return way.Contains("弹窗")||(!way.Contains("邮件")&&!way.Contains("微信"));
    }
    List<Item> Early49(DateTime now){
        var soon=opt.Early?Due(now,now.AddMinutes(15)).Where(Local49).ToList():new List<Item>();
        earlyShown.IntersectWith(soon.Select(AlertKey49));
        return soon.Where(i=>earlyShown.Add(AlertKey49(i))).ToList();
    }
    void SyncNotices49(){
        if(!opt.Early)earlyShown.Clear();
        if(waitingPlans.Count==0)return;
        bool changed=waitingPlans.Prune((day,stamp,title,early)=>
            (!early||opt.Early)&&book.On(day).Any(i=>!i.Done&&i.Title==title&&At(i)==stamp&&
            (Local49(i)||!early&&!Ready(Book.Str(i.R,"remind_method")))));
        if(!changed||planNotice==null)return;
        if(waitingPlans.Count==0)planNotice.Close();else planCopy.Text=waitingPlans.Text();
    }
    void NotifyPlan(IEnumerable<Item> items,bool early){
        if(testing)return;
        foreach(var item in items){
            string issue=!early&&!Ready(Book.Str(item.R,"remind_method"))?"未启用对应推送":"";
            waitingPlans.Put(item.Day,At(item),item.Title,early,issue);
        }
        if(waitingPlans.Count==0)return;
        if(planNotice!=null){planCopy.Text=waitingPlans.Text();return;}
        // No hide timer for plan cards. Closing or opening the calendar is explicit acknowledgement.
        planNotice=ReminderWindow(waitingPlans.Text(),false,true,()=>waitingPlans.Day(today),out planCopy);
        planNotice.Closed+=delegate{planNotice=null;planCopy=null;waitingPlans.Clear();};
    }
    void PlanSettings(){
        var g=Open(PetName+"  ·  计划提醒",PlanSettings);
        Info(g,"日程到点后，桌面计划提醒会一直保留，直到你关闭或打开日历。日历最小化时也能提醒。");
        Switch(g,"提前 15 分钟提醒",opt.Early,v=>{opt.Early=v;SyncNotices49();Change();});
        Info(g,"提前提醒和到点提醒共用一张卡片，不重复叠窗。只选邮件或微信的日程按所选渠道发送。",4);
        var value=Value(g,"聊天添加提醒的默认时间（24 小时制）",opt.PlanDefaultTime);
        value.MaxLength=5;
        Stack(g,Btn("check","保存默认时间",()=>{
            DateTime t;
            if(!DateTime.TryParseExact(value.Text.Trim(),"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out t)){
                Warn("请输入 09:00 这样的有效时间。");return;
            }
            opt.PlanDefaultTime=t.ToString("HH:mm",CultureInfo.InvariantCulture);Change();
        },"没说几点时使用，确认日程前也能调整",2,34),8);
        Info(g,"只影响以后从聊天新建的提醒，不会更改已有日程。",4);
        Stack(g,Btn("mail","邮件与微信推送",DeliveryPanel,"",4,36),14);
        Info(g,"邮件"+(mail.Enabled?"已启用":"未启用")+"    ·    微信"+(mail.Push?"已启用":"未启用"),6);
        if(status!="")Info(g,status);
        Stack(g,Btn("bell","试一条计划提醒",()=>{
            if(testing)return;
            TextBlock ignored;ReminderWindow("这是一条预览，不会新建计划。\n点击右上角 × 可关闭。",false,true,()=>today,out ignored);
        },"仅预览，不要等待它自动消失",1,36),12);
    }
}
}
