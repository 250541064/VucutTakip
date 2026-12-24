using DevExpress.XtraEditors;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Bir öğünün toplam kalorisini ve yenen besinleri gösteren kutu; "Ekle" ile o öğüne kayıt başlatır.</summary>
    public class OgunKutusu : CizimKontrolu
    {
        private readonly OgunTuru _tur;
        private readonly SimpleButton _ekle = Tema.Dugme("Ekle", Color.White, Tema.Mavi);
        private List<OgunKaydi> _kayitlar = new();

        public event Action<OgunTuru>? EkleIstendi;

        public OgunKutusu(OgunTuru tur)
        {
            _tur = tur;
            Dock = DockStyle.Fill;
            BackColor = Tema.Zemin;
            Padding = new Padding(Olcek.Px(18), Olcek.Px(16), Olcek.Px(18), Olcek.Px(16));

            _ekle.AccessibleName = $"{EnumMetin.Ad(tur)} için besin ekle";
            _ekle.Click += (_, _) => EkleIstendi?.Invoke(_tur);
            Controls.Add(_ekle);
        }

        // Control sınıfı Dock ile Padding'i birlikte uygulamadığı için düğme elle yerleştirilir
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int yukseklik = Olcek.Px(40);
            _ekle.SetBounds(Padding.Left, Height - Padding.Bottom - yukseklik, Width - Padding.Horizontal, yukseklik);
        }

        public void Goster(IEnumerable<OgunKaydi> gununKayitlari)
        {
            _kayitlar = gununKayitlari.Where(k => k.OgunTuru == _tur).ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            Tema.YuvarlakDoldur(g, new Rectangle(0, 0, Width - 1, Height - 1), Olcek.Px(16), Tema.AcikMavi);

            int x = Padding.Left, en = Width - Padding.Horizontal, y = Padding.Top;
            const TextFormatFlags tekSatir = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            y += MetinYaz(g, EnumMetin.Ad(_tur), Tema.Yazi(11.5f, FontStyle.Bold), Tema.Metin, x, y, en, tekSatir);
            y += MetinYaz(g, $"{_kayitlar.Sum(k => k.Kalori):0}", Tema.Yazi(22f, FontStyle.Bold), Tema.Metin, x, y, en, tekSatir) + Olcek.Px(4);

            if (_kayitlar.Count == 0)
            {
                MetinYaz(g, "Henüz kayıt yok", Tema.Yazi(10.5f), Tema.SolukMetin, x, y, en);
                return;
            }

            // Düğmenin üstünde kalan yere sığan kadar besin; fazlası sayı olarak
            Font ad = Tema.Yazi(10.5f), ayrinti = Tema.Yazi(9.5f);
            int satir = ad.Height + ayrinti.Height + Olcek.Px(7);
            int sigan = Math.Max(1, (Height - Padding.Bottom - Olcek.Px(46) - y) / satir);
            int gosterilen = _kayitlar.Count <= sigan ? _kayitlar.Count : Math.Max(1, sigan - 1);
            foreach (var k in _kayitlar.Take(gosterilen))
            {
                MetinYaz(g, k.Besin?.Ad ?? "Besin", ad, Tema.Metin, x, y, en, tekSatir);
                MetinYaz(g, $"{k.MiktarGram:0} g, {k.Kalori:0} kcal", ayrinti, Tema.SolukMetin, x, y + ad.Height, en, tekSatir);
                y += satir;
            }
            if (gosterilen < _kayitlar.Count)
                MetinYaz(g, $"ve {_kayitlar.Count - gosterilen} besin daha", ad, Tema.SolukMetin, x, y, en, tekSatir);
        }
    }
}
