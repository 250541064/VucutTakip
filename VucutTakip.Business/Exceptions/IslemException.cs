namespace VucutTakip.Business.Exceptions
{
    /// <summary>
    /// Veritabanı veya iş kuralı kaynaklı, kullanıcıya gösterilebilecek hata.
    /// Teknik hata (InnerException) korunur, mesaj ise sade tutulur.
    /// </summary>
    public class IslemException : Exception
    {
        public IslemException(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
    }
}
