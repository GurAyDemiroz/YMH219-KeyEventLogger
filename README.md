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

- [x] Pencere aktifken basılan tuşun adı ve zamanı listede gösteriliyor (KeyDown, KeyUp, KeyPress; hangilerinin yakalanacağı kutucuklarla seçiliyor)
- [x] Başlat / Durdur butonları ile kayıt kontrol ediliyor. Kayıt kapalıyken basılan tuşlar listeye eklenmiyor.
- [x] Temizle butonu onay aldıktan sonra listedeki kayıtları ve deneme alanını temizliyor. Kayıt açıksa açık kalmaya devam ediyor.
- [x] TXT Olarak Kaydet: kayıtlar SaveFileDialog ile seçilen .txt dosyasına `StreamWriter` ile yazılıyor (başlık, kaydedilme zamanı, toplam kayıt ve her olay bir satır). Dosya yazılamazsa hata mesajı çıkıyor, uygulama kapanmıyor.
- [x] Kayıt durumu göstergesi: kayıt açıkken üstteki şerit kırmızı olup "● KAYIT AÇIK" ve başlama saatini gösteriyor, pencere başlığına da "KAYIT AÇIK" ekleniyor. Kapalıyken gri "KAYIT KAPALI".

Ek olarak:

- Kayıt açıkken başka bir pencereye geçilirse gösterge turuncu olup "pencere aktif değil, tuş yakalanmıyor" yazıyor. Pencereye geri dönünce yine kırmızı oluyor.
- İstatistik (föydeki isteğe bağlı geliştirme): toplam tuş basma sayısı ve en sık kullanılan 5 tuş. KeyDown kayıtlarından sayılıyor.

## Nasıl Çalışıyor?

Formun `KeyPreview` özelliği `true` yapıldı. Böylece odak deneme alanında (ya da formdaki başka bir kontrolde) olsa bile tuş olayları önce formun `KeyDown`, `KeyUp` ve `KeyPress` olaylarına geliyor. Bu olaylar sadece form aktif pencereyken tetikleniyor, yani başka bir programda yazılanlar zaten buraya hiç gelmiyor.

Üç olayın farkı:

- `KeyDown`: tuşa basıldığı an. Tuşun kendisini verir (`e.KeyCode`), ör. `A`, `Space`, `ShiftKey`.
- `KeyPress`: tuş bir karakter ürettiyse o karakteri verir (`e.KeyChar`). Shift, Ctrl, ok tuşları gibi karakter üretmeyen tuşlarda gelmez.
- `KeyUp`: tuş bırakıldığı an.

Örnek: Türkçe klavyede `ş` tuşuna basınca `KeyDown` olayında tuş `OemSemicolon` olarak geliyor (fiziksel tuş), `KeyPress` olayında ise karakter `ş` olarak geliyor.

## Sınıflar

| Sınıf | Görevi |
|---|---|
| `TusKaydi` | Tek bir klavye olayı: `Zaman`, `OlayTuru` (KeyDown / KeyUp / KeyPress), `Tus`, `Ayrinti`. `ToString()` listede görünen satırı verir. |
| `TusKaydedici` | Kayıtları `List<TusKaydi>` içinde tutar. `Ekle` ile yeni kayıt oluşturur. Kaydın açık olup olmadığını (`KayitAcik`) ve başlama zamanını tutar, `Baslat` / `Durdur` / `Temizle` metotları var. `TxtOlarakKaydet` kayıtları dosyaya yazar. |
| `TusSayaci` | İstatistik için bir tuş ve kaç kez basıldığı (`Tus`, `Adet`). `TusKaydedici.EnSikKullanilanlar` bunları sayıp büyükten küçüğe sıralıyor. |
| `Form1` | Arayüz: kayıt göstergesi, Başlat / Durdur / Temizle / TXT Olarak Kaydet butonları, yakalanacak olay seçimi, deneme alanı ve kayıt listesi. |

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
