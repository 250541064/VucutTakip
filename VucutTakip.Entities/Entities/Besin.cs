using System.Collections.Generic;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Entities.Entities
{
    /// <summary>Besin kataloğu. Değerler 100 gram için tutulur.</summary>
    public class Besin : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;
        public BesinKategorisi Kategori { get; set; } = BesinKategorisi.Diger;
        public decimal Kalori100g { get; set; }
        public decimal Protein100g { get; set; }
        public decimal Karbonhidrat100g { get; set; }
        public decimal Yag100g { get; set; }

        public List<OgunKaydi> OgunKayitlari { get; set; } = new();

        public override void Dogrula()
        {
            BosOlamaz(Ad, "Besin adı");
            AralikKontrol(Kalori100g, 0, 900, "Kalori (100 g)");
            AralikKontrol(Protein100g, 0, 100, "Protein (100 g)");
            AralikKontrol(Karbonhidrat100g, 0, 100, "Karbonhidrat (100 g)");
            AralikKontrol(Yag100g, 0, 100, "Yağ (100 g)");

            if (Protein100g + Karbonhidrat100g + Yag100g > 100)
                throw new DogrulamaException("Makro besinler",
                    "Protein + karbonhidrat + yağ toplamı 100 gramı geçemez.");
        }

        public override string ToString() => Ad;
    }
}
