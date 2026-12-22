using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.UI.Moduller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI
{
    /// <summary>
    /// Uygulamanın ana penceresi: üstte DevExpress Ribbon menü, ortada seçilen modül, altta durum çubuğu.
    /// Modüller bir kez oluşturulur ve Dictionary'de saklanır.
    /// </summary>
    public partial class AnaForm : RibbonForm
    {
        private readonly KullaniciServisi _kullaniciServisi = new();

        private readonly RibbonControl _ribbon = new();
        private readonly RibbonStatusBar _durumCubugu = new();
        private readonly PanelControl _icerik = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyles.NoBorder };

        private readonly RepositoryItemLookUpEdit _kullaniciListesi = new();
        private readonly BarEditItem _kullaniciSecici = new();
        private readonly BarStaticItem _durumMetni = new();

        // Modül adı → modül fabrikası ve oluşturulmuş modüller
        private readonly Dictionary<string, Func<ModulBase>> _fabrikalar = new();
        private readonly Dictionary<string, ModulBase> _moduller = new();
        private readonly Dictionary<string, BarButtonItem> _dugmeler = new();
        private ModulBase? _aktifModul;

        public Kullanici? SeciliKullanici { get; private set; }

        public AnaForm()
        {
            InitializeComponent();
            FormuOlustur();
            KullanicilariYukle();
            ModulAc(nameof(PanelModulu));
        }

        private void InitializeComponent()
        {
            Text = "Akıllı Vücut Gelişim ve Beslenme Takip Sistemi";
            Size = Olcek.Px(1280, 820);
            MinimumSize = Olcek.Px(1040, 720);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
        }

        private void FormuOlustur()
        {
            _ribbon.RibbonStyle = RibbonControlStyle.Office2019;
            _ribbon.ShowApplicationButton = DefaultBoolean.False;
            _ribbon.ShowToolbarCustomizeItem = false;
            _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
            _ribbon.ShowExpandCollapseButton = DefaultBoolean.False;

            var sayfa = new RibbonPage("Ana Sayfa");
            _ribbon.Pages.Add(sayfa);

            // --- Aktif kullanıcı seçimi ---
            var grpKullanici = new RibbonPageGroup("Aktif Kullanıcı") { AllowTextClipping = false };
            _kullaniciListesi.DisplayMember = nameof(Kullanici.AdSoyad);
            _kullaniciListesi.ValueMember = nameof(Kullanici.Id);
            _kullaniciListesi.NullText = "Kullanıcı seçin...";
            _kullaniciListesi.ShowHeader = false;
            _kullaniciListesi.ShowFooter = false;
            _kullaniciListesi.Columns.Add(new LookUpColumnInfo(nameof(Kullanici.AdSoyad), "Ad Soyad"));
            _ribbon.RepositoryItems.Add(_kullaniciListesi);

            _kullaniciSecici.Caption = "Kullanıcı";
            _kullaniciSecici.Edit = _kullaniciListesi;
            _kullaniciSecici.EditWidth = 220;
            _kullaniciSecici.EditValueChanged += (_, _) => KullaniciSecildi();
            _ribbon.Items.Add(_kullaniciSecici);
            grpKullanici.ItemLinks.Add(_kullaniciSecici);
            sayfa.Groups.Add(grpKullanici);

            // --- Modüller ---
            var grpModuller = new RibbonPageGroup("Ekranlar") { AllowTextClipping = false };
            ModulEkle(grpModuller, nameof(PanelModulu), "Özet Panel", "images/navigation/home_32x32.png", () => new PanelModulu());
            ModulEkle(grpModuller, nameof(KullanicilarModulu), "Kullanıcılar", "images/business%20objects/boemployee_32x32.png", () => new KullanicilarModulu());
            ModulEkle(grpModuller, nameof(OlcumlerModulu), "Ölçümler", "images/chart/line_32x32.png", () => new OlcumlerModulu());
            ModulEkle(grpModuller, nameof(OgunlerModulu), "Öğünler", "images/scheduling/calendar_32x32.png", () => new OgunlerModulu());
            ModulEkle(grpModuller, nameof(BesinlerModulu), "Besinler", "images/business%20objects/boproduct_32x32.png", () => new BesinlerModulu());
            ModulEkle(grpModuller, nameof(HedeflerModulu), "Hedefler", "images/business%20objects/botask_32x32.png", () => new HedeflerModulu());
            ModulEkle(grpModuller, nameof(RaporlarModulu), "Raporlar", "images/reports/report_32x32.png", () => new RaporlarModulu());
            ModulEkle(grpModuller, nameof(AsistanModulu), "Asistan", "images/miscellaneous/comment_32x32.png", () => new AsistanModulu());
            sayfa.Groups.Add(grpModuller);

            // --- Görünüm (tema) ---
            var grpGorunum = new RibbonPageGroup("Görünüm") { AllowTextClipping = false };
            var temaGalerisi = new SkinRibbonGalleryBarItem { Caption = "Tema" };
            _ribbon.Items.Add(temaGalerisi);
            grpGorunum.ItemLinks.Add(temaGalerisi);
            sayfa.Groups.Add(grpGorunum);

            // --- Durum çubuğu ---
            _ribbon.Items.Add(_durumMetni);
            _durumCubugu.ItemLinks.Add(_durumMetni);
            _durumCubugu.Ribbon = _ribbon;

            Ribbon = _ribbon;
            StatusBar = _durumCubugu;
            Controls.Add(_icerik);
            Controls.Add(_durumCubugu);
            Controls.Add(_ribbon);
        }

        private void ModulEkle(RibbonPageGroup grup, string ad, string baslik, string simge, Func<ModulBase> fabrika)
        {
            _fabrikalar[ad] = fabrika;
            var dugme = new BarButtonItem
            {
                Caption = baslik,
                RibbonStyle = RibbonItemStyles.Large,
                ButtonStyle = BarButtonStyle.Check, // açık olan ekranın düğmesi basılı görünür
                GroupIndex = 1
            };
            // DevExpress'in hazır simge kütüphanesinden (DevExpress.Images)
            dugme.ImageOptions.LargeImage = DevExpress.Images.ImageResourceCache.Default.GetImage(simge);
            dugme.ItemClick += (_, _) => ModulAc(ad);
            _dugmeler[ad] = dugme;
            _ribbon.Items.Add(dugme);
            grup.ItemLinks.Add(dugme);
        }

        private void ModulAc(string ad)
        {
            if (!_moduller.TryGetValue(ad, out var modul))
            {
                modul = _fabrikalar[ad]();
                modul.KullanicilarDegisti += (_, _) => KullanicilariYukle();
                _moduller[ad] = modul;
                _icerik.Controls.Add(modul);
            }

            _aktifModul = modul;
            _dugmeler[ad].Down = true;
            modul.BringToFront();
            modul.Yukle(SeciliKullanici);
            DurumuGuncelle();
        }

        private bool _listeYukleniyor;

        private void KullanicilariYukle()
        {
            try
            {
                int? seciliId = SeciliKullanici?.Id;
                var liste = _kullaniciServisi.Listele();

                // Seçili kullanıcı hâlâ varsa seçimi koru; yoksa ilk kullanıcıyı seç
                var secilecek = liste.FirstOrDefault(k => k.Id == seciliId) ?? liste.FirstOrDefault();

                _listeYukleniyor = true; // EditValue değişirken olay ikinci kez işlem yapmasın
                _kullaniciListesi.DataSource = liste;
                _kullaniciSecici.EditValue = secilecek?.Id;
                _listeYukleniyor = false;

                bool kullaniciDegisti = secilecek?.Id != seciliId;
                SeciliKullanici = secilecek;
                if (kullaniciDegisti && _aktifModul is not KullanicilarModulu)
                    _aktifModul?.Yukle(SeciliKullanici);
                DurumuGuncelle();
            }
            catch (Exception ex)
            {
                _listeYukleniyor = false;
                Mesaj.Hata(ex);
            }
        }

        private void KullaniciSecildi()
        {
            if (_listeYukleniyor) return;
            var liste = _kullaniciListesi.DataSource as List<Kullanici>;
            SeciliKullanici = _kullaniciSecici.EditValue is int id ? liste?.FirstOrDefault(k => k.Id == id) : null;
            _aktifModul?.Yukle(SeciliKullanici);
            DurumuGuncelle();
        }

        private void DurumuGuncelle()
        {
            string kullanici = SeciliKullanici?.AdSoyad ?? "seçilmedi";
            _durumMetni.Caption = $"Ekran: {_aktifModul?.Baslik ?? "-"}   |   Aktif kullanıcı: {kullanici}   |   {DateTime.Today:dd MMMM yyyy}";
        }
    }
}
