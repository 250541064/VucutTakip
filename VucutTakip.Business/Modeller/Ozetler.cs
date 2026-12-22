using VucutTakip.Entities.Enums;

namespace VucutTakip.Business.Modeller
{
    /// <summary>Bir günün beslenme özeti (arayüzde gösterilir).</summary>
    public class GunlukBeslenmeOzeti
    {
        public DateTime Tarih { get; init; }
        public decimal ToplamKalori { get; init; }
        public decimal Protein { get; init; }
        public decimal Karbonhidrat { get; init; }
        public decimal Yag { get; init; }
        public decimal HedefKalori { get; init; }
        public decimal KalanKalori => HedefKalori - ToplamKalori;
        public int KayitSayisi { get; init; }
    }

    /// <summary>Kullanıcının güncel vücut durumu ve hesaplanan değerleri.</summary>
    public class VucutDurumu
    {
        public bool OlcumVar { get; init; }
        public decimal SonKilo { get; init; }
        public DateTime? SonOlcumTarihi { get; init; }
        public decimal Bki { get; init; }
        public string BkiSinifi { get; init; } = "-";
        public decimal Bmr { get; init; }
        public string BmrFormulu { get; init; } = "";
        public decimal GunlukIhtiyac { get; init; }
        public decimal HedefKalori { get; init; }
        public string KaloriAciklamasi { get; init; } = "";
        public string? KaloriUyarisi { get; init; }
        public decimal? HedefKilo { get; init; }
        public decimal? HedefeKalanKilo => HedefKilo.HasValue && OlcumVar ? SonKilo - HedefKilo.Value : null;
    }

    /// <summary>Bir hedefin ne kadarının tamamlandığını gösteren hesaplanmış bilgi.</summary>
    public class HedefIlerlemesi
    {
        /// <summary>Kilo koruma hedefinde kabul edilen sapma (kg).</summary>
        public const decimal KorumaPayi = 2m;

        public HedefTuru Tur { get; init; }
        public decimal? BaslangicKilo { get; init; }
        public decimal? GuncelKilo { get; init; }
        public decimal HedefKilo { get; init; }
        public int KalanGun { get; init; }

        /// <summary>Kilo koruma hedefinde güncel kilo ±2 kg aralığında mı?</summary>
        public bool AraliktaMi => GuncelKilo is decimal g && Math.Abs(g - HedefKilo) <= KorumaPayi;

        /// <summary>
        /// 0–100 arası tamamlanma yüzdesi; ölçüm yoksa null.
        /// Kilo korumada ara değer yoktur: aralıktaysa 100, değilse 0.
        /// </summary>
        public decimal? Yuzde
        {
            get
            {
                if (BaslangicKilo is not decimal bas || GuncelKilo is not decimal guncel) return null;
                if (Tur == HedefTuru.KiloKoru) return AraliktaMi ? 100 : 0;

                // Kilo almayı da kilo verme yönünde düşünmek için işaret çevrilir
                int yon = Tur == HedefTuru.KiloVer ? 1 : -1;
                decimal toplam = (bas - HedefKilo) * yon, alinan = (bas - guncel) * yon;
                if (alinan >= toplam) return 100; // hedefe ulaşıldı ya da aşıldı
                if (toplam <= 0) return 0;        // başlangıç zaten hedefteydi, sonradan uzaklaşıldı
                return Math.Clamp(Math.Floor(alinan / toplam * 100m), 0, 99);
            }
        }

        /// <summary>Hedefe zamanında ulaşmak için gereken haftalık kilo değişimi (kg/hafta).</summary>
        public decimal? GerekliHaftalikDegisim =>
            GuncelKilo is decimal g && KalanGun > 0 ? Math.Round((HedefKilo - g) / (KalanGun / 7m), 2) : null;
    }
}
