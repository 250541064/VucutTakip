using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using VucutTakip.Business;
using VucutTakip.Business.Exceptions;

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
