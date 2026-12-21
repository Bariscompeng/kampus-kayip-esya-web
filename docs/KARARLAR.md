# Proje Kararları

Tarih: 2026-10-24 · Durum: Şeyma ve Barış onayına sunuldu

Bu dosyadaki kararlar iki üyenin birlikte onayıyla değişir.

## İş kuralları

| Karar | Öneri | Onay |
|---|---|---|
| Talebi kim onaylar? | `IsAtOffice` ise **görevli**, değilse **ilan sahibi** | ☐ Şeyma ☐ Barış |
| "Kayıp" ilanında talep? | `Claim.Kind = IFoundIt` → buton "Ben buldum", doğrulama cevabı isteğe bağlı | ☐ Şeyma ☐ Barış |
| Aynı ilana birden çok talep? | Serbest; teslim kaydı yapılınca diğerleri otomatik reddedilir | ☐ Şeyma ☐ Barış |
| Mükerrer talep | `(ItemId, ClaimantId)` benzersiz indeks | ☐ Şeyma ☐ Barış |
| Pasif kullanıcı | Silinmez, `LockoutEnd` ile kilitlenir; API'den 401 alır | ☐ Şeyma ☐ Barış |

## İlan ve talep durumları

```
Pending ──görevli onaylar──▶ Published ──sahibi/görevli teslim──▶ Resolved
   │                            │
   └──görevli reddeder──▶ Rejected   └──30 gün işlem yok──▶ Archived
```

- Liste ve aramada yalnızca `Published` ilanlar görünür.
- Görevlinin büroya kaydettiği ilan doğrudan `Published` açılır.
- Talep: `Pending → Approved` veya `Pending → Rejected`. Onaylı talepte teslim yapılınca `DeliveredAt` dolar, ilan `Resolved` olur.

## Teknik kararlar (1. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| .NET 10, `global.json` ile `10.0.100` + `latestFeature` | Aynı ana sürümde derlenir; yama farkı sorun çıkarmaz | ☐ Şeyma ☐ Barış |
| Bağlantı dizesi `ConnectionStrings:DefaultConnection`, yalnızca user-secrets'ta | Gizli bilgi depoya girmez | ☐ Şeyma ☐ Barış |
| `ItemType` / `ItemStatus` veritabanında metin olarak tutulur | Tablolar okunabilir; enum sırası değişse de veri bozulmaz | ☐ Şeyma ☐ Barış |
| `Item` üzerindeki tüm yabancı anahtarlar `Restrict` | SQL Server çoklu cascade hatası önlenir; ilana bağlı kategori/konum silinemez | ☐ Şeyma ☐ Barış |
| Kategori ve konum başlangıç verisi `HasData` ile, ayrı `SeedLookups` migration'ında; kategori Id'leri 1–7 sabit | Temiz klonda `dotnet ef database update` yeterli; iOS aynı Id'lere güvenebilir | ☐ Şeyma ☐ Barış |
| `Category.Icon` Bootstrap Icons adı tutar | Web ve iOS aynı ikon adını API'den okur | ☐ Şeyma ☐ Barış |
| İstemci kütüphaneleri LibMan ile `wwwroot/lib`'e indirilir, CDN kullanılmaz | Gösterimde internet olmasa da sayfa bozulmaz | ☐ Şeyma ☐ Barış |
| Yönetici paneli şablonu: Start Bootstrap SB Admin 7.0.7 (MIT) | Bootstrap 5 tabanlı, ücretsiz | ☐ Şeyma ☐ Barış |

## Teknik kararlar (2. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| Hazır Identity UI kaldırıldı; kayıt/giriş/çıkış kendi `AccountController`'ımızda (`/Account/...`) | Hazır `/Identity/Account/Register` sayfası okul e-postası kontrolünü atlatıyordu | ☐ Şeyma ☐ Barış |
| İzinli alan adları `appsettings.json` → `AllowedEmailDomains` (şimdilik `ankara.edu.tr`); alt alan adları da kabul edilir | `ogrenci.ankara.edu.tr` ve personel adresleri tek satırla kapsanır. **Gerçek alan adları teyit edilecek** | ☐ Şeyma ☐ Barış |
| Okul e-postası kontrolü `IEmailDomainValidator` servisinde | MVC kaydı ve 3. haftadaki `/api/auth/register` aynı kuralı kullanır | ☐ Şeyma ☐ Barış |
| Roller `Roles` sabit sınıfında: `Admin`, `Gorevli`, `Ogrenci`; yeni kayıt `Ogrenci` | Rol adları tek yerde; kodda düz metin yok | ☐ Şeyma ☐ Barış |
| Admin ve test görevlisi açılışta seed edilir; şifreler user-secrets'ta (`Seed:Admin:Password`, `Seed:Gorevli:Password`) | Şifre depoya girmez; şifre yoksa uygulama yine açılır | ☐ Şeyma ☐ Barış |
| Area controller'ları `AdminControllerBase` / `GorevliControllerBase`'den türer | `[Authorize(Roles=...)]` her controller'a ayrı ayrı yazılmaz, unutulamaz | ☐ Şeyma ☐ Barış |
| Giriş e-posta ile; `UserName = Email`; 5 hatalı denemede geçici kilit | Pasif kullanıcı (`LockoutEnd`) aynı mekanizmayla girişte durdurulur | ☐ Şeyma ☐ Barış |
| Kayıt/giriş formlarında `[StringLength]`, öğrenci no `^\d{8}$` (personel boş bırakır), ad soyad yalnızca harf; tüm mesajlar Türkçe | Sunucu ve tarayıcı aynı kuralı uygular (`_ValidationScriptsPartial`) | ☐ Şeyma ☐ Barış |
| Identity hata mesajları `TurkishIdentityErrorDescriber` ile Türkçe | "Passwords must have…" gibi İngilizce mesajlar kullanıcıya çıkmaz | ☐ Şeyma ☐ Barış |
| Yönetim ve görevli alanları ortak `_AdminLayout` (SB Admin) kullanır; yan menü role göre değişir | Tek panel görünümü; görevli yalnızca kendi bağlantılarını görür | ☐ Şeyma ☐ Barış |
| Admin formları entity'ye değil form ViewModel'ine bağlanır (`CategoryFormViewModel`, `LocationFormViewModel`) | Formdan beklenmeyen alan gönderilip değiştirilemez; doğrulama tek yerde | ☐ Şeyma ☐ Barış |
| İlana bağlı kategori/konum silinmez: silme sayfasında uyarı + sunucuda sayım + veritabanında `Restrict` | Üç katmanlı koruma; POST ile zorlansa da silinmez | ☐ Şeyma ☐ Barış |
| Koordinatlar formda metin alınır, virgül/nokta kabul edilir, `InvariantCulture` ile sayıya çevrilir | Türkçe Windows'ta `39.93` yanlış okunmasın; enlem ±90, boylam ±180 kontrolü | ☐ Şeyma ☐ Barış |

