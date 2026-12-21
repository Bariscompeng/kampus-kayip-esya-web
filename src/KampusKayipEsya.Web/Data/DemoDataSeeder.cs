using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Models.Enums;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KampusKayipEsya.Web.Data;

public static class DemoDataSeeder
{
    private const int Gorevli = -1;

    private record DemoKullanici(string Email, string FullName, string StudentNo);

    private record DemoIlan(string Anahtar, ItemType Type, string Title, string Description, string Category, string Building, string? FloorOrRoom,
        int GunOnce, ItemStatus Status, int Sahip, string? Soru = null, bool Buroda = false, string? RetSebebi = null);

    private record DemoTalep(string Ilan, int TalepEden, string Cevap, ClaimStatus Status, int GunOnce, string? Not = null, int? TeslimGunOnce = null,
        string? TeslimNotu = null);

    private record DemoMesaj(int Gonderen, string Metin, int DakikaOnce, bool Okundu);

    private record DemoBildirim(int Kullanici, NotificationType Type, string Icerik, string? Ilan, string? Baglanti, int SaatOnce, bool Okundu);

    private static readonly DemoKullanici[] Kullanicilar =
    [
        new("ayse.yilmaz@ogrenci.ankara.edu.tr", "Ayşe Yılmaz", "23290001"),
        new("mehmet.kaya@ogrenci.ankara.edu.tr", "Mehmet Kaya", "23290002"),
        new("zeynep.demir@ogrenci.ankara.edu.tr", "Zeynep Demir", "23290003"),
        new("can.ozturk@ogrenci.ankara.edu.tr", "Can Öztürk", "23290004")
    ];

