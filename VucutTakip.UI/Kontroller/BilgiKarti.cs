using DevExpress.XtraEditors;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Özet panelinde bir değeri (ör. "Son kilo: 72,5 kg") büyük puntoyla gösteren kart.</summary>
    public class BilgiKarti : PanelControl
    {
        private readonly LabelControl _baslik;
        private readonly LabelControl _deger;
        private readonly LabelControl _aciklama;

        public BilgiKarti(string baslik)
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0, 0, Olcek.Px(10), Olcek.Px(10));
            Padding = new Padding(Olcek.Px(14), Olcek.Px(8), Olcek.Px(14), Olcek.Px(8));

            _aciklama = Etiket(9f, FontStyle.Regular, DockStyle.Top, 20);
            _deger = Etiket(18f, FontStyle.Bold, DockStyle.Top, 34);
            _baslik = Etiket(9.5f, FontStyle.Regular, DockStyle.Top, 20);
            _baslik.Text = baslik;

            // Dock=Top sırası: en son eklenen en üstte
            Controls.Add(_aciklama);
            Controls.Add(_deger);
            Controls.Add(_baslik);
            Ayarla("-", "");
        }

        public const int Yukseklik = 100; // ölçeklenmemiş piksel; kartın satır yüksekliği

        public void Ayarla(string deger, string aciklama, Color? renk = null)
        {
            _deger.Text = deger;
            _aciklama.Text = aciklama;
            _deger.Appearance.ForeColor = renk ?? Color.Empty;
        }

        private static LabelControl Etiket(float punto, FontStyle stil, DockStyle dock, int yukseklik)
        {
            var e = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Dock = dock,
                Height = Olcek.Px(yukseklik)
            };
            e.Appearance.Font = new Font("Segoe UI", punto, stil);
            e.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            e.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            return e;
        }
    }
}
