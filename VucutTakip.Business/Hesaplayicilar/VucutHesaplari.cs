using VucutTakip.Entities.Enums;

namespace VucutTakip.Business.Hesaplayicilar
{
    /// <summary>Vücut kitle indeksi ve günlük enerji ihtiyacıyla ilgili yardımcı hesaplar.</summary>
    public static class VucutHesaplari
    {
        // Aktivite seviyesine göre çarpanlar (Dictionary koleksiyonu)
        private static readonly Dictionary<AktiviteSeviyesi, decimal> AktiviteKatsayilari = new()
        {
            [AktiviteSeviyesi.Hareketsiz] = 1.2m,
            [AktiviteSeviyesi.HafifAktif] = 1.375m,
            [AktiviteSeviyesi.OrtaAktif] = 1.55m,
            [AktiviteSeviyesi.CokAktif] = 1.725m,
            [AktiviteSeviyesi.AsiriAktif] = 1.9m
        };

        public static decimal Bki(decimal kiloKg, decimal boyCm)
        {
            if (kiloKg <= 0 || boyCm <= 0) return 0;
            decimal boyM = boyCm / 100m;
            return Math.Round(kiloKg / (boyM * boyM), 1);
        }

        /// <summary>Dünya Sağlık Örgütü yetişkin BKİ sınıflandırması (yalnızca 18 yaş ve üstü).</summary>
        public static string BkiSinifi(decimal bki) => bki switch
        {
            <= 0m => "-",
            < 18.5m => "Zayıf",
            < 25m => "Normal",
            < 30m => "Fazla kilolu",
            < 35m => "Obez (1. derece)",
            < 40m => "Obez (2. derece)",
            _ => "Obez (3. derece)"
        };

        public static decimal AktiviteKatsayisi(AktiviteSeviyesi seviye) =>
            AktiviteKatsayilari.TryGetValue(seviye, out var k) ? k : 1.2m;

        /// <summary>Günlük toplam enerji ihtiyacı (TDEE) = BMR × aktivite katsayısı.</summary>
        public static decimal GunlukEnerjiIhtiyaci(decimal bmr, AktiviteSeviyesi seviye) =>
            Math.Round(bmr * AktiviteKatsayisi(seviye), 0);
    }
}
