using VucutTakip.Entities.Enums;

namespace VucutTakip.DataAccess.Seed
{
    /// <summary>
    /// Veritabanı ilk oluşturulurken eklenen başlangıç besin kataloğu.
    /// Değerler 100 g için yaklaşık ortalama değerlerdir.
    /// </summary>
    public static class BesinVerisi
    {
        private static readonly DateTime SabitTarih = new(2026, 1, 1);

        // HasData navigation içermeyen düz nesne ister; bu yüzden anonim nesne döndürülür
        private static object B(int id, string ad, BesinKategorisi k, decimal kal, decimal p, decimal kh, decimal y) => new
        {
            Id = id, Ad = ad, Kategori = k, Kalori100g = kal,
            Protein100g = p, Karbonhidrat100g = kh, Yag100g = y,
            OlusturmaTarihi = SabitTarih
        };

        public static object[] Liste => new[]
        {
            B(1,  "Yumurta (haşlanmış)",       BesinKategorisi.EtTavukBalik, 155, 12.6m, 1.1m, 10.6m),
            B(2,  "Tavuk göğsü (ızgara)",      BesinKategorisi.EtTavukBalik, 165, 31.0m, 0.0m, 3.6m),
            B(3,  "Dana kıyma (az yağlı)",     BesinKategorisi.EtTavukBalik, 215, 26.0m, 0.0m, 12.0m),
            B(4,  "Somon",                     BesinKategorisi.EtTavukBalik, 208, 20.0m, 0.0m, 13.0m),
            B(5,  "Ton balığı (suda)",         BesinKategorisi.EtTavukBalik, 116, 26.0m, 0.0m, 1.0m),
            B(6,  "Beyaz peynir",              BesinKategorisi.SutUrunleri,  264, 17.0m, 1.5m, 21.0m),
            B(7,  "Yoğurt (tam yağlı)",        BesinKategorisi.SutUrunleri,   61, 3.5m,  4.7m, 3.3m),
            B(8,  "Süt (tam yağlı)",           BesinKategorisi.SutUrunleri,   61, 3.2m,  4.8m, 3.3m),
            B(9,  "Ayran",                     BesinKategorisi.Icecek,        36, 1.7m,  2.5m, 2.0m),
            B(10, "Tam buğday ekmeği",         BesinKategorisi.Tahil,        247, 13.0m, 41.0m, 3.4m),
            B(11, "Beyaz ekmek",               BesinKategorisi.Tahil,        265, 9.0m, 49.0m, 3.2m),
            B(12, "Pirinç pilavı",             BesinKategorisi.Tahil,        150, 2.7m, 28.0m, 3.0m),
            B(13, "Bulgur pilavı",             BesinKategorisi.Tahil,        120, 3.5m, 22.0m, 2.0m),
            B(14, "Makarna (haşlanmış)",       BesinKategorisi.Tahil,        158, 5.8m, 31.0m, 0.9m),
            B(15, "Yulaf ezmesi",              BesinKategorisi.Tahil,        389, 16.9m, 66.0m, 6.9m),
            B(16, "Kırmızı mercimek çorbası",  BesinKategorisi.Baklagil,      70, 4.0m, 10.0m, 1.5m),
            B(17, "Kuru fasulye (pişmiş)",     BesinKategorisi.Baklagil,     120, 7.0m, 18.0m, 2.0m),
            B(18, "Nohut (haşlanmış)",         BesinKategorisi.Baklagil,     164, 8.9m, 27.0m, 2.6m),
            B(19, "Muz",                       BesinKategorisi.SebzeMeyve,    89, 1.1m, 23.0m, 0.3m),
            B(20, "Elma",                      BesinKategorisi.SebzeMeyve,    52, 0.3m, 14.0m, 0.2m),
            B(21, "Portakal",                  BesinKategorisi.SebzeMeyve,    47, 0.9m, 12.0m, 0.1m),
            B(22, "Domates",                   BesinKategorisi.SebzeMeyve,    18, 0.9m, 3.9m, 0.2m),
            B(23, "Salatalık",                 BesinKategorisi.SebzeMeyve,    15, 0.7m, 3.6m, 0.1m),
            B(24, "Brokoli",                   BesinKategorisi.SebzeMeyve,    34, 2.8m, 7.0m, 0.4m),
            B(25, "Patates (haşlanmış)",       BesinKategorisi.SebzeMeyve,    87, 1.9m, 20.0m, 0.1m),
            B(26, "Ceviz",                     BesinKategorisi.Kuruyemis,    654, 15.0m, 14.0m, 65.0m),
            B(27, "Badem",                     BesinKategorisi.Kuruyemis,    579, 21.0m, 22.0m, 50.0m),
            B(28, "Fıstık ezmesi",             BesinKategorisi.Kuruyemis,    588, 25.0m, 20.0m, 50.0m),
            B(29, "Zeytinyağı",                BesinKategorisi.Diger,        884, 0.0m, 0.0m, 100.0m),
            B(30, "Bal",                       BesinKategorisi.Diger,        304, 0.3m, 82.0m, 0.0m)
        };
    }
}
