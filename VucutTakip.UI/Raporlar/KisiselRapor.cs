using System.Globalization;
using System.Text;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using VucutTakip.Business.Modeller;
using VucutTakip.Entities.Enums;
using VucutTakip.UI.Yardimcilar;
using Color = System.Drawing.Color;
using Size = QuestPDF.Infrastructure.Size;

namespace VucutTakip.UI.Raporlar
{
    /// <summary>A4 kişisel rapor. Renkleri uygulamanınkiyle aynı olsun diye Tema'dan alır.</summary>
    public class KisiselRapor : IDocument
    {
        private record Sutun<T>(string Baslik, float Agirlik, Func<T, string> Deger, bool Sagda = true);

        private const string YaziTipi = "Segoe UI";
        private const float KenarBoslugu = 40;
        private const int EtiketSiniri = 12; // daha çok ölçümde grafikteki sayılar üst üste biner

        private static readonly string Mavi = Kod(Tema.Mavi), AcikMavi = Kod(Tema.AcikMavi), Sari = Kod(Tema.Sari), Metin = Kod(Tema.Metin),
            SolukMetin = Kod(Tema.SolukMetin), MaviUstuMetin = Kod(Tema.MaviUstuMetin), Cizgi = Kod(Tema.Cizgi), HedefRengi = Kod(Tema.HedefRengi);

        private readonly RaporVerisi _veri;

        public KisiselRapor(RaporVerisi veri) => _veri = veri;

