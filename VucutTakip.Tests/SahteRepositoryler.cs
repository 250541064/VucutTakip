using System.Linq.Expressions;
using VucutTakip.DataAccess.Repositories;
using VucutTakip.Entities.Entities;

namespace VucutTakip.Tests
{
    /// <summary>Veritabanı yerine bellekte çalışan repository; servis kuralları bununla test edilir.</summary>
    public class SahteRepository<T> : IRepository<T> where T : BaseEntity
    {
        public List<T> Kayitlar { get; } = new();

        public List<T> TumunuGetir() => Kayitlar.ToList();
        public List<T> Filtrele(Expression<Func<T, bool>> kosul) => Kayitlar.Where(kosul.Compile()).ToList();
        public T? IdIleGetir(int id) => Kayitlar.FirstOrDefault(x => x.Id == id);

        public void Ekle(T varlik)
        {
            varlik.Id = Kayitlar.Count == 0 ? 1 : Kayitlar.Max(x => x.Id) + 1;
            Kayitlar.Add(varlik);
        }

        public void Guncelle(T varlik)
        {
            Kayitlar.RemoveAll(x => x.Id == varlik.Id);
            Kayitlar.Add(varlik);
        }

        public void Sil(int id) => Kayitlar.RemoveAll(x => x.Id == id);
    }

    public class SahteOlcumRepository : SahteRepository<Olcum>, IOlcumRepository
    {
        public List<Olcum> KullaniciyaGore(int kullaniciId) =>
            Kayitlar.Where(o => o.KullaniciId == kullaniciId).OrderBy(o => o.Tarih).ThenBy(o => o.Id).ToList();
        public Olcum? SonOlcum(int kullaniciId) => KullaniciyaGore(kullaniciId).LastOrDefault();
        public Olcum? GununOlcumu(int kullaniciId, DateTime tarih) =>
            Kayitlar.FirstOrDefault(o => o.KullaniciId == kullaniciId && o.Tarih == tarih.Date);
    }

    public class SahteOgunRepository : SahteRepository<OgunKaydi>, IOgunKaydiRepository
    {
        public List<OgunKaydi> TarihAraligi(int kullaniciId, DateTime baslangic, DateTime bitis) =>
            Kayitlar.Where(o => o.KullaniciId == kullaniciId && o.Tarih >= baslangic && o.Tarih <= bitis).ToList();
    }

    public class SahteHedefRepository : SahteRepository<Hedef>, IHedefRepository
    {
        public Hedef? AktifHedef(int kullaniciId) =>
            Kayitlar.Where(h => h.KullaniciId == kullaniciId && h.AktifMi)
                    .OrderByDescending(h => h.BaslangicTarihi).FirstOrDefault();

        public void Kaydet(Hedef hedef, IReadOnlyList<Hedef> kapatilanlar)
        {
            foreach (var eski in kapatilanlar) Guncelle(eski);
            if (hedef.Id == 0) Ekle(hedef);
            else Guncelle(hedef);
        }
    }
}
