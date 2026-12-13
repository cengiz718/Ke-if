# Ürün gereksinimleri

## Hedef kullanıcı ve platform
- 3–7 yaş çocuklar; ebeveyn/öğretmen gözetimi.
- Android telefon, tablet ve Android TV.
- Çocuk profili yaşı 3–7; etkinlikler zorluk düzeyine göre filtrelenir.

## 20 öğrenme dünyası
Dil gelişimi; özbakım; hayvanlar; meslekler; renkler ve şekiller; matematik; zekâ ve mantık; sanat; müzik; İngilizce; bilim ve uzay; sağlıklı yaşam; sosyal-duygusal gelişim; okula hazırlık; masallar ve değerler; trafik ve güvenlik; çevre ve doğa; motor beceriler; aile ve günlük yaşam; kitap ve okuma kültürü.

## Etkinlik veri modeli
Her etkinlik benzersiz kimlik, modül, yaş aralığı, başlık, öğrenme amacı, yönerge, oyun türü etiketi, zorluk, çevrimdışı durumu, soru metni, üç seçenek, doğru cevap indeksi, ipucu ve olumlu geri bildirim taşır. Derleme öncesi bu alanlar doğrulanır.

## Oyun motoru - mevcut uygulama
- 1.000 çevrimdışı etkinlik kaydı: 200 konu sorusu, her biri beş etkinlik varyantı.
- Tüm kayıtlar ortak çoktan seçmeli etkileşim motoruyla oynatılır.
- Doğru/yanlış geri bildirimi, ipucu, sesli yönerge tekrarı ve sonraki etkinlik.
- Yaş ve zorluk filtresi; profil başına yıldız ve tamamlanma kaydı.
- Katalogdaki 11 oyun türü etiketi henüz 11 ayrı oyun mekaniği anlamına gelmez. Hafıza, yapboz, labirent, çizim, ritim, sürükle-bırak ve simülasyon için ayrı kontrol/etkileşim sistemleri sonraki geliştirme kapsamıdır.

## Ebeveyn ve çocuk güvenliği
- Ebeveyn paneli PIN korumalı.
- PIN düz metin tutulmaz; PBKDF2-SHA256 ve rastgele salt kullanılır.
- Mikrofon varsayılan kapalı; ham ses kaydı yoktur.
- Uygulama açılışı, etkinlikler ve ilerleme çevrimdışıdır.
- Reklam ve çocuk modunda harici satın alma yoktur.
- Profil adı takma ad olabilir; kişisel veri minimizasyonu.

## Erişilebilirlik ve Android TV
Büyük dokunma alanları, yüksek kontrast, sesli yönergeyi tekrar, ekranda metin, görünür odak göstergesi, D-pad/OK ve Back desteği. Cihaz testleri yayın öncesi gereklidir.

## Mevcut görsel/ses durumu
Emir Ali avatarı sahne oluşturucu tarafından temel geometrilerle prosedürel üretilir ve basit bekleme hareketi vardır. Profesyonel model/rig/animasyon değildir. Türkçe seslendirme Android sistem TTS'ine bağlıdır; profesyonel kayıtlar henüz eklenmemiştir.

## Yayın öncesi işler
Ayrı oyun türü mekanikleri, profesyonel 3D sanat ve ses varlıkları, uzman pedagojik inceleme, PIN değiştirme/kurtarma, ebeveyn raporları ve gerçek telefon/tablet/Android TV testleri.
