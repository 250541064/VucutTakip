using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Exceptions;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>Vücut ölçümlerinin kaydı (CRUD) ve kilo değişim grafiği.</summary>
    public class OlcumlerModulu : ModulBase
    {
        private const string BkiAlani = "Bki";

        private readonly OlcumServisi _servis = new();
        private readonly HedefServisi _hedefServisi = new();

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _gorunum;
        private readonly KiloGrafigi _grafik = new();

        private readonly DateEdit _dtTarih = new();
        private readonly SpinEdit _spnKilo = new();
        private readonly SpinEdit _spnBel = new();
        private readonly SpinEdit _spnYag = new();
        private readonly SpinEdit _spnKas = new();
        private readonly MemoEdit _txtNot = new();
        private readonly SimpleButton _btnYeni = new() { Text = "Yeni ölçüm" };
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton _btnSil = new() { Text = "Sil" };
        private readonly DXErrorProvider _hataGosterici = new();

        private readonly FormTakipcisi _takip;
        private int _duzenlenenId;
        private int _yuklenenKullaniciId;

        public override string Baslik => "Ölçümler";

        public OlcumlerModulu()
        {
            _gorunum = new GridView(_grid);
            _grid.MainView = _gorunum;
            _takip = new FormTakipcisi(_gorunum, SecileniFormaAktar,
                _dtTarih, _spnKilo, _spnBel, _spnYag, _spnKas, _txtNot);
            GridHazirla();

            // Sağda tam boy form; solda üstte tablo, altta grafik
            var ayirici = new SplitContainerControl
            {
                Dock = DockStyle.Fill,
                Horizontal = false,
                SplitterPosition = Olcek.Px(240)
            };
            ayirici.Panel1.Controls.Add(_grid);
            ayirici.Panel2.Controls.Add(_grafik);

            Controls.Add(ayirici);
            Controls.Add(Bosluk(DockStyle.Right));
            Controls.Add(FormHazirla());
        }

        private void GridHazirla()
        {
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsBehavior.AutoPopulateColumns = false;
            _gorunum.OptionsView.ShowGroupPanel = false;
            _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;

            var tarih = Sutun(nameof(Olcum.Tarih), "Tarih", 100, "dd.MM.yyyy", FormatType.DateTime);
            tarih.SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
            Sutun(nameof(Olcum.KiloKg), "Kilo (kg)", 80, "0.0");

            // Veritabanında olmayan, kilo ve boydan hesaplanan sütun
            var bki = Sutun(BkiAlani, "BKİ", 70, "0.0");
            bki.UnboundDataType = typeof(decimal);

            Sutun(nameof(Olcum.BelCm), "Bel (cm)", 80, "0.0");
            Sutun(nameof(Olcum.YagOrani), "Yağ (%)", 70, "0.0");
            Sutun(nameof(Olcum.KasKutlesiKg), "Kas (kg)", 70, "0.0");
            Sutun(nameof(Olcum.Notlar), "Not", 200);

            _gorunum.CustomUnboundColumnData += (_, e) =>
            {
                if (e.Column.FieldName == BkiAlani && e.IsGetData && e.Row is Olcum o && Kullanici != null)
                    e.Value = VucutHesaplari.Bki(o.KiloKg, Kullanici.BoyCm);
            };
        }

        private GridColumn Sutun(string alan, string baslik, int genislik, string? bicim = null, FormatType tur = FormatType.Numeric)
        {
            var sutun = _gorunum.Columns.AddVisible(alan, baslik);
            sutun.Width = genislik;
            if (bicim != null)
            {
                sutun.DisplayFormat.FormatType = tur;
                sutun.DisplayFormat.FormatString = bicim;
            }
            return sutun;
        }

        private Control FormHazirla()
        {
            var panel = new PanelControl { Dock = DockStyle.Right, Width = Olcek.Px(360) };
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            panel.Controls.Add(layout);

            _dtTarih.Properties.MaxValue = DateTime.Today;
            SayiAlani(_spnKilo, 25, 300, 0.1m, zorunlu: true);
            SayiAlani(_spnBel, 40, 200, 0.5m);
            SayiAlani(_spnYag, 2, 70, 0.1m);
            SayiAlani(_spnKas, 10, 150, 0.1m);
            _txtNot.Properties.MaxLength = 500;

            var grup = layout.Root.AddGroup("Ölçüm bilgileri");
            grup.AddItem("Tarih", _dtTarih);
            grup.AddItem("Kilo (kg)", _spnKilo);
            grup.AddItem("Bel (cm)", _spnBel);
            grup.AddItem("Yağ oranı (%)", _spnYag);
            grup.AddItem("Kas kütlesi (kg)", _spnKas);
            var not = grup.AddItem("Not", _txtNot);
            not.SizeConstraintsType = SizeConstraintsType.Custom;
            not.MinSize = Olcek.Px(100, 70);
            not.MaxSize = new Size(0, Olcek.Px(70));

            var bilgi = new LabelControl
            {
                Text = "Bel, yağ ve kas alanları isteğe bağlıdır; boş bırakmak için alanı temizleyin.",
                AutoSizeMode = LabelAutoSizeMode.Vertical
            };
            layout.Root.AddItem(string.Empty, bilgi).TextVisible = false;

            DugmeSatiriEkle(layout, _btnYeni, _btnKaydet, _btnSil);
            layout.Root.AddItem(new EmptySpaceItem());

            _btnKaydet.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _btnYeni.Click += (_, _) => { if (_takip.VazgecilebilirMi()) FormuTemizle(); };
            _btnKaydet.Click += (_, _) => Kaydet();
            _btnSil.Click += (_, _) => Sil();
            return panel;
        }

        private static void SayiAlani(SpinEdit alan, decimal min, decimal max, decimal artis, bool zorunlu = false)
        {
            alan.Properties.MinValue = min;
            alan.Properties.MaxValue = max;
            alan.Properties.Increment = artis;
            alan.Properties.IsFloatValue = true;
            alan.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            alan.Properties.DisplayFormat.FormatString = "0.0";
            if (!zorunlu)
            {
                alan.Properties.AllowNullInput = DefaultBoolean.True;
                alan.Properties.NullText = "—";
            }
        }

        private static decimal? BosOlabilir(SpinEdit alan) => alan.EditValue == null ? null : alan.Value;

        protected override void VeriYukle()
        {
            if (Kullanici == null) return;
            if (_yuklenenKullaniciId != Kullanici.Id)
            {
                _yuklenenKullaniciId = Kullanici.Id;
                _duzenlenenId = 0;
                _takip.Sifirla(); // önceki kişinin yarım kalan girişi yeni kişiye taşınmasın
            }
            int odak = _duzenlenenId;
            var liste = _servis.KullaniciyaGore(Kullanici.Id);

            _grid.DataSource = liste;
            _grafik.Goster(liste, _hedefServisi.AktifHedef(Kullanici.Id));
            if (_takip.DegisiklikVar) return; // yarım kalan giriş ekran değişince kaybolmasın

            int satir = _gorunum.LocateByValue(nameof(Olcum.Id), odak);
            if (satir >= 0) _gorunum.FocusedRowHandle = satir;
            else if (liste.Count == 0) FormuTemizle();
            else _gorunum.FocusedRowHandle = 0;
            SecileniFormaAktar();
        }

        /// <summary>Boş ölçüm formunu açar.</summary>
        public void YeniKayitBaslat()
        {
            if (Kullanici != null && _takip.VazgecilebilirMi()) FormuTemizle();
        }

        private void SecileniFormaAktar()
        {
            if (_gorunum.GetFocusedRow() is not Olcum o) return;
            _hataGosterici.ClearErrors();
            _duzenlenenId = o.Id;
            _dtTarih.DateTime = o.Tarih;
            _spnKilo.Value = o.KiloKg;
            _spnBel.EditValue = o.BelCm;
            _spnYag.EditValue = o.YagOrani;
            _spnKas.EditValue = o.KasKutlesiKg;
            _txtNot.Text = o.Notlar;
            _btnSil.Enabled = true;
            _takip.Sifirla();
        }

        private void FormuTemizle()
        {
            _hataGosterici.ClearErrors();
            _duzenlenenId = 0;
            _dtTarih.DateTime = DateTime.Today;

            // Yeni ölçümde son kiloyu öneri olarak getir
            var son = Kullanici == null ? null : _servis.SonOlcum(Kullanici.Id);
            _spnKilo.Value = son?.KiloKg ?? 70;
            _spnBel.EditValue = null;
            _spnYag.EditValue = null;
            _spnKas.EditValue = null;
            _txtNot.Text = string.Empty;
            _btnSil.Enabled = false;
            _gorunum.FocusedRowHandle = GridControl.InvalidRowHandle;
            _spnKilo.Focus();
            _takip.Sifirla();
        }

        private void Kaydet()
        {
            if (Kullanici == null) return;
            _hataGosterici.ClearErrors();
            var olcum = new Olcum
            {
                Id = _duzenlenenId,
                KullaniciId = Kullanici.Id,
                Tarih = _dtTarih.DateTime.Date,
                KiloKg = _spnKilo.Value,
                BelCm = BosOlabilir(_spnBel),
                YagOrani = BosOlabilir(_spnYag),
                KasKutlesiKg = BosOlabilir(_spnKas),
                Notlar = string.IsNullOrWhiteSpace(_txtNot.Text) ? null : _txtNot.Text.Trim()
            };

            try
            {
                var ayniGun = _servis.GununOlcumu(olcum.KullaniciId, olcum.Tarih);
                if (olcum.Id == 0 && ayniGun != null)
                {
                    if (!Mesaj.Onay($"{olcum.Tarih:dd.MM.yyyy} tarihinde zaten bir ölçüm var ({ayniGun.KiloKg:0.0} kg). " +
                                    "Bu bilgilerle güncellensin mi?"))
                        return;
                    olcum.Id = ayniGun.Id;
                    // Boş bırakılan isteğe bağlı alanlar o günün kayıtlı değerlerini silmesin
                    olcum.BelCm ??= ayniGun.BelCm;
                    olcum.YagOrani ??= ayniGun.YagOrani;
                    olcum.KasKutlesiKg ??= ayniGun.KasKutlesiKg;
                    if (string.IsNullOrWhiteSpace(olcum.Notlar)) olcum.Notlar = ayniGun.Notlar;
                }

                if (olcum.Id == 0) _servis.Ekle(olcum);
                else _servis.Guncelle(olcum);
                _duzenlenenId = olcum.Id;
                _takip.Sifirla();
                VeriYukle();
                VeriDegistiBildir();
            }
            catch (DogrulamaException ex)
            {
                AlanaHataYaz(ex.AlanAdi, ex.Message);
                Mesaj.Hata(ex);
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void Sil()
        {
            if (_gorunum.GetFocusedRow() is not Olcum o) return;
            if (o.Id != _duzenlenenId)
            {
                Mesaj.Bilgi("Silmek için önce tablodan kaydı seçin.");
                return;
            }
            if (!Mesaj.Onay($"{o.Tarih:dd.MM.yyyy} tarihli ölçüm silinecek. Emin misiniz?")) return;
            try
            {
                _servis.Sil(o.Id);
                _duzenlenenId = 0;
                _takip.Sifirla();
                VeriYukle();
                VeriDegistiBildir();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void AlanaHataYaz(string alan, string mesaj)
        {
            BaseEdit? kontrol = alan switch
            {
                "Tarih" => _dtTarih,
                "Kilo (kg)" => _spnKilo,
                "Bel (cm)" => _spnBel,
                "Yağ oranı (%)" => _spnYag,
                "Kas kütlesi (kg)" => _spnKas,
                _ => null
            };
            if (kontrol != null)
            {
                _hataGosterici.SetError(kontrol, mesaj);
                kontrol.Focus();
            }
        }
    }
}
