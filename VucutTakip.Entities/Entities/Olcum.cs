using System;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Entities.Entities
{
    /// <summary>Kullanıcının belirli bir tarihteki vücut ölçümü.</summary>
    public class Olcum : BaseEntity
    {
        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Today;
        public decimal KiloKg { get; set; }
        public decimal? BelCm { get; set; }
        public decimal? YagOrani { get; set; }      // %
        public decimal? KasKutlesiKg { get; set; }
        public string? Notlar { get; set; }

        public override void Dogrula()
        {
            if (KullaniciId <= 0)
                throw new DogrulamaException("Kullanıcı", "Ölçüm için kullanıcı seçiniz.");
            if (Tarih > DateTime.Today)
                throw new DogrulamaException("Tarih", "Ölçüm tarihi gelecekte olamaz.");

            AralikKontrol(KiloKg, 25, 300, "Kilo (kg)");
            if (BelCm.HasValue) AralikKontrol(BelCm.Value, 40, 200, "Bel (cm)");
            if (YagOrani.HasValue) AralikKontrol(YagOrani.Value, 2, 70, "Yağ oranı (%)");
            if (KasKutlesiKg.HasValue) AralikKontrol(KasKutlesiKg.Value, 10, 150, "Kas kütlesi (kg)");
        }
    }
}
