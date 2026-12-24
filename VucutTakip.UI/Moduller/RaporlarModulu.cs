using System.Diagnostics;
using System.IO;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using VucutTakip.Business.Modeller;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Raporlar;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>Tarih aralığı raporu, iki ölçümü karşılaştırma, Excel ve PDF çıktısı.</summary>
    public class RaporlarModulu : ModulBase
    {
        private readonly RaporServisi _servis = new();
        private readonly OlcumServisi _olcumServisi = new();

        // Çok biçimlilik: her çıktı biçimi aynı arayüzü uygular, düğmeler bu listeden oluşur
        private readonly IRaporAktarici[] _aktaricilar = { new ExcelAktarici(), new PdfAktarici() };

        private readonly ImageComboBoxEdit _cmbDonem = new();
        private readonly DateEdit _dtBaslangic = new();
        private readonly DateEdit _dtBitis = new();

        private readonly BilgiKarti _kartKilo = new("Kilo değişimi");
        private readonly BilgiKarti _kartKalori = new("Günlük ortalama kalori");
        private readonly BilgiKarti _kartMakro = new("Günlük ortalama makrolar");
        private readonly BilgiKarti _kartGun = new("Öğün girilen gün");

        private readonly GridView _gunler;
        private readonly GridView _olcumler;
        private readonly GridView _hedefler;
        private readonly GridView _karsilastirma;
        private readonly ImageComboBoxEdit _cmbIlk = new();
        private readonly ImageComboBoxEdit _cmbIkinci = new();

        // Alt bölümler: üst menüyle aynı görünümde sekmeler
        private readonly UstMenu _bolumMenusu = new() { Padding = Padding.Empty, Height = Olcek.Px(46), AccessibleName = "Rapor bölümleri" };
        private readonly Dictionary<string, Control> _bolumler = new();

        private RaporVerisi? _veri;
        private bool _tarihAyarlaniyor;
        private int _yuklenenKullaniciId;

        public override string Baslik => "Raporlar";

        public RaporlarModulu()
        {
            _gunler = TabloOlustur();
            Sutun(_gunler, nameof(GunSatiri.Tarih), "Tarih", "dd.MM.yyyy dddd", FormatType.DateTime);
            Sutun(_gunler, nameof(GunSatiri.OgunSayisi), "Kayıt sayısı");
            Sutun(_gunler, nameof(GunSatiri.Kalori), "Kalori (kcal)", "0");
            Sutun(_gunler, nameof(GunSatiri.Protein), "Protein (g)", "0.0");
            Sutun(_gunler, nameof(GunSatiri.Karbonhidrat), "Karbonhidrat (g)", "0.0");
            Sutun(_gunler, nameof(GunSatiri.Yag), "Yağ (g)", "0.0");

            _olcumler = TabloOlustur();
            Sutun(_olcumler, nameof(OlcumSatiri.Tarih), "Tarih", "dd.MM.yyyy", FormatType.DateTime);
            Sutun(_olcumler, nameof(OlcumSatiri.KiloKg), "Kilo (kg)", "0.0");
            Sutun(_olcumler, nameof(OlcumSatiri.Bki), "BKİ", "0.0");
            Sutun(_olcumler, nameof(OlcumSatiri.BelCm), "Bel (cm)", "0.0");
            Sutun(_olcumler, nameof(OlcumSatiri.YagOrani), "Yağ (%)", "0.0");
            Sutun(_olcumler, nameof(OlcumSatiri.KasKutlesiKg), "Kas (kg)", "0.0");
            Sutun(_olcumler, nameof(OlcumSatiri.Notlar), "Not");

            _hedefler = TabloOlustur();
            Sutun(_hedefler, "Hedef.Durum", "Durum").ColumnEdit = EnumMetin.Repo<HedefDurumu>();
            Sutun(_hedefler, "Hedef.HedefTuru", "Hedef").ColumnEdit = EnumMetin.Repo<HedefTuru>();
            Sutun(_hedefler, "Hedef.HedefKiloKg", "Hedef kilo (kg)", "0.0");
            Sutun(_hedefler, "Hedef.BaslangicTarihi", "Başlangıç", "dd.MM.yyyy", FormatType.DateTime);
            Sutun(_hedefler, "Hedef.BitisTarihi", "Bitiş", "dd.MM.yyyy", FormatType.DateTime);
            Sutun(_hedefler, nameof(HedefSatiri.Yuzde), "İlerleme (%)", "0");

            _karsilastirma = TabloOlustur();
            Sutun(_karsilastirma, nameof(KarsilastirmaSatiri.Olcu), "Ölçü");
            Sutun(_karsilastirma, nameof(KarsilastirmaSatiri.Ilk), "Eski ölçüm", "0.0");
            Sutun(_karsilastirma, nameof(KarsilastirmaSatiri.Ikinci), "Yeni ölçüm", "0.0");
            Sutun(_karsilastirma, nameof(KarsilastirmaSatiri.Fark), "Fark", "+0.0;-0.0;0.0");
            Sutun(_karsilastirma, nameof(KarsilastirmaSatiri.Birim), "Birim");

            var bolumAlani = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin };
            BolumEkle(bolumAlani, "Günlük beslenme", _gunler.GridControl);
            BolumEkle(bolumAlani, "Ölçümler", _olcumler.GridControl);
            BolumEkle(bolumAlani, "Hedefler", _hedefler.GridControl);
            BolumEkle(bolumAlani, "Ölçüm karşılaştırma", _karsilastirma.GridControl, KarsilastirmaSecimi());
            _bolumMenusu.EkranSecildi += BolumAc;
            BolumAc("Günlük beslenme");

            Controls.Add(bolumAlani);
            Controls.Add(_bolumMenusu);
            Controls.Add(Aralik(DockStyle.Top, 8));
            Controls.Add(KartlariHazirla());
            Controls.Add(UstCubukHazirla());
            Controls.Add(SayfaBasligi(Baslik));
        }

        // ---------- Arayüz kurulumu ----------

        private Control UstCubukHazirla()
        {
            var ust = new Panel { Dock = DockStyle.Top, Height = Olcek.Px(52), BackColor = Tema.Zemin, Padding = new Padding(0, 0, 0, Olcek.Px(16)) };

            foreach (var (ad, gun) in new[] { ("Son 7 gün", 7), ("Son 30 gün", 30), ("Son 90 gün", 90), ("Son 1 yıl", 365), ("Özel aralık", 0) })
                _cmbDonem.Properties.Items.Add(new ImageComboBoxItem(ad, (object)gun)); // object: int verilirse simge numarası sanılır
            foreach (var tarih in new[] { _dtBaslangic, _dtBitis })
            {
                tarih.Properties.MinValue = new DateTime(2000, 1, 1);
                tarih.Properties.MaxValue = DateTime.Today;
                // Tarih yazılırken her tuşta değil, yazma bitince yenile
                tarih.Properties.EditValueChangedFiringMode = EditValueChangedFiringMode.Buffered;
                tarih.Properties.EditValueChangedDelay = 900;
            }
            _cmbDonem.EditValue = 30;
            DonemiUygula();

            int x = 0;
            x = Yerlestir(ust, new LabelControl { Text = "Dönem" }, x, 0);
            x = Yerlestir(ust, _cmbDonem, x, 130);
            x = Yerlestir(ust, _dtBaslangic, x + Olcek.Px(12), 120);
            x = Yerlestir(ust, new LabelControl { Text = "–" }, x, 0);
            Yerlestir(ust, _dtBitis, x, 120);

            // Çıktı düğmeleri sağda
            var dugmeler = _aktaricilar.Select(a =>
            {
                var dugme = new SimpleButton { Text = $"{a.BicimAdi}'e aktar" };
                Tema.Birincil(dugme);
                dugme.Click += (_, _) => DosyayaAktar(a);
                return dugme;
            }).ToArray();
            ust.Controls.Add(new DugmeCubugu(dugmeler) { Dock = DockStyle.Right, Width = Olcek.Px(280) });

            _cmbDonem.EditValueChanged += (_, _) => { if (!_tarihAyarlaniyor && DonemiUygula()) RaporuYenile(); };
            _dtBaslangic.EditValueChanged += (_, _) => TarihDegisti();
            _dtBitis.EditValueChanged += (_, _) => TarihDegisti();
            return ust;
        }

        private static int Yerlestir(Control ust, Control kontrol, int x, int genislik)
        {
            if (genislik > 0) kontrol.Width = Olcek.Px(genislik);
            ust.Controls.Add(kontrol);
            kontrol.Location = new Point(x, (Olcek.Px(36) - kontrol.Height) / 2);
            return x + kontrol.Width + Olcek.Px(8);
        }

        private Control KartlariHazirla()
        {
            BilgiKarti[] kartlar = { _kartKilo, _kartKalori, _kartMakro, _kartGun };
            var tablo = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = kartlar.Length, RowCount = 1, Height = Olcek.Px(BilgiKarti.Yukseklik) };
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            for (int i = 0; i < kartlar.Length; i++)
            {
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / kartlar.Length));
                if (i == kartlar.Length - 1) kartlar[i].Margin = Padding.Empty;
                tablo.Controls.Add(kartlar[i], i, 0);
            }
            return tablo;
        }

        private Control KarsilastirmaSecimi()
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = Olcek.Px(46), BackColor = Tema.Zemin };
            int x = Yerlestir(panel, new LabelControl { Text = "Şu iki ölçümü karşılaştır:" }, 0, 0);
            x = Yerlestir(panel, _cmbIlk, x, 200);
            Yerlestir(panel, _cmbIkinci, x, 200);
            _cmbIlk.EditValueChanged += (_, _) => KarsilastirmayiGoster();
            _cmbIkinci.EditValueChanged += (_, _) => KarsilastirmayiGoster();
            return panel;
        }

        private void BolumEkle(Control alan, string ad, Control icerik, Control? ust = null)
        {
            var bolum = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin, Padding = new Padding(0, Olcek.Px(10), 0, 0) };
            bolum.Controls.Add(icerik);
            if (ust != null) bolum.Controls.Add(ust);
            alan.Controls.Add(bolum);
            _bolumler[ad] = bolum;
            _bolumMenusu.Ekle(ad, ad);
        }

        private void BolumAc(string ad)
        {
            foreach (var (bolumAdi, bolum) in _bolumler) bolum.Visible = bolumAdi == ad;
            _bolumMenusu.Isaretle(ad);
        }

        private static GridView TabloOlustur()
        {
            var grid = new GridControl { Dock = DockStyle.Fill };
            var gorunum = new GridView(grid);
            grid.MainView = gorunum;
            Tema.TabloBicimle(gorunum);
            gorunum.OptionsBehavior.Editable = false;
            gorunum.OptionsBehavior.AutoPopulateColumns = false;
            gorunum.OptionsView.ShowGroupPanel = false;
            return gorunum;
        }

        private static GridColumn Sutun(GridView gorunum, string alan, string baslik, string? bicim = null, FormatType tur = FormatType.Numeric)
        {
            var sutun = gorunum.Columns.AddVisible(alan, baslik);
            if (bicim != null)
            {
                sutun.DisplayFormat.FormatType = tur;
                sutun.DisplayFormat.FormatString = bicim;
            }
            return sutun;
        }

        // ---------- Dönem ----------

        /// <summary>Hazır dönemi tarih kutularına yazar; "Özel aralık" seçiliyse tarihlere dokunmaz.</summary>
        private bool DonemiUygula()
        {
            if (_cmbDonem.EditValue is not int gun || gun == 0) return false;
            _tarihAyarlaniyor = true;
            _dtBaslangic.DateTime = DateTime.Today.AddDays(1 - gun);
            _dtBitis.DateTime = DateTime.Today;
            _tarihAyarlaniyor = false;
            return true;
        }

        private void TarihDegisti()
        {
            if (_tarihAyarlaniyor) return;
            _tarihAyarlaniyor = true;
            _cmbDonem.EditValue = 0; // elle değişen tarih artık hazır dönem değildir
            _tarihAyarlaniyor = false;
            RaporuYenile();
        }

        private void RaporuYenile() => Yukle(Kullanici);

        // ---------- Veri ----------

        protected override void VeriYukle()
        {
            if (Kullanici == null) return;

            // Aralık hatalıysa eski rapor ne ekranda kalsın ne de dosyaya aktarılsın
            _veri = null;
            foreach (var tablo in new[] { _gunler, _olcumler, _hedefler }) tablo.GridControl.DataSource = null;
            foreach (var kart in new[] { _kartKilo, _kartKalori, _kartMakro, _kartGun }) kart.Ayarla("-", "");

            var veri = _servis.Hazirla(Kullanici, _dtBaslangic.DateTime, _dtBitis.DateTime);
            _veri = veri;

            _gunler.GridControl.DataSource = veri.Gunler;
            _olcumler.GridControl.DataSource = veri.Olcumler;
            _hedefler.GridControl.DataSource = veri.Hedefler;
            KartlariGuncelle(veri);
            OlcumSecenekleriniYukle(Kullanici);
        }

        private void KartlariGuncelle(RaporVerisi v)
        {
            if (v.KiloDegisimi is decimal d)
                _kartKilo.Ayarla($"{d:+0.0;-0.0;0.0} kg", $"{v.Olcumler[0].KiloKg:0.0} → {v.Olcumler[^1].KiloKg:0.0} kg");
            else
                _kartKilo.Ayarla("-", "Dönemde en az iki ölçüm gerekir");

            _kartGun.Ayarla($"{v.Gunler.Count} / {v.GunSayisi}", $"{v.Ogunler.Count} öğün kaydı");
            if (v.OrtalamaKalori is decimal kalori)
            {
                _kartKalori.Ayarla($"{kalori:0} kcal", "Yalnızca kayıt girilen günler");
                _kartMakro.Ayarla($"{v.OrtalamaProtein:0} / {v.OrtalamaKarbonhidrat:0} / {v.OrtalamaYag:0} g", "Protein / Karbonhidrat / Yağ");
            }
            else
            {
                _kartKalori.Ayarla("-", "Dönemde öğün kaydı yok");
                _kartMakro.Ayarla("-", "Dönemde öğün kaydı yok");
            }
        }

        /// <summary>Karşılaştırma dönemden bağımsızdır; başlangıçta ilk ve son ölçüm seçilir, sonraki seçim korunur.</summary>
        private void OlcumSecenekleriniYukle(Kullanici kullanici)
        {
            int? ilkId = (_cmbIlk.EditValue as Olcum)?.Id, ikinciId = (_cmbIkinci.EditValue as Olcum)?.Id;
            if (_yuklenenKullaniciId != kullanici.Id) ilkId = ikinciId = null;
            _yuklenenKullaniciId = kullanici.Id;

            var olcumler = _olcumServisi.KullaniciyaGore(kullanici.Id); // tarihe göre artan
            foreach (var secim in new[] { _cmbIlk, _cmbIkinci })
            {
                secim.Properties.Items.Clear();
                foreach (var o in olcumler)
                    secim.Properties.Items.Add(new ImageComboBoxItem($"{o.Tarih:dd.MM.yyyy}  ({o.KiloKg:0.0} kg)", o));
            }
            _cmbIlk.EditValue = olcumler.FirstOrDefault(o => o.Id == ilkId) ?? olcumler.FirstOrDefault();
            _cmbIkinci.EditValue = olcumler.FirstOrDefault(o => o.Id == ikinciId) ?? olcumler.LastOrDefault();
            KarsilastirmayiGoster();
        }

        private void KarsilastirmayiGoster()
        {
            _karsilastirma.GridControl.DataSource =
                Kullanici != null && _cmbIlk.EditValue is Olcum a && _cmbIkinci.EditValue is Olcum b
                    ? RaporServisi.Karsilastir(a, b, Kullanici.BoyCm)
                    : null;
        }

        // ---------- Çıktı ----------

        private void DosyayaAktar(IRaporAktarici aktarici)
        {
            if (_veri == null)
            {
                Mesaj.Bilgi("Önce geçerli bir tarih aralığı seçin.");
                return;
            }

            using var pencere = new SaveFileDialog
            {
                Title = $"Raporu {aktarici.BicimAdi} olarak kaydet",
                Filter = $"{aktarici.BicimAdi} dosyası|*{aktarici.Uzanti}",
                DefaultExt = aktarici.Uzanti.TrimStart('.'),
                FileName = DosyaAdi(_veri) + aktarici.Uzanti
            };
            if (pencere.ShowDialog(FindForm()) != DialogResult.OK) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                aktarici.Aktar(_veri, pencere.FileName);
            }
            catch (IOException)
            {
                Mesaj.Bilgi("Dosya yazılamadı. Aynı adlı dosya başka bir programda açık olabilir; kapatıp yeniden deneyin.");
                return;
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (Mesaj.Onay("Rapor kaydedildi. Dosya şimdi açılsın mı?"))
                DosyayiAc(pencere.FileName);
        }

        private static void DosyayiAc(string yol)
        {
            try
            {
                Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                Mesaj.Bilgi("Dosya kaydedildi ancak bu bilgisayarda onu açacak bir program bulunamadı.");
            }
        }

        private static string DosyaAdi(RaporVerisi v)
        {
            string ad = string.Concat(v.Kullanici.AdSoyad.Split(Path.GetInvalidFileNameChars())).Replace(' ', '_');
            return $"Rapor_{ad}_{v.Baslangic:yyyyMMdd}-{v.Bitis:yyyyMMdd}";
        }
    }
}
