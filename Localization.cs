using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Xml;

namespace Pulse {
 public static class L {
  public static bool Turkish {get;private set;}
  public static CultureInfo Culture {get {return CultureInfo.GetCultureInfo(Turkish?"tr-TR":"en-US");}}
  static readonly Dictionary<string,string> English=new Dictionary<string,string> {
   {"Ölçüm desteklenmiyor","Measurement not supported"},
   {"Depolama","Storage"},
   {"Ekran","Display"},
   {"Yalnızca bu pencere açıkken","Only while this window is open"},
   {"Watt değerleri pil tahmininden ayrı gösterilir.","Power readings are displayed separately from battery estimates."},
   {"İşlemci paketi","CPU package"},
   {"Watt verisi yok","Power data unavailable"},
   {"GPU çekirdek kullanımı","GPU core usage"},
   {"GPU 3B kullanımı","GPU 3D usage"},
   {"Bellek kullanımı","Memory usage"},
   {"Sıcaklık","Temperature"},
   {"Dolu alan","Used space"},
   {"Parlaklık","Brightness"},
   {"Diğer bileşenler · RAM, depolama, ekran","Other components · RAM, storage, display"},
   {"Bellek güç alanı · tüm RAM toplamı olmayabilir","Memory power domain · may not cover all RAM"},
   {"Prizden çalışıyor","Running on AC"},
   {"GPU çekirdeği · kısmi ölçüm","GPU core · partial reading"},
   {"Toplam tüketim ölçülemiyor","Total power cannot be measured"},
   {"Toplam ölçülemiyor","Total unavailable"},
   {"PawnIO sürücüsü bulunamadı","PawnIO driver not found"},
   {"Yönetici izniyle yeniden dene","Try again as administrator"},
   {"Yönetici olarak yeniden aç","Reopen as administrator"},
   {"Pulse yönetici olarak açılamadı.","Pulse could not reopen as administrator."},
   {"Sensör geçerli güç verisi sunmuyor","Sensor is not providing valid power data"},
   {"Desteklenen güç sensörü veri sunmuyor","No supported power sensor data"},
   {"Yönetici yetkisi etkin","Administrator access active"},
   {"Standart kullanıcı yetkisi","Standard user access"},
   {"PawnIO kurulu","PawnIO installed"},
   {"PawnIO bulunamadı","PawnIO not found"},
   {"Donanım ›","Hardware ›"},
   {"Donanım tüketimi","Hardware power"},
   {"Ölçüm hakkında","About these readings"},
   {"Yalnızca bu pencere açıkken · 1 sn aralıkla","Only while this window is open · every second"},
   {"Sensörler okunuyor…","Reading sensors…"},
   {"Bu değerler toplanmaz ve pil tahminini etkilemez. Yalnızca desteklenen güç sensörleri gösterilir.","These values are not added together and do not affect battery estimates. Only supported power sensors are shown."},
   {"Ölçüm, uyuyan ekran kartını uyandırıp tüketimi artırabilir. İşin bitince bu pencereyi kapatabilirsin.","Monitoring may wake a sleeping GPU and increase consumption. Close this window when you are done."},
   {"Veri yoksa donanım desteklemiyor olabilir. Bazı sensörler için Pulse’u yönetici olarak açmak ve PawnIO sürücüsü gerekir.","Missing data may indicate unsupported hardware. Some sensors require running Pulse as administrator and the PawnIO driver."},
   {"Sensör desteği hakkında","About sensor support"},
   {"Sensör yanıt vermedi. Kapatıp yeniden deneyebilirsin.","Sensor timed out. Close and reopen to retry."},
   {"Sensör başlatılamadı. sensors klasörünü kontrol et.","Could not start sensors. Check the sensors folder."},
   {"Sensör verisi alınamadı. Kapatıp yeniden deneyebilirsin.","Sensor data unavailable. Close and reopen to retry."},
   {"Canlı · son okuma ","Live · last reading "},
   {"Veri yok","No data"},
   {"1 dk ort. ","1 min avg. "},
   {"1 dk ort. — W","1 min avg. — W"},
   {"5 saniyede bir yenilenir · son 5 saniyenin ortalaması","Updates every 5 seconds · average of the last 5 seconds"},
   {"Son 1 dakikanın ortalaması · başlangıçta mevcut ölçümler kullanılır","Average over the last minute · available readings used during startup"},
   {"Güncel Tüketim","Current Consumption"},
   {"Güncel Şarj Gücü","Current Charging Power"},
   {"Son 5 saniyenin ortalaması","Average over the last 5 seconds"},
   {"Şarj tamamlandı","Charging complete"},
   {"Prize bağlı · şarj edilmiyor","Plugged in · not charging"},
   {"Şarj durumu doğrulanıyor","Checking charging status"},
   {"●  Canlı · 1 sn aralıkla","●  Live · every second"},
   {"Kapasite değişimine göre · yaklaşık süre","Capacity trend · approximate time"},
   {"Bekleme kaybını göster","Show standby battery loss"},
   {"Bekleme ölçümleri öğrenmeye dahil edilmez","Standby readings are excluded from learning"},
   {"Ekran kapalı / uyku · öğrenme duraklatıldı","Screen off / sleep · learning paused"},
   {"Güç durumu alınamadı · öğrenme duraklatıldı","Power status unavailable · learning paused"},
   {"Son bekleme: ","Last standby: "},
   {"Ekran kapalı/uyku döneminin yaklaşık net pil kaybı. Genel kullanım ve şarj öğrenmesine katılmaz.","Approximate net battery loss while the screen was off or asleep. Excluded from typical-use and charge learning."},
   {"Pulse · Pil widget’ı","Pulse · Battery widget"},
   {"Pulse zaten çalışıyor. Sistem tepsisindeki simgeden açabilirsiniz.","Pulse is already running. Open it from the system tray."},
   {"ÖRNEK VERİ","SAMPLE DATA"},
   {"Önce batarya bilgisi okunmalı","Waiting for battery information"},
   {"Windows pil geçmişi inceleniyor…","Analyzing Windows battery history…"},
   {"Rapor okunamadı · canlı öğrenme devam ediyor","Report unavailable · learning continues"},
   {"Pulse’u göster","Show Pulse"},
   {"Öğrenme geçmişini sıfırla","Reset learning history"},
   {"Genel kullanım profili öğreniliyor","Learning your typical usage"},
   {"Kapat","Exit"},
   {"Pil verisi okunamadı · tekrar deneniyor","Battery data unavailable · retrying"},
   {"PİL ALGILANMADI","NO BATTERY DETECTED"},
   {"ŞARJ OLUYOR","CHARGING"},
   {"PİLDEN ÇALIŞIYOR","ON BATTERY"},
   {"PRİZE BAĞLI","PLUGGED IN"},
   {"PİL DURUMU BEKLENİYOR","WAITING FOR BATTERY"},
   {"tam doluma tahmini","estimated until full"},
   {"tahmini kalan süre","estimated time left"},
   {"şarj / deşarj yok","not charging or discharging"},
   {"ANLIK ŞARJ GÜCÜ","CHARGING POWER"},
   {"ANLIK TÜKETİM","DISCHARGE RATE"},
   {"ort. ","avg. "},
   {" V · batarya voltajı"," V · battery voltage"},
   {"Voltaj bilgisi sunulmuyor","Voltage unavailable"},
   {"Tasarım: ","Design: "},
   {"Üretici verisi sunulmuyor","Manufacturer data unavailable"},
   {"Windows bir pil bildirmiyor","Windows reports no battery"},
   {"●  Canlı · 5 sn aralıkla","●  Live · every 5 seconds"},
   {"Sınırlı veri · Windows pil durumu","Limited data · Windows battery status"},
   {"Genel kullanım · tam pille ≈ ","Typical use · full battery ≈ "},
   {" dk"," min"},
   {"Bu cihazdaki tipik tüketimden hesaplanır. Windows geçmişi veya en az 20 dakika canlı ölçüm kullanılır; aykırı dakika ölçümleri dışarıda tutulur. Kalan süre mevcut kullanıma göre ayrıca hesaplanır.","Based on typical use on this device, using Windows history or at least 20 minutes of live readings. Unusual readings are excluded. Time remaining is calculated separately for the current workload."},
   {"İlk tahmini Windows geçmişinle başlat","Start with your Windows battery history"},
   {"Pil geçmişini yeniden analiz et","Reanalyze battery history"},
   {"Pil geçmişimi analiz et","Analyze my battery history"},
   {"Geçmiş kaydedilemiyor · bu oturum öğreniyor","History cannot be saved · learning this session"},
   {"Ölçümler toplanıyor","Collecting readings"},
   {"Son ","Last "},
   {" saniye"," seconds"},
   {"Pil algılanmadı","No battery detected"},
   {"Şarj / deşarj yok","Not charging or discharging"},
   {"Windows geçmişine göre · ilk tahmin","Windows history · initial estimate"},
   {"Öğreniliyor · ölçümler toplanıyor","Learning · collecting readings"},
   {"Kullanım değişken · tahmin aralığı geniş","Variable usage · wider estimate"},
   {"Şarj eğrisi öğreniliyor · yaklaşık süre","Learning charge curve · approximate"},
   {"Şarj geçmişine göre · yaklaşık süre","Charge history · approximate"},
   {"Genel kullanım öğreniliyor · yaklaşık süre","Learning typical usage · approximate"},
   {"Dengeli tüketim · yaklaşık süre","Steady usage · approximate"},
   {"— dk","— min"},
   {"<1 dk","<1 min"},
   {" oturum · "," sessions · "},
   {" dk · "," min · "},
   {" aykırı"," outliers"},
   {"Rapor beklenenden büyük.","The report is larger than expected."},
   {"Pil raporu biçimi tanınmadı.","Unrecognized battery report format."},
   {"Yeterli geçmiş yok · canlı öğrenme sürecek","Not enough history · learning continues"},
   {"Analiz zaman aşımına uğradı. Yeniden deneyebilirsiniz.","Analysis timed out. Please try again."},
   {"Windows raporu oluşturamadı. Canlı öğrenme devam ediyor.","Windows could not create the report. Live learning continues."},
   {"Her zaman üstte","Always on top"},
   {"Sistem tepsisine küçült","Minimize to tray"},
   {"PİL OKUNUYOR","READING BATTERY"},
   {"Ölçümler bekleniyor","Waiting for readings"},
   {"ort. — W","avg. — W"},
   {"Veri bekleniyor","Waiting for data"},
   {"ŞU AN / TAM DOLUM","CURRENT / FULL"},
   {"Voltaj bilgisi bekleniyor","Waiting for voltage"},
   {"PİL SAĞLIĞI","BATTERY HEALTH"},
   {"Tasarım kapasitesi: —","Design capacity: —"},
   {"Windows kayıtlarını cihazında analiz eder. Pili zorlayan bir test yapmaz; hiçbir veri göndermez.","Analyzes Windows history locally. No battery stress test and no data uploads."},
   {"az yer. net bilgi.","small space. clear insight."},
   {" /  PİL"," /  BATTERY"}
  };
  public static bool IsTurkish(CultureInfo culture) {return culture.TwoLetterISOLanguageName=="tr";}
  public static int CheckLanguages() {
   var before=CultureInfo.CurrentUICulture;
   foreach(string name in new[]{"tr-TR","en-US","en-GB","de-DE"}) {
    Thread.CurrentThread.CurrentUICulture=CultureInfo.GetCultureInfo(name);Initialize(new string[0]);
    bool tr=name=="tr-TR";
    if(Turkish!=tr||T(" dk")!=(tr?" dk":" min")||1.5.ToString("0.0",Culture)!=(tr?"1,5":"1.5")||Percent(88)!=(tr?"%88":"88%"))return 1;
    if(!tr)foreach(var pair in English)if(T(pair.Key)!=pair.Value)return 2;
   }
   Thread.CurrentThread.CurrentUICulture=before;Initialize(new string[0]);return 0;
  }
  public static void Initialize(string[] args) {
   var chosen=CultureInfo.CurrentUICulture;
   if(args.Contains("--lang=tr"))chosen=CultureInfo.GetCultureInfo("tr-TR");
   if(args.Contains("--lang=en"))chosen=CultureInfo.GetCultureInfo("en-US");
   Turkish=IsTurkish(chosen);
   Thread.CurrentThread.CurrentUICulture=Culture;
   Thread.CurrentThread.CurrentCulture=Culture;
   CultureInfo.DefaultThreadCurrentUICulture=Culture;
   CultureInfo.DefaultThreadCurrentCulture=Culture;
  }
  public static string T(string text) {string value;return !Turkish&&English.TryGetValue(text,out value)?value:text;}
  public static string Percent(double value) {return Turkish?"%"+Math.Round(value).ToString(Culture):Math.Round(value).ToString(Culture)+"%";}
  public static string Xaml(string source) {
   var doc=new XmlDocument{XmlResolver=null};doc.LoadXml(source);
   foreach(XmlElement element in doc.SelectNodes("//*"))
    foreach(XmlAttribute attribute in element.Attributes)
     if(attribute.LocalName=="Text"||attribute.LocalName=="Content"||attribute.LocalName=="ToolTip"||attribute.LocalName=="Title")attribute.Value=T(attribute.Value);
   return doc.OuterXml;
  }
 }
}
