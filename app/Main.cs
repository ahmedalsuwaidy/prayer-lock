using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Media;
using Microsoft.Win32;
using System.Threading.Tasks;

[assembly:System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
[assembly:System.Reflection.AssemblyVersion("2.1.0.0")]
[assembly:System.Reflection.AssemblyTitle("Prayer Lock")]
public class MainWindow:Form {
 [DllImport("shcore.dll")]static extern int SetProcessDpiAwareness(int mode);
 [DllImport("user32.dll",SetLastError=true)]static extern bool LockWorkStation();
 Settings s; Settings edit;
 Result data=new Result();
 HashSet<string> seen;
 Overlay overlay;
 NotifyIcon tray;
 Timer timer=new Timer();
 DateTime refreshAt,day,showUntil,listed;
 bool busy,testing;
 int generation;
 string sounded="";
 Label status,location,notice;
 Label[] times=new Label[5],locks=new Label[5];
 NumericUpDown[] delays=new NumericUpDown[5];
 CheckBox armed,auto,startup,clock,sound,dynamicLine;
 TextBox city,country;
 NumericUpDown method,scale,font,len,thickness,opacity;
 ComboBox style,monitor,position;
 Button color;
 Panel preview;
 Color green=Color.FromArgb(12,104,84),dark=Color.FromArgb(20,46,48),muted=Color.FromArgb(74,98,102);
 Control page;
 T Add<T>(T c,int x,int y,int w,int h) where T:Control{
  c.SetBounds(x,y,w,h);page.Controls.Add(c);return c;
 }
 Label L(string title,int x,int y,int w,int size=10,bool bold=false){
  return Add(new Label{Text=title,ForeColor=bold?dark:muted,TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular)},x,y,w,32);
 }
 Button B(string title,int x,int y,int w,Action click,bool primary=false){
  var b=Add(new Button{Text=title,FlatStyle=FlatStyle.Flat,BackColor=primary?green:Color.FromArgb(231,242,239),ForeColor=primary?Color.White:green,Cursor=Cursors.Hand},x,y,w,36);
  b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>click();return b;
 }
 CheckBox Check(string title,bool value,int x,int y,int w){
  return Add(new CheckBox{Text=title,Checked=value},x,y,w,30);
 }
 NumericUpDown Num(int v,int lo,int hi,int x,int y,int w=90){
  return Add(new NumericUpDown{Minimum=lo,Maximum=hi,Value=v,TextAlign=HorizontalAlignment.Center},x,y,w,30);
 }
 ComboBox Pick(string[] opts,int i,int x,int y,int w){
  var c=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},x,y,w,32);c.Items.AddRange(opts);c.SelectedIndex=Math.Max(0,i);return c;
 }
 public MainWindow(Settings settings,bool smoke=false){
  s=settings;edit=s.Copy();seen=new HashSet<string>(Store.Read<string[]>("locks.json")??new string[0]);
  Font=new Font("Segoe UI",10);ForeColor=dark;BackColor=Color.White;Text="Prayer Lock";StartPosition=FormStartPosition.CenterScreen;
  AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(624,588);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  if(!smoke)Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  page=this;
  L("Prayer Lock",24,14,220,17,true);
  armed=Check("Automatic Windows lock",s.Enabled,378,17,230);
  var pages=new Panel[3];var nav=new Button[3];
  for(int i=0;i<3;i++){
   int j=i;pages[i]=Add(new Panel{Visible=i==0},0,108,624,414);
   nav[i]=B(new[]{"Schedule","Location","Overlay"}[i],24+i*194,61,188,()=>{
    for(int k=0;k<3;k++){pages[k].Visible=k==j;nav[k].BackColor=k==j?green:Color.FromArgb(231,242,239);nav[k].ForeColor=k==j?Color.White:green;}
   },i==0);
  }
  notice=L("Save to apply changes. Close to keep running in the tray.",24,533,413,9);
  B("Save settings",450,531,150,Save,true);
  page=pages[0];
  location=L("Finding schedule…",24,0,570,12,true);
  status=L("",24,32,582,9);
  L("Prayer",24,74,118);L("Adhan",158,74,125);L("Delay (min)",305,74,125);L("Lock time",462,74,130);
  for(int i=0;i<5;i++){
   int y=108+42*i;
   L(Schedule.Names[i],24,y,120,11,true);times[i]=L("—",158,y,144);locks[i]=L("—",462,y,156);
   delays[i]=Num(s.Delay[i],0,60,306,y+4);delays[i].ValueChanged+=(o,e)=>ListTimes();
  }
  L("Next occurrence in local prayer time. A delay of 0 locks immediately.",24,318,580,9);
  B("Refresh times",24,362,165,()=>{refreshAt=DateTime.MinValue;RefreshTimes();});
  B("Test Windows lock",202,362,184,()=>{if(MessageBox.Show(this,"Lock this PC now? Sign back in with Windows Hello, PIN or password.","Test Windows lock",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)LockPC();});
  B("Hide to tray",430,362,170,Hide);
  page=pages[1];
  auto=Check("Detect location automatically with Windows",s.Auto,24,0,560);
  L("Allow desktop location access in Windows Settings. Coordinates go to AlAdhan.",24,31,589,9);
  L("Manual city or fallback",24,78,265,11,true);L("Country code",378,78,211,11,true);
  city=Add(new TextBox{Text=s.city,MaxLength=80},24,116,330,28);country=Add(new TextBox{Text=s.country,MaxLength=40},378,116,212,28);
  L("Calculation method",24,160,275,11,true);method=Num(int.Parse(s.method),0,23,24,200);
  L("16  UAE / Dubai       3  Muslim World League",140,186,460);
  L("4    Umm al-Qura      2  ISNA",140,215,460);
  L("Times refresh daily. Offline, Prayer Lock uses saved monthly schedules.",24,263,580,9);
  L("Check the calculated times against your mosque before enabling locks.",24,292,580,9);
  startup=Check("Start in the tray when I sign in to Windows",s.Startup,24,356,565);
  page=pages[2];
  preview=Add(new Panel{BackColor=dark},24,0,576,65);
  style=Pick(new[]{"1   Mosque + time + line","2   Time + line","3   Line only","4   Circle + line"},s.Style,24,81,262);
  clock=Check("Show countdown",s.Clock,306,79,210);
  L("Position",24,115,200);L("Display",306,115,260);
  position=Pick(new[]{"Top left","Top center","Top right","Middle left","Center","Middle right","Bottom left","Bottom center","Bottom right"},s.Position,24,147,262);
  var displays=new[]{"Primary display"}.Concat(Screen.AllScreens.Select(a=>a.DeviceName)).ToArray();
  monitor=Pick(displays,Array.IndexOf(displays,s.Monitor),306,147,294);
  int col=24;foreach(string label in new[]{"Size %","Font px","Line px","Stroke px","Opacity %"}){L(label,col,183,109);col+=117;}
  scale=Num(s.Scale,50,250,24,217);font=Num(s.Font,10,32,141,217);len=Num(s.Length,40,400,258,217);thickness=Num(s.Thickness,1,12,375,217);opacity=Num(s.Opacity,10,100,492,217);
  dynamicLine=Check("Change color with time left",s.Dynamic,24,257,265);
  color=B("Fixed color",306,254,145,()=>{
   using(var d=new ColorDialog{Color=Color.FromArgb(edit.ColorValue),FullOpen=true})if(d.ShowDialog()==DialogResult.OK){
    edit.ColorValue=d.Color.ToArgb();color.BackColor=d.Color;color.ForeColor=d.Color.GetBrightness()<.5?Color.White:Color.Black;dynamicLine.Checked=false;Preview();
   }
  });color.BackColor=Color.FromArgb(s.ColorValue);color.ForeColor=color.BackColor.GetBrightness()<.5?Color.White:Color.Black;
  sound=Check("Sound at countdown start",s.Sound,24,301,272);
  B("Choose WAV",306,299,145,()=>{using(var d=new OpenFileDialog{Filter="Wave audio|*.wav"})if(d.ShowDialog()==DialogResult.OK){edit.SoundFile=d.FileName;sound.Checked=true;}});
  B("System sound",463,299,137,()=>{edit.SoundFile="";sound.Checked=true;});
  B("Test countdown",24,361,187,()=>{ReadEdit();testing=true;showUntil=DateTime.UtcNow.AddSeconds(15);Play(edit);timer.Interval=100;},true);
  L("15 seconds • test never locks Windows",227,363,373,9);
  preview.Paint+=(o,e)=>DrawPreview(e.Graphics);
  foreach(Control c in page.Controls){
   if(c is NumericUpDown)((NumericUpDown)c).ValueChanged+=(o,e)=>Preview();
   if(c is ComboBox)((ComboBox)c).SelectedIndexChanged+=(o,e)=>Preview();
   if(c is CheckBox)((CheckBox)c).CheckedChanged+=(o,e)=>Preview();
  }
  Preview();
  using(var g=CreateGraphics()){
   float factor=Math.Min(g.DpiX/96f,Math.Min((Screen.PrimaryScreen.WorkingArea.Height-60)/588f,(Screen.PrimaryScreen.WorkingArea.Width-25)/624f));
   if(factor!=1)Scale(new SizeF(factor,factor));
   if(factor<g.DpiX/96f)FitFonts(this,factor*96f/g.DpiX);
  }
  if(smoke)return;
  overlay=new Overlay();
  tray=new NotifyIcon{Icon=Icon,Text="Prayer Lock",Visible=true,ContextMenuStrip=new ContextMenuStrip()};
  tray.DoubleClick+=(o,e)=>OpenSettings();
  tray.ContextMenuStrip.Items.Add("Settings",null,(o,e)=>OpenSettings());
  tray.ContextMenuStrip.Items.Add("Refresh times",null,(o,e)=>RefreshTimes());
  tray.ContextMenuStrip.Items.Add("Exit Prayer Lock",null,(o,e)=>{timer.Stop();tray.Dispose();overlay.Dispose();Application.Exit();});
  FormClosing+=(o,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}};
  Resize+=(o,e)=>{if(WindowState==FormWindowState.Minimized)Hide();};
  if(s.Confirmed)LoadCached();
  else{
   location.Text="Review Location, then save to fetch prayer times.";
   status.Text="AlAdhan receives your city or coordinates. Automatic locking starts off.";
  }
  timer.Interval=500;timer.Tick+=(o,e)=>TickLoop();timer.Start();
 }
 static void FitFonts(Control root,float ratio){
  foreach(Control c in root.Controls){
   if(c is Panel){FitFonts(c,ratio);continue;}
   c.Font=new Font(c.Font.FontFamily,c.Font.Size*ratio,c.Font.Style);
  }
 }
 void LoadCached(){
  var cache=Service.Get(s,DateTime.UtcNow,()=>null,null);
  if(cache.Events.Count==0)return;
  data=cache;location.Text=cache.Location;status.Text=cache.Note;ListTimes();
 }
 void OpenSettings(){WindowState=FormWindowState.Normal;Show();Activate();ListTimes();}
 void ReadEdit(){
  edit.Style=style.SelectedIndex;edit.Clock=clock.Checked;edit.Position=position.SelectedIndex;edit.Monitor=monitor.SelectedIndex==0?"":monitor.Text;
  edit.Scale=(int)scale.Value;edit.Font=(int)font.Value;edit.Length=(int)len.Value;edit.Thickness=(int)thickness.Value;edit.Opacity=(int)opacity.Value;
  edit.Sound=sound.Checked;edit.Dynamic=dynamicLine.Checked;
 }
 void Preview(){ReadEdit();clock.Enabled=edit.Style<2;preview.Invalidate();}
 readonly DateTime constructed=DateTime.UtcNow;
 void DrawPreview(Graphics g){
  double left=testing?Math.Max(.1,(showUntil-DateTime.UtcNow).TotalSeconds):600-(DateTime.UtcNow-constructed).TotalSeconds%600;
  using(var b=Art.Render(edit,left,testing?15:600,g.DpiX/96)){
   float z=Math.Min(1,Math.Min((preview.Width-8f)/b.Width,(preview.Height-4f)/b.Height));
   var size=new Size((int)(z*b.Width),(int)(z*b.Height));var pos=Overlay.Place(preview.ClientRectangle,size,edit.Position,3);
   using(var a=new System.Drawing.Imaging.ImageAttributes()){
    a.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix{Matrix33=edit.Opacity/100f});
    g.DrawImage(b,new Rectangle(pos,size),0,0,b.Width,b.Height,GraphicsUnit.Pixel,a);
   }
  }
 }
 public static void Startup(bool on){
  using(var reg=Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")){
   if(on)reg.SetValue("PrayerLock","\""+Application.ExecutablePath+"\" /tray");else reg.DeleteValue("PrayerLock",false);
  }
 }
 void Save(){
  ReadEdit();edit.city=city.Text.Trim();edit.country=country.Text.Trim();edit.method=method.Value.ToString("0");edit.Auto=auto.Checked;
  if(edit.city==""||edit.country==""){notice.Text="Enter a fallback city and country on Location.";return;}
  edit.Enabled=armed.Checked;edit.Startup=startup.Checked;edit.Delay=delays.Select(x=>(int)x.Value).ToArray();
  if(!s.Confirmed){
   string prompt="Fetch times from AlAdhan using "+(edit.Auto?"Windows coordinates or your fallback city":"your city and country")+"?";
   if(edit.Enabled){
    notice.Text="Turn off automatic lock and review times before enabling.";
    armed.Checked=false;
    return;
   }
   if(MessageBox.Show(this,prompt,"Prayer times",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
   edit.Confirmed=true;
  }
  try{Store.Write("preferences.json",edit);notice.Text="Saved. Closing this window keeps Prayer Lock running.";}
  catch(Exception ex){notice.Text="Save failed. "+ex.Message;return;}
  try{Startup(edit.Startup);}catch{notice.Text="Settings saved. Windows startup change failed.";}
  if(s.ManualKey!=edit.ManualKey||s.method!=edit.method||s.Auto!=edit.Auto){data=new Result();ListTimes();}
  s=edit.Copy();if(data.Events.Count==0)LoadCached();generation++;refreshAt=DateTime.MinValue;RefreshTimes();
 }
 async void RefreshTimes(){
  if(!s.Confirmed || busy)return;busy=true;int id=generation;var cfg=s.Copy();day=DateTime.Today;
  status.Text="Updating prayer times…";
  try{
   var result=await Task.Run(()=>Service.Get(cfg,DateTime.UtcNow,Service.Locate,Service.Download));
   if(id!=generation)return;
   data=result;location.Text=data.Location;status.Text=data.Note;ListTimes();
   refreshAt=DateTime.UtcNow.AddMinutes(result.Retry?15:cfg.Auto?60:1440);
  }catch{status.Text="Refresh failed. Retrying in 15 minutes.";refreshAt=DateTime.UtcNow.AddMinutes(15);}
  finally{busy=false;}
 }
 void ListTimes(){
  var now=DateTimeOffset.UtcNow;listed=DateTime.UtcNow;
  for(int i=0;i<5;i++){
   var p=data.Events.FirstOrDefault(a=>a.Index==i&&a.At.AddMinutes((int)delays[i].Value)>=now);
   times[i].Text=p==null?"—":p.At.ToString("ddd h:mm tt",System.Globalization.CultureInfo.InvariantCulture);
   locks[i].Text=p==null?"—":p.At.AddMinutes((int)delays[i].Value).ToString("ddd h:mm tt",System.Globalization.CultureInfo.InvariantCulture);
  }
 }
 void Play(Settings cfg){
  if(!cfg.Sound)return;
  Task.Run(()=>{try{if(File.Exists(cfg.SoundFile))using(var player=new SoundPlayer(cfg.SoundFile))player.PlaySync();else SystemSounds.Asterisk.Play();}catch{}});
 }
 void LockPC(){if(!LockWorkStation())status.Text="Windows rejected the lock request ("+Marshal.GetLastWin32Error()+").";}
 void TickLoop(){
  var now=DateTime.UtcNow;
  if(Visible&&preview.Visible)preview.Invalidate();
  if(now>=refreshAt||day!=DateTime.Today)RefreshTimes();
  if(Visible&&(now-listed).TotalSeconds>=10)ListTimes();
  List<Prayer> due;
  var active=Schedule.Select(data.Events,s,now,seen,out due);
  if(due.Count>0){
   testing=false;overlay.Hide();
   foreach(var p in due)seen.Add(p.Id);
   try{Store.Write("locks.json",seen.ToArray());}catch{status.Text="Could not record lock. Skipped for safety.";return;}
   LockPC();return;
  }
  if(now>=showUntil)testing=false;
  if(active!=null){
   if(sounded!=active.Id){sounded=active.Id;Play(s);}
   overlay.PaintTime(s,(active.End(s)-now).TotalSeconds,s.Delay[active.Index]*60);
  }else if(testing)overlay.PaintTime(edit,(showUntil-now).TotalSeconds,15);
  else if(overlay.Visible)overlay.Hide();
  int interval=active!=null||testing?100:500;if(timer.Interval!=interval)timer.Interval=interval;
 }
 [STAThread] public static void Main(string[] args){
  bool first;
  using(var mutex=new System.Threading.Mutex(true,@"Local\PrayerLock.Desktop.2",out first)){
   if(!first)return;
   System.Net.ServicePointManager.SecurityProtocol=System.Net.SecurityProtocolType.Tls12;
   SetProcessDpiAwareness(2);
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
   Directory.CreateDirectory(Store.Root);var cfg=Store.Load();
   if(!cfg.Confirmed){cfg.Enabled=false;cfg.Startup=false;}
   var window=new MainWindow(cfg);
   if(!cfg.Confirmed||!args.Contains("/tray"))window.Show();
   Application.Run();GC.KeepAlive(window);
  }
 }
}
