# Manuel test – OpenCV Yerel Yüz Algılama ve Örnek Etiketleme

Windows üzerinde uygulamanın açılması ve güncel sürümde kamera görüntüsü üzerinde yeşil algılama çerçevesinin gösterilmesi ekran görüntüleriyle gözlemlendi. Görüntü karanlık olduğundan algılamanın doğruluğu teyit edilemedi. Örnek A/B tanıma, dosya seçme, kamera durdurma, performans ve diğer senaryolar henüz doğrulanmadı. Aşağıdaki adımlar kalan manuel testlerdir.

1. Görüntü Seç ile kendi fotoğrafını (veya açık izinli bir yerel örneği) aç. Yüz çerçevesini kontrol et.
2. Örnek A seç ve Yerel Örnek Ekle'ye bas. Başka bir izinli görüntüyü Örnek B olarak ekle (aynı kişinin farklı yerel örnekleri de kullanılabilir).
3. Görüntü seçerek örnek etiketi ve benzerlik çıktısını kontrol et. İlk görüntüyü al.
4. Kamera Başlat'a bas, yüz kutusunu ve durum bilgisini kontrol et. İkinci görüntüyü al; ardından Kamera Durdur.
5. Kamera açıkken pencereyi hareket ettirip arayüzün yanıt verdiğini kontrol et. Büyük bir görüntü açıp sonuç alın. Kamera durduktan sonra örnek eklenebilir.
6. Örnekleri Temizle'yi kontrol et. Kamera/model erişim hatalarının bildirildiğini doğrula.
7. Public repo ekran görüntülerinde kişisel görüntü yayınlamadan önce izin al; yalnızca paylaşılmasına açıkça izin verilen veya kendine ait paylaşılabilir örnekler kullan.

Ekran görüntülerini `screenshots/01.png` ve `screenshots/02.png` olarak kaydet.
