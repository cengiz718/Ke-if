# İlk 3D prototip sahnesi

1. Unity Hub ile `Unity/` klasörünü açın.
2. Unity Editor açıldığında derleme tamamlanana kadar bekleyin.
3. Menüden **Emir Ali → Build First Discovery World Scene** komutunu çalıştırın.
4. Araç, `Assets/Scenes/DiscoveryWorld.unity` sahnesini ve geçici materyalleri oluşturur.
5. Sahne; 20 eğitim adası, geçici Emir Ali kapsül karakteri, ada seçim paneli ve durum metni içerir.

## Önemli
Bu sahne bir oynanabilirlik iskeletidir; nihai 3D karakter modeli, profesyonel animasyon, özgün ses, ada dekorları ve her etkinliğin kendine özgü oyun sahnesi henüz eklenmemiştir. Geçici primitive nesneler nihai sanat varlığı olarak kabul edilmemelidir.

## İlk örnek oyun
`ActivityGameController` bileşeni üç veya daha fazla seçenekli temel etkinliklerde kullanılabilir. Inspector üzerinden başlık, yönerge, seçenekler, doğru seçenek, butonlar ve uygulama içine eklenmiş ses klipleri atanır. Ses klibi yoksa metin yönergesi görünür; ağdan ses indirilmez.
