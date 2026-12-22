using System.Linq.Expressions;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Repositories
{
    /// <summary>Tüm tablolar için ortak CRUD sözleşmesi (interface + generic).</summary>
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> TumunuGetir();
        List<T> Filtrele(Expression<Func<T, bool>> kosul);
        T? IdIleGetir(int id);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
    }

    // Tabloya özel sorguların sözleşmeleri. Servisler bu arayüzleri kullandığı için
    // testlerde veritabanı yerine bellekteki sahte repository'ler verilebilir.

    public interface IOlcumRepository : IRepository<Olcum>
    {
        List<Olcum> KullaniciyaGore(int kullaniciId);
        Olcum? SonOlcum(int kullaniciId);
        Olcum? GununOlcumu(int kullaniciId, DateTime tarih);
    }

    public interface IBesinRepository : IRepository<Besin>
    {
        bool KullanimdaMi(int besinId);
        bool AdVarMi(string ad, int haricId = 0);
    }

    public interface IOgunKaydiRepository : IRepository<OgunKaydi>
    {
        List<OgunKaydi> TarihAraligi(int kullaniciId, DateTime baslangic, DateTime bitis);
    }

    public interface IHedefRepository : IRepository<Hedef>
    {
        Hedef? AktifHedef(int kullaniciId);

        /// <summary>Hedefi yazar ve verilen diğer hedefleri kapatır; ikisi tek işlemde olur.</summary>
        void Kaydet(Hedef hedef, IReadOnlyList<Hedef> kapatilanlar);
    }
}
