using VucutTakip.Entities.Entities;

namespace VucutTakip.Business.Modeller
{
    /// <summary>Bir günün beslenme toplamı (rapor satırı).</summary>
    public record GunSatiri(DateTime Tarih, int OgunSayisi, decimal Kalori, decimal Protein, decimal Karbonhidrat, decimal Yag);

    /// <summary>Bir ölçüm ve boydan hesaplanan BKİ (rapor satırı).</summary>
    public record OlcumSatiri(DateTime Tarih, decimal KiloKg, decimal Bki, decimal? BelCm, decimal? YagOrani, decimal? KasKutlesiKg, string? Notlar);

    /// <summary>Hedef ve ilerleme yüzdesi (rapor satırı).</summary>
    public record HedefSatiri(Hedef Hedef, decimal? Yuzde);

    /// <summary>İki ölçümde aynı değerin karşılaştırması. Değerlerden biri girilmemişse fark boştur.</summary>
    public record KarsilastirmaSatiri(string Olcu, string Birim, decimal? Ilk, decimal? Ikinci)
    {
        public decimal? Fark => Ikinci - Ilk;
    }

    /// <summary>Seçilen tarih aralığının raporu; ekran, Excel ve PDF aynı veriyi kullanır.</summary>
    public class RaporVerisi
    {
        public required Kullanici Kullanici { get; init; }
        public DateTime Baslangic { get; init; }
        public DateTime Bitis { get; init; }

        public List<OlcumSatiri> Olcumler { get; init; } = new();
        public List<GunSatiri> Gunler { get; init; } = new();
        public List<OgunKaydi> Ogunler { get; init; } = new();
        public List<HedefSatiri> Hedefler { get; init; } = new();

        public int GunSayisi => (Bitis - Baslangic).Days + 1;
        public decimal? KiloDegisimi => Olcumler.Count >= 2 ? Olcumler[^1].KiloKg - Olcumler[0].KiloKg : null;

        // Ortalamalar yalnızca öğün girilen günlerden hesaplanır; boş günler 0 sayılmaz
        public decimal? OrtalamaKalori => Ortalama(g => g.Kalori);
        public decimal? OrtalamaProtein => Ortalama(g => g.Protein);
        public decimal? OrtalamaKarbonhidrat => Ortalama(g => g.Karbonhidrat);
        public decimal? OrtalamaYag => Ortalama(g => g.Yag);

        private decimal? Ortalama(Func<GunSatiri, decimal> alan) => Gunler.Count > 0 ? Gunler.Average(alan) : null;
    }
}
