using DevExpress.XtraEditors;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Verilen düğmeleri yan yana, eşit genişlikte dizen basit panel.</summary>
    public class DugmeCubugu : TableLayoutPanel
    {
        public DugmeCubugu(params SimpleButton[] dugmeler)
        {
            ColumnCount = dugmeler.Length;
            RowCount = 1;
            RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            for (int i = 0; i < dugmeler.Length; i++)
            {
                ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / dugmeler.Length));
                dugmeler[i].Dock = DockStyle.Fill;
                dugmeler[i].Margin = new Padding(i == 0 ? 0 : Olcek.Px(4), 0, i == dugmeler.Length - 1 ? 0 : Olcek.Px(4), 0);
                Controls.Add(dugmeler[i], i, 0);
            }
        }
    }
}
