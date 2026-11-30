using System;

namespace VucutTakip.Entities.Exceptions
{
    /// <summary>
    /// Kullanıcı girdisi kurallara uymadığında fırlatılan özel istisna.
    /// Arayüz katmanı bu istisnayı yakalayıp kullanıcıya anlamlı mesaj gösterir.
    /// </summary>
    public class DogrulamaException : Exception
    {
        public string AlanAdi { get; }

        public DogrulamaException(string alanAdi, string mesaj) : base(mesaj)
        {
            AlanAdi = alanAdi;
        }
    }
}
