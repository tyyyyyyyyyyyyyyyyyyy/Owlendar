using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Row=System.Collections.Generic.Dictionary<string,object>;
namespace OwlStudio {
static class MemoryLedger46 {
    // Keep repeat membership as sets, not repeated string scans. Large imported histories
    // remain linear in their stored dates and are never expanded into implied occurrences.
    sealed class Repeat {
        public Row Schedule;
        public HashSet<string> Skips,Done;
        public bool Due(DateTime d,string key){return !Skips.Contains(key)&&Book.Matches(Schedule,d);}
    }
    static HashSet<string> Dates(string raw){
        return new HashSet<string>(raw.Split(new[]{'|'},StringSplitOptions.RemoveEmptyEntries),StringComparer.Ordinal);
    }
    public static bool Check(Book source,MemoryShelf46 shelf,int pet,DateTime now,bool historical){
        if(!shelf.Album||shelf.High>=500&&shelf.Pages.Any(x=>x.Id=="full")&&shelf.Pages.Any(x=>x.Id=="tasks.500"))return false;
        var byDay=new Dictionary<DateTime,int>();
        var pending=new HashSet<DateTime>();
        var repeat=new List<Repeat>();
        Action<DateTime> add=day=>{int n;byDay.TryGetValue(day,out n);byDay[day]=n+1;};
        foreach(var item in source.All()){
            if(item.Day>now.Date)continue;
            if(!item.Series){if(item.Done)add(item.Day);else pending.Add(item.Day);continue;}
            var rule=new Repeat{Schedule=new Row{{"repeat",Book.Rule(item.R)}},
                Done=Dates(Book.Str(item.R,"studio_done")),Skips=Dates(Book.Str(item.R,"studio_skip"))};
            repeat.Add(rule);
            foreach(string mark in rule.Done){
                DateTime day;
                if(Book.Parse(mark,out day)&&day<=now.Date&&rule.Due(day,mark))add(day);
            }
        }
        return MemoryBook46.RecordTasks(shelf,pet,now,byDay,day=>{
            if(pending.Contains(day))return false;
            string date=Book.Key(day);
            return repeat.All(r=>r.Done.Contains(date)||!r.Due(day,date));
        },historical);
    }
}

partial class Main {
    string Memory46Path {get{return Path.Combine(store.Root,"companion-memory-v46.json");}}
    MemoryShelf46 memory46=new MemoryShelf46();
    bool memoryLoaded46,memoryReadOnly46,memoryWriteError46,memoryBackup46;
    int memoryPet46=-1;
    DateTime memoryDay46=DateTime.MinValue;
    readonly Random memoryRandom46=new Random();

    void Memory46Load(){
        if(memoryLoaded46)return;
        memoryLoaded46=true;
        if(!File.Exists(Memory46Path))return;
        try{
            var state=Store.Read<MemoryShelf46>(Memory46Path);
            if(state==null)throw new InvalidDataException();
            state.Validate();memory46=state;
        }catch{
            // Never replace an unknown or broken file with defaults, or rotate it over its .bak.
            memoryReadOnly46=true;
            try{
                var state=Store.Read<MemoryShelf46>(Memory46Path+".bak");
                if(state==null)throw new InvalidDataException();
                state.Validate();memory46=state;memoryBackup46=true;
            }catch{memory46.Lines=false;memory46.Album=false;}
        }
    }
    bool Memory46Save(){
        if(!lifeBackupReady||memoryReadOnly46)return false;
        try{Store.Save(Memory46Path,memory46);memoryWriteError46=false;return true;}
        catch{memoryWriteError46=true;return false;}
    }
    bool Memory46Calendar(DateTime now,bool opened){
        memoryDay46=now.Date;memoryPet46=opt.PetType;
        return MemoryBook46.Calendar(memory46,now,memoryPet46,life.UserBirth,
            life.Profiles.Select(x=>x.Birth).ToArray(),life.Profiles.Select(x=>x.Met).ToArray(),opened);
    }
    bool Memory46Review(DateTime now){
        if(!memory46.Album)return false;
        bool changed=MemoryLedger46.Check(book,memory46,opt.PetType,now,true);
        changed|=MemoryBook46.RecordJournal(memory46,opt.PetType,now,journal.Keys,true);
        return changed;
    }
    void Memory46Start(DateTime now){
        Memory46Load();
        if(memoryReadOnly46||!lifeBackupReady)return;
        bool changed=Memory46Calendar(now,true);
        changed|=Memory46Review(now);
        if(changed)Memory46Save();
    }
    void Memory46Tick(DateTime now){
        if(memoryReadOnly46||!lifeBackupReady||memoryDay46==now.Date&&memoryPet46==opt.PetType)return;
        if(!memoryLoaded46){Memory46Start(now);return;}
        bool newDay=memoryDay46!=now.Date;
        bool changed=Memory46Calendar(now,false);
        if(newDay)changed|=Memory46Review(now);
        if(changed||memoryWriteError46)Memory46Save();
    }
    void Memory46Event(string key){
        Memory46Load();
        if(memoryReadOnly46||!lifeBackupReady||!memory46.Album)return;
        var now=DateTime.Now;
        bool changed=false;
        if(key=="profile"||memoryDay46!=now.Date||memoryPet46!=opt.PetType)changed=Memory46Calendar(now,false);
        if(key=="task"||key=="full-day")changed|=MemoryLedger46.Check(book,memory46,opt.PetType,now,false);
        else if(key=="import")changed|=Memory46Review(now);
        else if(key=="journal")changed|=MemoryBook46.RecordJournal(memory46,opt.PetType,now,journal.Keys,true);
        else {
            int signer=key=="focus"&&focusPet46>=0&&focusPet46<3?focusPet46:opt.PetType;
            if(key=="focus"&&signer!=opt.PetType)
                changed|=MemoryBook46.Calendar(memory46,now,signer,life.UserBirth,
                    life.Profiles.Select(x=>x.Birth).ToArray(),life.Profiles.Select(x=>x.Met).ToArray(),false);
            changed|=MemoryBook46.Confirm(memory46,signer,now,key);
        }
        if(changed||memoryWriteError46)Memory46Save();
    }
    void Memory46Preset(int code){
        Memory46Load();
        if(code<0||code>2||memoryReadOnly46||!lifeBackupReady)return;
        memory46.Lines=code!=0;memory46.Voice=code==2?3:code;
        Memory46Save();
    }
    string Memory46Line(string scene){return Memory46Line(scene,opt.PetType);}
    string Memory46Line(string scene,int pet){
        Memory46Load();
        if(!memory46.Lines||memoryReadOnly46||!lifeBackupReady||pet<0||pet>2)return "";
        var now=DateTime.Now;
        bool pending=(scene=="idle"||scene=="auto")&&now.Hour>=20&&now.Hour<23&&book.On(now.Date).Any(i=>!i.Done);
        string kind=MemoryBook46.Scene(scene,now,pending);
        var next=memory46.Next(kind,pet,memoryRandom46);
        if(next==null)return "";
        Memory46Save();
        return next.Say(NicknameFor(pet));
    }
}
}
