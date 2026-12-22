using DevExpress.XtraEditors;
using VucutTakip.Entities.Entities;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>
    /// Ana formda açılan tüm ekranların (modüllerin) soyut atası.
    /// Ana form modülleri bu tip üzerinden yönetir; her modül kendi verisini VeriYukle'de yükler (çok biçimlilik).
    /// </summary>
    public abstract class ModulBase : XtraUserControl
    {
        private readonly LabelControl _kullaniciYokEtiketi;

        protected ModulBase()
        {
            Dock = DockStyle.Fill;
            Padding = new Padding(12);

            _kullaniciYokEtiketi = new LabelControl
            {
                Text = "Bu ekranı kullanmak için üst menüden bir kullanıcı seçin.\nHenüz kullanıcı yoksa \"Kullanıcılar\" ekranından ekleyebilirsiniz.",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None,
                Visible = false
            };
            _kullaniciYokEtiketi.Appearance.Font = new Font("Segoe UI", 12f);
            _kullaniciYokEtiketi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            _kullaniciYokEtiketi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            Controls.Add(_kullaniciYokEtiketi);
        }

        /// <summary>Şeritte ve durum çubuğunda görünen ekran adı.</summary>
        public abstract string Baslik { get; }

        /// <summary>Ekran seçili bir kullanıcı olmadan çalışabiliyor mu?</summary>
        protected virtual bool KullaniciGerekli => true;

        protected Kullanici? Kullanici { get; private set; }

        /// <summary>Kullanıcı listesini etkileyen bir değişiklik olduğunda ana forma haber verir.</summary>
        public event EventHandler? KullanicilarDegisti;

        public void Yukle(Kullanici? kullanici)
        {
            Kullanici = kullanici;
            bool goster = !KullaniciGerekli || kullanici != null;

            _kullaniciYokEtiketi.Visible = !goster;
            _kullaniciYokEtiketi.BringToFront();
            foreach (Control c in Controls)
                if (c != _kullaniciYokEtiketi) c.Visible = goster;

            if (!goster) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                VeriYukle();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        protected abstract void VeriYukle();

        protected void KullanicilarDegistiBildir() => KullanicilarDegisti?.Invoke(this, EventArgs.Empty);
    }
}
