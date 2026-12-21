# Kampüs Kayıp Eşya Platformu

Kampüste kaybolan ve bulunan eşyaları tek bir portalda toplayan ve eşyanın sahibine güvenli şekilde ulaşmasını sağlayan web sitesi.

**Ders:** BLM4581 Ağ Tabanlı Teknolojiler ve Uygulamaları · 2026–2027 Güz
**Grup:** KampusKayipEsya · Şeyma Kula (23291513) · Barış Coşkun (23291721)

Drive Linki: https://drive.google.com/drive/folders/1botaqO8Zc2BQyP_QPOsKdVspuexUrHsf?usp=share_link
## Proje özeti

- Öğrenci ve personel okul e-postasıyla kayıt olur, fotoğraflı **"Kaybettim" / "Buldum"** ilanı açar, ilanları kategori, bina ve tarihe göre arar.
- Bulan kişi ilana bir **doğrulama sorusu** ekler; sahibi olduğunu düşünen kişi soruyu cevaplayıp **"Bu benim"** talebi gönderir.
- Talep onaylanınca taraflar **site içinden** anlık mesajlaşır; telefon ve e-posta paylaşılmaz.
- **Görevli** ilanları onaylar, büroya bırakılan eşyaları ve teslimleri kaydeder; **Admin** kullanıcı, rol, kategori ve konumları yönetir, istatistikleri görür.
- Web API'si (Swagger) iOS Development dersindeki Flutter uygulaması tarafından da kullanılır.

## Ekran görüntüleri

| Ana sayfa | İlan detayı ve "Bu benim" |
|---|---|
| ![Ana sayfa](docs/ekranlar/ana-sayfa.png) | ![İlan detayı](docs/ekranlar/ilan-detay.png) |
| **Onaylı talepte anlık sohbet** | **Görevli: büro envanteri** |
| ![Sohbet](docs/ekranlar/sohbet.png) | ![Büro envanteri](docs/ekranlar/buro-envanteri.png) |
| **Admin: istatistikler** | **Telefon görünümü** |
| ![İstatistikler](docs/ekranlar/istatistikler.png) | <img src="docs/ekranlar/mobil.png" alt="Telefon görünümü" width="260"> |

## Teknolojiler

ASP.NET Core MVC (.NET 10) · MS SQL Server · Entity Framework Core (migration) · ASP.NET Core Identity · JWT · SignalR · Swagger · Bootstrap 5 (LibMan ile yerel, CDN yok) · MailKit · xUnit (bellek içi SQLite ile servis testleri)

## Depo yapısı

```
├── src/KampusKayipEsya.Web/   MVC + API projesi
│   ├── Areas/Admin/  Areas/Gorevli/
│   ├── Controllers/  Controllers/Api/
│   ├── Data/                  AppDbContext, SeedData, Migrations/
│   ├── Models/  ViewModels/  Dtos/
│   ├── Services/  Hubs/  BackgroundJobs/  ViewComponents/
│   └── wwwroot/lib/           istemci kütüphaneleri (LibMan, CDN yok)
├── tests/KampusKayipEsya.Tests/  xUnit testleri
├── docs/                      API.md · KARARLAR.md · GOSTERIM.md · swagger.json · ekranlar/
├── global.json                .NET SDK sürümü
└── KampusKayipEsya.slnx
```

## Gereksinimler

- .NET 10 SDK
- SQL Server: Windows'ta LocalDB (Visual Studio ile gelir) · Mac'te Docker
- EF Core aracı: `dotnet tool install --global dotnet-ef`

## Kurulum

Aşağıdaki adımlar temiz bir klasörde sırayla denendi; tüm gizli değerler `dotnet user-secrets` ile girilir, depoda şifre yoktur.

**1. Depoyu klonlayın**

```powershell
git clone https://github.com/Bariscompeng/kampus-kayip-esya-web.git
cd kampus-kayip-esya-web/src/KampusKayipEsya.Web
```

**2. Bağlantı dizesini user-secrets'a girin** (depoya girmez; `appsettings.json`'daki değer boştur)

