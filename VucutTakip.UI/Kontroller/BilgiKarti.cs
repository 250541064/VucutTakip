using DevExpress.XtraEditors;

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
            Size = new Size(250, 120);
            Margin = new Padding(0, 0, 12, 12);
            Padding = new Padding(14, 10, 14, 10);

            _aciklama = Etiket(9f, FontStyle.Regular, DockStyle.Top, 22);
            _deger = Etiket(20f, FontStyle.Bold, DockStyle.Top, 44);
            _baslik = Etiket(10f, FontStyle.Regular, DockStyle.Top, 24);
            _baslik.Text = baslik;
            _baslik.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;

            // Dock=Top sırası: en son eklenen en üstte
            Controls.Add(_aciklama);
            Controls.Add(_deger);
            Controls.Add(_baslik);
            Ayarla("-", "");
        }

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
                Height = yukseklik
            };
            e.Appearance.Font = new Font("Segoe UI", punto, stil);
            e.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            e.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            return e;
        }
    }
}
