using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using QRCoder;
using Windows.Networking.Connectivity;
partial class Island{
 static bool PrivateNetwork(Guid id){using var q=new System.Management.ManagementObjectSearcher(@"root\StandardCimv2","SELECT InterfaceIndex,NetworkCategory FROM MSFT_NetConnectionProfile");using var items=q.Get();var adapter=System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces().First(a=>Guid.TryParse(a.Id,out var g)&&g==id);int index=adapter.GetIPProperties().GetIPv4Properties().Index;return items.Cast<System.Management.ManagementObject>().Any(m=>Convert.ToInt32(m["InterfaceIndex"])==index&&Convert.ToInt32(m["NetworkCategory"])==1);}
 WebApplication deck;Window pair;
 [DllImport("user32")] static extern void mouse_event(uint flags,int dx,int dy,uint data,UIntPtr extra);
 void StopDeck(){var server=deck;deck=null;if(server!=null)_=server.StopAsync();}
 void DeckWindow(){
 if(pair!=null){pair.Activate();return;}
 var panel=new StackPanel{Margin=M(16)};pair=new Window{Title="EdgeDot • Phone",Width=420,SizeToContent=SizeToContent.Height,Background=Ink("#101014"),Content=panel,Topmost=true};
 pair.Closed+=(_,_)=>{StopDeck();pair=null;};pair.Show();
 Txt(panel,"Pair one phone",21);Txt(panel,"Only use on trusted private Wi-Fi.",14);
 Txt(panel,"Selected shelf files will be downloadable.",13,pink);
 Txt(panel,"Your phone may warn about the temporary certificate.",13,dim);
 Txt(panel,"Close to disconnect. Sessions last up to an hour.",13,dim);
 var files=selected.Where(Store.Exists).Where(x=>!x.StartsWith(@"\\")).ToArray();
 Txt(panel,$"{files.Length} files  •  Incoming files go to EdgeDot’s Inbox",13);
 Btn(panel,"Open inbox",()=>{Directory.CreateDirectory(inbox);Run(inbox);});
 Btn(panel,"Start private session",async()=>{panel.Children.RemoveAt(panel.Children.Count-1);await StartDeck(panel,files);},210,true);}
 static string inbox=>Path.Combine(dir,"Inbox");
 async Task StartDeck(Panel p,string[] files){
 try{
 var profile=NetworkInformation.GetInternetConnectionProfile();
 if(profile==null||profile.GetNetworkConnectivityLevel()==NetworkConnectivityLevel.None||!PrivateNetwork(profile.NetworkAdapter.NetworkAdapterId))throw new Exception("Choose a private network in Windows settings.");
 var host=NetworkInformation.GetHostNames().First(x=>x.IPInformation?.NetworkAdapter?.NetworkAdapterId==profile.NetworkAdapter.NetworkAdapterId&&x.Type==Windows.Networking.HostNameType.Ipv4);
 var ip=IPAddress.Parse(host.CanonicalName);var bytes=ip.GetAddressBytes();
 if(!Logic.Local(bytes))throw new Exception("Private IPv4 address required.");
 using var rsa=RSA.Create(2048);var req=new CertificateRequest("CN=EdgeDot",rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);var san=new SubjectAlternativeNameBuilder();san.AddIpAddress(ip);req.CertificateExtensions.Add(san.Build());
 using var temp=req.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-2),DateTimeOffset.UtcNow.AddHours(12));
 var cert=new X509Certificate2(temp.Export(X509ContentType.Pfx),"",X509KeyStorageFlags.EphemeralKeySet);
 var builder=WebApplication.CreateSlimBuilder(new WebApplicationOptions{Args=Array.Empty<string>(),ContentRootPath=dir});builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(k=>{k.Limits.MaxRequestBodySize=64*1024*1024;k.Listen(ip,0,a=>a.UseHttps(cert));});
 var app=builder.Build();deck=app;var stopAt=DateTime.UtcNow.AddHours(1);
 string token=Convert.ToHexString(RandomNumberGenerator.GetBytes(24)),cookie=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
 bool paired=false;int pending=0;var deadline=DateTime.UtcNow.AddMinutes(5);
 app.Run(async ctx=>{
 var r=ctx.Request;var res=ctx.Response;res.Headers["Cache-Control"]="no-store";res.Headers["X-Content-Type-Options"]="nosniff";res.Headers["Referrer-Policy"]="no-referrer";
 if(deck!=app||DateTime.UtcNow>=stopAt){res.StatusCode=403;return;}
 if(r.Path=="/"+token&&r.Method=="GET"&&DateTime.UtcNow<deadline&&System.Threading.Interlocked.Exchange(ref pending,1)==0){
 try{if(!paired&&await Dispatcher.InvokeAsync(()=>pair!=null&&MessageBox.Show(pair,$"Allow phone at {ctx.Connection.RemoteIpAddress} to use your pointer, media, game and slide keys, favorites and selected files?","EdgeDot",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes)){
 paired=true;res.Cookies.Append("deck",cookie,new CookieOptions{Secure=true,HttpOnly=true,SameSite=SameSiteMode.Strict});res.Redirect("/");return;}}finally{System.Threading.Interlocked.Exchange(ref pending,0);}}
 if(!paired||r.Cookies["deck"]!=cookie){res.StatusCode=403;return;}
 if(r.Path=="/"){res.ContentType="text/html; charset=utf-8";var links=string.Join("",files.Select((f,i)=>$"<a href='/file?i={i}' download>{WebUtility.HtmlEncode(Path.GetFileName(f))}</a>"));
 var apps=await Dispatcher.InvokeAsync(()=>string.Join("",o.Apps.Select((f,i)=>$"<button onclick='send(\"app{i}\")'>{WebUtility.HtmlEncode(Path.GetFileNameWithoutExtension(f))}</button>")));
 await res.WriteAsync(phone.Replace("<!--files-->",links).Replace("<!--apps-->",apps));return;}
 if(r.Path=="/file"&&int.TryParse(r.Query["i"],out int i)&&i>=0&&i<files.Length){res.ContentType="application/octet-stream";res.Headers["Content-Disposition"]="attachment; filename*=UTF-8''"+Uri.EscapeDataString(Path.GetFileName(files[i]));await res.SendFileAsync(files[i]);return;}
 if(r.Method!="POST"||r.Headers["X-Deck"]!="yes"){res.StatusCode=403;return;}
 if(r.Path=="/upload"){Directory.CreateDirectory(inbox);string dest=Path.Combine(inbox,Guid.NewGuid().ToString("N")[..10]+"-"+Logic.UploadName(r.Query["name"].ToString()));try{await using var s=new FileStream(dest,FileMode.CreateNew,FileAccess.Write);await r.Body.CopyToAsync(s,ctx.RequestAborted);}catch{res.StatusCode=413;return;}
 await Dispatcher.InvokeAsync(()=>{AddFiles(new[]{dest});Say("Received file in Inbox • "+Path.GetFileName(r.Query["name"].ToString()));});return;}
 if(r.Path=="/text"){
 if(r.ContentLength is null or >32768){res.StatusCode=413;return;}
 using var textReader=new StreamReader(r.Body);var incoming=await textReader.ReadToEndAsync();
 await Dispatcher.InvokeAsync(()=>{if(pair!=null&&deck==app&&MessageBox.Show(pair,incoming[..Min(incoming.Length,180)]+"\n\nCopy this phone text to your clipboard?","EdgeDot",MessageBoxButton.YesNo)==MessageBoxResult.Yes)Clipboard.SetText(incoming);});return;}
 if(r.Path=="/action"){var cmd=r.Query["cmd"].ToString();await Dispatcher.InvokeAsync(()=>{
 if(deck!=app)return;
 switch(cmd){case "tap":mouse_event(2,0,0,0,0);mouse_event(4,0,0,0,0);break;
 case "move":if(int.TryParse(r.Query["x"],out int x)&&int.TryParse(r.Query["y"],out int y))mouse_event(1,Clamp(x,-80,80),Clamp(y,-80,80),0,0);break;
 case "north":Keys(38);break;case "south":Keys(40);break;case "jump":Keys(32);break;case "enter":Keys(13);break;
 case "mute":Keys(173);break;case "full":Keys(122);break;case "slides":Keys(116);break;case "esc":Keys(27);break;
 case "prior":Keys(33);break;case "later":Keys(34);break;case "wheelup":mouse_event(0x800,0,0,120,0);break;case "wheeldown":mouse_event(0x800,0,0,unchecked((uint)-120),0);break;
 case "prev":Keys(177);break;case "play":Keys(179);break;case "next":Keys(176);break;case "up":Keys(175);break;case "down":Keys(174);break;case "back":Keys(37);break;case "forward":Keys(39);break;default:if(cmd.StartsWith("app")&&int.TryParse(cmd[3..],out int n)&&n>=0&&n<o.Apps.Count)Run(o.Apps[n]);break;}});return;}
 res.StatusCode=404;});
 await app.StartAsync();if(deck!=app){await app.StopAsync();return;}
 var url=app.Urls.First()+"/"+token;
 using var qr=QRCodeGenerator.GenerateQrCode(url,QRCodeGenerator.ECCLevel.M);using var png=new PngByteQRCode(qr);p.Put(new Image{Source=Bitmap(png.GetGraphic(6)),Width=240,Height=240});Txt(p,"Scan within 5 minutes, then approve on this PC.",14,pink);
 }catch(Exception ex){StopDeck();var msg=Txt(p,ex.Message,13,pink,355);msg.TextWrapping=TextWrapping.Wrap;}
 }
 const string phone="""
<!doctype html><html><meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover"><title>EdgeDot Deck</title>
<style>
*{box-sizing:border-box}body{background:#0b0b10;color:white;font:16px system-ui;max-width:580px;margin:auto;padding:18px}header,nav,.grid{display:flex;align-items:center;gap:8px}header{justify-content:space-between}nav{overflow:auto;padding-bottom:12px}button,a,#pad,textarea{padding:16px;border:0;border-radius:17px;background:#26262e;color:white;font:inherit;text-align:center;touch-action:manipulation}button:active,button.active,.primary{background:#ff8aba;color:#24121a}nav button{font-size:13px;padding:10px 14px}a{display:block;margin:8px auto;overflow-wrap:anywhere}#pad{display:grid;place-items:center;height:36vh;touch-action:none;user-select:none;color:#ff8aba;background:radial-gradient(#363641 1px,transparent 1px) 0 0/13px 13px,#18181f}section{margin-top:8px}.grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));margin-top:10px}button{overflow-wrap:anywhere}textarea{width:100%;text-align:left}small{color:#7de4bc}#games button,#slides button{height:18vh;font-size:22px}input{max-width:100%}p{color:#acacb5}#apps{grid-template-columns:repeat(2,minmax(0,1fr))}
</style>
<header><h2>EdgeDot</h2><small id="statusText">● Paired</small></header><nav></nav>
<section id="Pointer"><div id="pad">Tap to click</div><div class="grid"><button data-k="tap">Click</button><button data-k="wheelup">Scroll ↑</button><button data-k="wheeldown">Scroll ↓</button></div><div id="apps" class="grid"><!--apps--></div></section>
<section id="Movies"><div class="grid"><button data-k="prev">Previous</button><button class="primary" data-k="play">Play / Pause</button><button data-k="next">Next</button><button data-k="down">Vol −</button><button data-k="mute">Mute</button><button data-k="up">Vol +</button><button data-k="back">Rewind</button><button data-k="full">Full screen</button><button data-k="forward">Skip</button></div></section>
<section id="Slides"><p>Focus your presentation on the PC.</p><div class="grid" id="slides"><button data-k="prior">←</button><button data-k="slides">Start</button><button data-k="later">→</button></div><button data-k="esc">End presentation</button></section>
<section id="Games"><p>Arrow keys, space and enter</p><div class="grid" id="games"><div></div><button data-k="north">↑</button><div></div><button data-k="back">←</button><button data-k="south">↓</button><button data-k="forward">→</button><button data-k="jump">A</button><div></div><button data-k="enter">B</button></div></section>
<section id="Files"><h3>Shelf</h3><!--files--><p>Send to PC · up to 64 MB</p><input type=file id=file><p id=result></p><textarea id="message" placeholder="Text for your PC" rows=3></textarea><button onclick="post('/text',message.value)">Send text to PC</button></section>
<script>
const post=async(url,body)=>{try{let r=await fetch(url,{method:'POST',headers:{'X-Deck':'yes'},body});if(r.status==403)statusText.textContent='Disconnected';return r}catch{statusText.textContent='Offline';return {ok:false}}},send=c=>post('/action?cmd='+c);
const tabs=[...document.querySelectorAll('section')],nav=document.querySelector('nav');
tabs.forEach((section,i)=>{const b=document.createElement('button');b.textContent=section.id;b.onclick=()=>tabs.forEach((s,k)=>{s.hidden=i!==k;nav.children[k].classList.toggle('active',i===k)});nav.append(b)});nav.children[0].click();
document.querySelectorAll('[data-k]').forEach(b=>b.onclick=()=>send(b.dataset.k));
let x,y,moved,last=0;pad.onpointerdown=e=>{pad.setPointerCapture(e.pointerId);x=e.clientX;y=e.clientY;moved=false};pad.onpointermove=e=>{if(!pad.hasPointerCapture(e.pointerId)||e.timeStamp-last<24)return;let dx=e.clientX-x,dy=e.clientY-y;if(Math.abs(dx)+Math.abs(dy)<2)return;last=e.timeStamp;moved=true;x=e.clientX;y=e.clientY;send('move&x='+Math.round(2*dx)+'&y='+Math.round(2*dy))};pad.onpointerup=()=>{if(!moved)send('tap')};
file.onchange=async()=>{let f=file.files[0];if(!f)return;result.textContent='Sending…';result.textContent=(await post('/upload?name='+encodeURIComponent(f.name),f)).ok?'Sent':'Failed'};
</script></html>

""";
}