    private static readonly DemoIlan[] Ilanlar =
    [
        new("cuzdan", ItemType.Found, "Siyah deri cüzdan", "Amfinin arka sıralarında yerde buldum. İçinde öğrenci kartı ve banka kartları var, başka bir şeye dokunmadım.",
            "Cüzdan", "Merkezi Derslik", "Amfi", 1, ItemStatus.Published, 0, "Cüzdandaki banka kartı hangi bankaya ait?"),
        new("kulaklikKutusu", ItemType.Found, "Beyaz kablosuz kulaklık kutusu", "Kütüphane ikinci katta, pencere kenarındaki masada şarj kutusu kalmış. Kutunun içinde iki kulaklık da var.",
            "Elektronik", "Kütüphane", null, 2, ItemStatus.Published, 1, "Kutunun arkasında ne tür bir çıkartma var?"),
        new("anahtarlik", ItemType.Found, "Kırmızı deri anahtarlık", "Yemekhane çıkışındaki bankta buldum. Anahtarlıkta birkaç anahtar ve küçük bir el feneri var.",
            "Anahtar", "Yemekhane", null, 3, ItemStatus.Published, 2, "Anahtarlıkta kaç anahtar var?"),
        new("kimlik", ItemType.Found, "Öğrenci kimlik kartı", "Kantinde kasa önünde yerde duruyordu. Kartın sahibi ilanı görünce büroya ya da bana ulaşabilir.",
            "Kimlik/Kart", "Kantin", null, 1, ItemStatus.Published, 3, "Kartın üzerindeki öğrenci numarasının son dört hanesi nedir?"),
        new("mont", ItemType.Found, "Lacivert şişme mont", "Spor salonunun soyunma odasında askıda unutulmuş. Erkek modeli, L beden.",
            "Giyim", "Spor Salonu", null, 4, ItemStatus.Published, 0, "Montun iç cebinde ne vardı?"),
        new("lineer", ItemType.Found, "Lineer Cebir ders kitabı", "Mühendislik birinci kattaki dersliklerden birinde sırada kalmış. Kenarlarında kurşun kalem notlar var.",
            "Kitap", "Mühendislik Fakültesi", "1. kat", 0, ItemStatus.Pending, 1, "Kitabın ilk sayfasında hangi isim yazıyor?"),
        new("sarj", ItemType.Found, "Gri laptop şarj aleti", "Mühendislik zemin kattaki çalışma alanında prizde takılı kalmış.",
            "Elektronik", "Mühendislik Fakültesi", "Zemin kat", 2, ItemStatus.Published, 3, "Şarj aletinin markası ve gücü (watt) nedir?"),
        new("termos", ItemType.Found, "Yeşil çelik termos", "Kütüphane girişindeki dolapların üstünde buldum.",
            "Diğer", "Kütüphane", null, 9, ItemStatus.Resolved, 0, "Termosun üzerinde hangi yazı var?"),
        new("ilanKitap", ItemType.Found, "İkinci el ders kitapları uygun fiyata", "Bulduğum bir şey yok, elimdeki ders kitaplarını satıyorum. Fiyat için mesaj atın, kantinde teslim ederim.",
            "Kitap", "Kantin", null, 1, ItemStatus.Published, 3, "Hangi dersin kitabını arıyorsun?"),
        new("semsiye", ItemType.Found, "Siyah katlanır şemsiye", "Güvenlik kulübesinin önünde unutulmuştu, kayıp eşya bürosunda duruyor.",
            "Diğer", "Güvenlik / Kayıp Eşya Bürosu", null, 6, ItemStatus.Published, Gorevli, "Şemsiyenin sapı ne renk?", Buroda: true),
        new("saat", ItemType.Found, "Gümüş kol saati", "Spor salonunun duş bölümünde bankın üstünde bırakılmış, büroya getirildi.",
            "Diğer", "Spor Salonu", null, 5, ItemStatus.Published, Gorevli, "Saatin kayışı hangi malzemeden ve arkasında ne yazıyor?", Buroda: true),
        new("powerbank", ItemType.Found, "Siyah powerbank", "Yemekhanede masada şarj kablosuyla birlikte kalmış, büroya teslim edildi.",
            "Elektronik", "Yemekhane", null, 3, ItemStatus.Published, Gorevli, "Powerbank'in kapasitesi ve üzerindeki çıkartma nedir?", Buroda: true),
        new("kulaklik", ItemType.Lost, "Siyah kablosuz kulaklık", "Kantinde öğle arasında masada unuttum. Kulaklıklar siyah, kutusunda küçük bir çizik var.",
            "Elektronik", "Kantin", null, 1, ItemStatus.Published, 1),
        new("matara", ItemType.Lost, "Mavi çelik su matarası", "Kütüphane ikinci katta çalışırken masada unuttum. Mavi renkli çelik matara, üzerinde dağ çıkartması var.",
            "Diğer", "Kütüphane", null, 1, ItemStatus.Published, 1),
        new("gozluk", ItemType.Lost, "Kahverengi çerçeveli gözlük", "Merkezi derslikteki amfide ders sonrası kılıfıyla birlikte kaybettim. Kılıf lacivert.",
            "Diğer", "Merkezi Derslik", "Amfi", 3, ItemStatus.Published, 2),
        new("hesap", ItemType.Lost, "Bilimsel hesap makinesi", "Mühendislik birinci kattaki sınavdan sonra sırada unutmuşum. Arkasında adımın baş harfleri yazılı.",
            "Elektronik", "Mühendislik Fakültesi", "1. kat", 2, ItemStatus.Published, 3),
        new("canta", ItemType.Lost, "Gri sırt çantası", "Spor salonunun girişinde bıraktığım çanta kayboldu. İçinde spor kıyafetleri ve bir su şişesi var.",
            "Diğer", "Spor Salonu", null, 5, ItemStatus.Published, 0),
        new("usb", ItemType.Lost, "32 GB USB bellek", "Kütüphanedeki bilgisayarlardan birinde takılı unuttum. Mavi kapaklı, içinde bitirme projem var.",
            "Elektronik", "Kütüphane", null, 0, ItemStatus.Pending, 1),
        new("banka", ItemType.Lost, "Banka kartı", "Yemekhanede ödeme yaptıktan sonra kartımı kaybettim. Kartı iptal ettirdim ama bulan olursa haber versin.",
            "Kimlik/Kart", "Yemekhane", null, 2, ItemStatus.Published, 2),
        new("atki", ItemType.Lost, "Bordo yün atkı", "Yemekhaneden çıkarken düşürmüş olabilirim. El örgüsü, uçlarında püskül var.",
            "Giyim", "Yemekhane", null, 1, ItemStatus.Pending, 3),
        new("defter", ItemType.Lost, "Algoritmalar ders defteri", "Merkezi derslikte kalmış olmalı. Mavi spiralli defter, kapağında adım yazıyor.",
            "Kitap", "Merkezi Derslik", "Amfi", 4, ItemStatus.Published, 0),
        new("bere", ItemType.Lost, "Bere", "Bere.", "Giyim", "Kantin", null, 7, ItemStatus.Rejected, 1,
            RetSebebi: "Açıklama çok kısa; berenin rengini ve nerede kaybettiğini yazıp yeniden gönderin."),
        new("kalemKutusu", ItemType.Found, "Lacivert kalem kutusu", "Mühendislik zemin katta merdiven altında bulundu, büroya getirildi.",
            "Diğer", "Mühendislik Fakültesi", "Zemin kat", 62, ItemStatus.Resolved, Gorevli, "Kalem kutusunun içinde ne var?", Buroda: true),
        new("sapka", ItemType.Found, "Siyah şapka", "Yemekhane girişindeki askılıkta kalmış.",
            "Giyim", "Yemekhane", null, 55, ItemStatus.Archived, 0, "Şapkanın önünde hangi logo var?"),
        new("hirka", ItemType.Lost, "Gri hırka", "Kütüphanede sandalyenin arkasında unuttum, düğmeli gri hırka.",
            "Giyim", "Kütüphane", null, 68, ItemStatus.Archived, 0),
        new("arabaAnahtari", ItemType.Found, "Araç anahtarı", "Otopark tarafındaki kantin girişinde bulundu, büroya getirildi.",
            "Anahtar", "Kantin", null, 48, ItemStatus.Resolved, Gorevli, "Anahtar hangi marka araca ait?", Buroda: true),
        new("kedi", ItemType.Lost, "Kayıp kedi", "Kampüste turuncu bir kedi kayboldu, gören haber versin.",
            "Diğer", "Kantin", null, 44, ItemStatus.Rejected, 3, RetSebebi: "Bu sistem yalnızca eşya içindir; hayvanlar için öğrenci topluluğunun duyuru panosunu kullanın."),
        new("kalemlik", ItemType.Lost, "Kırmızı kalemlik", "Merkezi derslikte sınav sırasında yanımdaydı, sonra bulamadım.",
            "Diğer", "Merkezi Derslik", "Amfi", 40, ItemStatus.Archived, 2),
        new("kilif", ItemType.Found, "Pembe telefon kılıfı", "Spor salonunun tribününde buldum, içinde bir otobüs kartı var.",
            "Elektronik", "Spor Salonu", null, 35, ItemStatus.Resolved, 1, "Kılıfın içindeki kartın rengi ne?"),
        new("eskiKart", ItemType.Found, "Öğrenci kartı", "Kütüphane turnikelerinin yanında bulundu, büroya getirildi.",
            "Kimlik/Kart", "Kütüphane", null, 26, ItemStatus.Resolved, Gorevli, "Kartın üzerindeki bölüm adı nedir?", Buroda: true)
    ];

