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
    /// <summary>Kullanıcı ekleme, listeleme, güncelleme ve silme (CRUD) ekranı.</summary>
    public class KullanicilarModulu : ModulBase
    {
        private readonly KullaniciServisi _servis = new();

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _gorunum;

        private readonly TextEdit _txtAd = new();
        private readonly TextEdit _txtSoyad = new();
        private readonly DateEdit _dtDogum = new();
        private readonly ImageComboBoxEdit _cmbCinsiyet = new();
        private readonly SpinEdit _spnBoy = new();
        private readonly ImageComboBoxEdit _cmbAktivite = new();
        private readonly SimpleButton _btnYeni = new() { Text = "Yeni" };
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton _btnSil = new() { Text = "Sil" };
        private readonly DXErrorProvider _hataGosterici = new();

        private readonly FormTakipcisi _takip;
        private int _duzenlenenId; // 0 = yeni kayıt

        public override string Baslik => "Kullanıcılar";
        protected override bool KullaniciGerekli => false;

        public KullanicilarModulu()
        {
            _gorunum = new GridView(_grid);
            _grid.MainView = _gorunum;
            _takip = new FormTakipcisi(_gorunum, SecileniFormaAktar,
                _txtAd, _txtSoyad, _dtDogum, _cmbCinsiyet, _spnBoy, _cmbAktivite);
            GridHazirla();

            var formPaneli = FormHazirla();
            Controls.Add(_grid);
            Controls.Add(new PanelControl { Dock = DockStyle.Right, Width = 12, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
            Controls.Add(formPaneli);
            _takip.Sifirla(); // alan sınırları ayarlanırken oluşan değişiklikler kullanıcıya ait değil
        }

        private void GridHazirla()
        {
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsBehavior.AutoPopulateColumns = false;
            _gorunum.OptionsDetail.EnableMasterViewMode = false; // ilişkili listeleri alt tablo olarak gösterme
            _gorunum.OptionsView.ShowGroupPanel = false;
            _gorunum.OptionsView.ShowAutoFilterRow = true;
            _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
            _gorunum.OptionsFind.AlwaysVisible = true;
            _gorunum.OptionsFind.FindNullPrompt = "Kullanıcı ara...";

            Sutun(nameof(Kullanici.Ad), "Ad");
            Sutun(nameof(Kullanici.Soyad), "Soyad");
            Sutun(nameof(Kullanici.Yas), "Yaş", 60);
            var cinsiyet = Sutun(nameof(Kullanici.Cinsiyet), "Cinsiyet", 80);
            cinsiyet.ColumnEdit = EnumMetin.Repo<Cinsiyet>();
            var boy = Sutun(nameof(Kullanici.BoyCm), "Boy (cm)", 80);
            boy.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            boy.DisplayFormat.FormatString = "0.#";
            var aktivite = Sutun(nameof(Kullanici.AktiviteSeviyesi), "Aktivite seviyesi", 220);
            aktivite.ColumnEdit = EnumMetin.Repo<AktiviteSeviyesi>();
            var tarih = Sutun(nameof(Kullanici.OlusturmaTarihi), "Kayıt tarihi", 110);
            tarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            tarih.DisplayFormat.FormatString = "dd.MM.yyyy";

        }

        private GridColumn Sutun(string alan, string baslik, int genislik = 140)
        {
            var sutun = _gorunum.Columns.AddVisible(alan, baslik);
            sutun.Width = genislik;
            return sutun;
        }

        private Control FormHazirla()
        {
            var panel = new PanelControl { Dock = DockStyle.Right, Width = 360 };
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            panel.Controls.Add(layout);

            _dtDogum.Properties.MaxValue = DateTime.Today.AddYears(-Entities.Entities.Kullanici.EnKucukYas);
            _txtAd.Properties.MaxLength = _txtSoyad.Properties.MaxLength = 50;
            _dtDogum.Properties.NullValuePrompt = "gg.aa.yyyy";
            EnumMetin.Doldur<Cinsiyet>(_cmbCinsiyet.Properties);
            EnumMetin.Doldur<AktiviteSeviyesi>(_cmbAktivite.Properties);
            _spnBoy.Properties.MinValue = 100;
            _spnBoy.Properties.MaxValue = 250;
            _spnBoy.Properties.Increment = 0.5m;
            _spnBoy.Properties.IsFloatValue = true;

            var grup = layout.Root.AddGroup("Kullanıcı bilgileri");
            grup.AddItem("Ad", _txtAd);
            grup.AddItem("Soyad", _txtSoyad);
            grup.AddItem("Doğum tarihi", _dtDogum);
            grup.AddItem("Cinsiyet", _cmbCinsiyet);
            grup.AddItem("Boy (cm)", _spnBoy);
            grup.AddItem("Aktivite", _cmbAktivite);

            foreach (var btn in new[] { _btnYeni, _btnKaydet, _btnSil })
            {
                var oge = layout.Root.AddItem(string.Empty, btn);
                oge.TextVisible = false;
            }
            layout.Root.AddItem(new EmptySpaceItem());

            _btnKaydet.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _btnYeni.Click += (_, _) => { if (_takip.VazgecilebilirMi()) FormuTemizle(); };
            _btnKaydet.Click += (_, _) => Kaydet();
            _btnSil.Click += (_, _) => Sil();
            return panel;
        }

        protected override void VeriYukle()
        {
            int odak = _duzenlenenId;
            _grid.DataSource = _servis.Listele();
            _gorunum.BestFitColumns();
            if (_takip.DegisiklikVar) return; // yarım kalan giriş ekran değişince kaybolmasın

            int satir = _gorunum.LocateByValue(nameof(Kullanici.Id), odak);
            if (satir >= 0) _gorunum.FocusedRowHandle = satir;
            else if (_gorunum.RowCount == 0) FormuTemizle();
            SecileniFormaAktar();
        }

        private void SecileniFormaAktar()
        {
            if (_gorunum.GetFocusedRow() is not Kullanici k) return;
            _hataGosterici.ClearErrors();
            _duzenlenenId = k.Id;
            _txtAd.Text = k.Ad;
            _txtSoyad.Text = k.Soyad;
            _dtDogum.DateTime = k.DogumTarihi;
            _cmbCinsiyet.EditValue = k.Cinsiyet;
            _spnBoy.Value = k.BoyCm;
            _cmbAktivite.EditValue = k.AktiviteSeviyesi;
            _btnSil.Enabled = true;
            _takip.Sifirla();
        }

        private void FormuTemizle()
        {
            _hataGosterici.ClearErrors();
            _duzenlenenId = 0;
            _txtAd.Text = _txtSoyad.Text = string.Empty;
            _dtDogum.EditValue = null;
            _cmbCinsiyet.EditValue = null;
            _spnBoy.Value = 170;
            _cmbAktivite.EditValue = AktiviteSeviyesi.HafifAktif;
            _btnSil.Enabled = false;
            _txtAd.Focus();
            _takip.Sifirla();
        }

        private void Kaydet()
        {
            _hataGosterici.ClearErrors();
            var k = new Kullanici
            {
                Id = _duzenlenenId,
                Ad = _txtAd.Text,
                Soyad = _txtSoyad.Text,
                DogumTarihi = _dtDogum.EditValue == null ? DateTime.Today : _dtDogum.DateTime.Date,
                Cinsiyet = _cmbCinsiyet.EditValue is Cinsiyet c ? c : 0,
                BoyCm = _spnBoy.Value,
                AktiviteSeviyesi = _cmbAktivite.EditValue is AktiviteSeviyesi a ? a : AktiviteSeviyesi.HafifAktif
            };

            try
            {
                if (k.Id == 0) _servis.Ekle(k);
                else _servis.Guncelle(k);

                _duzenlenenId = k.Id;
                _takip.Sifirla();
                VeriYukle();
                KullanicilarDegistiBildir();
                Mesaj.Bilgi($"{k.AdSoyad} kaydedildi.");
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
            if (_gorunum.GetFocusedRow() is not Kullanici k) return;
            if (k.Id != _duzenlenenId)
            {
                Mesaj.Bilgi("Silmek için önce tablodan kaydı seçin.");
                return;
            }
            if (!Mesaj.Onay($"{k.AdSoyad} ve bu kullanıcıya ait tüm ölçüm, öğün ve hedef kayıtları silinecek. Emin misiniz?"))
                return;
            try
            {
                _servis.Sil(k.Id);
                _duzenlenenId = 0;
                _takip.Sifirla();
                VeriYukle();
                KullanicilarDegistiBildir();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        // Doğrulama hatasını ilgili alanın yanında da gösterir
        private void AlanaHataYaz(string alan, string mesaj)
        {
            BaseEdit? kontrol = alan switch
            {
                "Ad" => _txtAd,
                "Soyad" => _txtSoyad,
                "Doğum Tarihi" => _dtDogum,
                "Cinsiyet" => _cmbCinsiyet,
                "Boy (cm)" => _spnBoy,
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
