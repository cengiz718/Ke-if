# Çevrimdışı öncelikli mimari

## Çalışma ilkesi
Uygulama açılışı, 20 ada seçimi, 1.000 cevap anahtarlı çoktan seçmeli etkinlik, ebeveyn paneli, çocuk profilleri ve ilerleme için ağ bağlantısı istemez. 20 modül JSON dosyası derleme sırasında APK içindeki Resources kataloglarına kopyalanır.

## Etkinlik içeriği
Her modülde 50 kayıt vardır. 10 konu başlığı için 5 varyant hazırlanır; toplam 200 farklı konu sorusu ve 1.000 cevap anahtarlı etkinlik kaydı bulunur. Her kayıt soru metni, üç cevap, doğru cevap indeksi ve ipucu taşır. Mevcut oyun motoru tümünü çoktan seçmeli biçimde oynatır. Oyun türü etiketleri ayrı mekaniklerin tamamlandığı anlamına gelmez.

## Yerel veri
- Çocuk profili indeksi: `Application.persistentDataPath/profiles/index.json`.
- Etkinlik ilerlemesi: profile özel JSON dosyası.
- Yazma: geçici dosya, yedek ve geri yükleme.
- Aktif profil kimliği PlayerPrefs'te tutulur.
- En fazla 8 profil; yaş 3–7.
- Yıldızlar aynı etkinlik için ikinci kez artırılmaz.

## Ebeveyn PIN'i
PIN düz metin saklanmaz. Rastgele salt ve PBKDF2-SHA256 (100.000 iterasyon) ile hash saklanır. Eski prototipteki PBKDF2-SHA1 ve salt+SHA256 kayıtları başarılı doğrulamada yeni biçime yükseltilir. Beş hatalı denemeden sonra oturum içinde 30 saniye bekleme uygulanır.

## Ses
Android cihazda kurulu sistem TextToSpeech motoru üzerinden Türkçe seslendirme denenir. Türkçe ses paketi yoksa yönerge metni görünür kalır. Profesyonel önceden kaydedilmiş ses varlıkları henüz pakete eklenmemiştir.
