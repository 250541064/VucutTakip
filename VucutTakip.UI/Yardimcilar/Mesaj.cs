using DevExpress.XtraEditors;
using VucutTakip.Business.Exceptions;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.UI.Yardimcilar
{
    /// <summary>Kullanıcıya gösterilen tüm mesajlar tek yerden, DevExpress mesaj kutusuyla verilir.</summary>
    public static class Mesaj
    {
        public static void Bilgi(string metin) =>
            XtraMessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static bool Onay(string metin) =>
            XtraMessageBox.Show(metin, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>İstisnanın türüne göre (çok biçimli) uygun başlık ve simgeyle mesaj gösterir.</summary>
        public static void Hata(Exception ex)
        {
            switch (ex)
            {
                case DogrulamaException d:
                    XtraMessageBox.Show(d.Message, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case IslemException i:
                    XtraMessageBox.Show(i.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                default:
                    XtraMessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
    }
}
