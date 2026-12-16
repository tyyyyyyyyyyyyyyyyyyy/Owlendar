using System;
using System.Windows;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Accessibility;
using System.Diagnostics;

namespace OwlStudio {
// Query only the desktop list's item rectangles. Never select, open or move items.
static class DesktopSpots {
    [DllImport("user32.dll", CharSet=CharSet.Unicode)]
    static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string cls,string title);
    [DllImport("user32.dll")]static extern IntPtr WindowFromPoint(System.Drawing.Point point);
    [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("oleacc.dll")]static extern int AccessibleObjectFromWindow(IntPtr hwnd,uint id,ref Guid iid,[MarshalAs(UnmanagedType.Interface)]out IAccessible acc);
    [DllImport("oleacc.dll")]static extern int AccessibleChildren(IAccessible o,int start,int max,[Out,MarshalAs(UnmanagedType.LPArray,SizeParamIndex=2)]object[] kids,out int result);
    static IntPtr View(){
        foreach(string kind in new[]{"Progman","WorkerW"}){
            IntPtr top=IntPtr.Zero;
            for(int index=0;index<64;index++){
                top=FindWindowEx(IntPtr.Zero,top,kind,null);if(top==IntPtr.Zero)break;
                var view=FindWindowEx(top,IntPtr.Zero,"SHELLDLL_DefView",null);
                if(view==IntPtr.Zero)continue;
                var list=FindWindowEx(view,IntPtr.Zero,"SysListView32",null);
                if(list!=IntPtr.Zero&&IsWindowVisible(list))return list;
            }
        }
        return IntPtr.Zero;
    }
    static bool Visible(IntPtr list,int x,int y){
        return WindowFromPoint(new System.Drawing.Point(x,y))==list;
    }
    internal static List<Point> Read(Rect bounds,double size){
        var found=new List<Point>();
        IAccessible icons=null;
        try{
            var list=View();if(list==IntPtr.Zero)return found;
            Guid iid=typeof(IAccessible).GUID;
            if(AccessibleObjectFromWindow(list,0xfffffffc,ref iid,out icons)!=0||icons==null)return found;
            int count=icons.accChildCount;
            if(count<1)return found;
            var watch=Stopwatch.StartNew();
            var random=new Random();
            int take=Math.Min(192,count),start=random.Next(count-take+1),read;
            var entries=new object[take];
            if(AccessibleChildren(icons,start,take,entries,out read)<0||read<1)return found;
            int offset=random.Next(read);
            // Depending on Explorer, each entry can be either a child identifier or its own IAccessible.
            for(int i=0;i<read&&watch.ElapsedMilliseconds<340&&found.Count<24;i++){
                object token=entries[(offset+i)%read];
                if(token==null)continue;
                int x,y,w,h;
                try{
                    var child=token as IAccessible;
                    if(child!=null)child.accLocation(out x,out y,out w,out h,0);
                    else if(token is int)icons.accLocation(out x,out y,out w,out h,token);
                    else continue;
                }catch(ArgumentException){continue;}catch(COMException){continue;}
                if(w<12||h<12||w>size*6||h>size*6)continue;
                int cx=x+w/2;
                if(!bounds.Contains(cx,y)||!Visible(list,cx,y+Math.Min(8,h/2))||
                   !Visible(list,cx,y-(int)(size*.46)))continue;
                found.Add(new Point(cx,y+2));
            }
        }catch(Exception){found.Clear();}
        finally{if(icons!=null&&Marshal.IsComObject(icons))Marshal.ReleaseComObject(icons);}
        return found;
    }
}
}
