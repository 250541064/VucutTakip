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
        public decimal? HedefKilo { get; init; }
        public decimal? HedefeKalanKilo => HedefKilo.HasValue && OlcumVar ? SonKilo - HedefKilo.Value : null;
    }
}

namespace VucutTakip.Business.Modeller
{
    /// <summary>Bir hedefin ne kadarının tamamlandığını gösteren hesaplanmış bilgi.</summary>
    public class HedefIlerlemesi
    {
        public decimal? BaslangicKilo { get; init; }
        public decimal? GuncelKilo { get; init; }
        public decimal HedefKilo { get; init; }
        public int KalanGun { get; init; }

        /// <summary>0–100 arası tamamlanma yüzdesi; ölçüm yoksa null.</summary>
        public decimal? Yuzde
        {
            get
            {
                if (BaslangicKilo is not decimal bas || GuncelKilo is not decimal guncel) return null;
                decimal toplam = bas - HedefKilo;
                if (toplam == 0) return 100;
                decimal yuzde = (bas - guncel) / toplam * 100m;
                return Math.Clamp(Math.Round(yuzde, 0), 0, 100);
            }
        }

        /// <summary>Hedefe zamanında ulaşmak için gereken haftalık kilo değişimi (kg/hafta).</summary>
        public decimal? GerekliHaftalikDegisim =>
            GuncelKilo is decimal g && KalanGun > 0 ? Math.Round((HedefKilo - g) / (KalanGun / 7m), 2) : null;
    }
}
