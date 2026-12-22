using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;

namespace VucutTakip.DataAccess.Context
{
    /// <summary>Uygulama açılışında veritabanını hazırlar ve bekleyen migration'ları uygular.</summary>
    public static class VeritabaniBaslatici
    {
        /// <summary>Migration öncesi alınan yedeklerin klasörü.</summary>
        public static string YedekKlasoru => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VucutTakip", "Yedekler");

        public static void Baslat()
        {
            using var db = new AppDbContext();
            if (db.Database.CanConnect())
            {
                EskiKurulumuTanit(db);
                if (db.Database.GetPendingMigrations().Any())
                    Yedekle(db);
            }
            db.Database.Migrate(); // veritabanı yoksa oluşturur, varsa yalnızca eksik adımları uygular
        }

        /// <summary>
        /// İlk sürüm veritabanını EnsureCreated ile kuruyordu ve migration geçmişi tutmuyordu.
        /// Böyle bir veritabanında ilk migration "uygulanmış" sayılır; tablolar ve veriler korunur.
        /// </summary>
        private static void EskiKurulumuTanit(AppDbContext db)
        {
            var gecmis = db.GetService<IHistoryRepository>();
            if (gecmis.Exists() || !db.GetService<IRelationalDatabaseCreator>().HasTables()) return;

            string ilk = db.Database.GetMigrations().First();
            db.Database.ExecuteSqlRaw(gecmis.GetCreateScript());
            db.Database.ExecuteSqlRaw(gecmis.GetInsertScript(new HistoryRow(ilk, ProductInfo.GetVersion())));
        }

        private static void Yedekle(AppDbContext db)
        {
            Directory.CreateDirectory(YedekKlasoru);
            string ad = db.Database.GetDbConnection().Database;
            string yol = Path.Combine(YedekKlasoru, $"{ad}_{DateTime.Now:yyyyMMdd_HHmmss}.bak");
            db.Database.ExecuteSqlRaw("BACKUP DATABASE {0} TO DISK = {1} WITH INIT, COPY_ONLY", ad, yol);
        }
    }
}
