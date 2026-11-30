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

            try
            {
                UygulamaBaslatici.Baslat();
            }
            catch (IslemException ex)
            {
                MessageBox.Show(ex.Message, "Başlatma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new AnaForm());
        }
    }
}
