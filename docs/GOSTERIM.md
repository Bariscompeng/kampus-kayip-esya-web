# 2. Gösterim — 23 Aralık 2026

Barış sunar, Şeyma ekranı kullanır. Süre ~10 dakika.

## Gösterimden önce

- [ ] `main` temiz klonla README'deki adımlarla derleniyor ve açılıyor
- [ ] `dotnet ef database update` (son migration `Reports`)
- [ ] Demo verisi bugünün tarihleriyle yeniden kuruldu: `dotnet run --launch-profile ag -- --DemoData:Seed=true --DemoData:Reset=true`
- [ ] Üç pencere açık ve giriş yapılmış:
  - **Profil 1:** Ayşe (`ayse.yilmaz@ogrenci.ankara.edu.tr`)
  - **Profil 2:** Mehmet (`mehmet.kaya@ogrenci.ankara.edu.tr`)
  - **InPrivate:** Görevli (`gorevli@ankara.edu.tr`), 6. adımda Admin'e geçilir
- [ ] Onay kuyruğunda 3 ilan, Şikâyetler'de 2 bekleyen şikâyet, büroda "Siyah katlanır şemsiye" **Teslime hazır** görünüyor
- [ ] README açık (mimari şema), Swagger açık: http://localhost:5227/swagger
- [ ] iPhone ve laptop aynı Wi-Fi'da; uygulama `ag` profiliyle çalışıyor, Flutter uygulamasında adres `http://<laptop-IP>:5080`
- [ ] İnternet kapalıyken sayfalar düzgün açılıyor (CDN yok)
- [ ] Laptop şarjı, HDMI/USB-C adaptörü, yedek video

## Akış

1. **Mimari şema (1 dk)**: README → Mimari şema. Tek proje, MVC + API + SignalR aynı servisleri kullanır; web çerezle, iOS JWT ile girer; e-posta ve arşivleme arka plan işçilerinde.
2. **Eşleşme ve bildirim (1,5 dk)**
   - Profil 2 (Mehmet): Profilim → İlanlarım'da "Mavi çelik su matarası" kayıp ilanı var.
   - Profil 1 (Ayşe): **İlan aç** → Buldum, başlık "Mavi su matarası", kategori Diğer, konum Kütüphane, bugünün tarihi, doğrulama sorusu "Çıkartmada ne resmi var?" → "Onay bekliyor".
   - InPrivate (Görevli): Onay kuyruğu → **Onayla**.
   - Profil 2: zil sallanır, "ilanınıza benzeyen bulundu ilanı yayına girdi" bildirimi. İlan detayında "Benzer ilanlar".
3. **"Bu benim" ve anlık sohbet (2 dk)**
   - Profil 2: Mavi su matarası → **Bu benim** → cevap "Dağ" → gönder.
   - Profil 1: zil → Gelen talepler → **Onayla**.
   - İki pencerede Mesajlar → aynı sohbet; iki taraftan birer mesaj, sayfa yenilenmeden karşıda görünür. Telefon ve e-posta hiçbir yerde görünmez.
   - Hazır örnek: Zeynep ile Mehmet'in "Beyaz kablosuz kulaklık kutusu" sohbeti.
4. **Büro ve teslim (1,5 dk)**
   - InPrivate (Görevli): Büro envanteri → özet kutuları → "Siyah katlanır şemsiye" **Teslim et**.
   - Teslim alanın adı ve öğrenci numarası görünür, **kimliği kontrol ettim** işaretlenir, not → kaydet.
   - İlan "Teslim edildi"; Teslim kayıtları sayfasında en üstte.
5. **Şikâyet (1 dk)**
   - Profil 1: herhangi bir ilan → "Bu ilanı şikâyet et" formunu göster.
   - InPrivate: Şikâyetler → "İkinci el ders kitapları uygun fiyata" (2 şikâyet) → **İlanı kaldır** → ilan listeden çıkar, şikâyet edenlere bildirim.
6. **Admin (2 dk)**: InPrivate'te çıkış → `admin@ankara.edu.tr` ile giriş → Yönetim.
   - **Kullanıcılar:** arama, rol filtresi; Can'ı Görevli yap → geri Öğrenci. Pasifleştir penceresini göster (iptal).
   - **İstatistikler:** özet kutuları, haftalık kayıp/bulundu grafiği (üzerine gelince değer), "Tablo olarak göster".
   - **Arşivleme:** önizleme; 30 günü geçen ilan yok, gün sayısı 5 yapılınca etkilenecek ilanlar görünür (çalıştırmadan geri al).
