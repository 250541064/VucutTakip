using Microsoft.EntityFrameworkCore;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Repositories
{
    // Generic Repository<T>'den kalıtım alan, tabloya özel sorgular ekleyen sınıflar.

    public class KullaniciRepository : Repository<Kullanici>
    {
        public override List<Kullanici> TumunuGetir()
        {
            using var db = YeniBaglam();
            return db.Kullanicilar.AsNoTracking().OrderBy(k => k.Ad).ThenBy(k => k.Soyad).ToList();
        }
    }

    public class BesinRepository : Repository<Besin>
    {
        public override List<Besin> TumunuGetir()
        {
            using var db = YeniBaglam();
            return db.Besinler.AsNoTracking().OrderBy(b => b.Ad).ToList();
        }

        public bool KullanimdaMi(int besinId)
        {
            using var db = YeniBaglam();
            return db.OgunKayitlari.Any(o => o.BesinId == besinId);
        }

        public bool AdVarMi(string ad, int haricId = 0)
        {
            using var db = YeniBaglam();
            return db.Besinler.Any(b => b.Ad == ad && b.Id != haricId);
        }
    }

    public class OlcumRepository : Repository<Olcum>
    {
        public List<Olcum> KullaniciyaGore(int kullaniciId)
        {
            using var db = YeniBaglam();
            return db.Olcumler.AsNoTracking()
                .Where(o => o.KullaniciId == kullaniciId)
                .OrderBy(o => o.Tarih)
                .ToList();
        }

        public Olcum? SonOlcum(int kullaniciId)
        {
            using var db = YeniBaglam();
            return db.Olcumler.AsNoTracking()
                .Where(o => o.KullaniciId == kullaniciId)
                .OrderByDescending(o => o.Tarih).ThenByDescending(o => o.Id)
                .FirstOrDefault();
        }
    }

    public class OgunKaydiRepository : Repository<OgunKaydi>
    {
        /// <summary>Kalori hesabı için Besin bilgisiyle birlikte getirir.</summary>
        public List<OgunKaydi> TarihAraligi(int kullaniciId, DateTime baslangic, DateTime bitis)
        {
            using var db = YeniBaglam();
            return db.OgunKayitlari.AsNoTracking()
                .Include(o => o.Besin)
                .Where(o => o.KullaniciId == kullaniciId && o.Tarih >= baslangic.Date && o.Tarih <= bitis.Date)
                .OrderBy(o => o.Tarih).ThenBy(o => o.OgunTuru)
                .ToList();
        }

        public override void Guncelle(OgunKaydi varlik)
        {
            // Navigation property'ler dolu gelirse EF onları da güncellemeye çalışmasın
            varlik.Besin = null;
            varlik.Kullanici = null;
            base.Guncelle(varlik);
        }

        public override void Ekle(OgunKaydi varlik)
        {
            varlik.Besin = null;
            varlik.Kullanici = null;
            base.Ekle(varlik);
        }
    }

    public class HedefRepository : Repository<Hedef>
    {
        public Hedef? AktifHedef(int kullaniciId)
        {
            using var db = YeniBaglam();
            return db.Hedefler.AsNoTracking()
                .Where(h => h.KullaniciId == kullaniciId && h.AktifMi)
                .OrderByDescending(h => h.BaslangicTarihi)
                .FirstOrDefault();
        }

        /// <summary>Yeni hedef aktif yapılırken diğer hedefleri pasife çeker.</summary>
        public void DigerleriniPasifYap(int kullaniciId, int haricId)
        {
            using var db = YeniBaglam();
            var aktifler = db.Hedefler.Where(h => h.KullaniciId == kullaniciId && h.AktifMi && h.Id != haricId).ToList();
            aktifler.ForEach(h => h.AktifMi = false);
            db.SaveChanges();
        }
    }
}
