using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
namespace Pulse {
 public static class HardwareTests {
  static int checks;
  static void Check(bool result,string label){if(!result)throw new Exception(label);checks++;}
  [STAThread] public static int Main(){
   try {
    Check(HardwareProtocol.Rank("CPU","CPU Package")>=0,"Intel package");
    Check(HardwareProtocol.Rank("CPU","Package")>=0,"AMD package");
    Check(HardwareProtocol.Rank("CPU","CPU Cores")<0,"exclude CPU subdomain");
    Check(HardwareProtocol.Rank("GPU","GPU Package")>=0,"GPU package");
    Check(HardwareProtocol.Rank("GPU","GPU Power")>=0,"Intel GPU power");
    Check(HardwareProtocol.Rank("GPU","GPU Core")>HardwareProtocol.Rank("GPU","GPU Package"),"core fallback ranks below package");
    Check(HardwareProtocol.Rank("GPU","12VHPWR Connector")<0,"exclude connector-only");
    Check(!HardwareProtocol.Usable("CPU",0),"zero CPU unavailable");
    Check(HardwareProtocol.Usable("GPU",0),"zero GPU may be idle");
    foreach(double invalid in new[]{-1,double.NaN,double.PositiveInfinity,double.NegativeInfinity})Check(!HardwareProtocol.Usable("GPU",invalid),"invalid power");
    var original=new HardwareRow{Kind="CPU",Name="İşlemci\t\nname",Sensor="Package",Watts=12.345};var copy=HardwareProtocol.Parse(HardwareProtocol.Pack(original));
    Check(copy.Name==original.Name&&copy.Watts==original.Watts,"culture independent round trip");
    Check(HardwareProtocol.Parse(HardwareProtocol.Pack(new HardwareRow{Kind="GPU",Name="missing",Sensor=""})).Watts==-1,"missing stays missing");
    foreach(string invalid in new[]{"GPU\tx\ty\tNaN","CPU\t\t\tInfinity","UNKNOWN\t\t\t1","CPU\t\t\t-2"}){bool rejected=false;try{HardwareProtocol.Parse(invalid);}catch{rejected=true;}Check(rejected,"bad protocol rejected");}
    foreach(string kind in new[]{"RAM","SSD"})Check(HardwareProtocol.Parse(HardwareProtocol.Pack(new HardwareRow{Kind=kind,Name="test",Sensor="Power",Watts=2})).Watts==2,"extra power round trip");
    var utilization=HardwareProtocol.Parse(HardwareProtocol.Pack(new HardwareRow{Kind="GPU",Metric=HardwareMetric.GpuCoreLoad,MetricValue=12.5}));
    Check(utilization.Watts==-1&&utilization.Metric==HardwareMetric.GpuCoreLoad&&utilization.MetricValue==12.5,"GPU utilization stays separate from watts");
    Check(HardwareProtocol.ValidMetric("DISPLAY",HardwareMetric.DisplayBrightness,100)&&!HardwareProtocol.ValidMetric("GPU",HardwareMetric.DisplayBrightness,100),"brightness belongs to display rows");
    Check(!HardwareProtocol.ValidMetric("RAM",HardwareMetric.MemoryLoad,101)&&!HardwareProtocol.ValidMetric("SSD",HardwareMetric.Temperature,double.NaN),"invalid supplemental readings are rejected");
    var app=new Application();
    var workArea=SystemParameters.WorkArea;
    var owner=new Window{Left=workArea.Right-160,Top=workArea.Top+30,Width=100,Height=100,ShowInTaskbar=false,Opacity=0};
    owner.Show();System.Threading.SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());var panel=new HardwarePanel(owner){Opacity=0};
    var field=typeof(HardwarePanel).GetField("host",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
    Check(field.GetValue(panel)==null,"construct closed panel starts no helper");
    var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
    var render=typeof(HardwarePanel).GetMethod("ShowRows",flags);
    var rows=(StackPanel)typeof(HardwarePanel).GetField("rows",flags).GetValue(panel);
    var extras=(Expander)typeof(HardwarePanel).GetField("extras",flags).GetValue(panel);
    var reading=new HardwareRow{Kind="CPU",Name="Test CPU",Sensor="CPU Package",Watts=8};
    var frameRows=new List<HardwareRow>{reading};
    render.Invoke(panel,new object[]{frameRows});
    extras.IsExpanded=true;
    var firstCard=(Border)rows.Children[0];
    var firstValue=(TextBlock)((StackPanel)firstCard.Child).Children[1];
    reading.Watts=12;
    render.Invoke(panel,new object[]{frameRows});
    Check(ReferenceEquals(firstCard,rows.Children[0])&&firstValue.Text==12d.ToString("0.0",L.Culture)+" W","live reading updates the existing card");
    Check(extras.IsExpanded&&extras.Parent!=null,"other components stay attached and expanded");
    reading.Watts=-1;
    var driver=typeof(HardwarePanel).GetField("driverInstalled",flags);
    var admin=typeof(HardwarePanel).GetField("administrator",flags);
    var restart=(Button)typeof(HardwarePanel).GetField("restart",flags).GetValue(panel);
    driver.SetValue(panel,true);
    render.Invoke(panel,new object[]{frameRows});
    Check(firstValue.Text==L.T("Veri yok"),"missing reading clears the previous wattage");
    Check(restart.Visibility==Visibility.Visible,"standard access with PawnIO offers restart for missing power");
    admin.SetValue(panel,true);
    render.Invoke(panel,new object[]{frameRows});
    Check(restart.Visibility==Visibility.Collapsed,"administrator does not get a repeated elevation action");
    driver.SetValue(panel,false);
    admin.SetValue(panel,false);
    extras.IsExpanded=false;
    rows.Children.Clear();
    var dock=typeof(HardwarePanel).GetMethod("DockPosition",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
    var monitor=new Rect(-1200,0,1200,800);
    var size=new Size(330,300);
    var onLeft=(Point)dock.Invoke(null,new object[]{new Rect(-410,55,372,400),size,monitor});
    var onRight=(Point)dock.Invoke(null,new object[]{new Rect(-1180,600,372,400),size,monitor});
    Check(onLeft==new Point(-748,55),"dock to the left on a secondary monitor");
    Check(onRight==new Point(-800,500),"dock to the right and keep the panel above the bottom edge");
    panel.Show();
    var child=(Process)field.GetValue(panel);Check(child!=null,"opening starts helper");int pid=child.Id;
    double x=panel.Left,y=panel.Top;
    owner.Left-=20;
    owner.Top+=15;
    Dispatcher.CurrentDispatcher.Invoke(new Action(()=>{}),DispatcherPriority.ApplicationIdle);
    Check(Math.Abs(panel.Left-x+20)<2&&Math.Abs(panel.Top-y-15)<2,"open hardware panel follows the moving widget");
    var watch=Stopwatch.StartNew();var frame=new DispatcherFrame();var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};
    timer.Tick+=(s,e)=>{if(watch.Elapsed.TotalSeconds>=8){timer.Stop();frame.Continue=false;}};timer.Start();Dispatcher.PushFrame(frame);
    Check(rows.Children.Count>=2,"real frame or explicit missing rows rendered");
    panel.Close();owner.Close();System.Threading.Thread.Sleep(1200);
    bool gone;try{using(var p=Process.GetProcessById(pid))gone=p.HasExited;}catch(ArgumentException){gone=true;}Check(gone,"closing stops helper");
    Check(!AppDomain.CurrentDomain.GetAssemblies().Any(a=>a.GetName().Name=="LibreHardwareMonitorLib"),"main process does not load sensor library");
    File.WriteAllText("hardware-test-result.txt",checks+" checks passed");return 0;
   }catch(Exception e){File.WriteAllText("hardware-test-result.txt",e.ToString());return 1;}
  }
 }
}
