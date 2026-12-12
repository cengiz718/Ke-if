# Emir Ali'nin Keşif Dünyası

**Hazırlayan:** Mehmet Cengiz Akdağ  
**Hedef:** 3–7 yaş | Android telefon, tablet ve Android TV  
**Motor:** Unity 3D + C# + URP

Bu depo, çevrimdışı öncelikli okul öncesi eğitim uygulamasının kaynak iskeletini ve içerik kataloğunu barındırır.

## Ürün ilkeleri
- İlk açılış ve temel eğitim deneyimi internet bağlantısı istemez.
- Çocuk profilleri ve ilerleme cihazda yerel olarak saklanır.
- Reklam, serbest internet tarayıcısı ve çocuk modunda harici satın alma bağlantısı bulunmaz.
- Ebeveyn alanı PIN ile korunur; mikrofon ve bulut yedekleme isteğe bağlı ve ebeveyn onaylıdır.
- Hatalı cevaplarda ceza verilmez; ipucu ve tekrar deneme sunulur.
- Gelişim raporları eğitim etkinliği performansını gösterir; tıbbi/psikolojik tanı üretmez.
- Android TV kumandası (D-pad/OK/Back) ve dokunmatik ekran birlikte desteklenir.

## Eğitim dünyaları
1. Konuşma ve dil gelişimi
2. Tuvalet ve özbakım
3. Hayvanları tanıma
4. Meslekleri tanıma
5. Renkler ve şekiller
6. Matematik ve sayılar
7. Zekâ ve mantık
8. Resim ve sanat
9. Müzik ve ritim
10. İngilizce
11. Bilim ve uzay
12. Sağlıklı yaşam ve beslenme
13. Duygusal ve sosyal gelişim
14. Okula hazırlık
15. Masallar ve değerler
16. Trafik ve güvenlik
17. Çevre ve doğa
18. Motor beceriler
19. Aile ve günlük yaşam
20. Kitap ve okuma kültürü

## Depo yapısı
- `Documentation/`: ürün gereksinimleri, çevrimdışı mimari ve kalite kontrol listeleri
- `Content/`: modül kataloğu ve etkinlik şeması
- `Unity/Assets/Scripts/`: Unity C# başlangıç kodları
- `.github/workflows/`: içerik JSON doğrulaması

## İçerik sayısı
Katalogda 20 öğrenme dünyası ve 1.000 adet metin tabanlı etkinlik taslağı (her dünyada 50) ile 20 örnek etkinlik kaydı bulunur. Bu kayıtlar içerik taslaklarıdır; görsel/ses varlıkları, yaşa göre pedagojik gözden geçirme ve gerçek oyun içi uygulama tamamlanmadan 1.000 oynanabilir etkinlik olarak sunulmaz.

## Unity projesini çalıştırma
Bu depo henüz Unity Editor'de açılıp test edilmiş tam bir ürün veya derlenmiş APK değildir. Unity proje başlangıç dosyaları, sahne üretici aracı ve prototip oyun denetleyicileri eklenmiştir. Unity Hub'da LTS Unity sürümü ve Android Build Support (SDK/NDK/OpenJDK) kurulduktan sonra `Unity/` klasörüne Unity proje yapılandırması eklenecek ve Android APK derlemesi yapılacaktır. Gerçek cihaz testleri tamamlanmadan performans veya APK çalışırlığı garanti edilmez.

## Çevrimdışı mimari
Zorunlu eğitim metinleri, görseller, sesler ve modeller uygulama paketinde bulunmalıdır. Ağ erişimi yalnızca ebeveynin başlattığı güncelleme/yedekleme işlemlerinde kullanılmalıdır. Güncelleme yarıda kesilirse mevcut içerik korunmalı; veri şeması sürümlenmeli ve geri alma desteklenmelidir.

## Lisans ve içerik
Üçüncü taraf görsel, ses, model ve metinler lisans kontrolünden geçirilmeden ürüne eklenmemelidir. Çocuklara yönelik tüm içerikler yaş uygunluğu ve güvenlik açısından gözden geçirilmelidir.

## İlk prototip aşaması
Unity Editor'de `Emir Ali/Build First Discovery World Scene` menüsü çalıştırılarak 20 adalı ilk sahne oluşturulabilir. Bu sahne geçici primitive şekiller ve kapsül karakter kullanır. Nihai Emir Ali 3D modeli, animasyonlar, özgün ses kayıtları, ebeveyn PIN akışı, SQLite entegrasyonu ve Android TV cihaz testleri sonraki geliştirme işleridir.