    private static readonly DemoTalep[] Talepler =
    [
        new("cuzdan", 3, "Ziraat Bankası", ClaimStatus.Pending, 0, "Cüzdanın içinde ayrıca bir sinema bileti olmalı."),
        new("kulaklikKutusu", 2, "Mor, ay şeklinde bir çıkartma", ClaimStatus.Approved, 2),
        new("anahtarlik", 0, "İki anahtar", ClaimStatus.Rejected, 3),
        new("anahtarlik", 1, "Dört anahtar ve bir fener", ClaimStatus.Cancelled, 2),
        new("semsiye", 3, "Ahşap, kahverengi sap", ClaimStatus.Approved, 4, "Dersten sonra büroya uğrayabilirim."),
        new("saat", 0, "Metal kayış, arkasında A.Y. yazıyor", ClaimStatus.Pending, 1),
        new("termos", 1, "Hacettepe Kütüphanesi yazıyor", ClaimStatus.Approved, 9, TeslimGunOnce: 7),
        new("kalemKutusu", 2, "Kurşun kalemler ve bir pergel", ClaimStatus.Approved, 61, TeslimGunOnce: 58, TeslimNotu: "Öğrenci kartı kontrol edildi."),
        new("arabaAnahtari", 3, "Renault", ClaimStatus.Approved, 47, TeslimGunOnce: 45, TeslimNotu: "Kimlik ve araç ruhsatı görüldü."),
        new("kilif", 0, "Mavi bir otobüs kartı", ClaimStatus.Approved, 34, TeslimGunOnce: 33),
        new("eskiKart", 1, "Bilgisayar Mühendisliği", ClaimStatus.Approved, 25, TeslimGunOnce: 24, TeslimNotu: "Fotoğraf eşleşti.")
    ];

