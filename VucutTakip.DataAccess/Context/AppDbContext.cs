using Microsoft.EntityFrameworkCore;
using VucutTakip.DataAccess.Seed;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> secenekler) : base(secenekler) { }

        public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
        public DbSet<Olcum> Olcumler => Set<Olcum>();
        public DbSet<Besin> Besinler => Set<Besin>();
        public DbSet<OgunKaydi> OgunKayitlari => Set<OgunKaydi>();
        public DbSet<Hedef> Hedefler => Set<Hedef>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(Ayarlar.BaglantiDizesi);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurations klasöründeki tüm IEntityTypeConfiguration<T> sınıflarını uygular
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Başlangıç besin kataloğu
            modelBuilder.Entity<Besin>().HasData(BesinVerisi.Liste);
        }
    }
}
