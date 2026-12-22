using DevExpress.XtraEditors;
using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.Business.Servisler;
using VucutTakip.UI.Kontroller;

namespace VucutTakip.UI.Moduller
{
    /// <summary>Seçili kullanıcının güncel durumunu kartlarla özetleyen ana ekran.</summary>
    public class PanelModulu : ModulBase
    {
        private readonly AnalizServisi _analiz = new();

        private readonly BilgiKarti _kartKilo = new("Son kilo");
        private readonly BilgiKarti _kartBki = new("Vücut kitle indeksi (BKİ)");
        private readonly BilgiKarti _kartBmr = new("Bazal metabolizma (BMR)");
        private readonly BilgiKarti _kartIhtiyac = new("Günlük enerji ihtiyacı");
        private readonly BilgiKarti _kartHedefKalori = new("Hedefe göre günlük kalori");
        private readonly BilgiKarti _kartHedefKilo = new("Hedef kilo");
        private readonly BilgiKarti _kartBugun = new("Bugün alınan kalori");
        private readonly BilgiKarti _kartMakro = new("Bugünkü makrolar (P / K / Y)");

        private readonly ProgressBarControl _kaloriCubugu = new();
        private readonly LabelControl _kaloriMetni = new();
        private readonly ComboBoxEdit _formulSecici = new();
        private readonly LabelControl _baslik = new();
        private readonly LabelControl _uyari = new() { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(2, 8, 2, 0) };

        public override string Baslik => "Özet Panel";

        public PanelModulu()
        {
            // Üst bilgi satırı: başlık + BMR formül seçimi
            var ust = new PanelControl { Dock = DockStyle.Top, Height = 48, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            _baslik.Appearance.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            _baslik.Location = new Point(0, 8);

            var formulEtiketi = new LabelControl { Text = "BMR formülü:", Anchor = AnchorStyles.Top | AnchorStyles.Right };
            _formulSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            foreach (var formul in AnalizServisi.Formuller)
                _formulSecici.Properties.Items.Add(formul); // IBmrHesaplayici nesneleri; ToString() formül adını verir
            _formulSecici.SelectedIndex = 0;
            _formulSecici.Width = 180;
            _formulSecici.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _formulSecici.SelectedIndexChanged += (_, _) =>
            {
                // Çok biçimlilik: servis hangi formül sınıfı verilirse onunla hesaplar (bütün ekranlarda geçerli)
                HesapAyarlari.BmrHesaplayici = (IBmrHesaplayici)_formulSecici.SelectedItem;
                Yukle(Kullanici);
            };
            ust.Controls.AddRange(new Control[] { _baslik, formulEtiketi, _formulSecici });
            ust.Resize += (_, _) =>
            {
                _formulSecici.Location = new Point(ust.Width - _formulSecici.Width, 10);
                formulEtiketi.Location = new Point(_formulSecici.Left - formulEtiketi.Width - 8, 14);
            };

            // Kalori ilerleme çubuğu
            var kaloriPaneli = new PanelControl { Dock = DockStyle.Top, Height = 70, Padding = new Padding(14, 8, 14, 8) };
            _kaloriMetni.Dock = DockStyle.Top;
            _kaloriMetni.Appearance.Font = new Font("Segoe UI", 10.5f);
            _kaloriCubugu.Dock = DockStyle.Top;
            _kaloriCubugu.Height = 24;
            _kaloriCubugu.Properties.ShowTitle = true;
            _kaloriCubugu.Properties.PercentView = true;
            kaloriPaneli.Controls.Add(_kaloriCubugu);
            kaloriPaneli.Controls.Add(_kaloriMetni);

            // Kartlar
            var kartlar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(0, 12, 0, 0) };
            kartlar.Controls.AddRange(new Control[]
            {
                _kartKilo, _kartBki, _kartBmr, _kartIhtiyac,
                _kartHedefKalori, _kartHedefKilo, _kartBugun, _kartMakro
            });

            Controls.Add(kartlar);
            Controls.Add(_uyari);
            Controls.Add(kaloriPaneli);
            Controls.Add(ust);
        }

        protected override void VeriYukle()
        {
            if (Kullanici == null) return;
            _baslik.Text = $"Merhaba, {Kullanici.Ad}";

            var durum = _analiz.DurumGetir(Kullanici);
            var bugun = _analiz.GunlukOzet(Kullanici, DateTime.Today);

            _uyari.Text = durum.KaloriUyarisi;
            _uyari.Visible = durum.KaloriUyarisi != null;
            _uyari.Appearance.ForeColor = Color.Firebrick;

            if (durum.OlcumVar)
            {
                _kartKilo.Ayarla($"{durum.SonKilo:0.0} kg", $"Ölçüm: {durum.SonOlcumTarihi:dd.MM.yyyy}");
                _kartBki.Ayarla($"{durum.Bki:0.0}", durum.BkiSinifi, BkiRengi(durum.Bki));
                _kartBmr.Ayarla($"{durum.Bmr:0} kcal", durum.BmrFormulu);
                _kartIhtiyac.Ayarla($"{durum.GunlukIhtiyac:0} kcal", "BMR × aktivite katsayısı");
                _kartHedefKalori.Ayarla($"{durum.HedefKalori:0} kcal", durum.KaloriAciklamasi);
            }
            else
            {
                const string bos = "Ölçüm ekleyin";
                _kartKilo.Ayarla("-", bos);
                _kartBki.Ayarla("-", bos);
                _kartBmr.Ayarla("-", bos);
                _kartIhtiyac.Ayarla("-", bos);
                _kartHedefKalori.Ayarla("-", bos);
            }

            if (durum.HedefKilo.HasValue)
            {
                string kalan = durum.HedefeKalanKilo is decimal k
                    ? (k == 0 ? "Hedefe ulaşıldı!" : $"Kalan: {Math.Abs(k):0.0} kg")
                    : "";
                _kartHedefKilo.Ayarla($"{durum.HedefKilo:0.0} kg", kalan);
            }
            else
            {
                _kartHedefKilo.Ayarla("-", "Aktif hedef yok");
            }

            _kartBugun.Ayarla($"{bugun.ToplamKalori:0} kcal", $"{bugun.KayitSayisi} öğün kaydı");
            _kartMakro.Ayarla($"{bugun.Protein:0} / {bugun.Karbonhidrat:0} / {bugun.Yag:0} g", "Protein / Karbonhidrat / Yağ");

            // İlerleme çubuğu
            if (bugun.HedefKalori > 0)
            {
                _kaloriCubugu.Properties.Maximum = (int)bugun.HedefKalori;
                _kaloriCubugu.Position = (int)Math.Min(bugun.ToplamKalori, bugun.HedefKalori);
                _kaloriMetni.Text = bugun.KalanKalori >= 0
                    ? $"Bugün {bugun.ToplamKalori:0} / {bugun.HedefKalori:0} kcal — {bugun.KalanKalori:0} kcal hakkınız kaldı"
                    : $"Bugün {bugun.ToplamKalori:0} / {bugun.HedefKalori:0} kcal — hedefi {-bugun.KalanKalori:0} kcal aştınız";
            }
            else
            {
                _kaloriCubugu.Position = 0;
                _kaloriMetni.Text = "Günlük kalori hedefi için önce bir ölçüm ekleyin.";
            }
        }

        private static Color BkiRengi(decimal bki) => bki switch
        {
            < 18.5m => Color.DarkOrange,
            < 25m => Color.SeaGreen,
            < 30m => Color.DarkOrange,
            _ => Color.Firebrick
        };
    }
}
