using System;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Entities.Entities
{
    /// <summary>
    /// Tüm tabloların ortak atası (soyut sınıf + kalıtım).
    /// Her varlık kendi doğrulama kuralını Dogrula() ile tanımlamak zorundadır (çok biçimlilik).
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        /// <summary>Kayıt veritabanına yazılmadan önce iş katmanı tarafından çağrılır.</summary>
        public abstract void Dogrula();

        // Alt sınıfların ortak kullandığı yardımcı doğrulama metotları (protected: sadece alt sınıflar erişir)
        protected static void BosOlamaz(string deger, string alanAdi)
        {
            if (string.IsNullOrWhiteSpace(deger))
                throw new DogrulamaException(alanAdi, $"{alanAdi} alanı boş bırakılamaz.");
        }

        protected static void AralikKontrol(decimal deger, decimal min, decimal max, string alanAdi)
        {
            if (deger < min || deger > max)
                throw new DogrulamaException(alanAdi, $"{alanAdi} {min} ile {max} arasında olmalıdır.");
        }
    }
}
