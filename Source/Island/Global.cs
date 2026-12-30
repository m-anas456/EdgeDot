global using System;
global using System.Linq;
global using System.Collections.Generic;
global using System.Diagnostics;
global using System.IO;
global using System.Threading.Tasks;
global using System.Text;
global using System.Text.Json;
global using System.Windows;
global using System.Windows.Controls;
global using System.Windows.Controls.Primitives;
global using System.Windows.Media;
global using System.Windows.Media.Imaging;
global using System.Windows.Input;
global using System.Windows.Interop;
global using System.Windows.Threading;
global using System.Runtime.InteropServices;
global using static System.Math;
global using static Native;
global using static UI;
global using Watch=System.Windows.Threading.DispatcherTimer;
global using Store=System.IO.File;

static class Native {
 [DllImport("user32")] public static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [DllImport("user32")] public static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32")] public static extern void keybd_event(byte k,byte scan,int flags,int extra);
 [DllImport("user32")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32")] public static extern int GetWindowThreadProcessId(IntPtr h,out int id);
 [DllImport("user32")] public static extern bool GetWindowRect(IntPtr h,out Rect32 r);
 [DllImport("user32")] public static extern bool GetCursorPos(out Pt p);
 [DllImport("user32")] public static extern IntPtr GetDC(IntPtr h);
 [DllImport("user32")] public static extern int ReleaseDC(IntPtr h,IntPtr dc);
 [DllImport("gdi32")] public static extern uint GetPixel(IntPtr dc,int x,int y);
 [DllImport("user32")] public static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32")] public static extern bool ShowWindow(IntPtr h,int cmd);
 [DllImport("kernel32")] public static extern bool GetSystemPowerStatus(out Power p);
 [DllImport("user32")] public static extern bool IsWindowVisible(IntPtr h);
 public struct Pt {public int X,Y;}
 public struct Rect32 {public int L,T,R,B;}
 public struct Power {public byte Ac,Flag,Percent,Saver;public int Remaining,Full;}
 public static void Keys(params byte[] keys){foreach(var k in keys)keybd_event(k,0,0,0);foreach(var k in keys.Reverse())keybd_event(k,0,2,0);}
 public static void Run(string path){Process.Start(new ProcessStartInfo(path){UseShellExecute=true});}
}
static class UI {
 public static string pink="#FF88B9",dim="#A5A5AB",tile="#27272A";
 public static SolidColorBrush Ink(string hex)=>new((Color)ColorConverter.ConvertFromString(hex));
 public static Thickness M(double v)=>new(v);
 public static T Put<T>(this Panel p,T c) where T:UIElement{p.Children.Add(c);return c;}
 public static StackPanel Row(Panel parent)=>parent.Put(new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center});
 public static TextBlock Txt(Panel p,string s,double size=13,string color="White",double w=double.NaN){
 return p.Put(new TextBlock{Text=s,Foreground=Ink(color),FontSize=size,Width=w,TextTrimming=TextTrimming.CharacterEllipsis,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(4,2,4,2),FontWeight=size>=16?FontWeights.SemiBold:FontWeights.Normal});}
 public static Border Btn(Panel p,string title,Action act,double w=double.NaN,bool selected=false,string icon=null,string hint=null,double h=31){
 var b=p.Put(new Border{CornerRadius=new(12),Margin=M(3),Width=w,Height=h,Padding=new Thickness(6,0,6,0),Background=selected?Brushes.White:icon==null?Ink(tile):Brushes.Transparent,Cursor=Cursors.Hand,ToolTip=hint??title,Child=new TextBlock{Text=icon??title,FontFamily=new("Segoe UI, Arial, DejaVu Sans"),Foreground=selected?Brushes.Black:Brushes.White,FontSize=icon==null?12:16,TextTrimming=TextTrimming.CharacterEllipsis,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}});
 if(icon!=null)b.Child=Symbols.Draw(icon,selected?Brushes.Black:Brushes.White);
 b.MouseEnter+=(_,_)=>b.Opacity=.72;b.MouseLeave+=(_,_)=>b.Opacity=1;
 b.MouseLeftButtonUp+=(_,e)=>{e.Handled=true;act();};return b;}
 public static Slider Slide(Panel p,double w,double value,Action<double> change){
 var s=p.Put(new Slider{Width=w,Minimum=0,Maximum=100,Value=Clamp(value,0,100),VerticalAlignment=VerticalAlignment.Center,IsMoveToPointEnabled=true,Margin=M(5)});
 s.ValueChanged+=(_,e)=>change(e.NewValue);return s;}
 public static BitmapImage Bitmap(byte[] bytes){using var stream=new MemoryStream(bytes);var b=new BitmapImage();b.BeginInit();b.CacheOption=BitmapCacheOption.OnLoad;b.StreamSource=stream;b.EndInit();b.Freeze();return b;}
 public static string Clock(TimeSpan t)=>t.TotalHours>=1?t.ToString(@"h\:mm\:ss"):t.ToString(@"mm\:ss");
 public static TextBox Input(Panel p,string value="",int width=240)=>p.Put(new TextBox{Text=value,Width=width,FontSize=14,Padding=M(5),Margin=M(4),VerticalContentAlignment=VerticalAlignment.Center,Foreground=Brushes.White,Background=Ink(tile),BorderThickness=M(0),CaretBrush=Brushes.White});
}
class Options {
 public bool Archive{get;set;}public string LyricsFolder{get;set;}="";
 public int Mode{get;set;} public int Theme{get;set;} public double Scale{get;set;}=1;public int Radius{get;set;}=44;
 public int Delay{get;set;}=150;public bool Dock{get;set;} public bool History{get;set;}
 public List<Reminder> Alerts{get;set;}=new();public List<string> Tasks{get;set;}=new();
 public List<string> Apps{get;set;}=new(); public string Zone{get;set;}="UTC";
 public string City{get;set;}="";public string HideApps{get;set;}="";
 public int Game{get;set;}=1;public string Hotkeys{get;set;}="MCN123456";
 public string Chat{get;set;}="";public string Exports{get;set;}="";
 public int[] Widgets{get;set;}=new[]{0,1,2,3};
}
