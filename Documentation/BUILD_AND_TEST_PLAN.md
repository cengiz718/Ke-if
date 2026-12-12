# Android derleme ve test planı

## Şu anki durum
Depoda Unity proje yapılandırma başlangıcı, C# model/repository kodları ve içerik kataloğu bulunur. Henüz Unity Editor ile açılıp derlenmiş bir proje, tamamlanmış 3D sahne veya doğrulanmış APK yoktur.

## Editör kurulumu
1. Unity Hub üzerinden Unity 2022.3 LTS uyumlu sürümü kur.
2. Android Build Support, Android SDK & NDK Tools ve OpenJDK modüllerini ekle.
3. Bu depodaki `Unity/` klasörünü projeye aç.
4. Unity Console'daki paket/derleme hatalarını gider.
5. Android Player Settings içinde package identifier, minimum API, ARM64 ve IL2CPP ayarlarını belirle.
6. Android APK oluştur.

## Kabul testleri
- Uçak modunda uygulama açılır ve profil oluşturulur.
- Profil/ilerleme uygulama kapatılıp açıldıktan sonra korunur.
- Her profilin ilerlemesi birbirinden ayrıdır.
- Tüm temel etkinliklerin yönergesi ve ses yedeği çevrimdışıdır.
- TTS dil paketi yoksa kayıtlı ses veya metin yönergesi gösterilir.
- Android TV'de D-pad, OK ve Back çalışır; odak göstergesi görünürdür.
- Dokunmatik hedefler küçük ekranlarda rahat kullanılabilir.
- Ebeveyn alanı PIN olmadan açılamaz.
- Uygulama kesintili güncellemede mevcut yerel veriyi kaybetmez.
- En az bir düşük donanımlı telefon, bir tablet ve bir Android TV cihazında test edilir.

## APK teslim şartı
APK yalnızca gerçek Unity/Android derlemesi başarılı olduktan, kurulup açıldıktan ve temel testler tamamlandıktan sonra yayımlanmış sayılır. GitHub Actions içerik JSON kontrolü APK derlemesinin yerine geçmez.
