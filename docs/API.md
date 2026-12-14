# API Sözleşmesi

iOS projesi (BLM4587) bu uçları kullanır. Bir uç değişecekse önce diğer üyeye haber verilir.

## Genel kurallar

- Tüm uçlar `/api` altında.
- JSON alan adları `camelCase`.
- Kimlik doğrulama: `Authorization: Bearer <jwt>`.
- Liste yanıtı: `{ items, page, pageSize, totalCount }`.
- Hata yanıtı: `ProblemDetails`.
- Tarihler ISO 8601, UTC.
- Fotoğraf adresleri mutlak URL.
- Enum'lar metin olarak döner: `ItemType` = `Lost`, `Found` · `ItemStatus` = `Pending`, `Published`, `Rejected`, `Resolved`, `Archived`.
- Kategori `icon` alanı Bootstrap Icons adıdır (`bi-phone`, `bi-key`…).

## Uçlar

| Uç | Yöntem | Yazan | Web haftası | iOS ihtiyacı | Durum |
|---|---|---|---|---|---|
| `/api/auth/register` | POST | Şeyma | 3 (ek) | 3. hafta | ✅ |
| `/api/auth/login` | POST | Şeyma | 3 | 3. hafta | ✅ |
| `/api/auth/me` | GET | Şeyma | 3 (ek) | 3. hafta | ✅ |
| `/api/categories` | GET | Şeyma | 3 | 3. hafta | ✅ |
| `/api/locations` | GET | Şeyma | 3 (ek) | 3. hafta | ✅ |
| `/api/items` | GET (filtreli, sayfalı) | Şeyma | 3 | 3. hafta | ✅ |
| `/api/items/{id}` | GET | Şeyma | 3 | 4. hafta | ✅ |
| `/api/items` | POST | Şeyma | 3 | 5. hafta | ✅ |
| `/api/items/{id}` | PUT / DELETE | Şeyma | 3 | 6. hafta | ✅ |
| `/api/items/mine` | GET | Barış | 4 (ek) | 6. hafta | ✅ |
| `/api/items/{id}/photos` | POST (multipart, `files`) | Barış | 4 (ek) | 5. hafta | ✅ |
| `/api/items/{id}/claims` | POST | Şeyma | 5 | 6. hafta | ✅ |
| `/api/claims/mine` · `/incoming` | GET | Şeyma | 5 | 6. hafta | ✅ |
| `/api/claims/{id}/approve` · `/reject` | POST | Şeyma | 5 | 6. hafta | ✅ |
| `/api/items/{id}/matches` | GET | Şeyma | 6 iskelet (ek) / 7 tam | 6. hafta | ✅ |
| `/api/claims/{id}/messages` | GET (`?before=&take=`) | Barış | 6 (ek) | 7. hafta | ✅ |
| `/api/claims/{id}/messages/read` | POST | Barış | 6 (ek) | 7. hafta | ✅ |
| `/api/notifications` · `/unread-count` | GET | Barış | 6 (ek) | 7. hafta | ✅ |
| `/api/notifications/{id}/read` · `/read-all` | POST | Barış | 6 (ek) | 7. hafta | ✅ |
| `/hubs/chat` | SignalR | Barış | 6 | 7. hafta | ✅ |

Durum: ⏳ yazılmadı · 🚧 yapılıyor · ✅ `main`'de, Swagger'da denendi

## Kimlik doğrulama ve ilan uçları

Token 24 saat geçerlidir (`Jwt:ExpiresMinutes`); yenileme ucu yok, süresi dolunca tekrar giriş yapılır. Kilitlenen kullanıcının eski token'ı da 401 alır. Token claim'leri: `sub` (kullanıcı Id), `email`, `unique_name` (ad soyad), `role`.

**Bağlantı:** iPhone aynı ağdaki bilgisayara `dotnet run --launch-profile ag` ile açılan `http://<bilgisayarın-IP'si>:5080` adresinden bağlanır. Tarayıcıdan (Flutter web) gelen isteklere geliştirmede `localhost`'un her portu için CORS açıktır; başka kökenler `appsettings.json` → `Cors:AllowedOrigins` listesine eklenir. Güncel şema: [`docs/swagger.json`](swagger.json).

