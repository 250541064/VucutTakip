using DevExpress.XtraEditors;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Verilen düğmeleri yan yana, eşit genişlikte dizen basit panel.</summary>
    public class DugmeCubugu : PanelControl
    {
        public DugmeCubugu(params SimpleButton[] dugmeler)
        {
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            Padding = new Padding(8, 6, 8, 6);

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = dugmeler.Length,
                RowCount = 1
            };
            for (int i = 0; i < dugmeler.Length; i++)
            {
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / dugmeler.Length));
                dugmeler[i].Dock = DockStyle.Fill;
                dugmeler[i].Margin = new Padding(3, 0, 3, 0);
                tablo.Controls.Add(dugmeler[i], i, 0);
            }
            Controls.Add(tablo);
        }
    }
}
