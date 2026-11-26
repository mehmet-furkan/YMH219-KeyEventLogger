# YMH219-KeyEventLogger — Eğitsel Key Event Logger

Windows Forms'ta klavye olaylarının (**KeyDown, KeyUp, KeyPress**) nasıl yakalandığını ve uygulama içinde nasıl işlendiğini gösteren eğitsel bir uygulama.
Uygulama **yalnızca kendi penceresi aktifken** yapılan tuş girişlerini listeler ve kullanıcı isterse bunları yerel bir `.txt` dosyasına kaydeder.

> YMH 219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi 4

## Ekran Görüntüleri

**Kayıt açık:** kırmızı gösterge, deneme alanına yazılan her tuş zaman damgasıyla listelenir, solda istatistik.

![Kayıt açık](docs/kayit-acik.png)

**Kayıt durduruldu:** gösterge gri, yeni tuşlar listeye eklenmez; kayıtlar temizlenebilir veya .txt olarak kaydedilebilir.

![Kayıt durduruldu](docs/kayit-durduruldu.png)

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms: `KeyDown`, `KeyUp`, `KeyPress` olayları ve `Form.KeyPreview`
- `System.IO.StreamWriter` ile dosyaya yazma
- LINQ (`GroupBy`, `OrderByDescending`) ile istatistik
- Harici NuGet paketi **kullanılmadı**.

## Kurulum ve Çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (ya da .NET masaüstü iş yükü kurulu Visual Studio).

**Visual Studio ile:** `YMH219-KeyEventLogger.slnx` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırı ile:**

```bash
git clone https://github.com/mehmet-furkan/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run
```

**Kullanım:** Kaydedilecek olay türlerini seçin → **Başlat** → deneme alanına yazın → **Durdur** → isterseniz **Kaydet (.txt)**.

## Temel Özellikler

- Pencere aktifken basılan tuşun **adı, olay türü, zamanı** (milisaniye hassasiyetinde) ve **değiştirici tuşları** (Ctrl/Shift/Alt) ListBox'ta gösterilir
- **Başlat / Durdur** ile kayıt kontrolü; **Temizle** ile ekrandaki kayıtların silinmesi
- **Kaydet (.txt)** ile kayıtların seçilen dosyaya yazılması
- Kayıt durumunu gösteren **renkli gösterge** (kırmızı: kayıt açık, gri: kapalı) ve pencere başlığında işaret
- Hangi olayların kaydedileceği seçilebilir: **KeyDown / KeyUp / KeyPress**
- **İstatistik:** toplam tuş sayısı ve en sık basılan tuşlar
- Pencere odağı kaybettiğinde durum çubuğunda **"tuşlar yakalanmıyor"** uyarısı
- Kaydedilmemiş kayıt varken çıkışta uyarı

## Nasıl Çalışır?

Form'un `KeyPreview = true` özelliği sayesinde, pencere içinde hangi kontrol odakta olursa olsun klavye olayları **önce form'a** gelir.
Form bu olaylardan bir `TusKaydi` nesnesi oluşturup `TusKaydedici`ye verir; kaydedici, kayıt açıksa ve olay türü seçiliyse kaydı listeye ekler ve `KayitEklendi` olayını tetikler. Arayüz bu olaya abone olarak ListBox'ı ve istatistiği günceller.

```
Models/
  TusKaydi.cs            → Tek bir klavye olayı (zaman, olay türü, tuş adı, değiştiriciler) + OlayTuru enum
Services/
  TusKaydedici.cs        → Kayıt listesi, Başlat/Durdur/Temizle, olay filtresi, istatistik, KayitEklendi olayı
  KayitDosyaServisi.cs   → Kayıtları StreamWriter ile .txt dosyasına yazar
AnaForm.cs               → Klavye olaylarını karşılar, arayüzü günceller
```

## Kapsam ve Güvenlik Sınırı

Bu uygulama **gerçek bir sistem keylogger'ı değildir** ve ödev föyündeki sınırlara uyar:

- Tuşlar **yalnızca uygulamanın kendi penceresi odaktayken** yakalanır. Global klavye hook'u (`SetWindowsHookEx` vb.) **kullanılmaz**; pencere arka plandayken Windows bu olayları uygulamaya hiç göndermez.
- Gizli / arka planda çalışma, başlangıçta otomatik çalışma **yoktur**; kayıt durumu her zaman ekranda açıkça gösterilir.
- Parola veya kimlik bilgisi toplanmaz, başka uygulamalardan veri alınmaz.
- Kayıtlar **ağ üzerinden gönderilmez**; yalnızca kullanıcı isterse, kullanıcının seçtiği yerel bir dosyaya yazılır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Bir buton odaktayken Space/Enter tuşu o butonu tetikler; bu yüzden **Başlat**'a basıldığında odak otomatik olarak deneme alanına taşınır.
- Alt+F4 gibi sistem kısayolları ve bazı özel tuşlar (Print Screen, Win) Windows tarafından işlendiği için form'a ulaşmayabilir.
- İstatistik yalnızca KeyDown olaylarından hesaplanır (bir basış = bir KeyDown).
- Olası geliştirme: kayıtları tarih/saat aralığına göre filtreleme.

## Öğrenci

**Mehmet Furkan Akyar** — 240541056
