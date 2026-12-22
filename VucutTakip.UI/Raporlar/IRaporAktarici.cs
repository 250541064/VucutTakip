using VucutTakip.Business.Modeller;

namespace VucutTakip.UI.Raporlar
{
    /// <summary>Raporu bir dosya biçimine aktaran sınıfların ortak arayüzü. Yeni biçim eklemek için yeni bir sınıf yeterlidir.</summary>
    public interface IRaporAktarici
    {
        string BicimAdi { get; }
        string Uzanti { get; }
        void Aktar(RaporVerisi veri, string dosyaYolu);
    }
}
