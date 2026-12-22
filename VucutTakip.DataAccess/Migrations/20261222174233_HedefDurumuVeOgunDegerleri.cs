using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VucutTakip.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class HedefDurumuVeOgunDegerleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Olcumler_KullaniciId_Tarih",
                table: "Olcumler");

            migrationBuilder.AddColumn<decimal>(
                name: "Kalori100g",
                table: "OgunKayitlari",
                type: "decimal(6,1)",
                precision: 6,
                scale: 1,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Karbonhidrat100g",
                table: "OgunKayitlari",
                type: "decimal(5,1)",
                precision: 5,
                scale: 1,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Protein100g",
                table: "OgunKayitlari",
                type: "decimal(5,1)",
                precision: 5,
                scale: 1,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Yag100g",
                table: "OgunKayitlari",
                type: "decimal(5,1)",
                precision: 5,
                scale: 1,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Durum",
                table: "Hedefler",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "KapanisTarihi",
                table: "Hedefler",
                type: "date",
                nullable: true);

            // Eski aktif/pasif bilgisi yeni durum alanına taşınır (1: Aktif, 3: İptal edildi)
            migrationBuilder.Sql(@"
                UPDATE Hedefler
                SET Durum = CASE WHEN AktifMi = 1 THEN 1 ELSE 3 END,
                    KapanisTarihi = CASE WHEN AktifMi = 1 THEN NULL
                                         WHEN BitisTarihi < CAST(GETDATE() AS date) THEN BitisTarihi
                                         ELSE CAST(GETDATE() AS date) END;");

            migrationBuilder.DropColumn(
                name: "AktifMi",
                table: "Hedefler");

            // Var olan öğünler, besin kataloğundaki bugünkü değerlerle sabitlenir
            migrationBuilder.Sql(@"
                UPDATE o
                SET o.Kalori100g = b.Kalori100g, o.Protein100g = b.Protein100g,
                    o.Karbonhidrat100g = b.Karbonhidrat100g, o.Yag100g = b.Yag100g
                FROM OgunKayitlari o INNER JOIN Besinler b ON b.Id = o.BesinId;");

            migrationBuilder.CreateIndex(
                name: "IX_Olcumler_KullaniciId_Tarih",
                table: "Olcumler",
                columns: new[] { "KullaniciId", "Tarih" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Olcumler_KullaniciId_Tarih",
                table: "Olcumler");

            migrationBuilder.DropColumn(
                name: "Kalori100g",
                table: "OgunKayitlari");

            migrationBuilder.DropColumn(
                name: "Karbonhidrat100g",
                table: "OgunKayitlari");

            migrationBuilder.DropColumn(
                name: "Protein100g",
                table: "OgunKayitlari");

            migrationBuilder.DropColumn(
                name: "Yag100g",
                table: "OgunKayitlari");

            migrationBuilder.AddColumn<bool>(
                name: "AktifMi",
                table: "Hedefler",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("UPDATE Hedefler SET AktifMi = CASE WHEN Durum = 1 THEN 1 ELSE 0 END;");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Hedefler");

            migrationBuilder.DropColumn(
                name: "KapanisTarihi",
                table: "Hedefler");

            migrationBuilder.CreateIndex(
                name: "IX_Olcumler_KullaniciId_Tarih",
                table: "Olcumler",
                columns: new[] { "KullaniciId", "Tarih" });
        }
    }
}
