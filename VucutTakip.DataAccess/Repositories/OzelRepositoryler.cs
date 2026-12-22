using Microsoft.EntityFrameworkCore;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;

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

    public class BesinRepository : Repository<Besin>, IBesinRepository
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

    public class OlcumRepository : Repository<Olcum>, IOlcumRepository
    {
        public List<Olcum> KullaniciyaGore(int kullaniciId)
        {
            using var db = YeniBaglam();
            return db.Olcumler.AsNoTracking()
                .Where(o => o.KullaniciId == kullaniciId)
                .OrderBy(o => o.Tarih).ThenBy(o => o.Id)
                .ToList();
        }

        public Olcum? GununOlcumu(int kullaniciId, DateTime tarih)
        {
            using var db = YeniBaglam();
            return db.Olcumler.AsNoTracking()
                .FirstOrDefault(o => o.KullaniciId == kullaniciId && o.Tarih == tarih.Date);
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

    public class OgunKaydiRepository : Repository<OgunKaydi>, IOgunKaydiRepository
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

    public class HedefRepository : Repository<Hedef>, IHedefRepository
    {
        public Hedef? AktifHedef(int kullaniciId)
        {
            using var db = YeniBaglam();
            return db.Hedefler.AsNoTracking()
                .Where(h => h.KullaniciId == kullaniciId && h.Durum == HedefDurumu.Aktif)
                .OrderByDescending(h => h.BaslangicTarihi)
                .FirstOrDefault();
        }

        public void Kaydet(Hedef hedef, IReadOnlyList<Hedef> kapatilanlar)
        {
            using var db = YeniBaglam();
            foreach (var eski in kapatilanlar)
                GuncelleIsaretle(db, eski);

            if (hedef.Id == 0) db.Hedefler.Add(hedef);
            else GuncelleIsaretle(db, hedef);

            db.SaveChanges(); // tek SaveChanges = tek veritabanı işlemi
        }
    }
}