Windows / LocalDB:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=KampusKayipEsya;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Mac / Docker (`<SIFRE>` en az 8 karakter; büyük/küçük harf, rakam ve sembol):

```bash
docker run -d --name kampus-sql -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='<SIFRE>' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=KampusKayipEsya;User Id=sa;Password=<SIFRE>;TrustServerCertificate=True"
```

**3. Admin ve test görevlisi şifrelerini girin** (uygulama açılışında roller ve bu iki hesap otomatik oluşur; şifre girilmezse hesap atlanır)

```powershell
dotnet user-secrets set "Seed:Admin:Password" "<ADMIN_SIFRESI>"
dotnet user-secrets set "Seed:Gorevli:Password" "<GOREVLI_SIFRESI>"
```

E-posta adresleri `appsettings.json`'da: `admin@ankara.edu.tr`, `gorevli@ankara.edu.tr`. Şifreler en az 8 karakter; büyük/küçük harf, rakam ve sembol içermeli.

**4. JWT imza anahtarını girin** (API için gerekli; en az 32 bayt olmalı, girilmezse uygulama açılmaz)

```powershell
# Windows (PowerShell 5.1 ve 7)
$anahtar = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($anahtar)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($anahtar))
```

```bash
# Mac
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"
```

**5. Veritabanını migration ile oluşturun ve çalıştırın**

```powershell
dotnet build
dotnet ef database update
dotnet run --launch-profile http
```

Tarayıcıda http://localhost:5227 açılır; ana sayfada 7 kategori kartı görünür.

## Test hesapları

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | `admin@ankara.edu.tr` | user-secrets → `Seed:Admin:Password` |
| Görevli | `gorevli@ankara.edu.tr` | user-secrets → `Seed:Gorevli:Password` |
| Öğrenci (demo) | `ayse.yilmaz@ogrenci.ankara.edu.tr` | user-secrets → `DemoData:Password` |
| Öğrenci (demo) | `mehmet.kaya@ogrenci.ankara.edu.tr` | aynı |
| Öğrenci (demo) | `zeynep.demir@ogrenci.ankara.edu.tr` | aynı |
| Öğrenci (demo) | `can.ozturk@ogrenci.ankara.edu.tr` | aynı |