## Teknik kararlar (3. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| Fotoğraflar `ItemPhotos` tablosunda (`ItemId`, `Path`, `Order`); ilan silinince satırlar `Cascade` ile silinir | Fotoğrafın ilansız anlamı yok; diğer ilişkilerdeki `Restrict` kuralı burada gerekmiyor | ☐ Şeyma ☐ Barış |
| Fotoğraf kuralları `PhotoService`'te: en fazla 5 adet, 5 MB, JPG/PNG; uzantı + içerik türü + dosya imzası kontrolü; ad Guid | Sahte uzantılı dosya yüklenemez; dosya adı tahmin edilemez ve çakışmaz. 4. haftadaki `POST /api/items/{id}/photos` aynı servisi kullanacak | ☐ Şeyma ☐ Barış |
| Dosyalar `wwwroot/uploads/items/{ilanId}/` altında, veritabanında göreli yol; `UseStaticFiles` ile sunulur | `MapStaticAssets` yalnızca derleme anındaki dosyaları sunar, sonradan yüklenenleri sunmaz | ☐ Şeyma ☐ Barış |
| İlan detay adresi `/items/{id}` | 6. haftadaki bildirim `LinkUrl` biçimiyle aynı; iOS da bu biçimi kullanacak | ☐ Şeyma ☐ Barış |
| Onay bekleyen/reddedilen ilanı yalnızca sahibi, görevli ve admin görür; diğerlerine 404 | Onaylanmamış içerik yayılmaz; ilanın varlığı da sızmaz | ☐ Şeyma ☐ Barış |
| Doğrulama sorusu yalnızca "Buldum" ilanında zorunlu ve yalnızca sahibine/görevliye gösterilir | Sorunun cevabını bilmeyen kişinin tahmin yürütmesi zorlaşır | ☐ Şeyma ☐ Barış |
| İlan sahibinin adı kısaltılmış gösterilir (ör. "Ayşe Y."); e-posta/telefon hiçbir yerde yok | Kişisel bilgi korunur (proje özeti) | ☐ Şeyma ☐ Barış |
| İlan kuralları `IItemService`'te; MVC `ItemsController` ve `/api/items` aynı servisi kullanır | İş kuralı ve görme yetkisi tek yerde; web ile API ayrışmaz | ☐ Şeyma ☐ Barış |
| API yalnızca JWT kabul eder (`ApiControllerBase`); site çerezi API'de geçmez, varsayılan şema çerez kalır | MVC akışı değişmez; çerez kullanılmadığı için API'de CSRF riski yok | ☐ Şeyma ☐ Barış |
| İmza anahtarı `Jwt:Key` yalnızca user-secrets'ta, en az 32 bayt; yoksa uygulama açılmaz | Gizli bilgi depoya girmez; zayıf ya da boş anahtarla çalışılmaz | ☐ Şeyma ☐ Barış |
| Token 24 saat geçerli, yenileme ucu yok; her istekte kullanıcı ve kilit durumu kontrol edilir | Sözleşmede yenileme ucu yok; pasif kullanıcı eski token'la da 401 alır. Rol değişikliği yeni girişte token'a yansır | ☐ Şeyma ☐ Barış |
| Sahibi ilanı düzenleyince ilan yeniden `Pending` olur ve onay bilgisi silinir; görevlinin düzenlemesi durumu değiştirmez | Onaylı ilana sonradan onaysız içerik yazılamaz | ☐ Şeyma ☐ Barış |
| `Resolved`/`Archived` ilan düzenlenemez (409); sahibi silemez, görevli silebilir | Teslim geçmişi korunur; görevli gerektiğinde müdahale edebilir | ☐ Şeyma ☐ Barış |
| İlan silinince satır silinir, fotoğraf klasörü de diskten kaldırılır. 5. haftada talepler eklenince talebi olan ilanın silinmesi yeniden ele alınacak | Sahipsiz dosya kalmaz | ☐ Şeyma ☐ Barış |
| Swagger yalnızca `Development` ortamında açık (`/swagger`) ve yalnızca `/api` uçlarını listeler | Üretimde API yüzeyi ilan edilmez; MVC sayfaları dokümana karışmaz | ☐ Şeyma ☐ Barış |