        private static string Kod(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

        public DocumentMetadata GetMetadata() => new() { Title = "Kişisel Gelişim ve Beslenme Raporu", Author = "VucutTakip" };

        public void Compose(IDocumentContainer belge) => belge.Page(sayfa =>
        {
            sayfa.Size(PageSizes.A4);
            sayfa.DefaultTextStyle(s => s.FontFamily(YaziTipi).FontSize(9.5f).FontColor(Metin));
            sayfa.Header().Column(s =>
            {
                s.Item().ShowOnce().Element(UstBant);
                s.Item().SkipOnce().Height(34); // sonraki sayfalarda bant yerine yalnızca boşluk
            });
            sayfa.Content().PaddingHorizontal(KenarBoslugu).Column(Icerik);
            sayfa.Footer().PaddingHorizontal(KenarBoslugu).PaddingVertical(18).Element(AltBilgi);
        });

        // ---------- Sayfa bölümleri ----------

        private void UstBant(IContainer alan) => alan.Background(Mavi).PaddingHorizontal(KenarBoslugu).PaddingVertical(26).Row(satir =>
        {
            var k = _veri.Kullanici;
            satir.RelativeItem().Column(s =>
            {
                s.Item().Text("Kişisel Gelişim ve Beslenme Raporu").FontSize(21).Bold().FontColor(Colors.White);
                s.Item().PaddingTop(6).Text($"{k.AdSoyad}, {k.Yas} yaş, {k.BoyCm:0.#} cm").FontSize(11).FontColor(Colors.White);
                s.Item().PaddingTop(1).Text(EnumMetin.Ad(k.AktiviteSeviyesi)).FontSize(10).FontColor(MaviUstuMetin);
            });
            satir.ConstantItem(12);
            satir.AutoItem().AlignMiddle().Background(Sari).CornerRadius(9).PaddingHorizontal(12).PaddingVertical(8).Column(s =>
            {
                s.Item().AlignCenter().Text($"{_veri.GunSayisi} gün").FontSize(14).Bold();
                s.Item().AlignCenter().Text($"{_veri.Baslangic:dd.MM.yyyy} – {_veri.Bitis:dd.MM.yyyy}").FontSize(8.5f);
            });
        });

        private void Icerik(ColumnDescriptor sutun)
        {
            sutun.Item().PaddingTop(20).Element(Kartlar);

            if (_veri.Olcumler.Count >= 2)
            {
                sutun.Item().PaddingTop(20).Element(a => BolumBasligi(a, "Kilo değişimi"));
                sutun.Item().Height(185).Svg(KiloGrafigi);
            }

            Bolum(sutun, "Ölçümler", _veri.Olcumler,
                new("Tarih", 1.1f, o => $"{o.Tarih:dd.MM.yyyy}", false),
                new("Kilo (kg)", 1, o => $"{o.KiloKg:0.0}"),
                new("BKİ", 0.8f, o => $"{o.Bki:0.0}"),
                new("Bel (cm)", 1, o => $"{o.BelCm:0.0}"),
                new("Yağ (%)", 0.9f, o => $"{o.YagOrani:0.0}"),
                new("Kas (kg)", 0.9f, o => $"{o.KasKutlesiKg:0.0}"));

            Bolum(sutun, "Hedefler", _veri.Hedefler,
                new("Hedef", 1.3f, h => EnumMetin.Ad(h.Hedef.HedefTuru), false),
                new("Durum", 1.1f, h => EnumMetin.Ad(h.Hedef.Durum), false),
                new("Hedef kilo (kg)", 1.2f, h => $"{h.Hedef.HedefKiloKg:0.0}"),
                new("Başlangıç", 1.1f, h => $"{h.Hedef.BaslangicTarihi:dd.MM.yyyy}"),
                new("Bitiş", 1.1f, h => $"{h.Hedef.BitisTarihi:dd.MM.yyyy}"),
                new("İlerleme", 0.9f, h => $"%{h.Yuzde ?? 0:0}"));

            Bolum(sutun, "Günlük beslenme", _veri.Gunler,
                new("Tarih", 1.6f, g => $"{g.Tarih:dd.MM.yyyy dddd}", false),
                new("Kayıt", 0.7f, g => $"{g.OgunSayisi}"),
                new("Kalori (kcal)", 1.1f, g => $"{g.Kalori:0}"),
                new("Protein (g)", 1, g => $"{g.Protein:0.0}"),
                new("Karbonhidrat (g)", 1.35f, g => $"{g.Karbonhidrat:0.0}"),
                new("Yağ (g)", 0.9f, g => $"{g.Yag:0.0}"));
        }

        /// <summary>Raporlar ekranındaki dört özet kutusunun aynısı.</summary>
        private void Kartlar(IContainer alan)
        {
            var v = _veri;
            bool ogunVar = v.OrtalamaKalori != null;
            var kartlar = new (string Baslik, string Deger, string Aciklama)[]
            {
                v.KiloDegisimi is decimal d
                    ? ("Kilo değişimi", $"{d:+0.0;-0.0;0.0} kg", $"{v.Olcumler[0].KiloKg:0.0} → {v.Olcumler[^1].KiloKg:0.0} kg")
                    : ("Kilo değişimi", "-", "En az iki ölçüm gerekir"),
                ("Günlük ortalama kalori", ogunVar ? $"{v.OrtalamaKalori:0} kcal" : "-", ogunVar ? "Kayıt girilen günler" : "Öğün kaydı yok"),
                ("Ortalama makrolar", ogunVar ? $"{v.OrtalamaProtein:0} / {v.OrtalamaKarbonhidrat:0} / {v.OrtalamaYag:0} g" : "-",
                    ogunVar ? "Protein / Karb. / Yağ" : "Öğün kaydı yok"),
                ("Öğün girilen gün", $"{v.Gunler.Count} / {v.GunSayisi}", $"{v.Ogunler.Count} öğün kaydı")
            };

            alan.Row(satir =>
            {
                satir.Spacing(9);
                foreach (var kart in kartlar)
                    satir.RelativeItem().Background(AcikMavi).CornerRadius(10).Padding(11).Column(s =>
                    {
                        s.Item().Text(kart.Baslik).FontSize(8).FontColor(SolukMetin);
                        s.Item().PaddingVertical(1).Text(kart.Deger).FontSize(13.5f).Bold();
                        s.Item().Text(kart.Aciklama).FontSize(8).FontColor(SolukMetin);
                    });
            });
        }

        private static void BolumBasligi(IContainer alan, string baslik) => alan.PaddingBottom(7).Text(baslik).FontSize(13).Bold();

        /// <summary>Başlıklı tablo; sayfaya sığmazsa sütun adları yeni sayfada yinelenir.</summary>
        private static void Bolum<T>(ColumnDescriptor sutun, string baslik, List<T> satirlar, params Sutun<T>[] sutunlar)
        {
            // Başlık, tablonun en az birkaç satırıyla aynı sayfada kalsın
            sutun.Item().PaddingTop(20).EnsureSpace(80).Column(bolum =>
            {
                bolum.Item().Element(a => BolumBasligi(a, baslik));
                if (satirlar.Count == 0)
                {
                    bolum.Item().Text("Bu dönemde kayıt yok.").FontColor(SolukMetin);
                    return;
                }

                bolum.Item().Table(tablo =>
                {
                    tablo.ColumnsDefinition(t => { foreach (var s in sutunlar) t.RelativeColumn(s.Agirlik); });
                    tablo.Header(ust =>
                    {
                        foreach (var s in sutunlar)
                            Hizala(ust.Cell().Background(AcikMavi).PaddingHorizontal(7).PaddingVertical(6), s.Sagda)
                                .Text(s.Baslik).FontSize(9).Bold().FontColor(SolukMetin);
                    });
                    foreach (var satir in satirlar)
                        foreach (var s in sutunlar)
                            Hizala(tablo.Cell().BorderBottom(0.75f).BorderColor(Cizgi).PaddingHorizontal(7).PaddingVertical(5), s.Sagda)
                                .Text(s.Deger(satir));
                });
            });
        }

        private static IContainer Hizala(IContainer hucre, bool sagda) => sagda ? hucre.AlignRight() : hucre;

        private void AltBilgi(IContainer alan) => alan.DefaultTextStyle(s => s.FontSize(8).FontColor(SolukMetin)).Row(satir =>
        {
            satir.RelativeItem().Text($"VucutTakip, {DateTime.Now:dd.MM.yyyy HH:mm}. Bilgilendirme amaçlıdır, tıbbi tavsiye değildir.");
            satir.AutoItem().Text(t => { t.CurrentPageNumber(); t.Span(" / "); t.TotalPages(); });
        });

        // ---------- Kilo grafiği ----------

        /// <summary>Uygulamadaki kilo grafiğinin (mavi çizgi, kesikli hedef) baskıda net kalan vektör hali.</summary>
        private string KiloGrafigi(Size boyut)
        {
            var olcumler = _veri.Olcumler;
            decimal? hedef = _veri.Hedefler.FirstOrDefault(h => h.Hedef.Durum == HedefDurumu.Aktif)?.Hedef.HedefKiloKg;

            const float sol = 40, sag = 14, ust = 16, alt = 22;
            float en = boyut.Width - sol - sag, boy = boyut.Height - ust - alt;

            var degerler = olcumler.Select(o => (double)o.KiloKg).ToList();
            if (hedef is decimal hk) degerler.Add((double)hk);
            double altSinir = Math.Floor(degerler.Min() - 0.5), ustSinir = Math.Ceiling(degerler.Max() + 1);
            double adim = new[] { 1.0, 2, 5, 10, 20, 50 }.First(a => (ustSinir - altSinir) / a <= 6 || a == 50);
            altSinir = Math.Floor(altSinir / adim) * adim;
            ustSinir = Math.Ceiling(ustSinir / adim) * adim;

            DateTime ilk = olcumler[0].Tarih, son = olcumler[^1].Tarih;
            double gunler = Math.Max(1, (son - ilk).TotalDays);
            double X(DateTime t) => sol + 12 + (en - 24) * (t - ilk).TotalDays / gunler;
            double Y(double kg) => ust + boy * (ustSinir - kg) / (ustSinir - altSinir);

            var svg = new StringBuilder();
            void Yaz(FormattableString parca) => svg.Append(parca.ToString(CultureInfo.InvariantCulture)); // SVG'de ondalık ayırıcı nokta olmalı
            void Yazi(double x, double y, string metin, string renk, string hiza, double punto = 8) =>
                Yaz($"<text x=\"{x:0.##}\" y=\"{y:0.##}\" fill=\"{renk}\" font-size=\"{punto}\" font-family=\"{YaziTipi}\" text-anchor=\"{hiza}\">{metin}</text>");

            Yaz($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{boyut.Width}\" height=\"{boyut.Height}\" viewBox=\"0 0 {boyut.Width} {boyut.Height}\">");
            for (double kg = altSinir; kg <= ustSinir + 0.001; kg += adim)
            {
                Yaz($"<line x1=\"{sol}\" x2=\"{sol + en}\" y1=\"{Y(kg):0.##}\" y2=\"{Y(kg):0.##}\" stroke=\"{Cizgi}\" stroke-width=\"0.75\"/>");
                Yazi(sol - 7, Y(kg) + 3, $"{kg:0} kg", SolukMetin, "end");
            }

            int tarihSayisi = (int)Math.Min(6, gunler);
            for (int i = 0; i <= tarihSayisi; i++)
            {
                var gun = ilk.AddDays(Math.Round(gunler * i / tarihSayisi));
                if (gun <= son) Yazi(X(gun), boyut.Height - 6, $"{gun:dd.MM}", SolukMetin, "middle");
            }

            if (hedef is decimal h)
            {
                Yaz($"<line x1=\"{sol}\" x2=\"{sol + en}\" y1=\"{Y((double)h):0.##}\" y2=\"{Y((double)h):0.##}\" stroke=\"{HedefRengi}\" stroke-width=\"1\" stroke-dasharray=\"4 3\"/>");
                Yazi(sol + 3, Y((double)h) - 4, $"Hedef: {h:0.0} kg", HedefRengi, "start");
            }

            string noktalar = string.Join(" ", olcumler.Select(o => string.Create(CultureInfo.InvariantCulture, $"{X(o.Tarih):0.##},{Y((double)o.KiloKg):0.##}")));
            Yaz($"<polyline points=\"{noktalar}\" fill=\"none\" stroke=\"{Mavi}\" stroke-width=\"2.5\" stroke-linejoin=\"round\"/>");
            foreach (var o in olcumler)
            {
                double x = X(o.Tarih), y = Y((double)o.KiloKg);
                Yaz($"<circle cx=\"{x:0.##}\" cy=\"{y:0.##}\" r=\"3.5\" fill=\"{Mavi}\"/>");
                if (olcumler.Count <= EtiketSiniri) Yazi(x, y - 7, $"{o.KiloKg:0.0}", Metin, "middle", 8.5);
            }
            return svg.Append("</svg>").ToString();
        }
    }
}
