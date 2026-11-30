using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Configurations
{
    public class KullaniciConfiguration : IEntityTypeConfiguration<Kullanici>
    {
        public void Configure(EntityTypeBuilder<Kullanici> b)
        {
            b.ToTable("Kullanicilar");
            b.HasKey(x => x.Id);
            b.Property(x => x.Ad).IsRequired().HasMaxLength(50);
            b.Property(x => x.Soyad).IsRequired().HasMaxLength(50);
            b.Property(x => x.BoyCm).HasPrecision(5, 1);
            b.Property(x => x.Cinsiyet).HasConversion<int>();
            b.Property(x => x.AktiviteSeviyesi).HasConversion<int>();
            b.Property(x => x.DogumTarihi).HasColumnType("date");
        }
    }
}
