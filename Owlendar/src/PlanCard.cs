using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OwlStudio {
sealed class PlanCard {
    sealed class Entry {
        public DateTime Day, At;
        public bool Early;
        public string Title, Text;
    }
    readonly Dictionary<string,Entry> entries=new Dictionary<string,Entry>(StringComparer.Ordinal);
    public int Count {get{return entries.Count;}}
    public void Put(DateTime day,DateTime at,string title,bool early,string issue){
        // Early notices become due in the same standing card, not an extra pop-up.
        string key=Book.Key(day)+" "+at.ToString("yyyyMMddHHmm",CultureInfo.InvariantCulture)+"\n"+title;
        Entry old;
        if(early&&entries.TryGetValue(key,out old)&&!old.Early)return;
        var text=at.ToString("MM-dd HH:mm",CultureInfo.InvariantCulture)+"  "+title;
        if(!string.IsNullOrEmpty(issue))text+="  ·  "+issue;
        entries[key]=new Entry{Day=day,At=at,Early=early,Title=title,Text=text};
    }
    public DateTime Day(DateTime fallback){
        return entries.Count==0?fallback:entries.Values.OrderBy(i=>i.Early).ThenBy(i=>i.At).First().Day;
    }
    public string Text(){
        var sorted=entries.Values.OrderBy(i=>i.At).ThenBy(i=>i.Title,StringComparer.CurrentCulture);
        string due=string.Join("\n",sorted.Where(i=>!i.Early).Select(i=>i.Text));
        string advance=string.Join("\n",sorted.Where(i=>i.Early).Select(i=>i.Text));
        return (due==""?"":"到点提醒\n"+due)+(due==""||advance==""?"":"\n\n")+(advance==""?"":"即将开始\n"+advance);
    }
    public bool Prune(Func<DateTime,DateTime,string,bool,bool> keep){
        var expired=entries.Where(x=>!keep(x.Value.Day,x.Value.At,x.Value.Title,x.Value.Early)).Select(x=>x.Key).ToList();
        foreach(string k in expired)entries.Remove(k);
        return expired.Count>0;
    }
    public void Clear(){entries.Clear();}
}
}
