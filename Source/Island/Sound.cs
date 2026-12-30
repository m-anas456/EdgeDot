using NAudio.CoreAudioApi;
using Windows.Media.Control;
using Windows.Storage.Streams;
using System.Management;
using Session=Windows.Media.Control.GlobalSystemMediaTransportControlsSession;
partial class Island{
 int mirrors;string outputName="";MMDeviceEnumerator devices;MMDevice speaker,mic;bool micOn,playing;DateTime callStart;
 string title="Nothing playing",artist="Start a song in a media app";BitmapImage cover;
 GlobalSystemMediaTransportControlsSessionManager media;Session session;
 async Task InitMedia(){try{media=await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();media.CurrentSessionChanged+=(_,_)=>Dispatcher.InvokeAsync(RefreshSession);RefreshSession();}catch{}}
 void RefreshSession(){
 if(session!=null){session.MediaPropertiesChanged-=Changed;session.PlaybackInfoChanged-=Playback;}
 session=media.GetCurrentSession();if(session!=null){session.MediaPropertiesChanged+=Changed;session.PlaybackInfoChanged+=Playback;}ReadMedia();}
 void Changed(Session s,MediaPropertiesChangedEventArgs e)=>Dispatcher.InvokeAsync(ReadMedia);
 void Playback(Session s,PlaybackInfoChangedEventArgs e)=>Dispatcher.InvokeAsync(()=>{playing=s.GetPlaybackInfo()?.PlaybackStatus==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;if(open&&tab==0)Render();});
 async void ReadMedia(){
 var s=session;try{
 string name="Nothing playing",by="Start a song in a media app";BitmapImage art=null;playing=false;
 if(s!=null){var m=await s.TryGetMediaPropertiesAsync();name=m.Title;by=m.Artist;playing=s.GetPlaybackInfo()?.PlaybackStatus==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
 if(m.Thumbnail!=null)try{using var stream=await m.Thumbnail.OpenReadAsync();if(stream.Size<=8000000){using var reader=new DataReader(stream);var data=new byte[await reader.LoadAsync((uint)stream.Size)];reader.ReadBytes(data);art=Bitmap(data);}}catch{}}
 if(session!=s)return;title=name;artist=by;cover=art;if(!open||tab==0)Render();
 }catch{}}
 void Audio(){try{devices??=new();speaker=devices.GetDefaultAudioEndpoint(DataFlow.Render,Role.Multimedia);
 if(outputName!=""&&speaker.FriendlyName!=outputName&&!open)Say(speaker.FriendlyName);outputName=speaker.FriendlyName;}catch{speaker=null;}
 try{mic=devices.GetDefaultAudioEndpoint(DataFlow.Capture,Role.Communications);}catch{mic=null;}}
 void Mic(){Audio();if(mic==null){Say("No microphone available");return;}var a=mic.AudioEndpointVolume;a.Mute=!a.Mute;Say(a.Mute?"Microphone muted":"Microphone on");}
 string CallTime()=>Clock(DateTime.Now-callStart);
 void Listen(){
 try{bool active=false;var ss=mic.AudioSessionManager.Sessions;for(int i=0;i<ss.Count;i++)if((int)ss[i].State==1){active=true;break;}
 if(active&&!micOn)callStart=DateTime.Now;micOn=active;
 var v=speaker.AudioEndpointVolume;int level=v.Mute?0:(int)Round(v.MasterVolumeLevelScalar*100);
 if(oldVol>=0&&level!=oldVol&&!open)Say("Volume    "+level+"%",2);oldVol=level;
 }catch{}}
 int oldVol=-1;
 void Volume(Panel row,int w){Btn(row,"Mute speakers",()=>Keys(173),32,false,"\uE767");
 if(speaker!=null)Slide(row,w,speaker.AudioEndpointVolume.MasterVolumeLevelScalar*100,v=>speaker.AudioEndpointVolume.MasterVolumeLevelScalar=(float)v/100);
 else{Btn(row,"−",()=>Keys(174));Btn(row,"+",()=>Keys(175));}}
 void Calls(Panel p){
 Audio();var a=Row(p);var state=Txt(a,"",19,"White",245);tick=()=>state.Text=micOn?"Call   "+CallTime():"Microphone idle";tick();
 Btn(a,mic?.AudioEndpointVolume.Mute==true?"Unmute mic":"Mute mic",Mic,100,true);
 Btn(a,"Mirror",Mirror,80);
 Txt(Row(p),mic?.FriendlyName??"No microphone",14,pink,420);Txt(Row(p),speaker?.FriendlyName??"No speakers",14,dim,420);
 var b=Row(p);Volume(b,265);Btn(b,"Devices",()=>Run("ms-settings:sound"));}
 void Controls(Panel p){
 var a=Row(p);Volume(a,130);Txt(a,"☀",20);Slide(a,146,brightness,v=>{brightness=(int)v;light.Stop();light.Start();});
 var b=Row(p);foreach(var (s,uri) in new[]{("Wi-Fi","network-wifi"),("Bluetooth","bluetooth"),("Night light","nightlight"),("Focus","quiethours"),("Power","powersleep")})Btn(b,s,()=>{if(s=="Wi-Fi")ToggleRadio(Windows.Devices.Radios.RadioKind.WiFi,uri);else if(s=="Bluetooth")ToggleRadio(Windows.Devices.Radios.RadioKind.Bluetooth,uri);else Run("ms-settings:"+uri);},87);
 var c=Row(p);Btn(c,"Snip",()=>Capture(false),72);Btn(c,"Screenshot",()=>Capture(true),105);Btn(c,"Game Bar REC",()=>Keys(91,164,82),114);Btn(c,"Quick settings",()=>Keys(91,65),113);
 RecordingPanel(p);var extra=Row(p);Btn(extra,"Game Bar mic",()=>Keys(91,164,77),124);Btn(extra,"Capture settings",()=>Run("ms-settings:gaming-gamedvr"),154);Btn(extra,"Audio output",()=>Keys(91,17,86),125);
 var d=Txt(Row(p),"",13,pink);tick=()=>d.Text=Metrics();tick();
 }
 async void Capture(bool full){open=pin=false;Hide();try{await Task.Delay(300);if(full)Keys(91,44);else Keys(91,160,83);await Task.Delay(500);}finally{Show();Render();}}
 int brightness=50;Watch light=new(){Interval=TimeSpan.FromMilliseconds(250)};
 void StartLight(){light.Tick+=async(_,_)=>{light.Stop();try{await Task.Run(()=>{using var query=new ManagementObjectSearcher(@"root\WMI","SELECT * FROM WmiMonitorBrightnessMethods");using var found=query.Get();if(found.Count==0)throw new Exception();foreach(ManagementObject device in found)device.InvokeMethod("WmiSetBrightness",new object[]{1u,(byte)brightness});});if(!open)Say($"Brightness   {brightness}%");}catch{Say("Monitor brightness unavailable");}};}
}