7. **Swagger ve iPhone (1 dk)**
   - Swagger: `POST /api/auth/login` → token → **Authorize** → `GET /api/items`.
   - iPhone'dan Mehmet ile ilan aç → InPrivate'te Admin onay kuyruğunda görür, onaylar → web'de listede.

## Bir şey ters giderse

- Bildirim ya da mesaj anlık düşmezse sayfayı yenileyin; veri veritabanına yazılmıştır.
- iPhone bağlanamazsa 7. adımı Swagger'dan `POST /api/items` ile gösterin (aynı uç).
- Veri karıştıysa uygulamayı kapatıp `--DemoData:Seed=true --DemoData:Reset=true` ile yeniden açın (~10 sn).
- Hiçbiri olmazsa yedek videoyu açın.

---

# 1. Gösterim — 18 Kasım 2026

Şeyma sunar, Barış ekranı kullanır. Süre ~5 dakika.

## Gösterimden önce

- [ ] `main` temiz klonla README'deki adımlarla derleniyor ve açılıyor
- [ ] user-secrets girildi: bağlantı dizesi, `Jwt:Key`, `Seed:Admin:Password`, `Seed:Gorevli:Password`, `DemoData:Password`
- [ ] Veritabanı güncel: `dotnet ef database update` (son migration `ItemRejectionReason`)
- [ ] Demo verisi yüklendi: `dotnet run --launch-profile http -- --DemoData:Seed=true` (README → Demo verisi)
- [ ] Kayıt adımında kullanılacak e-posta daha önce kayıtlı değil (ör. `gosterim1@ogrenci.ankara.edu.tr`)
- [ ] İki tarayıcı profili açık: **Öğrenci** (demo hesabı) ve **Görevli** (`gorevli@ankara.edu.tr`)
- [ ] İnternet kapalıyken sayfalar düzgün açılıyor (CSS/JS `wwwroot/lib`'de, CDN yok)
- [ ] Swagger açılıyor: http://localhost:5227/swagger
- [ ] Telefonda (ya da tarayıcının mobil görünümünde, 375 px) giriş, kayıt, ilanlar ve onay kuyruğu sayfalarına bakıldı
- [ ] Laptop şarjı, HDMI/USB-C adaptörü
- [ ] Yedek video hazır

## Akış

1. **Kayıt ve giriş**
   - `deneme@gmail.com` ile kayıt → "Yalnızca okul e-postasıyla kayıt olabilirsiniz" hatası.
   - Okul e-postasıyla kayıt → otomatik giriş.
2. **Fotoğraflı "Buldum" ilanı**
   - İlan Aç → tür "Buldum", doğrulama sorusu, 1–2 fotoğraf.
   - Detay sayfasında "Onay bekliyor" uyarısı. İlan listede henüz görünmez.
3. **Görevli: onay kuyruğu**
   - Görevli profilinde menüdeki sarı rozet → Onay Kuyruğu.
   - Yeni ilanı **Onayla**.
   - Demo verisindeki bekleyen ilanlardan birini sebep yazarak **Reddet**.
   - Öğrenci profilinde Profilim → Kapanmış: ret sebebi görünür.
4. **Arama, filtre, sayfalama**
   - İlanlar → metin araması ("cüzdan").
   - Tür, kategori ve bina filtreleri; adres çubuğunda filtreler görünür.
   - Sayfa 2'ye geçince filtreler korunur.
5. **Swagger**
   - `POST /api/auth/login` → token → **Authorize**.
   - `GET /api/items` (filtreli), `POST /api/items` → 201 `Pending`, `PUT`, `DELETE`.
6. **Mobil görünüm**
   - Tarayıcıyı daraltın ya da telefondan açın.
   - İlanlar sayfasında filtre paneli düğmeyle açılır; Profilim sekmeleri ve onay kuyruğu tek sütun.

## Hafta 4 videosu (Şeyma çeker, ≥ 5 dk)

Görevli girişi → onay kuyruğu → onay/ret → öğrencinin ilanlarında durum değişimi → düzenle/sil/teslim edildi → mobil görünüm. Dosya adı: `Hafta04_KampusKayipEsya.mp4`, Pazar 23:59'a kadar Drive'a.
