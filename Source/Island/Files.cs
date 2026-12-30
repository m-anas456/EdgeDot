using System.Security.Cryptography;
using System.Collections.Specialized;
partial class Island{
 List<string> shelf=new(); HashSet<string> selected=new();
 void AddFiles(string[] paths){shelf=paths.Concat(shelf).Distinct().Take(100).ToList();selected.IntersectWith(shelf);}
 void Shelf(Panel p){
 var head=Row(p);Txt(head,$"Shelf    ·    {selected.Count} selected",15,"White",158);
 Btn(head,"All",()=>{selected=shelf.ToHashSet();Render();});Btn(head,"Phone",DeckWindow);Btn(head,"Clear",()=>{shelf.Clear();selected.Clear();Render();});
 if(shelf.Count==0){Txt(Row(p),"Drop files here, then drag them into another app.",14,dim);return;}
 var line=new StackPanel{Orientation=Orientation.Horizontal};p.Put(new ScrollViewer{Content=line,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled});
 foreach(var path in shelf){
 var stack=line.Put(new StackPanel{Width=116});var row=Row(stack);
 Btn(row,selected.Contains(path)?"✓":"○",()=>{if(!selected.Add(path))selected.Remove(path);Render();},32,selected.Contains(path),null,null,23);
 Btn(row,"×",()=>{shelf.Remove(path);selected.Remove(path);Render();},32,false,null,null,23);
 var card=stack.Put(new Border{Height=70,Background=Ink(tile),CornerRadius=new(14),Margin=M(4),ToolTip=path});
 var label=new TextBlock{Text=Directory.Exists(path)?"Folder":Path.GetExtension(path).ToUpper(),Foreground=Ink(pink),FontSize=18,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};card.Child=label;
 if(new[]{".png",".jpg",".jpeg",".webp"}.Contains(Path.GetExtension(path).ToLowerInvariant()))try{var b=new BitmapImage();b.BeginInit();b.CacheOption=BitmapCacheOption.OnLoad;b.DecodePixelWidth=120;b.UriSource=new Uri(path);b.EndInit();card.Child=new Image{Source=b};}catch{}
 card.MouseLeftButtonDown+=(_,_)=>{var paths=selected.Contains(path)?selected.ToArray():new[]{path};DragDrop.DoDragDrop(card,new DataObject(DataFormats.FileDrop,paths),DragDropEffects.Copy);};
 Txt(stack,Path.GetFileName(path),12,"White",105);}
 }
 record ClipItem(string Kind,string Value,bool Pin=false);
 List<ClipItem> clips=new();string filter="All";uint sequence;
 static string historyPath=>Path.Combine(dir,"clips.dat");
 [DllImport("user32")] static extern uint GetClipboardSequenceNumber();
 [DllImport("user32")] static extern IntPtr GetClipboardOwner();
 void ReadHistory(){sequence=GetClipboardSequenceNumber();try{clips=JsonSerializer.Deserialize<List<ClipItem>>(ProtectedData.Unprotect(Store.ReadAllBytes(historyPath),null,DataProtectionScope.CurrentUser))??new();}catch{}}
 void Persist(){clips=clips.OrderByDescending(x=>x.Pin).Take(35).ToList();Store.WriteAllBytes(historyPath,ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(clips),null,DataProtectionScope.CurrentUser));}
 void Collect(){if(!o.History||sequence==GetClipboardSequenceNumber())return;
 try{GetWindowThreadProcessId(GetClipboardOwner(),out var pid);if(pid==0)return;using var proc=Process.GetProcessById(pid);string source=proc.ProcessName.ToLowerInvariant();
 sequence=GetClipboardSequenceNumber();
 if(Logic.SkipSource(source)||new[]{"ExcludeClipboardContentFromMonitorProcessing","CanIncludeInClipboardHistory","CanUploadToCloudClipboard"}.Any(Clipboard.ContainsData))return;
 ClipItem c;if(Clipboard.ContainsFileDropList())c=new("Files",string.Join("\n",Clipboard.GetFileDropList().Cast<string>()));
 else if(Clipboard.ContainsText()){var s=Clipboard.GetText();if(s.Length>64000||s=="")return;c=new(s.StartsWith("http")?"Links":"Text",s);}
 else if(Clipboard.ContainsImage()){var b=Clipboard.GetImage();if(b.PixelHeight*(long)b.PixelWidth>5000000)return;var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));using var stream=new MemoryStream();enc.Save(stream);if(stream.Length>1000000)return;c=new("Images",Convert.ToBase64String(stream.ToArray()));}else return;
 if(clips.Any(a=>a.Value==c.Value))return;clips.Insert(0,c);Persist();if(open&&tab==6)Render();}catch{}}
 void History(Panel p){
 var a=Row(p);foreach(var f in new[]{"All","Text","Links","Images","Files"})Btn(a,f,()=>{filter=f;Render();},f=="Images"?66:50,filter==f);
 Btn(a,o.History?"Pause":"Enable",()=>{o.History=!o.History;sequence=GetClipboardSequenceNumber();Save();Render();},68);Btn(a,"Clear",()=>{clips.Clear();Persist();Render();});
 if(!o.History)Txt(Row(p),"Off • Enabling saves future copies locally, including possible secrets.",12,dim);
 var row=new StackPanel{Orientation=Orientation.Horizontal};p.Put(new ScrollViewer{Content=row,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled});
 foreach(var c in clips.Where(c=>filter=="All"||c.Kind==filter)){
 var box=row.Put(new StackPanel{Width=152,Background=Ink(tile),Margin=M(4)});
 var b=Row(box);Txt(b,c.Kind,13,pink);Btn(b,"Pin",()=>{clips[clips.IndexOf(c)]=c with{Pin=!c.Pin};Persist();Render();},36,c.Pin);Btn(b,"×",()=>{clips.Remove(c);Persist();Render();},26);
 if(c.Kind=="Images")box.Put(new Image{Source=Bitmap(Convert.FromBase64String(c.Value)),Height=78});else{var text=Txt(box,c.Value,13,"White",140);text.TextWrapping=TextWrapping.Wrap;text.Height=78;}
 box.MouseLeftButtonUp+=(_,_)=>{if(c.Kind=="Images")Clipboard.SetImage(Bitmap(Convert.FromBase64String(c.Value)));else if(c.Kind=="Files"){var list=new StringCollection();list.AddRange(c.Value.Split('\n'));Clipboard.SetFileDropList(list);}else Clipboard.SetText(c.Value);Say("Copied");};}
 }
}
