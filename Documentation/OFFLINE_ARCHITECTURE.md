# Çevrimdışı öncelikli mimari

## Çalışma ilkesi

Uygulama açılışı, ada seçimi, 20 örnek mini oyun, ebeveyn paneli, çocuk profilleri ve ilerleme için ağ bağlantısı istemez. 20 modülün 1.000 metin taslağı APK içindeki Resources kataloglarına derleme sırasında kopyalanır.

## Yerel veri

- Çocuk profili indeksi: `Application.persistentDataPath/profiles/index.json`.
- Etkinlik ilerlemesi: profile özel JSON dosyası.
- Yazma: geçici dosyaya yazma, önceki dosyayı yedekleme, geri yükleme.
- Aktif profil kimliği PlayerPrefs'te tutulur.
- En fazla 8 profil desteklenir; 3–7 yaş aralığı kontrol edilir.
- Yıldızlar aynı etkinlik için ikinci kez artırılmaz.

Bu sürümde SQLite yerine sürümlü JSON kayıt sistemi kullanılır. Üretim öncesi veri göçü ve daha kapsamlı bozulma testleri gerekir.

## Ses

Android cihazda kurulu sistem TextToSpeech motoru üzerinden Türkçe seslendirme denenir. Türkçe ses paketi yoksa yönerge metni görünür kalır. Profesyonel, önceden kaydedilmiş ses varlıkları henüz pakete eklenmemiştir.

## Ebeveyn güvenliği

PIN düz metin saklanmaz; rastgele salt ve PBKDF2 türetilmiş hash saklanır. PIN 4–8 rakamdır. Beş hatalı denemeden sonra oturum içinde 30 saniye bekleme uygulanır. PIN kurtarma/değiştirme ve gelişmiş ebeveyn raporları sonraki sürüm gereksinimidir.

## İçerik

20 modüldeki 1.000 metin taslağı çevrimdışı katalogda bulunur. Cevap anahtarı ve varlık bağları olmayan taslaklar oynanabilir etkinlik olarak gösterilmez. İlk oynanabilir kapsam 20 el yazımı mini oyundur.
