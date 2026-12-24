using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>İçine kontrol konabilen, yuvarlak köşeli açık mavi kutu.</summary>
    public class Kutu : CizimKontrolu
    {
        public Kutu()
        {
            BackColor = Tema.AcikMavi;
            Padding = new Padding(Olcek.Px(18), Olcek.Px(16), Olcek.Px(18), Olcek.Px(16));
        }

        // Control sınıfı yerleşimde Padding'i hesaba katmaz; içerik alanını burada daraltıyoruz
        public override Rectangle DisplayRectangle =>
            new(Padding.Left, Padding.Top, Math.Max(0, Width - Padding.Horizontal), Math.Max(0, Height - Padding.Vertical));

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var firca = new SolidBrush(Tema.Zemin); // köşelerin dışında sayfanın zemini görünür
            e.Graphics.FillRectangle(firca, ClientRectangle);
            Tema.YuvarlakDoldur(e.Graphics, new Rectangle(0, 0, Width - 1, Height - 1), Olcek.Px(16), BackColor);
        }
    }
}
