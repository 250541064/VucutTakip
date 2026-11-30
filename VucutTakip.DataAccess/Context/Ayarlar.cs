using Microsoft.Extensions.Configuration;

namespace VucutTakip.DataAccess.Context
{
    /// <summary>
    /// Gizli ayarları (bağlantı dizesi, API anahtarı) koddan ayrı tutan yardımcı sınıf.
    /// Değerler repoya yüklenmeyen appsettings.json dosyasından okunur (föy 2.4 ve 8. madde).
    /// </summary>
    public static class Ayarlar
    {
        private const string DosyaAdi = "appsettings.json";
        private static IConfigurationRoot? _yapilandirma;

        private static IConfigurationRoot Yapilandirma
        {
            get
            {
                if (_yapilandirma != null) return _yapilandirma;

                string yol = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
                if (!File.Exists(yol))
                    throw new FileNotFoundException(
                        $"{DosyaAdi} bulunamadı. appsettings.example.json dosyasını kopyalayıp " +
                        $"adını {DosyaAdi} yapın ve kendi değerlerinizi girin.", yol);

                _yapilandirma = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile(DosyaAdi, optional: false)
                    .Build();
                return _yapilandirma;
            }
        }

        public static string BaglantiDizesi =>
            Yapilandirma.GetConnectionString("VucutTakipDb")
            ?? throw new InvalidOperationException("appsettings.json içinde 'VucutTakipDb' bağlantı dizesi yok.");

        /// <summary>İsteğe bağlı ayarlar için (ör. "Gemini:ApiKey").</summary>
        public static string? Oku(string anahtar) => Yapilandirma[anahtar];
    }
}
