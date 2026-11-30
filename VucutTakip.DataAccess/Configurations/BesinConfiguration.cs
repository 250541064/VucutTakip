using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VucutTakip.Entities.Entities;

namespace VucutTakip.DataAccess.Configurations
{
    public class BesinConfiguration : IEntityTypeConfiguration<Besin>
    {
        public void Configure(EntityTypeBuilder<Besin> b)
        {
            b.ToTable("Besinler");
            b.HasKey(x => x.Id);
            b.Property(x => x.Ad).IsRequired().HasMaxLength(100);
            b.HasIndex(x => x.Ad).IsUnique();
            b.Property(x => x.Kategori).HasConversion<int>();
            b.Property(x => x.Kalori100g).HasPrecision(6, 1);
            b.Property(x => x.Protein100g).HasPrecision(5, 1);
            b.Property(x => x.Karbonhidrat100g).HasPrecision(5, 1);
            b.Property(x => x.Yag100g).HasPrecision(5, 1);
        }
    }
}
