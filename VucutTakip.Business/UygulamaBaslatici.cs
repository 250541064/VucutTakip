using VucutTakip.Business.Exceptions;
using VucutTakip.DataAccess.Context;

namespace VucutTakip.Business
{
    /// <summary>Arayüz katmanı veri erişimini doğrudan bilmesin diye veritabanı hazırlığı buradan yapılır.</summary>
    public static class UygulamaBaslatici
    {
        public static void Baslat()
        {
            try
            {
                VeritabaniBaslatici.Baslat();
            }
            catch (Exception ex)
            {
                throw new IslemException(
                    "Veritabanı hazırlanamadı. Visual Studio Installer > Tek tek bileşenler bölümünden \"SQL Server Express LocalDB\" kurulu olmalı; appsettings.json kullanıyorsanız bağlantı dizesini kontrol edin.", ex);
            }
        }

        public static string? AyarOku(string anahtar) => Ayarlar.Oku(anahtar);
    }
}
