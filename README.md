# YMH219-KeyEventLogger

Windows Forms üzerinde geliştirilen, yalnızca kendi penceresi aktifken klavye olaylarını gösteren eğitim amaçlı uygulama.

## Amaç

Bu proje; `KeyDown` olayı, tarih-saat formatı, form kontrolleri, listeleme, dosyaya yazma ve hata yönetimini göstermektedir.

## Güvenlik kapsamı

Uygulama gerçek sistem keylogger'ı değildir. Global keyboard hook kullanmaz, arka planda çalışmaz ve başka uygulamalardan veri toplamaz. Yalnızca bu pencere aktifken gelen klavye olaylarını işler.

## Kullanılan teknoloji

- C#
- .NET 10 Windows Forms
- `KeyDown`, `ListBox`, `StreamWriter`/`File.WriteAllLines`

## Çalıştırma

1. `YMH219.KeyEventLogger/YMH219.KeyEventLogger.csproj` dosyasını Visual Studio ile açın.
2. Projeyi derleyin ve çalıştırın.
3. `Başlat` düğmesine basın.
4. Uygulama penceresi aktifken tuşlara basın.
5. `Durdur`, `Temizle` ve `TXT Kaydet` düğmelerini deneyin.

## Temel özellikler

- Tuş adı, modifier bilgisi ve zaman damgasını ListBox üzerinde gösterme
- Başlat / Durdur ile kayıt durumunu kontrol etme
- Kayıt durumunu açık göstergeyle belirtme
- Ekrandaki kayıtları temizleme
- Kayıtları yerel `.txt` dosyasına kaydetme
- Dosya hatalarını kullanıcıya bildirme

## Ekran görüntüleri

![Kayıt durdu ekranı](docs/screenshots/logger-stopped.svg)

![Kayıt aktif ekranı](docs/screenshots/logger-active.svg)

## Sınırlamalar / geliştirme notları

- Kayıt kapsamı yalnızca uygulamanın kendi aktif penceresiyle sınırlıdır.
- Global klavye kancası ve gizli/arka plan çalışması özellikle kullanılmamıştır.

## Öğrenci bilgisi

- Ad-soyad: Ömer Ensar Şahin
- Öğrenci numarası: Eklenecek
