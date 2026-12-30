using System;
using System.Net;
var friday=new DateTime(2026,5,1,17,0,0);
void Check(bool condition,string name){if(!condition)throw new Exception(name);Console.WriteLine("PASS "+name);}
Check(Logic.Next(new Reminder("test",friday,2),friday)==friday.AddDays(3),"weekend skipped");
Check(Logic.Next(new Reminder("test",friday,3),friday.AddDays(8))==friday.AddDays(14),"missed weekly alert");
Check(Logic.Next(new Reminder("test",friday,1),friday)==friday.AddDays(1),"daily alert");
var lines=Logic.Lyrics(new[]{"[02:01.25]test","[00:04][00:01]other","[00:72]bad","[ar:meta]"});
Check(lines.Count==3&&lines[0]==(1,"other")&&lines[2].time==121.25,"timed text");
foreach(string s in new[]{"192.168.0.8","172.31.255.255","10.1.2.3"})Check(Logic.Local(IPAddress.Parse(s).GetAddressBytes()),s);
foreach(string s in new[]{"192.169.0.1","172.32.0.1","172.15.1.5","127.0.0.1","8.8.8.8","::1"})Check(!Logic.Local(IPAddress.Parse(s).GetAddressBytes()),s);
Check(Logic.SkipSource("KeePassXC")&&Logic.SkipSource("Bitwarden")&&!Logic.SkipSource("notepad"),"clipboard filtering");
var events=System.Linq.Enumerable.ToList(Logic.Calendar(new[]{"BEGIN:VCALENDAR","BEGIN:VEVENT","SUMMARY:Lab\\, east","DTSTART:20260504T093000","END:VEVENT","BEGIN:VEVENT","SUMMARY:Canceled","DTSTART:20260505T090000","STATUS:CANCELLED","END:VEVENT","END:VCALENDAR"},friday));
Check(events.Count==1&&events[0].Title=="Lab, east"&&events[0].At.Hour==9,"calendar import and cancellation");
Check(!System.Linq.Enumerable.Any(Logic.Calendar(new[]{"BEGIN:VEVENT","SUMMARY:test","DTSTART:20260101","END:VEVENT"},friday)),"past appointments ignored");
Check(Logic.UploadName(@"..\evil.exe")=="evil.exe.received","executable uploads inert");
Check(Logic.UploadName("../../photos/cat.png")=="cat.png","image basename");
Check(Logic.UploadName("bad\u202Egpj.exe").EndsWith(".received"),"right-to-left control removed");
var local=System.IO.Directory.CreateTempSubdirectory();
try{
 System.IO.File.WriteAllText(System.IO.Path.Combine(local.FullName,"Check.lrc"),"");
 Check(Logic.MatchLyrics(local.FullName,"Check","Guest")!=null,"local lyric match");
 Check(Logic.MatchLyrics(local.FullName,"../Check","Guest")==null,"no parent path lookup");
 System.IO.File.WriteAllText(System.IO.Path.Combine(local.FullName,"Guest - Check.lrc"),"");
 Check(Logic.MatchLyrics(local.FullName,"Check","Guest").EndsWith("Guest - Check.lrc"),"artist-specific local file takes priority");
}finally{local.Delete(true);}
