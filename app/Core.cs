using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization.Json;
using System.Globalization;
using System.Text;
using System.Drawing;

public class Settings {
 public string city="Abu Dhabi",country="AE",method="16",Monitor="",SoundFile="";
 public bool Auto=true,Enabled=false,Startup=false,Confirmed=false,Clock=true,Sound=false,Dynamic=true;
 public int[] Delay={10,10,10,10,10};
 public int Style=1,Position=2,Scale=100,Font=16,Length=132,Thickness=3,Opacity=100,ColorValue=Color.MediumSpringGreen.ToArgb();
 public string ManualKey {get{return "city="+Uri.EscapeDataString(city)+"&country="+Uri.EscapeDataString(country);}}
 public Settings Copy(){var s=(Settings)MemberwiseClone(); s.Delay=(int[])Delay.Clone();return s;}
}
public class Fix {public double Lat,Lon; public string Key {get{return string.Format(CultureInfo.InvariantCulture,"latitude={0:F3}&longitude={1:F3}",Lat,Lon);}}}
public class Times {public string Fajr,Dhuhr,Asr,Maghrib,Isha;}
public class Day {public Times timings;}
public class CalendarResponse {public int code;public Day[] data;}
public class Prayer {
 public DateTimeOffset At;
 public int Index;
 public string Id {get{return At.ToString("yyyyMMdd",CultureInfo.InvariantCulture)+"-"+Index;}}
 public DateTimeOffset End(Settings s){return At.AddMinutes(s.Delay[Index]);}
}
public static class Store {
 public static string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PrayerLock");
 public static string PathOf(string name){return Path.Combine(Root,name);}
 public static T Parse<T>(byte[] b){using(var m=new MemoryStream(b))return (T)new DataContractJsonSerializer(typeof(T)).ReadObject(m);}
 public static T Read<T>(string file) where T:class {
  try{return Parse<T>(File.ReadAllBytes(PathOf(file)));}catch{return null;}
 }
 public static void Write(string file,object data){
  string path=PathOf(file),tmp=path+".tmp";
  using(var m=File.Create(tmp))new DataContractJsonSerializer(data.GetType()).WriteObject(m,data);
  if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
 }
 public static Settings Load(){
  var s=Read<Settings>("preferences.json");
  if(s!=null && s.Delay!=null && s.Delay.Length==5 && s.Delay.All(v=>v>=0&&v<=60))return s;
  s=new Settings();var old=Read<Settings>("settings.json");
  if(old!=null && !string.IsNullOrWhiteSpace(old.city)&&!string.IsNullOrWhiteSpace(old.country)&&old.method!=null){
   s.city=old.city;s.country=old.country;s.method=old.method;s.Auto=false;
  }
  return s;
 }
}
public static class Schedule {
 public static readonly string[] Names={"Fajr","Dhuhr","Asr","Maghrib","Isha"};
 public static List<Prayer> Decode(CalendarResponse r,DateTime month){
  if(r==null||r.code!=200||r.data==null||r.data.Length!=DateTime.DaysInMonth(month.Year,month.Month))throw new InvalidDataException();
  var events=new List<Prayer>();int day=0;
  foreach(var d in r.data){
   var t=d.timings;int i=0;day++;
   foreach(string raw in new[]{t.Fajr,t.Dhuhr,t.Asr,t.Maghrib,t.Isha}){
    DateTimeOffset at;
    if(!DateTimeOffset.TryParseExact(raw,"yyyy-MM-dd'T'HH:mm:sszzz",CultureInfo.InvariantCulture,DateTimeStyles.None,out at)
      ||at.Year!=month.Year||at.Month!=month.Month||at.Day!=day)throw new InvalidDataException();
    events.Add(new Prayer{At=at,Index=i++});
   }
  }
  return events.OrderBy(p=>p.At).ToList();
 }
 public static Prayer Select(List<Prayer> events,Settings s,DateTimeOffset now,HashSet<string> seen,out List<Prayer> due){
  due=new List<Prayer>();Prayer active=null;
  if(!s.Enabled)return null;
  foreach(var p in events){
   if(p.At>now||seen.Contains(p.Id))continue;
   double left=(p.End(s)-now).TotalSeconds;
   if(left<=0){if(left> -60)due.Add(p);}
   else if(active==null||p.End(s)<active.End(s))active=p;
  }
  return active;
 }
 static Color Blend(Color a,Color b,double x){
  x=Math.Max(0,Math.Min(1,x)); x=x*x*(3-2*x);
  return Color.FromArgb((int)(a.R+(b.R-a.R)*x),(int)(a.G+(b.G-a.G)*x),(int)(a.B+(b.B-a.B)*x));
 }
 public static Color Hue(Settings s,double left,double total){
  if(!s.Dynamic)return Color.FromArgb(s.ColorValue);
  var c=Blend(Color.FromArgb(61,222,145),Color.FromArgb(255,216,62),(.51-left/total)/.02);
  c=Blend(c,Color.FromArgb(255,135,40),(.21-left/total)/.02);
  return Blend(c,Color.FromArgb(255,68,76),(32-left)/2);
 }
}
public class Result {
 public List<Prayer> Events=new List<Prayer>();
 public string Location,Note;
 public bool Retry;
}
public static class Service {
 public static Fix Locate(){
  try{
   using(var watcher=new System.Device.Location.GeoCoordinateWatcher()){
    watcher.TryStart(true,TimeSpan.FromSeconds(8));
    var loc=watcher.Position.Location;
    if(!loc.IsUnknown)return new Fix{Lat=Math.Round(loc.Latitude,3),Lon=Math.Round(loc.Longitude,3)};
   }
  }catch{}
  return null;
 }
 public static byte[] Download(string url){
  var req=(HttpWebRequest)WebRequest.Create(url);req.Timeout=10000;req.ReadWriteTimeout=10000;req.UserAgent="PrayerLock/2.1";
  req.AllowAutoRedirect=false;
  if(req.RequestUri.Scheme!="https" || req.RequestUri.Host!="api.aladhan.com")
   throw new InvalidDataException("Unexpected calendar service.");
  using(var res=(HttpWebResponse)req.GetResponse()){
   if(res.StatusCode!=HttpStatusCode.OK)throw new InvalidDataException();
   using(var stream=res.GetResponseStream())
   using(var m=new MemoryStream()){
    var buffer=new byte[8192];
    int count;
    while((count=stream.Read(buffer,0,buffer.Length))>0){
     if(m.Length+count>1048576)throw new InvalidDataException("Calendar too large.");
     m.Write(buffer,0,count);
    }
    return m.ToArray();
   }
  }
 }
 public static Result Get(Settings s,DateTime utc,Func<Fix> locate,Func<string,byte[]> download){
  var r=new Result();Fix fix=null;
  if(s.Auto){
   fix=locate();
   if(fix!=null)Store.Write("location.json",fix);
   else {fix=Store.Read<Fix>("location.json");r.Retry=true;}
  }
  string key=fix==null?s.ManualKey:fix.Key;
  r.Location=(fix==null?s.city+", "+s.country:string.Format("{0:F3}°, {1:F3}°",fix.Lat,fix.Lon))+
   (s.Auto?(r.Retry?(fix==null?"  (fallback city)":"  (last location)"):"  (Windows)"):"");
  bool cached=false;
  foreach(int delta in new[]{0,1,-1}){
   DateTime dt=utc.AddMonths(delta);
   string suffix="-"+s.method+"-"+dt.Year+"-"+dt.Month+".json";
   string file="cal-"+BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key))).Replace("-","")+suffix;
   string url="https://api.aladhan.com/v1/calendar"+(fix==null?"ByCity":"")+"/"+dt.Year+"/"+dt.Month+"?"+key+"&method="+s.method+"&iso8601=true";
   try{
    if(download==null)throw new IOException();
    var data=Store.Parse<CalendarResponse>(download(url));var list=Schedule.Decode(data,dt);
    Store.Write(file,data);r.Events.AddRange(list);
   }catch{
    try{
     var data=Store.Read<CalendarResponse>(file);
     if(data==null&&fix==null)data=Store.Read<CalendarResponse>(Uri.EscapeDataString(s.city+"-"+s.country+suffix));
     r.Events.AddRange(Schedule.Decode(data,dt));cached=true;
    }catch{if(delta>=0)r.Retry=true;}
   }
  }
  r.Events.Sort((a,b)=>a.At.CompareTo(b.At));
  r.Retry|=cached;
  r.Note=!r.Events.Any(p=>p.At>utc&&p.At<utc.AddDays(1))?"No upcoming times within 24h. Check location or internet.":cached?"Using cached times. Will retry.": "Updated "+DateTime.Now.ToString("t")+"  ·  Method "+s.method;
  return r;
 }
}
