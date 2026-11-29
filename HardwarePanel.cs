using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace Pulse {
 public sealed class HardwarePanel : Window {
  Process host; bool stopped,driverInstalled,administrator; string access=""; readonly StackPanel rows=new StackPanel(); readonly TextBlock status=new TextBlock();
  readonly StackPanel otherRows=new StackPanel();
  readonly Expander extras=new Expander();
  readonly Button restart=new Button();
  readonly Stopwatch sinceFrame=Stopwatch.StartNew();readonly DispatcherTimer guard=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
  static Brush Color(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
  static TextBlock Text(string tr,int size,string color){return new TextBlock{Text=L.T(tr),FontSize=size,Foreground=Color(color),TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,10)};}
  public HardwarePanel(Window owner) {
   if(owner.IsLoaded)Owner=owner;Title=L.T("Donanım tüketimi");Width=330;SizeToContent=SizeToContent.Height;MaxHeight=Math.Max(200,SystemParameters.WorkArea.Height-40);ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;WindowStyle=WindowStyle.ToolWindow;Background=Color("#111B18");Foreground=Color("#EFF4F2");FontFamily=new FontFamily("Segoe UI");Icon=owner.Icon;
   var body=new StackPanel{Margin=new Thickness(20)};
   WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;
   var header=new DockPanel();var close=new Button{Content="×",Background=Brushes.Transparent,Foreground=Color("#B8F4CC"),BorderThickness=new Thickness(0),FontSize=19,Width=28,VerticalAlignment=VerticalAlignment.Top};DockPanel.SetDock(close,Dock.Right);close.Click+=(s,e)=>Close();header.Children.Add(close);header.Children.Add(Text("Donanım tüketimi",20,"#EFF4F2"));body.Children.Add(header);
   body.Children.Add(Text("Yalnızca bu pencere açıkken",11,"#879B93"));body.Children.Add(rows);
   extras.Header=L.T("Diğer bileşenler · RAM, depolama, ekran");
   extras.Content=otherRows;
   extras.Foreground=Color("#9EBAA9");
   extras.FontSize=11;
   extras.Margin=new Thickness(0,4,0,12);
   extras.Visibility=Visibility.Collapsed;
   body.Children.Add(extras);
   status.Text=L.T("Sensörler okunuyor…");status.Foreground=Color("#B8F4CC");status.TextWrapping=TextWrapping.Wrap;status.Margin=new Thickness(0,5,0,12);body.Children.Add(status);
   restart.Content=L.T("Yönetici olarak yeniden aç");
   restart.Padding=new Thickness(8);
   restart.Margin=new Thickness(0,0,0,12);
   restart.HorizontalAlignment=HorizontalAlignment.Left;
   restart.Background=Color("#22392C");
   restart.Foreground=Color("#B8F4CC");
   restart.BorderThickness=new Thickness(0);
   restart.Visibility=Visibility.Collapsed;
   restart.Click+=(s,e)=>RestartAsAdministrator();
   body.Children.Add(restart);
   body.Children.Add(Text("Watt değerleri pil tahmininden ayrı gösterilir.",11,"#879B93"));
   var details=new StackPanel{Margin=new Thickness(0,10,0,0)};
   details.Children.Add(Text("Ölçüm, uyuyan ekran kartını uyandırıp tüketimi artırabilir. İşin bitince bu pencereyi kapatabilirsin.",11,"#879B93"));
   details.Children.Add(Text("Veri yoksa donanım desteklemiyor olabilir. Bazı sensörler için Pulse’u yönetici olarak açmak ve PawnIO sürücüsü gerekir.",11,"#879B93"));
   var help=new Button{Content=L.T("Sensör desteği hakkında"),Padding=new Thickness(8),Margin=new Thickness(0,2,0,0),Background=Color("#22392C"),Foreground=Color("#B8F4CC"),BorderThickness=new Thickness(0)};
   help.Click+=(s,e)=>{try{Process.Start(new ProcessStartInfo("https://github.com/LibreHardwareMonitor/LibreHardwareMonitor#administration-rights"){UseShellExecute=true});}catch{}};details.Children.Add(help);body.Children.Add(new Expander{Header=L.T("Ölçüm hakkında"),Content=details,Foreground=Color("#9EBAA9"),FontSize=11});
   Content=new Border{Background=Color("#111B18"),BorderBrush=Color("#31433A"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(18),Child=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
   Loaded+=(s,e)=>{
    owner.LocationChanged+=FollowOwner;
    owner.SizeChanged+=FollowOwner;
    SizeChanged+=FollowOwner;
    FollowOwner(this,EventArgs.Empty);
    Start();
   };
   Closed+=(s,e)=>{
    owner.LocationChanged-=FollowOwner;
    owner.SizeChanged-=FollowOwner;
    SizeChanged-=FollowOwner;
    Stop();
   };
   guard.Tick+=(s,e)=>{if(sinceFrame.Elapsed.TotalSeconds>35){Stop();ShowRows(null);status.Text=L.T("Sensör yanıt vermedi. Kapatıp yeniden deneyebilirsin.");}};
  }
  void FollowOwner(object sender,EventArgs e){
   if(Owner==null||!Owner.IsVisible)return;
   var screen=System.Windows.Forms.Screen.FromHandle(new WindowInteropHelper(Owner).Handle).WorkingArea;
   var start=Owner.PointFromScreen(new Point(screen.Left,screen.Top));
   var end=Owner.PointFromScreen(new Point(screen.Right,screen.Bottom));
   var area=new Rect(new Point(Owner.Left+start.X,Owner.Top+start.Y),new Point(Owner.Left+end.X,Owner.Top+end.Y));
   MaxHeight=Math.Max(1,area.Height-16);
   var widget=new Rect(Owner.Left,Owner.Top,Owner.ActualWidth,Owner.ActualHeight);
   var position=DockPosition(widget,new Size(ActualWidth,Math.Min(ActualHeight,MaxHeight)),area);
   Left=position.X;
   Top=position.Y;
  }
  static Point DockPosition(Rect widget,Size panel,Rect area){
   const double gap=8;
   double leftRoom=widget.Left-area.Left-gap;
   double rightRoom=area.Right-widget.Right-gap;
   bool right=leftRoom<panel.Width&&(rightRoom>=panel.Width||rightRoom>leftRoom);
   double x=right?widget.Right+gap:widget.Left-panel.Width-gap;
   return new Point(Math.Max(area.Left,Math.Min(x,area.Right-panel.Width)),
                    Math.Max(area.Top,Math.Min(widget.Top,area.Bottom-panel.Height)));
  }
  void RestartAsAdministrator(){
   if(!driverInstalled||administrator)return;
   try{
    string language=L.Turkish?"tr":"en";
    var info=new ProcessStartInfo(typeof(HardwarePanel).Assembly.Location,"--reopen-hardware --lang="+language){UseShellExecute=true,Verb="runas"};
    using(var process=Process.Start(info)){
     if(process==null)throw new InvalidOperationException();
    }
   }catch(Win32Exception error){
    if(error.NativeErrorCode!=1223)ShowRestartError();
    return;
   }catch(InvalidOperationException){ShowRestartError();return;}
   Owner.Close();
  }
  void ShowRestartError(){
   MessageBox.Show(this,L.T("Pulse yönetici olarak açılamadı."),"Pulse",MessageBoxButton.OK,MessageBoxImage.Warning);
  }
  void Start(){
   try{
    var path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"sensors","Pulse.Sensors.exe");
    var info=new ProcessStartInfo(path,Process.GetCurrentProcess().Id.ToString()){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardInput=true,WorkingDirectory=Path.GetDirectoryName(path)};
    info.EnvironmentVariables[HardwareProtocol.MetricsEnvironmentVariable]="1";
    host=new Process{StartInfo=info};
    host.Start();guard.Start();Read(host);
   }catch{Stop();ShowRows(null);status.Text=L.T("Sensör başlatılamadı. sensors klasörünü kontrol et.");}
  }
  async void Read(Process process){
   try{
    var frame=new List<HardwareRow>();
    while(!stopped){
     var line=await process.StandardOutput.ReadLineAsync();if(stopped)return;if(line==null)throw new IOException();
     if(line.StartsWith("INFO\t")){var info=line.Split('\t');if(info.Length!=3)throw new IOException();driverInstalled=info[1]=="1";administrator=info[2]=="1";access=L.T(administrator?"Yönetici yetkisi etkin":"Standart kullanıcı yetkisi")+" · "+L.T(driverInstalled?"PawnIO kurulu":"PawnIO bulunamadı");continue;}
     if(line=="END"){ShowRows(frame);frame.Clear();sinceFrame.Restart();status.Text=L.T("Canlı · son okuma ")+DateTime.Now.ToString("HH:mm:ss",L.Culture)+"\n"+access;}
     else {if(frame.Count>=64)throw new IOException();frame.Add(HardwareProtocol.Parse(line));}
    }
   }catch{if(!stopped){Stop();ShowRows(null);status.Text=L.T("Sensör verisi alınamadı. Kapatıp yeniden deneyebilirsin.");}}
  }
  void ShowRows(List<HardwareRow> values){
   var primary=new List<HardwareRow>();
   var secondary=new List<HardwareRow>();
   if(values!=null)foreach(var row in values)(row.Kind=="CPU"||row.Kind=="GPU"?primary:secondary).Add(row);
   if(!primary.Exists(r=>r.Kind=="CPU"))primary.Add(new HardwareRow{Kind="CPU",Name="CPU",Sensor=""});
   if(!primary.Exists(r=>r.Kind=="GPU"))primary.Add(new HardwareRow{Kind="GPU",Name="GPU",Sensor=""});
   string missingSensor=values==null?"":"Ölçüm desteklenmiyor";
   if(!secondary.Exists(r=>r.Kind=="RAM"))secondary.Add(new HardwareRow{Kind="RAM",Name="RAM",Sensor=missingSensor});
   if(!secondary.Exists(r=>r.Kind=="SSD"))secondary.Add(new HardwareRow{Kind="SSD",Name=L.T("Depolama"),Sensor=missingSensor});
   if(!secondary.Exists(r=>r.Kind=="DISPLAY"))secondary.Add(new HardwareRow{Kind="DISPLAY",Name="Ekran",Sensor=missingSensor});
   UpdateCards(rows,primary,false);
   UpdateCards(otherRows,secondary,true);
   extras.Visibility=Visibility.Visible;
   restart.Visibility=driverInstalled&&!administrator&&values!=null&&
    values.Any(row=>(row.Kind=="CPU"||row.Kind=="GPU")&&row.Watts<0)?Visibility.Visible:Visibility.Collapsed;
  }
  static void UpdateCards(StackPanel group,List<HardwareRow> values,bool secondary){
   while(group.Children.Count>values.Count)group.Children.RemoveAt(group.Children.Count-1);
   while(group.Children.Count<values.Count)group.Children.Add(new PowerCard(secondary));
   for(int i=0;i<values.Count;i++)((PowerCard)group.Children[i]).Update(values[i],secondary);
  }
  sealed class PowerCard : Border {
   readonly TextBlock title=Text("",11,"#9EBAA9");
   readonly TextBlock value=Text("",26,"#EFF4F2");
   readonly TextBlock detail=Text("",10,"#879B93");
   public PowerCard(bool secondary){
    var card=new StackPanel{Margin=new Thickness(secondary?10:12)};
    if(secondary){
     title.Margin=new Thickness(0,0,0,4);
     value.Margin=new Thickness(0,0,0,3);
     detail.Margin=new Thickness(0);
    }
    card.Children.Add(title);
    card.Children.Add(value);
    card.Children.Add(detail);
    Child=card;
    Background=Color("#192720");
    CornerRadius=new CornerRadius(12);
    Margin=new Thickness(0,0,0,8);
   }
   public void Update(HardwareRow row,bool secondary){
    string category=row.Kind=="SSD"?L.T("Depolama"):row.Kind=="DISPLAY"?L.T("Ekran"):row.Kind;
    string name=row.Kind=="DISPLAY"?L.T(row.Name):row.Name;
    title.Text=category==name?name:category+" · "+name;
    bool unsupported=row.Sensor=="Ölçüm desteklenmiyor";
    if(row.Watts>=0){
     value.Text=row.Watts.ToString("0.0",L.Culture)+" W";
     string sensor=row.Sensor??"";
     if(sensor=="GPU Core")sensor="GPU çekirdeği · kısmi ölçüm";
     if(row.Kind=="CPU"&&(sensor=="CPU Package"||sensor=="Package"))sensor="İşlemci paketi";
     detail.Text=L.T(sensor);
    }else if(row.Metric!=HardwareMetric.None){
     value.Text=row.Metric==HardwareMetric.Temperature?row.MetricValue.ToString("0",L.Culture)+" °C":L.Percent(row.MetricValue);
     detail.Text=L.T(MetricLabel(row.Metric))+" · "+L.T("Watt verisi yok");
    }else{
     value.Text=L.T(unsupported?"Ölçüm desteklenmiyor":"Veri yok");
     detail.Text=unsupported?"":L.T(row.Sensor??"");
    }
    value.FontSize=secondary?(row.Watts>=0||row.Metric!=HardwareMetric.None?18:13):26;
    detail.Visibility=detail.Text.Length==0?Visibility.Collapsed:Visibility.Visible;
    value.ToolTip=detail.Visibility==Visibility.Visible?detail.Text:null;
   }
   static string MetricLabel(HardwareMetric metric){
    switch(metric){
     case HardwareMetric.GpuCoreLoad:return "GPU çekirdek kullanımı";
     case HardwareMetric.Gpu3DLoad:return "GPU 3B kullanımı";
     case HardwareMetric.MemoryLoad:return "Bellek kullanımı";
     case HardwareMetric.Temperature:return "Sıcaklık";
     case HardwareMetric.DriveUsage:return "Dolu alan";
     case HardwareMetric.DisplayBrightness:return "Parlaklık";
     default:return "";
    }
   }
  }
  void Stop(){stopped=true;guard.Stop();var child=host;host=null;if(child!=null)Task.Run(()=>{try{child.StandardInput.WriteLine("STOP");if(!child.WaitForExit(500))child.Kill();}catch{try{if(!child.HasExited)child.Kill();}catch{}}finally{child.Dispose();}});}
  public static int Preview(){
   var panel=new HardwarePanel(new Window());panel.extras.IsExpanded=true;
   panel.ShowRows(new List<HardwareRow>{
    new HardwareRow{Kind="CPU",Name="Example CPU",Sensor="CPU Package",Watts=8.4},
    new HardwareRow{Kind="GPU",Name="Example GPU",Metric=HardwareMetric.GpuCoreLoad,MetricValue=12},
    new HardwareRow{Kind="RAM",Name="RAM",Metric=HardwareMetric.MemoryLoad,MetricValue=58},
    new HardwareRow{Kind="SSD",Name="Example SSD",Metric=HardwareMetric.Temperature,MetricValue=42},
    new HardwareRow{Kind="DISPLAY",Name="Ekran",Metric=HardwareMetric.DisplayBrightness,MetricValue=55}
   });panel.status.Text=L.T("ÖRNEK VERİ");
   var visual=(FrameworkElement)panel.Content;panel.Content=null;System.Windows.Documents.TextElement.SetFontFamily(visual,panel.FontFamily);visual.Measure(new Size(330,1000));double h=visual.DesiredSize.Height;visual.Arrange(new Rect(0,0,330,h));visual.UpdateLayout();
   var canvas=new DrawingVisual();using(var draw=canvas.RenderOpen()){draw.DrawRectangle(Color("#111B18"),null,new Rect(0,0,330,h));draw.DrawRectangle(new VisualBrush(visual),null,new Rect(0,0,330,h));}
   var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap(660,(int)Math.Ceiling(h*2),192,192,PixelFormats.Pbgra32);bmp.Render(canvas);var enc=new System.Windows.Media.Imaging.PngBitmapEncoder();enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));using(var file=File.Create(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,L.Turkish?"hardware-tr.png":"hardware-en.png")))enc.Save(file);return 0;
  }
 }
}
