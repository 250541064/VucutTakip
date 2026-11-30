using System;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Entities.Entities
{
    public class Hedef : BaseEntity
    {
        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public HedefTuru HedefTuru { get; set; }
        public decimal HedefKiloKg { get; set; }
        public DateTime BaslangicTarihi { get; set; } = DateTime.Today;
        public DateTime BitisTarihi { get; set; } = DateTime.Today.AddMonths(3);
        public bool AktifMi { get; set; } = true;

        public override void Dogrula()
        {
            if (KullaniciId <= 0)
                throw new DogrulamaException("Kullanıcı", "Hedef için kullanıcı seçiniz.");
            AralikKontrol(HedefKiloKg, 25, 300, "Hedef kilo (kg)");
            if (BitisTarihi <= BaslangicTarihi)
                throw new DogrulamaException("Bitiş Tarihi", "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
        }
    }
}
