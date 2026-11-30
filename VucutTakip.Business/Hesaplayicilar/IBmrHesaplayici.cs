using VucutTakip.Entities.Entities;

namespace VucutTakip.Business.Hesaplayicilar
{
    /// <summary>
    /// Bazal metabolizma hızı (BMR) hesaplama sözleşmesi.
    /// Farklı formüller bu arayüzü uygular; servis hangi formülün kullanıldığını bilmeden çalışır (çok biçimlilik).
    /// </summary>
    public interface IBmrHesaplayici
    {
        string FormulAdi { get; }
        decimal Hesapla(Kullanici kullanici, decimal kiloKg);
    }
}
