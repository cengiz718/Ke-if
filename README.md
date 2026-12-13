# Emir Ali'nin Keşif Dünyası

**Hazırlayan:** Mehmet Cengiz Akdağ  
**Hedef yaş:** 3–7  
**Platform:** Android telefon, tablet ve Android TV  
**Motor:** Unity 2022.3 LTS, C#

## Uygulamanın mevcut kapsamı

Bu depo artık Unity ile Android APK üretebilen, çevrimdışı çalışan bir eğitim prototipi içerir.

- 20 eğitim adası ve büyük dokunma alanlı seçim arayüzü.
- Her eğitim dünyası için birer özgün, cevap anahtarlı ve oynanabilir örnek mini etkinlik (toplam 20).
- Yanlış cevapta ceza vermeyen tekrar deneme ve ipucu akışı.
- Doğru cevapta yıldız kazanımı ve cihazda profil bazlı ilerleme kaydı.
- En fazla 8 çocuk profili; yaş 3–7, profil değiştirme.
- Ebeveyn alanında ilk kullanım PIN oluşturma, sonraki girişlerde PIN doğrulama ve 5 hatalı denemede geçici kilit.
- Android TV D-pad/OK gezinmesi, görünür odak çerçevesi ve Back/Escape desteği.
- Android sistem Türkçe metin okuma (TTS) denenir; ses yoksa yönerge ekranda kalır.
- 20 modüldeki 1.000 içerik kaydı APK'ya çevrimdışı JSON olarak eklenir ve derleme öncesinde doğrulanır.

## İçerik hakkında doğru durum

20 modülde 1.000 metin tabanlı etkinlik taslağı bulunur. Bu kayıtlar henüz ayrı cevap anahtarlarına, görsel/ses varlıklarına ve kendilerine özgü oyun akışlarına sahip değildir. Bu nedenle 1.000 tam oynanabilir etkinlik olarak sunulmaz. Şu an her modül için 1 gerçek mini oyun örneği olmak üzere 20 oynanabilir örnek vardır.

## Depo yapısı

- `Documentation/`: ürün gereksinimleri, çevrimdışı mimari, kurulum ve test planı
- `Content/`: 20 modül ve 1.000 etkinlik taslağı
- `Unity/Assets/Scripts/`: profiller, ilerleme, ebeveyn PIN'i, seslendirme, katalog ve oyun mantığı
- `Unity/Assets/Editor/`: sahne üretimi ve Android derleme öncesi içerik doğrulama
- `.github/workflows/android-apk.yml`: yalnızca elle başlatılan Android APK derlemesi

## APK derleme

GitHub deposunda Actions → **Build Android APK** → **Run workflow** ile son kaynak kodu derlenir. Gerekli Unity lisans secret'ları daha önce yapılandırılmıştır. Derleme, `Content/` altındaki 20 dosyanın her birinde 50 kayıt ve toplam 1.000 benzersiz çevrimdışı kaydı doğrulamadan başlamaz. Başarılı derlemede `Emir-Ali-Kesif-Dunyasi-APK` artifact'i yayımlanır.

## Bilinen eksikler / yayın öncesi işler

- Nihai Emir Ali 3D karakteri, profesyonel modelleme, animasyonlar ve ada dekorları.
- Profesyonel Türkçe ses kayıtları ve lisanslı ses varlıkları. Sistem TTS cihazın Türkçe ses paketine bağlıdır.
- 1.000 taslağın pedagojik gözden geçirilmesi, gerçek cevap anahtarları ve oyun türüne özgü oynanabilir uygulamaları.
- Ebeveyn alanında gelişmiş kullanım süresi/rapor ekranları ve PIN değiştirme/kurtarma akışı.
- Telefon, tablet ve Android TV üzerinde gerçek cihaz testleri, performans ve erişilebilirlik doğrulaması.

Bu nedenle mevcut APK bir işlevsel prototiptir; tamamlanmış ticari ürün veya 1.000 oyunluk nihai sürüm değildir.
