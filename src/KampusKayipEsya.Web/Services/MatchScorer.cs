using System.Globalization;
using System.Text.RegularExpressions;
using KampusKayipEsya.Web.Models;

namespace KampusKayipEsya.Web.Services;

// Eşleşme puanı (rehber Bölüm 8.4): saf hesap, veritabanına dokunmaz; xUnit ile doğrudan test edilir.
public static partial class MatchScorer
{
    public const int AyniBina = 35;
    public const int TarihEnFazla = 25;
    public const int KelimeEnFazla = 40;
    public const int TarihPenceresiGun = 14;
    public const int Esik = 30;            // altındaki aday önerilmez
    public const int BildirimEsigi = 60;   // üstündeki eşleşmenin sahibine bildirim gider

    private static readonly CultureInfo Tr = new("tr-TR");
    private static readonly HashSet<string> Durak = ["bir", "ve", "ile", "için", "çok", "olan", "bu", "şu", "da", "de", "gibi", "var", "yok", "ama"];

    // 0–100. Tür aynıysa ya da kategori farklıysa eşleşme yoktur.
    public static int Score(Item a, Item b)
    {
        if (a.Type == b.Type || a.CategoryId != b.CategoryId) return 0;

        var puan = 0;
        if (a.LocationId == b.LocationId) puan += AyniBina;

        var gun = Math.Abs((a.EventDate.Date - b.EventDate.Date).TotalDays);
        if (gun <= TarihPenceresiGun) puan += (int)Math.Round(TarihEnFazla * (1 - gun / TarihPenceresiGun));

        var ka = Kelimeler(a.Title + " " + a.Description);
        var kb = Kelimeler(b.Title + " " + b.Description);
        if (ka.Count > 0 && kb.Count > 0)
        {
            var jaccard = (double)ka.Intersect(kb).Count() / ka.Union(kb).Count();
            puan += (int)Math.Round(KelimeEnFazla * Math.Min(1, jaccard * 2));
        }

        return puan;
    }

    // Türkçe küçük harf ("İ" → "i", "I" → "ı"), harf/rakam dışı ayırıcı, en az 3 harf, durak kelimeler hariç.
    public static HashSet<string> Kelimeler(string metin) =>
        Ayirici().Split(metin.ToLower(Tr))
            .Where(k => k.Length >= 3 && !Durak.Contains(k))
            .ToHashSet();

    [GeneratedRegex(@"[^\p{L}\p{N}]+")]
    private static partial Regex Ayirici();
}