## Teknik kararlar (4. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| Profilim `/profilim`: Onay bekleyen / Yayında / Kapanmış (Resolved, Archived, Rejected) sekmeleri | Kullanıcı ilanının nerede olduğunu tek bakışta görür; reddedilen ilan düzenlenip yeniden onaya gönderilebilir | ☐ Şeyma ☐ Barış |
| "Teslim edildi" yalnızca `Published` ilanda; kapanan ilan düzenlenemez, sahibi silemez (`IItemService.MarkResolvedAsync`) | Onaylanmamış ilan kapatılamaz; teslim geçmişi korunur (3. hafta silme kuralıyla aynı) | ☐ Şeyma ☐ Barış |
| Sahibi yayındaki ilana fotoğraf eklerse ilan yeniden `Pending` olur | Düzenlemedeki kuralla aynı: onaylı ilana denetlenmemiş içerik girmez | ☐ Şeyma ☐ Barış |
| Düzenlemede fotoğraf silinince kalan fotoğrafların sırası 0'dan yeniden numaralanır | Kapak her zaman ilk fotoğraf; sırada boşluk kalmaz | ☐ Şeyma ☐ Barış |
| `GET /api/items/mine` liste yanıtı biçiminde, isteğe bağlı `status` filtresiyle; `POST /api/items/{id}/photos` yalnızca sahibine açık | iOS "İlanlarım" ekranı web ile aynı veriyi görür; fotoğraf kuralları tek yerde (`PhotoService`) | ☐ Şeyma ☐ Barış |
| Demo verisi yalnızca `--DemoData:Seed=true` ile yüklenir; şifre user-secrets'ta, fotoğraflar yerel klasörden `PhotoService` üzerinden | Normal açılışta veri değişmez; şifre ve fotoğraflar depoya girmez; dosya kuralları atlanmaz | ☐ Şeyma ☐ Barış |
| Ana sayfadaki "Son bulunan / Son kayıp" şeritleri yayındaki gerçek ilanlardan (`IItemService.SearchAsync`, 4'er ilan) | 1. haftadaki örnek kartların yerine geçti; liste kuralı (yalnızca yayındakiler) tek yerde | ☐ Şeyma ☐ Barış |
| Görevli onay kuyruğu `/Gorevli/Approvals` (`/Gorevli` buraya yönlenir): yalnızca `Pending`, en eskisi önce, 10'ar ilan; kuyrukta sahibin tam adı ve doğrulama sorusu görünür | Bekleyen ilan sırayla ele alınır; görevli kararı için tüm bilgiyi görür | ☐ Şeyma ☐ Barış |
| Onay → `Published` + `ApprovedById` + `ApprovedAt`; ret → `Rejected` + zorunlu sebep (5–500 karakter, `Items.RejectionReason`, migration `ItemRejectionReason`). Yalnızca `Pending` ilan onaylanır/reddedilir, değilse "artık onay beklemiyor" uyarısı | İki görevli aynı ilana basarsa ikinci işlem uygulanmaz. Sahibi sebebi detay sayfasında ve Profilim'de görür, düzenleyip yeniden gönderebilir | ☐ Şeyma ☐ Barış |
| İlan yeniden onaya gönderilince (`BackToPending`) ret sebebi silinir | Eski sebep yeni gönderimle karışmaz | ☐ Şeyma ☐ Barış |
| Onay/ret `INotificationService.CreateAsync(userId, type, content, linkUrl)` çağırır; şimdilik `NullNotificationService` yalnızca günlüğe yazar | 6. haftada Barış gerçek uygulamayı yazınca onay kodu değişmez | ☐ Şeyma ☐ Barış |
| Menüde bekleyen ilan rozeti (`PendingItemCountViewComponent`): üst menüde "Görevli" ve yan menüde "Onay Kuyruğu" yanında; yalnızca görevli/admin görür, sayı 0 ise gizli | Görevli yeni ilanı sayfayı açmadan fark eder | ☐ Şeyma ☐ Barış |
| Web ilan listesi `/items`: `IItemService.SearchAsync` (API ile aynı), 12'şer kart, filtreler URL'de; küçük ekranda filtre paneli `offcanvas-md`. Hatalı sayfa/sorgu değerleri hata yerine varsayılana döner; ters tarih aralığı düzeltilir | 3. hafta planındaki liste sayfası; web ve API aynı kuralla listeler | ☐ Şeyma ☐ Barış |
| API CORS: geliştirmede `localhost`/`127.0.0.1`'in her portu, diğer ortamlarda yalnızca `Cors:AllowedOrigins`; kimlik bilgisi (çerez) paylaşılmaz, yalnızca `/api` uçlarında | Flutter web testi çalışır; MVC sayfaları başka köken için açılmaz | ☐ Şeyma ☐ Barış |
| Token'a `unique_name` (ad soyad) eklendi; `"name"` değil, çünkü sunucuda `ClaimTypes.Name`'e yalnızca `unique_name` eşleniyor | `User.Identity.Name` API'de de dolu; 6. haftada SignalR mesajlarında gönderen adı için | ☐ Şeyma ☐ Barış |
| iPhone erişimi için `ag` çalıştırma profili (`http://0.0.0.0:5080`); `docs/swagger.json` depoda | iOS aynı ağdan bağlanır; iOS ekibi şemayı uygulama çalışmadan da görür | ☐ Şeyma ☐ Barış |

## Teknik kararlar (5. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| 4. haftadaki arayüz yenilemesi (koyu/açık tema, `DESIGN.md`) `main`'e alındı; yeni sayfalar bu tasarım sistemiyle yazılır | Tüm sayfalar aynı görünümde; bileşenler (`.tag`, `.status`, `.my-item`, `.empty-state`) yeniden kullanılır | ☐ Şeyma ☐ Barış |
| Talep tablosu `Claims` (C# sınıfı `ItemClaim`): `ItemId`, `ClaimantId`, `VerificationAnswer` (300), `Message` (500), `Status` (metin), `CreatedAt`, `DecidedAt`. Durumlar: `Pending`, `Approved`, `Rejected`, `Cancelled` | Sınıf adı `Claim` olsaydı `System.Security.Claims.Claim` ile çakışıyordu (JWT ve kimlik kodu); tablo adı plandaki gibi kaldı | ☐ Şeyma ☐ Barış |
| Talep yalnızca **yayındaki "Buldum"** ilanına açılır; ilan sahibi kendi ilanına talep açamaz | "Bu benim" eşyayı bulan kişiye sahiplik iddiasıdır; kayıp ilanında karşılığı "Ben buldum" olacak (sonraki haftalar) | ☐ Şeyma ☐ Barış |
| Aynı kişi aynı ilana tek açık talep: `(ItemId, ClaimantId)` üzerinde **filtreli benzersiz indeks** (`[Status] <> 'Cancelled'`); geri çekilen talep sonrası yeniden talep açılabilir | Aynı ilana tekrar tekrar talep (spam) engellenir; kural veritabanında da garanti, eşzamanlı istekte ikinci kayıt reddedilir | ☐ Şeyma ☐ Barış |
| İlan silinince talepleri de silinir (`Claims → Items` Cascade); kullanıcı tarafı `Restrict` | İlansız talebin anlamı yok; kullanıcı silinmesi talep geçmişini yok etmez | ☐ Şeyma ☐ Barış |
| Doğrulama cevabını yalnızca ilan sahibi (Gelen talepler), talep eden (Taleplerim) ve görevli görür; talep edenin e-postası gösterilmez, kısaltılmış ad kullanılır | Cevap sahiplik kanıtıdır, herkese açılmaz; kişisel veri paylaşılmaz | ☐ Şeyma ☐ Barış |
| Talep eden yalnızca **yanıt bekleyen** talebini geri çekebilir (`Cancelled` + `DecidedAt`); geri çekilen talep sahibinin listesinde görünmez | Sonuçlanmış talebin geçmişi değişmez | ☐ Şeyma ☐ Barış |
| Yeni talepte ilan sahibine `INotificationService` ile `ClaimReceived` bildirimi (bağlantı `/gelen-talepler`) | 6. haftada gerçek bildirim servisi takılınca talep kodu değişmez | ☐ Şeyma ☐ Barış |
| Talep kuralları `IClaimService`'te; onay/ret ve Claims API aynı servise eklenecek | Web sayfaları ve API aynı kuralı kullanır (ilanlardaki `IItemService` yaklaşımıyla aynı) | ☐ Şeyma ☐ Barış |
| Profil sayfalarında ortak menü (`_ProfilMenusu`: İlanlarım · Taleplerim · Gelen talepler) ve ortak onay penceresi (`_OnayPenceresi`) | Silme, teslim ve geri çekme aynı pencereyi kullanır; kod tekrarı yok | ☐ Şeyma ☐ Barış |
| Talep onay/ret `IClaimService.ApproveAsync/RejectAsync`'te; karar yetkisi tek yerde: `ItemViewer.CanDecideClaimsOn` → ilan bürodaysa (`IsAtOffice`) görevli/admin, değilse ilan sahibi. Liste sorgusu aynı kuralın veritabanı karşılığını kullanır | Plandaki kural; web sayfası, API ve rozet aynı kuralla çalışır | ☐ Şeyma ☐ Barış |
| Büro ilanının talepleri ilan sahibinin değil görevlinin "Gelen talepler"inde görünür; profil menüsündeki sayı da buna göre | Kararı kim verecekse talebi o görür | ☐ Şeyma ☐ Barış |
| Yalnızca `Pending` talebe ve `Published` ilanda karar verilir; bir ilanda aynı anda tek `Approved` talep. Karar verilen talep değiştirilemez | Eşya iki kişiye birden söz verilmez; kapanmış ilanda karar anlamsız | ☐ Şeyma ☐ Barış |
| Ret sebebi tutulmuyor, karar verenin kimliği (`DecidedById`) de yok; yalnızca `DecidedAt` | Barış'ın tablosunda alan yok, bu hafta migration eklenmedi. Gerekirse 7. haftada teslim kaydıyla eklenir | ☐ Şeyma ☐ Barış |
| Karar yetkisi olmayan için talep "bulunamadı" (404) döner, 403 değil | Talebin varlığı sızmaz (ilanlardaki kuralla aynı) | ☐ Şeyma ☐ Barış |
| Onay/ret sonrası talep edene `ClaimApproved` / `ClaimRejected` bildirimi (`INotificationService`, bağlantı `/taleplerim`) | 6. haftada gerçek bildirim servisi takılınca kod değişmez | ☐ Şeyma ☐ Barış |
| Talep API'si `ClaimsApiController` (web `ClaimsController` ile çakışmasın); `POST /api/items/{id}/claims` gövdesi `{ verificationAnswer, message? }` (planda geçen `kind` yok, talep yalnızca "Buldum" ilanına açılıyor). Kendi ilanı 400, mükerrer 409 | Plan ve 5. hafta kararlarıyla uyumlu | ☐ Şeyma ☐ Barış |
| `claims/mine` ve `claims/incoming` diğer listelerle aynı biçimde (`{ items, page, pageSize, totalCount }`, `status` filtresi); sayfalama bellekte | Sözleşmedeki liste kuralı; talep listeleri kısa | ☐ Şeyma ☐ Barış |
| `PhotoUrl` yardımcısı `ApiControllerBase`'e taşındı | İlan ve talep API'leri aynı mutlak URL'yi üretir | ☐ Şeyma ☐ Barış |

## Teknik kararlar (6. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| `GET /api/items/{id}` `verificationQuestion` alanını talep açabilecek giriş yapmış kullanıcıya da verir (yayındaki `Found` ilan). Kural `ItemViewer.CanSeeQuestionOf` içinde | iOS'taki "Bu benim" ekranı soruyu göstermeli; web'deki talep sayfası soruyu bu kişiye zaten gösteriyor. Cevap (kanıt) gizli kalır, soru değil | ☐ Şeyma ☐ Barış |
| `GET /api/items/{id}/matches` iskelet: aynı kategori, karşı tür, yayında, olay tarihi ±30 gün; en fazla 10, düz dizi döner | iOS eşleşmeler şeridi gerçek veriyle çalışsın; 7. haftada puanlama (metin, bina) eklenecek, yanıt biçimi değişmez | ☐ Şeyma ☐ Barış |
| Mesajlar sayfası `/mesajlar` (sohbet listesi) ve `/claims/{id}/chat` (sohbet ekranı; bildirim `LinkUrl` biçimi). Masaüstünde iki sütun, telefonda tek sütun; giriş gerekli | Rehberdeki 6. hafta yerleşimi ve bağlantı biçimi; iOS da aynı biçimi kullanacak | ☐ Şeyma ☐ Barış |
| Sohbet yalnızca **onaylı** talepte; taraflar talep eden ve karar verebilecek kişi (ilan sahibi, büro ilanında görevli/admin). Kural `IClaimService.GetConversation(s)Async` içinde, onay kuralıyla aynı ifadeyi kullanır. Taraf olmayana 404 | Talebi kim onaylıyorsa teslimi o konuşur; sohbetin varlığı sızmaz | ☐ Şeyma ☐ Barış |
| Karşı tarafın adı kısaltılmış ("Ayşe Y."); büro ilanında talep edene "Kayıp Eşya Bürosu" görünür. E-posta ve telefon sohbette yok | Kişisel bilgi paylaşılmaz (proje özeti) | ☐ Şeyma ☐ Barış |
| Mesaj geçmişi, son mesaj önizlemesi, okunmamış sayısı ve okundu işaretleme `IMessageService` arayüzünde; şimdilik `NullMessageService` boş döner. Barış `Messages` tablosunu yazınca bu arayüzü uygular, `Program.cs`'teki kaydı değiştirir | Sayfa mesaj tablosunu beklemeden yazıldı (4. haftadaki `INotificationService` yaklaşımı); sayfa kodu değişmez | ☐ Şeyma ☐ Barış |
| Anlık mesaj `@microsoft/signalr` 8.0.7 (LibMan, `wwwroot/lib`, CDN yok) ile `/hubs/chat`'e çerezle bağlanır: geçmiş sunucuda çizilir → `JoinClaim` → `ReceiveMessage` ile eklenir, `SendMessage(claimId, text)` ile gönderilir (API.md'deki hub sözleşmesi). Hub yoksa ya da bağlantı koparsa yazma alanı kilitlenir ve uyarı çıkar | Gösterimde internet olmasa da çalışır; hub gelene kadar sayfa bozulmaz | ☐ Şeyma ☐ Barış |
| Mesaj metni tarayıcıda yalnızca `textContent` ile yazılır; en fazla 1000 karakter; Enter gönderir, Shift+Enter yeni satır | Mesajdaki HTML/betik çalışmaz; sınır hub kuralıyla aynı | ☐ Şeyma ☐ Barış |
| Onaylı talepte Taleplerim ve Gelen talepler'e **Mesajlaş** düğmesi; profil menüsüne **Mesajlar** (okunmamış sayısıyla) | Rehberdeki "Mesajlaş yer tutucusu" gerçek sayfaya bağlandı | ☐ Şeyma ☐ Barış |
| Mesaj tablosu `Messages` (C# sınıfı `ChatMessage`): `ClaimId`, `SenderId`, `Text` (1000), `SentAt`, `ReadAt`; `(ClaimId, SentAt)` indeksi. Talep silinince mesajları da silinir (Cascade), gönderen tarafı Restrict. Migration `MessagesAndNotifications` | Sohbet bir talebe bağlı; geçmiş zamana göre hızlı okunur. Sınıf adı `ItemClaim`'deki gibi .NET türleriyle karışmasın diye önekli | ☐ Şeyma ☐ Barış |
| `IMessageService`'in gerçek uygulaması `MessageService`; `NullMessageService` kaldırıldı, `Program.cs` kaydı değişti. Arayüze `SendAsync` eklendi | Şeyma'nın sayfası değişmeden gerçek veriyle çalışır (6. hafta planı) | ☐ Şeyma ☐ Barış |
| `ChatHub` (`/hubs/chat`): çerez **ve** JWT kabul eder; iOS token'ı `?access_token=` ile verir (`ApiJwtBearerEvents.MessageReceived`, yalnızca `/hubs` yolunda). Her `JoinClaim`/`SendMessage` çağrısında taraf kontrolü `IClaimService.GetConversationAsync` ile; gruplar `talep-{claimId}` | Web ve iOS aynı hub'ı kullanır; gruba bir kez katılmak yetki sayılmaz, her mesajda yeniden denetlenir | ☐ Şeyma ☐ Barış |
| Hub hataları `HubException` ile Türkçe ("Boş mesaj gönderilemez.", "Bu sohbet bulunamadı ya da sohbete erişiminiz yok."); sayfa iletiyi gösterir | Şeyma'nın sohbet ekranı bu iletiyi kullanıcıya gösteriyor | ☐ Şeyma ☐ Barış |
| Büro ilanında görevlinin mesajı talep edene "Kayıp Eşya Bürosu" adıyla gider; talep edenin mesajı tüm görevlilere bildirim olur | Sohbet listesindeki karşı taraf adıyla aynı; büroda kim nöbetteyse görür | ☐ Şeyma ☐ Barış |
| Bildirim tablosu `Notifications`: `UserId`, `Type` (metin), `Content` (300), `LinkUrl`, `CreatedAt`, `ReadAt`; kullanıcı silinince bildirimleri de silinir. `NullNotificationService` yerine `NotificationService`: kayıt + SignalR `Notify` (kullanıcının tüm bağlantılarına) | 4. haftadan beri yapılan `CreateAsync` çağrıları kod değişmeden gerçek bildirime dönüştü | ☐ Şeyma ☐ Barış |
| Aynı sohbetten art arda gelen mesajlar tek okunmamış `MessageReceived` bildiriminde toplanır; sohbet açılınca (sayfa, `JoinClaim` ya da `MarkRead`) hem mesajlar hem o sohbetin bildirimi okunur; açık sohbete gelen mesaj zili artırmaz | Zil mesaj başına dolmaz; okunmuş mesaj için bildirim kalmaz | ☐ Şeyma ☐ Barış |
| Bildirim zili tema düğmesinin yanında, menünün dışında (telefonda da görünür); son 6 bildirim, okunmamış sayısı, "Tümünü okundu yap". `/bildirimler/{id}` okundu işaretleyip yalnızca **yerel** bağlantıya yönlendirir | Bildirim gözden kaçmaz; dış adrese yönlendirme (open redirect) yapılmaz | ☐ Şeyma ☐ Barış |
| SignalR JSON'unda da enum'lar metin (`AddJsonProtocol` + `JsonStringEnumConverter`) | API'deki `type` alanıyla aynı biçim; iOS tek eşleme kullanır | ☐ Şeyma ☐ Barış |
| Mesaj ve bildirim API uçları (`/api/claims/{id}/messages`, `/api/notifications…`) bu hafta yazıldı (API.md'de "6 (ek)") | iOS 7. haftada doğrudan bağlanabilir | ☐ Şeyma ☐ Barış |

## Teknik kararlar (7. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| Büro envanteri `/Gorevli/Office`: `IsAtOffice` ve `Published` ilanlar, en uzun bekleyen önce (`OfficeReceivedAt`, yoksa `CreatedAt`); 12'şer satır; arama, kategori ve durum filtresi. Kurallar `IOfficeService`'te | Büroda bekleyen eşya unutulmaz (8. haftadaki 30 günlük arşivleme de bu sıraya dayanır); görevli talep durumunu tek bakışta görür | ☐ Şeyma ☐ Barış |
| Görevlinin büroya kaydettiği eşya doğrudan `Published` açılır (`ApprovedById` = görevli, `OfficeReceivedAt` = şimdi); tür her zaman `Found`, tür sunucuda sabitlenir ve doğrulama yeniden çalışır | 1. hafta iş kuralı ("Görevlinin büroya kaydettiği ilan doğrudan Published açılır"); formdan başka tür gönderilse de kural bozulmaz | ☐ Şeyma ☐ Barış |
| Öğrencinin yayındaki "Buldum" ilanı görevlice büroya alınabilir (`IsAtOffice = true`, `OfficeReceivedAt`); karar yetkisi `CanDecideClaimsOn` kuralıyla kendiliğinden büroya geçer, ilanı açana `ItemAtOffice` bildirimi | Eşya fiziksel olarak büroya getirildiğinde süreç büroya devredilir; yeni kural yazılmadan mevcut yetki kuralı kullanılır | ☐ Şeyma ☐ Barış |
| Teslim kaydı yeni durum eklemez: talep `Approved` kalır, `Claims.DeliveredAt`, `DeliveredById`, `DeliveryNote` (500) dolar; ilan `Resolved` olur. Yalnızca onaylı, henüz teslim edilmemiş talep ve yayındaki ilanda; karar yetkisi olan kişi kaydeder (büroda görevli) | 1. hafta kararı ("Onaylı talepte teslim yapılınca DeliveredAt dolar, ilan Resolved olur"); `ClaimStatus` değişmediği için Şeyma'nın talep ve sohbet kuralları etkilenmez | ☐ Şeyma ☐ Barış |
| Teslimde bu ilana gelen diğer bekleyen talepler `Rejected` olur ve sahiplerine "teslim edildi" bildirimi gider | 1. hafta kararı ("teslim kaydı yapılınca diğerleri otomatik reddedilir") | ☐ Şeyma ☐ Barış |
| Teslim formu görevliye teslim alacak kişinin **tam adını ve öğrenci numarasını** gösterir; "kimliği kontrol ettim" işaretlenmeden kayıt yapılmaz | Eşya yanlış kişiye verilmez; tam ad ve numara yalnızca görevli panelinde görünür, öğrenci sayfalarında ad kısaltılmış kalır | ☐ Şeyma ☐ Barış |
| İlan sahibinin "Teslim edildi" işlemi (`MarkResolvedAsync`) onaylı talebi de teslim edildi olarak kaydeder ve bekleyenleri reddeder; Gelen talepler'de onaylı talepte **Teslim ettim** düğmesi | Büro dışı teslim de aynı kayıtla kapanır; iki yol aynı sonuca varır (`IOfficeService` içinde tek yardımcı) | ☐ Şeyma ☐ Barış |
| Teslim kayıtları `/Gorevli/Office/Deliveries` yalnızca büro eşyalarını listeler (en yeni önce, 20'şer); büro dışı teslimler görevli listesine girmez | Büronun kendi defteri; öğrenciler arası teslimin kişisel bilgisi görevliye açılmaz | ☐ Şeyma ☐ Barış |
| API'deki talep yanıtına `deliveredAt` eklendi (sona, geriye uyumlu); yeni bildirim türleri `ItemDelivered`, `ItemAtOffice` | iOS "Teslim edildi" durumunu web ile aynı veriden gösterir | ☐ Şeyma ☐ Barış |
| Migration `OfficeInventoryAndDelivery`: `Items(IsAtOffice, Status)` ve `Claims(DeliveredAt)` indeksleri; teslim eden kullanıcıya yabancı anahtar `Restrict` | Envanter ve teslim listesi sorguları hızlı; görevli hesabı silinse de teslim geçmişi bozulmaz | ☐ Şeyma ☐ Barış |
| Eşleşme `IMatchingService.FindMatchesAsync(itemId, take: 5)`; puan kuralları saf `MatchScorer.Score` içinde (rehber 8.4): aynı bina +35, tarih ±14 gün içinde en çok +25, kelime örtüşmesi (Jaccard × 2, en çok 1) en çok +40; eşik 30 | Kural tek yerde ve veritabanından bağımsız; xUnit ile doğrudan test ediliyor | ☐ Şeyma ☐ Barış |
| Aday havuzu: karşı tür, yayında, aynı kategori, olay tarihi ±14 gün, **başka kişinin** ilanı; puan sırası, eşitlikte tarihi yakın olan, sonra yeni olan | Kişi kendi ilanıyla eşleşmez; aday sayısı küçük olduğu için puanlama bellekte | ☐ Şeyma ☐ Barış |
| Kelimeler Türkçe küçük harfe çevrilir (`tr-TR`: İ→i, I→ı), harf/rakam dışından bölünür, 3 harften kısa ve durak kelimeler (bir, ve, ile, için…) atılır | "SİYAH CÜZDAN" ile "siyah cüzdan" aynı sayılır | ☐ Şeyma ☐ Barış |
| İlan yayına girince (`ApproveAsync` ve büroya eşya kaydı `CreateAtOfficeAsync`) `NotifyMatchesAsync` çalışır: puanı ≥ 60 olan eşleşmelerin sahiplerine `MatchFound` bildirimi; aynı kişiye tek bildirim. Yeni ilanın sahibine eşleşme bildirimi gitmez (detay sayfasında görür) | Rehberdeki kural; büroya kaydedilen eşya onaysız yayına girdiği için orada da tetiklenir | ☐ Şeyma ☐ Barış |
| `GET /api/items/{id}/matches` artık aynı servisi kullanır: en fazla 5 (iskelette 10), ±14 gün (iskelette ±30), puan sırası. Yanıt biçimi değişmedi | 6. haftadaki söz: iOS tarafında değişiklik gerekmez | ☐ Şeyma ☐ Barış |
| Detay sayfasında "Benzer ilanlar" yalnızca yayındaki ilanda; puanı ≥ 60 olanlarda "Güçlü eşleşme" etiketi | Kapalı/onay bekleyen ilan için öneri anlamsız | ☐ Şeyma ☐ Barış |
| Şikâyet tablosu `Reports` (migration `Reports`): sebep `InappropriateContent`/`FakeListing`/`Spam`/`Other`, açıklama (500, "Diğer" için zorunlu), durum `Pending`/`Accepted`/`Dismissed`, inceleyen ve zamanı. `(ItemId, ReporterId)` benzersiz; ilan silinince şikâyetler de silinir | Kişi başı ilan başına bir şikâyet (rehber); kural veritabanında da garanti | ☐ Şeyma ☐ Barış |
| Şikâyet yalnızca yayındaki, başkasına ait ilana; giriş gerekli. Şikâyet edenin adı ilan sahibine gösterilmez, görevliye kısaltılmış ad | Kötüye kullanım bildirimi misilleme korkusu olmadan yapılabilsin | ☐ Şeyma ☐ Barış |
| Görevli/admin `/Gorevli/Reports`: **İlanı kaldır** → ilan `Rejected`, `RejectionReason` "Şikâyet üzerine kaldırıldı: …", aynı ilanın bütün bekleyen şikâyetleri `Accepted` (tek `SaveChanges`), ilan sahibine `ItemRejected`, şikâyet edenlere `ReportReviewed` bildirimi. **Şikâyeti reddet** → `Dismissed`, ilan yayında, şikâyet edene bildirim | Rehberdeki iki seçenek; kaldırılan ilan 4. haftadaki ret akışına düşer (sahibi düzenleyip yeniden onaya gönderebilir) | ☐ Şeyma ☐ Barış |
| Yan menüde "Şikâyetler" ve bekleyen sayısı rozeti (`PendingReportCountViewComponent`) | Onay kuyruğu rozetiyle aynı yaklaşım | ☐ Şeyma ☐ Barış |
| Test projesi `tests/KampusKayipEsya.Tests` (xUnit), çözüme eklendi; `dotnet test` ile çalışır | Rehberdeki depo yapısı ve 7. hafta xUnit maddesi | ☐ Şeyma ☐ Barış |

## Teknik kararlar (8. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| E-posta MailKit ile (`IEmailSender` → `SmtpEmailSender`); yalnızca `ClaimApproved`, `MatchFound`, `ItemArchived`. Tek bağlantı noktası `NotificationService.CreateAsync`; tür listesi ve metin `EmailTemplates`'te | Rehberdeki üç olay; bildirim üreten kod değişmeden e-posta eklendi | ☐ Şeyma ☐ Barış |
| İstek içinde gönderilmez: `EmailQueue` (`Channel`, en çok 500) → `EmailWorker`. Hata olursa 3 deneme, sonra günlüğe; alıcı adresi günlüğe yazılmaz. Uygulama kapanırsa kuyruktakiler kaybolur, bildirim site içinde durur | Yavaş ya da kapalı SMTP kullanıcıyı bekletmez | ☐ Şeyma ☐ Barış |
| Geliştirmede SMTP `localhost:2525` (smtp4dev); diğer ortamlarda `Email:Host` boşsa e-posta kapalı. Kullanıcı adı/şifre user-secrets'ta ve TLS zorunlu. `Email:RedirectAllTo` bütün e-postaları tek adrese yollar | Demo adresleri gerçek üniversite alan adında; denemede yabancıya e-posta gitmesin | ☐ Şeyma ☐ Barış |
| Pasifleştirilen kullanıcıya (`LockoutEnd` 1 günden uzun) e-posta gitmez; hatalı girişten gelen kısa kilit engel değil | Admin panelindeki pasifleştirmeyle uyumlu | ☐ Şeyma ☐ Barış |
| Arşiv kuralı `ArchiveService.Arsivlenebilir`: `Published`, yayına girişi (`ApprovedAt`, yoksa `CreatedAt`) 30 günden eski, `Pending`/`Approved` talebi yok | Süre onaydan sayılır; düzenlenip yeniden onaylanan ilanın süresi baştan başlar | ☐ Şeyma ☐ Barış |
| **Bürodaki eşya arşivlenmez** (rehberdeki kurala ek) | Envanter yalnızca yayındaki ilanları gösteriyor; eşya bürodayken listeden kaybolurdu | ☐ Şeyma ☐ Barış |
| `ArchiveWorker` açılışta ve 6 saatte bir çalışır; kural güncelleme anında yeniden denetlenir | "Şimdi çalıştır" ile aynı anda çalışırsa ya da o arada talep gelirse yanlış arşivleme ve çift bildirim olmaz | ☐ Şeyma ☐ Barış |
| `/Admin/Archive` yalnızca admin: önizleme, gün seçimi (1–365, yalnızca o çalıştırma), onay pencereli "Şimdi çalıştır" | Gösterimde 30 gün beklenemez; kaç ilanın etkileneceği önce görülür | ☐ Şeyma ☐ Barış |
| Kullanıcı silinmez, **pasifleştirilir**: `LockoutEnd = DateTimeOffset.MaxValue`. Aktifleştirme kilidi kaldırır ve hatalı giriş sayacını sıfırlar | İlan, talep, mesaj ve teslim kayıtları kullanıcıya bağlı; silmek geçmişi bozar. Identity'nin kilit alanı giriş, API girişi ve JWT doğrulamasında zaten denetleniyor, yeni sütun gerekmedi | ☐ Şeyma ☐ Barış |
| Her kullanıcının tek rolü vardır; rol değişince eski roller silinip yenisi eklenir | Menü ve yetkiler tek role göre çalışıyor; iki rol karışıklık yaratırdı | ☐ Şeyma ☐ Barış |
| Rol değişikliği ve pasifleştirmede güvenlik damgası yenilenir; çerez doğrulama aralığı 1 dakika (`SecurityStampValidatorOptions`) | Varsayılan 30 dakikada rolü alınan yönetici yarım saat panelde kalırdı. JWT her istekte kilidi denetlediği için API anında kapanır | ☐ Şeyma ☐ Barış |
| Admin kendi rolünü ve durumunu değiştiremez; son aktif yönetici düşürülemez ya da pasifleştirilemez | Panelin yöneticisiz kalması ve kişinin kendini dışarıda bırakması engellenir | ☐ Şeyma ☐ Barış |
| İstatistikler sayfa açılışında veritabanından hesaplanır (`StatsService`), önbellek yok | Veri küçük, sorgular sayım; gösterimde anlık sayı görülür | ☐ Şeyma ☐ Barış |
| Grafikler kütüphanesiz, HTML/CSS ile (`Areas/Admin/Views/Stats`, ipucu için `wwwroot/js/grafik.js`) | CDN yasak; Chart.js gibi bir kütüphane LibMan ile eklenebilirdi ama dört çubuk grafik için gereksiz. Sunucu tarafında çizildiği için JavaScript kapalıyken de görünür | ☐ Şeyma ☐ Barış |
| Haftalık grafikte kayıp kırmızı, bulundu yeşil; renk körlüğü için gösterge, sabit sıra ve tablo görünümü. Tek seri grafikler tek renk | Kırmızı-yeşil çifti renk körlüğünde zayıf ayrışıyor (doğrulama aracıyla ölçüldü); ayrım yalnızca renge bırakılmadı | ☐ Şeyma ☐ Barış |

## Teknik kararlar (9. hafta)

| Karar | Gerekçe | Onay |
|---|---|---|
| Demo verisinin bütün tarihleri yükleme anına göre hesaplanır; yayındaki ilanlar en fazla 6 günlük, eski olanlar yalnızca teslim edilmiş, arşivlenmiş ya da reddedilmiş | Sabit tarihli veri 30 günlük arşivlemeye takılıp gösterim günü aramadan kaybolurdu | ☐ Şeyma ☐ Barış |
| `DemoData:Reset=true`: demo öğrencilerini, onlara bağlı her şeyi ve görevlinin büro ilanlarını silip yeniden yükler; diğer kullanıcılara dokunmaz | Prova sırasında değişen veri gösterimden hemen önce tek komutla temiz hale gelir | ☐ Şeyma ☐ Barış |
| Demo verisi gösterim akışının her adımını hazır tutar: canlı eşleşme için kayıp ilan, bekleyen talep, sohbet geçmişi, teslime hazır büro eşyası, bekleyen şikâyet, grafikler için 70 güne yayılan geçmiş | Gösterimde veri hazırlamaya zaman harcanmaz; her ekran dolu görünür | ☐ Şeyma ☐ Barış |
| Servis testleri gerçek `AppDbContext` ile bellek içi SQLite üzerinde (`Microsoft.EntityFrameworkCore.Sqlite`, yalnızca test projesinde) | SQL Server gerektirmeden ilişkiler ve filtreli benzersiz indeks de sınanır; EF InMemory sağlayıcısı indeks ve ilişki kurallarını uygulamaz | ☐ Şeyma ☐ Barış |
| Bildirim servisi testlerde sahte (`SahteBildirim`) ile değiştirilir; testler kime hangi bildirimin gittiğini doğrular | SignalR ve e-posta kuyruğu test dışında kalır, testler hızlı ve kararlı | ☐ Şeyma ☐ Barış |
| 9. haftada yeni özellik eklenmedi (özellik dondurma); yalnızca demo verisi, testler ve belgeler | Rehberdeki 9. hafta kuralı | ☐ Şeyma ☐ Barış |
