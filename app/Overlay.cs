using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;

public static class Art {
 public static string Clock(double seconds){
  int n=(int)Math.Ceiling(seconds);return (n/60).ToString("00")+":"+(n%60).ToString("00");
 }
 public static Bitmap Render(Settings s,double left,double total,float dpi){
  float z=dpi*s.Scale/100f;
  bool clock=s.Clock&&s.Style<2;
  int prefix=(clock?(int)Math.Ceiling(s.Font*3.55)+7:0)+(s.Style==0?26:s.Style==3?16:0);
  int h=Math.Max(25,clock?s.Font*3/2:25);
  Bitmap b=new Bitmap((int)Math.Ceiling((prefix+s.Length+4)*z),(int)Math.Ceiling(h*z),PixelFormat.Format32bppPArgb);
  using(var g=Graphics.FromImage(b)){
   g.ScaleTransform(z,z);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
   Color c=Schedule.Hue(s,left,total);float x=2,y=h/2f;
   using(var ink=new SolidBrush(c)){
    if(s.Style==0){
     using(var path=new GraphicsPath()){
      path.AddBezier(x+4,y,x+3,y-5,x+9,y-6,x+11,y-10);
      path.AddBezier(x+11,y-10,x+13,y-6,x+19,y-5,x+18,y);
      path.CloseFigure();g.FillPath(Brushes.White,path);
     }
     g.FillRectangle(Brushes.White,x+4,y+1,5,8);g.FillRectangle(Brushes.White,x+13,y+1,5,8);
     g.FillRectangle(Brushes.White,x+8,y+1,6,3);
     foreach(int i in new[]{0,20}){g.FillRectangle(Brushes.White,x+i,y-5,2,14);g.FillEllipse(Brushes.White,x+i-0.5f,y-9,3,3);}
     x+=26;
    }
    if(s.Style==3){g.FillEllipse(ink,x,y-4,8,8);x+=16;}
    if(clock){
     using(var font=new Font("Segoe UI",s.Font,FontStyle.Bold,GraphicsUnit.Pixel))
     using(var shadow=new SolidBrush(Color.FromArgb(175,0,0,0)))
     using(var fmt=new StringFormat{LineAlignment=StringAlignment.Center}){
      g.DrawString(Clock(left),font,shadow,x+1,y+1,fmt);g.DrawString(Clock(left),font,Brushes.White,x,y,fmt);
     }
    }
    float w=(float)(s.Length*Math.Min(1,left/total));
    g.FillRectangle(ink,prefix+2,y-s.Thickness/2f,w,s.Thickness);
   }
  }
  return b;
 }
}
public class Overlay:Form {
 [StructLayout(LayoutKind.Sequential,Pack=1)]struct Blend{public byte op,flags,alpha,format;}
 [DllImport("user32.dll")]static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dc,ref Point pos,ref Size size,IntPtr src,ref Point origin,int key,ref Blend blend,int flags);
 [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);
 [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
 [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
 [DllImport("user32.dll")]static extern IntPtr MonitorFromPoint(Point p,int flags);
 [DllImport("shcore.dll")]static extern int GetDpiForMonitor(IntPtr m,int type,out uint x,out uint y);
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams {get{var p=base.CreateParams;p.ExStyle|=0x080800A8;return p;}}
 public Overlay(){TopMost=true;FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;}
 public static Point Place(Rectangle r,Size size,int position,int pad){
  return new Point(r.X+(position%3==0?pad:position%3==1?(r.Width-size.Width)/2:r.Width-size.Width-pad),
   r.Y+(position<3?pad:position<6?(r.Height-size.Height)/2:r.Height-size.Height-pad));
 }
 public void PaintTime(Settings s,double left,double total){
  var screen=Screen.AllScreens.FirstOrDefault(a=>a.DeviceName==s.Monitor)??Screen.PrimaryScreen;
  var rect=screen.Bounds;uint dx,dy;
  float dpi=GetDpiForMonitor(MonitorFromPoint(rect.Location,2),0,out dx,out dy)==0?dx/96f:1;
  using(var b=Art.Render(s,left,total,dpi)){
   var pos=Place(rect,b.Size,s.Position,(int)(16*dpi));var origin=Point.Empty;var size=b.Size;
   IntPtr dc=CreateCompatibleDC(IntPtr.Zero),bmp=b.GetHbitmap(Color.FromArgb(0)),old=SelectObject(dc,bmp);
   try{
    var blend=new Blend{alpha=(byte)(s.Opacity*255/100),format=1};
    SetWindowPos(Handle,new IntPtr(-1),pos.X,pos.Y,b.Width,b.Height,0x10);
    if(UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref size,dc,ref origin,0,ref blend,2)&&!Visible)Show();
   }finally{SelectObject(dc,old);DeleteObject(bmp);DeleteDC(dc);}
  }
 }
}