| Uç | Giriş | Gövde | Başarılı yanıt |
|---|---|---|---|
| `POST /api/auth/register` | — | `{ fullName, studentNo?, email, password }` | 201 `{ token, expiresAt, user }` |
| `POST /api/auth/login` | — | `{ email, password }` | 200 `{ token, expiresAt, user }` |
| `GET /api/auth/me` | gerekli | — | 200 `{ id, email, fullName, studentNo, roles }` |
| `GET /api/categories` | — | — | 200 `[{ id, name, icon }]` |
| `GET /api/locations` | — | — | 200 `[{ id, building, floorOrRoom, latitude, longitude }]` |
| `GET /api/items` | — | sorgu: `q, type, categoryId, locationId, from, to, page=1, pageSize=20` (en fazla 50) | 200 liste yanıtı; yalnızca `Published` |
| `GET /api/items/{id}` | isteğe bağlı | — | 200 ilan detayı |
| `POST /api/items` | gerekli | `{ type, title, categoryId, locationId, eventDate, description, verificationQuestion? }` | 201 ilan detayı, `Pending` |
| `PUT /api/items/{id}` | sahibi / görevli | `POST` ile aynı | 200 ilan detayı |
| `DELETE /api/items/{id}` | sahibi / görevli | — | 204 |
| `GET /api/items/mine` | gerekli | sorgu: `status?, page=1, pageSize=20` (en fazla 50) | 200 liste yanıtı; kullanıcının **tüm durumlardaki** ilanları |
| `POST /api/items/{id}/photos` | yalnızca sahibi | `multipart/form-data`, alan adı `files` (bir ya da birden çok dosya) | 200 ilan detayı (`photoUrls` güncel) |
| `GET /api/items/{id}/matches` | isteğe bağlı | — | 200 dizi (liste öğesi), en fazla 5, en benzeri önce; benzer ilan yoksa `[]` |

**Eşleşme (`/matches`, 7. hafta):** aday havuzu karşı tür (`Lost` ↔ `Found`), yayında, aynı kategori, olay tarihi ±14 gün, başka kişinin ilanı. Puan 0–100: aynı bina +35, tarih yakınlığı en çok +25, başlık/açıklama kelime örtüşmesi en çok +40; 30'un altı dönmez. Yanıt biçimi 6. haftadaki iskeletle aynı (liste öğesi dizisi); puan alanı yanıtta yok. Onay bekleyen/görülemeyen ilan için 404. Yeni bildirim türleri: `MatchFound` (bağlantı yeni ilanın `/items/{id}` sayfası), `ReportReviewed`. 8. haftada eklenen: `ItemArchived` (ilan 30 gün işlem görmediği için arşivlendi; bağlantı `/items/{id}`).

- Liste öğesi: `{ id, type, status, title, categoryId, categoryName, categoryIcon, locationId, locationName, eventDate, createdAt, coverPhotoUrl }`.
- İlan detayı: liste alanları (`coverPhotoUrl` hariç) + `{ description, isAtOffice, ownerName, isOwner, verificationQuestion, rejectionReason, photoUrls }`. `rejectionReason` yalnızca sahibine ve görevliye dolu gelir. `verificationQuestion` sahibine, görevliye ve talep açabilecek giriş yapmış kullanıcıya (yayındaki `Found` ilan) dolu gelir; `rejectionReason` yalnızca `Rejected` ilanda doludur.
- Eşleşmeler (iskelet): aynı kategori, karşı tür (`Lost` ↔ `Found`), yayındaki ilanlar, olay tarihi ±30 gün; en yakın tarih, sonra aynı bina önce. İlanın sahibinin kendi ilanları dönmez. Görülemeyen ilan için 404. 7. haftada metin benzerliği eklenecek.
- `eventDate`, `from`, `to` `YYYY-MM-DD` olarak gönderilir; saat dikkate alınmaz.
- `verificationQuestion`, `Found` ilanda zorunludur.
- Sahibi ilanı düzenleyince ilan yeniden `Pending` olur; görevlinin düzenlemesi durumu değiştirmez.
- Fotoğraf kuralları web formuyla aynı (`PhotoService`): ilan başına toplam en fazla 5, her biri en fazla 5 MB, yalnızca JPG/PNG; dosya içeriği de kontrol edilir. Hatalar `errors.files` altında döner. Sahibi yayındaki ilana fotoğraf eklerse ilan yeniden `Pending` olur.
- Hata kodları: 400 doğrulama (`errors`) · 401 oturum yok ya da giriş hatalı · 403 yetki yok · 404 ilan yok ya da görme yetkisi yok · 409 `Resolved`/`Archived` ilan değiştirilemez.

## Talep uçları

| Uç | Giriş | Gövde | Başarılı yanıt |
|---|---|---|---|
| `POST /api/items/{id}/claims` | gerekli | `{ verificationAnswer, message? }` | 201 talep |
| `GET /api/claims/mine` | gerekli | sorgu: `status?, page=1, pageSize=20` (en fazla 50) | 200 liste yanıtı; kullanıcının gönderdiği talepler (geri çekilenler dahil) |
| `GET /api/claims/incoming` | gerekli | sorgu: `status?, page=1, pageSize=20` | 200 liste yanıtı; kullanıcının karar verebileceği talepler, yanıt bekleyenler önce (geri çekilenler hariç) |
| `POST /api/claims/{id}/approve` | karar yetkisi | — | 200 talep, `Approved` |
| `POST /api/claims/{id}/reject` | karar yetkisi | — | 200 talep, `Rejected` |

