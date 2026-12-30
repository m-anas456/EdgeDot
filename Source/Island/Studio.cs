using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Threading;
partial class Island{
 ClientWebSocket obs;string scene="";bool rec,streaming;DateTime recStart,streamStart;
 void ObsPanel(Panel p){
 var row=Row(p);if(obs==null){
 Txt(row,"OBS • localhost 4455",13);var pass=row.Put(new PasswordBox{Width=140,Height=25,VerticalAlignment=VerticalAlignment.Center,ToolTip="OBS WebSocket password"});
 Btn(row,"Connect",()=>ConnectObs(pass.Password),90,true);}
 else{Txt(row,scene,13,pink,130);Btn(row,rec?"Stop REC":"Record",async()=>await Request("ToggleRecord"));Btn(row,streaming?"Stop LIVE":"Go live",async()=>{if(streaming||MessageBox.Show("Start streaming from OBS?","EdgeDot",MessageBoxButton.YesNo)==MessageBoxResult.Yes)await Request("ToggleStream");});Btn(row,"Disconnect",()=>obs?.Abort());}}
 SemaphoreSlim sendLock=new(1,1);
 async Task Send(object obj){await sendLock.WaitAsync();try{if(obs!=null)await obs.SendAsync(new ArraySegment<byte>(JsonSerializer.SerializeToUtf8Bytes(obj)),WebSocketMessageType.Text,true,CancellationToken.None);}finally{sendLock.Release();}}
 Task Request(string type)=>Send(new{op=6,d=new{requestType=type,requestId=Guid.NewGuid().ToString()}});
 async void ConnectObs(string password){
 if(obs!=null)return;obs=new();
 try{await obs.ConnectAsync(new Uri("ws://127.0.0.1:4455"),CancellationToken.None);
 while(obs.State==WebSocketState.Open){
 using var output=new MemoryStream();var buf=new byte[16384];WebSocketReceiveResult result;
 do{result=await obs.ReceiveAsync(new ArraySegment<byte>(buf),CancellationToken.None);if(result.MessageType==WebSocketMessageType.Close)return;output.Write(buf,0,result.Count);if(output.Length>1000000)return;}while(!result.EndOfMessage);
 using var msg=JsonDocument.Parse(output.ToArray());var data=msg.RootElement.GetProperty("d");
 switch(msg.RootElement.GetProperty("op").GetInt32()){
 case 0:
 if(data.TryGetProperty("authentication",out var auth)){
 string Hash(string s)=>Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
 string key=Hash(Hash(password+auth.GetProperty("salt").GetString())+auth.GetProperty("challenge").GetString());
 await Send(new{op=1,d=new{rpcVersion=1,authentication=key,eventSubscriptions=68}});}
 else await Send(new{op=1,d=new{rpcVersion=1,eventSubscriptions=68}});password="";break;
 case 2:await Request("GetCurrentProgramScene");await Request("GetRecordStatus");await Request("GetStreamStatus");break;
 case 5:var type=data.GetProperty("eventType").GetString();if(type=="RecordStateChanged")await Request("GetRecordStatus");if(type=="StreamStateChanged")await Request("GetStreamStatus");if(type=="CurrentProgramSceneChanged")await Request("GetCurrentProgramScene");break;
 case 7:
 if(!data.TryGetProperty("responseData",out var response))break;
 if(response.TryGetProperty("currentProgramSceneName",out var name))scene=name.GetString();
 if(response.TryGetProperty("outputActive",out var state)){var start=DateTime.Now.AddMilliseconds(-response.GetProperty("outputDuration").GetDouble());if(data.GetProperty("requestType").GetString()=="GetRecordStatus"){rec=state.GetBoolean();recStart=start;}else{streaming=state.GetBoolean();streamStart=start;}}
 if(open&&tab==3)Render();break;}
 }}catch{Say("Check OBS WebSocket server and password");}finally{obs.Dispose();obs=null;rec=streaming=false;scene=recording="";if(open&&tab==3)Render();}}
}
