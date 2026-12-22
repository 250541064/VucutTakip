using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;

namespace VucutTakip.Business.Hesaplayicilar
{
    /// <summary>Günlük kalori hedefi ve nasıl bulunduğunun açıklaması.</summary>
    /// <param name="Kalori">Önerilen günlük kalori.</param>
    /// <param name="Aciklama">Kullanıcıya gösterilen kısa hesap açıklaması.</param>
    /// <param name="Uyari">Plan sınırlandıysa ya da hedef geçerliliğini yitirdiyse uyarı.</param>
    public record KaloriPlani(decimal Kalori, string Aciklama, string? Uyari = null);

    /// <summary>
    /// Günlük enerji ihtiyacını, hedefin kalan süresine göre kalori hedefine çevirir.
    /// Varsayım: 1 kg vücut ağırlığı yaklaşık 7700 kcal'dir.
    /// </summary>
    public static class KaloriPlanlayici
    {
        public const decimal KiloBasinaKalori = 7700m;

        /// <summary>Haftalık en yüksek kilo kaybı (yaklaşık 2 pound).</summary>
        public const decimal EnHizliKayip = 0.9m;

        /// <summary>Haftalık en yüksek kilo artışı.</summary>
        public const decimal EnHizliArtis = 0.5m;

        /// <summary>Kilo verirken uzman desteği olmadan altına inilmeyen günlük kalori.</summary>
        public static decimal AltSinir(Cinsiyet cinsiyet) => cinsiyet == Cinsiyet.Erkek ? 1500m : 1200m;

        public static decimal HaftalikSinir(HedefTuru tur) => tur == HedefTuru.KiloAl ? EnHizliArtis : EnHizliKayip;

        public static KaloriPlani Hesapla(decimal gunlukIhtiyac, Cinsiyet cinsiyet, Hedef? hedef, decimal guncelKilo)
        {
            if (hedef == null) return new(gunlukIhtiyac, "Aktif hedef yok; kiloyu koruma");
            if (hedef.HedefTuru == HedefTuru.KiloKoru) return new(gunlukIhtiyac, "Kiloyu koruma");
            if (hedef.UlasildiMi(guncelKilo))
                return new(gunlukIhtiyac, "Hedefe ulaşıldı; kiloyu koruma",
                    "Hedefe ulaştınız. Hedefler ekranından \"Tamamlandı\" olarak işaretleyebilirsiniz.");
            if (hedef.BitisTarihi.Date <= DateTime.Today)
                return new(gunlukIhtiyac, "Hedefin süresi doldu; kiloyu koruma",
                    "Hedefin süresi doldu. Hedefler ekranından yeni bitiş tarihi verin ya da hedefi kapatın.");

            decimal hafta = (hedef.BitisTarihi.Date - DateTime.Today).Days / 7m;
            decimal gerekli = Math.Abs(hedef.HedefKiloKg - guncelKilo) / hafta;
            decimal hiz = Math.Min(gerekli, HaftalikSinir(hedef.HedefTuru));
            decimal fark = Math.Round(hiz * KiloBasinaKalori / 7m, 0);
            string? uyari = gerekli > hiz
                ? $"Hedef tarihine yetişmek haftada {gerekli:0.0} kg gerektiriyor; plan haftada {hiz:0.0} kg ile sınırlandı."
                : null;

            if (hedef.HedefTuru == HedefTuru.KiloAl)
                return new(gunlukIhtiyac + fark, $"İhtiyaç + {fark:0} kcal (haftada {hiz:0.00} kg)", uyari);

            decimal kalori = gunlukIhtiyac - fark, alt = AltSinir(cinsiyet);
            if (kalori >= alt)
                return new(kalori, $"İhtiyaç − {fark:0} kcal (haftada {hiz:0.00} kg)", uyari);

            // Alt sınır devreye girse bile öneri hiçbir zaman günlük ihtiyacı aşmaz
            return new(Math.Min(alt, gunlukIhtiyac), $"Alt sınır uygulandı (−{fark:0} kcal gerekiyordu)",
                $"Bu hız için günde {kalori:0} kcal gerekir. Uygulama {alt:0} kcal altını önermez; " +
                "bitiş tarihini ileri alın ya da bir diyetisyene danışın.");
        }
    }
}
