using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using VucutTakip.Business;
using VucutTakip.Business.Exceptions;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // DevExpress görünüm ayarları
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5f);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
            WindowsFormsSettings.SetAccentColor(Tema.Mavi); // düğme ve seçimler tasarımın mavisinde
            WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Fluent; // kaydırma çubuğu yalnızca gerektiğinde görünür
            Turkce.Uygula();

            try
            {
                UygulamaBaslatici.Baslat();
            }
            catch (IslemException ex)
            {
                XtraMessageBox.Show(ex.Message, "Başlatma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new AnaForm());
        }
    }
}
