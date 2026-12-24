using System.IO;
using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using VucutTakip.Business.Modeller;

namespace VucutTakip.UI.Raporlar
{
    /// <summary>Raporu QuestPDF kütüphanesiyle PDF olarak yazar.</summary>
    public class PdfAktarici : IRaporAktarici
    {
        public string BicimAdi => "PDF";
        public string Uzanti => ".pdf";

        static PdfAktarici()
        {
            Settings.License = LicenseType.Community; // bireysel ve eğitim kullanımı için ücretsiz
            Settings.UseSystemFonts = true;           // Segoe UI her Windows'ta kurulu gelir
            Settings.ThrowOnMissingFontFamilies = false; // bulunamazsa rapor durmasın, yedek yazı tipi kullanılsın
        }

        public void Aktar(RaporVerisi veri, string dosyaYolu)
        {
            byte[] pdf = new KisiselRapor(veri).GeneratePdf(); // önce bellekte: hata olursa yarım dosya kalmaz
            File.WriteAllBytes(dosyaYolu, pdf);
        }
    }
}
