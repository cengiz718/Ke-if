# GitHub Actions ile Android APK üretimi

Depoda Android APK için manuel GitHub Actions iş akışı bulunur: **Build Android APK**.

## Ön koşul
Unity Editor lisansı gerekir. GitHub deposunda Settings → Secrets and variables → Actions → New repository secret yolundan `UNITY_LICENSE` adlı secret oluşturulmalı ve Unity lisans dosyasının içeriği eklenmelidir. Lisans bilgisi herkese açık dosyaya veya sohbete yazılmamalıdır.

## Derleme
1. GitHub deposunda Actions sekmesini aç.
2. **Build Android APK** iş akışını seç.
3. **Run workflow** ile manuel derlemeyi başlat.
4. İş akışı başarılı olursa run sayfasındaki Artifacts bölümünden `Emir-Ali-Kesif-Dunyasi-APK` dosyasını indir.

## Sınırlamalar
- Unity lisans secret'ı olmadan derleme başarısız olur.
- Bu iş akışının eklenmiş olması APK'nın üretildiği anlamına gelmez.
- İlk başarılı derleme sonrası APK gerçek Android telefon/tablet/TV cihazlarında açılış, yönlendirme, ses, çevrimdışı çalışma ve kumanda testlerinden geçirilmelidir.
- İlk sahne geçici prototip geometrisi kullanır; nihai 3D sanat varlıkları değildir.
