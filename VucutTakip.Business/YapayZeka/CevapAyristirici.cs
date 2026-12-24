using System.Text.RegularExpressions;

namespace VucutTakip.Business.YapayZeka
{
    /// <summary>Listedeki bir satır; miktar verilmişse ("4-5 kaşık") ayrı tutulur.</summary>
    public record CevapMaddesi(string Metin, string? Miktar);

    /// <summary>Cevabın bir bölümü. Başlığı olmayan bölüm düz anlatımdır.</summary>
    public class CevapBolumu
    {
        public string? Baslik { get; init; }
        public List<string> Paragraflar { get; } = new();
        public List<CevapMaddesi> Maddeler { get; } = new();
    }

    /// <summary>
    /// Yapay zekanın düz metin cevabını başlık, paragraf ve maddelere ayırır.
    /// Model istenen biçime uymasa da hiçbir satır kaybolmaz; tanınmayan satır paragraf sayılır.
    /// </summary>
    public static class CevapAyristirici
    {
        private const int EnUzunMiktar = 28;

        private static readonly Regex BaslikSatiri = new(@"^#{1,6}\s+(.+)$");
        private static readonly Regex KalinSatir = new(@"^\*\*([^*]+)\*\*:?$");
        private static readonly Regex MaddeSatiri = new(@"^[-*•]\s+(.+)$");
        private static readonly Regex NumaraliSatir = new(@"^\d+[.)]\s+.+$");
        private static readonly Regex AyracSatiri = new(@"^([-*_])\1{2,}$");

        public static List<CevapBolumu> Ayristir(string cevap)
        {
            var bolumler = new List<CevapBolumu>();
            CevapBolumu? son = null;

            CevapBolumu Ac(string? baslik)
            {
                var bolum = new CevapBolumu { Baslik = baslik };
                bolumler.Add(bolum);
                return bolum;
            }

            foreach (string ham in cevap.ReplaceLineEndings("\n").Split('\n'))
            {
                string satir = ham.Trim();
                if (satir.Length == 0 || AyracSatiri.IsMatch(satir)) continue;

                var baslik = BaslikSatiri.Match(satir);
                if (!baslik.Success) baslik = KalinSatir.Match(satir);
                if (baslik.Success)
                {
                    son = Ac(Temizle(baslik.Groups[1].Value).TrimEnd(':'));
                    continue;
                }

                var madde = MaddeSatiri.Match(satir);
                if (madde.Success || NumaraliSatir.IsMatch(satir))
                {
                    son ??= Ac(null);
                    son.Maddeler.Add(MaddeOlustur(madde.Success ? madde.Groups[1].Value : satir)); // sıra numarası metinde kalır
                    continue;
                }

                // Listeden sonra gelen paragraf artık o başlığa ait değildir
                if (son == null || son.Maddeler.Count > 0) son = Ac(null);
                son.Paragraflar.Add(Temizle(satir));
            }
            return bolumler;
        }

        private static CevapMaddesi MaddeOlustur(string satir)
        {
            int ayrac = satir.LastIndexOf('|');
            if (ayrac <= 0) return new CevapMaddesi(Temizle(satir), null);

            string metin = Temizle(satir[..ayrac]), miktar = Temizle(satir[(ayrac + 1)..]);
            if (miktar.Length == 0) return new CevapMaddesi(metin, null);
            return miktar.Length <= EnUzunMiktar ? new CevapMaddesi(metin, miktar) : new CevapMaddesi($"{metin}: {miktar}", null);
        }

        private static string Temizle(string metin) => metin.Replace("**", "").Replace("`", "").Trim();
    }
}
