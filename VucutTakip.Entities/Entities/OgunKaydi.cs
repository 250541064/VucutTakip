using System;
using System.ComponentModel.DataAnnotations.Schema;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Entities.Entities
{
    /// <summary>Kullanıcının bir öğünde yediği besin ve miktarı (Kullanıcı ↔ Besin ara tablosu).</summary>
    public class OgunKaydi : BaseEntity
    {
        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public int BesinId { get; set; }
        public Besin? Besin { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Today;
        public OgunTuru OgunTuru { get; set; }
        public decimal MiktarGram { get; set; }

        // Besinin kayıt anındaki 100 g değerleri. Katalog sonradan değişse de geçmiş öğün bozulmaz.
        public decimal Kalori100g { get; set; }
        public decimal Protein100g { get; set; }
        public decimal Karbonhidrat100g { get; set; }
        public decimal Yag100g { get; set; }

        // Hesaplanan değerler: saklanan 100 g değerleri × miktar / 100
        [NotMapped] public decimal Kalori => Hesapla(Kalori100g);
        [NotMapped] public decimal Protein => Hesapla(Protein100g);
        [NotMapped] public decimal Karbonhidrat => Hesapla(Karbonhidrat100g);
        [NotMapped] public decimal Yag => Hesapla(Yag100g);

        /// <summary>Besinin güncel değerlerini bu kayda kopyalar.</summary>
        public void DegerleriAl(Besin besin)
        {
            Kalori100g = besin.Kalori100g;
            Protein100g = besin.Protein100g;
            Karbonhidrat100g = besin.Karbonhidrat100g;
            Yag100g = besin.Yag100g;
        }

        private decimal Hesapla(decimal deger100g) => Math.Round(deger100g * MiktarGram / 100m, 1);

        public override void Dogrula()
        {
            if (KullaniciId <= 0)
                throw new DogrulamaException("Kullanıcı", "Öğün kaydı için kullanıcı seçiniz.");
            if (BesinId <= 0)
                throw new DogrulamaException("Besin", "Lütfen bir besin seçiniz.");
            if (Tarih > DateTime.Today)
                throw new DogrulamaException("Tarih", "Öğün tarihi gelecekte olamaz.");
            AralikKontrol(MiktarGram, 1, 3000, "Miktar (g)");
        }
    }
}
