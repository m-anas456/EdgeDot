partial class Island{
 [StructLayout(LayoutKind.Sequential)] struct Accent {public int state,flags,tint,anim;}
 [StructLayout(LayoutKind.Sequential)] struct Composition{public int key;public IntPtr data;public int size;}
 [DllImport("user32.dll")] static extern bool SetWindowCompositionAttribute(IntPtr window,ref Composition attr);
 bool? glass;
 void Backdrop(){
 if(handle==IntPtr.Zero||glass==(o.Theme==1))return;
 glass=o.Theme==1;
 if(!glass.Value&&!IsLoaded)return;
 IntPtr mem=IntPtr.Zero;
 try{
 var policy=new Accent{state=glass.Value?3:0,flags=2,tint=0x33151515};
 mem=Marshal.AllocHGlobal(Marshal.SizeOf<Accent>());
 Marshal.StructureToPtr(policy,mem,false);
 var info=new Composition{key=19,data=mem,size=Marshal.SizeOf<Accent>()};
 SetWindowCompositionAttribute(handle,ref info);
 }catch(EntryPointNotFoundException){}finally{if(mem!=IntPtr.Zero)Marshal.FreeHGlobal(mem);}}
 Window dock;
 [DllImport("shell32.dll",CharSet=CharSet.Unicode)] static extern IntPtr SHGetFileInfo(string path,uint attrs,ref ShellInfo info,uint size,uint flags);
 [DllImport("user32")]static extern bool DestroyIcon(IntPtr icon);
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct ShellInfo{
 public IntPtr icon;public int id;public uint attrs;
 [MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)] public string display;
 [MarshalAs(UnmanagedType.ByValTStr,SizeConst=80)] public string type;
 }
 Dictionary<string,ImageSource> cached=new();
 void DockItem(Panel a,string label,string file,Action click){
 var b=Btn(a,label,click,36,false,null,label,32);b.Background=Brushes.Transparent;
 if(string.IsNullOrEmpty(file))return;
 if(!cached.TryGetValue(file,out var image)){
 var info=new ShellInfo();try{
 SHGetFileInfo(file,0,ref info,(uint)Marshal.SizeOf<ShellInfo>(),0x100);
 if(info.icon==IntPtr.Zero)return;
 image=Imaging.CreateBitmapSourceFromHIcon(info.icon,Int32Rect.Empty,BitmapSizeOptions.FromWidthAndHeight(24,24));
 image.Freeze();if(cached.Count>100)cached.Clear();cached[file]=image;
 }finally{if(info.icon!=IntPtr.Zero)DestroyIcon(info.icon);}}
 b.Child=new Image{Source=image,Height=23,Width=23};}
 void Dock(){
 dock?.Close();if(!o.Dock)return;
 var a=new StackPanel{Orientation=Orientation.Horizontal};
 var outer=new Border{CornerRadius=new(20,20,0,0),Background=Ink("#EF07070A"),Child=a,Padding=new Thickness(9,3,9,2)};
 dock=new Window{WindowStyle=WindowStyle.None,Topmost=true,ShowActivated=false,ShowInTaskbar=false,SizeToContent=SizeToContent.WidthAndHeight,AllowsTransparency=true,Background=Brushes.Transparent,ResizeMode=ResizeMode.NoResize,Content=outer,Top=SystemParameters.WorkArea.Bottom-43};
 void Refresh(){
 a.Children.Clear();Btn(a,"Start",()=>Keys(91),35,false,"\uE80F");
 var folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),@"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar");
 var pins=o.Apps.AsEnumerable();
 if(Directory.Exists(folder))pins=pins.Concat(Directory.GetFiles(folder,"*.lnk"));
 int cap=Max(2,(int)(SystemParameters.PrimaryScreenWidth-360)/42);
 foreach(var app in pins.Distinct().Take(Min(cap/2,9)))DockItem(a,Path.GetFileNameWithoutExtension(app),app,()=>Run(app));
 foreach(var proc in Process.GetProcesses()){
 using(proc){if(a.Children.Count>=cap)continue;
 try{var h=proc.MainWindowHandle;if(h==IntPtr.Zero||proc.Id==Environment.ProcessId||!IsWindowVisible(h))continue;
 string file=null;try{file=proc.MainModule?.FileName;}catch{}
 DockItem(a,proc.MainWindowTitle,file,()=>{if(IsIconic(h))ShowWindow(h,9);SetForegroundWindow(h);});}catch{}}
 }
 Btn(a,playing?title:ShortText(),()=>Go(0),108);
 Btn(a,"Tray",()=>Keys(91,66),40);
 Btn(a,"Notifications",()=>Keys(91,78),32,false,"\uEA8F");
 Btn(a,"Quick settings",()=>Keys(91,65),32,false,"\uE9E9");
 Btn(a,nowTime(),()=>Go(2),63);dock.UpdateLayout();dock.Left=Max(0,(SystemParameters.PrimaryScreenWidth-dock.ActualWidth)/2);}
 dock.Show();Refresh();var t=new Watch{Interval=TimeSpan.FromSeconds(3)};
 t.Tick+=(_,_)=>{if(gaming){dock.Hide();return;}if(!dock.IsVisible)dock.Show();if(!dock.IsMouseOver)Refresh();};
 dock.Closed+=(_,_)=>t.Stop();t.Start();}
 [DllImport("user32")]static extern bool IsIconic(IntPtr hwnd);
}
