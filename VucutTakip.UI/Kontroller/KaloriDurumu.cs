using VucutTakip.Business.Modeller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Mavi paneldeki büyük kalori cümlesi, ilerleme çubuğu ve makrolar.</summary>
    public class KaloriDurumu : CizimKontrolu
    {
        private string _cumle = "";
        private string _aciklama = "";
        private GunlukBeslenmeOzeti? _ozet;

        /// <summary>Yalnızca yönlendirme metni gösterir (kullanıcı ya da ölçüm yokken).</summary>
        public void Yonlendir(string cumle, string aciklama)
        {
            (_cumle, _aciklama, _ozet) = (cumle, aciklama, null);
            AccessibleName = cumle;
            Invalidate();
        }

        public void Goster(GunlukBeslenmeOzeti ozet)
        {
            _ozet = ozet;
            bool bugun = ozet.Tarih == DateTime.Today;
            string gun = bugun ? "Bugün" : ozet.Tarih.ToString("d MMMM");
            _cumle = ozet.KalanKalori < 0 ? $"{gun} hedefini {-ozet.KalanKalori:0} kcal aştın"
                : bugun ? $"Bugün {ozet.KalanKalori:0} kcal daha yiyebilirsin"
                : ozet.KayitSayisi == 0 ? $"{gun} için öğün kaydı yok"
                : $"{gun} hedefinin {ozet.KalanKalori:0} kcal altında kaldın";
            _aciklama = $"Günlük hedefin {ozet.HedefKalori:0} kcal, " +
                        (bugun ? $"şu ana kadar {ozet.ToplamKalori:0} kcal aldın." : $"o gün {ozet.ToplamKalori:0} kcal aldın.");
            AccessibleName = _cumle;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            int y = MetinYaz(g, _cumle, CumleYazisi(g), Color.White, 0, 0, Width) + Olcek.Px(12);
            y += MetinYaz(g, _aciklama, Tema.Yazi(11f), Tema.MaviUstuMetin, 0, y, Width) + Olcek.Px(22);
            if (_ozet == null) return;

            // İlerleme çubuğu; hedef aşılınca dolu kalır
            int yukseklik = Olcek.Px(18);
            Tema.YuvarlakDoldur(g, new Rectangle(0, y, Width - 1, yukseklik), yukseklik / 2, Tema.KoyuMavi);
            if (_ozet.HedefKalori > 0 && _ozet.ToplamKalori > 0)
            {
                double oran = Math.Min(1, (double)(_ozet.ToplamKalori / _ozet.HedefKalori));
                Tema.YuvarlakDoldur(g, new Rectangle(0, y, Math.Max(yukseklik, (int)((Width - 1) * oran)), yukseklik), yukseklik / 2, Tema.Sari);
            }
            y += yukseklik + Olcek.Px(22);

            var makrolar = new[] { (_ozet.Protein, "Protein"), (_ozet.Karbonhidrat, "Karbonhidrat"), (_ozet.Yag, "Yağ") };
            for (int i = 0; i < makrolar.Length; i++)
            {
                int x = i * Width / 3, en = Width / 3;
                int h = MetinYaz(g, $"{makrolar[i].Item1:0} g", Tema.Yazi(17f, FontStyle.Bold), Color.White, x, y, en, TextFormatFlags.SingleLine);
                MetinYaz(g, makrolar[i].Item2, Tema.Yazi(10f), Tema.MaviUstuMetin, x, y + h, en, TextFormatFlags.SingleLine);
            }
        }

        /// <summary>En uzun kelime sığacak ve cümle dört satırı geçmeyecek en büyük yazı.</summary>
        private Font CumleYazisi(Graphics g)
        {
            const TextFormatFlags bicim = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            for (float punto = 34f; punto > 16f; punto -= 2f)
            {
                var yazi = Tema.Yazi(punto, FontStyle.Bold);
                bool kelimelerSigar = _cumle.Split(' ').All(k => TextRenderer.MeasureText(g, k, yazi, Size.Empty, bicim).Width <= Width);
                int yukseklik = TextRenderer.MeasureText(g, _cumle, yazi, new Size(Width, int.MaxValue), bicim | TextFormatFlags.WordBreak).Height;
                if (kelimelerSigar && yukseklik <= yazi.Height * 4 && yukseklik <= Math.Max(Height * 0.55, yazi.Height)) return yazi;
            }
            return Tema.Yazi(16f, FontStyle.Bold);
        }
    }
}
