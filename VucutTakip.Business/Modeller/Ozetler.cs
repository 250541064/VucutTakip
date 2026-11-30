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
