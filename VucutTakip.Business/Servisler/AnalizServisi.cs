using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.Business.Modeller;
using VucutTakip.Entities.Entities;

namespace VucutTakip.Business.Servisler
{
    /// <summary>Ölçüm, hedef ve öğün verilerini birleştirerek özet/analiz üretir.</summary>
    public class AnalizServisi
    {
        private readonly OlcumServisi _olcumServisi;
        private readonly HedefServisi _hedefServisi;
        private readonly OgunKaydiServisi _ogunServisi;

        public AnalizServisi(OlcumServisi? olcum = null, HedefServisi? hedef = null, OgunKaydiServisi? ogun = null)
        {
            _olcumServisi = olcum ?? new OlcumServisi();
            _hedefServisi = hedef ?? new HedefServisi();
            _ogunServisi = ogun ?? new OgunKaydiServisi();
        }

        public static List<IBmrHesaplayici> Formuller { get; } = new()
        {
            new MifflinStJeorHesaplayici(),
            new HarrisBenedictHesaplayici()
        };

        public VucutDurumu DurumGetir(Kullanici kullanici)
        {
            var son = _olcumServisi.SonOlcum(kullanici.Id);
            var hedef = _hedefServisi.AktifHedef(kullanici.Id);

            if (son == null)
                return new VucutDurumu { OlcumVar = false, HedefKilo = hedef?.HedefKiloKg };

            decimal bki = VucutHesaplari.Bki(son.KiloKg, kullanici.BoyCm);
            var formul = HesapAyarlari.BmrHesaplayici; // bütün ekranlarda ortak seçim
            decimal bmr = formul.Hesapla(kullanici, son.KiloKg);
            decimal ihtiyac = VucutHesaplari.GunlukEnerjiIhtiyaci(bmr, kullanici.AktiviteSeviyesi);
            var plan = KaloriPlanlayici.Hesapla(ihtiyac, kullanici.Cinsiyet, hedef, son.KiloKg);

            return new VucutDurumu
            {
                OlcumVar = true,
                SonKilo = son.KiloKg,
                SonOlcumTarihi = son.Tarih,
                Bki = bki,
                BkiSinifi = VucutHesaplari.BkiSinifi(bki),
                Bmr = bmr,
                BmrFormulu = formul.FormulAdi,
                GunlukIhtiyac = ihtiyac,
                HedefKalori = plan.Kalori,
                KaloriAciklamasi = plan.Aciklama,
                KaloriUyarisi = plan.Uyari,
                HedefKilo = hedef?.HedefKiloKg
            };
        }

        public GunlukBeslenmeOzeti GunlukOzet(Kullanici kullanici, DateTime tarih)
        {
            var kayitlar = _ogunServisi.Gunluk(kullanici.Id, tarih);
            var durum = DurumGetir(kullanici);

            return new GunlukBeslenmeOzeti
            {
                Tarih = tarih.Date,
                ToplamKalori = kayitlar.Sum(k => k.Kalori),
                Protein = kayitlar.Sum(k => k.Protein),
                Karbonhidrat = kayitlar.Sum(k => k.Karbonhidrat),
                Yag = kayitlar.Sum(k => k.Yag),
                HedefKalori = durum.HedefKalori,
                KayitSayisi = kayitlar.Count
            };
        }

        /// <summary>
        /// Hedefin başlangıcındaki kilo (başlangıç tarihindeki ya da ondan önceki son ölçüm; yoksa ilk ölçüm)
        /// ile güncel kiloyu karşılaştırarak ilerlemeyi hesaplar.
        /// </summary>
        public HedefIlerlemesi IlerlemeHesapla(Hedef hedef)
        {
            var olcumler = _olcumServisi.KullaniciyaGore(hedef.KullaniciId); // tarihe göre artan
            var baslangic = olcumler.LastOrDefault(o => o.Tarih <= hedef.BaslangicTarihi) ?? olcumler.FirstOrDefault();
            
            // Kapanmış hedefin sonucu, sonraki ölçümlerle değişmesin
            var guncel = hedef.KapanisTarihi is DateTime kapanis
                ? olcumler.LastOrDefault(o => o.Tarih <= kapanis) ?? baslangic
                : olcumler.LastOrDefault();

            return new HedefIlerlemesi
            {
                Tur = hedef.HedefTuru,
                BaslangicKilo = baslangic?.KiloKg,
                GuncelKilo = guncel?.KiloKg,
                HedefKilo = hedef.HedefKiloKg,
                KalanGun = Math.Max(0, (hedef.BitisTarihi.Date - DateTime.Today).Days)
            };
        }

        /// <summary>Tarih aralığındaki her gün için kalori toplamı (grafik için).</summary>
        public Dictionary<DateTime, decimal> GunlukKaloriSerisi(int kullaniciId, DateTime baslangic, DateTime bitis)
        {
            var kayitlar = _ogunServisi.TarihAraligi(kullaniciId, baslangic, bitis);
            return kayitlar.GroupBy(k => k.Tarih.Date)
                           .ToDictionary(g => g.Key, g => g.Sum(k => k.Kalori));
        }
    }
}
