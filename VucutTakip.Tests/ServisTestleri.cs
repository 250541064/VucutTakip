using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;
using Xunit;

namespace VucutTakip.Tests
{
    public class ServisTestleri
    {
        private readonly SahteRepository<Kullanici> _kullanicilar = new();
        private readonly SahteRepository<Besin> _besinler = new();
        private readonly SahteOlcumRepository _olcumler = new();
        private readonly SahteOgunRepository _ogunler = new();
        private readonly SahteHedefRepository _hedefler = new();

        private readonly Kullanici _kisi;
        private readonly OlcumServisi _olcum;
        private readonly OgunKaydiServisi _ogun;
        private readonly HedefServisi _hedef;

        public ServisTestleri()
        {
            _kisi = new Kullanici { Ad = "Test", Soyad = "Kişi", Cinsiyet = Cinsiyet.Erkek, BoyCm = 178, DogumTarihi = DateTime.Today.AddYears(-22) };
            _kullanicilar.Ekle(_kisi);
            _olcum = new OlcumServisi(_olcumler);
            _ogun = new OgunKaydiServisi(_ogunler, _besinler);
            _hedef = new HedefServisi(_hedefler, _olcumler, _kullanicilar);
        }

        private void Olc(decimal kilo, int gunOnce = 0) =>
            _olcum.Ekle(new Olcum { KullaniciId = _kisi.Id, KiloKg = kilo, Tarih = DateTime.Today.AddDays(-gunOnce) });

        private Hedef Yeni(decimal kilo, int gun = 100, HedefTuru tur = HedefTuru.KiloVer) => new()
        {
            KullaniciId = _kisi.Id, HedefTuru = tur, HedefKiloKg = kilo,
            BaslangicTarihi = DateTime.Today.AddDays(-50), BitisTarihi = DateTime.Today.AddDays(gun)
        };

        private static Hedef Kopya(Hedef h, HedefDurumu durum) => new()
        {
            Id = h.Id, KullaniciId = h.KullaniciId, HedefTuru = h.HedefTuru, HedefKiloKg = h.HedefKiloKg,
            BaslangicTarihi = h.BaslangicTarihi, BitisTarihi = h.BitisTarihi, Durum = durum
        };

        [Theory]
        [InlineData(17, false)]
        [InlineData(18, true)]
        public void On_sekiz_yas_alti_kaydedilmez(int yas, bool gecerli)
        {
            var k = new Kullanici { Ad = "A", Soyad = "B", Cinsiyet = Cinsiyet.Kadin, BoyCm = 160, DogumTarihi = DateTime.Today.AddYears(-yas) };
            var hata = Record.Exception(() => new KullaniciServisi(_kullanicilar).Ekle(k));
            Assert.Equal(gecerli, hata == null);
        }

        [Fact]
        public void Ayni_gune_ikinci_olcum_eklenemez_ama_guncellenebilir()
        {
            Olc(80);
            Assert.Throws<DogrulamaException>(() => Olc(81));
            _olcum.Guncelle(new Olcum { Id = 1, KullaniciId = _kisi.Id, KiloKg = 81, Tarih = DateTime.Today });
            Assert.Equal(81m, Assert.Single(_olcumler.Kayitlar).KiloKg);
        }

        [Fact]
        public void Besin_degeri_degisince_eski_ogun_degismez()
        {
            var besin = new Besin { Ad = "Test besini", Kalori100g = 150 };
            _besinler.Ekle(besin);
            _ogun.Ekle(new OgunKaydi { KullaniciId = _kisi.Id, BesinId = besin.Id, MiktarGram = 200, OgunTuru = OgunTuru.Kahvalti });
            besin.Kalori100g = 180;
            Assert.Equal(300m, _ogunler.Kayitlar[0].Kalori);

            // Miktar düzeltilince de kayıt anındaki değer korunur
            _ogun.Guncelle(new OgunKaydi { Id = 1, KullaniciId = _kisi.Id, BesinId = besin.Id, MiktarGram = 100, OgunTuru = OgunTuru.Kahvalti });
            Assert.Equal(150m, _ogunler.Kayitlar[0].Kalori);
        }

