using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;
record Reminder(string Title,DateTime At,int Repeat=0);
static class Logic{
 public static DateTime Next(Reminder d,DateTime now){
 if(d.Repeat==0)throw new ArgumentException();
 var next=d.At;do{next=next.AddDays(d.Repeat==3?7:1);}while(next<=now||d.Repeat==2&&next.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday);
 return next;}
 public static List<(double time,string line)> Lyrics(IEnumerable<string> source){
 var lines=new List<(double,string)>();
 foreach(string raw in source){
 const string pattern=@"\[(\d+):(\d{1,2}(?:\.\d+)?)\]";
 foreach(Match m in Regex.Matches(raw,pattern)){
 if(int.TryParse(m.Groups[1].Value,out int minutes)&&minutes<1440&&double.TryParse(m.Groups[2].Value,CultureInfo.InvariantCulture,out var seconds)&&seconds<60)lines.Add((minutes*60+seconds,Regex.Replace(raw,pattern,"").Trim()));}}
 return lines.OrderBy(x=>x.Item1).ToList();}
 public static bool Local(byte[] ip)=>ip.Length==4&&(ip[0]==10||ip[0]==192&&ip[1]==168||ip[0]==172&&ip[1]>=16&&ip[1]<=31);
 public static bool SkipSource(string source)=>new[]{"pass","bitwarden","keeper","dashlane","enpass","roboform","proton"}.Any(source.ToLowerInvariant().Contains);

 public static IEnumerable<Reminder> Calendar(IEnumerable<string> lines,DateTime now){
 string title=null;DateTime at=default;bool active=false,skip=false;
 foreach(var raw in lines){
 string line=raw.TrimEnd();int i=line.IndexOf(':');if(i<0)continue;
 string key=line[..i].Split(';')[0],value=line[(i+1)..];
 if(line=="BEGIN:VEVENT"){title=null;at=default;active=true;skip=false;continue;}
 if(!active)continue;
 if(line=="END:VEVENT"){active=false;if(!skip&&at>now&&!string.IsNullOrWhiteSpace(title))yield return new Reminder(title,at);continue;}
 if(line=="STATUS:CANCELLED")skip=true;
 if(key=="SUMMARY")title=value.Replace(@"\,",",").Replace(@"\n"," ");
 if(key=="DTSTART"){
 if(line[..i].Contains("TZID=")){skip=true;continue;}
 bool utc=value.EndsWith("Z");DateTime.TryParseExact(value.TrimEnd('Z'),new[]{"yyyyMMdd","yyyyMMdd'T'HHmmss","yyyyMMdd'T'HHmm"},CultureInfo.InvariantCulture,utc?DateTimeStyles.AssumeUniversal:DateTimeStyles.AssumeLocal,out at);}
 }}

 public static string UploadName(string name){
 var clean=Regex.Replace(name.Replace('\\','/').Split('/').Last(),@"[^A-Za-z0-9. _-]","_").Trim(' ','.');
 if(clean.Length==0)clean="file";
 if(clean.Length>100)clean=clean[..100];
 var ext=System.IO.Path.GetExtension(clean).ToLowerInvariant();
 return ext is ".png" or ".jpg" or ".jpeg" or ".heic" or ".mp4" or ".mov" or ".txt" or ".webp" or ".pdf" ? clean : clean+".received";
 }

 public static string MatchLyrics(string folder,string title,string artist){
 if(string.IsNullOrWhiteSpace(title)||!System.IO.Directory.Exists(folder))return null;
 foreach(var stem in new[]{artist+" - "+title,title}){
 if(stem.IndexOfAny(new[]{'/',(char)92,':','*','?'})>=0)continue;
 var path=System.IO.Path.Combine(folder,stem+".lrc");
 if(System.IO.File.Exists(path))return path;}
 return null;}
}
