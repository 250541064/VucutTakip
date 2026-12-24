using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.Business.Modeller;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>Seçili günün öğünlerini, kilonun gidişini ve hesaplanan değerleri gösteren ana ekran.</summary>
    public class PanelModulu : ModulBase
    {
        private readonly AnalizServisi _analiz = new();
        private readonly OgunKaydiServisi _ogunServisi = new();
        private readonly OlcumServisi _olcumServisi = new();
        private readonly HedefServisi _hedefServisi = new();

        private readonly LabelControl _ogunBasligi = Tema.Etiket("Bugün yediklerin", 16f, FontStyle.Bold);
        private readonly OgunKutusu[] _ogunler =
        {
            new(OgunTuru.Kahvalti), new(OgunTuru.OgleYemegi), new(OgunTuru.AraOgun), new(OgunTuru.AksamYemegi)
        };

        private readonly LabelControl _kilo = Tema.Etiket("-", 36f, FontStyle.Bold);
        private readonly LabelControl _kiloAciklama = Tema.Etiket("", 11f, renk: Tema.SolukMetin);
        private readonly KiloGrafigi _grafik = new(baslikli: false);

        private readonly LabelControl _bki = Tema.Etiket("-", 14f, FontStyle.Bold);
        private readonly LabelControl _bmr = Tema.Etiket("-", 14f, FontStyle.Bold);
        private readonly LabelControl _ihtiyac = Tema.Etiket("-", 14f, FontStyle.Bold);
        private readonly LabelControl _ortalama = Tema.Etiket("-", 14f, FontStyle.Bold);
        private readonly LabelControl _uyari = Tema.Etiket("", 10.5f, renk: Color.Firebrick);
        private readonly ComboBoxEdit _formulSecici = new();

        private DateTime _gun = DateTime.Today;

        public override string Baslik => "Özet";

        /// <summary>Bir öğün kutusundaki "Ekle" düğmesine basıldığında oluşur.</summary>
        public event Action<OgunTuru>? OgunEkleIstendi;
        public event EventHandler? OlcumEkleIstendi;

        public PanelModulu()
        {
            Padding = new Padding(Olcek.Px(36), Olcek.Px(22), Olcek.Px(36), Olcek.Px(18));

            Controls.Add(KiloBolumu());
            Controls.Add(AyirmaCizgisi());
            Controls.Add(OgunSatiri());
            Controls.Add(Aralik(DockStyle.Top, 12));
            Controls.Add(_ogunBasligi);
            Controls.Add(_uyari);
            Controls.Add(DegerSatiri());
        }

        // ---------- Arayüz kurulumu ----------

        private static Panel Aralik(DockStyle yon, int boyut) => new() { Dock = yon, Size = Olcek.Px(boyut, boyut), BackColor = Tema.Zemin };

        /// <summary>Üstü ve altı boşluklu ince çizgi.</summary>
        private static Control AyirmaCizgisi()
        {
            var alan = new Panel { Dock = DockStyle.Top, Height = Olcek.Px(41), BackColor = Tema.Zemin, Padding = new Padding(0, Olcek.Px(20), 0, Olcek.Px(20)) };
            alan.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Tema.Cizgi });
            return alan;
        }

        private static TableLayoutPanel Tablo(DockStyle yon, int yukseklik, params float[] sutunYuzdeleri)
        {
            var tablo = new TableLayoutPanel { Dock = yon, Height = Olcek.Px(yukseklik), ColumnCount = sutunYuzdeleri.Length, RowCount = 1, BackColor = Tema.Zemin };
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            foreach (float yuzde in sutunYuzdeleri) tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, yuzde));
            return tablo;
        }

        private Control OgunSatiri()
        {
            var tablo = Tablo(DockStyle.Top, 252, 25f, 25f, 25f, 25f);
            for (int i = 0; i < _ogunler.Length; i++)
            {
                _ogunler[i].Margin = new Padding(0, 0, i == _ogunler.Length - 1 ? 0 : Olcek.Px(14), 0);
                _ogunler[i].EkleIstendi += tur => OgunEkleIstendi?.Invoke(tur);
                tablo.Controls.Add(_ogunler[i], i, 0);
            }
            return tablo;
        }

        private Control KiloBolumu()
        {
            var tablo = Tablo(DockStyle.Fill, 200, 34f, 66f);
            var sol = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin, Margin = new Padding(0, 0, Olcek.Px(28), 0) };

            var olcumEkle = Tema.Dugme("Ölçüm ekle", Color.White, Tema.Mavi);
            olcumEkle.Dock = DockStyle.Fill;
            olcumEkle.Click += (_, _) => OlcumEkleIstendi?.Invoke(this, EventArgs.Empty);
            var dugmeSatiri = new Panel { Dock = DockStyle.Top, Height = Olcek.Px(40), BackColor = Tema.Zemin };
            // Tema düğmeye kenarlık çizmediği için mavi çerçeve, düğmenin arkasındaki panelden gelir
            var cerceve = new Panel { Dock = DockStyle.Left, Width = Olcek.Px(130), BackColor = Tema.Mavi, Padding = new Padding(Olcek.Px(1)) };
            cerceve.Controls.Add(olcumEkle);
            dugmeSatiri.Controls.Add(cerceve);

            sol.Controls.Add(dugmeSatiri);
            sol.Controls.Add(Aralik(DockStyle.Top, 14));
            sol.Controls.Add(_kiloAciklama);
            sol.Controls.Add(_kilo);
            sol.Controls.Add(Tema.Etiket("Kilon", 16f, FontStyle.Bold));

            _grafik.Margin = Padding.Empty;
            tablo.Controls.Add(sol, 0, 0);
            tablo.Controls.Add(_grafik, 1, 0);
            return tablo;
        }

        private Control DegerSatiri()
        {
            var tablo = Tablo(DockStyle.Bottom, 58, 25f, 25f, 25f, 25f);
            tablo.Padding = new Padding(0, Olcek.Px(10), 0, 0);

            _formulSecici.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            foreach (var formul in AnalizServisi.Formuller)
                _formulSecici.Properties.Items.Add(formul); // IBmrHesaplayici nesneleri; ToString() formül adını verir
            _formulSecici.SelectedIndex = 0;
            _formulSecici.Dock = DockStyle.Top;
            _formulSecici.SelectedIndexChanged += (_, _) =>
            {
                // Çok biçimlilik: servis hangi formül sınıfı verilirse onunla hesaplar (bütün ekranlarda geçerli)
                HesapAyarlari.BmrHesaplayici = (IBmrHesaplayici)_formulSecici.SelectedItem;
                Yukle(Kullanici);
                VeriDegistiBildir();
            };

            tablo.Controls.Add(Deger("Kitle indeksi", _bki), 0, 0);
            tablo.Controls.Add(Deger("Günlük enerji ihtiyacı", _ihtiyac), 1, 0);
            tablo.Controls.Add(Deger("Son 7 gün ortalaman", _ortalama), 2, 0);

            // Bazal metabolizma: değerin yanında hesap formülü seçimi
            var bmr = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Tema.Zemin };
            var formulAlani = new Panel { Dock = DockStyle.Right, Width = Olcek.Px(142), BackColor = Tema.Zemin, Padding = new Padding(0, Olcek.Px(12), 0, 0) };
            formulAlani.Controls.Add(_formulSecici);
            bmr.Controls.Add(_bmr);
            bmr.Controls.Add(Tema.Etiket("Bazal", 9.5f, renk: Tema.SolukMetin));
            bmr.Controls.Add(formulAlani);
            tablo.Controls.Add(bmr, 3, 0);
            return tablo;
        }

        private static Control Deger(string ad, LabelControl deger)
        {
            var alan = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Tema.Zemin };
            alan.Controls.Add(deger);
            alan.Controls.Add(Tema.Etiket(ad, 9.5f, renk: Tema.SolukMetin));
            return alan;
        }

        // ---------- Veri ----------

        public override void TarihSec(DateTime tarih) => _gun = tarih.Date;

        protected override void VeriYukle()
        {
            if (Kullanici == null) return;

            _ogunBasligi.Text = _gun == DateTime.Today ? "Bugün yediklerin" : $"{_gun:d MMMM dddd} günü yediklerin";
            var kayitlar = _ogunServisi.Gunluk(Kullanici.Id, _gun);
            foreach (var kutu in _ogunler) kutu.Goster(kayitlar);

            var durum = _analiz.DurumGetir(Kullanici);
            var olcumler = _olcumServisi.KullaniciyaGore(Kullanici.Id); // tarihe göre artan
            var hedef = _hedefServisi.AktifHedef(Kullanici.Id);
            _grafik.Goster(olcumler, hedef);

            _uyari.Text = durum.KaloriUyarisi ?? "";
            _uyari.Visible = durum.KaloriUyarisi != null;

            _kilo.Text = durum.OlcumVar ? $"{durum.SonKilo:0.0} kg" : "-";
            _kiloAciklama.Text = durum.OlcumVar ? KiloAciklamasi(olcumler, hedef) : "Kilonu ve değişimini görmek için ilk ölçümünü ekle.";
            _bki.Text = durum.OlcumVar ? $"{durum.Bki:0.0}  {durum.BkiSinifi}" : "-";
            _ihtiyac.Text = durum.OlcumVar ? $"{durum.GunlukIhtiyac:0} kcal" : "-";
            _bmr.Text = durum.OlcumVar ? $"{durum.Bmr:0} kcal" : "-";

            // Ortalama yalnızca kayıt girilen günlerden hesaplanır
            var kaloriler = _analiz.GunlukKaloriSerisi(Kullanici.Id, DateTime.Today.AddDays(-6), DateTime.Today);
            _ortalama.Text = kaloriler.Count > 0 ? $"{kaloriler.Values.Average():0} kcal" : "Kayıt yok";
        }

        private string KiloAciklamasi(List<Olcum> olcumler, Hedef? hedef)
        {
            decimal fark = olcumler[^1].KiloKg - olcumler[0].KiloKg;
            string degisim = olcumler.Count < 2 ? "İlk ölçümün kaydedildi."
                : fark == 0 ? "Başladığından beri kilon değişmedi."
                : $"Başladığından beri {Math.Abs(fark):0.0} kg {(fark < 0 ? "verdin" : "aldın")}.";
            if (hedef == null) return degisim + " Aktif bir hedefin yok.";

            HedefIlerlemesi i = _analiz.IlerlemeHesapla(hedef);
            decimal guncel = olcumler[^1].KiloKg;
            string durum = hedef.HedefTuru == HedefTuru.KiloKoru
                    ? $"{hedef.HedefKiloKg:0.#} kg koruma hedefinde {(i.AraliktaMi ? "aralıktasın" : "aralığın dışındasın")}."
                : hedef.UlasildiMi(guncel) ? $"{hedef.HedefKiloKg:0.#} kg hedefine ulaştın!"
                : hedef.SuresiDolduMu ? "Hedefinin süresi doldu."
                : $"{hedef.HedefKiloKg:0.#} kg hedefine {Math.Abs(guncel - hedef.HedefKiloKg):0.0} kg ve {i.KalanGun} gün kaldı.";
            return $"{degisim} {durum}";
        }
    }
}
