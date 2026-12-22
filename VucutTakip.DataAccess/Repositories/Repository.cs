using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VucutTakip.DataAccess.Context;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Repositories
{
    /// <summary>
    /// IRepository<T> arayüzünün generic uygulaması.
    /// Masaüstü uygulamasında her işlem kendi kısa ömürlü DbContext'ini kullanır.
    /// Metotlar virtual'dır; alt sınıflar ihtiyaç halinde ezer (override / çok biçimlilik).
    /// </summary>
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected static AppDbContext YeniBaglam() => new AppDbContext();

        public virtual List<T> TumunuGetir()
        {
            using var db = YeniBaglam();
            return db.Set<T>().AsNoTracking().OrderBy(x => x.Id).ToList();
        }

        public virtual List<T> Filtrele(Expression<Func<T, bool>> kosul)
        {
            using var db = YeniBaglam();
            return db.Set<T>().AsNoTracking().Where(kosul).ToList();
        }

        public virtual T? IdIleGetir(int id)
        {
            using var db = YeniBaglam();
            return db.Set<T>().AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        public virtual void Ekle(T varlik)
        {
            using var db = YeniBaglam();
            db.Set<T>().Add(varlik);
            db.SaveChanges();
        }

        public virtual void Guncelle(T varlik)
        {
            using var db = YeniBaglam();
            GuncelleIsaretle(db, varlik);
            db.SaveChanges();
        }

        /// <summary>Kaydı değişmiş olarak işaretler; ilk oluşturulma tarihi hiçbir güncellemede ezilmez.</summary>
        protected static void GuncelleIsaretle(AppDbContext db, T varlik)
        {
            db.Set<T>().Update(varlik);
            db.Entry(varlik).Property(x => x.OlusturmaTarihi).IsModified = false;
        }

        public virtual void Sil(int id)
        {
            using var db = YeniBaglam();
            var varlik = db.Set<T>().Find(id)
                ?? throw new KeyNotFoundException("Silinecek kayıt bulunamadı.");
            db.Set<T>().Remove(varlik);
            db.SaveChanges();
        }
    }
}
