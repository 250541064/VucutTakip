using System.Drawing;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using VucutTakip.Business.Modeller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Raporlar
{
    /// <summary>DevExpress XtraReports ile hazırlanan A4 kişisel rapor (PDF çıktısı).</summary>
    public class KisiselRapor : XtraReport
    {
        private record Sutun(string Baslik, string Alan, float Agirlik, string Bicim = "{0}", bool Sagda = true);

        private static readonly Color Vurgu = Color.FromArgb(0, 84, 153);
        private static readonly Color Cizgi = Color.FromArgb(210, 214, 220);
        private static readonly Color BaslikZemini = Color.FromArgb(238, 242, 247);

        private readonly float _genislik;
        private int _bolumSirasi;

        public KisiselRapor(RaporVerisi veri)
        {
            PaperKind = DXPaperKind.A4;
            Margins = new DXMargins(60, 60, 125, 60); // üst boşluk, DevExpress deneme sürümü uyarısının başlığa binmemesi için
            Font = new DXFont("Segoe UI", 9.5f);
            DisplayName = "Kişisel gelişim raporu";
            _genislik = PageWidth - 120f;

            Bands.Add(new DetailBand { HeightF = 0 });
            Bands.Add(UstBolum(veri));
            Bands.Add(AltBilgi());

            BolumEkle("Ölçümler", veri.Olcumler,
                new Sutun("Tarih", nameof(OlcumSatiri.Tarih), 1.1f, "{0:dd.MM.yyyy}", false),
                new Sutun("Kilo (kg)", nameof(OlcumSatiri.KiloKg), 1, "{0:0.0}"),
                new Sutun("BKİ", nameof(OlcumSatiri.Bki), 0.8f, "{0:0.0}"),
                new Sutun("Bel (cm)", nameof(OlcumSatiri.BelCm), 1, "{0:0.0}"),
                new Sutun("Yağ (%)", nameof(OlcumSatiri.YagOrani), 0.9f, "{0:0.0}"),
                new Sutun("Kas (kg)", nameof(OlcumSatiri.KasKutlesiKg), 0.9f, "{0:0.0}"));

            BolumEkle("Hedefler", veri.Hedefler.Select(h => new
                {
                    Hedef = EnumMetin.Ad(h.Hedef.HedefTuru),
                    Durum = EnumMetin.Ad(h.Hedef.Durum),
                    h.Hedef.HedefKiloKg,
                    h.Hedef.BaslangicTarihi,
                    h.Hedef.BitisTarihi,
                    Yuzde = h.Yuzde ?? 0
                }).ToList(),
                new Sutun("Hedef", "Hedef", 1.3f, Sagda: false),
                new Sutun("Durum", "Durum", 1.1f, Sagda: false),
                new Sutun("Hedef kilo (kg)", "HedefKiloKg", 1.1f, "{0:0.0}"),
                new Sutun("Başlangıç", "BaslangicTarihi", 1.1f, "{0:dd.MM.yyyy}"),
                new Sutun("Bitiş", "BitisTarihi", 1.1f, "{0:dd.MM.yyyy}"),
                new Sutun("İlerleme", "Yuzde", 0.9f, "%{0:0}"));

            BolumEkle("Günlük beslenme", veri.Gunler,
                new Sutun("Tarih", nameof(GunSatiri.Tarih), 1.5f, "{0:dd.MM.yyyy dddd}", false),
                new Sutun("Kayıt", nameof(GunSatiri.OgunSayisi), 0.7f),
                new Sutun("Kalori (kcal)", nameof(GunSatiri.Kalori), 1.1f, "{0:0}"),
                new Sutun("Protein (g)", nameof(GunSatiri.Protein), 1, "{0:0.0}"),
                new Sutun("Karbonhidrat (g)", nameof(GunSatiri.Karbonhidrat), 1.3f, "{0:0.0}"),
                new Sutun("Yağ (g)", nameof(GunSatiri.Yag), 0.9f, "{0:0.0}"));
        }

        /// <summary>Başlık, kişi bilgisi, dönem özeti ve kilo grafiği.</summary>
        private ReportHeaderBand UstBolum(RaporVerisi veri)
        {
            var k = veri.Kullanici;
            var bant = new ReportHeaderBand();
            bant.Controls.Add(Etiket("Kişisel Gelişim ve Beslenme Raporu", 0, 32, 18f, DXFontStyle.Bold, Vurgu));
            bant.Controls.Add(Etiket($"{k.AdSoyad}  •  {k.Yas} yaş  •  {k.BoyCm:0.#} cm  •  {EnumMetin.Ad(k.AktiviteSeviyesi)}", 36, 20, 10.5f));
            bant.Controls.Add(Etiket($"Dönem: {veri.Baslangic:dd.MM.yyyy} – {veri.Bitis:dd.MM.yyyy} ({veri.GunSayisi} gün)", 56, 20, 10.5f));

            string kilo = veri.KiloDegisimi is decimal d
                ? $"Kilo: {veri.Olcumler[0].KiloKg:0.0} → {veri.Olcumler[^1].KiloKg:0.0} kg ({d:+0.0;-0.0;0.0} kg)"
                : "Kilo değişimi için dönemde en az iki ölçüm gerekir.";
            string beslenme = veri.OrtalamaKalori is decimal kalori
                ? $"Günlük ortalama: {kalori:0} kcal  •  Protein {veri.OrtalamaProtein:0} g, karbonhidrat {veri.OrtalamaKarbonhidrat:0} g, yağ {veri.OrtalamaYag:0} g  ({veri.Gunler.Count} günlük kayıt)"
                : "Dönemde öğün kaydı yok.";
            var ozet = Etiket(kilo + "\n" + beslenme, 86, 48, 10.5f);
            ozet.Multiline = true;
            ozet.BackColor = BaslikZemini;
            ozet.Padding = new PaddingInfo(10, 10, 6, 6, 100F);
            bant.Controls.Add(ozet);
            bant.HeightF = 142;

            if (veri.Olcumler.Count >= 2)
            {
                bant.Controls.Add(KiloGrafigiHazirla(veri.Olcumler, 146));
                bant.HeightF = 350;
            }
            return bant;
        }

        private XRChart KiloGrafigiHazirla(List<OlcumSatiri> olcumler, float ust)
        {
            var grafik = new XRChart
            {
                BoundsF = new RectangleF(0, ust, _genislik, 200),
                Borders = BorderSide.None
            };
            grafik.Legend.Visibility = DefaultBoolean.False;
            var seri = new Series("Kilo", ViewType.Line) { ArgumentScaleType = ScaleType.DateTime };
            foreach (var o in olcumler)
                seri.Points.Add(new SeriesPoint(o.Tarih, (double)o.KiloKg));
            if (seri.View is LineSeriesView cizgi)
            {
                cizgi.Color = Vurgu;
                cizgi.MarkerVisibility = DefaultBoolean.True;
                cizgi.LineMarkerOptions.Size = 6;
            }
            grafik.Series.Add(seri);
            if (grafik.Diagram is XYDiagram diyagram)
            {
                diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = false;
                diyagram.AxisY.Label.TextPattern = "{V:0.#} kg";
                diyagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
                diyagram.AxisX.Label.TextPattern = "{A:dd.MM}";
            }
            return grafik;
        }

        private PageFooterBand AltBilgi()
        {
            var bant = new PageFooterBand { HeightF = 24 };
            var not = Etiket($"VucutTakip  •  {DateTime.Now:dd.MM.yyyy HH:mm}  •  Bilgilendirme amaçlıdır, tıbbi tavsiye değildir.", 6, 18, 8f, renk: Color.DimGray);
            not.WidthF = _genislik - 80;
            var sayfa = new XRPageInfo
            {
                BoundsF = new RectangleF(_genislik - 80, 6, 80, 18),
                TextFormatString = "{0} / {1}",
                TextAlignment = TextAlignment.MiddleRight,
                Font = new DXFont("Segoe UI", 8f),
                ForeColor = Color.DimGray
            };
            bant.Controls.AddRange(new XRControl[] { not, sayfa });
            return bant;
        }

        /// <summary>Başlıklı ve veriye bağlı bir tablo bölümü ekler; tablo sayfaya sığmazsa sütun başlıkları yinelenir.</summary>
        private void BolumEkle<T>(string baslik, List<T> satirlar, params Sutun[] sutunlar)
        {
            var bolum = new DetailReportBand { Level = _bolumSirasi++ };
            Bands.Add(bolum);

            var adBandi = new ReportHeaderBand { HeightF = 40, KeepTogether = true };
            adBandi.Controls.Add(Etiket(baslik, 12, 24, 12.5f, DXFontStyle.Bold, Vurgu));
            bolum.Bands.Add(adBandi);

            if (satirlar.Count == 0)
            {
                var bos = new DetailBand { HeightF = 22 };
                bos.Controls.Add(Etiket("Bu dönemde kayıt yok.", 0, 20, 9.5f, renk: Color.DimGray));
                bolum.Bands.Add(bos);
                return;
            }

            bolum.DataSource = satirlar;
            var ustBant = new GroupHeaderBand { HeightF = 24, RepeatEveryPage = true };
            ustBant.Controls.Add(Tablo(sutunlar, baslikMi: true));
            var detay = new DetailBand { HeightF = 22 };
            detay.Controls.Add(Tablo(sutunlar, baslikMi: false));
            bolum.Bands.AddRange(new Band[] { ustBant, detay });
        }

        private XRTable Tablo(Sutun[] sutunlar, bool baslikMi)
        {
            var tablo = new XRTable { BoundsF = new RectangleF(0, 0, _genislik, baslikMi ? 24 : 22) };
            tablo.BeginInit();
            var satir = new XRTableRow();
            foreach (var s in sutunlar)
            {
                var hucre = new XRTableCell
                {
                    Weight = s.Agirlik,
                    TextAlignment = s.Sagda ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft,
                    Padding = new PaddingInfo(6, 6, 0, 0, 100F),
                    Borders = BorderSide.Bottom,
                    BorderColor = Cizgi
                };
                if (baslikMi)
                {
                    hucre.Text = s.Baslik;
                    hucre.BackColor = BaslikZemini;
                    hucre.Font = new DXFont("Segoe UI", 9.5f, DXFontStyle.Bold);
                }
                else
                {
                    hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{s.Alan}]"));
                    hucre.TextFormatString = s.Bicim;
                }
                satir.Cells.Add(hucre);
            }
            tablo.Rows.Add(satir);
            tablo.EndInit();
            return tablo;
        }

        private XRLabel Etiket(string metin, float ust, float yukseklik, float punto,
            DXFontStyle stil = DXFontStyle.Regular, Color? renk = null) => new()
        {
            Text = metin,
            BoundsF = new RectangleF(0, ust, _genislik, yukseklik),
            Font = new DXFont("Segoe UI", punto, stil),
            ForeColor = renk ?? Color.Black,
            TextAlignment = TextAlignment.MiddleLeft
        };
    }
}
