using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;

namespace VucutTakip.Business.Hesaplayicilar
{
    /// <summary>Formüllerin ortak kısmını taşıyan soyut temel sınıf.</summary>
    public abstract class BmrHesaplayiciBase : IBmrHesaplayici
    {
        public abstract string FormulAdi { get; }

        public decimal Hesapla(Kullanici kullanici, decimal kiloKg)
        {
            if (kiloKg <= 0) throw new ArgumentException("BMR hesabı için geçerli bir kilo gerekir.");
            decimal sonuc = Formul(kiloKg, kullanici.BoyCm, kullanici.Yas, kullanici.Cinsiyet);
            return Math.Round(sonuc, 0);
        }

        // Her alt sınıf kendi formülünü uygular
        protected abstract decimal Formul(decimal kilo, decimal boyCm, int yas, Cinsiyet cinsiyet);

        public override string ToString() => FormulAdi;
    }

    /// <summary>Mifflin–St Jeor (1990): günümüzde en yaygın kullanılan formül.</summary>
    public class MifflinStJeorHesaplayici : BmrHesaplayiciBase
    {
        public override string FormulAdi => "Mifflin–St Jeor";

        protected override decimal Formul(decimal kilo, decimal boyCm, int yas, Cinsiyet cinsiyet)
        {
            decimal temel = 10m * kilo + 6.25m * boyCm - 5m * yas;
            return cinsiyet == Cinsiyet.Erkek ? temel + 5m : temel - 161m;
        }
    }

    /// <summary>Harris–Benedict (Roza & Shizgal, 1984 revizyonu).</summary>
    public class HarrisBenedictHesaplayici : BmrHesaplayiciBase
    {
        public override string FormulAdi => "Harris–Benedict";

        protected override decimal Formul(decimal kilo, decimal boyCm, int yas, Cinsiyet cinsiyet)
        {
            return cinsiyet == Cinsiyet.Erkek
                ? 88.362m + 13.397m * kilo + 4.799m * boyCm - 5.677m * yas
                : 447.593m + 9.247m * kilo + 3.098m * boyCm - 4.330m * yas;
        }
    }
}
