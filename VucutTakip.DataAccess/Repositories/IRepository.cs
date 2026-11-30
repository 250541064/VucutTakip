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
}
