using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Soru yazma alanı ve "Sor" düğmesi. Cevap beklenirken düğme "Durdur" olur.</summary>
    public class SoruKutusu : CizimKontrolu
    {
        private readonly TextEdit _metin = new();
        private readonly YuvarlakDugme _dugme;
        private readonly Color _disZemin;
        private readonly Color? _cerceve;
        private bool _mesgul;

        /// <summary>Enter'a ya da "Sor" düğmesine basıldığında yazılan metinle oluşur.</summary>
        public event Action<string>? Soruldu;
        public event EventHandler? Durduruldu;

        public SoruKutusu(int yukseklik, float punto, Color disZemin, Color? cerceve = null)
        {
            _disZemin = disZemin;
            _cerceve = cerceve;
            BackColor = Color.White;
            Height = Olcek.Px(yukseklik);

            var p = _metin.Properties;
            p.BorderStyle = BorderStyles.NoBorder;
            p.MaxLength = 1000;
            foreach (var gorunum in new[] { p.Appearance, p.AppearanceFocused, p.AppearanceReadOnly })
            {
                gorunum.BackColor = Color.White;
                gorunum.ForeColor = Tema.Metin;
                gorunum.Font = AsistanYazisi.Al(punto);
            }
            _metin.AccessibleName = "Sorun";
            _metin.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                if (!_mesgul) Soruldu?.Invoke(_metin.Text.Trim());
            };

            _dugme = new YuvarlakDugme("Sor", AsistanYazisi.Al(punto, FontStyle.Bold), Tema.Sari, Tema.Metin);
            _dugme.Click += (_, _) =>
            {
                if (_mesgul) Durduruldu?.Invoke(this, EventArgs.Empty);
                else Soruldu?.Invoke(_metin.Text.Trim());
            };
            Controls.Add(_metin);
            Controls.Add(_dugme);
        }

        public void IpucuYaz(string ipucu) => _metin.Properties.NullValuePrompt = ipucu;

        public void MetniYaz(string metin) => _metin.Text = metin;

        public void Mesgul(bool mesgul)
        {
            _mesgul = mesgul;
            _metin.Properties.ReadOnly = mesgul;
            _dugme.Text = mesgul ? "Durdur" : "Sor";
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (_dugme == null) return; // ata sınıfın kurucusu sırasında çağrılabilir
            int bosluk = Olcek.Px(10), dugmeEni = Olcek.Px(112), sol = Olcek.Px(22);
            _dugme.SetBounds(Width - bosluk - dugmeEni, bosluk, dugmeEni, Height - 2 * bosluk);
            _metin.SetBounds(sol, (Height - _metin.Height) / 2, _dugme.Left - sol - bosluk, _metin.Height);
        }

        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _metin.Focus(); }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(_disZemin);
            var alan = new Rectangle(1, 1, Width - 3, Height - 3);
            Tema.YuvarlakDoldur(e.Graphics, alan, Olcek.Px(18), BackColor);
            if (_cerceve is Color cerceve) Tema.YuvarlakCiz(e.Graphics, alan, Olcek.Px(18), cerceve, 2);
        }
    }
}
