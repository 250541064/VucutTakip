using System.IO;
using DevExpress.LookAndFeel;

namespace VucutTakip.UI.Yardimcilar
{
    /// <summary>Seçilen temayı kullanıcının bilgisayarında saklar ve sonraki açılışta geri yükler.</summary>
    public static class GorunumAyari
    {
        private static readonly string Dosya = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VucutTakip", "gorunum.txt");

        public static void Uygula()
        {
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
            try
            {
                // 1. satır tema adı, 2. satır renk paleti (olmayabilir)
                string[] satirlar = File.Exists(Dosya) ? File.ReadAllLines(Dosya) : Array.Empty<string>();
                if (satirlar.Length > 0 && satirlar[0].Length > 0)
                    UserLookAndFeel.Default.SetSkinStyle(satirlar[0], satirlar.Length > 1 ? satirlar[1] : string.Empty);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Tema okunamazsa varsayılan görünümle devam edilir
            }
            UserLookAndFeel.Default.StyleChanged += (_, _) => Kaydet();
        }

        private static void Kaydet()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
                File.WriteAllLines(Dosya, new[] { UserLookAndFeel.Default.SkinName, UserLookAndFeel.Default.ActiveSvgPaletteName });
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Tema kaydedilemezse uygulamanın çalışması etkilenmez
            }
        }
    }
}
