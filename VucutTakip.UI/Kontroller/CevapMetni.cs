using VucutTakip.Business.YapayZeka;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>
    /// Asistanın cevabını çizer: giriş büyük, başlıklı kısa listeler yan yana, uzun olanlar alt alta.
    /// Yüksekliğini içeriğe göre kendi ayarlar; kaydırma dıştaki panelindir.
    /// </summary>
    public class CevapMetni : CizimKontrolu
    {
        private const TextFormatFlags Bicim = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

        private List<CevapBolumu> _bolumler = new();
        private string? _bekleme;

        public CevapMetni() => BackColor = Color.White;

        public void Goster(List<CevapBolumu> bolumler)
        {
            _bekleme = null;
            _bolumler = bolumler;
            YuksekligiAyarla();
        }

        /// <summary>Cevap gelene kadar tek satırlık durum yazısı gösterir.</summary>
        public void Beklet(string durum)
        {
            _bekleme = durum;
            YuksekligiAyarla();
        }

        private void YuksekligiAyarla()
        {
            if (Width > 0) Height = Math.Max(1, Ciz(null));
            Invalidate();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (_bolumler != null && Width > 0 && Height != Ciz(null)) YuksekligiAyarla();
        }

        protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); Ciz(e.Graphics); }

        /// <summary>g verilirse çizer, verilmezse yalnızca ölçer; iki durumda da toplam yüksekliği döndürür.</summary>
        private int Ciz(Graphics? g)
        {
            Font giris = AsistanYazisi.Al(15f), govde = AsistanYazisi.Al(12f);
            int okumaEni = Math.Min(Width, Olcek.Px(820)); // çok uzun satır okumayı zorlaştırır
            if (_bekleme != null) return Yaz(g, _bekleme, giris, Tema.SolukMetin, 0, 0, okumaEni) + Olcek.Px(8);

            int y = 0, ara = Olcek.Px(28);
            var basliklilar = _bolumler.Where(b => b.Baslik != null).ToList();
            bool yanYana = basliklilar.Count > 1 && Width >= Olcek.Px(560) && basliklilar.All(KisaMi);

            for (int i = 0; i < _bolumler.Count; i++)
            {
                var bolum = _bolumler[i];
                if (i > 0) y += ara;

                if (bolum.Baslik != null && yanYana && i + 1 < _bolumler.Count && _bolumler[i + 1].Baslik != null)
                {
                    int sutunAra = Olcek.Px(44), en = (Width - sutunAra) / 2;
                    int sol = BolumCiz(g, bolum, 0, y, en, govde), sag = BolumCiz(g, _bolumler[++i], en + sutunAra, y, en, govde);
                    y = Math.Max(sol, sag);
                }
                else if (bolum.Baslik == null && i == 0)
                {
                    foreach (string p in bolum.Paragraflar) y += Yaz(g, p, giris, Tema.Metin, 0, y, okumaEni) + Olcek.Px(8);
                    y = MaddeleriCiz(g, bolum, 0, y, Width, govde);
                }
                else y = BolumCiz(g, bolum, 0, y, Width, govde);
            }
            return y + Olcek.Px(12);
        }

        /// <summary>Yan yana dar sütunda da rahat okunacak kadar kısa mı?</summary>
        private static bool KisaMi(CevapBolumu b) =>
            b.Paragraflar.Sum(p => p.Length) <= 90 && b.Maddeler.All(m => m.Metin.Length + (m.Miktar?.Length ?? 0) <= 60);

        private static int BolumCiz(Graphics? g, CevapBolumu bolum, int x, int y, int en, Font govde)
        {
            if (bolum.Baslik != null) y += Yaz(g, bolum.Baslik, AsistanYazisi.Al(19f, FontStyle.Bold), Tema.Mavi, x, y, en) + Olcek.Px(8);
            foreach (string p in bolum.Paragraflar) y += Yaz(g, p, govde, Tema.SolukMetin, x, y, Math.Min(en, Olcek.Px(820))) + Olcek.Px(8);
            return MaddeleriCiz(g, bolum, x, y, en, govde);
        }

        private static int MaddeleriCiz(Graphics? g, CevapBolumu bolum, int x, int y, int en, Font yazi)
        {
            int bosluk = Olcek.Px(9);
            foreach (var madde in bolum.Maddeler)
            {
                if (g != null)
                {
                    using var kalem = new Pen(Tema.Cizgi);
                    g.DrawLine(kalem, x, y, x + en, y);
                }
                y += bosluk;
                int miktarEni = madde.Miktar == null ? 0 : TextRenderer.MeasureText(madde.Miktar, yazi, Size.Empty, TextFormatFlags.NoPadding).Width;
                if (madde.Miktar != null) Yaz(g, madde.Miktar, yazi, Tema.SolukMetin, x + en - miktarEni, y, miktarEni + 2);
                y += Yaz(g, madde.Metin, yazi, Tema.Metin, x, y, en - (miktarEni > 0 ? miktarEni + Olcek.Px(14) : 0)) + bosluk;
            }
            return y;
        }

        private static int Yaz(Graphics? g, string metin, Font yazi, Color renk, int x, int y, int en)
        {
            int boy = TextRenderer.MeasureText(metin, yazi, new Size(en, int.MaxValue), Bicim).Height;
            if (g != null) TextRenderer.DrawText(g, metin, yazi, new Rectangle(x, y, en, boy), renk, Bicim);
            return boy;
        }
    }
}
