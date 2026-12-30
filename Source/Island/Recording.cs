using ScreenRecorderLib;
using System.Runtime.CompilerServices;
partial class Island {
 Action stopCapture,pauseCapture;
 bool includeMic,capturing,finalizing,paused;
 DateTime started,pauseStart;
 TimeSpan excluded;
 string CaptureStatus=>finalizing?"Saving…":paused?"Paused":capturing?"REC "+Clock(DateTime.Now-started-excluded):"";
 void RecordingPanel(Panel p){
 var a=Row(p);
 if(!capturing){
 Btn(a,includeMic?"Mic on":"Mic off",()=>{includeMic=!includeMic;Render();},80,includeMic);
 Btn(a,finalizing?"Saving…":"Record desktop",()=>{if(!finalizing)RecordDesktop();},134,!finalizing);
 Btn(a,"Videos",()=>Run(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos)),79);
 }else{
 Txt(a,"● Recording",14,"#FF7A83");Btn(a,paused?"Resume":"Pause",pauseCapture,84);Btn(a,"Stop & save",stopCapture,106,true);}
 }
 void RecordDesktop(){
 try{
 var folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),"EdgeDot");
 Directory.CreateDirectory(folder);
 StartRecorder(Path.Combine(folder,$"Desktop-{DateTime.Now:yyyyMMdd-HHmmss-fff}.mp4"));
 }catch(Exception ex){capturing=false;finalizing=false;Say("Recorder unavailable • check VC++ x64 and Media Foundation");Store.WriteAllText(Path.Combine(dir,"recorder-error.log"),ex.ToString());}}
 [MethodImpl(MethodImplOptions.NoInlining)]
 void StartRecorder(string file){
 var audio=new AudioOptions{IsAudioEnabled=true,IsInputDeviceEnabled=includeMic,IsOutputDeviceEnabled=true};
 var rec=Recorder.CreateRecorder(new RecorderOptions{AudioOptions=audio});
 void Finish(string error){Dispatcher.InvokeAsync(()=>{
 capturing=paused=finalizing=false;stopCapture=pauseCapture=null;rec.Dispose();
 if(error==null){AddFiles(new[]{file});Say("Recording saved to Videos / EdgeDot");}
 else{Store.WriteAllText(Path.Combine(dir,"recorder-error.log"),error);Say("Recording failed • check recorder-error.log");}
 });}
 rec.OnRecordingComplete+=(_,_)=>Finish(null);rec.OnRecordingFailed+=(_,e)=>Finish(e.Error??"Recording failed");
 stopCapture=()=>{if(!capturing)return;capturing=false;finalizing=true;rec.Stop();Render();};
 pauseCapture=()=>{if(paused){rec.Resume();excluded+=DateTime.Now-pauseStart;}else{rec.Pause();pauseStart=DateTime.Now;}paused=!paused;Render();};
 started=DateTime.Now;excluded=TimeSpan.Zero;paused=false;capturing=true;
 try{rec.Record(file);}catch{rec.Dispose();throw;}Render();}
}
