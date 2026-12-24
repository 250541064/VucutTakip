namespace VucutTakip.UI.Kontroller
{
    /// <summary>Kendi görünümünü çizen kontrollerin ortak atası: titremesiz çizim ve klavyeyle odaklanma.</summary>
    public abstract class CizimKontrolu : Control
    {
        protected CizimKontrolu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false); // yalnızca tıklanan kontroller odak alır; onlar bunu açar
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        /// <summary>Yazıyı çizer ve kapladığı yüksekliği döndürür.</summary>
        protected static int MetinYaz(Graphics g, string metin, Font yazi, Color renk, int x, int y, int genislik,
            TextFormatFlags ek = TextFormatFlags.WordBreak)
        {
            var bicim = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | ek;
            var boyut = TextRenderer.MeasureText(g, metin, yazi, new Size(genislik, int.MaxValue), bicim);
            TextRenderer.DrawText(g, metin, yazi, new Rectangle(x, y, genislik, boyut.Height), renk, bicim);
            return boyut.Height;
        }
    }
}
