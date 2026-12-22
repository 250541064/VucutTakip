using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Configurations
{
    public class HedefConfiguration : IEntityTypeConfiguration<Hedef>
    {
        public void Configure(EntityTypeBuilder<Hedef> b)
        {
            b.ToTable("Hedefler");
            b.HasKey(x => x.Id);
            b.Property(x => x.HedefTuru).HasConversion<int>();
            b.Property(x => x.HedefKiloKg).HasPrecision(5, 1);
            b.Property(x => x.BaslangicTarihi).HasColumnType("date");
            b.Property(x => x.BitisTarihi).HasColumnType("date");
            b.Property(x => x.Durum).HasConversion<int>();
            b.Property(x => x.KapanisTarihi).HasColumnType("date");

            b.HasOne(x => x.Kullanici)
             .WithMany(k => k.Hedefler)
             .HasForeignKey(x => x.KullaniciId)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
