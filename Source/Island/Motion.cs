using System.Windows.Media.Animation;
using System.Windows.Shapes;
partial class Island{
 bool expanded,closing;
 int previousTab=-1;
 static bool Motion=>SystemParameters.ClientAreaAnimation&&!testing;
 static DoubleAnimation Ease(double from,double to,int ms)=>new(from,to,TimeSpan.FromMilliseconds(ms)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut},FillBehavior=FillBehavior.Stop};
 void Render(){
 if(closing&&!open&&notice==""&&due==null)return;
 if(closing){closing=false;shell.RenderTransform=Transform.Identity;}
 shell.RenderTransformOrigin=new Point(.5,0);
 if(expanded&&!open&&Motion&&notice==""&&due==null){
 closing=true;var transform=new ScaleTransform();shell.RenderTransform=transform;
 var y=Ease(1,.18,195);y.Completed+=(_,_)=>{if(!closing||open)return;closing=false;expanded=false;shell.RenderTransform=Transform.Identity;BuildCard();};
 transform.BeginAnimation(ScaleTransform.ScaleXProperty,Ease(1,.41,195));
 transform.BeginAnimation(ScaleTransform.ScaleYProperty,y);return;}
 bool opening=!expanded&&open;
 bool changed=open&&previousTab!=tab;
 expanded=open;previousTab=tab;BuildCard();
 if(!Motion)return;
 if(opening){
 var tr=new ScaleTransform();shell.RenderTransform=tr;
 tr.BeginAnimation(ScaleTransform.ScaleXProperty,Ease(.41,1,285));
 tr.BeginAnimation(ScaleTransform.ScaleYProperty,Ease(.18,1,305));
 root.BeginAnimation(OpacityProperty,Ease(.25,1,265));}
 else if(changed&&root.Children.Count>1){
 var body=root.Children[root.Children.Count-1];
 var slide=new TranslateTransform();body.RenderTransform=slide;slide.BeginAnimation(TranslateTransform.YProperty,Ease(7,0,170));body.BeginAnimation(OpacityProperty,Ease(.3,1,170));}
 }
 Border Art(double size){
 var art=new Border{Width=size,Height=size,CornerRadius=new(size*.18),Opacity=playing?1:.62,VerticalAlignment=VerticalAlignment.Center};
 if(cover!=null)art.Background=new ImageBrush(cover){Stretch=Stretch.UniformToFill};
 else {art.Background=new LinearGradientBrush(Ink("#FE719F").Color,Ink("#5418A1").Color,80);
 var g=new Grid();art.Child=g;
 g.Put(new Ellipse{Fill=new LinearGradientBrush(Colors.LightPink,Colors.Gold,90),Width=size*.51,Height=size*.51});
 for(int i=0;i<4;i++)g.Put(new Rectangle{Height=size*.032,Fill=Ink("#9C337A"),Width=size*.53,Margin=new Thickness(0,size*(.1+i*.12),0,0)});
 }
 return art;}
 void Compact(Panel line){
 var grid=line.Put(new Grid{Width=194});var art=grid.Put(Art(25));art.HorizontalAlignment=HorizontalAlignment.Left;
 var bars=grid.Put(new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center});
 int i=0;foreach(double h in new[]{8,14,19,11,17,13,7}){
 var bar=bars.Put(new Border{CornerRadius=new(2),Background=Ink(pink),Width=2.5,Height=playing?h:4,Margin=new Thickness(1,0,1,0),RenderTransformOrigin=new Point(.5,.5)});
 if(playing&&Motion){var s=new ScaleTransform();bar.RenderTransform=s;s.BeginAnimation(ScaleTransform.ScaleYProperty,new DoubleAnimation(.3,1,TimeSpan.FromMilliseconds(140+(i++*73)%170)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever});}}
 }
 void Player(Panel p){
 var a=Row(p);var hero=a.Put(new Grid{Width=116,Height=101,Cursor=Cursors.Hand,ToolTip="Open timed lyrics (.lrc)"});
 hero.Put(Art(94));hero.MouseLeftButtonUp+=(_,_)=>Lyrics();
 var badge=hero.Put(new Border{Background=Ink(pink),CornerRadius=new(12),Width=36,Height=36,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Bottom,BorderBrush=Ink("#1A0F18"),BorderThickness=M(3)});
 badge.Child=new TextBlock{Text="♫",Foreground=Brushes.Black,FontSize=20,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
 var info=a.Put(new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(10,0,0,0)});Txt(info,title,21,"White",163);Txt(info,artist,16,pink,163).FontWeight=FontWeights.Normal;
 void Transport(string name,byte key,string icon,bool primary){
 var button=Btn(a,name,()=>Keys(key),primary?62:48,false,icon,null,62);button.Child=Symbols.Draw(icon,primary?Brushes.White:Ink("#77777A"),primary?27:21);}
 Transport("Previous",177,"\uE892",false);Transport("Play / pause",179,playing?"\uE769":"\uE768",true);Transport("Next",176,"\uE893",false);
 var wave=p.Put(new Canvas{Width=460,Height=20,Background=Brushes.Transparent,Cursor=Cursors.Hand});
 wave.Put(new Line{X1=0,X2=460,Y1=10,Y2=10,Stroke=Ink("#35353A"),StrokeThickness=3});
 var path=wave.Put(new Polyline{Stroke=Ink(pink),StrokeThickness=3.5,StrokeLineJoin=PenLineJoin.Round});
 var knob=wave.Put(new Border{Background=Brushes.White,Width=4,Height=18,CornerRadius=new(2)});Canvas.SetTop(knob,1);
 var preview=wave.Put(new Border{Background=Brushes.White,CornerRadius=new(9),Padding=new Thickness(8,2,8,2),Visibility=Visibility.Hidden,IsHitTestVisible=false});
 var time=new TextBlock{FontSize=12,Foreground=Brushes.Black};preview.Child=time;Canvas.SetTop(preview,-27);
 var b=Row(p);b.Height=27;var start=Txt(b,"0:00",14,"White",125);
 Btn(b,"Mute speakers",()=>Keys(173),32,false,"\uE767",null,24);
 var vol=b.Put(new Grid{Width=150,Height=24,Background=Brushes.Transparent,Cursor=Cursors.Hand});
 vol.Put(new Border{Height=5,CornerRadius=new(3),Background=Ink("#363638")});
 var filled=vol.Put(new Border{Height=5,CornerRadius=new(3),Background=Brushes.White,HorizontalAlignment=HorizontalAlignment.Left,Width=0});
 void Adjust(MouseEventArgs e){if(speaker==null)return;var x=Clamp(e.GetPosition(vol).X,0,150);speaker.AudioEndpointVolume.MasterVolumeLevelScalar=(float)x/150;filled.Width=x;}
 vol.MouseLeftButtonDown+=(_,e)=>{vol.CaptureMouse();Adjust(e);};vol.MouseMove+=(_,e)=>{if(vol.IsMouseCaptured)Adjust(e);};vol.MouseLeftButtonUp+=(_,_)=>vol.ReleaseMouseCapture();
 var end=Txt(b,"–:––",14,"White",125);end.TextAlignment=TextAlignment.Right;
 double duration=0;
 string Label(double seconds)=>TimeSpan.FromSeconds(seconds).ToString(seconds>=3600?@"h\:mm\:ss":@"m\:ss");
 void Progress(double x){
 Canvas.SetLeft(knob,x-2);path.Points=new PointCollection(Enumerable.Range(0,1+(int)x).Select(i=>new Point(i,10+4*Sin(i*.25))));
 start.Text=Label(duration*x/460);end.Text="−"+Label(duration*(1-x/460));}
 tick=()=>{try{if(speaker!=null&&!vol.IsMouseCaptured)filled.Width=150*speaker.AudioEndpointVolume.MasterVolumeLevelScalar;
 if(wave.IsMouseCaptured)return;var t=session?.GetTimelineProperties();if(t==null)return;
 duration=t.EndTime.TotalSeconds;if(duration<=0)return;
 var pos=Clamp(t.Position.TotalSeconds+(playing?(DateTimeOffset.Now-t.LastUpdatedTime).TotalSeconds:0),0,duration);
 Progress(460*pos/duration);}catch{}};tick();
 if(testing){duration=118;Progress(96);filled.Width=95;}
 void Hover(MouseEventArgs e){if(duration<=0)return;var x=Clamp(e.GetPosition(wave).X,0,460);time.Text=Label(duration*x/460);preview.Visibility=Visibility.Visible;Canvas.SetLeft(preview,Clamp(x-22,0,403));if(wave.IsMouseCaptured)Progress(x);}
 wave.MouseMove+=(_,e)=>Hover(e);wave.MouseLeave+=(_,_)=>preview.Visibility=Visibility.Hidden;
 wave.MouseLeftButtonDown+=(_,e)=>{wave.CaptureMouse();Hover(e);};
 wave.MouseLeftButtonUp+=async(_,e)=>{wave.ReleaseMouseCapture();preview.Visibility=Visibility.Hidden;if(session!=null&&duration>0)await session.TryChangePlaybackPositionAsync(TimeSpan.FromSeconds(duration*Clamp(e.GetPosition(wave).X/460,0,1)).Ticks);};
 }
}
