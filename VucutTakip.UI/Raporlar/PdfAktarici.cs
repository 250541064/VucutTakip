using VucutTakip.Business.Modeller;

namespace VucutTakip.UI.Raporlar
{
    public class PdfAktarici : IRaporAktarici
    {
        public string BicimAdi => "PDF";
        public string Uzanti => ".pdf";

        public void Aktar(RaporVerisi veri, string dosyaYolu)
        {
            using var rapor = new KisiselRapor(veri);
            rapor.ExportToPdf(dosyaYolu);
        }
    }
}
