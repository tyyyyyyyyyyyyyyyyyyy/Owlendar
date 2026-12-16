using System;
using System.Windows;
using System.Windows.Media;
using V=OwlStudio.SkyScene;

namespace OwlStudio {
public static class Visit462Ink {
    const string Milk="#FFF5D6",Gold="#F6C881",Mint="#85D4BC",Rose="#F0A5A7";
    static double Blend(double a,double b,double q){return a+(b-a)*q;}
    public static void Draw(DrawingContext d,Visit46Script script,Visit462Beat scene,Paint[] colors){
        if(scene==null)return;
        double side=scene.CostumeScale;
        for(int i=0;i<scene.Actors.Length;i++){
            var a=scene.Actors[i];
            if(a.Reach>0)Arm462(d,a,colors[i],script.Pets[i],side,true);
        }
        if(scene.PropAlpha>.002&&scene.Prop>0){
            double size=side*(scene.Prop==1?.012:scene.Prop==4?.012:scene.Prop==10?.015:scene.Prop==9||scene.Prop==11?.017:.013);
            d.PushOpacity(scene.PropAlpha);
            d.PushTransform(new TranslateTransform(scene.PropX,scene.PropY-side*(scene.Prop==1?.022:scene.Prop==2||scene.Prop==8?.07:0)));
            d.PushTransform(new ScaleTransform(size,size));
            Visit46Art.Draw(d,scene.Prop,0,0,scene.Progress,scene.Owner>=0||scene.ContactA>=0);
            if(scene.Prop==10){
                double x=-10+19*Math.Max(0,Math.Min(1,(scene.Progress-.25)*2.5));
                double y=x<-4?2-(x+10)*.67:x<2?-2+(x+4)*.333:-x+2;
                V.Line(d,Gold,x,y,x+6,9,1.5);V.Oval(d,Milk,x,y,1.6,1.6);
            }
            d.Pop();d.Pop();d.Pop();
        }
        for(int i=0;i<scene.Actors.Length;i++){
            var a=scene.Actors[i];
            if(a.Reach>0)Arm462(d,a,colors[i],script.Pets[i],side,false);
        }
        if(scene.Prop==10&&scene.Owner>=0&&scene.PropAlpha>.15){
            var who=scene.Actors[scene.Owner];
            double rise=side*.048*(.5+.5*Math.Sin(scene.Progress*40));
            d.PushOpacity(scene.PropAlpha);
            for(int i=0;i<3;i++){
                double x=who.X+side*(.35+i*.048),y=who.Y+side*(.33+i*.055);
                V.Line(d,i==1?Gold:Milk,x,y,x+side*.063+rise,y+side*(i-1)*.04,Math.Max(1,side*.022));
            }
            d.Pop();
        }
        if(scene.Accent>.004){
            if(scene.Prop==1||scene.Prop==2&&scene.ContactA>=0){
                d.PushOpacity(scene.Accent);d.PushTransform(new TranslateTransform(scene.PropX,scene.PropY-side*(.235+.056*scene.Accent)));
                d.PushTransform(new ScaleTransform(side/132,side/132));
                V.Shape(d,"#FA92A3","M0 -3 C-5 -10 -14 -3 0 8 C14 -3 5 -10 0 -3Z");
                V.Oval(d,"#FFF3DD",-3.5,-2.6,1.25,1.1);d.Pop();d.Pop();d.Pop();
            }else Accent462(d,scene,script.Mode,side);
        }
    }
    static void Arm462(DrawingContext d,Visit46Frame q,Paint p,int animal,double side,bool arm){
        double u=q.Reach,h=q.Hand;
        // Work in the same units as the animated actor. Palms approach the
        // contact point from opposite sides without crossing the shared prop.
        double reachX=(q.HandX-q.X)*114/side,reachY=(q.HandY-q.Y)*114/side;
        double sx=h*(animal==2?21:24)+q.Facing*2,sy=87-3*q.Nod;
        double tx=Blend(h*14,reachX-h*4.3,u),ty=Blend(91,reachY,u)-4*Math.Sin(Math.PI*u);
        double dist=Math.Sqrt((tx-sx)*(tx-sx)+(ty-sy)*(ty-sy));
        d.PushOpacity(q.Opacity*Math.Min(1,u*5.5));
        d.PushTransform(new TranslateTransform(q.X,q.Y));d.PushTransform(new ScaleTransform(side/114,side/114));
        if(animal==0){
            if(arm)Limb47.WingTip(d,p,sx,sy-4,tx+4*h,ty,h);
        }else{
            if(dist>21){sx+=(tx-sx)*.38;sy+=(ty-sy)*.32;}
            if(dist>34){
                double scale=21/Math.Max(21,Math.Sqrt((tx-sx)*(tx-sx)+(ty-sy)*(ty-sy)));
                tx=sx+(tx-sx)*scale;ty=sy+(ty-sy)*scale;
            }
            if(arm)Limb47.Curl(d,p,animal==2,sx,sy,tx,ty,h);
            else Limb47.Mitten(d,p,animal==2,tx,ty,Math.Atan2(ty-sy,tx-sx)*180/Math.PI,1.08);
        }
        d.Pop();d.Pop();d.Pop();
    }
    static void Accent462(DrawingContext d,Visit462Beat b,int mode,double side){
        double f=b.Accent,r=side*.041;
        d.PushOpacity(f*.83);d.PushTransform(new TranslateTransform(b.AccentX,b.AccentY));
        if(mode==Visit46Director.Yawn){
            d.PushTransform(new ScaleTransform(side/48,side/48));
            var z=new Pen(Paint.B(Milk),1.45){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            d.DrawGeometry(null,z,Geometry.Parse("M0 3 H4 L0 8 H4 M5 -1 H10 L5 5 H10"));d.Pop();
        }else{
            bool tap=mode==Visit46Director.Tap||b.ContactA>=0;
            for(int j=0;j<(tap?5:3);j++){
                double a=-Math.PI*.94+j*(tap?.68:.73),outside=r*(tap?4.5:3.7);
                double dx=Math.Cos(a),dy=Math.Sin(a);
                V.Line(d,j%2==0?Gold:Mint,dx*outside,dy*outside,dx*(outside+1.9*r),dy*(outside+1.9*r),Math.Max(.65,r*.40));
            }
            if(tap&&b.Prop==0)V.Oval(d,Rose,0,0,r,r*.73);
        }
        d.Pop();d.Pop();
    }
}
}
