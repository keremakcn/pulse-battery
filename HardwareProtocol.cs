using System;
using System.Globalization;
using System.Text;

namespace Pulse {
 public enum HardwareMetric { None, GpuCoreLoad, Gpu3DLoad, MemoryLoad, Temperature, DriveUsage, DisplayBrightness }
 public sealed class HardwareRow {
  public string Kind, Name, Sensor;
  public double Watts=-1;
  public HardwareMetric Metric;
  public double MetricValue;
 }
 public static class HardwareProtocol {
  public const string MetricsEnvironmentVariable="PULSE_SENSOR_METRICS";
  // Only package/board measurements, never add overlapping power domains.
  public static int Rank(string kind,string name) {
   if(kind=="CPU")return name=="CPU Package"?0:name=="Package"?1:-1;
   if(kind=="GPU")return name=="GPU Package"?0:name=="GPU Power"?1:name=="GPU Core"?2:-1;
   return -1;
  }
  public static bool Valid(double value) {return !double.IsNaN(value)&&!double.IsInfinity(value)&&value>=0;}
  public static bool Usable(string kind,double value){return Valid(value)&&(kind!="CPU"||value>0);}
  public static bool ValidMetric(string kind,HardwareMetric metric,double value){
   if(metric==HardwareMetric.Temperature)return (kind=="RAM"||kind=="SSD")&&value>=-40&&value<=125;
   if(!Valid(value)||value>100)return false;
   switch(metric){
    case HardwareMetric.GpuCoreLoad:
    case HardwareMetric.Gpu3DLoad:return kind=="GPU";
    case HardwareMetric.MemoryLoad:return kind=="RAM";
    case HardwareMetric.DriveUsage:return kind=="SSD";
    case HardwareMetric.DisplayBrightness:return kind=="DISPLAY";
    default:return false;
   }
  }
  static string Encode(string text){return Convert.ToBase64String(Encoding.UTF8.GetBytes(text??""));}
  static string Decode(string text){return Encoding.UTF8.GetString(Convert.FromBase64String(text));}
  public static string Pack(HardwareRow row){
   string power=row.Kind+"\t"+Encode(row.Name)+"\t"+Encode(row.Sensor)+"\t"+row.Watts.ToString("R",CultureInfo.InvariantCulture);
   if(row.Metric==HardwareMetric.None)return power;
   return power+"\t"+row.Metric+"\t"+row.MetricValue.ToString("R",CultureInfo.InvariantCulture);
  }
  public static HardwareRow Parse(string text){
   if(text==null||text.Length>16384)throw new FormatException();
   var p=text.Split('\t');double watts;
   if((p.Length!=4&&p.Length!=6)||(p[0]!="CPU"&&p[0]!="GPU"&&p[0]!="RAM"&&p[0]!="SSD"&&p[0]!="DISPLAY")||!double.TryParse(p[3],NumberStyles.Float,CultureInfo.InvariantCulture,out watts)||(!Valid(watts)&&watts!=-1))throw new FormatException();
   var row=new HardwareRow{Kind=p[0],Name=Decode(p[1]),Sensor=Decode(p[2]),Watts=watts};
   if(p.Length==6){
    if(!Enum.TryParse(p[4],out row.Metric)||!double.TryParse(p[5],NumberStyles.Float,CultureInfo.InvariantCulture,out row.MetricValue)||!ValidMetric(row.Kind,row.Metric,row.MetricValue))throw new FormatException();
   }
   return row;
  }
 }
}
