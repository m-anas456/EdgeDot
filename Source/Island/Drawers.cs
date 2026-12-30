using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;
partial class Island{
 void Browser(Panel p){Txt(Row(p),"Browser drawer",17);var a=Row(p);var url=Input(a,"https://",305);Btn(a,"Open",()=>Web(url.Text),80,true);}
 void Chat(Panel p){Txt(Row(p),"Stream chat",17);var a=Row(p);var channel=Input(a,o.Chat,210);
 void Launch(bool twitch){o.Chat=channel.Text.Trim();Save();var id=Uri.EscapeDataString(o.Chat);Web(twitch?$"https://www.twitch.tv/popout/{id}/chat?popout=":$"https://www.youtube.com/live_chat?v={id}&is_popout=1");}
 Btn(a,"Twitch",()=>Launch(true));Btn(a,"YouTube",()=>Launch(false));Txt(Row(p),"Enter a Twitch channel name or a YouTube video ID.",12,dim);ObsPanel(p);}
 void Mirror()=>Web("",true);
 async void Web(string url,bool camera=false){
 if(!camera&&(!Uri.TryCreate(url,UriKind.Absolute,out var uri)||uri.Scheme!="https")){Say("Enter an HTTPS address");return;}
 var web=new WebView2{CreationProperties=new CoreWebView2CreationProperties{UserDataFolder=Path.Combine(dir,"Browser")}};
 var w=new Window{Title=camera?"Camera mirror":"EdgeDot • Drawer",Width=440,Height=550,Topmost=true,Content=web,Background=Brushes.Black};
 if(camera)mirrors++;w.Closed+=(_,_)=>{if(camera)mirrors--;web.Dispose();};w.Show();
 try{await web.EnsureCoreWebView2Async();if(camera){
 var folder=Path.Combine(dir,"Mirror");Directory.CreateDirectory(folder);
 Store.WriteAllText(Path.Combine(folder,"index.html"),"<body style='background:black;color:white'><video autoplay muted style='transform:scaleX(-1);width:100%;height:100%'></video><script>navigator.mediaDevices.getUserMedia({video:true}).then(s=>document.querySelector('video').srcObject=s).catch(e=>document.body.textContent=e.message)</script>");
 web.CoreWebView2.SetVirtualHostNameToFolderMapping("mirror.example",folder,CoreWebView2HostResourceAccessKind.Deny);
 web.Source=new Uri("https://mirror.example/index.html");}
 else web.Source=new Uri(url);}catch{w.Close();Say("Microsoft Edge WebView2 Runtime required");}}
 FileSystemWatcher watcher;DateTime changed;string export="";
 void WatchFolder(){watcher?.Dispose();if(!Directory.Exists(o.Exports))return;watcher=new(o.Exports);watcher.Changed+=(_,e)=>Dispatcher.InvokeAsync(()=>{if(new[]{".mov",".mp4",".avi",".mkv",".webm",".wav"}.Contains(Path.GetExtension(e.FullPath).ToLowerInvariant())){changed=DateTime.Now;export=e.FullPath;}});watcher.EnableRaisingEvents=true;}
 void Track(){
 recording=streaming?"LIVE "+Clock(DateTime.Now-streamStart):rec?"REC "+Clock(DateTime.Now-recStart):"";Collect();var path=Path.Combine(dir,"message");try{if(Store.Exists(path)){var s=Store.ReadAllText(path);Store.Delete(path);if(s.StartsWith("--tile "))live=s[7..];else Say(s);}}catch{}
 if(export!=""&&Store.Exists(export)){if((DateTime.Now-changed).TotalSeconds>15){Say("Export idle • "+Path.GetFileName(export));export=live="";}else live=$"Export  {new FileInfo(export).Length/1048576} MB";}}
 void Scripts(Panel p){
 Txt(Row(p),"Local updates",18);Txt(Row(p),"EdgeDot.exe \"Build complete\"     •     EdgeDot.exe --tile \"42 tests\"",13,dim);
 var a=Row(p);Btn(a,"Clear tile",()=>{live="";Render();});Btn(a,"Watch exports",()=>{var d=new Microsoft.Win32.OpenFolderDialog();if(d.ShowDialog()==true){o.Exports=d.FolderName;Save();WatchFolder();Render();}});
 Btn(a,"Stop watching",()=>{o.Exports=export=live="";Save();WatchFolder();Render();});Txt(Row(p),o.Exports,12,pink,420);
 var apiRow=Row(p);Btn(apiRow,api==null?"Start local API":"Stop local API",ToggleApi,158);Btn(apiRow,"History",ShowNotifications,96);var tools=Row(p);Btn(tools,listener==null?"Mirror notifications":"Stop mirroring",Notifications,149);Btn(tools,trace==null?"Enable FPS":"Stop FPS",Fps,105);Btn(tools,"Windows alerts",()=>Keys(91,78));}
}
