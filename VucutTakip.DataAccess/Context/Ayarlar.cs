using Microsoft.Extensions.Configuration;

namespace VucutTakip.DataAccess.Context
{
    /// <summary>
    /// Ayarları (bağlantı dizesi, API anahtarı) koddan ayrı tutan yardımcı sınıf.
    /// Değerler repoya yüklenmeyen appsettings.json dosyasından okunur (föy 2.4 ve 8. madde).
    /// Dosya yoksa parola içermeyen varsayılan LocalDB bağlantısı kullanılır; böylece proje
    /// GitHub'dan indirildiği gibi çalışır, yalnızca yapay zekâ asistanı anahtar ister.
    /// </summary>
    public static class Ayarlar
    {
        private const string DosyaAdi = "appsettings.json";
        private const string VarsayilanBaglanti =
            @"Server=(localdb)\MSSQLLocalDB;Database=VucutTakipDb;Trusted_Connection=True;TrustServerCertificate=True";

        private static readonly Lazy<IConfigurationRoot> Yapilandirma = new(() =>
            new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(DosyaAdi, optional: true)
                .Build());

        public static string BaglantiDizesi =>
            Yapilandirma.Value.GetConnectionString("VucutTakipDb") is { Length: > 0 } dize ? dize : VarsayilanBaglanti;

        /// <summary>İsteğe bağlı ayarlar için (ör. "Gemini:ApiKey"); tanımlı değilse null döner.</summary>
        public static string? Oku(string anahtar) => Yapilandirma.Value[anahtar];
    }
}
