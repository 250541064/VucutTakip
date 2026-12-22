using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.Business.Modeller;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using Xunit;

namespace VucutTakip.Tests
{
    public class KaloriPlanlayiciTestleri
    {
        private static Hedef H(HedefTuru tur, decimal kilo, int gun) => new()
        {
            KullaniciId = 1, HedefTuru = tur, HedefKiloKg = kilo,
            BaslangicTarihi = DateTime.Today.AddDays(-30), BitisTarihi = DateTime.Today.AddDays(gun)
        };

        [Fact]
        public void Bmr_formulleri_bilinen_ornekle_uyusur()
        {
            var k = new Kullanici { Cinsiyet = Cinsiyet.Erkek, BoyCm = 178, DogumTarihi = DateTime.Today.AddYears(-22) };
            Assert.Equal(1810m, new MifflinStJeorHesaplayici().Hesapla(k, 80.2m)); // 802 + 1112,5 - 110 + 5 = 1809,5
            Assert.Equal(1892m, new HarrisBenedictHesaplayici().Hesapla(k, 80.2m));
        }

        [Fact]
        public void Hedef_yoksa_kalori_gunluk_ihtiyactir() =>
            Assert.Equal(2000m, KaloriPlanlayici.Hesapla(2000, Cinsiyet.Kadin, null, 70).Kalori);

        [Fact]
        public void Ihtiyaci_dusuk_kiside_kilo_verme_kalorisi_ihtiyaci_asmaz()
        {
            var plan = KaloriPlanlayici.Hesapla(1082, Cinsiyet.Kadin, H(HedefTuru.KiloVer, 42, 70), 45);
            Assert.Equal(1082m, plan.Kalori);
            Assert.NotNull(plan.Uyari);
        }

        [Fact]
        public void Acik_hedefin_hizina_gore_hesaplanir()
        {
            var yavas = KaloriPlanlayici.Hesapla(2489, Cinsiyet.Erkek, H(HedefTuru.KiloVer, 77.2m, 70), 80.2m); // 0,3 kg/hafta
            var hizli = KaloriPlanlayici.Hesapla(2489, Cinsiyet.Erkek, H(HedefTuru.KiloVer, 72.2m, 70), 80.2m); // 0,8 kg/hafta
            Assert.Equal(2159m, yavas.Kalori); // 0,3 x 7700 / 7 = 330
            Assert.Equal(1609m, hizli.Kalori); // 0,8 x 7700 / 7 = 880
        }

        [Fact]
        public void Gerceklesemeyecek_hiz_sinirlanir_ve_uyari_verir()
        {
            var plan = KaloriPlanlayici.Hesapla(3500, Cinsiyet.Erkek, H(HedefTuru.KiloVer, 90, 14), 100); // 5 kg/hafta
            Assert.Equal(2510m, plan.Kalori); // en fazla 0,9 kg/hafta = 990 kcal
            Assert.NotNull(plan.Uyari);
        }

        [Fact]
        public void Suresi_dolan_ve_ulasilan_hedef_kaloriyi_dusurmez()
        {
            Assert.Equal(2400m, KaloriPlanlayici.Hesapla(2400, Cinsiyet.Erkek, H(HedefTuru.KiloVer, 75, -1), 80).Kalori);
            Assert.Equal(2400m, KaloriPlanlayici.Hesapla(2400, Cinsiyet.Erkek, H(HedefTuru.KiloVer, 75, 30), 74).Kalori);
        }

        [Theory]
        [InlineData(HedefTuru.KiloVer, 84.0, 80.2, 75.0, 42)]   // yarı yolda
        [InlineData(HedefTuru.KiloVer, 84.0, 73.0, 75.0, 100)]  // hedef aşıldı
        [InlineData(HedefTuru.KiloVer, 84.0, 88.0, 75.0, 0)]    // ters yön
        [InlineData(HedefTuru.KiloVer, 70.0, 80.0, 75.0, 0)]    // başlangıç hedefin altında, sonra kilo alınmış
        [InlineData(HedefTuru.KiloVer, 75.0, 75.0, 75.0, 100)]  // sıfıra bölme durumu
        [InlineData(HedefTuru.KiloVer, 84.0, 75.01, 75.0, 99)]  // ulaşmadan 100 görünmez
        [InlineData(HedefTuru.KiloAl, 60.0, 63.0, 66.0, 50)]
        [InlineData(HedefTuru.KiloAl, 60.0, 67.0, 66.0, 100)]
        [InlineData(HedefTuru.KiloKoru, 75.0, 85.0, 75.0, 0)]   // korumada 10 kg sapma başarı değildir
        [InlineData(HedefTuru.KiloKoru, 80.0, 76.0, 75.0, 100)] // ±2 kg içinde
        public void Ilerleme_yuzdesi(HedefTuru tur, double bas, double guncel, double hedef, int beklenen)
        {
            var i = new HedefIlerlemesi { Tur = tur, BaslangicKilo = (decimal)bas, GuncelKilo = (decimal)guncel, HedefKilo = (decimal)hedef };
            Assert.Equal((decimal)beklenen, i.Yuzde!.Value);
        }
    }
}
