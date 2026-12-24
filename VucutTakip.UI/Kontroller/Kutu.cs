using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>İçine kontrol konabilen, yuvarlak köşeli kutu (varsayılan açık mavi).</summary>
    public class Kutu : CizimKontrolu
    {
        private readonly Color _disZemin;
        private readonly bool _altiDuz;

        public Kutu() : this(Tema.AcikMavi, Tema.Zemin) { }

        /// <param name="disZemin">Köşelerin dışında görünen sayfa rengi.</param>
        /// <param name="altiDuz">Kutu pencerenin altına dayanıyorsa alt köşeler yuvarlanmaz.</param>
        public Kutu(Color renk, Color disZemin, bool altiDuz = false)
        {
            _disZemin = disZemin;
            _altiDuz = altiDuz;
            BackColor = renk;
            Padding = new Padding(Olcek.Px(18), Olcek.Px(16), Olcek.Px(18), Olcek.Px(16));
        }

        // Control sınıfı yerleşimde Padding'i hesaba katmaz; içerik alanını burada daraltıyoruz
        public override Rectangle DisplayRectangle =>
            new(Padding.Left, Padding.Top, Math.Max(0, Width - Padding.Horizontal), Math.Max(0, Height - Padding.Vertical));

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var firca = new SolidBrush(_disZemin);
            e.Graphics.FillRectangle(firca, ClientRectangle);
            Tema.YuvarlakDoldur(e.Graphics, new Rectangle(0, 0, Width - 1, Height - 1 + (_altiDuz ? Olcek.Px(40) : 0)), Olcek.Px(_altiDuz ? 24 : 16), BackColor);
        }
    }
}
