using System.Security.Cryptography;
using Microsoft.Win32;
partial class Island {
 string ArchivePath=>Path.Combine(dir,"notifications.dat");
 void ReadArchive(){
 if(!o.Archive)return;
 try{var items=JsonSerializer.Deserialize<string[]>(ProtectedData.Unprotect(Store.ReadAllBytes(ArchivePath),null,DataProtectionScope.CurrentUser));inboxItems.AddRange(items.Take(100));}catch{}}
 void SaveArchive(){
 if(!o.Archive||inboxItems.Count==0){Store.Delete(ArchivePath);return;}
 var encrypted=ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(inboxItems),null,DataProtectionScope.CurrentUser);
 Store.WriteAllBytes(ArchivePath+".tmp",encrypted);Store.Move(ArchivePath+".tmp",ArchivePath,true);}
 HashSet<uint> seen=new();
 bool camera;
 static bool SensorActive(string name){
 try{
 using var root=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\"+name);
 if(root==null)return false;
 foreach(string k in root.GetSubKeyNames()){
 using var key=root.OpenSubKey(k);
 if(key==null)continue;
 if(k=="NonPackaged"){foreach(var id in key.GetSubKeyNames()){using var child=key.OpenSubKey(id);if(InUse(child))return true;}}
 else if(InUse(key))return true;
 }
 }catch{}return false;
 static bool InUse(RegistryKey key)=>key?.GetValue("LastUsedTimeStart") is long start&&start>0&&key.GetValue("LastUsedTimeStop") is 0L;
 }
 void PrivacyUpdate(){
 if(counter%3==0)camera=SensorActive("webcam");
 }
 void PrivacySettings(Panel p){
 var row=Row(p);
 Btn(row,"Timed lyrics folder",()=>{var d=new OpenFolderDialog();if(d.ShowDialog()==true){o.LyricsFolder=d.FolderName;Save();Say("Local lyrics folder selected");}},147,false,null,o.LyricsFolder);
 if(o.LyricsFolder!="")Btn(row,"Forget folder",()=>{o.LyricsFolder="";Save();Render();},113);
 Btn(row,"Privacy settings",()=>Run("ms-settings:privacy-webcam"),125);}
}
