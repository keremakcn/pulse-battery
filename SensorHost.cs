using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Threading;
using System.Threading.Tasks;
using LibreHardwareMonitor.Hardware;

namespace Pulse {
 public static class SensorHost {
  static bool TryUpdate(IHardware hardware){
   try{hardware.Update();return true;}
   catch{return false;}
  }
  static double ReadPower(ISensor sensor,bool updated){
   if(!updated)return -1;
   var value=sensor.Value;
   return value.HasValue&&HardwareProtocol.Valid(value.Value)?value.Value:-1;
  }
  static bool SetMetric(HardwareRow row,HardwareMetric metric,double? value){
   if(!value.HasValue||!HardwareProtocol.ValidMetric(row.Kind,metric,value.Value))return false;
   row.Metric=metric;
   row.MetricValue=value.Value;
   return true;
  }
  static double? ReadSensor(IHardware hardware,SensorType type,string name){
   var sensor=hardware.Sensors.FirstOrDefault(s=>s.SensorType==type&&s.Name==name);
   return sensor==null?null:(double?)sensor.Value;
  }
  static bool IsAdditional(IHardware hardware){
   return hardware.HardwareType==HardwareType.Storage||
          (hardware.HardwareType==HardwareType.Memory&&hardware.Name!="Virtual Memory");
  }
  static IEnumerable<HardwareRow> ReadAdditional(IHardware hardware,bool metrics){
   string kind=hardware.HardwareType==HardwareType.Memory?"RAM":"SSD";
   var power=hardware.Sensors.Where(s=>s.SensorType==SensorType.Power).ToArray();
   bool updated=(metrics||power.Length>0)&&TryUpdate(hardware);
   if(metrics&&updated)power=hardware.Sensors.Where(s=>s.SensorType==SensorType.Power).ToArray();
   bool hasPower=false;
   foreach(var sensor in power){
    double watts=ReadPower(sensor,updated);
    hasPower|=watts>=0;
    if(!metrics||watts>=0)yield return new HardwareRow{Kind=kind,Name=hardware.Name,Sensor=sensor.Name,Watts=watts};
   }
   if(!metrics){
    if(power.Length==0)yield return new HardwareRow{Kind=kind,Name=hardware.Name,Sensor="Ölçüm desteklenmiyor"};
    yield break;
   }
   if(hasPower||!updated)yield break;

   var row=new HardwareRow{Kind=kind,Name=hardware.Name};
   if(kind=="RAM"&&hardware.Name=="Total Memory"){
    row.Name="RAM";
    if(SetMetric(row,HardwareMetric.MemoryLoad,ReadSensor(hardware,SensorType.Load,"Memory")))yield return row;
    yield break;
   }
   var temperature=hardware.Sensors.Where(s=>s.SensorType==SensorType.Temperature&&
     s.Value.HasValue&&HardwareProtocol.ValidMetric(kind,HardwareMetric.Temperature,s.Value.Value))
     .OrderBy(s=>s.Index).FirstOrDefault();
   if(temperature!=null&&SetMetric(row,HardwareMetric.Temperature,temperature.Value))yield return row;
   else if(kind=="SSD"&&SetMetric(row,HardwareMetric.DriveUsage,ReadSensor(hardware,SensorType.Load,"Used Space")))yield return row;
  }
  static HardwareRow ReadWindowsDrive(){
   try{
    var drive=new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));
    long total=drive.TotalSize;
    if(total<=0)return null;
    var row=new HardwareRow{Kind="SSD",Name=drive.Name.TrimEnd('\\')};
    return SetMetric(row,HardwareMetric.DriveUsage,100.0*(total-drive.TotalFreeSpace)/total)?row:null;
   }catch(IOException){return null;}
   catch(UnauthorizedAccessException){return null;}
  }
  static HardwareRow ReadDisplay(){
   try{
    using(var search=new ManagementObjectSearcher("root\\wmi","SELECT CurrentBrightness FROM WmiMonitorBrightness WHERE Active = TRUE")){
     search.Options.Timeout=TimeSpan.FromSeconds(2);
     using(var monitors=search.Get()){
      HardwareRow row=null;
      foreach(ManagementObject monitor in monitors)using(monitor){
       if(row!=null)return null;
       var brightness=monitor["CurrentBrightness"] as byte?;
       var reading=new HardwareRow{Kind="DISPLAY",Name="Ekran"};
       if(SetMetric(reading,HardwareMetric.DisplayBrightness,brightness))row=reading;
      }
      return row;
     }
    }
   }catch(ManagementException){return null;}
   catch(UnauthorizedAccessException){return null;}
   catch(System.Runtime.InteropServices.COMException){return null;}
  }
  public static int Main(string[] args){
   int pid;if(args.Length!=1||!int.TryParse(args[0],out pid))return 2;
   Process parent;try{parent=Process.GetProcessById(pid);}catch{return 2;}
   var heartbeat=Stopwatch.StartNew();long last=0;
   // Bound startup/native calls and never leave an orphan polling process.
   var quit=new ManualResetEvent(false);
   var control=new Thread(delegate(){try{Console.ReadLine();}catch{}quit.Set();});control.IsBackground=true;control.Start();
   using(var guard=new Timer(delegate {try{if(parent.HasExited||heartbeat.ElapsedMilliseconds-Interlocked.Read(ref last)>30000)Environment.Exit(3);}catch{Environment.Exit(3);}},null,1000,1000)){
    var computer=new Computer{IsCpuEnabled=true,IsGpuEnabled=true,IsMemoryEnabled=true,IsStorageEnabled=true};
    try {
     computer.Open();
     bool installed=LibreHardwareMonitor.PawnIo.PawnIo.IsInstalled;
     bool admin=new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent()).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
     bool metrics=Environment.GetEnvironmentVariable(HardwareProtocol.MetricsEnvironmentVariable)=="1";
     long nextAdditional=0;
     var additional=new List<HardwareRow>();
     HardwareRow display=null;
     Task<HardwareRow> displayQuery=null;
     Console.WriteLine("INFO\t"+(installed?"1":"0")+"\t"+(admin?"1":"0"));
     while(!parent.HasExited&&!quit.WaitOne(0)){
      var devices=computer.Hardware;
      if(metrics&&heartbeat.ElapsedMilliseconds>=nextAdditional){
       nextAdditional=heartbeat.ElapsedMilliseconds+5000;
       additional=devices.Where(IsAdditional).SelectMany(hw=>ReadAdditional(hw,true)).ToList();
       if(!additional.Any(row=>row.Kind=="SSD")){
        var drive=ReadWindowsDrive();
        if(drive!=null)additional.Add(drive);
       }
       if(displayQuery==null)displayQuery=Task.Run((Func<HardwareRow>)ReadDisplay);
      }
      if(displayQuery!=null&&displayQuery.IsCompleted){
       display=displayQuery.Status==TaskStatus.RanToCompletion?displayQuery.Result:null;
       displayQuery=null;
      }
      foreach(var hw in devices){
       string kind=hw.HardwareType==HardwareType.Cpu?"CPU":hw.HardwareType==HardwareType.GpuNvidia||hw.HardwareType==HardwareType.GpuAmd||hw.HardwareType==HardwareType.GpuIntel?"GPU":null;
       if(kind==null){
        if(!metrics&&IsAdditional(hw))foreach(var other in ReadAdditional(hw,false))Console.WriteLine(HardwareProtocol.Pack(other));
        continue;
       }
       var row=new HardwareRow{Kind=kind,Name=hw.Name,Sensor=""};
       bool primaryUpdated=TryUpdate(hw);
       if(primaryUpdated)try {
        var sensor=hw.Sensors.Where(s=>s.SensorType==SensorType.Power&&HardwareProtocol.Rank(kind,s.Name)>=0&&s.Value.HasValue&&HardwareProtocol.Usable(kind,s.Value.Value)&&(s.Name!="GPU Core"||s.Value.Value>0)).OrderBy(s=>HardwareProtocol.Rank(kind,s.Name)).FirstOrDefault();
        if(sensor!=null){row.Sensor=sensor.Name;row.Watts=sensor.Value.Value;}
       }catch{}
       if(row.Watts<0)row.Sensor=kind=="CPU"?(!installed?"PawnIO sürücüsü bulunamadı":!admin?"Yönetici izniyle yeniden dene":"Sensör geçerli güç verisi sunmuyor"):"Desteklenen güç sensörü veri sunmuyor";
       if(metrics&&kind=="GPU"&&row.Watts<0&&primaryUpdated&&
          !SetMetric(row,HardwareMetric.GpuCoreLoad,ReadSensor(hw,SensorType.Load,"GPU Core")))
        SetMetric(row,HardwareMetric.Gpu3DLoad,ReadSensor(hw,SensorType.Load,"D3D 3D"));
       Console.WriteLine(HardwareProtocol.Pack(row));
       if(kind=="CPU")foreach(var memory in hw.Sensors.Where(s=>s.SensorType==SensorType.Power&&s.Name=="CPU Memory")){
        double watts=ReadPower(memory,primaryUpdated);
        if(metrics&&watts<=0)continue;
        Console.WriteLine(HardwareProtocol.Pack(new HardwareRow{Kind="RAM",Name=hw.Name,Sensor="Bellek güç alanı · tüm RAM toplamı olmayabilir",Watts=watts>0?watts:-1}));
       }
      }
      foreach(var reading in additional)Console.WriteLine(HardwareProtocol.Pack(reading));
      if(display!=null)Console.WriteLine(HardwareProtocol.Pack(display));
      Console.WriteLine("END");Console.Out.Flush();Interlocked.Exchange(ref last,heartbeat.ElapsedMilliseconds);
      quit.WaitOne(1000);
     }
    }catch{return 1;}finally{computer.Close();}
   }
   return 0;
  }
 }
}
