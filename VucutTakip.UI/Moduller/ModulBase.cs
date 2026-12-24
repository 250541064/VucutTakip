using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using VucutTakip.Entities.Entities;
using VucutTakip.UI.Kontroller;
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
            Padding = new Padding(Olcek.Px(20));
            Appearance.BackColor = Tema.Zemin;

            _kullaniciYokEtiketi = new LabelControl
            {
                Text = "Bu ekranı kullanmak için sol üstten bir kullanıcı seçin.\nHenüz kullanıcı yoksa \"Kullanıcılar\" ekranından ekleyebilirsiniz.",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None,
                Visible = false
            };
            _kullaniciYokEtiketi.Appearance.Font = new Font("Segoe UI", 12f);
            _kullaniciYokEtiketi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            _kullaniciYokEtiketi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            Controls.Add(_kullaniciYokEtiketi);
        }

        /// <summary>Ekranın adı.</summary>
        public abstract string Baslik { get; }

        /// <summary>Ekran seçili bir kullanıcı olmadan çalışabiliyor mu?</summary>
        protected virtual bool KullaniciGerekli => true;

        protected Kullanici? Kullanici { get; private set; }

        /// <summary>Kullanıcı listesini etkileyen bir değişiklik olduğunda ana forma haber verir.</summary>
        public event EventHandler? KullanicilarDegisti;

        /// <summary>Sol paneldeki özeti etkileyen bir kayıt değiştiğinde ana forma haber verir.</summary>
        public event EventHandler? VeriDegisti;

        /// <summary>Ekranın kendi tarih kutusundan başka bir gün seçildiğinde sol panel de o güne geçer.</summary>
        public event Action<DateTime>? TarihSecildi;

        /// <summary>Sol panelde gün seçildiğinde çağrılır; güne bağlı ekranlar geçersiz kılar.</summary>
        public virtual void TarihSec(DateTime tarih) { }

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

        /// <summary>Paneller arasında kenarlıksız boşluk oluşturur.</summary>
        protected static PanelControl Bosluk(DockStyle yon) => new()
        {
            Dock = yon,
            Size = Olcek.Px(12, 12),
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };

        /// <summary>Form alanlarının hemen altına yan yana kayıt düğmeleri ekler.</summary>
        protected static void DugmeSatiriEkle(LayoutControl layout, params SimpleButton[] dugmeler)
        {
            var satir = layout.Root.AddItem(string.Empty, new DugmeCubugu(dugmeler));
            satir.TextVisible = false;
            satir.SizeConstraintsType = SizeConstraintsType.Custom;
            satir.MinSize = Olcek.Px(100, 48);
            satir.MaxSize = new Size(0, Olcek.Px(48));
        }

        protected void VeriDegistiBildir() => VeriDegisti?.Invoke(this, EventArgs.Empty);

        protected void TarihSecildiBildir(DateTime tarih) => TarihSecildi?.Invoke(tarih);

        protected void KullanicilarDegistiBildir() => KullanicilarDegisti?.Invoke(this, EventArgs.Empty);
    }
}
