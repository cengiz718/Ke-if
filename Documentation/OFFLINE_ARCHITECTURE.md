# Çevrimdışı öncelikli mimari

## Uygulama ilkesi
Açılış, profil seçimi, harita, etkinlik oynatma, ses, ödül ve raporlama için ağ isteği yapılmaz. Ağ bağlantısı yokluğu hata değildir.

## Yerel veri
Başlangıç iskeleti JSON tabanlı yerel kayıt kullanır. Üretim sürümünde SQLite katmanına geçiş ve sürümlü migration uygulanmalıdır. Profil ve ilerleme profiller arasında ayrılmalıdır. Yazma işlemleri atomik olmalı; önce geçici dosyaya yazılıp doğrulandıktan sonra ana kayıtla değiştirilmelidir.

## Varlıklar
Zorunlu ses, metin, model, animasyon ve görseller uygulama paketinde yer alır. Uygulama ilk açılışta zorunlu varlık indirmez. İsteğe bağlı güncellemeler imzalı manifest ve sürüm kontrolü kullanır; indirme tamamlanmadan etkin içerik değiştirilmez.

## Ses
Önceden kaydedilmiş Türkçe/İngilizce sesler birincil çevrimdışı kaynaktır. Android yerel TTS ikincil seçenektir; cihazda uygun dil paketi yoksa kayıtlı ses veya ekrandaki metin yönergesi kullanılır.

## Veri koruma
Mikrofon kapalı başlar. Ses kaydı varsayılan olarak tutulmaz. Bulut senkronizasyonu ancak ebeveyn izniyle yapılır. Çocuk modunda serbest web erişimi bulunmaz.

## Kurtarma
Otomatik kayıt, kayıt dosyası bütünlük kontrolü, önceki sağlam kayda geri dönüş ve uygulama güncellemesinden sonra veri migration testleri yapılmalıdır.
