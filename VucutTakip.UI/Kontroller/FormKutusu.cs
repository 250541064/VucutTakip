using DevExpress.XtraEditors;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Kayıt formu: başlık, alt alta "etiket + alan" satırları ve en altta düğmeler.</summary>
    public class FormKutusu : Kutu
    {
        private const int AlanYuksekligi = 32, SatirAraligi = 10, BaslikYuksekligi = 40, DugmeYuksekligi = 40;

        private readonly List<(string Etiket, Control Alan)> _satirlar = new();
        private readonly string _baslik;
        private readonly int _etiketGenisligi;
        private DugmeCubugu? _dugmeler;

        public FormKutusu(string baslik, int etiketGenisligi = 118)
        {
            _baslik = baslik;
            _etiketGenisligi = Olcek.Px(etiketGenisligi);
            Dock = DockStyle.Top;
        }

        /// <summary>Yeni satır ekler. Etiket boşsa alan bütün genişliği kaplar.</summary>
        public void Alan(string etiket, Control alan, int yukseklik = AlanYuksekligi)
        {
            if (alan is TextEdit kutu && alan is not MemoEdit) kutu.Properties.AutoHeight = false;
            if (etiket.Length > 0) alan.AccessibleName = etiket;
            alan.Height = Olcek.Px(yukseklik);
            _satirlar.Add((etiket, alan));
            Controls.Add(alan);
            YuksekligiAyarla();
        }

        public void Dugmeler(SimpleButton yeni, SimpleButton kaydet, SimpleButton sil)
        {
            Tema.Ikincil(yeni);
            Tema.Birincil(kaydet);
            Tema.Ikincil(sil);
            _dugmeler = new DugmeCubugu(yeni, kaydet, sil);
            Controls.Add(_dugmeler);
            YuksekligiAyarla();
        }

        private void YuksekligiAyarla()
        {
            int y = Padding.Vertical + Olcek.Px(BaslikYuksekligi);
            foreach (var (_, alan) in _satirlar) y += alan.Height + Olcek.Px(SatirAraligi);
            if (_dugmeler != null) y += Olcek.Px(DugmeYuksekligi + 6);
            Height = y;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int en = Width - Padding.Horizontal, y = Padding.Top + Olcek.Px(BaslikYuksekligi);
            foreach (var (etiket, alan) in _satirlar)
            {
                int girinti = etiket.Length > 0 ? _etiketGenisligi : 0;
                alan.SetBounds(Padding.Left + girinti, y, en - girinti, alan.Height);
                y += alan.Height + Olcek.Px(SatirAraligi);
            }
            _dugmeler?.SetBounds(Padding.Left, Height - Padding.Bottom - Olcek.Px(DugmeYuksekligi), en, Olcek.Px(DugmeYuksekligi));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            const TextFormatFlags tekSatir = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            MetinYaz(e.Graphics, _baslik, Tema.Yazi(13f, FontStyle.Bold), Tema.Metin, Padding.Left, Padding.Top, Width - Padding.Horizontal, tekSatir);

            var yazi = Tema.Yazi(10f);
            foreach (var (etiket, alan) in _satirlar)
                if (etiket.Length > 0)
                    MetinYaz(e.Graphics, etiket, yazi, Tema.SolukMetin, Padding.Left,
                        alan.Top + (Olcek.Px(AlanYuksekligi) - yazi.Height) / 2, _etiketGenisligi - Olcek.Px(6), tekSatir);
        }
    }
}
