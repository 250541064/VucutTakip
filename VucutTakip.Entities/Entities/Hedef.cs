using System;
using System.ComponentModel.DataAnnotations.Schema;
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
        public HedefDurumu Durum { get; set; } = HedefDurumu.Aktif;

        /// <summary>Hedefin tamamlandığı ya da iptal edildiği gün; aktif hedefte boştur.</summary>
        public DateTime? KapanisTarihi { get; set; }

        [NotMapped] public bool AktifMi => Durum == HedefDurumu.Aktif;
        [NotMapped] public bool SuresiDolduMu => AktifMi && BitisTarihi.Date < DateTime.Today;

        /// <summary>Verilen kilo bu hedefi karşılıyor mu? Kilo koruma sürekli bir hedeftir, "ulaşılmaz".</summary>
        public bool UlasildiMi(decimal kiloKg) => HedefTuru switch
        {
            HedefTuru.KiloVer => kiloKg <= HedefKiloKg,
            HedefTuru.KiloAl => kiloKg >= HedefKiloKg,
            _ => false
        };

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
