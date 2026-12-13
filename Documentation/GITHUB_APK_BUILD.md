# GitHub Actions ile Android APK üretimi

Depoda Android APK için manuel GitHub Actions iş akışı bulunur: **Build Android APK**. Kod commit'leri otomatik APK derlemesi başlatmaz.

## Ön koşul
GitHub deposunda Settings → Secrets and variables → Actions bölümünde Unity için şu secret'lar bulunmalıdır:
- `UNITY_LICENSE`
- `UNITY_EMAIL`
- `UNITY_PASSWORD`

Secret içerikleri herkese açık dosyaya veya sohbete yazılmamalıdır. Bu depoda secret'lar daha önce yapılandırılmıştır; değerleri yeniden paylaşmayın.

## Derleme
1. GitHub deposunda Actions sekmesini aç.
2. **Build Android APK** iş akışını seç.
3. **Run workflow** ile manuel derlemeyi başlat.
4. İş akışı başarılı olursa run sayfasındaki Artifacts bölümünden `Emir-Ali-Kesif-Dunyasi-APK` dosyasını indir.

## Derleme öncesi kontroller
- 20 eğitim modülü, her birinde 50 etkinlik.
- Toplam 1.000 benzersiz çevrimdışı quiz kaydı.
- 200 farklı konu sorusu; her konu beş varyantta.
- Her kayıtta üç seçenek, geçerli cevap anahtarı ve ipucu.
- 3–7 yaş aralığı ve zorluk seviyesi.
- 20 modülün Resources klasörüne kopyalanması.

## Sınırlamalar
- Önceki başarısız APK denemesi, eski sahne oluşturucu kodundaki EventSystem odağı hatasından kaynaklanıyordu; güncel ana dalda başlangıç odağı EventSystem bileşenine güvenli şekilde atanır.
- Başarılı derleme yalnızca APK'nın üretildiğini doğrular.
- Android'in mevcut uygulamanın üzerine kurulum yapabilmesi için yeni APK'nın imza sertifikası önceki APK ile aynı olmalıdır. Kalıcı Android keystore secret'ları eklenmeden sürümler arası imza sürekliliği garanti edilmez; imza uyuşmazlığında eski uygulamayı kaldırmak gerekir. Ticari dağıtım öncesi kalıcı keystore yapılandırılmalıdır.
- İlk APK gerçek Android telefon/tablet/TV cihazlarında açılış, yönlendirme, ses, çevrimdışı çalışma ve kumanda testlerinden geçirilmelidir.
- Emir Ali avatarı şu anda prosedürel geometridir; profesyonel model/rig/animasyon değildir.
- 1.000 kayıt ortak çoktan seçmeli motorla oynatılır. Katalogdaki tüm oyun türleri için ayrı mekanikler henüz tamamlanmamıştır.