        [Fact]
        public void Ogunun_besini_degisince_yeni_besinin_degerleri_alinir()
        {
            _besinler.Ekle(new Besin { Ad = "Bir", Kalori100g = 100 });
            _besinler.Ekle(new Besin { Ad = "İki", Kalori100g = 50 });
            _ogun.Ekle(new OgunKaydi { KullaniciId = _kisi.Id, BesinId = 1, MiktarGram = 100 });
            _ogun.Guncelle(new OgunKaydi { Id = 1, KullaniciId = _kisi.Id, BesinId = 2, MiktarGram = 100 });
            Assert.Equal(50m, _ogunler.Kayitlar[0].Kalori);
        }

        [Fact]
        public void Ulasilan_hedef_tamamlandi_yapilabilir_ve_sonucu_sabit_kalir()
        {
            Olc(84, 50);
            var h = Yeni(75);
            _hedef.Ekle(h);
            Olc(74, 1);
            _hedef.Guncelle(Kopya(h, HedefDurumu.Tamamlandi));

            var kapali = _hedefler.IdIleGetir(h.Id)!;
            Assert.Equal(HedefDurumu.Tamamlandi, kapali.Durum);
            Assert.Equal(DateTime.Today, kapali.KapanisTarihi);

            kapali.KapanisTarihi = DateTime.Today.AddDays(-1); // hedef dün kapanmış olsun
            Olc(82);                                           // bugün yeniden kilo alınmış
            Assert.Equal(100m, new AnalizServisi(_olcum, _hedef, _ogun).IlerlemeHesapla(kapali).Yuzde);
        }

        [Fact]
        public void Suresi_dolan_hedef_kapatilabilir()
        {
            Olc(84, 50);
            var h = Yeni(75, gun: -5);
            _hedefler.Ekle(h);
            _hedef.Guncelle(Kopya(h, HedefDurumu.IptalEdildi));
            Assert.Null(_hedef.AktifHedef(_kisi.Id));
        }

        [Theory]
        [InlineData(HedefTuru.KiloVer, 90, 100)]  // ters yön
        [InlineData(HedefTuru.KiloVer, 80, 7)]    // haftada 4 kg
        [InlineData(HedefTuru.KiloVer, 58, 700)]  // 178 cm için BKİ 18,5 altı
        [InlineData(HedefTuru.KiloVer, 80, 0)]    // bitiş bugün
        [InlineData(HedefTuru.KiloAl, 80, 100)]   // ters yön
        [InlineData(HedefTuru.KiloAl, 94, 70)]    // haftada 1 kg artış
        [InlineData(HedefTuru.KiloKoru, 40, 100)] // sağlıksız koruma hedefi
        public void Uygunsuz_aktif_hedef_reddedilir(HedefTuru tur, int kilo, int gun)
        {
            Olc(84);
            Assert.Throws<DogrulamaException>(() => _hedef.Ekle(Yeni(kilo, gun, tur)));
            Assert.Empty(_hedefler.Kayitlar);
        }

        [Fact]
        public void Yeni_hedef_eskisini_kapatir_ulasilmissa_tamamlandi_sayar()
        {
            Olc(84, 50);
            _hedef.Ekle(Yeni(80));
            _hedef.Ekle(Yeni(78));
            Assert.Equal(HedefDurumu.IptalEdildi, _hedefler.IdIleGetir(1)!.Durum);
            Olc(77);
            _hedef.Ekle(Yeni(74));
            Assert.Equal(HedefDurumu.Tamamlandi, _hedefler.IdIleGetir(2)!.Durum);
            Assert.Single(_hedefler.Kayitlar, h => h.AktifMi);
        }

        [Fact]
        public void Formul_secimi_butun_ekranlarda_gecerlidir()
        {
            Olc(80.2m);
            var ozetPanel = new AnalizServisi(_olcum, _hedef, _ogun);
            var ogunEkrani = new AnalizServisi(_olcum, _hedef, _ogun);
            try
            {
                HesapAyarlari.BmrHesaplayici = new HarrisBenedictHesaplayici();
                Assert.Equal(1892m, ozetPanel.DurumGetir(_kisi).Bmr);
                Assert.Equal(ozetPanel.DurumGetir(_kisi).HedefKalori, ogunEkrani.GunlukOzet(_kisi, DateTime.Today).HedefKalori);
            }
            finally { HesapAyarlari.BmrHesaplayici = new MifflinStJeorHesaplayici(); }
        }
    }
}
