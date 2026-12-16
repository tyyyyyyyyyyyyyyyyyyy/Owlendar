using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace OwlStudio {
partial class Main {
    PetClick462 petClicks462;
    readonly TapDeck462 tapDeck462=new TapDeck462(new Random());
    DispatcherTimer petClickTimer462,petMomentTimer462;
    Bird petMoment462;
    TapStory462 petStory462;
    Border petCaption462;
    FrameworkElement petHit462;
    double petMomentStart462;
    bool petMomentStill462;
    static double PetStamp462(){return Stopwatch.GetTimestamp()*(1000.0/Stopwatch.Frequency);}
    bool ManualPetBusy462 {get{return petMoment462!=null||petClicks462!=null&&petClicks462.Pending;}}

    void StopPetClickTimer462(){
        if(petClickTimer462==null)return;
        petClickTimer462.Stop();petClickTimer462.Tick-=PetClickDue462;petClickTimer462=null;
    }
    void CancelPetClicks462(){
        StopPetClickTimer462();
        if(petClicks462!=null)petClicks462.Clear();
    }
    void CancelPetInteraction462(){CancelPetClicks462();EndPetMoment462();}
    void PetOutsidePress462(object sender,MouseButtonEventArgs e){
        if(!ManualPetBusy462)return;
        for(var node=e.OriginalSource as DependencyObject;node!=null;){
            if(node==petHit462)return;
            node=node is Visual||node is System.Windows.Media.Media3D.Visual3D
                ?VisualTreeHelper.GetParent(node):LogicalTreeHelper.GetParent(node);
        }
        CancelPetInteraction462();
    }
    void BeginPetPress462(double now){
        StopPetClickTimer462();
        if(petClicks462==null)petClicks462=new PetClick462(System.Windows.Forms.SystemInformation.DoubleClickTime);
        DispatchPetClicks462(petClicks462.Down(now),now);
    }
    void EndPetPress462(PetRelease462 release,double now,Point? at=null){
        if(release!=PetRelease462.Tap)CancelPetClicks462();
        if(release==PetRelease462.Cancel)return;
        lastTap=DateTime.Now;
        switch(release){
        case PetRelease462.Drag:
            LifeStartExplore(-1,true,at,opt.PetType,21);return;
        case PetRelease462.Paw:EndPetMoment462();PlayLifeGesture("highfive");return;
        case PetRelease462.Nose:EndPetMoment462();PlayLifeGesture("nose");return;
        case PetRelease462.Hold:EndPetMoment462();PlayLifeGesture("pat");return;
        case PetRelease462.Tap:
            if(petClicks462==null)return;
            DispatchPetClicks462(petClicks462.Up(now),now);
            ArmPetClickTimer462();return;
        }
    }
    void ArmPetClickTimer462(){
        StopPetClickTimer462();
        if(testing||petClicks462==null||!petClicks462.Waiting)return;
        double wait=Math.Max(1,Math.Ceiling(petClicks462.Next-PetStamp462()));
        petClickTimer462=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromMilliseconds(wait)};
        petClickTimer462.Tick+=PetClickDue462;petClickTimer462.Start();
    }
    void PetClickDue462(object sender,EventArgs e){
        if(sender!=petClickTimer462)return;
        DrainPetClicks462(PetStamp462());
    }
    void DrainPetClicks462(double now){
        StopPetClickTimer462();
        if(petClicks462==null)return;
        DispatchPetClicks462(petClicks462.Poll(now),now);
        if(petClicks462.Waiting)ArmPetClickTimer462();
    }
#if CHECK
    int testWalks48;
#endif
    void DispatchPetClicks462(PetClickResult462 result,double now){
        if(result==PetClickResult462.None||WindowState==WindowState.Minimized||pane!=null||!testing&&!IsActive)return;
        if(result==PetClickResult462.Chat){Chat();return;}
        if(result==PetClickResult462.Five){
            if(!CanPresentPetMoment462())return;
            EndPetMoment462();
#if CHECK
            if(testing){testWalks48++;return;}
#endif
            Roam();return;
        }
        PresentPetMoment462(result==PetClickResult462.Three,result==PetClickResult462.Double,now);
    }
    bool CanPresentPetMoment462(){
        return bird!=null&&lifeHeader!=null&&TapDeck462.Allowed(LifeVisualAllowed(true),testing||IsActive,pane!=null,Focusing,OnTrip,LifeVisiting);
    }
    void PresentPetMoment462(bool five,bool mayInvite,double now){
        if(!CanPresentPetMoment462())return;
        EndPetMoment462();
        // Hidden visits originate only from the direct gesture, not from the
        // settings preview. The automatic visits switches keep their meaning.
        if(mayInvite&&!testing&&mix.Next(4)==0){
            int other=mix.Next(5)==0?-1:LifePrefs.NextPet(opt.PetType,mix.Next(2));
            if(LifeTryHiddenVisit462(other))return;
        }
        StopGesture();LifeEndCompanionVisuals();
        int pet=opt.PetType;petMoment462=bird;
        petStory462=tapDeck462.Next(pet,five);
        petMomentStill462=life.Reduced;
        petMomentStart462=now;
        LifeShowCaption(NicknameFor(pet)+"  ·  "+petStory462.Line,4.2);petCaption462=lifeCaption;
        ShowPetMomentFrame462(now);
        if(!testing&&petMoment462!=null){
            petMomentTimer462=new DispatcherTimer(DispatcherPriority.Background){
                Interval=TimeSpan.FromMilliseconds(petMomentStill462?4200:life.LowPower?74:46)};
            petMomentTimer462.Tick+=PetMomentTick462;petMomentTimer462.Start();
        }
    }
    void PetMomentTick462(object sender,EventArgs e){
        if(sender==petMomentTimer462)ShowPetMomentFrame462(PetStamp462());
    }
    void ShowPetMomentFrame462(double now){
        if(petMoment462==null)return;
        double t=Math.Max(0,(now-petMomentStart462)/4200.0);
        if(t>=.999||petMoment462!=bird||!CanPresentPetMoment462()){EndPetMoment462();return;}
        if(!petMomentStill462||t==0)petMoment462.SetTapStory462(petStory462,t,petMomentStill462);
    }
    void EndPetMoment462(){
        if(petMomentTimer462!=null){
            petMomentTimer462.Stop();petMomentTimer462.Tick-=PetMomentTick462;petMomentTimer462=null;
        }
        if(petMoment462!=null)petMoment462.SetTapStory462(null,0,true);
        petMoment462=null;petStory462=null;
        if(petCaption462!=null&&petCaption462==lifeCaption)LifeClearCaption();
        petCaption462=null;
    }
}
}
