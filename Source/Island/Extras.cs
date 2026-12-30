using Windows.UI.Notifications.Management;
using Windows.UI.Notifications;
using Microsoft.Diagnostics.Tracing.Session;
using Microsoft.Diagnostics.Tracing;
using System.Threading;
partial class Island {
 void Lyrics(){
 var local=Logic.MatchLyrics(o.LyricsFolder,title,artist);
 if(local==null){var d=new Microsoft.Win32.OpenFileDialog{Filter="Timed lyrics|*.lrc"};if(d.ShowDialog()!=true)return;local=d.FileName;}
 var lines=Logic.Lyrics(Store.ReadLines(local));if(lines.Count==0){Say("No timed lines found");return;}
 var list=new ListBox{Background=Ink("#101014"),BorderThickness=M(0),Foreground=Brushes.White,FontSize=19,ItemsSource=lines.Select(x=>x.line)};
 var w=new Window{Title=title,Width=475,Height=440,Topmost=true,Content=list};
 var t=new Watch{Interval=TimeSpan.FromMilliseconds(200)};
 var target=session;var name=title;
 t.Tick+=(_,_)=>{if(target==null||session!=target||name!=title){w.Close();return;}
 var tl=target.GetTimelineProperties();var elapsed=tl.Position.TotalSeconds+(playing?(DateTimeOffset.Now-tl.LastUpdatedTime).TotalSeconds:0);int n=lines.FindLastIndex(x=>x.time<=elapsed);
 if(n>=0&&list.SelectedIndex!=n){list.SelectedIndex=n;list.ScrollIntoView(list.SelectedItem);}};
 list.PreviewMouseLeftButtonUp+=async(_,_)=>{if(list.SelectedIndex>=0&&target!=null)await target.TryChangePlaybackPositionAsync(TimeSpan.FromSeconds(lines[list.SelectedIndex].time).Ticks);};
 w.Closed+=(_,_)=>t.Stop();w.Show();t.Start();}
 UserNotificationListener listener;
 async void Notifications(){
 try{if(listener!=null){listener=null;Say("Notifications off");return;}
 var service=UserNotificationListener.Current;if(await service.RequestAccessAsync()!=UserNotificationListenerAccessStatus.Allowed)throw new Exception();
 var items=await service.GetNotificationsAsync(NotificationKinds.Toast);seen=items.Select(x=>x.Id).ToHashSet();
 listener=service;Say("Notifications on");}catch{Say("Listener unavailable • opening Windows notifications");Keys(91,78);}}
 bool reading;async void Notify(){
 if(listener==null||reading)return;reading=true;
 try{var all=await listener.GetNotificationsAsync(NotificationKinds.Toast);var messages=new List<string>();
 foreach(var item in all.OrderBy(x=>x.CreationTime)){
 if(!seen.Add(item.Id))continue;
 var binding=item.Notification?.Visual?.GetBinding(KnownNotificationBindings.ToastGeneric);
 if(binding==null)continue;
 var message=string.Join("   ",binding.GetTextElements().Select(x=>x.Text));
 if(message.Length>2048)message=message[..2048];
 messages.Add(message);inboxItems.Insert(0,item.CreationTime.LocalDateTime.ToString("g")+"   "+message);}
 seen=all.Select(x=>x.Id).ToHashSet();
 if(messages.Count>0){if(inboxItems.Count>100)inboxItems.RemoveRange(100,inboxItems.Count-100);SaveArchive();Say(messages.Last());}
 }catch{listener=null;}finally{reading=false;}}
 TraceEventSession trace;int frames,activePid;string fps="";
 void Fps(){
 if(trace!=null){trace.Dispose();trace=null;fps="";Render();return;}
 try{var current=new TraceEventSession("EdgeDotFrameCounter"+Environment.ProcessId);trace=current;
 var source=current.Source;source.Dynamic.All+=e=>{if(e.ProcessID==Volatile.Read(ref activePid)&&(int)e.ID==42)Interlocked.Increment(ref frames);};
 current.EnableProvider(new Guid("CA11C036-0102-4A2D-A6AD-F03CFED5D3C9"),TraceEventLevel.Verbose);
 Task.Run(()=>{try{source.Process();}catch{}});Say("DXGI present counter enabled");}
 catch{trace?.Dispose();trace=null;Say("Frame tracing needs Windows ETW permission");}}
}
