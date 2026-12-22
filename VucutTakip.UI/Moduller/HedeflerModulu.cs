using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using VucutTakip.Business.Modeller;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>Kilo hedefleri (CRUD) ve seçili hedefin ilerleme durumu.</summary>
    public class HedeflerModulu : ModulBase
    {
        private const string IlerlemeAlani = "Ilerleme";

        private readonly HedefServisi _servis = new();
        private readonly AnalizServisi _analiz = new();

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _gorunum;

        private readonly ImageComboBoxEdit _cmbTur = new();
        private readonly SpinEdit _spnHedefKilo = new();
        private readonly DateEdit _dtBaslangic = new();
        private readonly DateEdit _dtBitis = new();
        private readonly ImageComboBoxEdit _cmbDurum = new();
        private readonly SimpleButton _btnYeni = new() { Text = "Yeni hedef" };
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton _btnSil = new() { Text = "Sil" };
        private readonly DXErrorProvider _hataGosterici = new();

        // İlerleme paneli
        private readonly ProgressBarControl _ilerlemeCubugu = new() { Dock = DockStyle.Top, Height = 28 };
        private readonly LabelControl _lblIlerleme = new();

        private readonly FormTakipcisi _takip;
        private int _duzenlenenId;
        private int _yuklenenKullaniciId;

        public override string Baslik => "Hedefler";

        public HedeflerModulu()
        {
            _gorunum = new GridView(_grid);
            _grid.MainView = _gorunum;
            _takip = new FormTakipcisi(_gorunum, SecileniFormaAktar,
                _cmbTur, _spnHedefKilo, _dtBaslangic, _dtBitis, _cmbDurum);
            GridHazirla();

            var sag = new PanelControl { Dock = DockStyle.Right, Width = 380, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            // Form üstte esnek (Fill), ilerleme paneli altta sabit yükseklikte
            sag.Controls.Add(FormHazirla());
            sag.Controls.Add(new PanelControl { Dock = DockStyle.Bottom, Height = 10, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
            sag.Controls.Add(IlerlemePaneliHazirla());

            Controls.Add(_grid);
            Controls.Add(new PanelControl { Dock = DockStyle.Right, Width = 12, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
            Controls.Add(sag);
        }

        private void GridHazirla()
        {
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsBehavior.AutoPopulateColumns = false;
            _gorunum.OptionsView.ShowGroupPanel = false;
            _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;

            var durum = Sutun(nameof(Hedef.Durum), "Durum", 100);
            durum.ColumnEdit = EnumMetin.Repo<HedefDurumu>();
            var tur = Sutun(nameof(Hedef.HedefTuru), "Hedef", 130);
            tur.ColumnEdit = EnumMetin.Repo<HedefTuru>();
            Sutun(nameof(Hedef.HedefKiloKg), "Hedef kilo (kg)", 100, "0.0");
            Sutun(nameof(Hedef.BaslangicTarihi), "Başlangıç", 100, "dd.MM.yyyy", FormatType.DateTime);
            Sutun(nameof(Hedef.BitisTarihi), "Bitiş", 100, "dd.MM.yyyy", FormatType.DateTime);

            // Hesaplanan ilerleme sütunu: hücrede yüzde çubuğu olarak gösterilir
            var ilerleme = Sutun(IlerlemeAlani, "İlerleme", 160);
            ilerleme.UnboundDataType = typeof(int);
            ilerleme.ColumnEdit = new RepositoryItemProgressBar { ShowTitle = true, PercentView = true };

            _gorunum.CustomUnboundColumnData += (_, e) =>
            {
                if (e.Column.FieldName == IlerlemeAlani && e.IsGetData && e.Row is Hedef h)
                    e.Value = (int)(_analiz.IlerlemeHesapla(h).Yuzde ?? 0);
            };

            // Aktif hedef satırını kalın göster
            _gorunum.RowStyle += (_, e) =>
            {
                if (e.RowHandle >= 0 && _gorunum.GetRow(e.RowHandle) is Hedef { AktifMi: true })
                    e.Appearance.FontStyleDelta = FontStyle.Bold;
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
            var panel = new PanelControl { Dock = DockStyle.Fill };
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            panel.Controls.Add(layout);
            panel.Controls.Add(new DugmeCubugu(_btnYeni, _btnKaydet, _btnSil) { Dock = DockStyle.Bottom, Height = 42 });

            EnumMetin.Doldur<HedefTuru>(_cmbTur.Properties);
            EnumMetin.Doldur<HedefDurumu>(_cmbDurum.Properties);
            _spnHedefKilo.Properties.MinValue = 25;
            _spnHedefKilo.Properties.MaxValue = 300;
            _spnHedefKilo.Properties.Increment = 0.5m;
            _spnHedefKilo.Properties.IsFloatValue = true;
            _spnHedefKilo.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spnHedefKilo.Properties.DisplayFormat.FormatString = "0.0";

            var grup = layout.Root.AddGroup("Hedef bilgileri");
            grup.AddItem("Hedef türü", _cmbTur);
            grup.AddItem("Hedef kilo (kg)", _spnHedefKilo);
            grup.AddItem("Başlangıç", _dtBaslangic);
            grup.AddItem("Bitiş", _dtBitis);
            grup.AddItem("Durum", _cmbDurum);

            _btnKaydet.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _btnYeni.Click += (_, _) => { if (_takip.VazgecilebilirMi()) FormuTemizle(); };
            _btnKaydet.Click += (_, _) => Kaydet();
            _btnSil.Click += (_, _) => Sil();
            return panel;
        }

        private Control IlerlemePaneliHazirla()
        {
            var panel = new PanelControl { Dock = DockStyle.Bottom, Height = 300, Padding = new Padding(14) };
            var baslik = new LabelControl { Text = "Seçili hedefin durumu", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = 28 };
            baslik.Appearance.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

            _ilerlemeCubugu.Properties.ShowTitle = true;
            _ilerlemeCubugu.Properties.PercentView = true;

            _lblIlerleme.Dock = DockStyle.Fill;
            _lblIlerleme.AutoSizeMode = LabelAutoSizeMode.None;
            _lblIlerleme.Appearance.Font = new Font("Segoe UI", 10f);
            _lblIlerleme.Appearance.TextOptions.VAlignment = VertAlignment.Top;
            _lblIlerleme.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            _lblIlerleme.Padding = new Padding(0, 10, 0, 0);

            panel.Controls.Add(_lblIlerleme);
            panel.Controls.Add(_ilerlemeCubugu);
            panel.Controls.Add(baslik);
            return panel;
        }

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
            if (_takip.DegisiklikVar) return; // yarım kalan giriş ekran değişince kaybolmasın

            int satir = _gorunum.LocateByValue(nameof(Hedef.Id), odak);
            if (satir < 0) satir = _gorunum.LocateByValue(nameof(Hedef.AktifMi), true);
            if (satir >= 0) { _gorunum.FocusedRowHandle = satir; SecileniFormaAktar(); }
            else FormuTemizle();
        }

        private void SecileniFormaAktar()
        {
            if (_gorunum.GetFocusedRow() is not Hedef h) return;
            _hataGosterici.ClearErrors();
            _duzenlenenId = h.Id;
            _cmbTur.EditValue = h.HedefTuru;
            _spnHedefKilo.Value = h.HedefKiloKg;
            _dtBaslangic.DateTime = h.BaslangicTarihi;
            _dtBitis.DateTime = h.BitisTarihi;
            _cmbDurum.EditValue = h.Durum;
            _btnSil.Enabled = true;
            IlerlemeyiGoster(h);
            _takip.Sifirla();
        }

        private void IlerlemeyiGoster(Hedef? h)
        {
            if (h == null)
            {
                _ilerlemeCubugu.Position = 0;
                _lblIlerleme.Text = "Listeden bir hedef seçin ya da yeni hedef ekleyin.";
                return;
            }

            var i = _analiz.IlerlemeHesapla(h);
            _ilerlemeCubugu.Position = (int)(i.Yuzde ?? 0);

            string Kg(decimal? d) => d.HasValue ? $"{d:0.0} kg" : "—";
            var metin = $"Başlangıç: {Kg(i.BaslangicKilo)}\nŞu an: {Kg(i.GuncelKilo)}\nHedef: {Kg(i.HedefKilo)}\n";
            if (h.HedefTuru == HedefTuru.KiloKoru && i.GuncelKilo.HasValue)
                metin += i.AraliktaMi ? $"±{HedefIlerlemesi.KorumaPayi:0} kg aralığında\n" : $"±{HedefIlerlemesi.KorumaPayi:0} kg aralığının dışında\n";
            else if (i.GuncelKilo is decimal g)
                metin += $"Kalan: {Math.Abs(g - i.HedefKilo):0.0} kg\n";
            if (h.KapanisTarihi is DateTime kapanis)
                metin += $"{EnumMetin.Ad(h.Durum)}: {kapanis:dd.MM.yyyy}\n";
            else if (i.GuncelKilo is decimal son && h.UlasildiMi(son))
                metin += "Hedefe ulaşıldı! Durumu \"Tamamlandı\" yapabilirsiniz.\n";
            else if (h.SuresiDolduMu)
                metin += "Hedefin süresi doldu. Yeni bitiş tarihi verin ya da durumunu değiştirin.\n";
            else
                metin += $"Kalan süre: {i.KalanGun} gün\n";
            if (h.AktifMi && i.GerekliHaftalikDegisim is decimal haftalik && h.HedefTuru != HedefTuru.KiloKoru
                && !(i.GuncelKilo is decimal gk && h.UlasildiMi(gk)))
                metin += $"\nHedefe zamanında ulaşmak için haftada {Math.Abs(haftalik):0.00} kg {(haftalik < 0 ? "vermeniz" : "almanız")} gerekiyor.";
            _lblIlerleme.Text = metin;
        }

        private void FormuTemizle()
        {
            _hataGosterici.ClearErrors();
            _duzenlenenId = 0;
            _cmbTur.EditValue = HedefTuru.KiloVer;
            _spnHedefKilo.Value = 70;
            _dtBaslangic.DateTime = DateTime.Today;
            _dtBitis.DateTime = DateTime.Today.AddMonths(3);
            _cmbDurum.EditValue = HedefDurumu.Aktif;
            _btnSil.Enabled = false;
            _gorunum.FocusedRowHandle = GridControl.InvalidRowHandle;
            IlerlemeyiGoster(null);
            _takip.Sifirla();
        }

        private void Kaydet()
        {
            if (Kullanici == null) return;
            _hataGosterici.ClearErrors();
            var hedef = new Hedef
            {
                Id = _duzenlenenId,
                KullaniciId = Kullanici.Id,
                HedefTuru = _cmbTur.EditValue is HedefTuru t ? t : HedefTuru.KiloKoru,
                HedefKiloKg = _spnHedefKilo.Value,
                BaslangicTarihi = _dtBaslangic.DateTime.Date,
                BitisTarihi = _dtBitis.DateTime.Date,
                Durum = _cmbDurum.EditValue is HedefDurumu d ? d : HedefDurumu.Aktif
            };

            try
            {
                if (hedef.Id == 0) _servis.Ekle(hedef);
                else _servis.Guncelle(hedef);
                _duzenlenenId = hedef.Id;
                _takip.Sifirla();
                VeriYukle();
            }
            catch (DogrulamaException ex)
            {
                BaseEdit? kontrol = ex.AlanAdi switch
                {
                    "Hedef kilo (kg)" or "Hedef kilo" => _spnHedefKilo,
                    "Bitiş Tarihi" or "Bitiş tarihi" => _dtBitis,
                    _ => null
                };
                if (kontrol != null) _hataGosterici.SetError(kontrol, ex.Message);
                Mesaj.Hata(ex);
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void Sil()
        {
            if (_gorunum.GetFocusedRow() is not Hedef h) return;
            if (h.Id != _duzenlenenId)
            {
                Mesaj.Bilgi("Silmek için önce tablodan kaydı seçin.");
                return;
            }
            if (!Mesaj.Onay("Seçili hedef silinecek. Emin misiniz?")) return;
            try
            {
                _servis.Sil(h.Id);
                _duzenlenenId = 0;
                _takip.Sifirla();
                VeriYukle();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