Admin ve görevli hesapları uygulama ilk açıldığında, demo öğrencileri [Demo verisi](#demo-verisi) adımıyla oluşur. Şifreler depoda tutulmaz; gösterimde kullanılan değerler ekipte paylaşılır.

## Swagger ve Web API

- Swagger: http://localhost:5227/swagger (yalnızca `Development`). `POST /api/auth/login` yanıtındaki token'ı **Authorize** düğmesine girin.
- Uçlar ve kurallar için: [docs/API.md](docs/API.md). Şema dosyası: [docs/swagger.json](docs/swagger.json).
- **iPhone'dan bağlanmak için** uygulamayı ağa açık profille çalıştırın; telefon ve bilgisayar aynı Wi-Fi'da olmalı:

```powershell
dotnet run --launch-profile ag
```

  Telefonda `http://<bilgisayarın-IP'si>:5080` kullanılır (Windows: `ipconfig`, Mac: `ipconfig getifaddr en0`). Güvenlik duvarı sorarsa izin verin.

## Mimari şema

```mermaid
flowchart LR
    T["Tarayıcı<br/>Razor sayfaları"] -- "çerez" --> MVC
    T <-- "SignalR /hubs/chat" --> HUB
    F["Flutter iOS uygulaması"] -- "JWT" --> API
    subgraph APP["ASP.NET Core (.NET 10)"]
        MVC["MVC Controller<br/>Areas: Admin, Gorevli"]
        API["Web API /api/*<br/>Swagger"]
        HUB["ChatHub"]
        SVC["Servisler<br/>Item · Claim · Office · Message · Notification<br/>Matching · Report · Archive · Stats · UserAdmin"]
        BG["Arka plan işçileri<br/>ArchiveWorker · EmailWorker"]
        MVC --> SVC
        API --> SVC
        HUB --> SVC
        BG --> SVC
    end
    SVC -- "EF Core" --> DB[("SQL Server")]
    SVC --> FS["wwwroot/uploads<br/>ilan fotoğrafları"]
    BG -- "SMTP (MailKit)" --> MAIL["E-posta sunucusu"]
```

- **Tek proje, katmanlı yapı:** Controller'lar yalnızca isteği karşılar; kurallar servislerde (`Services/`), veri erişimi EF Core `AppDbContext` ile. MVC, API ve SignalR hub aynı servisleri kullanır, kural iki yerde yazılmaz.
- **Kimlik:** Web sayfalarında Identity çerezi, API'de JWT. Rol tabanlı yetki: Öğrenci, Görevli, Admin.
- **Anlık iletişim:** Mesajlar ve bildirimler SignalR ile; bildirim önce veritabanına yazılır, sonra çevrimiçi kullanıcıya iletilir.
- **Arka plan:** E-posta istek içinde gönderilmez (kuyruk + işçi); arşivleme 6 saatte bir çalışır.

## Özellikler

**Roller ve kayıt**

- Kayıt yalnızca `appsettings.json` → `AllowedEmailDomains` listesindeki alan adlarıyla (alt alan adları dahil, ör. `ogrenci.ankara.edu.tr`) yapılır.
- Yeni kayıt otomatik olarak `Ogrenci` rolünü alır. `Gorevli` ve `Admin` rollerini yalnızca admin verir.
- `/Admin` yalnızca `Admin`; `/Gorevli` ise `Gorevli` ve `Admin` rolüne açıktır.

**Yönetim paneli**

- `admin@ankara.edu.tr` ile giriş yapınca menüde **Yönetim** çıkar (`/Admin`). Panel SB Admin şablonuyla, `Views/Shared/_AdminLayout.cshtml`.
- **Kategoriler** (`/Admin/Categories`) ve **Konumlar** (`/Admin/Locations`): ekleme, düzenleme, silme. İlana bağlı bir kategori ya da konum silinemez.
- Koordinatlar isteğe bağlıdır; virgül ya da nokta ile girilebilir (ör. `39,9334`).
- **Kullanıcılar** (`/Admin/Users`): ad, e-posta ya da öğrenci numarasıyla arama; rol (Öğrenci / Görevli / Yönetici) ve durum (aktif / pasif) filtresi. Her satırda rol, kayıt tarihi, ilan ve talep sayısı.
  - **Rol değiştir**: kullanıcının tek rolü olur. Açık oturumu en geç bir dakika içinde yeni rolle yenilenir.
  - **Pasifleştir**: kullanıcı silinmez; ilanları, talepleri ve mesajları durur. Giriş yapamaz, açık oturumu en geç bir dakikada kapanır, API token'ı hemen 401 döner. **Aktifleştir** ile geri açılır.
  - Admin kendi rolünü ve durumunu değiştiremez; son aktif yönetici düşürülemez ya da pasifleştirilemez.
- **İstatistikler** (`/Admin/Stats`): aktif kullanıcı, yayındaki ilan, son 30 günde teslim, ortalama teslim süresi; son 12 haftada açılan kayıp/bulundu ilanları, ilan durumları, talep sonuçları, kategori ve en çok ilan çıkan 5 konum. Grafikler dış kütüphane olmadan HTML/CSS ile çizilir (internetsiz çalışır); üzerine gelince ya da klavyeyle odaklanınca değer görünür, her grafiğin altında **Tablo olarak göster** vardır.

**İlanlar (liste ve arama)**

- Menüden **İlanlar** (`/items`): yayındaki ilanlar 12'şer kart hâlinde, en yeni üstte. Giriş gerekmez.
- Metin araması (başlık ve açıklama), tür, kategori, bina/derslik ve olay tarihi aralığıyla filtrelenir; filtreler adreste durur (ör. `/items?categoryId=2&page=3`), sayfa bağlantıları filtreleri korur.
- Ana sayfadaki arama kutusu ve kategori kartları bu sayfaya gider. Telefonda filtre paneli arama kutusunun yanındaki düğmeyle açılır.

**Görevli paneli (onay kuyruğu)**

- `gorevli@ankara.edu.tr` (ya da admin) ile giriş yapınca menüde **Görevli** çıkar; yanındaki sarı rozet onay bekleyen ilan sayısıdır.
- **Onay Kuyruğu** (`/Gorevli/Approvals`): onay bekleyen ilanlar en eskisi en üstte; sahibin adı, açıklama, fotoğraflar ve doğrulama sorusu görünür.
- **Onayla**: ilan yayına girer. **Reddet**: açılan pencereye sebep yazılır (5–500 karakter); sahibi sebebi ilan detayında ve Profilim → Kapanmış sekmesinde görür, ilanı düzenleyip yeniden gönderebilir.

**İlan açma ve detay**

- Giriş yapan herkes menüden **İlan Aç** (`/Items/Create`) ile "Kaybettim" ya da "Buldum" ilanı açabilir. İlan **Onay bekliyor** durumunda açılır; görevli onaylayınca herkese görünür.
- "Buldum" ilanında doğrulama sorusu zorunludur; soruyu yalnızca ilan sahibi ve görevliler görür.
- Fotoğraf: en fazla 5 adet, her biri en fazla 5 MB, yalnızca JPG/PNG (dosya içeriği de kontrol edilir). İlk fotoğraf kapak olur.
- Fotoğraflar `wwwroot/uploads/items/{ilanId}/` altına Guid adıyla kaydedilir; bu klasör depoya girmez.
- Detay sayfası: `/items/{id}`. Onay bekleyen ilanı yalnızca sahibi, görevli ve admin görebilir.

**Profilim (ilanlarım)**

- Menüden **Profilim** (`/profilim`): kullanıcının ilanları **Onay bekleyen**, **Yayında** ve **Kapanmış** (teslim edilen, arşivlenen, reddedilen) sekmelerinde.
- **Düzenle**: form alanları değiştirilebilir, mevcut fotoğraflar silinebilir, yeni fotoğraf eklenebilir (toplam en fazla 5). Yayındaki ya da reddedilmiş ilan kaydedilince yeniden görevli onayına gider.
- **Teslim edildi**: yalnızca yayındaki ilan kapatılabilir; kapanan ilan düzenlenemez ve sahibi tarafından silinemez.
- **Sil**: onay penceresinden sonra ilan, fotoğraf satırları ve fotoğraf klasörü silinir.
- Profil sayfalarının üstündeki menü: **İlanlarım** (`/profilim`) · **Taleplerim** (`/taleplerim`) · **Gelen talepler** (`/gelen-talepler`, yanıt bekleyen sayısıyla).

**"Bu benim" talepleri**

- Yayındaki bir **Buldum** ilanının detay sayfasında **Bu benim** düğmesi (`/items/{id}/talep`): kullanıcı ilanın doğrulama sorusunu cevaplar (2–300 karakter), isteğe bağlı not ekler (en fazla 500). Giriş yapmamış kullanıcı önce giriş sayfasına yönlenir.
- İlanın sahibi kendi ilanına talep açamaz; aynı kişi aynı ilana yalnızca bir açık talep gönderebilir (geri çektiyse yeniden gönderebilir). Kayıp ve onay bekleyen ilanlara talep açılmaz.
- **Taleplerim**: kullanıcının gönderdiği talepler, durumu (Yanıt bekliyor / Onaylandı / Reddedildi / Geri çekildi), verdiği cevap; yanıt bekleyen talep **Geri çek** ile geri alınabilir.
- **Gelen talepler**: kullanıcının "Buldum" ilanlarına gelen talepler; talep edenin kısaltılmış adı, doğrulama sorusu ve cevap. E-posta ve telefon gösterilmez.
- İlan silinince talepleri de silinir.
- **Onayla / Reddet**: Gelen talepler sayfasında yanıt bekleyen her talebin altında; onay penceresinden sonra uygulanır. Eşya bürodaysa karar görevlinindir (talepler görevlinin Gelen talepler sayfasına düşer), değilse ilan sahibinin. Bir ilanda yalnızca bir talep onaylanabilir; talep eden kişi sonucu Taleplerim'de görür.
- Talep API uçları: `docs/API.md` → Talep uçları.

**Mesajlar**

- Profil menüsünden **Mesajlar** (`/mesajlar`): onaylanan taleplerin sohbet listesi (karşı tarafın kısaltılmış adı, ilan, son mesaj, okunmamış sayısı). Taleplerim ve Gelen talepler sayfalarında onaylı talebin **Mesajlaş** düğmesi doğrudan sohbete (`/claims/{id}/chat`) gider.
- Sohbet yalnızca talep eden ile karar veren arasında; eşya bürodaysa talep eden "Kayıp Eşya Bürosu" ile yazışır. Telefon ve e-posta hiçbir yerde görünmez.
- Anlık gönderme ve alma SignalR ile (`/hubs/chat`): mesaj sayfa yenilenmeden karşı tarafa düşer. Mesajlar `Messages` tablosunda saklanır; en fazla 1000 karakter. Sohbet açılınca karşı tarafın mesajları okundu sayılır.

**Bildirimler**

- Giriş yapan kullanıcının üst menüsünde **bildirim zili**: okunmamış sayısı ve son 6 bildirim. Yeni bildirim (ilan onayı/reddi, gelen talep, talep kararı, yeni mesaj) sayfa yenilenmeden zile düşer.
- Bildirime tıklayınca okundu sayılır ve ilgili sayfaya gidilir; **Tümünü okundu yap** hepsini kapatır. Tüm liste: `/bildirimler`.
- Aynı sohbetten art arda gelen mesajlar tek bildirimde toplanır; açık sohbete gelen mesaj bildirim oluşturmaz, doğrudan okunur.
- Mesaj ve bildirim API uçları: `docs/API.md` → Mesaj uçları, Bildirim uçları, SignalR hub.

**Kayıp eşya bürosu (görevli paneli)**

- **Büro envanteri** (`/Gorevli/Office`): büroda duran ve sahibini bekleyen eşyalar; en uzun bekleyen en üstte, "kaç gündür büroda" bilgisiyle. Özet kutuları: büroda bekleyen, talep bekleyen, teslime hazır, son 30 günde teslim. Arama, kategori ve durum (talep bekleyen / teslime hazır / talep yok) filtresi.
- **Büroya eşya kaydet** (`/Gorevli/Office/Register`): büroya getirilen eşya için "Buldum" ilanı açılır; görevli kaydettiği için onay beklemeden yayına çıkar. Doğrulama sorusu ve fotoğraf kuralları ilan formuyla aynı.
- **Büroya teslim al**: öğrencinin açtığı yayındaki "Buldum" ilanında görevli detay sayfasından eşyayı büroya alır; talepleri artık büro yönetir, ilanı açana bildirim gider.
- **Teslim kaydı** (`/Gorevli/Office/Deliver/{talepId}`): onaylı talepte görevli teslim alacak kişinin tam adını ve öğrenci numarasını görür, kimliği kontrol ettiğini işaretler, isteğe bağlı not yazar. Kayıtla talebe teslim zamanı ve teslim eden görevli yazılır, ilan "Teslim edildi" olur, bu ilana gelen diğer bekleyen talepler reddedilir; ilgililere bildirim gider.
- **Teslim kayıtları** (`/Gorevli/Office/Deliveries`): büro eşyalarının kime, ne zaman, hangi görevli tarafından teslim edildiği.
- Büro dışı ilanda ilan sahibi onayladığı talebi **Gelen talepler**'deki **Teslim ettim** düğmesiyle kapatır; aynı teslim kaydı oluşur.

**Benzer ilanlar (eşleşme)**

- Yayındaki her ilanın detay sayfasının altında **Benzer ilanlar**: karşı türde (kayıp ↔ bulundu), aynı kategoride, olay tarihi ±14 gün içindeki yayındaki ilanlar puanlanır; puanı 30 ve üstündekiler en benzeri önce, en fazla 5 tane gösterilir. Puanı 60 ve üstü olanlar "Güçlü eşleşme" etiketi alır.
- Puan (0–100): aynı bina +35, tarih yakınlığı en çok +25 (aynı gün 25, 14 gün 0), başlık ve açıklamadaki ortak kelimeler en çok +40.
- Bir ilan yayına girdiğinde (görevli onayı ya da büroya eşya kaydı) puanı 60 ve üstü olan eşleşmelerin sahiplerine bildirim gider.
- iOS için aynı sonuç: `GET /api/items/{id}/matches`.

**Şikâyet**

- Yayındaki başkasının ilanında detay sayfasındaki **Bu ilanı şikâyet et** (`/items/{id}/sikayet`): sebep (Uygunsuz içerik / Sahte ilan / Spam / Diğer) ve açıklama ("Diğer" için zorunlu, en fazla 500 karakter). Kişi başı ilan başına bir şikâyet.
- **Şikâyetler** (`/Gorevli/Reports`, görevli ve admin; yan menüde bekleyen sayısı): en eski şikâyet önce. **İlanı kaldır** ilanı "Reddedildi" yapar (ret sebebi: "Şikâyet üzerine kaldırıldı: …"), bu ilana gelen diğer bekleyen şikâyetleri de kapatır; ilan sahibine ve şikâyet edenlere bildirim gider. **Şikâyeti reddet** ilanı yayında bırakır, şikâyet edene bildirir.
- Şikâyet edenin adı ilan sahibine gösterilmez.

**E-posta bildirimi**

- Üç önemli olay e-posta olarak da gider: talebin onaylandı, ilanına benzeyen ilan yayına girdi, ilanın arşivlendi. Diğer bildirimler yalnızca site içinde kalır.
- E-posta kuyruğa yazılır, arka planda gönderilir; SMTP sunucusu kapalıysa 3 kez denenir, günlüğe yazılır, site etkilenmez.
- Geliştirmede e-postalar yerel test sunucusuna (smtp4dev) gider, internete çıkmaz:

```powershell
docker run -d --name smtp4dev -p 3025:80 -p 2525:25 rnwood/smtp4dev
```

Gelen kutusu: http://localhost:3025

- Gerçek gönderim (Gmail uygulama şifresiyle). **Demo hesaplarının adresleri gerçek alan adında; denerken `RedirectAllTo` ile bütün e-postaları kendinize yönlendirin:**

```powershell
dotnet user-secrets set "Email:Host" "smtp.gmail.com"
dotnet user-secrets set "Email:Port" "587"
dotnet user-secrets set "Email:UserName" "<GMAIL_ADRESI>"
dotnet user-secrets set "Email:Password" "<UYGULAMA_SIFRESI>"
dotnet user-secrets set "Email:FromAddress" "<GMAIL_ADRESI>"
dotnet user-secrets set "Email:RedirectAllTo" "<KENDI_ADRESINIZ>"
```

**Otomatik arşivleme**

- Yayına girişinin üzerinden 30 gün geçen, yanıt bekleyen ya da onaylı talebi olmayan ilanlar **Arşivlendi** olur, sahibine bildirim ve e-posta gider. Bürodaki eşyalar arşivlenmez. Uygulama açılışında ve sonra 6 saatte bir çalışır (`appsettings.json` → `Archive:Days`, `Archive:IntervalHours`).
- **Arşivleme** (`/Admin/Archive`, yalnızca admin): arşivlenecek ilanların önizlemesi ve **Arşivlemeyi şimdi çalıştır**. Gösterimde gün sayısı küçültülerek denenebilir; bu yalnızca o çalıştırmayı etkiler.

## Demo verisi

Gösterim için 4 demo öğrenci hesabı ve gösterimin her adımını hazır gösteren veri yüklenir. Tarihler yükleme anına göre hesaplanır; yayındaki ilanlar en fazla 6 günlüktür, 30 günlük otomatik arşivlemeye takılmaz. Normal açılışta yüklenmez.

```powershell
cd src/KampusKayipEsya.Web
dotnet user-secrets set "DemoData:Password" "<DEMO_SIFRESI>"
dotnet user-secrets set "DemoData:PhotoFolder" "C:\yol\demo-fotograflari"
dotnet run --launch-profile http -- --DemoData:Seed=true
```

Gösterimden hemen önce veriyi bugünün tarihleriyle **yeniden kurmak** için:

```powershell
dotnet run --launch-profile http -- --DemoData:Seed=true --DemoData:Reset=true
```

`Reset`, demo öğrencilerini ve onlara bağlı her şeyi (ilan, talep, mesaj, bildirim, şikâyet, fotoğraf) ve **görevli hesabının açtığı büro ilanlarını** siler, sonra yeniden yükler. Diğer kullanıcıların verisine dokunmaz.

| İçerik | Ne için |
|---|---|
| 30 ilan: 17 yayında, 3 onay bekleyen, 5 teslim edilmiş, 3 arşivlenmiş, 2 reddedilmiş | Liste, arama, onay kuyruğu ve istatistik grafikleri dolu görünür |
| Mehmet'in "Mavi çelik su matarası" kayıp ilanı | Canlı eşleşme: Ayşe kütüphanede "Mavi su matarası" bulundu ilanı açar, görevli onaylayınca Mehmet'e bildirim gider |
| Can'ın Ayşe'nin cüzdanına yanıt bekleyen talebi | Ayşe "Gelen talepler"den onaylar ya da reddeder |
| Zeynep ile Mehmet'in onaylı talebi ve 6 mesajlık sohbeti | İki pencerede anlık mesajlaşma |
| Büroda 3 eşya; şemsiyede onaylı talep (teslime hazır), saatte görevlinin karar vereceği talep | Görevli teslim kaydı → "Teslim edildi" |
| Can'ın satış ilanına 2 bekleyen şikâyet | Şikâyet akışı: görevli "İlanı kaldır" |
| 30–70 gün önce teslim edilmiş ve arşivlenmiş ilanlar, teslim kayıtları | Haftalık grafik, ortalama teslim süresi, teslim kayıtları |

- `DemoData:PhotoFolder` isteğe bağlı: klasördeki JPG/PNG dosyaları ilanlara sırayla birer fotoğraf olarak eklenir; geçersiz dosyalar atlanır.
- 23 Aralık akışı ve kontrol listesi: [docs/GOSTERIM.md](docs/GOSTERIM.md).

## Testler

```powershell
dotnet test
```

`tests/KampusKayipEsya.Tests` (xUnit, 58 test):

- **Talep kuralları** (`ClaimRuleTests`): kendi ilanına talep açılamaz; aynı ilana ikinci açık talep açılamaz (servis kuralı ve veritabanındaki filtreli benzersiz indeks ayrı ayrı); geri çekilen talepten sonra yeniden açılabilir; kayıp ya da yayında olmayan ilana talep açılamaz; başkasının ilanındaki talep onaylanamaz/reddedilemez; büro eşyasında karar görevlinindir; bir ilanda tek onaylı talep; sonuçlanmış talepte karar verilemez; yalnızca yanıt bekleyen talep geri çekilir.
- **Teslim kaydı** (`DeliveryTests`): görevli onaylı talebi teslim eder (ilan "Teslim edildi", teslim zamanı, teslim eden, not, bekleyen diğer talepler reddedilir, bildirimler); boş not kaydedilmez; ikinci teslim, onaysız talep, yetkisiz kişi ve yayından kalkmış ilan reddedilir; teslim kayıtlarında yalnızca büro eşyaları görünür.
- **Eşleşme puanı** (tür, kategori, tarih yakınlığı, kelime örtüşmesi, Türkçe harf dönüşümü), **arşivleme kuralı**, **e-posta içeriği**.

Servis testleri gerçek `AppDbContext` ile bellek içi SQLite üzerinde çalışır; SQL Server gerekmez, ilişkiler ve benzersiz indeksler de sınanır.

## Migration'lar

| Migration | İçerik |
|---|---|
| `Initial` | Identity tabloları (AspNetUsers…), Categories, Locations, Items ve ilişkileri |
| `SeedLookups` | 7 kategori (Bootstrap ikon adlarıyla) ve 8 kampüs konumu |
| `ItemPhotos` | İlan fotoğrafları tablosu (dosya yolu, sıra); ilan silinince fotoğraf satırları da silinir |
| `ItemRejectionReason` | `Items.RejectionReason`: görevlinin ret sebebi (en fazla 500 karakter) |
| `Claims` | "Bu benim" talepleri: ilan, talep eden, doğrulama cevabı, not, durum, tarihler. İlan silinince talepleri de silinir; aynı kişinin aynı ilana tek açık talebi olabilir |
| `MessagesAndNotifications` | `Messages` (talep, gönderen, metin 1000, gönderilme ve okunma zamanı; talep silinince mesajları da silinir) ve `Notifications` (kullanıcı, tür, içerik 300, bağlantı, oluşturulma ve okunma zamanı) |
| `OfficeInventoryAndDelivery` | `Items.OfficeReceivedAt` (büroya alınma zamanı), `Claims.DeliveredAt`, `DeliveredById` (teslim eden), `DeliveryNote` (500); büro envanteri ve teslim kayıtları için indeksler |
| `Reports` | Şikâyetler: ilan, şikâyet eden, sebep, açıklama (500), durum, inceleyen ve inceleme zamanı; `(ItemId, ReporterId)` benzersiz; ilan silinince şikâyetleri de silinir |

## Katkılar

Haftalık liderlik: 1–4. hafta Şeyma, 5–9. hafta Barış. Her üye kendi işini kendi hesabından dal açıp PR ile gönderir; PR'lar merge commit ile birleşir.

| Hafta | Şeyma Kula | Barış Coşkun |
|---|---|---|
| 1 | Proje temeli, veritabanı bağlantısı | Ortak layout, ana sayfa, seed verisi, belgeler |
| 2 | Identity ile kayıt/giriş, okul e-postası kontrolü, roller | Form doğrulama, yönetim paneli, kategori ve konum yönetimi |
| 3 | JWT, Swagger, kimlik ve ilan API'leri | İlan açma formu, fotoğraf yükleme, ilan detayı |
| 4 | Görevli onay kuyruğu, ilan listesi ve arama, 1. gösterim | Profilim (düzenle, sil, teslim edildi), iOS için API uçları, demo verisi |
| 5 | Talep onaylama/reddetme, Claims API | Claims tablosu, "Bu benim" talebi, Taleplerim, Gelen talepler |
| 6 | Mesajlar sayfası ve sohbet ekranı, doğrulama sorusu API'si | Messages/Notifications tabloları, SignalR hub, bildirim zili |
| 7 | Eşleşme servisi, benzer ilanlar, şikâyet | Büro envanteri, büroya kayıt, teslim kaydı |
| 8 | E-posta bildirimi, otomatik arşivleme, paket güvenlik güncellemesi | Kullanıcı ve rol yönetimi, istatistik grafikleri |
| 9 | Form doğrulama ve mobil son kontrol, eşleşme/e-posta/arşiv testleri | README son hali, talep ve teslim testleri, demo verisi, 2. gösterim |

Arayüz yenileme (koyu/açık tema, erişilebilirlik): Barış. Teknik kararlar ve iki üyenin onayları: [docs/KARARLAR.md](docs/KARARLAR.md).

## Lisanslar

- [Bootstrap](https://getbootstrap.com/) 5.3 — MIT
- [Bootstrap Icons](https://icons.getbootstrap.com/) 1.11.3 — MIT
- [Start Bootstrap SB Admin](https://startbootstrap.com/template/sb-admin) 7.0.7 — MIT (`wwwroot/lib/sb-admin/LICENSE`)
- [jQuery](https://jquery.com/), [jQuery Validation](https://jqueryvalidation.org/) — MIT
- [Microsoft SignalR JavaScript istemcisi](https://github.com/dotnet/aspnetcore) 8.0.7 — MIT
- [MailKit](https://github.com/jstedfast/MailKit) 4.18 — MIT
- [Swashbuckle.AspNetCore](https://github.com/domaindrivendev/Swashbuckle.AspNetCore) 10.3 — MIT
