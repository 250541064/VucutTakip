using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VucutTakip.Business.Exceptions;
using VucutTakip.DataAccess.Repositories;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Business.Servisler
{
    /// <summary>
    /// Tüm servislerin ortak atası (generic soyut sınıf).
    /// Kayıt öncesi doğrulama + veritabanı hatalarını anlaşılır mesaja çevirme burada yapılır.
    /// Alt sınıflar EkKontrol / SilmeKontrol metotlarını ezerek kendi kurallarını ekler.
    /// </summary>
    public abstract class ServisBase<T> where T : BaseEntity
    {
        protected readonly IRepository<T> Repo;

        protected ServisBase(IRepository<T> repo)
        {
            Repo = repo;
        }

        public virtual List<T> Listele() => Calistir(() => Repo.TumunuGetir());

        public T? Getir(int id) => Calistir(() => Repo.IdIleGetir(id));

        public void Ekle(T varlik)
        {
            varlik.Dogrula();          // çok biçimli çağrı: her varlık kendi kuralını uygular
            EkKontrol(varlik, yeniKayit: true);
            Calistir(() => Yaz(varlik, yeniKayit: true));
        }

        public void Guncelle(T varlik)
        {
            if (varlik.Id <= 0)
                throw new DogrulamaException("Kayıt", "Güncellenecek kayıt seçilmedi.");
            varlik.Dogrula();
            EkKontrol(varlik, yeniKayit: false);
            Calistir(() => Yaz(varlik, yeniKayit: false));
        }

        public void Sil(int id)
        {
            SilmeKontrol(id);
            Calistir(() => Repo.Sil(id));
        }

        // Alt sınıfların isteğe bağlı olarak ezdiği kancalar
        protected virtual void EkKontrol(T varlik, bool yeniKayit) { }
        protected virtual void SilmeKontrol(int id) { }

        /// <summary>Kaydın veritabanına yazılması; birden çok kaydı birlikte yazması gereken servis ezer.</summary>
        protected virtual void Yaz(T varlik, bool yeniKayit)
        {
            if (yeniKayit) Repo.Ekle(varlik);
            else Repo.Guncelle(varlik);
        }

        // ---- Hata yönetimi ----
        protected static void Calistir(Action islem) => Calistir(() => { islem(); return true; });

        protected static TSonuc Calistir<TSonuc>(Func<TSonuc> islem)
        {
            try
            {
                return islem();
            }
            catch (DogrulamaException) { throw; }
            catch (IslemException) { throw; }
            catch (KeyNotFoundException ex)
            {
                throw new IslemException(ex.Message, ex);
            }
            catch (DbUpdateException ex)
            {
                throw new IslemException("Kayıt veritabanına yazılamadı. Bu kayda bağlı başka kayıtlar olabilir.", ex);
            }
            catch (SqlException ex)
            {
                throw new IslemException("Veritabanına bağlanılamadı. SQL Server LocalDB'nin kurulu olduğundan emin olun.", ex);
            }
            catch (FileNotFoundException ex)
            {
                throw new IslemException(ex.Message, ex);
            }
        }
    }
}
