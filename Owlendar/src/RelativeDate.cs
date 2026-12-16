using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace OwlStudio {
static class RelativeDate {
    const string Han="零〇一二两三四五六七八九十百千";
    const string Number=@"(?:[0-9０-９]{1,5}(?:[.．][0-9０-９]{1,3})?|["+Han+@"]{1,8}(?:点[零〇一二两三四五六七八九]{1,3})?)";
    const string Part=@"(?:(?<q>"+Number+@"|半)\s*(?:个\s*(?<half>半)\s*|个\s*)?(?<u>星期|礼拜|年|月|周|天|日)(?<tail>半(?=\s*(?:之|以)?后))?)";
    const string Span=Part+@"(?:\s*(?:零|又|和|加|[、，,])?\s*"+Part+@"){0,3}";
    static readonly Regex Pattern=new Regex(@"(?<!["+Han+@"0-9０-９.．\-−负年月每第])(?<!每隔)(?<!每过)(?<!每\s)(?:(?:再?过|隔|再等|等)\s*"+Span+@"(?:\s*(?:之|以)?后)?|"+Span+@"\s*(?:之|以)?后)");
    static readonly Regex MonthRecurrence=new Regex(@"每\s*(?:隔\s*)?(?:"+Number+@"|半)\s*(?:个\s*半?\s*)?(?:月|年|周|星期)(?![一二三四五六日天0-9])");
    static readonly Regex Quotes=new Regex(@"「[^」]*」|『[^』]*』|“[^”]*”|【[^】]*】|""[^""]*""|'[^']*'");
    public static string Unquoted(string s){return Quotes.Replace(s,m=>new string(' ',m.Length));}
    public static bool UnsupportedRecurrence(string s){return MonthRecurrence.IsMatch(Unquoted(s));}
    public static Match Match(string s){return Pattern.Match(Unquoted(s));}
    public static bool NeedsPreciseDate(string s){
        return Regex.IsMatch(Unquoted(s),@"(?:[0-9０-９零〇一二两三四五六七八九十百千几数多少半负\-−.．]{1,16}|若干|过些)\s*个?\s*(?:小时|钟头|分钟|秒钟|秒|星期|礼拜|年|月|周|天|日)(?:\s*(?:之|以)?(?:后|内)|\s*左右)");
    }
    public static bool IncompletePrefix(Match m,string s){
        return !Regex.IsMatch(m.Value,@"后\s*$")&&Regex.IsMatch(Unquoted(s).Substring(m.Index+m.Length),
            @"^\s*(?:[0-9０-９零〇一二两三四五六七八九十百千半.．]+|几|若干)\s*个?\s*(?:小时|钟头|分钟|秒钟|秒)(?:\s*(?:之|以)?后)");
    }
    public static bool IsQuery(string s,Match m){
        string left=s.Remove(m.Index,m.Length).Trim(' ','，',',','？','?','。');
        return Regex.IsMatch(left,@"^(?:请|帮我)?(?:查一下|查询|查看|看看)?(?:有什么(?:安排|计划|日程)?|有啥(?:安排|计划|日程)?|有哪些(?:安排|计划|日程)?|什么安排|要做什么|忙什么|的?(?:日程|计划|安排))$");
    }
    static int ChineseDigit(char c){return "零一二三四五六七八九".IndexOf(c=='〇'?'零':c=='两'?'二':c);}
    static decimal Quantity(string word){
        if(word=="半")return .5m;
        var a=word.ToCharArray();
        for(int i=0;i<a.Length;i++){
            if(a[i]>='０'&&a[i]<='９')a[i]=(char)('0'+a[i]-'０');
            if(a[i]=='．')a[i]='.';
        }
        decimal number;
        if(decimal.TryParse(new string(a),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out number))return number;
        var pieces=word.Split('点');int value=0,term=0,previous=10000;
        foreach(char ch in pieces[0]){
            int digit=ChineseDigit(ch);if(digit>=0){if(term>0)throw new FormatException();term=digit;continue;}
            int mul=ch=='千'?1000:ch=='百'?100:ch=='十'?10:0;
            if(mul==0||mul>=previous)throw new FormatException();
            value+=(term==0?1:term)*mul;term=0;previous=mul;
        }
        number=value+term;
        if(pieces.Length>1){decimal rate=.1m;foreach(char ch in pieces[1]){number+=rate*ChineseDigit(ch);rate/=10;}}
        return number;
    }
    public static DateTime Resolve(Match m,DateTime day,out string note){
        if(!m.Success)throw new FormatException();
        var q=m.Groups["q"].Captures;var u=m.Groups["u"].Captures;
        var halves=m.Groups["half"].Captures;var trailing=m.Groups["tail"].Captures;
        decimal months=0,days=0;
        for(int i=0;i<q.Count;i++){
            decimal amount=Quantity(q[i].Value);
            int limit=i+1<q.Count?q[i+1].Index:m.Index+m.Length;
            foreach(Capture half in halves)if(half.Index>q[i].Index&&half.Index<limit)amount+=.5m;
            foreach(Capture half in trailing)if(half.Index>q[i].Index&&half.Index<limit)amount+=.5m;
            switch(u[i].Value){
                case "年":months+=12*amount;break;
                case "月":months+=amount;break;
                case "周":case "星期":case "礼拜":days+=7*amount;break;
                default:days+=amount;break;
            }
        }
        if(months>3600||days>110000||months+days<=0)throw new FormatException();
        int whole=(int)Math.Truncate(months);
        decimal fraction=months-whole;
        decimal offset=days+fraction*30;
        int fullDays=(int)Math.Round(offset,MidpointRounding.AwayFromZero);
        if(whole==0&&fullDays==0)throw new FormatException();
        note=fraction==0?"":"整月按日历推算，小数月按 30 天/月换算"+(fullDays==offset?"。":"，不足整日四舍五入。");
        var result=day.Date.AddMonths(whole).AddDays(fullDays);
        if(result.Year<1901||result.Year>2199)throw new FormatException();
        return result;
    }
}
}
