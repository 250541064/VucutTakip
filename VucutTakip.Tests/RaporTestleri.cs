using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;
using Xunit;

namespace VucutTakip.Tests
{
    public class RaporTestleri
    {
        private static readonly DateTime Bugun = DateTime.Today;

        private readonly SahteOlcumRepository _olcumler = new();
        private readonly SahteOgunRepository _ogunler = new();
        private readonly SahteHedefRepository _hedefler = new();
        private readonly Kullanici _kisi = new() { Id = 1, Ad = "Test", Soyad = "Kişi", BoyCm = 178, DogumTarihi = DateTime.Today.AddYears(-22) };
        private readonly RaporServisi _rapor;

        public RaporTestleri()
        {
            _rapor = new RaporServisi(new OlcumServisi(_olcumler),
                new HedefServisi(_hedefler, _olcumler, new SahteRepository<Kullanici>()),
                new OgunKaydiServisi(_ogunler, new SahteRepository<Besin>()));
        }

        private void Ogun(int gunOnce, decimal kalori, int kullanici = 1) => _ogunler.Ekle(new OgunKaydi
        {
            KullaniciId = kullanici, Tarih = Bugun.AddDays(-gunOnce), MiktarGram = 100, Kalori100g = kalori
        });

        private void Olc(int gunOnce, decimal kilo) =>
            _olcumler.Ekle(new Olcum { KullaniciId = 1, Tarih = Bugun.AddDays(-gunOnce), KiloKg = kilo });

        [Fact]
        public void Ortalama_yalnizca_kayit_girilen_gunlerden_hesaplanir()
        {
            Ogun(0, 500); Ogun(0, 700); Ogun(3, 1800);
            Ogun(9, 9000);              // aralık dışı
            Ogun(1, 9000, kullanici: 2); // başka kullanıcı
            var r = _rapor.Hazirla(_kisi, Bugun.AddDays(-6), Bugun);
            Assert.Equal(7, r.GunSayisi);
            Assert.Equal(2, r.Gunler.Count);
            Assert.Equal(1500m, r.OrtalamaKalori!.Value); // (1200 + 1800) / 2
        }

        [Fact]
        public void Kilo_degisimi_aralik_icindeki_ilk_ve_son_olcumdendir()
        {
            Olc(60, 90); Olc(20, 84); Olc(10, 82); Olc(0, 80.5m);
            Assert.Equal(-3.5m, _rapor.Hazirla(_kisi, Bugun.AddDays(-29), Bugun).KiloDegisimi!.Value);
            Assert.Null(_rapor.Hazirla(_kisi, Bugun, Bugun).KiloDegisimi); // tek ölçümle değişim olmaz
        }

        [Fact]
        public void Bos_aralikta_hata_vermez()
        {
            var r = _rapor.Hazirla(_kisi, Bugun, Bugun);
            Assert.Null(r.OrtalamaKalori);
            Assert.Empty(r.Olcumler);
        }

        [Fact]
        public void Ters_aralik_reddedilir() =>
            Assert.Throws<DogrulamaException>(() => _rapor.Hazirla(_kisi, Bugun, Bugun.AddDays(-1)));

        [Fact]
        public void Yalnizca_aralikla_kesisen_hedefler_gelir()
        {
            _hedefler.Ekle(new Hedef { KullaniciId = 1, HedefTuru = HedefTuru.KiloVer, HedefKiloKg = 75, BaslangicTarihi = Bugun.AddDays(-50), BitisTarihi = Bugun.AddDays(50) });
            _hedefler.Ekle(new Hedef { KullaniciId = 1, HedefTuru = HedefTuru.KiloVer, HedefKiloKg = 80, BaslangicTarihi = Bugun.AddDays(-90), BitisTarihi = Bugun.AddDays(30), Durum = HedefDurumu.IptalEdildi, KapanisTarihi = Bugun.AddDays(-40) });
            var r = _rapor.Hazirla(_kisi, Bugun.AddDays(-6), Bugun);
            Assert.Equal(75m, Assert.Single(r.Hedefler).Hedef.HedefKiloKg);
        }

        [Fact]
        public void Karsilastirma_eskiyi_once_yazar_ve_eksik_degerde_farki_bos_birakir()
        {
            var eski = new Olcum { Tarih = Bugun.AddDays(-30), KiloKg = 84, BelCm = 92 };
            var yeni = new Olcum { Tarih = Bugun, KiloKg = 80.2m, BelCm = 87.5m, YagOrani = 21.6m };
            var satirlar = RaporServisi.Karsilastir(yeni, eski, 178); // ters sırayla verildi
            Assert.Equal(-3.8m, satirlar.Single(s => s.Olcu == "Kilo").Fark!.Value);
            Assert.Equal(-4.5m, satirlar.Single(s => s.Olcu == "Bel çevresi").Fark!.Value);
            Assert.Null(satirlar.Single(s => s.Olcu == "Yağ oranı").Fark);
        }
    }
}
