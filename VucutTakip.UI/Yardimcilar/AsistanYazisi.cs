using System.Drawing.Text;
using System.IO;

namespace VucutTakip.UI.Yardimcilar
{
    /// <summary>
    /// Asistan ekranının yazı tipi (Bricolage Grotesque, SIL Open Font License). Bilgisayara kurulmaz,
    /// uygulama klasöründen yüklenir; dosya bulunamazsa Segoe UI kullanılır.
    /// </summary>
    public static class AsistanYazisi
    {
        private static readonly PrivateFontCollection Koleksiyon = new();
        private static readonly FontFamily Aile = AileYukle();
        private static readonly Dictionary<(float, FontStyle), Font> Yazilar = new();

        public static Font Al(float punto, FontStyle stil = FontStyle.Regular)
        {
            if (!Yazilar.TryGetValue((punto, stil), out var yazi))
                Yazilar[(punto, stil)] = yazi = new Font(Aile, punto, stil);
            return yazi;
        }

        private static FontFamily AileYukle()
        {
            string klasor = Path.Combine(AppContext.BaseDirectory, "Yazilar");
            string[] dosyalar = { "BricolageGrotesque-Regular.ttf", "BricolageGrotesque-Bold.ttf" };
            if (dosyalar.Any(d => !File.Exists(Path.Combine(klasor, d)))) return new FontFamily("Segoe UI");

            foreach (string dosya in dosyalar) Koleksiyon.AddFontFile(Path.Combine(klasor, dosya));
            return Koleksiyon.Families[0];
        }
    }
}
