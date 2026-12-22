using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Entities.Entities
{
    public class Kullanici : BaseEntity
    {
        public const int EnKucukYas = 18;

        private string _ad = string.Empty;
        private string _soyad = string.Empty;
        private decimal _boyCm;

        // Kapsülleme: değer property üzerinden atanır, temizlenerek saklanır
        public string Ad
        {
            get => _ad;
            set => _ad = value?.Trim() ?? string.Empty;
        }

        public string Soyad
        {
            get => _soyad;
            set => _soyad = value?.Trim() ?? string.Empty;
        }

        public DateTime DogumTarihi { get; set; }
        public Cinsiyet Cinsiyet { get; set; }

        public decimal BoyCm
        {
            get => _boyCm;
            set => _boyCm = Math.Round(value, 1);
        }

        public AktiviteSeviyesi AktiviteSeviyesi { get; set; } = AktiviteSeviyesi.HafifAktif;

        // İlişkiler (1 kullanıcı → çok ölçüm / öğün kaydı / hedef)
        public List<Olcum> Olcumler { get; set; } = new();
        public List<OgunKaydi> OgunKayitlari { get; set; } = new();
        public List<Hedef> Hedefler { get; set; } = new();

        // Veritabanına yazılmayan, hesaplanan alanlar
        [NotMapped]
        public string AdSoyad => $"{Ad} {Soyad}";

        [NotMapped]
        public int Yas
        {
            get
            {
                var bugun = DateTime.Today;
                int yas = bugun.Year - DogumTarihi.Year;
                if (DogumTarihi.Date > bugun.AddYears(-yas)) yas--;
                return yas;
            }
        }

        public override void Dogrula()
        {
            BosOlamaz(Ad, "Ad");
            BosOlamaz(Soyad, "Soyad");
            AralikKontrol(BoyCm, 100, 250, "Boy (cm)");

            if (DogumTarihi > DateTime.Today)
                throw new DogrulamaException("Doğum Tarihi", "Doğum tarihi bugünden sonra olamaz.");
            // BKİ sınıfları ve kalori formülleri yetişkinler içindir
            if (Yas < EnKucukYas || Yas > 100)
                throw new DogrulamaException("Doğum Tarihi",
                    $"Bu uygulamadaki hesaplar yetişkinler içindir; yaş {EnKucukYas} ile 100 arasında olmalıdır.");
            if (!Enum.IsDefined(Cinsiyet))
                throw new DogrulamaException("Cinsiyet", "Lütfen cinsiyet seçiniz.");
        }

        public override string ToString() => AdSoyad;
    }
}
