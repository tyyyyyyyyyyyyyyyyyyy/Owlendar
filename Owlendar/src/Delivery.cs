using System;
using System.Text;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Net.Security;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
namespace OwlStudio {
public class Delivery {
    public bool Enabled=false,Push=false;
    public string Host="smtp.qq.com",User="",To="",Secret="",SendKey="";
    public int Port=465;
    public static string Protect(string s){return string.IsNullOrEmpty(s)?"":Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(s),null,DataProtectionScope.CurrentUser));}
    public static string Reveal(string s){return string.IsNullOrEmpty(s)?"":Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(s),null,DataProtectionScope.CurrentUser));}
    public static string Base(string s){return Convert.ToBase64String(Encoding.UTF8.GetBytes(s));}
    public bool Valid(){
        try{
            if(Enabled&&(string.IsNullOrEmpty(Host)||Uri.CheckHostName(Host)!=UriHostNameType.Dns||Port!=465&&Port!=587||
                new MailAddress(User).Address!=User||new MailAddress(To).Address!=To||!Regex.IsMatch(User+To,@"^[!-~]+$")||string.IsNullOrEmpty(Reveal(Secret))))return false;
            return !Push||Regex.IsMatch(Reveal(SendKey),@"^[a-zA-Z0-9_-]{6,180}$");
        }catch{return false;}
    }
    static void ReadCode(Stream s,int code){
        for(int line=0;line<80;line++){
            var sb=new StringBuilder();
            for(int i=0;i<4096;i++){
                int c=s.ReadByte();if(c<0)throw new IOException();if(c==10)break;sb.Append((char)c);
            }
            if(sb.Length<3||sb.ToString(0,3)!=code.ToString())throw new IOException("SMTP response");
            if(sb.Length<4||sb[3]!='-')return;
        }
        throw new IOException();
    }
    static void Send(Stream s,string text,int code){
        byte[] data=Encoding.ASCII.GetBytes(text+"\r\n");s.Write(data,0,data.Length);s.Flush();ReadCode(s,code);
    }
    public void Compose(Stream s,string message){
        Send(s,"EHLO owlendar.local",250);
        Send(s,"AUTH LOGIN",334);Send(s,Base(User),334);Send(s,Base(Reveal(Secret)),235);
        Send(s,"MAIL FROM:<"+User+">",250);Send(s,"RCPT TO:<"+To+">",250);Send(s,"DATA",354);
        string payload="From: Owlendar <"+User+">\r\nTo: <"+To+">\r\nDate: "+DateTime.UtcNow.ToString("r")+"\r\nSubject: =?UTF-8?B?"+Base("猫头鹰计划表 · 日程提醒")+"?=\r\nMIME-Version: 1.0\r\nContent-Type: text/plain; charset=utf-8\r\nContent-Transfer-Encoding: base64\r\n\r\n"+Convert.ToBase64String(Encoding.UTF8.GetBytes(message),Base64FormattingOptions.InsertLineBreaks);
        Send(s,payload+"\r\n.",250);
        try{Send(s,"QUIT",221);}catch(IOException){}
    }
    public void Mail(string message){
        if(!Valid()||!Enabled)throw new InvalidOperationException();
        using(var socket=new TcpClient()){
            var connecting=socket.BeginConnect(Host,Port,null,null);
            if(!connecting.AsyncWaitHandle.WaitOne(12000))throw new TimeoutException();
            socket.EndConnect(connecting);socket.ReceiveTimeout=15000;socket.SendTimeout=15000;
            var raw=socket.GetStream();
            if(Port==587){ReadCode(raw,220);Send(raw,"EHLO owlendar.local",250);Send(raw,"STARTTLS",220);}
            using(var tls=new SslStream(raw,false)){
                tls.AuthenticateAsClient(Host);
                if(Port==465)ReadCode(tls,220);
                Compose(tls,message);
            }
        }
    }
    public void Wechat(string message){
        if(!Valid()||!Push)throw new InvalidOperationException();
        string key=Reveal(SendKey);
        var request=(HttpWebRequest)WebRequest.Create("https://sctapi.ftqq.com/"+key+".send");
        request.Method="POST";request.AllowAutoRedirect=false;request.Timeout=15000;request.ReadWriteTimeout=15000;
        request.ContentType="application/x-www-form-urlencoded; charset=UTF-8";
        var data=Encoding.UTF8.GetBytes("title="+Uri.EscapeDataString("猫头鹰日程提醒")+"&desp="+Uri.EscapeDataString(message));
        request.ContentLength=data.Length;
        using(var output=request.GetRequestStream())output.Write(data,0,data.Length);
        using(var response=request.GetResponse())
        using(var reader=new StreamReader(response.GetResponseStream())){
            var result=Store.Json().Deserialize<System.Collections.Generic.Dictionary<string,object>>(reader.ReadToEnd());
            if(Book.Str(result,"code")!="0")throw new IOException();
        }
    }
}
}
