static class Symbols{
 static Dictionary<string,string> paths=new(){
 ["\uE8D6"]="M6 18V5L20 2V16 M6 18A3 2.6 0 1 1 5.99 17.95 M20 16A3 2.6 0 1 1 19.99 15.95",
 ["\uE774"]="M22 12A10 10 0 1 1 21.99 11.95 M2 12H22 M12 2C5 5 5 19 12 22C19 19 19 5 12 2",
 ["\uEA8F"]="M3 18H21L19 15V10C19 0 5 0 5 10V15Z M10 21Q12 24 14 21",
 ["\uE8BD"]="M4 16C-2 6 10 -2 19 5C26 14 17 22 9 20L3 22Z",
 ["\uE756"]="M4 4L12 12L4 20 M13 20H22",
 ["\uE8B7"]="M2 5Q2 3 4 3H10L13 6H21Q22 6 22 8V19Q22 21 20 21H4Q2 21 2 19Z",
 ["\uE77F"]="M8 4H5V22H19V4H16 M8 2H16V6H8Z",
 ["\uECA5"]="M2 2H10V10H2Z M14 2H22V10H14Z M2 14H10V22H2Z M14 14H22V22H14Z",
 ["\uE9E9"]="M2 5H7M11 5H22M2 12H14M18 12H22M2 19H5M9 19H22 M11 5A2 2 0 1 1 10.99 4.95M18 12A2 2 0 1 1 17.99 11.95M9 19A2 2 0 1 1 8.99 18.95",
 ["\uE720"]="M2 16V12C2 -1 22 -1 22 12V16 M2 13H6V20H2Z M18 13H22V20H18Z M18 20L15 22H12",
 ["\uE713"]="M9 4L10 2H14L15 4L18 5L20 5L22 9L20 11V13L22 15L20 19L18 19L15 20L14 22H10L9 20L6 19L4 19L2 15L4 13V11L2 9L4 5L6 5Z M16 12A4 4 0 1 1 15.99 11.95",
 ["\uE718"]="M15 2L22 9L19 9L14 15L13 20L4 11L9 10L15 5Z M9 15L2 22",
 ["\uE767"]="M2 9H6L12 4V20L6 15H2Z M16 8Q19 12 16 16 M19 5Q24 12 19 19",
 ["\uE769"]="M5 3H10V21H5Z M14 3H19V21H14Z",
 ["\uE768"]="M5 2L21 12L5 22Z",
 ["\uE892"]="M2 12L12 4V20Z M12 12L22 4V20Z",
 ["\uE893"]="M22 12L12 4V20Z M12 12L2 4V20Z",
 ["\uE80F"]="M2 2H10V10H2Z M14 2H22V10H14Z M2 14H10V22H2Z M14 14H22V22H14Z"};
 public static FrameworkElement Draw(string code,Brush color,double size=17){
 if(code=="\uE80A"){var dots=new UniformGrid{Rows=3,Columns=3,Height=size,Width=size};for(int i=0;i<9;i++)dots.Put(new Border{Margin=M(1.6),Background=color,CornerRadius=new(2)});return dots;}
 var solid=code is "\uE769" or "\uE768" or "\uE892" or "\uE893" or "\uE80F";
 return new System.Windows.Shapes.Path{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Width=size,Height=size,Data=Geometry.Parse(paths[code]),Stretch=Stretch.Uniform,Stroke=color,Fill=solid?color:null,StrokeThickness=solid?.5:1.3,StrokeLineJoin=PenLineJoin.Round,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round};}
}
