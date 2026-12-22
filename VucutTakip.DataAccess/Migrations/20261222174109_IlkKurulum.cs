using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VucutTakip.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Besinler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Kategori = table.Column<int>(type: "int", nullable: false),
                    Kalori100g = table.Column<decimal>(type: "decimal(6,1)", precision: 6, scale: 1, nullable: false),
                    Protein100g = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    Karbonhidrat100g = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    Yag100g = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Besinler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    Cinsiyet = table.Column<int>(type: "int", nullable: false),
                    BoyCm = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    AktiviteSeviyesi = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hedefler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    HedefTuru = table.Column<int>(type: "int", nullable: false),
                    HedefKiloKg = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "date", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hedefler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hedefler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OgunKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    BesinId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "date", nullable: false),
                    OgunTuru = table.Column<int>(type: "int", nullable: false),
                    MiktarGram = table.Column<decimal>(type: "decimal(6,1)", precision: 6, scale: 1, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OgunKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OgunKayitlari_Besinler_BesinId",
                        column: x => x.BesinId,
                        principalTable: "Besinler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OgunKayitlari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Olcumler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "date", nullable: false),
                    KiloKg = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                    BelCm = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    YagOrani = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: true),
                    KasKutlesiKg = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Olcumler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Olcumler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Besinler",
                columns: new[] { "Id", "Ad", "Kalori100g", "Karbonhidrat100g", "Kategori", "OlusturmaTarihi", "Protein100g", "Yag100g" },
                values: new object[,]
                {
                    { 1, "Yumurta (haşlanmış)", 155m, 1.1m, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 12.6m, 10.6m },
                    { 2, "Tavuk göğsü (ızgara)", 165m, 0.0m, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 31.0m, 3.6m },
                    { 3, "Dana kıyma (az yağlı)", 215m, 0.0m, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 26.0m, 12.0m },
                    { 4, "Somon", 208m, 0.0m, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 20.0m, 13.0m },
                    { 5, "Ton balığı (suda)", 116m, 0.0m, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 26.0m, 1.0m },
                    { 6, "Beyaz peynir", 264m, 1.5m, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 17.0m, 21.0m },
                    { 7, "Yoğurt (tam yağlı)", 61m, 4.7m, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3.5m, 3.3m },
                    { 8, "Süt (tam yağlı)", 61m, 4.8m, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3.2m, 3.3m },
                    { 9, "Ayran", 36m, 2.5m, 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1.7m, 2.0m },
                    { 10, "Tam buğday ekmeği", 247m, 41.0m, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 13.0m, 3.4m },
                    { 11, "Beyaz ekmek", 265m, 49.0m, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9.0m, 3.2m },
                    { 12, "Pirinç pilavı", 150m, 28.0m, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2.7m, 3.0m },
                    { 13, "Bulgur pilavı", 120m, 22.0m, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3.5m, 2.0m },
                    { 14, "Makarna (haşlanmış)", 158m, 31.0m, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5.8m, 0.9m },
                    { 15, "Yulaf ezmesi", 389m, 66.0m, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 16.9m, 6.9m },
                    { 16, "Kırmızı mercimek çorbası", 70m, 10.0m, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4.0m, 1.5m },
                    { 17, "Kuru fasulye (pişmiş)", 120m, 18.0m, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7.0m, 2.0m },
                    { 18, "Nohut (haşlanmış)", 164m, 27.0m, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.9m, 2.6m },
                    { 19, "Muz", 89m, 23.0m, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1.1m, 0.3m },
                    { 20, "Elma", 52m, 14.0m, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0.3m, 0.2m },
                    { 21, "Portakal", 47m, 12.0m, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0.9m, 0.1m },
                    { 22, "Domates", 18m, 3.9m, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0.9m, 0.2m },
                    { 23, "Salatalık", 15m, 3.6m, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0.7m, 0.1m },
                    { 24, "Brokoli", 34m, 7.0m, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2.8m, 0.4m },
                    { 25, "Patates (haşlanmış)", 87m, 20.0m, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1.9m, 0.1m },
                    { 26, "Ceviz", 654m, 14.0m, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 15.0m, 65.0m },
                    { 27, "Badem", 579m, 22.0m, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 21.0m, 50.0m },
                    { 28, "Fıstık ezmesi", 588m, 20.0m, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 25.0m, 50.0m },
                    { 29, "Zeytinyağı", 884m, 0.0m, 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0.0m, 100.0m },
                    { 30, "Bal", 304m, 82.0m, 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0.3m, 0.0m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Besinler_Ad",
                table: "Besinler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Hedefler_KullaniciId",
                table: "Hedefler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_OgunKayitlari_BesinId",
                table: "OgunKayitlari",
                column: "BesinId");

            migrationBuilder.CreateIndex(
                name: "IX_OgunKayitlari_KullaniciId_Tarih",
                table: "OgunKayitlari",
                columns: new[] { "KullaniciId", "Tarih" });

            migrationBuilder.CreateIndex(
                name: "IX_Olcumler_KullaniciId_Tarih",
                table: "Olcumler",
                columns: new[] { "KullaniciId", "Tarih" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hedefler");

            migrationBuilder.DropTable(
                name: "OgunKayitlari");

            migrationBuilder.DropTable(
                name: "Olcumler");

            migrationBuilder.DropTable(
                name: "Besinler");

            migrationBuilder.DropTable(
                name: "Kullanicilar");
        }
    }
}
