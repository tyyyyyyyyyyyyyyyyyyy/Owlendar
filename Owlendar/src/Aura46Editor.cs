using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using D=System.Windows.Controls.Dock;
namespace OwlStudio {
partial class Main {
    int auraSlot46,auraBook46;
    WeakReference auraStage46;
    void LifeWardrobeTick46(double seconds){
        if(auraStage46==null||pane==null||!IsActive)return;
        var stage=auraStage46.Target as Bird;
        if(stage!=null&&stage!=player&&stage.IsVisible&&stage.Trick==0&&(stage.HasAura46||closetTab==6||closetTab==2))stage.LifeTime46(seconds);
    }
    LifeAuraStyle[] LifeAurasFor(int pet,bool holiday){
        if(holiday)return null;
        var day=DayFor(pet);
        if(day.Auras==null||day.Auras.Length==0)return null; // exact 4.5 rendering path
        var pair=LifeAuraStyle.Pair(day.Auras);
        if(pair[1].Effect==0&&pair[0].Matches(LifeAuraStyle.Legacy(LayersFor(pet)[5],day.Tints[5])))return null;
        return pair;
    }
    static string AuraName46(int effect){
        if(!LifeAuraStyle.Valid(effect))return "未佩戴";
        return effect<0?Closet.Names[-effect]:LifeAuraStyle.Names[effect];
    }
    void EditAura46(Action<LifeAuraStyle> change){
        var f=CurrentStyle();change(f.Auras[auraSlot46]);
        if(f.Auras[auraSlot46].Effect==f.Auras[1-auraSlot46].Effect)f.Auras[1-auraSlot46]=new LifeAuraStyle();
        PutOn(f);
    }
    void SetAura46(int effect){
        var f=CurrentStyle();
        if(f.Auras[auraSlot46].Effect==effect)effect=0;
        if(effect!=0&&f.Auras[1-auraSlot46].Effect==effect){
            // Selecting an existing effect switches editor focus rather than erasing a tuned layer.
            auraSlot46=1-auraSlot46;Wardrobe();return;
        }
        f.Auras[auraSlot46]=effect<0?LifeAuraStyle.Legacy(-effect,""):new LifeAuraStyle{Effect=effect,Foreground=auraSlot46==1};
        PutOn(f);
    }
    void AuraPage46(StackPanel g,Bird preview){
        var snapshot=CurrentStyle();var a=snapshot.Auras[auraSlot46];
        var title=new DockPanel();
        Dock(title,Btn("heart","收藏整套",()=>OpenTab(4),"保存两层特效、颜色与速度",4,30,12),D.Right);
        if(previousStyle[opt.PetType]!=null)Dock(title,Btn("reset","撤销",()=>PutOn(previousStyle[opt.PetType]),"恢复上一套",0,30,12),D.Right,4);
        title.Children.Add(T("双层氛围",p.Ink,15,true));Stack(g,title);
        if(TodayCostume>=0)Info(g,"节日套装只在今天临时显示。编辑氛围会换回日常穿搭。",5);
        if(life.Reduced||!LifeVisualAllowed(true))Info(g,"当前限制了动态效果，预览保持静止。",5);
        Stack(g,Choice(new[]{"一 · "+AuraName46(snapshot.Auras[0].Effect),"二 · "+AuraName46(snapshot.Auras[1].Effect)},
            auraSlot46,i=>{auraSlot46=i;Wardrobe();}),8);
        Info(g,"先选一层，再挑氛围。再点同一款即可取下；两层可分别调色和调速。",5);
        Stack(g,Choice(new[]{"夜空与海","花叶与风","书桌","经典 18"},auraBook46,i=>{auraBook46=i;Wardrobe();}),8);
        var ids=auraBook46==3?Closet.Items[5].Select(n=>-n).ToArray():
            Enumerable.Range(1+auraBook46*8,auraBook46==2?4:8).ToArray();
        Stack(g,Choice(ids.Select(AuraName46).ToArray(),Array.IndexOf(ids,a.Effect),i=>SetAura46(ids[i]),auraBook46==3?6:2),4);
        if(a.Effect==0)return;
        var bar=new DockPanel();
        Dock(bar,Btn("reset","恢复默认",()=>SetAuraDefaults46(a.Effect),"恢复本层原色及参数",0,29,12),D.Right);
        Dock(bar,Btn("","取下",()=>SetAura46(0),"只取下本层",1,29,12),D.Right,5);
        bar.Children.Add(T(AuraName46(a.Effect),p.Ink,14,true));Stack(g,bar,14);
        Stack(g,Choice(new[]{"背景 · 伙伴身后","前景 · 贴近镜头"},a.Foreground?1:0,i=>EditAura46(z=>z.Foreground=i==1)),6);
        string def=a.Effect>0?LifeAuraStyle.Colors[a.Effect]:Bird.Primary(5,-a.Effect);
        PaletteRow(g,a.Color,def,c=>EditAura46(z=>z.Color=c));
        // Gauge already queues the normal options save. Keep the fixed preview alive
        // during a drag and retain only one undo snapshot, not one per pixel.
        bool started=false;
        Action<Action<LifeAuraStyle>> tune=change=>{
            var f=CurrentStyle();change(f.Auras[auraSlot46]);
            if(!started){
                started=true;if(TodayCostume>=0)DayStyle.SkipFestival=Book.Key(today);
                DayStyle.Date=Book.Key(today);ApplyStyle(opt.PetType,f);
            }else{
                DayStyle.Auras=LifeAuraStyle.Pair(f.Auras);
            }
            preview.Dress=CurrentLook();preview.Tints=OutfitDay.Copy(DayStyle.Tints);
            preview.Aura46=LifeAuraStyle.Pair(DayStyle.Auras);preview.InvalidateVisual();
        };
        Gauge(g,"透明度",a.Opacity,5,100,5,"%",v=>tune(z=>z.Opacity=v));
        Gauge(g,"粒子数量",a.Particles,2,8,1,"",v=>tune(z=>z.Particles=v));
        Gauge(g,"动画速度",a.Speed,0,180,5,"%",v=>tune(z=>z.Speed=v),v=>v==0?"静止":v+"%");
        Gauge(g,"环绕范围",a.Range,75,115,5,"%",v=>tune(z=>z.Range=v));
        Info(g,"双层时会略微减淡，两层都设为前景也会避开眼睛和嘴巴。速度调到 0 可以保留静态装扮。",8);
    }
    void SetAuraDefaults46(int effect){
        var f=CurrentStyle();
        f.Auras[auraSlot46]=effect<0?LifeAuraStyle.Legacy(-effect,""):new LifeAuraStyle{Effect=effect,Foreground=auraSlot46==1};
        PutOn(f);
    }
}
}
