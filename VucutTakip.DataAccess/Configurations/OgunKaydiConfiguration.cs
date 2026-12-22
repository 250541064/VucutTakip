using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Configurations
{
    public class OgunKaydiConfiguration : IEntityTypeConfiguration<OgunKaydi>
    {
        public void Configure(EntityTypeBuilder<OgunKaydi> b)
        {
            b.ToTable("OgunKayitlari");
            b.HasKey(x => x.Id);
            b.Property(x => x.Tarih).HasColumnType("date");
            b.Property(x => x.OgunTuru).HasConversion<int>();
            b.Property(x => x.MiktarGram).HasPrecision(6, 1);
            b.Property(x => x.Kalori100g).HasPrecision(6, 1);
            b.Property(x => x.Protein100g).HasPrecision(5, 1);
            b.Property(x => x.Karbonhidrat100g).HasPrecision(5, 1);
            b.Property(x => x.Yag100g).HasPrecision(5, 1);

            b.HasOne(x => x.Kullanici)
             .WithMany(k => k.OgunKayitlari)
             .HasForeignKey(x => x.KullaniciId)
             .OnDelete(DeleteBehavior.Cascade);

            // Öğün kayıtlarında kullanılan bir besin silinemez
            b.HasOne(x => x.Besin)
             .WithMany(bs => bs.OgunKayitlari)
             .HasForeignKey(x => x.BesinId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.KullaniciId, x.Tarih });
        }
    }
}
