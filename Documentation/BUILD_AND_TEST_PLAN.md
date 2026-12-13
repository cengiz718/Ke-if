# Android derleme ve test planı

## Mevcut kaynak durumu

- Unity 2022.3.62f1 proje yapılandırması ve Android ARM64/IL2CPP ayarları.
- Otomatik üretilen 20 adalı sahne; örnek etkinlik paneli; ebeveyn PIN paneli.
- 20 modüle dağıtılmış 1.000 metin taslağı, ayrıca 20 cevap anahtarlı örnek mini oyun.
- Profil bazlı yerel kayıt ve Android sistem TTS entegrasyonu.
- Android TV için D-pad gezinmesi ve odak çerçevesi.

## GitHub Actions APK derlemesi

1. GitHub deposunu aç: Actions → **Build Android APK**.
2. **Run workflow** seç.
3. Unity lisans secret'ları mevcut olmalıdır: `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`.
4. Derleme öncesinde `AndroidBuildCommand` Content klasörünü Unity Resources'a kopyalar.
5. Her modül dosyasının 50 kayıt içerdiği, toplam 1.000 benzersiz kayıt bulunduğu, tüm kayıtların çevrimdışı işaretli ve yaş aralığının geçerli olduğu doğrulanır.
6. Unity sahneyi üretir, Android ARM64 APK oluşturur ve artifact yükler.

Kaynak kod commit'leri artık otomatik APK derlemesi başlatmaz; son derleme yalnızca açıkça istendiğinde çalıştırılır.

## Gerçek cihaz kabul testleri

- Uçak modunda açılış, 20 ada ve 20 örnek mini oyunun çalışması.
- Doğru/yanlış cevap, ipucu, yönerge tekrarı ve yıldız davranışı.
- Uygulama kapatılıp açıldığında profil ve ilerlemenin korunması.
- En fazla 8 çocuk profili oluşturma ve profil değiştirme.
- Ebeveyn PIN'i oluşturma, doğrulama ve hatalı deneme kilidi.
- Android cihazında Türkçe sistem TTS varsa sesli yönerge; yoksa ekranda metin.
- Android TV D-pad, OK, odak görünürlüğü ve Back.
- Küçük ekran, yatay yön, güvenli alan ve dokunma hedefleri.
- En az bir telefon, tablet ve Android TV cihazında test.

## Teslim şartı

GitHub Actions'ın başarılı olması yalnızca APK'nın derlendiğini doğrular. Uygulamanın kullanıcı cihazında sorunsuz çalıştığı, gerçek cihaz testleri yapılmadan iddia edilmez.
