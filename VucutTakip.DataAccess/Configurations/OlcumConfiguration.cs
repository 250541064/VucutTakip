using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Configurations
{
    public class OlcumConfiguration : IEntityTypeConfiguration<Olcum>
    {
        public void Configure(EntityTypeBuilder<Olcum> b)
        {
            b.ToTable("Olcumler");
            b.HasKey(x => x.Id);
            b.Property(x => x.Tarih).HasColumnType("date");
            b.Property(x => x.KiloKg).HasPrecision(5, 1);
            b.Property(x => x.BelCm).HasPrecision(5, 1);
            b.Property(x => x.YagOrani).HasPrecision(4, 1);
            b.Property(x => x.KasKutlesiKg).HasPrecision(5, 1);
            b.Property(x => x.Notlar).HasMaxLength(500);

            // 1 kullanıcı → çok ölçüm; kullanıcı silinince ölçümleri de silinir
            b.HasOne(x => x.Kullanici)
             .WithMany(k => k.Olcumler)
             .HasForeignKey(x => x.KullaniciId)
             .OnDelete(DeleteBehavior.Cascade);

            // Bir kullanıcının bir günde tek ölçümü olur
            b.HasIndex(x => new { x.KullaniciId, x.Tarih }).IsUnique();
        }
    }
}
