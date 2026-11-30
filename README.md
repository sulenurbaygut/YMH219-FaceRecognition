# YMH219-FaceRecognition

## Proje açıklaması
OpenCV Yerel Yüz Algılama ve Örnek Etiketleme. YMH 219 Nesne Tabanlı Programlama dersi için C# ile geliştirilen Windows Forms uygulaması.

## Teknolojiler / NuGet paketleri
- C# / .NET 8 / Windows Forms
- OpenCvSharp4.Windows ve OpenCvSharp4.Extensions 4.10.0.20240616 (NuGet), Haar Cascade XML, Windows Forms (x64).

## Kurulum ve çalıştırma
1. Windows, Visual Studio 2022 17.8 veya üstü (örneğin Visual Studio 2026), .NET masaüstü geliştirme iş yükü ve .NET 8 SDK / Desktop Runtime gerekir.
2. `YMH219-FaceRecognition.csproj` dosyasını Visual Studio ile açın. Varsa NuGet paketlerinin geri yüklenmesini bekleyin.
3. F5 ile çalıştırın veya proje klasöründe `dotnet run --project YMH219-FaceRecognition.csproj` komutunu kullanın.
4. Ayrıntılı manuel kontrol için `TEST.md` dosyasını izleyin.

## Temel özellikler
- Kamera başlatma/durdurma veya görüntü dosyası seçme. Kamera ve görüntü işleme arka planda yürütülür; uzun kenar en fazla 800 piksele ölçeklenir. Kamera açıkken örnek eklemek için önce kamerayı durdurun.
- Haar Cascade ile yüz bölgesini bulma ve dikdörtgenle işaretleme.
- Açık izinli yerel örnekleri Örnek A ve Örnek B etiketi altında RAM'e ekleme.
- 64×64 normalize gri tonlu görüntüler arasında basit L2 uzaklığı ile görsel örnek benzerliği gösterimi.
- Yüz/örnek/sınıf sayısı, tahmini örnek etiketi, benzerlik ve hata mesajları.
- `FaceProcessor` görüntü işleme ve örnek yönetiminden sorumludur.
- Model XML dosyası projede yer alır; OpenCV Haar Cascade lisans bildirimi XML dosyasının başındadır.

## Ekran görüntüleri
Windows üzerinde alınan iki gerçek uygulama ekran görüntüsü aşağıdadır. İlk görüntü önceki arayüz sürümünün açılış ekranıdır. İkinci görüntü güncel sürümde kamera ve yüz algılama çıktısını gösterir. Kişisel gizlilik için kamera karesindeki görüntü karartılmış, algılama çerçevesi ve yazısı korunmuştur. Örnek A/B etiket tahmini henüz test edilmemiştir.

![İlk sürüm açılış ekranı](screenshots/01.png)

![Güncel sürüm algılama çıktısı (kamera görüntüsü gizlenmiştir)](screenshots/02.png)

## Bilinen sınırlamalar / geliştirme notları
Bu uygulama güvenilir kimlik doğrulama veya kişi takibi değildir; yalnızca küçük yerel örnek kümesinde eğitim amaçlı görsel benzerlik demonstrasyonudur. Benzerlik ölçüsü kalibre edilmiş güven skoru değildir ve ışık/poz değişimine duyarlıdır. Örnekler yalnızca RAM’de tutulur, uygulama kapanınca silinir. Kamera veya görüntü dosyası dışında veri toplanmaz. x64 Windows ve OpenCV yerel çalışma bileşenleri gerekir. İlk derlemede NuGet paketleri indirilir.

## Öğrenci bilgileri
- Ad Soyad: Şule Nur Bayğut
- Öğrenci numarası: 250541029
