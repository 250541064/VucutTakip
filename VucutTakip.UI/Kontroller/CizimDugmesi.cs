using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Görünümünü kendi çizen düğmelerin ortak atası. Button'dan geldiği için klavye ve ekran okuyucu desteği hazırdır.</summary>
    public abstract class CizimDugmesi : Button
    {
        protected bool Uzerinde { get; private set; }

        protected CizimDugmesi(string metin, Font yazi)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Text = metin;
            Font = yazi;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); Uzerinde = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Uzerinde = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Tema.Zemin);
            Ciz(e.Graphics);
        }

        protected abstract void Ciz(Graphics g);

        protected static Color Karistir(Color a, Color b, float oran) => Color.FromArgb(
            (int)(a.R + (b.R - a.R) * oran), (int)(a.G + (b.G - a.G) * oran), (int)(a.B + (b.B - a.B) * oran));
    }

    /// <summary>Yuvarlak köşeli düğme; dolgu, yazı ve isteğe bağlı kenar rengiyle.</summary>
    public class YuvarlakDugme : CizimDugmesi
    {
        private readonly Color _dolgu, _yaziRengi;
        private readonly Color? _kenar;
        private readonly int _yaricap;

        public YuvarlakDugme(string metin, Font yazi, Color dolgu, Color yaziRengi, Color? kenar = null, int yaricap = 12) : base(metin, yazi)
        {
            _dolgu = dolgu;
            _yaziRengi = yaziRengi;
            _kenar = kenar;
            _yaricap = Olcek.Px(yaricap);
        }

        /// <summary>Yazının sığdığı genişlik.</summary>
        public int UygunGenislik => TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width + Olcek.Px(32);

        protected override void Ciz(Graphics g)
        {
            var alan = new Rectangle(0, 0, Width - 1, Height - 1);
            var dolgu = Enabled && Uzerinde ? Karistir(_dolgu, _yaziRengi, 0.12f) : _dolgu;
            Tema.YuvarlakDoldur(g, alan, _yaricap, dolgu);
            if (_kenar is Color kenar) Tema.YuvarlakCiz(g, alan, _yaricap, kenar, 1);
            if (Focused && ShowFocusCues) Tema.YuvarlakCiz(g, Rectangle.Inflate(alan, -3, -3), _yaricap, _yaziRengi, 2);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? _yaziRengi : Karistir(_yaziRengi, _dolgu, 0.5f),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Mavi zemin üstünde, üstü ince çizgili hazır soru satırı.</summary>
    public class SoruSatiri : CizimDugmesi
    {
        public SoruSatiri(string metin) : base(metin, AsistanYazisi.Al(14f)) { }

        protected override void Ciz(Graphics g)
        {
            using var kalem = new Pen(Tema.MaviCizgi);
            g.DrawLine(kalem, 0, 0, Width, 0);
            bool vurgulu = Uzerinde || (Focused && ShowFocusCues);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, vurgulu ? Tema.Sari : Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }
}
