namespace VucutTakip.DataAccess.Context
{
    public static class VeritabaniBaslatici
    {
        /// <summary>Uygulama açılışında çağrılır; veritabanı yoksa tablolarla birlikte oluşturur.</summary>
        public static void Baslat()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
        }
    }
}
