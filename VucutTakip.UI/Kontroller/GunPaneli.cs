using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>
    /// Her ekranda solda duran mavi panel: kullanıcı seçimi, hafta şeridi, günün kalori durumu
    /// ve sıradaki işi başlatan düğme.
    /// </summary>
    public class GunPaneli : Panel
    {
        private readonly AnalizServisi _analiz = new();

        private readonly LookUpEdit _kullaniciSecici = new();
        private readonly HaftaSeridi _hafta = new() { Dock = DockStyle.Top };
        private readonly KaloriDurumu _durum = new() { Dock = DockStyle.Fill };
        private readonly SimpleButton _dugme = Tema.Dugme("Öğün ekle", Color.White, Tema.KoyuMavi, 12.5f);
        private Action? _dugmeIsi;
        private bool _listeYukleniyor;

        /// <summary>Kullanıcı kutusundan başka biri seçildiğinde oluşur.</summary>
        public event EventHandler? KullaniciSecildi;
        public event EventHandler? GunSecildi;

        // Düğme duruma göre bu işlerden birini başlatır
        public event EventHandler? OgunEkleIstendi;
        public event EventHandler? OlcumEkleIstendi;
        public event EventHandler? KullaniciEkleIstendi;

        public DateTime Gun => _hafta.Secili;
        public int? SeciliKullaniciId => _kullaniciSecici.EditValue as int?;

        public GunPaneli()
        {
            Dock = DockStyle.Left;
            Width = Olcek.Px(356);
            BackColor = Tema.Mavi;
            Padding = new Padding(Olcek.Px(28), Olcek.Px(20), Olcek.Px(28), Olcek.Px(28));

            _dugme.Dock = DockStyle.Bottom;
            _dugme.Height = Olcek.Px(52);
            _dugme.Click += (_, _) => _dugmeIsi?.Invoke();
            _hafta.GunSecildi += (_, _) => GunSecildi?.Invoke(this, EventArgs.Empty);

            // Dock sırası: en son eklenen en üstte
            Controls.Add(_durum);
            Controls.Add(_dugme);
            Controls.Add(Bosluk(26));
            Controls.Add(_hafta);
            Controls.Add(Bosluk(22));
            Controls.Add(BaslikHazirla());
        }

        private static Panel Bosluk(int yukseklik) => new() { Dock = DockStyle.Top, Height = Olcek.Px(yukseklik), BackColor = Tema.Mavi };

        private Control BaslikHazirla()
        {
            var ust = new Panel { Dock = DockStyle.Top, Height = Olcek.Px(38), BackColor = Tema.Mavi };
            var ad = new Label
            {
                Text = "VucutTakip", Dock = DockStyle.Fill, ForeColor = Color.White,
                Font = Tema.Yazi(14f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = Padding.Empty
            };

            var p = _kullaniciSecici.Properties;
            p.DisplayMember = nameof(Kullanici.AdSoyad);
            p.ValueMember = nameof(Kullanici.Id);
            p.NullText = "Kullanıcı seçin";
            p.ShowHeader = false;
            p.ShowFooter = false;
            p.Columns.Add(new LookUpColumnInfo(nameof(Kullanici.AdSoyad), "Ad Soyad"));
            p.AutoHeight = false;
            p.Appearance.Font = Tema.Yazi(10f);
            _kullaniciSecici.Dock = DockStyle.Right;
            _kullaniciSecici.Width = Olcek.Px(166);
            _kullaniciSecici.EditValueChanged += (_, _) => { if (!_listeYukleniyor) KullaniciSecildi?.Invoke(this, EventArgs.Empty); };

            ust.Controls.Add(ad);
            ust.Controls.Add(_kullaniciSecici);
            return ust;
        }

        public void KullanicilariGoster(List<Kullanici> liste, int? seciliId)
        {
            _listeYukleniyor = true; // seçim programla değişirken olay oluşmasın
            _kullaniciSecici.Properties.DataSource = liste;
            _kullaniciSecici.Properties.DropDownRows = Math.Clamp(liste.Count, 1, 8);
            _kullaniciSecici.Properties.PopupFormMinSize = new Size(1, 1); // liste kullanıcı sayısı kadar yer kaplasın
            _kullaniciSecici.EditValue = seciliId;
            _listeYukleniyor = false;
        }

        public void GunSec(DateTime gun) => _hafta.Secili = gun;

        public void Yenile(Kullanici? kullanici)
        {
            if (kullanici == null)
            {
                _hafta.KayitliGunleriGoster(Array.Empty<DateTime>());
                _durum.Yonlendir("Başlamak için kendini ekle", "Adın, boyun ve doğum tarihin yeterli.");
                DugmeAyarla("Kullanıcı ekle", () => KullaniciEkleIstendi?.Invoke(this, EventArgs.Empty));
                return;
            }

            _hafta.KayitliGunleriGoster(_analiz.GunlukKaloriSerisi(kullanici.Id, _hafta.IlkGun, _hafta.IlkGun.AddDays(6)).Keys);
            var ozet = _analiz.GunlukOzet(kullanici, Gun);
            if (ozet.HedefKalori <= 0)
            {
                _durum.Yonlendir("İlk ölçümünü gir", "Günlük kalori hedefin kilona göre hesaplanır.");
                DugmeAyarla("Ölçüm ekle", () => OlcumEkleIstendi?.Invoke(this, EventArgs.Empty));
                return;
            }
            _durum.Goster(ozet);
            DugmeAyarla("Öğün ekle", () => OgunEkleIstendi?.Invoke(this, EventArgs.Empty));
        }

        private void DugmeAyarla(string metin, Action isi)
        {
            _dugme.Text = metin;
            _dugmeIsi = isi;
        }
    }
}
