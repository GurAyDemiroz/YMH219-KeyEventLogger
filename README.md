# YMH219 - Key Event Logger (Eğitsel Keylogger)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Windows Forms'ta klavye olaylarının (KeyDown, KeyUp, KeyPress) nasıl yakalandığını gösteren bir uygulama.

Uygulama sadece kendi penceresi aktifken basılan tuşları zamanıyla birlikte listede gösteriyor. İstenirse kayıtlar .txt dosyasına kaydedilebiliyor.

## Kapsam ve Güvenlik Sınırı

Bu bir sistem keylogger'ı değil. Tuşlar sadece formun kendi olaylarıyla yakalanıyor (global hook yok). Pencere arka plandayken hiçbir şey kaydedilmiyor. Uygulama gizli çalışmıyor, otomatik başlamıyor ve kayıtları hiçbir yere göndermiyor; sadece "TXT Olarak Kaydet" denince seçilen dosyaya yazıyor.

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

- Pencere aktifken basılan tuşun adı ve zamanı listede gösteriliyor. KeyDown, KeyUp ve KeyPress olaylarından hangilerinin yakalanacağı kutucuklarla seçiliyor.
- Başlat / Durdur butonları. Kayıt kapalıyken basılan tuşlar listeye eklenmiyor.
- Kayıt durumu göstergesi: kayıt açıkken üstteki şerit kırmızı ve başlama saatini gösteriyor, kapalıyken gri. Kayıt açıkken başka pencereye geçilirse turuncu olup "tuş yakalanmıyor" yazıyor.
- Temizle: onay aldıktan sonra listeyi ve deneme alanını temizliyor.
- TXT Olarak Kaydet: kayıtları seçilen .txt dosyasına yazıyor. Dosya yazılamazsa hata mesajı çıkıyor.
- İstatistik: toplam tuş basma sayısı ve en sık kullanılan 5 tuş (KeyDown kayıtlarından).

## Nasıl Çalışıyor?

Formun `KeyPreview` özelliği `true`. Böylece odak deneme alanında olsa bile tuş olayları önce formun `KeyDown`, `KeyUp` ve `KeyPress` olaylarına geliyor.

- `KeyDown`: tuşa basıldığı an, tuşun kendisini verir (`e.KeyCode`).
- `KeyPress`: tuş bir karakter ürettiyse o karakteri verir (`e.KeyChar`). Shift, Ctrl, ok tuşlarında gelmez.
- `KeyUp`: tuş bırakıldığı an.

Örneğin Türkçe klavyede `ş` tuşu KeyDown'da `OemSemicolon`, KeyPress'te `ş` olarak geliyor.

## Sınıflar

| Sınıf | Görevi |
|---|---|
| `TusKaydi` | Tek bir klavye olayı: `Zaman`, `OlayTuru`, `Tus`, `Ayrinti` |
| `TusKaydedici` | Kayıtları `List<TusKaydi>` içinde tutar. `Baslat`, `Durdur`, `Ekle`, `Temizle`, `TxtOlarakKaydet`, istatistik metotları |
| `TusSayaci` | İstatistik için bir tuş ve kaç kez basıldığı |
| `Form1` | Arayüz ve olaylar |

## Ekran Görüntüleri

Kayıt açıkken:

![Ana ekran](ekran-goruntuleri/ana-ekran.png)

Başka pencereye geçince:

![Pencere aktif değil](ekran-goruntuleri/pencere-aktif-degil.png)

Kaydedilen .txt dosyası:

![TXT kaydı](ekran-goruntuleri/txt-kaydi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Odak bir butonda ya da kutucuktayken ok tuşları ve Tab için sadece KeyUp geliyor, KeyDown gelmiyor.
- Kayıtlar kaydedilmeden program kapatılırsa kaybolur.
- Sadece Windows'ta çalışır.

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
