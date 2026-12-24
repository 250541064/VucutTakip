using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Sıkı satır aralıklı büyük başlık. Metin uzunsa iki satıra sığan daha küçük bir punto seçer.</summary>
    public class BuyukYazi : CizimKontrolu
    {
        private const int EnCokSatir = 2;
        private const TextFormatFlags Bicim = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

        private const float UstBosluk = 0.40f; // yazı tipinin büyük harf üstündeki payından biraz az

        private readonly Color _renk;
        private readonly float[] _puntolar; // büyükten küçüğe

        public BuyukYazi(Color renk, Color zemin, params float[] puntolar)
        {
            _renk = renk;
            _puntolar = puntolar;
            BackColor = zemin;
        }

        public void Goster(string metin) { Text = metin; Invalidate(); }

        public int GerekenYukseklik(int genislik)
        {
            var (yazi, satirlar) = Yerlestir(genislik);
            return Tasma(yazi) + satirlar.Count * SatirBoyu(yazi);
        }

        private static int PuntoPiksel(Font yazi) => Olcek.Px((int)Math.Round(yazi.SizeInPoints * 96 / 72));

        /// <summary>Yazı tipinin kendi aralığı büyük puntoda çok açık durduğu için satırlar yaklaştırılır.</summary>
        private static int SatirBoyu(Font yazi) => (int)(PuntoPiksel(yazi) * 0.98f);

        /// <summary>Son satırda ş, y gibi harflerin kuyruğu kesilmesin diye bırakılan yer.</summary>
        private static int Tasma(Font yazi) => (int)(PuntoPiksel(yazi) * 0.1f);

        private (Font Yazi, List<string> Satirlar) Yerlestir(int genislik)
        {
            Font yazi = AsistanYazisi.Al(_puntolar[^1], FontStyle.Bold);
            List<string> satirlar = new();
            foreach (float punto in _puntolar)
            {
                yazi = AsistanYazisi.Al(punto, FontStyle.Bold);
                satirlar = Bol(Text, yazi, genislik);
                if (satirlar.Count <= EnCokSatir) return (yazi, satirlar);
            }

            // En küçük puntoda da sığmadı: son satıra kalanını koy, çizerken üç noktayla kesilir
            string kalan = string.Join(" ", satirlar.Skip(EnCokSatir - 1));
            return (yazi, satirlar.Take(EnCokSatir - 1).Append(kalan).ToList());
        }

        private static List<string> Bol(string metin, Font yazi, int genislik)
        {
            var satirlar = new List<string>();
            foreach (string parca in metin.Split('\n'))
            {
                string satir = "";
                foreach (string kelime in parca.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    string aday = satir.Length == 0 ? kelime : $"{satir} {kelime}";
                    if (satir.Length > 0 && TextRenderer.MeasureText(aday, yazi, Size.Empty, Bicim).Width > genislik)
                    {
                        satirlar.Add(satir);
                        satir = kelime;
                    }
                    else satir = aday;
                }
                satirlar.Add(satir);
            }
            return satirlar;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var (yazi, satirlar) = Yerlestir(Width);
            int boy = SatirBoyu(yazi);
            // Harfin üstündeki boşluğu at: büyük harfler kutunun üst kenarına yakın başlasın
            int y = -(int)(PuntoPiksel(yazi) * UstBosluk);
            foreach (string satir in satirlar)
            {
                TextRenderer.DrawText(e.Graphics, satir, yazi, new Rectangle(0, y, Width, 2 * boy), _renk, Bicim | TextFormatFlags.EndEllipsis);
                y += boy;
            }
        }
    }
}
