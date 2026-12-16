using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Threading;
namespace OwlStudio {
partial class Main {
    Delivery mail=new Delivery();
    string MailFile{get{return Path.Combine(store.Root,"delivery.json");}}
    string status="";
    bool Ready(string method){
        return (!method.Contains("邮件")||mail.Enabled)&&(!method.Contains("微信")||mail.Push);
    }
    TextBox Value(Panel g,string label,string start){
        Label(g,label,11);var t=new TextBox{Text=start,MaxLength=254};Stack(g,Field(t),4);return t;
    }
    PasswordBox Password(Panel g,string label){
        Label(g,label,11);
        var box=new PasswordBox{Background=Brush(p.Base),Foreground=Brush(p.Ink),CaretBrush=Brush(p.Ink),FontSize=15,Padding=new Thickness(6),BorderBrush=Brush(p.Line),MaxLength=256};
        Stack(g,box,4);return box;
    }
    void Toggle(Panel g,string title,bool v,Action<bool> set){
        var panel=new StackPanel();g.Children.Add(panel);Action<bool> draw=null;
        draw=b=>{panel.Children.Clear();Switch(panel,title,b,x=>{set(x);draw(x);});};draw(v);
    }
    void DeliveryPanel(){
        if(mailLocked49){Recovery49();return;}
        var g=Open("计划提醒  ·  邮件与微信推送",null,false,390);
        bool enable=mail.Enabled,push=mail.Push;
        Stack(g,Btn("back","返回计划提醒",PlanSettings,"",0,28));
        if(status!="")Info(g,status);
        Toggle(g,"启用 SMTP 邮件",enable,v=>enable=v);
        var host=Value(g,"SMTP 主机",mail.Host);
        var port=Value(g,"端口  ·  465 使用 TLS，587 使用 STARTTLS",mail.Port.ToString());
        var user=Value(g,"发件邮箱",mail.User);
        var pass=Password(g,mail.Secret==""?"邮箱授权码":"已保存授权码，留空沿用");
        var to=Value(g,"收件邮箱",mail.To);
        Toggle(g,"启用 Server 酱微信推送",push,v=>push=v);
        var key=Password(g,mail.SendKey==""?"Server 酱 SendKey":"已保存 SendKey，留空沿用");
        Info(g,"仅对选择相应渠道的日程发送内容。授权码和 SendKey 使用当前 Windows 账户加密。更换发件人或服务器需重新填写授权码。");
        Func<bool> save=()=>{
            int number;
            if(!int.TryParse(port.Text.Trim(),out number)){Warn("端口请填 465 或 587。");return false;}
            try{
                var target=new Delivery{Enabled=enable,Push=push,Host=host.Text.Trim(),Port=number,User=user.Text.Trim(),To=to.Text.Trim()};
                target.Secret=pass.Password.Length>0?Delivery.Protect(pass.Password):target.Host==mail.Host&&target.User==mail.User&&target.Port==mail.Port?mail.Secret:"";
                target.SendKey=key.Password.Length>0?Delivery.Protect(key.Password.Trim()):mail.SendKey;
                if(!target.Valid()){Warn("请检查启用的推送渠道、地址、端口和授权码。");return false;}
                Store.Save(MailFile,target);mail=target;return true;
            }catch{Warn("无法加密或保存设置。");return false;}
        };
        Stack(g,Btn("check","保存设置",()=>{if(save())PlanSettings();},"",2,38),14);
        Stack(g,Choice(new[]{"测试邮件","测试微信"},-1,i=>{
            if(!save())return;
            if(i==0&&!mail.Enabled||i==1&&!mail.Push){Warn("请先启用该渠道。");return;}
            if(Ask(i==0?"确定发送测试邮件到 "+mail.To+"？":"确定向所配置的微信发送测试消息？"))Dispatch(i==0,"这是一条猫头鹰计划表的测试提醒。",true);
        }),8);
        Stack(g,Btn("trash","清除本机推送设置",()=>{
            if(!Ask("将清除本机邮箱和微信配置，包括加密密钥。继续？"))return;
            try{var empty=new Delivery();Store.Save(MailFile,empty);Store.Save(MailFile,empty);mail=empty;status="";DeliveryPanel();}catch{Warn("无法清空配置。");}
        },"",3),10);
    }
    int sending;
    async void Dispatch(bool email,string message,bool sample){
        if(testing)throw new InvalidOperationException("Network disabled in tests");
        Delivery active=mail;
        string label=email?"邮件":"微信";
        sending++;
        try{
            await Task.Run(()=>{if(email)active.Mail(message);else active.Wechat(message);});
            status=DateTime.Now.ToString("HH:mm")+"  "+label+"已提交。";
            if(sample)Warn(status);
        }catch{
            status=DateTime.Now.ToString("HH:mm")+"  "+label+"发送失败，请检查网络、账户和推送设置。";
            if(sample)Warn(status);else Notice(status+"\n"+message,false);
        }finally{sending--;}
    }
    DateTime tickFrom=DateTime.Now.AddSeconds(-58),lastTip=DateTime.Now;
    HashSet<string> earlyShown=new HashSet<string>();
    static DateTime At(Item item){
        DateTime stamp;
        if(!DateTime.TryParseExact(item.Stamp,"yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out stamp))return DateTime.MinValue;
        return item.Series?item.Day+stamp.TimeOfDay:stamp;
    }
    List<Item> Due(DateTime from,DateTime now){
        var list=book.All().Where(i=>!i.Series&&!Book.Yes(i.R,"reminded")).ToList();
        for(DateTime day=from.Date;day<=now.Date;day=day.AddDays(1)){
            var dt=day;
            list.AddRange(book.On(dt).Where(i=>i.Series&&Book.Str(i.R,"studio_last")!=Book.Key(dt)));
        }
        return list.Where(i=>!i.Done&&At(i)>from&&At(i)<=now).ToList();
    }
    void Tick(){
        var now=DateTime.Now;
        bool newDay=now.Date!=today;
        if(newDay){bool follow=anchor==today;today=now.Date;if(follow)anchor=today;}
        bool styled=RotateToday(now.Date);
        bool swapped=LifeRotate(now.Date);
        if(newDay||styled||swapped)Draw();
        if(swapped)LifeRefreshNoticeLabels();
        if(styled||swapped)SaveOptions();
        if((newDay||styled||swapped)&&panelState==Wardrobe)Wardrobe();
        if(now<tickFrom)tickFrom=now.AddSeconds(-30);
        if(now-tickFrom>TimeSpan.FromDays(1))tickFrom=now.AddDays(-1);
        DateTime start=now.AddSeconds(-60);
        var due=Due(tickFrom<start?tickFrom:start,now);
        tickFrom=now;
        if(opt.Early){
            var early=Early49(now);
            if(early.Count>0)NotifyPlan(early,true);
        }
        PromptReview(now);
        if(TimeForRest(now)&&due.Count==0)RestNotice(false);
        if(due.Count==0)return;
        if(!Write(()=>{foreach(var item in due){
            if(item.Series)item.R["studio_last"]=Book.Key(item.Day);else item.R["reminded"]=true;
        }}))return;
        var pop=new List<Item>();var email=new List<string>();var push=new List<string>();
        bool sound=false;
        foreach(var i in due){
            string msg=i.Time+"  "+i.Title,method=Book.Str(i.R,"remind_method");
            if(method.Contains("提示音"))sound=true;
            if(Local49(i)||!Ready(method))pop.Add(i);
            if(method.Contains("邮件")&&mail.Enabled)email.Add(msg);
            if(method.Contains("微信")&&mail.Push)push.Add(msg);
        }
        if(sound)System.Media.SystemSounds.Exclamation.Play();
        if(pop.Count>0)NotifyPlan(pop,false);
        if(email.Count>0)Dispatch(true,string.Join("\r\n",email),false);
        if(push.Count>0)Dispatch(false,string.Join("\n",push),false);
    }
}
}
