using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.Business.Modeller;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Business.Servisler
{
    /// <summary>Tarih aralığı raporunu ve ölçüm karşılaştırmasını hazırlar.</summary>
    public class RaporServisi
    {
        private readonly OlcumServisi _olcumServisi;
        private readonly HedefServisi _hedefServisi;
        private readonly OgunKaydiServisi _ogunServisi;
        private readonly AnalizServisi _analiz;

        public RaporServisi(OlcumServisi? olcum = null, HedefServisi? hedef = null, OgunKaydiServisi? ogun = null)
        {
            _olcumServisi = olcum ?? new OlcumServisi();
            _hedefServisi = hedef ?? new HedefServisi();
            _ogunServisi = ogun ?? new OgunKaydiServisi();
            _analiz = new AnalizServisi(_olcumServisi, _hedefServisi, _ogunServisi);
        }

        public RaporVerisi Hazirla(Kullanici kullanici, DateTime baslangic, DateTime bitis)
        {
            baslangic = baslangic.Date;
            bitis = bitis.Date;
            if (bitis < baslangic)
                throw new DogrulamaException("Tarih aralığı", "Bitiş tarihi başlangıçtan önce olamaz.");

            var ogunler = _ogunServisi.TarihAraligi(kullanici.Id, baslangic, bitis);
            return new RaporVerisi
            {
                Kullanici = kullanici,
                Baslangic = baslangic,
                Bitis = bitis,
                Ogunler = ogunler,
                Gunler = ogunler.GroupBy(o => o.Tarih.Date).OrderBy(g => g.Key)
                    .Select(g => new GunSatiri(g.Key, g.Count(), g.Sum(o => o.Kalori), g.Sum(o => o.Protein),
                                               g.Sum(o => o.Karbonhidrat), g.Sum(o => o.Yag)))
                    .ToList(),
                Olcumler = _olcumServisi.KullaniciyaGore(kullanici.Id)
                    .Where(o => o.Tarih >= baslangic && o.Tarih <= bitis)
                    .Select(o => new OlcumSatiri(o.Tarih, o.KiloKg, VucutHesaplari.Bki(o.KiloKg, kullanici.BoyCm),
                                                 o.BelCm, o.YagOrani, o.KasKutlesiKg, o.Notlar))
                    .ToList(),
                // Aralıkla kesişen hedefler
                Hedefler = _hedefServisi.KullaniciyaGore(kullanici.Id)
                    .Where(h => h.BaslangicTarihi <= bitis && (h.KapanisTarihi ?? h.BitisTarihi) >= baslangic)
                    .Select(h => new HedefSatiri(h, _analiz.IlerlemeHesapla(h).Yuzde))
                    .ToList()
            };
        }

        /// <summary>İki ölçümü yan yana koyar; ölçümler hangi sırayla verilirse verilsin eski olan önce gelir.</summary>
        public static List<KarsilastirmaSatiri> Karsilastir(Olcum a, Olcum b, decimal boyCm)
        {
            var (ilk, son) = a.Tarih <= b.Tarih ? (a, b) : (b, a);
            return new()
            {
                new("Kilo", "kg", ilk.KiloKg, son.KiloKg),
                new("Vücut kitle indeksi", "", VucutHesaplari.Bki(ilk.KiloKg, boyCm), VucutHesaplari.Bki(son.KiloKg, boyCm)),
                new("Bel çevresi", "cm", ilk.BelCm, son.BelCm),
                new("Yağ oranı", "%", ilk.YagOrani, son.YagOrani),
                new("Kas kütlesi", "kg", ilk.KasKutlesiKg, son.KasKutlesiKg)
            };
        }
    }
}
