using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using Windows.Devices.Radios;
partial class Island{
 WebApplication api;
 readonly List<string> inboxItems=new();
 async void ToggleApi(){
 if(api!=null){var old=api;api=null;await old.StopAsync();await old.DisposeAsync();Say("Local API stopped");return;}
 var b=WebApplication.CreateSlimBuilder(new WebApplicationOptions{Args=Array.Empty<string>(),ContentRootPath=dir});b.Logging.ClearProviders();
 b.WebHost.ConfigureKestrel(k=>{k.Limits.MaxRequestBodySize=2048;k.Listen(System.Net.IPAddress.Loopback,37842);});
 var server=b.Build();var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
 server.Run(async c=>{
 var r=c.Request;
 if(api!=server||r.Headers["X-EdgeDot"]!=token||r.Method!="POST"||r.Headers.ContainsKey("Origin")||r.Path!="/tile"&&r.Path!="/notify"){c.Response.StatusCode=403;return;}
 using var reader=new StreamReader(r.Body);var message=await reader.ReadToEndAsync();
 await Dispatcher.InvokeAsync(()=>{if(api!=server)return;if(r.Path=="/tile")live=message;else Say(message);});
 c.Response.StatusCode=204;});
 try{await server.StartAsync();api=server;Clipboard.SetText($"curl.exe -H \"X-EdgeDot: {token}\" --data \"Build complete\" http://127.0.0.1:37842/notify");sequence=GetClipboardSequenceNumber();Say("API started • example with temporary token copied");}
 catch{api=null;await server.StopAsync();await server.DisposeAsync();Say("Unable to start API or copy example");}}
 void ShowNotifications(){
 var p=new StackPanel{Margin=M(14)};var w=new Window{Width=400,Height=445,Title="EdgeDot • Notification history",Background=Ink("#111115"),Content=new ScrollViewer{Content=p,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
 var head=Row(p);Txt(head,"Notifications",18);Btn(head,"Clear",()=>{inboxItems.Clear();SaveArchive();w.Close();});Btn(Row(p),o.Archive?"Disable and delete encrypted archive":"Save encrypted history on this PC",()=>{o.Archive=!o.Archive;Save();SaveArchive();w.Close();ShowNotifications();},265,o.Archive);if(inboxItems.Count==0)Txt(p,"No notifications captured this session.",14,dim);
 foreach(string item in inboxItems){var t=Txt(p,item,14,"White",320);t.TextWrapping=TextWrapping.Wrap;t.Margin=M(8);}
 w.Show();}
 async void ToggleRadio(RadioKind kind,string fallback){
 try{if(await Radio.RequestAccessAsync()!=RadioAccessStatus.Allowed)throw new Exception();
 var radio=(await Radio.GetRadiosAsync()).First(r=>r.Kind==kind);
 var next=radio.State==RadioState.On?RadioState.Off:RadioState.On;
 if(await radio.SetStateAsync(next)!=RadioAccessStatus.Allowed)throw new Exception();
 Say(kind+"  "+next);}catch{Run("ms-settings:"+fallback);}}
 void ImportCalendar(){
 var d=new Microsoft.Win32.OpenFileDialog{Filter="Calendar file|*.ics"};
 if(d.ShowDialog()!=true)return;
 var events=Logic.Calendar(Store.ReadLines(d.FileName),DateTime.Now).Where(e=>!o.Alerts.Contains(e)).Take(100).ToList();
 o.Alerts.AddRange(events);Save();Say($"Added {events.Count} upcoming events as reminders");}
}
