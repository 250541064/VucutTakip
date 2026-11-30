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
            catch (FileNotFoundException ex)
            {
                throw new IslemException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new IslemException(
                    "Veritabanı hazırlanamadı. SQL Server LocalDB kurulu mu ve appsettings.json doğru mu kontrol edin.", ex);
            }
        }

        public static string? AyarOku(string anahtar) => Ayarlar.Oku(anahtar);
    }
}
