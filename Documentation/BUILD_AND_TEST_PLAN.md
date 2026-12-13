# Android derleme ve test planı

## Kaynak kapsamı
- Unity 2022.3.62f1, Android ARM64/IL2CPP.
- Otomatik oluşturulan 20 adalı sahne ve prosedürel Emir Ali avatarı.
- 20 modülde 1.000 cevap anahtarlı çevrimdışı çoktan seçmeli etkinlik.
- 200 ayrı konu sorusu; her soru beş etkinlik varyantında kullanılır.
- Profil bazlı yerel kayıt, ebeveyn PIN'i ve sistem TTS.

## GitHub Actions APK derlemesi
1. GitHub deposunda Actions → **Build Android APK**.
2. **Run workflow** seç.
3. Önceden yapılandırılmış Unity secret'ları kullanılmalıdır.
4. Derleme öncesi 20 modül, 1.000 etkinlik, 200 ayrı soru, üç seçenek ve geçerli cevap anahtarını doğrular.
5. Unity sahneyi üretir, Android ARM64 APK oluşturur ve artifact yükler.

Kaynak commit'leri APK derlemesi başlatmaz; son derleme açıkça istenince çalıştırılır.

## Gerçek cihaz kabul testleri
- Uçak modunda açılış, 20 ada ve etkinlik kataloğu.
- Her adada tüm yaşa uygun etkinlikler, doğru/yanlış cevap, ipucu ve sonraki etkinlik.
- Uygulama kapatılıp açıldığında profil ve ilerlemenin korunması.
- 8'e kadar çocuk profili, profil değiştirme ve PIN.
- Eski PIN kaydından yeni PIN hash biçimine geçiş.
- Türkçe sistem TTS varsa sesli yönerge; yoksa ekranda metin.
- Android TV D-pad, OK, odak görünürlüğü ve Back.
- Telefon, tablet ve Android TV'de çözünürlük, performans ve erişilebilirlik.

## Teslim sınırı
GitHub Actions'ın başarılı olması yalnızca APK'nın derlendiğini doğrular. Cihaz üzerinde gerçek testler yapılmadan kullanıcı cihazlarında sorunsuz çalıştığı iddia edilmez. Ayrı eşleştirme, hafıza, yapboz, labirent, çizim, ritim ve sürükle-bırak mekanikleri sonraki sürüm geliştirmesidir.
