using System.Net.Http;
using System.Net.NetworkInformation;
partial class Island{
 static HttpClient http=new(){Timeout=TimeSpan.FromSeconds(8)};
 [StructLayout(LayoutKind.Sequential)] struct MemoryStatus{public uint size,percent;public ulong total,available,page,freePage,virtualMem,freeVirtual,extended;}
 [DllImport("kernel32")]static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
 int priorBattery=-1;
 string power="Desktop",weather="Set a city",metrics="",gpu="—",recording="";
 string Metrics()=>fps+metrics;
 PerformanceCounter cpu,mem;PerformanceCounter[] engines;
 long received,sent;DateTime sample;bool sampling;int counter;
 void StartMonitor(){
 StartLight();WatchFolder();Weather();
 Task.Run(()=>{try{cpu=new("Processor","% Processor Time","_Total");mem=new("Memory","% Committed Bytes In Use");var cat=new PerformanceCounterCategory("GPU Engine");engines=cat.GetInstanceNames().Where(n=>n.EndsWith("engtype_3D")).Select(n=>new PerformanceCounter("GPU Engine","Utilization Percentage",n)).ToArray();}catch{}});}
 async void Stats(){
 GetSystemPowerStatus(out var b);power=b.Percent<=100?(b.Ac==1?"⚡ ":"")+b.Percent+"%":"AC power";
 if(priorBattery>=0&&b.Percent<=100&&b.Percent!=priorBattery&&!open)Say("Battery   "+power,2);priorBattery=b.Percent;
 var hwnd=GetForegroundWindow();if(hwnd!=handle){
 GetWindowThreadProcessId(hwnd,out var pid);activePid=pid;if(trace!=null)fps="FPS "+System.Threading.Interlocked.Exchange(ref frames,0)+"    ";try{using var proc=Process.GetProcessById(pid);foreground=proc.ProcessName;}catch{foreground="";}
 hidden=o.HideApps.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(foreground,StringComparer.OrdinalIgnoreCase);
 var dpi=VisualTreeHelper.GetDpi(this);gaming=foreground!="explorer"&&GetWindowRect(hwnd,out var r)&&r.L==0&&r.T==0&&Abs(r.R-SystemParameters.PrimaryScreenWidth*dpi.DpiScaleX)<3&&Abs(r.B-SystemParameters.PrimaryScreenHeight*dpi.DpiScaleY)<3;}
 Listen();if(++counter%30==0)Audio();
 if(sampling)return;sampling=true;
 try{metrics=await Task.Run(()=>{
 float Read(PerformanceCounter pc){try{return pc?.NextValue()??0;}catch{return 0;}}
 if(engines!=null)gpu=Min(100,engines.Sum(Read)).ToString("0")+"%";
 var nets=NetworkInterface.GetAllNetworkInterfaces().Where(i=>i.OperationalStatus==OperationalStatus.Up&&i.NetworkInterfaceType!=NetworkInterfaceType.Loopback).Select(n=>n.GetIPStatistics()).ToArray();
 long rx=nets.Sum(n=>n.BytesReceived),tx=nets.Sum(n=>n.BytesSent);double seconds=Max(.1,(DateTime.Now-sample).TotalSeconds)*1048576;
 var ram=new MemoryStatus{size=64};var load=GlobalMemoryStatusEx(ref ram)?ram.percent:Read(mem);string result=$"CPU  {Read(cpu):0}%     GPU  {gpu}     RAM  {load:0}%     ↓ {Max(0,(rx-received)/seconds):0.0}    ↑ {Max(0,(tx-sent)/seconds):0.0} MB/s";
 sample=DateTime.Now;received=rx;sent=tx;return result;});}catch{}finally{sampling=false;}
 }
 Reminder due;DateTime focusEnd;TimeSpan remaining=TimeSpan.FromMinutes(25);
 void CheckAlerts(){
 if(focusEnd!=default&&focusEnd<=DateTime.Now){focusEnd=default;remaining=TimeSpan.FromMinutes(25);o.Alerts.Add(new("Focus complete",DateTime.Now));Save();}
 if(due==null&&(due=o.Alerts.OrderBy(x=>x.At).FirstOrDefault(x=>x.At<=DateTime.Now))!=null){System.Media.SystemSounds.Exclamation.Play();Render();}}
 void Finish(bool snooze){
 var d=due;due=null;o.Alerts.Remove(d);
 if(snooze)o.Alerts.Add(d with{At=DateTime.Now.AddMinutes(10)});
 else if(d.Repeat>0){o.Alerts.Add(d with{At=Logic.Next(d,DateTime.Now)});}Save();Render();}
 void Alerts(Panel p){
 var a=Row(p);var label=Txt(a,"",19,"White",75);tick=()=>label.Text=Clock(focusEnd==default?remaining:focusEnd-DateTime.Now);tick();
 foreach(int n in new[]{5,15,25,50})Btn(a,n+"m",()=>{remaining=TimeSpan.FromMinutes(n);focusEnd=default;Render();},48);
 Btn(a,focusEnd==default?"Start":"Pause",()=>{if(focusEnd==default)focusEnd=DateTime.Now+remaining;else{remaining=focusEnd-DateTime.Now;focusEnd=default;}Render();},72,true);
 var b=Row(p);var msg=Input(b,"",190);msg.ToolTip="Reminder title";var when=Input(b,DateTime.Now.AddMinutes(30).ToString("g"),160);when.ToolTip="Local date and time";
 var c=Row(p);foreach(int n in new[]{10,30,60})Btn(c,"+"+n+" min",()=>when.Text=DateTime.Now.AddMinutes(n).ToString("g"));
 var repeat=c.Put(new ComboBox{ItemsSource=new[]{"Once","Daily","Weekdays","Weekly"},SelectedIndex=0,Width=96,Margin=M(4),VerticalAlignment=VerticalAlignment.Center});
 Btn(c,"Set reminder",()=>{if(!DateTime.TryParse(when.Text,out var dt)||string.IsNullOrWhiteSpace(msg.Text)){when.BorderBrush=Brushes.OrangeRed;when.BorderThickness=M(1);return;}o.Alerts.Add(new(msg.Text,dt,repeat.SelectedIndex));Save();Render();},100,true);
 Btn(Row(p),"Import calendar (.ics)",ImportCalendar,180);var list=new StackPanel();p.Put(new ScrollViewer{Content=list,MaxHeight=118,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
 foreach(var d in o.Alerts.OrderBy(x=>x.At)){var row=Row(list);Txt(row,d.Title,13,"White",210);Txt(row,d.At.ToString("g"),12,dim,145);Btn(row,"×",()=>{o.Alerts.Remove(d);if(d==due)due=null;Save();Render();},35);}
 }
 async void Weather(){if(o.City=="")return;
 try{var json=await http.GetStringAsync("https://geocoding-api.open-meteo.com/v1/search?count=1&name="+Uri.EscapeDataString(o.City));var item=JsonDocument.Parse(json).RootElement.GetProperty("results")[0];var lat=item.GetProperty("latitude").GetRawText();var lon=item.GetProperty("longitude").GetRawText();
 var data=await http.GetStringAsync($"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m");
 weather=JsonDocument.Parse(data).RootElement.GetProperty("current").GetProperty("temperature_2m")+" °C   "+o.City;}catch{weather="Weather unavailable";}if(open&&tab==7)Render();}
 string[] widgetNames={"Local time","To do","Weather","This PC","World clock","Focus","Next alert","Network"};
 string Widget(int n)=>n switch{0=>DateTime.Now.ToString("h:mm tt   ddd"),1=>o.Tasks.FirstOrDefault()??"No tasks",2=>weather,3=>power,4=>TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now,o.Zone).ToString("HH:mm")+"  "+o.Zone,5=>Clock(focusEnd==default?remaining:focusEnd-DateTime.Now),6=>o.Alerts.OrderBy(r=>r.At).FirstOrDefault()?.Title??"All clear",_=>metrics.Split('↓').Last()};
 void Widgets(Panel p){
 var grid=p.Put(new UniformGrid{Columns=2});var texts=new List<TextBlock>();
 for(int i=0;i<4;i++){int j=i;var card=grid.Put(new Border{Background=Ink(tile),Margin=M(4),CornerRadius=new(16),Padding=M(5)});var inner=new StackPanel();card.Child=inner;
 var head=Row(inner);Txt(head,widgetNames[o.Widgets[i]],12,dim,135);Btn(head,"↻",()=>{o.Widgets[j]=(o.Widgets[j]+1)%8;Save();Render();},32,false,null,"Change widget",22);Btn(head,"↗",()=>PopWidget(o.Widgets[j]),32,false,null,"Float widget",22);
 texts.Add(Txt(inner,Widget(o.Widgets[i]),17,"White",203));}
 tick=()=>{for(int j=0;j<4;j++)texts[j].Text=Widget(o.Widgets[j]);};
 var a=Row(p);var v=Input(a,"",155);Btn(a,"Add task",()=>{if(v.Text.Trim()!="")o.Tasks.Add(v.Text);Save();Render();});Btn(a,"Done",()=>{if(o.Tasks.Count>0)o.Tasks.RemoveAt(0);Save();Render();});Btn(a,"Set city",()=>{o.City=v.Text.Trim();Save();Weather();},75,false,null,"Weather by Open-Meteo");
 var zones=Row(p).Put(new ComboBox{Width=300,ItemsSource=TimeZoneInfo.GetSystemTimeZones().Select(t=>t.Id),SelectedItem=o.Zone});zones.SelectionChanged+=(_,_)=>{o.Zone=(string)zones.SelectedItem;Save();};}
 void PopWidget(int n){var w=new Window{WindowStyle=WindowStyle.None,Width=240,Height=84,Background=Ink(tile),ResizeMode=ResizeMode.NoResize};var a=new StackPanel{Margin=M(8)};w.Content=a;Txt(a,widgetNames[n]+"   ·   Right-click to close",12,dim);var val=Txt(a,Widget(n),18);w.MouseLeftButtonDown+=(_,_)=>w.DragMove();w.MouseRightButtonUp+=(_,_)=>w.Close();var t=new Watch{Interval=TimeSpan.FromSeconds(1)};t.Tick+=(_,_)=>val.Text=Widget(n);w.Closed+=(_,_)=>t.Stop();t.Start();w.Show();}
 void Apps(Panel p){
 foreach(var path in o.Apps){var r=Row(p);Btn(r,Path.GetFileNameWithoutExtension(path),()=>Run(path),320);Btn(r,"Remove",()=>{o.Apps.Remove(path);BindKeys();Save();Render();},85);}
 if(o.Apps.Count<6)Btn(Row(p),"+  Add favorite",()=>{var dialog=new Microsoft.Win32.OpenFileDialog{Filter="Applications|*.exe;*.lnk"};if(dialog.ShowDialog()==true){o.Apps.Add(dialog.FileName);BindKeys();Save();Render();}},160,true);
 Btn(Row(p),"Phone deck & file transfer",DeckWindow,210);}
}
