using DevExpress.Utils;
using DevExpress.XtraCharts;
using VucutTakip.Entities.Entities;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Kilo ölçümlerini çizgi grafikte, aktif hedefi yatay kesikli çizgiyle gösterir.</summary>
    public class KiloGrafigi : ChartControl
    {
        /// <summary>Hedef çizgisinin açık ve koyu temada okunan ortak rengi.</summary>
        public static readonly Color HedefRengi = Color.FromArgb(0, 150, 90);

        private const int EtiketSiniri = 12; // daha çok ölçümde etiketler üst üste biner

        public KiloGrafigi()
        {
            Dock = DockStyle.Fill;
            Legend.Visibility = DefaultBoolean.False;
            Titles.Add(new ChartTitle { Text = "Kilo değişimi", Font = new Font("Segoe UI", 11f, FontStyle.Bold) });
            EmptyChartText.Text = "Henüz ölçüm yok";

            var seri = new Series("Kilo", ViewType.Line)
            {
                ArgumentScaleType = ScaleType.DateTime,
                ArgumentDataMember = nameof(Olcum.Tarih)
            };
            seri.ValueDataMembers.AddRange(nameof(Olcum.KiloKg));
            seri.Label.TextPattern = "{V:0.0}";
            seri.CrosshairLabelPattern = "{A:dd.MM.yyyy}: {V:0.0} kg";
            if (seri.View is LineSeriesView cizgi)
            {
                cizgi.MarkerVisibility = DefaultBoolean.True;
                cizgi.LineMarkerOptions.Size = 8;
            }
            Series.Add(seri);

            if (Diagram is XYDiagram diyagram)
            {
                diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = false;
                diyagram.AxisY.Label.TextPattern = "{V:0} kg";
                diyagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
                diyagram.AxisX.Label.TextPattern = "{A:dd.MM}";
            }
        }

        public void Goster(List<Olcum> olcumler, Hedef? hedef)
        {
            Series[0].DataSource = olcumler;
            Series[0].LabelsVisibility = olcumler.Count <= EtiketSiniri ? DefaultBoolean.True : DefaultBoolean.False;

            if (Diagram is not XYDiagram diyagram) return;
            diyagram.AxisY.ConstantLines.Clear();
            if (olcumler.Count == 0) return;

            var degerler = olcumler.Select(o => o.KiloKg).ToList();
            if (hedef != null)
            {
                var cizgi = new ConstantLine("Hedef", hedef.HedefKiloKg) { ShowInLegend = false, Color = HedefRengi };
                cizgi.Title.Text = $"Hedef: {hedef.HedefKiloKg:0.0} kg";
                cizgi.Title.TextColor = HedefRengi;
                cizgi.LineStyle.DashStyle = DashStyle.Dash;
                diyagram.AxisY.ConstantLines.Add(cizgi);
                degerler.Add(hedef.HedefKiloKg);
            }

            // Eksen hem ölçümleri hem hedef çizgisini kapsasın
            double alt = (double)degerler.Min() - 1, ust = (double)degerler.Max() + 1;
            diyagram.AxisY.WholeRange.SetMinMaxValues(alt, ust);
            diyagram.AxisY.VisualRange.SetMinMaxValues(alt, ust);
        }
    }
}
