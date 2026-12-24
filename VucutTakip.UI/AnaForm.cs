using DevExpress.XtraEditors;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Moduller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI
{
    /// <summary>
    /// Uygulamanın ana penceresi: solda günün durumunu gösteren mavi panel, üstte ekran menüsü, altında seçilen modül.
    /// Modüller bir kez oluşturulur ve Dictionary'de saklanır.
    /// </summary>
    public class AnaForm : XtraForm
    {
        private readonly KullaniciServisi _kullaniciServisi = new();

        private readonly GunPaneli _gunPaneli = new();
        private readonly UstMenu _menu = new();
        private readonly Panel _icerik = new() { Dock = DockStyle.Fill, BackColor = Tema.Zemin };

        private readonly Panel _ayirac = new() { Dock = DockStyle.Left, Width = Olcek.Px(1), BackColor = Tema.MaviCizgi, Visible = false };

        // Modül adı → modül fabrikası ve oluşturulmuş modüller
        private readonly Dictionary<string, Func<ModulBase>> _fabrikalar = new();
        private readonly Dictionary<string, ModulBase> _moduller = new();
        private List<Kullanici> _kullanicilar = new();
        private ModulBase? _aktifModul;

        public Kullanici? SeciliKullanici { get; private set; }

        public AnaForm()
        {
            Text = "Akıllı Vücut Gelişim ve Beslenme Takip Sistemi";
            using (var simge = typeof(AnaForm).Assembly.GetManifestResourceStream("VucutTakip.ico"))
                if (simge != null) IconOptions.Icon = new Icon(simge);
            AutoScaleMode = AutoScaleMode.None; // ölçüler Olcek sınıfıyla uyarlanıyor
            Size = Olcek.Px(1360, 860);
            MinimumSize = Olcek.Px(1180, 760);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            Controls.Add(_icerik);
            Controls.Add(_menu);
            Controls.Add(_ayirac); // mavi ekranda sol panelle içeriği ayırır
            Controls.Add(_gunPaneli);

            ModulEkle(nameof(PanelModulu), "Özet", OzetOlustur);
            ModulEkle(nameof(OlcumlerModulu), "Ölçümler", () => new OlcumlerModulu());
            ModulEkle(nameof(OgunlerModulu), "Öğünler", () => new OgunlerModulu());
            ModulEkle(nameof(BesinlerModulu), "Besinler", () => new BesinlerModulu());
            ModulEkle(nameof(HedeflerModulu), "Hedefler", () => new HedeflerModulu());
            ModulEkle(nameof(RaporlarModulu), "Raporlar", () => new RaporlarModulu());
            ModulEkle(nameof(AsistanModulu), "Asistan", () => new AsistanModulu());
            ModulEkle(nameof(KullanicilarModulu), "Kullanıcılar", () => new KullanicilarModulu());

            _menu.EkranSecildi += ad => ModulAc(ad);
            _gunPaneli.KullaniciSecildi += (_, _) => KullaniciSecildi();
            _gunPaneli.GunSecildi += (_, _) => GunDegisti();
            _gunPaneli.OgunEkleIstendi += (_, _) => OgunEkle(null);
            _gunPaneli.OlcumEkleIstendi += (_, _) => OlcumEkle();
            _gunPaneli.KullaniciEkleIstendi += (_, _) => ModulAc(nameof(KullanicilarModulu));

            KullanicilariYukle();
            ModulAc(nameof(PanelModulu));
        }

        private PanelModulu OzetOlustur()
        {
            var ozet = new PanelModulu();
            ozet.OgunEkleIstendi += tur => OgunEkle(tur);
            ozet.OlcumEkleIstendi += (_, _) => OlcumEkle();
            return ozet;
        }

        private void ModulEkle(string ad, string baslik, Func<ModulBase> fabrika)
        {
            _fabrikalar[ad] = fabrika;
            _menu.Ekle(ad, baslik);
        }

        private ModulBase ModulAc(string ad)
        {
            if (!_moduller.TryGetValue(ad, out var modul))
            {
                modul = _fabrikalar[ad]();
                modul.KullanicilarDegisti += (_, _) => KullanicilariYukle();
                modul.VeriDegisti += (_, _) => PaneliYenile();
                modul.TarihSecildi += tarih => { _gunPaneli.GunSec(tarih); PaneliYenile(); };
                _moduller[ad] = modul;
                _icerik.Controls.Add(modul);
            }

            _aktifModul = modul;
            _menu.Isaretle(ad);
            _menu.MaviZeminKullan(modul.MaviZemin);
            _ayirac.Visible = modul.MaviZemin;
            modul.TarihSec(_gunPaneli.Gun);
            modul.BringToFront();
            modul.Yukle(SeciliKullanici);
            return modul;
        }

        // ---------- Kısayollar ----------

        private void OgunEkle(OgunTuru? tur) => ((OgunlerModulu)ModulAc(nameof(OgunlerModulu))).YeniKayitBaslat(tur);

        private void OlcumEkle() => ((OlcumlerModulu)ModulAc(nameof(OlcumlerModulu))).YeniKayitBaslat();

        // ---------- Kullanıcı ve gün ----------

        private void GunDegisti()
        {
            _aktifModul?.TarihSec(_gunPaneli.Gun);
            if (_aktifModul is PanelModulu) _aktifModul.Yukle(SeciliKullanici);
            PaneliYenile();
        }

        private void KullanicilariYukle()
        {
            try
            {
                int? seciliId = SeciliKullanici?.Id;
                _kullanicilar = _kullaniciServisi.Listele();

                // Seçili kullanıcı hâlâ varsa seçimi koru; yoksa ilk kullanıcıyı seç
                SeciliKullanici = _kullanicilar.FirstOrDefault(k => k.Id == seciliId) ?? _kullanicilar.FirstOrDefault();
                _gunPaneli.KullanicilariGoster(_kullanicilar, SeciliKullanici?.Id);

                if (SeciliKullanici?.Id != seciliId && _aktifModul is not KullanicilarModulu)
                    _aktifModul?.Yukle(SeciliKullanici);
                PaneliYenile();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void KullaniciSecildi()
        {
            SeciliKullanici = _kullanicilar.FirstOrDefault(k => k.Id == _gunPaneli.SeciliKullaniciId);
            _aktifModul?.Yukle(SeciliKullanici);
            PaneliYenile();
        }

        private void PaneliYenile()
        {
            try
            {
                _gunPaneli.Yenile(SeciliKullanici);
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
