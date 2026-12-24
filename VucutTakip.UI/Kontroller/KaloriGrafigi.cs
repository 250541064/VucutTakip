using DevExpress.Utils;
using DevExpress.XtraCharts;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Son günlerde alınan kaloriyi sütunlarla, günlük hedefi yatay çizgiyle gösterir.</summary>
    public class KaloriGrafigi : ChartControl
    {
        private static readonly Color HedefIcinde = Color.FromArgb(0, 103, 192);
        private static readonly Color HedefUstunde = Color.FromArgb(202, 80, 16);

        public KaloriGrafigi()
        {
            Dock = DockStyle.Fill;
            Legend.Visibility = DefaultBoolean.False;
            Titles.Add(new ChartTitle { Text = "Son 7 günün kalorisi", Font = new Font("Segoe UI", 11f, FontStyle.Bold) });

            var seri = new Series("Kalori", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
            seri.LabelsVisibility = DefaultBoolean.True;
            seri.Label.TextPattern = "{V:0}";
            seri.CrosshairLabelPattern = "{A}: {V:0} kcal";
            if (seri.View is BarSeriesView sutun) sutun.BarWidth = 0.55;
            Series.Add(seri);
        }

        /// <summary>Kayıt girilmeyen günler 0 gibi görünmesin diye boş bırakılır.</summary>
        public void Goster(DateTime baslangic, DateTime bitis, IReadOnlyDictionary<DateTime, decimal> kaloriler, decimal hedefKalori)
        {
            var seri = Series[0];
            seri.Points.Clear();
            for (var gun = baslangic.Date; gun <= bitis.Date; gun = gun.AddDays(1))
            {
                string etiket = gun.ToString("ddd dd.MM");
                if (kaloriler.TryGetValue(gun, out decimal kalori))
                    seri.Points.Add(new SeriesPoint(etiket, (double)kalori)
                    {
                        Color = hedefKalori > 0 && kalori > hedefKalori ? HedefUstunde : HedefIcinde
                    });
                else
                    seri.Points.Add(new SeriesPoint(etiket));
            }

            if (Diagram is not XYDiagram diyagram) return;
            diyagram.AxisY.ConstantLines.Clear();
            if (hedefKalori > 0)
            {
                var cizgi = new ConstantLine("Hedef", (double)hedefKalori) { ShowInLegend = false, Color = Tema.HedefRengi };
                cizgi.Title.Text = $"Bugünkü hedef: {hedefKalori:0} kcal";
                cizgi.Title.TextColor = Tema.HedefRengi;
                cizgi.LineStyle.DashStyle = DashStyle.Dash;
                diyagram.AxisY.ConstantLines.Add(cizgi);
            }

            double ust = (double)Math.Max(hedefKalori, kaloriler.Count > 0 ? kaloriler.Values.Max() : 0) * 1.15;
            if (ust <= 0) ust = 1000;
            diyagram.AxisY.WholeRange.SetMinMaxValues(0, ust);
            diyagram.AxisY.VisualRange.SetMinMaxValues(0, ust);
        }
    }
}
