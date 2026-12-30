partial class Island{
 static bool testing;
 static string results;
 static void Report(string msg)=>Store.AppendAllText(Path.Combine(results,"report.txt"),msg+Environment.NewLine);
 void Smoke(){
 try{
 shelf.AddRange(new[]{"Sunset.jpg","Invoice.pdf","Project files"});
 clips.Add(new("Text","Meeting at 3 pm"));clips.Add(new("Links","https://example.org"));
 playing=true;title="Sound check";artist="EdgeDot";power="84%";metrics="CPU 12%   GPU 8%   MEM 37%";
 for(int i=-1;i<names.Length;i++){
 open=i>=0;tab=Max(0,i);Render();UpdateLayout();var label=i<0?"Compact":names[i];
 if(shell.ActualHeight<20||shell.ActualHeight>600||shell.ActualWidth<200)throw new InvalidOperationException(label+" outside expected size");
 var frame=new RenderTargetBitmap((int)Ceiling(shell.ActualWidth),(int)Ceiling(shell.ActualHeight),96,96,PixelFormats.Pbgra32);
 frame.Render(shell);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(frame));using var file=Store.Create(Path.Combine(results,label+".png"));png.Save(file);
 Report($"PASS {label} {frame.PixelWidth} x {frame.PixelHeight}");}
 Report("PASS all views");Application.Current.Shutdown(0);
 }catch(Exception ex){Report("FAIL "+ex);Application.Current.Shutdown(1);}
 }
}
