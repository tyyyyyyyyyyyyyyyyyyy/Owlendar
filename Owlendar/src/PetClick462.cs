using System;
using System.Collections.Generic;

namespace OwlStudio {
internal enum PetClickResult462 { None, Chat, Double, Three, Five }
internal enum PetRelease462 { Cancel, Tap, Nose, Paw, Hold, Drag }

/// <summary>One burst per companion input target; uses monotonic milliseconds.</summary>
internal sealed class PetClick462 {
    const int HoldMs=570;
    readonly double singleWait,continueWait;
    int count;
    bool pressed,tail;
    double due,tailUntil;
    public PetClick462(int doubleClickTime){
        singleWait=Math.Max(250,Math.Min(5000,doubleClickTime));
        continueWait=Math.Max(325,Math.Min(415,singleWait*.82));
    }
    public bool Pending {get{return count>0||pressed;}}
    public bool Waiting {get{return count>0&&!pressed;}}
    public double Next {get{return due;}}

    public PetClickResult462 Down(double now){
        // A real release can still complete the burst after the deadline, if
        // its press arrived in time. Do not open chat while a button is held.
        if(tail&&now>=tailUntil)tail=false;
        var result=Poll(now);
        pressed=true;
        return result;
    }
    public PetClickResult462 Up(double now){
        if(!pressed)return PetClickResult462.None;
        pressed=false;
        if(tail){tailUntil=now+continueWait;return PetClickResult462.None;}
        if(++count==5){
            count=0;due=0;tail=true;tailUntil=now+continueWait;
            return PetClickResult462.Five;
        }
        due=now+(count==1?singleWait:continueWait);
        return PetClickResult462.None;
    }
    public PetClickResult462 Poll(double now){
        if(!Waiting||now<due)return PetClickResult462.None;
        var result=count==1?PetClickResult462.Chat:count==2?PetClickResult462.Double:PetClickResult462.Three;
        count=0;due=0;return result;
    }
    public void Clear(){count=0;pressed=tail=false;due=tailUntil=0;}
    public static PetRelease462 Release(bool dragged,bool inside,bool shift,bool lower,double heldMs){
        if(dragged)return PetRelease462.Drag;
        if(!inside)return PetRelease462.Cancel;
        if(shift)return lower?PetRelease462.Paw:PetRelease462.Nose;
        return heldMs>HoldMs?PetRelease462.Hold:PetRelease462.Tap;
    }
}

internal enum TapMood462 { Curious, Smile, Pout, Bashful, Startled, Snooze, SideEye }
internal sealed class TapStory462 {
    public readonly int Prop,Trick;
    public readonly TapMood462 Mood;
    public readonly string Line;
    public TapStory462(int prop,int trick,TapMood462 mood,string line){Prop=prop;Trick=trick;Mood=mood;Line=line;}
}

/// <summary>Private hand-authored pools, separate from the public action catalogue.</summary>
internal sealed class TapDeck462 {
    static readonly TapStory462[][] doubleStories={
        new[]{
            new TapStory462(0,17,TapMood462.Curious,"夜航邮局寄来的信，邮票是月亮。"),
            new TapStory462(1,15,TapMood462.Smile,"刚捡到一颗迷路的星星。送你。"),
            new TapStory462(2,14,TapMood462.Bashful,"偷偷装了一小瓶云，给你当收藏。")},
        new[]{
            new TapStory462(3,16,TapMood462.Curious,"口袋瓜子铺开张。今天只卖给你。"),
            new TapStory462(4,21,TapMood462.Smile,"爪印盖好了，今天有一份好心情。"),
            new TapStory462(5,15,TapMood462.Bashful,"你找到我的小便当了。分你一口！")},
        new[]{
            new TapStory462(6,17,TapMood462.Curious,"打印完毕：今天的小鼠偷偷开心了一次。"),
            new TapStory462(7,16,TapMood462.Smile,"月亮切下来一角。闻起来像奶酪！"),
            new TapStory462(8,15,TapMood462.Bashful,"我做了只迷你鼠标，它不吃奶酪。")}
    };
    static readonly TapStory462[][] fiveStories={
        new[]{
            new TapStory462(9,14,TapMood462.Pout,"羽毛数到第五根了，我要鼓一下脸。"),
            new TapStory462(10,15,TapMood462.Startled,"咕？刚刚飞过去的是你的手指吗？"),
            new TapStory462(11,17,TapMood462.SideEye,"表面在思考，实际在装没看见。"),
            new TapStory462(12,17,TapMood462.Bashful,"啊呀，脸热了。先躲到翅膀后面。"),
            new TapStory462(13,19,TapMood462.Snooze,"我睡着了。呼……真的睡着了。"),
            new TapStory462(14,15,TapMood462.Smile,"嘘，我刚跟你眨了一下眼。")},
        new[]{
            new TapStory462(9,14,TapMood462.Pout,"抗议一下，我的腮帮不是门铃。"),
            new TapStory462(10,18,TapMood462.Startled,"哇，差点把藏的瓜子数漏了！"),
            new TapStory462(11,17,TapMood462.SideEye,"请看一眼：我已经摊成鼠饼了。"),
            new TapStory462(12,15,TapMood462.Bashful,"耳朵红了，借我一点时间搓脸。"),
            new TapStory462(13,19,TapMood462.Snooze,"我钻进被子里了。找不到我咯。"),
            new TapStory462(14,21,TapMood462.Smile,"哼。算啦，再给你看一次小肉垫。")},
        new[]{
            new TapStory462(9,14,TapMood462.Pout,"本鼠申请暂停被戳，尾巴先抗议。"),
            new TapStory462(10,15,TapMood462.Startled,"吱！你差点把我的眼镜点歪了。"),
            new TapStory462(11,17,TapMood462.SideEye,"正在计算……为什么手指比我跑得快？"),
            new TapStory462(12,14,TapMood462.Bashful,"我没有害羞。尾巴自己打结的。"),
            new TapStory462(13,4,TapMood462.Snooze,"桌面暂时没有鼠，只有一小团被子。"),
            new TapStory462(14,18,TapMood462.Smile,"在小牌子背后，偷偷给你比个心。")}
    };
    readonly Random random;
    readonly Queue<int>[,] bags=new Queue<int>[3,2];
    readonly int[,] last=new int[3,2];
    public TapDeck462(Random random){this.random=random;}
    public static int Size(int pet,bool five){return (five?fiveStories:doubleStories)[pet].Length;}
    public TapStory462 Next(int pet,bool five){
        var list=(five?fiveStories:doubleStories)[pet];int type=five?1:0;
        var bag=bags[pet,type];
        if(bag==null)bags[pet,type]=bag=new Queue<int>();
        if(bag.Count==0){
            int[] deck=new int[list.Length];
            for(int i=0;i<deck.Length;i++)deck[i]=i;
            for(int i=deck.Length-1;i>0;i--){
                int j=random.Next(i+1),swap=deck[i];deck[i]=deck[j];deck[j]=swap;
            }
            if(deck.Length>1&&deck[0]+1==last[pet,type]){
                int j=1+random.Next(deck.Length-1),swap=deck[0];deck[0]=deck[j];deck[j]=swap;
            }
            foreach(int i in deck)bag.Enqueue(i);
        }
        int id=bag.Dequeue();last[pet,type]=id+1;
        return list[id];
    }
    public static bool Allowed(bool basic,bool active,bool panel,bool focus,bool travel,bool visiting){
        return basic&&active&&!panel&&!focus&&!travel&&!visiting;
    }
}
}
