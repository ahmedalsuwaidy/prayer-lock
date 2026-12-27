using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
class Tests {
 static int n;
 static void Check(bool ok){if(!ok)throw new Exception("Failure "+(n+1));n++;}
 [STAThread]static void Main(){
 Store.Root=Directory.CreateDirectory("sdk/"+Guid.NewGuid()).FullName;
 var month=new DateTime(2026,10,1,0,0,0,DateTimeKind.Utc);
 var a=File.ReadAllBytes("sdk/test.json");var city=File.ReadAllBytes("sdk/city.json");
 Func<string,byte[]> offline=url=>{throw new IOException();};
 var s=new Settings();
 Check(!s.Startup && !s.Confirmed && !s.Enabled);
 try{Service.Download("http://api.aladhan.com/");Check(false);}catch(InvalidDataException){Check(true);}
 try{Service.Download("https://example.org/");Check(false);}catch(InvalidDataException){Check(true);}
 var r=Service.Get(s,month,()=>new Fix{Lat=24.453,Lon=54.377},url=>a);
 Check(r.Events.Count==155);Check(r.Events[0].At.Offset.TotalHours==4);
 Check(Service.Get(s,month,()=>null,offline).Events.Count==155);
 s.Auto=false;Check(Service.Get(s,month,()=>null,offline).Events.Count==0);
 Check(Service.Get(s,month,()=>null,url=>city).Events.Count==155);
 Check(Service.Get(s,month,()=>null,offline).Events.Count==155);
 s.method="3";Check(Service.Get(s,month,()=>null,offline).Events.Count==0);
 File.WriteAllText(Store.PathOf("settings.json"),"{\"city\":\"London\",\"country\":\"GB\",\"method\":\"3\"}");
 Check(Store.Load().city=="London"&&!Store.Load().Auto);
 Store.Write("preferences.json",s);Store.Write("preferences.json",s);Check(Store.Load().Style==1&&Store.Load().Delay[4]==10);
 var seen=new HashSet<string>();List<Prayer> due;
 var at=new DateTimeOffset(2026,10,5,12,27,0,TimeSpan.FromHours(4));
 s.Enabled=true;
 for(int i=0;i<5;i++)foreach(int delay in new[]{0,1,10,60}){
  s.Delay[i]=delay;var p=new Prayer{At=at,Index=i};var ev=new List<Prayer>{p};
  Check(Schedule.Select(ev,s,at.AddSeconds(-1),seen,out due)==null&&due.Count==0);
  Check((Schedule.Select(ev,s,at,seen,out due)!=null)==(delay>0));
  Schedule.Select(ev,s,at.AddMinutes(delay),seen,out due);Check(due.Count==1);
  Schedule.Select(ev,s,at.AddMinutes(delay+1),seen,out due);Check(due.Count==0);
  Store.Write("locks.json",new[]{p.Id});
  Schedule.Select(ev,s,at.AddMinutes(delay),new HashSet<string>(Store.Read<string[]>("locks.json")),out due);Check(due.Count==0);
 }
 Check(Art.Clock(598.9)=="09:59"&&Art.Clock(3600)=="60:00");
 Check(Schedule.Hue(s,599,600).G==222&&Schedule.Hue(s,200,600).G==216&&Schedule.Hue(s,90,600).G==135&&Schedule.Hue(s,30,600).G==68);
 Check(Overlay.Place(new Rectangle(-1920,0,1920,1080),new Size(200,25),2,16).X==-216);
 for(int i=0;i<4;i++){
  s.Style=i;using(var b=Art.Render(s,599,600,1)){Check(b.GetPixel(0,0).A==0);b.Save("sdk/overlay"+i+".png");}
 }
 var late=new Prayer{At=at.AddMinutes(5),Index=4};
 var early=new Prayer{At=at,Index=0};var pair=new List<Prayer>{early,late};
 s.Delay[0]=60;s.Delay[4]=10;
 Check(Schedule.Select(pair,s,at.AddMinutes(6),seen,out due)==late);
 Check(Schedule.Select(pair,s,at.AddMinutes(15),seen,out due)==early&&due.Single()==late);
 s.Enabled=false;Check(Schedule.Select(pair,s,at.AddMinutes(15),seen,out due)==null&&due.Count==0);
 s.Style=1;s.Sound=true;s.Monitor="display";s.Opacity=55;s.Position=8;s.Scale=150;s.Dynamic=false;
 Store.Write("preferences.json",s);var restored=Store.Load();
 Check(restored.Sound&&restored.Monitor=="display"&&restored.Opacity==55&&restored.Position==8&&restored.Scale==150);
 Check(Schedule.Hue(s,5,300).ToArgb()==s.ColorValue);
 using(var b=Art.Render(s,599,600,2))Check(b.Width==600&&b.Height==75);
 s.Scale=100;s.Clock=false;
 using(var b=Art.Render(s,599,600,1))Check(b.Width==136);
 for(int j=0;j<9;j++){
  var pos=Overlay.Place(new Rectangle(0,0,1920,1080),new Size(200,25),j,16);
  Check(pos.X==new[]{16,860,1704}[j%3]&&pos.Y==new[]{16,527,1039}[j/3]);
 }
 var months=new List<string>();
 Service.Get(s,new DateTime(2026,12,31),()=>null,url=>{months.Add(url);throw new IOException();});
 Check(months.Count==3&&months.Any(x=>x.Contains("/2027/1?"))&&months.Any(x=>x.Contains("/2026/11?")));
 var invalid=Store.Parse<CalendarResponse>(a);invalid.data[0].timings.Asr="2026-10-01T13:00:00";
 try{Schedule.Decode(invalid,month);Check(false);}catch(InvalidDataException){Check(true);}
 Application.EnableVisualStyles();
 using(var f=new MainWindow(new Settings(),true)){
  f.Show();Application.DoEvents();
  foreach(var button in f.Controls.OfType<Button>().Where(b=>b.Text!="Save settings")){
   button.PerformClick();Application.DoEvents();
   using(var b=new Bitmap(f.Width,f.Height)){using(var g=Graphics.FromImage(b))g.CopyFromScreen(f.PointToScreen(Point.Empty),Point.Empty,f.ClientSize);b.Save("sdk/"+button.Text+".png");}
  }
 }
 Console.WriteLine(n+" checks passed");
 }
}
