using DevExpress.XtraEditors;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Bir değeri (ör. "Kilo değişimi: -1,1 kg") büyük puntoyla gösteren kart.</summary>
    public class BilgiKarti : Kutu
    {
        private readonly LabelControl _baslik;
        private readonly LabelControl _deger;
        private readonly LabelControl _aciklama;

        public BilgiKarti(string baslik)
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0, 0, Olcek.Px(14), 0);
            Padding = new Padding(Olcek.Px(16), Olcek.Px(12), Olcek.Px(16), Olcek.Px(12));

            _aciklama = Etiket(9f, FontStyle.Regular, 20, Tema.SolukMetin);
            _deger = Etiket(18f, FontStyle.Bold, 36, Tema.Metin);
            _baslik = Etiket(9.5f, FontStyle.Regular, 20, Tema.SolukMetin);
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
            _deger.Appearance.ForeColor = renk ?? Tema.Metin;
        }

        private static LabelControl Etiket(float punto, FontStyle stil, int yukseklik, Color renk)
        {
            var e = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Dock = DockStyle.Top,
                Height = Olcek.Px(yukseklik)
            };
            e.Appearance.Font = Tema.Yazi(punto, stil);
            e.Appearance.ForeColor = renk;
            e.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            e.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            return e;
        }
    }
}
