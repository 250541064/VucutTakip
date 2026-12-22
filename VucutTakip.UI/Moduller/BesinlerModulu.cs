using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>Besin kataloğu: 100 g için kalori ve makro değerleri (CRUD).</summary>
    public class BesinlerModulu : ModulBase
    {
        private readonly BesinServisi _servis = new();

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _gorunum;

        private readonly TextEdit _txtAd = new();
        private readonly ImageComboBoxEdit _cmbKategori = new();
        private readonly SpinEdit _spnKalori = new();
        private readonly SpinEdit _spnProtein = new();
        private readonly SpinEdit _spnKarbonhidrat = new();
        private readonly SpinEdit _spnYag = new();
        private readonly SimpleButton _btnYeni = new() { Text = "Yeni besin" };
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton _btnSil = new() { Text = "Sil" };
        private readonly DXErrorProvider _hataGosterici = new();

        private readonly FormTakipcisi _takip;
        private int _duzenlenenId;

        public override string Baslik => "Besinler";
        protected override bool KullaniciGerekli => false;

        public BesinlerModulu()
        {
            _gorunum = new GridView(_grid);
            _grid.MainView = _gorunum;
            _takip = new FormTakipcisi(_gorunum, SecileniFormaAktar,
                _txtAd, _cmbKategori, _spnKalori, _spnProtein, _spnKarbonhidrat, _spnYag);
            GridHazirla();

            Controls.Add(_grid);
            Controls.Add(new PanelControl { Dock = DockStyle.Right, Width = 12, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
            Controls.Add(FormHazirla());
            _takip.Sifirla(); // alan sınırları ayarlanırken oluşan değişiklikler kullanıcıya ait değil
        }

        private void GridHazirla()
        {
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsBehavior.AutoPopulateColumns = false;
            _gorunum.OptionsDetail.EnableMasterViewMode = false; // ilişkili listeleri alt tablo olarak gösterme
            _gorunum.OptionsView.ShowGroupPanel = true;
            _gorunum.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
            _gorunum.OptionsFind.AlwaysVisible = true;
            _gorunum.OptionsFind.FindNullPrompt = "Besin ara...";

            Sutun(nameof(Besin.Ad), "Besin", 200);
            var kategori = Sutun(nameof(Besin.Kategori), "Kategori", 140);
            kategori.ColumnEdit = EnumMetin.Repo<BesinKategorisi>();
            Sutun(nameof(Besin.Kalori100g), "Kalori (kcal)", 90, "0");
            Sutun(nameof(Besin.Protein100g), "Protein (g)", 80, "0.0");
            Sutun(nameof(Besin.Karbonhidrat100g), "Karbonhidrat (g)", 100, "0.0");
            Sutun(nameof(Besin.Yag100g), "Yağ (g)", 70, "0.0");

            _gorunum.ViewCaption = "Değerler 100 gram içindir";
            _gorunum.OptionsView.ShowViewCaption = true;
        }

        private GridColumn Sutun(string alan, string baslik, int genislik, string? bicim = null)
        {
            var sutun = _gorunum.Columns.AddVisible(alan, baslik);
            sutun.Width = genislik;
            if (bicim != null)
            {
                sutun.DisplayFormat.FormatType = FormatType.Numeric;
                sutun.DisplayFormat.FormatString = bicim;
            }
            return sutun;
        }

        private Control FormHazirla()
        {
            var panel = new PanelControl { Dock = DockStyle.Right, Width = 360 };
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            panel.Controls.Add(layout);

            EnumMetin.Doldur<BesinKategorisi>(_cmbKategori.Properties);
            _txtAd.Properties.MaxLength = 100;
            SayiAlani(_spnKalori, 900, 1m, "0");
            SayiAlani(_spnProtein, 100, 0.1m, "0.0");
            SayiAlani(_spnKarbonhidrat, 100, 0.1m, "0.0");
            SayiAlani(_spnYag, 100, 0.1m, "0.0");

            var grup = layout.Root.AddGroup("Besin bilgileri (100 g için)");
            grup.AddItem("Ad", _txtAd);
            grup.AddItem("Kategori", _cmbKategori);
            grup.AddItem("Kalori (kcal)", _spnKalori);
            grup.AddItem("Protein (g)", _spnProtein);
            grup.AddItem("Karbonhidrat (g)", _spnKarbonhidrat);
            grup.AddItem("Yağ (g)", _spnYag);

            foreach (var btn in new[] { _btnYeni, _btnKaydet, _btnSil })
                layout.Root.AddItem(string.Empty, btn).TextVisible = false;
            layout.Root.AddItem(new EmptySpaceItem());

            _btnKaydet.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _btnYeni.Click += (_, _) => { if (_takip.VazgecilebilirMi()) FormuTemizle(); };
            _btnKaydet.Click += (_, _) => Kaydet();
            _btnSil.Click += (_, _) => Sil();
            return panel;
        }

        private static void SayiAlani(SpinEdit alan, decimal max, decimal artis, string bicim)
        {
            alan.Properties.MinValue = 0;
            alan.Properties.MaxValue = max;
            alan.Properties.Increment = artis;
            alan.Properties.IsFloatValue = true;
            alan.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            alan.Properties.DisplayFormat.FormatString = bicim;
        }

        protected override void VeriYukle()
        {
            int odak = _duzenlenenId;
            _grid.DataSource = _servis.Listele();
            if (_takip.DegisiklikVar) return; // yarım kalan giriş ekran değişince kaybolmasın
            int satir = _gorunum.LocateByValue(nameof(Besin.Id), odak);
            if (satir >= 0) _gorunum.FocusedRowHandle = satir;
            SecileniFormaAktar();
        }

        private void SecileniFormaAktar()
        {
            if (_gorunum.GetFocusedRow() is not Besin b) return;
            _hataGosterici.ClearErrors();
            _duzenlenenId = b.Id;
            _txtAd.Text = b.Ad;
            _cmbKategori.EditValue = b.Kategori;
            _spnKalori.Value = b.Kalori100g;
            _spnProtein.Value = b.Protein100g;
            _spnKarbonhidrat.Value = b.Karbonhidrat100g;
            _spnYag.Value = b.Yag100g;
            _btnSil.Enabled = true;
            _takip.Sifirla();
        }

        private void FormuTemizle()
        {
            _hataGosterici.ClearErrors();
            _duzenlenenId = 0;
            _txtAd.Text = string.Empty;
            _cmbKategori.EditValue = BesinKategorisi.Diger;
            _spnKalori.Value = _spnProtein.Value = _spnKarbonhidrat.Value = _spnYag.Value = 0;
            _btnSil.Enabled = false;
            _gorunum.FocusedRowHandle = GridControl.InvalidRowHandle;
            _txtAd.Focus();
            _takip.Sifirla();
        }

        private void Kaydet()
        {
            _hataGosterici.ClearErrors();
            var besin = new Besin
            {
                Id = _duzenlenenId,
                Ad = _txtAd.Text,
                Kategori = _cmbKategori.EditValue is BesinKategorisi k ? k : BesinKategorisi.Diger,
                Kalori100g = _spnKalori.Value,
                Protein100g = _spnProtein.Value,
                Karbonhidrat100g = _spnKarbonhidrat.Value,
                Yag100g = _spnYag.Value
            };

            try
            {
                if (besin.Id == 0) _servis.Ekle(besin);
                else _servis.Guncelle(besin);
                _duzenlenenId = besin.Id;
                _takip.Sifirla();
                VeriYukle();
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
            if (_gorunum.GetFocusedRow() is not Besin b) return;
            if (b.Id != _duzenlenenId)
            {
                Mesaj.Bilgi("Silmek için önce tablodan kaydı seçin.");
                return;
            }
            if (!Mesaj.Onay($"'{b.Ad}' katalogdan silinecek. Emin misiniz?")) return;
            try
            {
                _servis.Sil(b.Id);
                _duzenlenenId = 0;
                _takip.Sifirla();
                VeriYukle();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex); // öğünlerde kullanılan besin silinemez (iş kuralı)
            }
        }

        private void AlanaHataYaz(string alan, string mesaj)
        {
            BaseEdit? kontrol = alan switch
            {
                "Besin adı" => _txtAd,
                "Kalori (100 g)" => _spnKalori,
                "Protein (100 g)" => _spnProtein,
                "Karbonhidrat (100 g)" => _spnKarbonhidrat,
                "Yağ (100 g)" or "Makro besinler" => _spnYag,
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
