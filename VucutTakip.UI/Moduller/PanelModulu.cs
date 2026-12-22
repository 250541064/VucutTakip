using DevExpress.XtraEditors;
using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>Seçili kullanıcının güncel durumunu kartlarla özetleyen ana ekran.</summary>
    public class PanelModulu : ModulBase
    {
        private const int GrafikGunSayisi = 7;

        private readonly AnalizServisi _analiz = new();
        private readonly OlcumServisi _olcumServisi = new();
        private readonly HedefServisi _hedefServisi = new();

        private readonly BilgiKarti _kartKilo = new("Son kilo");
        private readonly BilgiKarti _kartBki = new("Vücut kitle indeksi (BKİ)");
        private readonly BilgiKarti _kartBmr = new("Bazal metabolizma (BMR)");
        private readonly BilgiKarti _kartIhtiyac = new("Günlük enerji ihtiyacı");
        private readonly BilgiKarti _kartHedefKalori = new("Günlük kalori hedefi");
        private readonly BilgiKarti _kartHedefKilo = new("Hedef kilo");
        private readonly BilgiKarti _kartOrtalama = new("Son 7 gün ortalaması");
        private readonly BilgiKarti _kartMakro = new("Bugünkü makrolar");

        private readonly KiloGrafigi _kiloGrafigi = new();
        private readonly KaloriGrafigi _kaloriGrafigi = new();

        private readonly ProgressBarControl _kaloriCubugu = new();
        private readonly LabelControl _kaloriMetni = new();
        private readonly ComboBoxEdit _formulSecici = new();
        private readonly LabelControl _baslik = new();
        private readonly LabelControl _uyari = new() { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(2, 8, 2, 0) };

        public override string Baslik => "Özet Panel";

        public PanelModulu()
        {
            // Üst bilgi satırı: başlık + BMR formül seçimi
            var ust = new PanelControl { Dock = DockStyle.Top, Height = Olcek.Px(46), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            _baslik.Appearance.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            _baslik.Location = new Point(0, Olcek.Px(4));

            var formulEtiketi = new LabelControl { Text = "BMR formülü:", Anchor = AnchorStyles.Top | AnchorStyles.Right };
            _formulSecici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            foreach (var formul in AnalizServisi.Formuller)
                _formulSecici.Properties.Items.Add(formul); // IBmrHesaplayici nesneleri; ToString() formül adını verir
            _formulSecici.SelectedIndex = 0;
            _formulSecici.Width = Olcek.Px(180);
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
                _formulSecici.Location = new Point(ust.Width - _formulSecici.Width, Olcek.Px(6));
                formulEtiketi.Location = new Point(_formulSecici.Left - formulEtiketi.Width - Olcek.Px(8), Olcek.Px(12));
            };

            // Kalori ilerleme çubuğu
            var kaloriPaneli = new PanelControl { Dock = DockStyle.Top, Height = Olcek.Px(66), Padding = new Padding(Olcek.Px(14), Olcek.Px(8), Olcek.Px(14), Olcek.Px(8)) };
            _kaloriMetni.Dock = DockStyle.Top;
            _kaloriMetni.Appearance.Font = new Font("Segoe UI", 10.5f);
            _kaloriCubugu.Dock = DockStyle.Top;
            _kaloriCubugu.Height = Olcek.Px(24);
            _kaloriCubugu.Properties.ShowTitle = true;
            _kaloriCubugu.Properties.PercentView = true;
            kaloriPaneli.Controls.Add(_kaloriCubugu);
            kaloriPaneli.Controls.Add(_kaloriMetni);

            Controls.Add(GrafikleriHazirla());
            Controls.Add(KartlariHazirla());
            Controls.Add(Bosluk(DockStyle.Top));
            Controls.Add(_uyari);
            Controls.Add(kaloriPaneli);
            Controls.Add(ust);
        }

        /// <summary>Üst satır güncel durum, alt satır hesaplanan değerler; pencere genişledikçe kartlar da genişler.</summary>
        private Control KartlariHazirla()
        {
            BilgiKarti[] kartlar =
            {
                _kartKilo, _kartBki, _kartHedefKilo, _kartHedefKalori,
                _kartBmr, _kartIhtiyac, _kartMakro, _kartOrtalama
            };
            var tablo = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 4, RowCount = 2, Height = Olcek.Px(2 * BilgiKarti.Yukseklik) };
            for (int i = 0; i < 4; i++) tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            for (int i = 0; i < 2; i++) tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            for (int i = 0; i < kartlar.Length; i++)
            {
                if (i % 4 == 3) kartlar[i].Margin = new Padding(0, 0, 0, kartlar[i].Margin.Bottom);
                tablo.Controls.Add(kartlar[i], i % 4, i / 4);
            }
            return tablo;
        }

        private Control GrafikleriHazirla()
        {
            var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            _kiloGrafigi.Margin = new Padding(0, 0, Olcek.Px(10), 0);
            _kaloriGrafigi.Margin = Padding.Empty;
            tablo.Controls.Add(_kiloGrafigi, 0, 0);
            tablo.Controls.Add(_kaloriGrafigi, 1, 0);
            return tablo;
        }

        protected override void VeriYukle()
        {
            if (Kullanici == null) return;
            _baslik.Text = $"Merhaba, {Kullanici.Ad}";

            var durum = _analiz.DurumGetir(Kullanici);
            var bugun = _analiz.GunlukOzet(Kullanici, DateTime.Today);
            var olcumler = _olcumServisi.KullaniciyaGore(Kullanici.Id); // tarihe göre artan
            var hedef = _hedefServisi.AktifHedef(Kullanici.Id);

            _uyari.Text = durum.KaloriUyarisi;
            _uyari.Visible = durum.KaloriUyarisi != null;
            _uyari.Appearance.ForeColor = Color.Firebrick;

            if (durum.OlcumVar)
            {
                _kartKilo.Ayarla($"{durum.SonKilo:0.0} kg", KiloDegisimi(olcumler));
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

            if (hedef != null)
            {
                var ilerleme = _analiz.IlerlemeHesapla(hedef);
                string aciklama = durum.HedefeKalanKilo is not decimal kalan ? "Ölçüm ekleyin"
                    : ilerleme.GuncelKilo is decimal g && hedef.UlasildiMi(g) ? "Hedefe ulaşıldı!"
                    : hedef.SuresiDolduMu ? "Hedefin süresi doldu"
                    : $"Kalan: {Math.Abs(kalan):0.0} kg  •  %{ilerleme.Yuzde ?? 0:0}  •  {ilerleme.KalanGun} gün";
                _kartHedefKilo.Ayarla($"{hedef.HedefKiloKg:0.0} kg", aciklama);
            }
            else
            {
                _kartHedefKilo.Ayarla("-", "Aktif hedef yok");
            }

            _kartMakro.Ayarla($"{bugun.Protein:0} / {bugun.Karbonhidrat:0} / {bugun.Yag:0} g", "Protein / Karbonhidrat / Yağ");

            // Grafikler ve haftalık ortalama (yalnızca kayıt girilen günler)
            var baslangic = DateTime.Today.AddDays(1 - GrafikGunSayisi);
            var kaloriler = _analiz.GunlukKaloriSerisi(Kullanici.Id, baslangic, DateTime.Today);
            _kiloGrafigi.Goster(olcumler, hedef);
            _kaloriGrafigi.Goster(baslangic, DateTime.Today, kaloriler, durum.HedefKalori);
            if (kaloriler.Count > 0)
                _kartOrtalama.Ayarla($"{kaloriler.Values.Average():0} kcal", $"{kaloriler.Count} günde kayıt var");
            else
                _kartOrtalama.Ayarla("-", "Öğün kaydı yok");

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

        private static string KiloDegisimi(List<Olcum> olcumler)
        {
            var son = olcumler[^1];
            if (olcumler.Count == 1) return $"İlk ölçüm: {son.Tarih:dd.MM.yyyy}";
            decimal fark = son.KiloKg - olcumler[0].KiloKg;
            string degisim = fark == 0 ? "değişim yok" : $"{Math.Abs(fark):0.0} kg {(fark < 0 ? "verildi" : "alındı")}";
            return $"{son.Tarih:dd.MM.yyyy}  •  toplam {degisim}";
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