- Talep: `{ id, status, itemId, itemTitle, itemStatus, itemCoverPhotoUrl, verificationQuestion, verificationAnswer, message, claimantName, isMine, canDecide, createdAt, decidedAt, deliveredAt }`. `deliveredAt` teslim kaydı yapılınca dolar (talep `Approved` kalır, ilan `Resolved` olur); iOS bunu "Teslim edildi" olarak gösterir. `claimantName` kısaltılmış addır (ör. "Mehmet K."); e-posta ve kullanıcı Id'si dönmez.
- `ClaimStatus` = `Pending`, `Approved`, `Rejected`, `Cancelled` (geri çekildi).
- Talep yalnızca yayındaki `Found` ilana açılır; `verificationAnswer` 2–300, `message` en fazla 500 karakter.
- **Karar yetkisi:** ilan bürodaysa (`isAtOffice`) görevli/admin, değilse ilan sahibi. Görevlinin `incoming` listesinde büro ilanlarının talepleri de vardır. `canDecide` alanı bu kuralı ve talebin `Pending` olmasını yansıtır.
- Bir ilanda aynı anda tek `Approved` talep olabilir. Yalnızca `Pending` talebe ve `Published` ilanda karar verilir.
- Hata kodları: 400 doğrulama ya da kendi ilanına talep · 401 oturum yok · 404 ilan/talep yok, talep açılamaz ya da karar yetkisi yok · 409 mükerrer talep, talep artık yanıt beklemiyor, ilan yayında değil ya da başka talep onaylanmış.

## Mesaj uçları

| Uç | Giriş | Gövde | Başarılı yanıt |
|---|---|---|---|
| `GET /api/claims/{id}/messages` | sohbetin tarafı | sorgu: `before?` (ISO 8601), `take=50` (1–100) | 200 mesaj dizisi, **eskiden yeniye**; `before` verilirse o andan önceki en fazla `take` mesaj (yukarı kaydırınca eski mesajlar) |
| `POST /api/claims/{id}/messages/read` | sohbetin tarafı | — | 204; karşı tarafın bu sohbetteki mesajları okundu sayılır |

- Mesaj: `{ id, claimId, senderId, senderName, text, sentAt }` (hub'daki `ReceiveMessage` ile aynı). `senderName` kısaltılmış addır; büro ilanında görevlinin mesajı `"Kayıp Eşya Bürosu"` adıyla gelir.
- Sohbet yalnızca **onaylı** talepte açılır; taraflar talep eden ve karar verebilecek kişidir. Taraf olmayana 404.
- Mesaj göndermek REST ile değil hub ile yapılır (`SendMessage`).

## Bildirim uçları

| Uç | Giriş | Gövde | Başarılı yanıt |
|---|---|---|---|
| `GET /api/notifications` | gerekli | sorgu: `page=1, pageSize=20` (en fazla 50) | 200 liste yanıtı, en yeni önce |
| `GET /api/notifications/unread-count` | gerekli | — | 200 `{ count }` |
| `POST /api/notifications/{id}/read` | bildirimin sahibi | — | 200 bildirim (`isRead: true`); başkasının bildirimi 404 |
| `POST /api/notifications/read-all` | gerekli | — | 204 |

- Bildirim: `{ id, type, content, linkUrl, createdAt, isRead }`.
- `NotificationType` = `ItemApproved`, `ItemRejected`, `ClaimReceived`, `ClaimApproved`, `ClaimRejected`, `MessageReceived`, `ItemDelivered` (eşya teslim edildi), `ItemAtOffice` (eşya büroya alındı).
- `linkUrl` sitedeki göreli adres (`/items/{id}`, `/gelen-talepler`, `/taleplerim`, `/claims/{id}/chat`); iOS bunu kendi ekranına eşler.
- Aynı sohbetten art arda gelen mesajlar tek okunmamış `MessageReceived` bildiriminde toplanır (içerik ve zaman güncellenir).

## SignalR hub (`/hubs/chat`)

| Yön | Ad | Veri |
|---|---|---|
| İstemci → Sunucu | `JoinClaim` | `claimId` |
| İstemci → Sunucu | `SendMessage` | `claimId, text` |
| Sunucu → İstemci | `ReceiveMessage` | `{ id, claimId, senderId, senderName, text, sentAt }` |
| İstemci → Sunucu | `MarkRead` | `claimId` (karşı tarafın mesajlarını okundu sayar) |
| Sunucu → İstemci | `Notify` | `{ id, type, content, linkUrl, createdAt, isRead }` |

WebSocket başlık gönderemediği için iOS istemcisi token'ı `?access_token=<jwt>` sorgu dizesiyle verir. Web sayfaları çerezle bağlanır.

- Bağlantı giriş ister; anonim bağlantı 401 alır.
- `JoinClaim` ve `SendMessage` her çağrıda kullanıcının sohbetin tarafı olduğunu kontrol eder; değilse `HubException` ("Bu sohbet bulunamadı ya da sohbete erişiminiz yok."). `JoinClaim` sohbeti okundu sayar.
- `SendMessage`: metin kırpılır; boşsa "Boş mesaj gönderilemez.", 1000 karakteri aşarsa hata. Mesaj kaydedilir, sohbete katılmış herkese `ReceiveMessage` gider, karşı tarafa `MessageReceived` bildirimi oluşur (büro ilanında görevlilere).
- `Notify` kullanıcıya bağlı tüm cihazlara gider (her bildirim kaydında).
