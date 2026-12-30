partial class Island:Window{
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"EdgeDot");
 static string prefs=>Path.Combine(dir,"options.json");
 Options o=new();IntPtr handle;bool open,pin,gaming,hidden;int tab;
 DateTime entered,left,until;string notice="",live="",foreground="";Action tick;
 Border shell=new();StackPanel root=new();Watch loop=new(){Interval=TimeSpan.FromMilliseconds(80)};
 string[] names={"Music","Browser","Alerts","Chat","Scripts","Shelf","Clipboard","Widgets","Controls","Apps","Calls","Settings"};
 string[] icons={"\uE8D6","\uE774","\uEA8F","\uE8BD","\uE756","\uE8B7","\uE77F","\uECA5","\uE9E9","\uE80A","\uE720","\uE713"};
 [STAThread] static void Main(string[] args){
 testing=args.Length==1&&args[0]=="--self-test";
 if(testing){results=Path.Combine(Path.GetTempPath(),"EdgeDot-checks-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(results);dir=results;Report("Starting EdgeDot rendering checks");}
 Directory.CreateDirectory(dir);
 if(!testing&&args.Length>0){Store.WriteAllText(Path.Combine(dir,"message"),string.Join(" ",args));return;}
 using var guard=new System.Threading.Mutex(true,testing?null:"Local\\EdgeDotDesktopV2",out bool first);if(!first)return;
 var app=new Application{ShutdownMode=ShutdownMode.OnMainWindowClose};
 var toolStyle=new Style(typeof(ToolTip));
 toolStyle.Setters.Add(new Setter(Control.FontFamilyProperty,new FontFamily("Segoe UI, Arial, DejaVu Sans")));
 toolStyle.Setters.Add(new Setter(Control.BackgroundProperty,Ink("#202025")));
 toolStyle.Setters.Add(new Setter(Control.ForegroundProperty,Brushes.White));
 toolStyle.Setters.Add(new Setter(Control.BorderBrushProperty,Ink("#34343A")));
 app.Resources.Add(typeof(ToolTip),toolStyle);
 app.DispatcherUnhandledException+=(_,e)=>{e.Handled=true;if(testing){Report("FAIL "+e.Exception);app.Shutdown(1);return;}try{Store.WriteAllText(Path.Combine(dir,"error.log"),e.Exception.ToString());if(app.MainWindow is Island i)i.Say(e.Exception.Message);}catch{}};
 app.Run(new Island());
 }
 void Save()=>Store.WriteAllText(prefs,JsonSerializer.Serialize(o));
 Island(){
 try{o=JsonSerializer.Deserialize<Options>(Store.ReadAllText(prefs))??new();}catch{}
 FontFamily=new FontFamily("Segoe UI, Arial, DejaVu Sans");WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;Topmost=true;ShowInTaskbar=false;ShowActivated=false;ResizeMode=ResizeMode.NoResize;SizeToContent=SizeToContent.Height;
 Content=shell;shell.Child=root;shell.ClipToBounds=true;
 AllowDrop=true;DragOver+=(_,e)=>{if(e.Data.GetDataPresent(DataFormats.FileDrop)){e.Effects=DragDropEffects.Copy;e.Handled=true;}};
 Drop+=(_,e)=>{if(e.Data.GetData(DataFormats.FileDrop) is string[] f){AddFiles(f);Go(5);}};
 if(testing){Loaded+=(_,_)=>Dispatcher.InvokeAsync(Smoke);return;}
 SourceInitialized+=(_,_)=>{handle=new WindowInteropHelper(this).Handle;HwndSource.FromHwnd(handle).AddHook(Hook);BindKeys();};
 Loaded+=async(_,_)=>{ReadHistory();ReadArchive();Audio();Stats();Render();loop.Tick+=(_,_)=>Poll();loop.Start();StartMonitor();Dock();await InitMedia();};
 Closing+=(_,e)=>{if(capturing||finalizing){e.Cancel=true;if(capturing)stopCapture?.Invoke();Say("Saving recording • quit again once saved");}};Closed+=(_,_)=>{loop.Stop();api?.StopAsync();trace?.Dispose();StopDeck();watcher?.Dispose();};
 PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Escape){pin=false;open=false;Keyboard.ClearFocus();Render();}};
 }
 void BindKeys(){for(int j=0;j<9;j++){UnregisterHotKey(handle,j+1);if(j<3+o.Apps.Count&&j<o.Hotkeys.Length&&char.IsAsciiLetterOrDigit(o.Hotkeys[j]))RegisterHotKey(handle,j+1,0x4003,(uint)char.ToUpperInvariant(o.Hotkeys[j]));}}
 IntPtr Hook(IntPtr h,int m,IntPtr w,IntPtr l,ref bool handled){
 if(m==0x312){int id=(int)w;handled=true;
 if(id==1)Mic();else if(id==2)Pick();else if(id==3){pin=!open;open=pin;Render();}else if(id-4<o.Apps.Count)Run(o.Apps[id-4]);}
 return IntPtr.Zero;}
 void Pick(){GetCursorPos(out var p);var dc=GetDC(IntPtr.Zero);uint c=GetPixel(dc,p.X,p.Y);ReleaseDC(IntPtr.Zero,dc);string s=$"#{c&255:X2}{(c>>8)&255:X2}{(c>>16)&255:X2}";Clipboard.SetText(s);Say(s);}
 void Say(string s,int seconds=4){notice=s;until=DateTime.Now.AddSeconds(seconds);Render();}
 void Go(int n){tab=n;open=true;left=DateTime.Now;notice="";Render();}
 DateTime next;
 void Poll(){
 var now=DateTime.Now;
 if(now>next){next=now.AddSeconds(1);Stats();CheckAlerts();Notify();PrivacyUpdate();Track();tick?.Invoke();if(!open)Render();}
 if(notice!=""&&now>until){notice="";Render();}
 if(IsMouseOver){left=now;if(entered==default)entered=now;if(!open&&(now-entered).TotalMilliseconds>=o.Delay)Go(tab);}
 else {entered=default;if(open&&!pin&&!(IsKeyboardFocusWithin&&Keyboard.FocusedElement is TextBox) &&(now-left).TotalMilliseconds>430){open=false;Render();}}
 }
 void BuildCard(){
 Backdrop();root.Children.Clear();tick=null;
 bool alert=due!=null||notice!="";
 bool hide=!capturing&&!finalizing&&(hidden||gaming&&o.Game==2||o.Mode==2);
 bool strip=gaming&&o.Game==1;
 double scale=Clamp(o.Scale,.65,1.6);root.LayoutTransform=new ScaleTransform(scale,scale);
 Width=(open?525:alert?420:strip?480:228)*scale;
 Left=(SystemParameters.PrimaryScreenWidth-Width)/2;Top=o.Mode==1&&!hide?9:0;
 double r=o.Radius*scale;double top=Top>0?r:0;shell.CornerRadius=new(top,top,r,r);
 shell.Background=Ink(o.Theme switch{1=>"#A2101016",2=>"#191325",_=>"#000000"});
 shell.BorderBrush=Ink("#36FFFFFF");shell.BorderThickness=new Thickness(1,Top>0?1:0,1,1);
 root.Margin=new Thickness(0,0,0,open?(tab==0?5:14):0);
 if(!open){
 var line=Row(root);line.Height=hide&&!alert?3:alert?52:36;
 if(hide&&!alert)return;
 if(due!=null){Txt(line,"◷  "+due.Title,15,"White",200);Btn(line,"Snooze 10 min",()=>Finish(true),105);Btn(line,"Done",()=>Finish(false),60,true);}
 else if(notice!="")Txt(line,notice,14,"White",380);
 else if(capturing||finalizing){Txt(line,CaptureStatus,14,"#FF7A83");if(capturing)Btn(line,"Stop",stopCapture,56);}
 else if(strip)Txt(line,Metrics(),13);
 else if((session!=null||testing)&&!micOn&&mirrors==0&&!camera&&focusEnd==default&&recording==""&&live=="")Compact(line);
 else{if(cover!=null)line.Put(new Image{Source=cover,Width=24,Height=24,Margin=M(4)});
 Txt(line,mirrors>0||camera||micOn?"●":playing?"♫":"◆",14,mirrors>0||camera?"#FF8B50":micOn?"#74EBAC":pink);
 Txt(line,ShortText(),13,"White",110);Txt(line,nowTime(),12,dim);}
 return;}
 var nav=Row(root);
 for(int j=0;j<names.Length;j++){int n=j;var b=Btn(nav,names[n],()=>Go(n),29,false,icons[n],null,30);b.Opacity=n==tab?1:.58;
 if(n==tab){var selectedIcon=new Grid();var current=b.Child;b.Child=null;selectedIcon.Children.Add(current);selectedIcon.Put(new Border{Height=4,Width=4,CornerRadius=new(2),Background=Brushes.White,VerticalAlignment=VerticalAlignment.Bottom});b.Child=selectedIcon;}}
 Btn(nav,"Pin",()=>{pin=!pin;Render();},31,pin,"\uE718");
 if(due!=null){var a=Row(root);Txt(a,due.Title,15,pink,240);Btn(a,"Snooze 10 min",()=>Finish(true));Btn(a,"Done",()=>Finish(false));}
 else if(notice!="")Txt(Row(root),notice,12,pink,450);
 var body=root.Put(new StackPanel{Margin=new Thickness(16,3,16,0)});
 switch(tab){
 case 0:Player(body);break;case 1:Browser(body);break;case 2:Alerts(body);break;case 3:Chat(body);break;
 case 4:Scripts(body);break;case 5:Shelf(body);break;case 6:History(body);break;case 7:Widgets(body);break;
 case 8:Controls(body);break;case 9:Apps(body);break;case 10:Calls(body);break;case 11:Settings(body);break;}
 }
 string nowTime()=>DateTime.Now.ToString("HH:mm");
 string ShortText()=>recording!=""?recording:live!=""?live:focusEnd!=default?Clock(focusEnd-DateTime.Now):micOn?CallTime():mirrors>0?"Camera preview":camera?"Camera in use":playing?title:power;
 void Settings(Panel p){
 var a=Row(p);foreach(var (t,i) in new[]{"Black","Glass","Plum"}.Select((x,i)=>(x,i)))Btn(a,t,()=>{o.Theme=i;Save();Render();},67,o.Theme==i);
 Btn(a,"Dock",()=>{o.Dock=!o.Dock;Dock();Save();Render();},64,o.Dock);Btn(a,"Quit",Close,60);
 var b=Row(p);foreach(var(t,i)in new[]{"Notch","Island","Hidden"}.Select((x,i)=>(x,i)))Btn(b,t,()=>{o.Mode=i;Save();Render();},76,o.Mode==i);
 Btn(b,"Fullscreen • "+new[]{"Normal","Stats","Hide"}[o.Game],()=>{o.Game=(o.Game+1)%3;Save();Render();},147);
 var c=Row(p);Txt(c,"Size");Slide(c,90,(o.Scale-.7)*125,v=>o.Scale=.7+v*.008);Txt(c,"Radius");Slide(c,82,o.Radius*2,v=>o.Radius=(int)v/2);Txt(c,"Delay");Slide(c,85,o.Delay/10,v=>o.Delay=(int)v*10);
 var d=Row(p);Txt(d,"Hide over apps (comma-separated process names)");var hide=Input(d,o.HideApps,150);
 var e=Row(p);Txt(e,"Ctrl + Alt keys • mic, color, pin, apps 1–6");var hot=Input(e,o.Hotkeys,105);
 Btn(e,"Apply",()=>{o.HideApps=hide.Text;o.Hotkeys=hot.Text;BindKeys();Save();Say("Settings saved");},68,true);PrivacySettings(p);
 }
}
