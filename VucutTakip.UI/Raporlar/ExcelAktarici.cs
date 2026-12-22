using System.Drawing;
using DevExpress.Spreadsheet;
using DevExpress.XtraSpreadsheet;
using VucutTakip.Business.Modeller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Raporlar
{
    /// <summary>Raporu her bölümü ayrı sayfada, sayıları ve tarihleri gerçek Excel değeri olacak şekilde yazar.</summary>
    public class ExcelAktarici : IRaporAktarici
    {
        public string BicimAdi => "Excel";
        public string Uzanti => ".xlsx";

        public void Aktar(RaporVerisi veri, string dosyaYolu)
        {
            using var denetim = new SpreadsheetControl(); // ekranda gösterilmez, yalnızca belge üretir
            Doldur(denetim.Document, veri);
            denetim.Document.SaveDocument(dosyaYolu, DocumentFormat.Xlsx);
        }

        public static void Doldur(IWorkbook kitap, RaporVerisi veri)
        {
            var k = veri.Kullanici;
            var ozet = kitap.Worksheets[0];
            ozet.Name = "Özet";
            SayfaDoldur(ozet, new[] { "Bilgi", "Değer" }, new List<object?[]>
            {
                new object?[] { "Ad Soyad", k.AdSoyad },
                new object?[] { "Yaş", k.Yas },
                new object?[] { "Boy (cm)", k.BoyCm },
                new object?[] { "Dönem başlangıcı", veri.Baslangic },
                new object?[] { "Dönem bitişi", veri.Bitis },
                new object?[] { "Kilo değişimi (kg)", veri.KiloDegisimi },
                new object?[] { "Öğün girilen gün", veri.Gunler.Count },
                new object?[] { "Günlük ortalama kalori (kcal)", Yuvarla(veri.OrtalamaKalori) },
                new object?[] { "Günlük ortalama protein (g)", Yuvarla(veri.OrtalamaProtein) },
                new object?[] { "Günlük ortalama karbonhidrat (g)", Yuvarla(veri.OrtalamaKarbonhidrat) },
                new object?[] { "Günlük ortalama yağ (g)", Yuvarla(veri.OrtalamaYag) }
            });

            SayfaDoldur(kitap.Worksheets.Add("Ölçümler"),
                new[] { "Tarih", "Kilo (kg)", "BKİ", "Bel (cm)", "Yağ (%)", "Kas (kg)", "Not" },
                veri.Olcumler.Select(o => new object?[] { o.Tarih, o.KiloKg, o.Bki, o.BelCm, o.YagOrani, o.KasKutlesiKg, o.Notlar }));

            SayfaDoldur(kitap.Worksheets.Add("Günlük beslenme"),
                new[] { "Tarih", "Kayıt sayısı", "Kalori (kcal)", "Protein (g)", "Karbonhidrat (g)", "Yağ (g)" },
                veri.Gunler.Select(g => new object?[] { g.Tarih, g.OgunSayisi, g.Kalori, g.Protein, g.Karbonhidrat, g.Yag }));

            SayfaDoldur(kitap.Worksheets.Add("Öğünler"),
                new[] { "Tarih", "Öğün", "Besin", "Miktar (g)", "Kalori (kcal)", "Protein (g)", "Karbonhidrat (g)", "Yağ (g)" },
                veri.Ogunler.Select(o => new object?[] { o.Tarih, EnumMetin.Ad(o.OgunTuru), o.Besin?.Ad, o.MiktarGram, o.Kalori, o.Protein, o.Karbonhidrat, o.Yag }));

            SayfaDoldur(kitap.Worksheets.Add("Hedefler"),
                new[] { "Hedef", "Durum", "Hedef kilo (kg)", "Başlangıç", "Bitiş", "İlerleme (%)" },
                veri.Hedefler.Select(h => new object?[] { EnumMetin.Ad(h.Hedef.HedefTuru), EnumMetin.Ad(h.Hedef.Durum), h.Hedef.HedefKiloKg, h.Hedef.BaslangicTarihi, h.Hedef.BitisTarihi, h.Yuzde }));

            kitap.Worksheets.ActiveWorksheet = ozet;
        }

        private static decimal? Yuvarla(decimal? d) => d is decimal x ? Math.Round(x, 1) : null;

        private static void SayfaDoldur(Worksheet sayfa, string[] basliklar, IEnumerable<object?[]> satirlar)
        {
            for (int s = 0; s < basliklar.Length; s++)
            {
                var hucre = sayfa.Cells[0, s];
                hucre.Value = basliklar[s];
                hucre.Font.Bold = true;
                hucre.FillColor = Color.FromArgb(221, 232, 243);
            }

            int satirNo = 1;
            foreach (var satir in satirlar)
            {
                for (int s = 0; s < satir.Length; s++)
                    HucreYaz(sayfa.Cells[satirNo, s], satir[s]);
                satirNo++;
            }

            sayfa.Columns.AutoFit(0, basliklar.Length - 1);
            sayfa.FreezeRows(0); // başlık satırı kaydırınca yerinde kalsın
        }

        private static void HucreYaz(Cell hucre, object? deger)
        {
            switch (deger)
            {
                case null: break;
                case DateTime t:
                    hucre.Value = t;
                    hucre.NumberFormat = "dd.mm.yyyy";
                    break;
                case decimal d: hucre.Value = (double)d; break;
                case int i: hucre.Value = i; break;
                default: hucre.Value = deger.ToString(); break; // değer olarak yazılır, formül sayılmaz
            }
        }
    }
}