    private static readonly DemoMesaj[] Sohbet =
    [
        new(2, "Merhaba, bu kulaklık kutusu benim. Kütüphanede ders çalışırken unutmuşum.", 1500, true),
        new(1, "Merhaba! Çıkartmayı doğru bildin, talebini onayladım. Ne zaman almak istersin?", 1440, true),
        new(2, "Yarın 12.30'da kütüphane girişinde olabilir misin?", 1420, true),
        new(1, "Olur, girişteki bankların orada beklerim.", 1400, true),
        new(2, "Çok teşekkür ederim, öğrenci kartımı da getiririm.", 1390, true),
        new(1, "Tamam, görüşürüz. Kutu çantamda duruyor.", 40, false)
    ];

    private static readonly DemoBildirim[] Bildirimler =
    [
        new(1, NotificationType.ItemRejected, "\"Bere\" ilanınız reddedildi: Açıklama çok kısa; berenin rengini ve nerede kaybettiğini yazıp yeniden gönderin.", "bere", null, 160, true),
        new(0, NotificationType.ClaimRejected, "\"Kırmızı deri anahtarlık\" ilanı için talebiniz reddedildi.", null, "/taleplerim", 60, true),
        new(2, NotificationType.ClaimApproved, "\"Beyaz kablosuz kulaklık kutusu\" ilanı için talebiniz onaylandı.", null, "/taleplerim", 25, true),
        new(3, NotificationType.ClaimApproved, "\"Siyah katlanır şemsiye\" ilanı için talebiniz onaylandı.", null, "/taleplerim", 20, false),
        new(Gorevli, NotificationType.ClaimReceived, "\"Gümüş kol saati\" ilanınıza bir sahiplenme talebi geldi.", null, "/gelen-talepler", 18, false),
        new(0, NotificationType.ClaimReceived, "\"Siyah deri cüzdan\" ilanınıza bir sahiplenme talebi geldi.", null, "/gelen-talepler", 3, false)
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var photoService = scope.ServiceProvider.GetRequiredService<IPhotoService>();
        var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DemoDataSeeder));

        var sifre = config["DemoData:Password"];
        if (string.IsNullOrWhiteSpace(sifre))
        {
            log.LogWarning("Demo verisi yüklenmedi: user-secrets'ta DemoData:Password girilmeli.");
            return;
        }

        var gorevli = (await userManager.GetUsersInRoleAsync(Roles.Gorevli)).OrderBy(u => u.CreatedAt).FirstOrDefault()
            ?? (await userManager.GetUsersInRoleAsync(Roles.Admin)).OrderBy(u => u.CreatedAt).FirstOrDefault();
        if (gorevli is null)
        {
            log.LogWarning("Demo verisi yüklenmedi: önce görevli ya da admin hesabı oluşmalı (Seed:Gorevli:Password).");
            return;
        }

        if (await userManager.FindByEmailAsync(Kullanicilar[0].Email) is not null)
        {
            if (!config.GetValue<bool>("DemoData:Reset"))
            {
                log.LogInformation("Demo verisi zaten yüklü; tekrar eklenmedi. Yenilemek için DemoData:Reset=true.");
                return;
            }
            await TemizleAsync(context, userManager, photoService, gorevli.Id, log);
        }

        var ogrenciler = new List<AppUser>();
        foreach (var k in Kullanicilar)
        {
            var kullanici = new AppUser
            {
                UserName = k.Email, Email = k.Email, EmailConfirmed = true, FullName = k.FullName, StudentNo = k.StudentNo,
                CreatedAt = DateTime.UtcNow.AddDays(-75)
            };
            var sonuc = await userManager.CreateAsync(kullanici, sifre);
            if (!sonuc.Succeeded)
            {
                log.LogError("Demo kullanıcısı oluşturulamadı ({Email}): {Hatalar}", k.Email,
                    string.Join(" ", sonuc.Errors.Select(e => e.Description)));
                return;
            }
            await userManager.AddToRoleAsync(kullanici, Roles.Ogrenci);
            ogrenciler.Add(kullanici);
        }

        string KimlikOf(int sira) => sira == Gorevli ? gorevli.Id : ogrenciler[sira].Id;

        var kategoriler = await context.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);
        var konumlar = await context.Locations.ToListAsync();
        var simdi = DateTime.UtcNow;

        var ilanlar = new Dictionary<string, Item>();
        for (var i = 0; i < Ilanlar.Length; i++)
        {
            var d = Ilanlar[i];
            var konum = konumlar.FirstOrDefault(l => l.Building == d.Building && l.FloorOrRoom == d.FloorOrRoom);
            if (!kategoriler.TryGetValue(d.Category, out var kategoriId) || konum is null)
            {
                log.LogWarning("Demo ilanı atlandı, kategori ya da konum yok: {Baslik}", d.Title);
                continue;
            }

            var olusturma = simdi.AddDays(-d.GunOnce).AddHours(-(i % 6) - 1);
            var gorevliKaydetti = d.Sahip == Gorevli;
            var karara = d.Status is not ItemStatus.Pending;
            var ilan = new Item
            {
                Type = d.Type,
                Title = d.Title,
                Description = d.Description,
                EventDate = DateTime.Today.AddDays(-d.GunOnce),
                Status = d.Status,
                VerificationQuestion = d.Type == ItemType.Found ? d.Soru : null,
                IsAtOffice = d.Buroda,
                OfficeReceivedAt = d.Buroda ? olusturma : null,
                CategoryId = kategoriId,
                LocationId = konum.Id,
                OwnerId = KimlikOf(d.Sahip),
                CreatedAt = olusturma,
                ApprovedById = karara ? gorevli.Id : null,
                ApprovedAt = karara ? (gorevliKaydetti ? olusturma : olusturma.AddHours(2)) : null,
                RejectionReason = d.RetSebebi
            };
            context.Items.Add(ilan);
            ilanlar[d.Anahtar] = ilan;
        }
        await context.SaveChangesAsync();

        var talepler = new List<ItemClaim>();
        foreach (var t in Talepler)
        {
            if (!ilanlar.TryGetValue(t.Ilan, out var ilan)) continue;
            var olusturma = simdi.AddDays(-t.GunOnce).AddHours(-1);
            var teslim = t.TeslimGunOnce is int g ? simdi.AddDays(-g) : (DateTime?)null;
            var talep = new ItemClaim
            {
                ItemId = ilan.Id,
                ClaimantId = ogrenciler[t.TalepEden].Id,
                VerificationAnswer = t.Cevap,
                Message = t.Not,
                Status = t.Status,
                CreatedAt = olusturma,
                DecidedAt = t.Status is ClaimStatus.Approved or ClaimStatus.Rejected ? olusturma.AddHours(3) : null,
                DeliveredAt = teslim,
                DeliveredById = teslim is null ? null : ilan.OwnerId,
                DeliveryNote = t.TeslimNotu
            };
            context.Claims.Add(talep);
            talepler.Add(talep);
        }

        if (ilanlar.TryGetValue("ilanKitap", out var supheli))
        {
            context.Reports.Add(new Report
            {
                ItemId = supheli.Id, ReporterId = ogrenciler[2].Id, Reason = ReportReason.Spam,
                Description = "Bu bir kayıp eşya değil, satış ilanı.", CreatedAt = simdi.AddHours(-6)
            });
            context.Reports.Add(new Report
            {
                ItemId = supheli.Id, ReporterId = ogrenciler[0].Id, Reason = ReportReason.FakeListing, CreatedAt = simdi.AddHours(-2)
            });
        }
        await context.SaveChangesAsync();

        var sohbetTalebi = talepler.FirstOrDefault(c => ilanlar.TryGetValue("kulaklikKutusu", out var k) && c.ItemId == k.Id);
        if (sohbetTalebi is not null)
        {
            foreach (var m in Sohbet)
            {
                var gonderme = simdi.AddMinutes(-m.DakikaOnce);
                context.Messages.Add(new ChatMessage
                {
                    ClaimId = sohbetTalebi.Id, SenderId = KimlikOf(m.Gonderen), Text = m.Metin, SentAt = gonderme,
                    ReadAt = m.Okundu ? gonderme.AddMinutes(5) : null
                });
            }
            var son = Sohbet[^1];
            context.Notifications.Add(new Notification
            {
                UserId = KimlikOf(2), Type = NotificationType.MessageReceived,
                Content = $"{ogrenciler[son.Gonderen].ShortName}: {son.Metin}",
                LinkUrl = MessageService.SohbetAdresi(sohbetTalebi.Id), CreatedAt = simdi.AddMinutes(-son.DakikaOnce)
            });
        }

        foreach (var b in Bildirimler)
        {
            var olusturma = simdi.AddHours(-b.SaatOnce);
            context.Notifications.Add(new Notification
            {
                UserId = KimlikOf(b.Kullanici), Type = b.Type, Content = b.Icerik,
                LinkUrl = b.Ilan is not null && ilanlar.TryGetValue(b.Ilan, out var bagli) ? $"/items/{bagli.Id}" : b.Baglanti,
                CreatedAt = olusturma, ReadAt = b.Okundu ? olusturma.AddHours(1) : null
            });
        }
        await context.SaveChangesAsync();

        var fotoSayisi = await FotograflariEkle(config["DemoData:PhotoFolder"], [.. ilanlar.Values], photoService, log);
        log.LogInformation("Demo verisi yüklendi: {Kullanici} kullanıcı, {Ilan} ilan, {Talep} talep, {Mesaj} mesaj, {Foto} fotoğraf.",
            ogrenciler.Count, ilanlar.Count, talepler.Count, Sohbet.Length, fotoSayisi);
    }

    private static async Task TemizleAsync(AppDbContext context, UserManager<AppUser> userManager, IPhotoService photoService, string gorevliId, ILogger log)
    {
        var epostalar = Kullanicilar.Select(k => k.Email.ToUpperInvariant()).ToList();
        var demoKimlikler = await context.Users.Where(u => epostalar.Contains(u.NormalizedEmail!)).Select(u => u.Id).ToListAsync();
        var sahipler = demoKimlikler.Append(gorevliId).ToList();
        var ilanKimlikleri = await context.Items.Where(i => sahipler.Contains(i.OwnerId)).Select(i => i.Id).ToListAsync();

        await context.Notifications.Where(n => sahipler.Contains(n.UserId)).ExecuteDeleteAsync();
        await context.Messages.Where(m => demoKimlikler.Contains(m.SenderId) || ilanKimlikleri.Contains(m.Claim.ItemId)
            || demoKimlikler.Contains(m.Claim.ClaimantId)).ExecuteDeleteAsync();
        await context.Reports.Where(r => demoKimlikler.Contains(r.ReporterId) || ilanKimlikleri.Contains(r.ItemId)).ExecuteDeleteAsync();
        await context.Claims.Where(c => demoKimlikler.Contains(c.ClaimantId) || ilanKimlikleri.Contains(c.ItemId)).ExecuteDeleteAsync();
        await context.ItemPhotos.Where(p => ilanKimlikleri.Contains(p.ItemId)).ExecuteDeleteAsync();
        await context.Items.Where(i => ilanKimlikleri.Contains(i.Id)).ExecuteDeleteAsync();
        foreach (var id in ilanKimlikleri)
            photoService.DeleteAll(id);

        foreach (var id in demoKimlikler)
        {
            var kullanici = await userManager.FindByIdAsync(id);
            if (kullanici is not null)
                await userManager.DeleteAsync(kullanici);
        }
        log.LogInformation("Eski demo verisi silindi: {Kullanici} kullanıcı, {Ilan} ilan.", demoKimlikler.Count, ilanKimlikleri.Count);
    }

    private static async Task<int> FotograflariEkle(string? klasor, List<Item> ilanlar, IPhotoService photoService, ILogger log)
    {
        if (string.IsNullOrWhiteSpace(klasor) || !Directory.Exists(klasor)) return 0;

        var dosyalar = Directory.GetFiles(klasor)
            .Where(f => Path.GetExtension(f).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png")
            .OrderBy(f => f)
            .ToList();
        if (dosyalar.Count == 0) return 0;

        var eklenen = 0;
        for (var i = 0; i < ilanlar.Count; i++)
        {
            var yol = dosyalar[i % dosyalar.Count];
            var icerik = await File.ReadAllBytesAsync(yol);
            using var akis = new MemoryStream(icerik);
            var dosya = new FormFile(akis, 0, icerik.Length, "files", Path.GetFileName(yol))
            {
                Headers = new HeaderDictionary(),
                ContentType = Path.GetExtension(yol).ToLowerInvariant() == ".png" ? "image/png" : "image/jpeg"
            };

            var hatalar = photoService.Validate([dosya]);
            if (hatalar.Count > 0)
            {
                log.LogWarning("Demo fotoğrafı atlandı: {Hata}", hatalar[0]);
                continue;
            }

            await photoService.SaveAsync(ilanlar[i].Id, [dosya]);
            eklenen++;
        }
        return eklenen;
    }
}
