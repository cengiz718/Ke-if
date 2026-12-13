# Emir Ali'nin Keşif Dünyası

**Hazırlayan:** Mehmet Cengiz Akdağ  
**Hedef yaş:** 3–7  
**Platform:** Android telefon, tablet ve Android TV  
**Motor:** Unity 2022.3 LTS, C#

## Uygulama kapsamı

- 20 eğitim adası: dil, özbakım, hayvanlar, meslekler, renkler/şekiller, matematik, mantık, sanat, müzik, İngilizce, bilim/uzay, sağlık, sosyal-duygusal gelişim, okul hazırlığı, masallar/değerler, trafik, çevre, motor beceriler, aile ve okuma.
- 1.000 çevrimdışı etkinlik kaydı: her kayıtta soru, üç cevap seçeneği, doğru cevap anahtarı, ipucu ve yaş/zorluk bilgisi.
- 200 konu sorusu; her konu beş etkinlik varyantıyla sunulur.
- Çoktan seçmeli etkinlik motoru; doğru/yanlış geri bildirimi, ipucu, yönerge tekrarı, sonraki etkinlik ve profil bazlı yıldız/ilerleme kaydı.
- `memory` etiketli etkinliklerde çevrimdışı yazı-kartı hafıza modu: seçenekler kısa süre gösterilir, kapatılır ve çocuk hatırladığı doğru kartı seçer.
- Yaş profiline göre zorluk kapısı: kolay etkinlikler daha küçük yaşta, daha zor etkinlikler daha büyük yaşta açılır.
- En fazla 8 çocuk profili; ebeveyn PIN'i ve yerel profil yönetimi.
- PIN saklama PBKDF2-SHA256; eski prototip PIN kayıtları başarılı girişte otomatik yükseltilir.
- Android sistem Türkçe TTS denenir; ses paketi yoksa soru ve yönerge ekranda kalır.
- Android TV D-pad/OK gezinmesi ve görünür odak çerçevesi.
- Açılış ve temel oyun akışı internet istemez; içerik JSON dosyaları APK içine alınır.

## Oyun türleri hakkında doğru kapsam

Katalogdaki 1.000 kayıt ortak soru/cevap veri modelini kullanır. `memory` etiketli kayıtlar artık seçenekleri gösterip kapatan kısa süreli yazı-kartı hatırlama akışını çalıştırır. `matching`, `sorting`, `puzzle`, `maze`, `drawing`, `rhythm` ve diğer etiketlerin ayrı etkileşim mekaniği henüz tamamlanmamıştır; bu etiketler tek başına gerçek sürükle-bırak, çizim tuvali, yapboz veya ritim oyunu anlamına gelmez. Bu kapsam farkı açıkça belgelenir.

## Depo yapısı

- `Content/`: 20 modül, 1.000 cevap anahtarlı etkinlik ve JSON şeması
- `Documentation/`: ürün gereksinimleri, çevrimdışı mimari, kurulum ve test planı
- `Unity/Assets/Scripts/`: profiller, ilerleme, ebeveyn PIN'i, seslendirme, katalog ve oyun mantığı
- `Unity/Assets/Editor/`: sahne üretimi ve Android derleme öncesi içerik doğrulama
- `.github/workflows/android-apk.yml`: elle başlatılan Android APK derlemesi
- `.github/workflows/content-validation.yml`: içerik doğrulama

## APK derleme

GitHub deposunda Actions → **Build Android APK** → **Run workflow** ile son kaynak kodu derlenir. Gerekli Unity lisans secret'ları önceden yapılandırılmıştır. Derleme, 20 modülün her birinde 50 kayıt; toplam 1.000 benzersiz kayıt; 200 farklı konu sorusu; üç farklı seçenek ve geçerli cevap anahtarı olduğunu doğrulamadan başlamaz.

Başarılı derlemede `Emir-Ali-Kesif-Dunyasi-APK` artifact'i yayımlanır.

## Yayın öncesi tamamlanacak

- Ayrı oyun mekaniği uygulamaları: gerçek eşleştirme, hafıza kartları, yapboz, labirent, çizim, sürükle-bırak, ritim ve simülasyon.
- Nihai profesyonel Emir Ali 3D karakter modeli, iskelet/animasyon, ada çevreleri ve lisanslı görsel/ses varlıkları. Mevcut avatar prosedürel geometridir.
- Profesyonel Türkçe ses kayıtları; mevcut seslendirme cihazın sistem TTS özelliğine bağlıdır.
- Pedagojik uzman incelemesi, gerçek cihaz testleri ve performans/erişilebilirlik kabul testleri.

GitHub Actions'ın başarılı olması APK'nın derlendiğini doğrular; telefon, tablet ve Android TV üzerinde sorunsuz çalıştığını tek başına kanıtlamaz.
