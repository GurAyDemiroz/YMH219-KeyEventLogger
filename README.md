# YMH219 - Key Event Logger (Eğitsel Keylogger)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Windows Forms'ta klavye olaylarının (KeyDown, KeyUp, KeyPress) nasıl yakalandığını göstermek için yaptığım bir uygulama.

Uygulama sadece kendi penceresi aktifken basılan tuşları, zamanıyla birlikte listede gösteriyor. Kullanıcı isterse kayıtları bir .txt dosyasına kaydedebiliyor.

## Kapsam ve Güvenlik Sınırı

Bu bir sistem keylogger'ı değil. Föydeki sınıra uydum:

- Tuşlar sadece formun kendi klavye olaylarıyla yakalanıyor. Global keyboard hook (`SetWindowsHookEx` vb.) kullanılmadı.
- Pencere arka plandayken ya da simge durumundayken hiçbir tuş kaydedilmiyor.
- Uygulama gizli çalışmıyor, Windows açılışında otomatik başlamıyor.
- Kayıtlar ağ üzerinden hiçbir yere gönderilmiyor, sadece kullanıcı "Kaydet" derse seçtiği .txt dosyasına yazılıyor.
- Başka uygulamalardan veri toplanmıyor.

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms
- Dosya işlemleri: `System.IO` (`StreamWriter`)
- Harici NuGet paketi kullanılmadı.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-KeyEventLogger.git
   ```
2. `YMH219-KeyEventLogger.csproj` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli).
3. F5 ile çalıştırın. Komut satırından çalıştırmak için proje klasöründe `dotnet run` yazmanız yeterli.

## Özellikler

Geliştirme devam ediyor. Föydeki asgari gereksinimler:

- [ ] Pencere aktifken basılan tuşun adı ve zamanı listede gösterilecek
- [ ] Başlat / Durdur butonları ile kayıt kontrol edilecek
- [ ] Temizle butonu ile ekrandaki kayıtlar silinecek
- [ ] Kayıtlar istenirse .txt dosyasına kaydedilecek
- [ ] Kayıt durumunu gösteren açık bir gösterge olacak

## Sınıflar

| Sınıf | Görevi |
|---|---|
| `TusKaydi` | Tek bir klavye olayı: `Zaman`, `OlayTuru` (KeyDown / KeyUp / KeyPress), `Tus`, `Ayrinti`. `ToString()` listede görünen satırı verir. |
| `Form1` | Arayüz: kayıt göstergesi, Başlat / Durdur / Temizle / TXT Olarak Kaydet butonları, yakalanacak olay seçimi, deneme alanı ve kayıt listesi. |

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
