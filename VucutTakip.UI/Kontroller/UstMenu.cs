using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Ekranlar arasında geçiş menüsü; açık ekranın altı mavi çizgiyle gösterilir.</summary>
    public class UstMenu : CizimKontrolu
    {
        private readonly List<(string Ad, string Metin)> _ogeler = new();
        private string? _secili;
        private int _uzerinde = -1;
        private bool _mavi;

        /// <summary>Seçilen ekranın adını bildirir.</summary>
        public event Action<string>? EkranSecildi;

        public UstMenu()
        {
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            Dock = DockStyle.Top;
            Height = Olcek.Px(58);
            BackColor = Tema.Zemin;
            Padding = new Padding(Olcek.Px(36), 0, Olcek.Px(36), 0);
            AccessibleName = "Ekran menüsü";
        }

        public void Ekle(string ad, string metin) => _ogeler.Add((ad, metin));

        public void Isaretle(string ad) { _secili = ad; Invalidate(); }

        /// <summary>Mavi zeminli ekranda menü de maviye döner.</summary>
        public void MaviZeminKullan(bool mavi)
        {
            _mavi = mavi;
            BackColor = mavi ? Tema.Mavi : Tema.Zemin;
            Invalidate();
        }

        private Rectangle OgeAlani(int sira)
        {
            int x = Padding.Left;
            for (int i = 0; ; i++)
            {
                int en = TextRenderer.MeasureText(_ogeler[i].Metin, Tema.Yazi(11f, FontStyle.Bold), Size.Empty, TextFormatFlags.NoPadding).Width;
                if (i == sira) return new Rectangle(x, 0, en, Height - 1);
                x += en + Olcek.Px(24);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var kalem = new Pen(_mavi ? Tema.MaviCizgi : Tema.Cizgi);
            e.Graphics.DrawLine(kalem, Padding.Left, Height - 1, Width - Padding.Right, Height - 1);

            Color belirgin = _mavi ? Color.White : Tema.Metin, soluk = _mavi ? Tema.MaviUstuMetin : Tema.SolukMetin;
            for (int i = 0; i < _ogeler.Count; i++)
            {
                bool secili = _ogeler[i].Ad == _secili;
                var alan = OgeAlani(i);
                TextRenderer.DrawText(e.Graphics, _ogeler[i].Metin, Tema.Yazi(11f, secili ? FontStyle.Bold : FontStyle.Regular), alan,
                    secili || i == _uzerinde ? belirgin : soluk,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                if (!secili) continue;
                using var firca = new SolidBrush(_mavi ? Tema.Sari : Tema.Mavi);
                e.Graphics.FillRectangle(firca, alan.X, Height - Olcek.Px(3), alan.Width, Olcek.Px(3));
                if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics, new Rectangle(alan.X - 4, Olcek.Px(12), alan.Width + 8, Height - Olcek.Px(24)));
            }
        }

        private int OgeBul(Point nokta)
        {
            for (int i = 0; i < _ogeler.Count; i++)
                if (Rectangle.Inflate(OgeAlani(i), Olcek.Px(12), 0).Contains(nokta)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int yeni = OgeBul(e.Location);
            if (yeni == _uzerinde) return;
            _uzerinde = yeni;
            Cursor = yeni >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _uzerinde = -1; Invalidate(); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int sira = OgeBul(e.Location);
            if (e.Button == MouseButtons.Left && sira >= 0) { Focus(); EkranSecildi?.Invoke(_ogeler[sira].Ad); }
        }

        protected override bool IsInputKey(Keys tus) => tus is Keys.Left or Keys.Right || base.IsInputKey(tus);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int yon = e.KeyCode == Keys.Right ? 1 : e.KeyCode == Keys.Left ? -1 : 0;
            int sira = _ogeler.FindIndex(o => o.Ad == _secili) + yon;
            if (yon != 0 && sira >= 0 && sira < _ogeler.Count) EkranSecildi?.Invoke(_ogeler[sira].Ad);
        }
    }
}
