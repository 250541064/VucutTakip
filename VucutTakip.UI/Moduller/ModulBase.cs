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
            Padding = new Padding(Olcek.Px(36), Olcek.Px(22), Olcek.Px(36), Olcek.Px(18));
            Appearance.BackColor = MaviZemin ? Tema.Mavi : Tema.Zemin;

            _kullaniciYokEtiketi = new LabelControl
            {
                Text = "Bu ekranı kullanmak için sol üstten bir kullanıcı seçin.\nHenüz kullanıcı yoksa \"Kullanıcılar\" ekranından ekleyebilirsiniz.",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None,
                Visible = false
            };
            _kullaniciYokEtiketi.Appearance.Font = Tema.Yazi(12f);
            _kullaniciYokEtiketi.Appearance.ForeColor = MaviZemin ? Color.White : Tema.SolukMetin;
            _kullaniciYokEtiketi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            _kullaniciYokEtiketi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            Controls.Add(_kullaniciYokEtiketi);
        }

        /// <summary>Ekranın adı.</summary>
        public abstract string Baslik { get; }

        /// <summary>Ekran seçili bir kullanıcı olmadan çalışabiliyor mu?</summary>
        protected virtual bool KullaniciGerekli => true;

        /// <summary>Ekran, sol paneldeki maviyi bütün pencereye yayıyor mu? Üst menü de buna uyar.</summary>
        public virtual bool MaviZemin => false;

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

        // ---------- Ortak yerleşim parçaları ----------

        protected static Panel Aralik(DockStyle yon, int boyut) => new() { Dock = yon, Size = Olcek.Px(boyut, boyut), BackColor = Tema.Zemin };

        /// <summary>Sayfanın üstündeki büyük başlık; istenirse altında açıklama, sağında arama kutusu gibi bir kontrol.</summary>
        protected static Control SayfaBasligi(string baslik, string? aciklama = null, BaseEdit? sag = null)
        {
            var alan = new Panel { Dock = DockStyle.Top, Height = Olcek.Px(aciklama == null ? 46 : 66), BackColor = Tema.Zemin };
            if (aciklama != null) alan.Controls.Add(Tema.Etiket(aciklama, 10f, renk: Tema.SolukMetin));
            alan.Controls.Add(Tema.Etiket(baslik, 16f, FontStyle.Bold));
            if (sag != null)
            {
                var sagAlan = new Panel { Dock = DockStyle.Right, Width = Olcek.Px(260), BackColor = Tema.Zemin };
                sag.Dock = DockStyle.Top;
                sagAlan.Controls.Add(sag);
                alan.Controls.Add(sagAlan);
            }
            return alan;
        }

        /// <summary>Sayfanın sağındaki sütun; verilen kontroller yukarıdan aşağıya aralıklı dizilir.</summary>
        protected static Control SagSutun(params Control[] icerik)
        {
            var sutun = new Panel { Dock = DockStyle.Right, Width = Olcek.Px(350), BackColor = Tema.Zemin, AutoScroll = true };
            // Dock sırası: en son eklenen en üstte
            for (int i = icerik.Length - 1; i >= 0; i--)
            {
                sutun.Controls.Add(icerik[i]);
                if (i > 0) sutun.Controls.Add(Aralik(DockStyle.Top, 18));
            }
            return sutun;
        }

        /// <summary>Tablonun içinde yazdıkça süzen DevExpress arama kutusu.</summary>
        protected static SearchControl AramaKutusu(DevExpress.XtraGrid.GridControl tablo, string ipucu)
        {
            var arama = new SearchControl { Client = tablo };
            arama.Properties.NullValuePrompt = ipucu;
            arama.Properties.AutoHeight = false;
            arama.Height = Olcek.Px(32);
            arama.AccessibleName = ipucu;
            return arama;
        }

        protected void VeriDegistiBildir() => VeriDegisti?.Invoke(this, EventArgs.Empty);

        protected void TarihSecildiBildir(DateTime tarih) => TarihSecildi?.Invoke(tarih);

        protected void KullanicilarDegistiBildir() => KullanicilarDegisti?.Invoke(this, EventArgs.Empty);
    }
}
