using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>Günlük öğün kayıtları: hangi öğünde hangi besinden kaç gram yenildi, günün kalori ve makro özeti.</summary>
    public class OgunlerModulu : ModulBase
    {
        private readonly OgunKaydiServisi _servis = new();
        private readonly BesinServisi _besinServisi = new();
        private readonly AnalizServisi _analiz = new();

        private readonly DateEdit _dtGun = new();
        private readonly LabelControl _lblOzet = new();
        private readonly ProgressBarControl _kaloriCubugu = new();

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _gorunum;
        private readonly ChartControl _pasta = new() { Dock = DockStyle.Fill };

        private readonly ImageComboBoxEdit _cmbOgun = new();
        private readonly SearchLookUpEdit _besinSecici = new();
        private readonly SpinEdit _spnMiktar = new();
        private readonly LabelControl _lblOnizleme = new();
        private readonly SimpleButton _btnYeni = new() { Text = "Yeni kayıt" };
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton _btnSil = new() { Text = "Sil" };
        private readonly DXErrorProvider _hataGosterici = new();

        private List<Besin> _besinler = new();
        private readonly FormTakipcisi _takip;
        private int _duzenlenenId;
        private int _yuklenenKullaniciId;

        public override string Baslik => "Öğünler";

        private DateTime SeciliGun => _dtGun.DateTime.Date;

        public OgunlerModulu()
        {
            _gorunum = new GridView(_grid);
            _grid.MainView = _gorunum;
            _takip = new FormTakipcisi(_gorunum, SecileniFormaAktar,
                _cmbOgun, _besinSecici, _spnMiktar);
            GridHazirla();
            PastaHazirla();

            var pastaAlani = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin };
            pastaAlani.Controls.Add(_pasta);
            pastaAlani.Controls.Add(Tema.Etiket("Kalori kaynağı", 13f, FontStyle.Bold));

            Controls.Add(_grid);
            Controls.Add(UstCubukHazirla());
            Controls.Add(Aralik(DockStyle.Right, 28));
            Controls.Add(SagSutun(FormHazirla(), pastaAlani));
        }

        // ---------- Arayüz kurulumu ----------

        private Control UstCubukHazirla()
        {
            var ust = new Panel { Dock = DockStyle.Top, Height = Olcek.Px(112), BackColor = Tema.Zemin };
            var baslik = Tema.Etiket(Baslik, 16f, FontStyle.Bold);
            baslik.Dock = DockStyle.None;
            baslik.AutoSizeMode = LabelAutoSizeMode.None;
            baslik.SetBounds(0, 0, Olcek.Px(130), Olcek.Px(34));

            _dtGun.Properties.AutoHeight = false;
            _dtGun.Properties.MaxValue = DateTime.Today;
            _dtGun.DateTime = DateTime.Today;
            var btnGeri = new SimpleButton { Text = "◀", AccessibleName = "Önceki gün" };
            var btnIleri = new SimpleButton { Text = "▶", AccessibleName = "Sonraki gün" };
            var btnBugun = new SimpleButton { Text = "Bugün" };
            int x = Olcek.Px(136);
            foreach (var (kontrol, genislik) in new (Control, int)[] { (btnGeri, 36), (_dtGun, 130), (btnIleri, 36), (btnBugun, 76) })
            {
                kontrol.SetBounds(x, 0, Olcek.Px(genislik), Olcek.Px(32));
                x = kontrol.Right + Olcek.Px(6);
                if (kontrol is SimpleButton dugme) Tema.Ikincil(dugme);
            }

            btnGeri.Click += (_, _) => _dtGun.DateTime = SeciliGun.AddDays(-1);
            btnIleri.Click += (_, _) => { if (SeciliGun < DateTime.Today) _dtGun.DateTime = SeciliGun.AddDays(1); };
            btnBugun.Click += (_, _) => _dtGun.DateTime = DateTime.Today;
            _dtGun.EditValueChanged += (_, _) => { _duzenlenenId = 0; _takip.Sifirla(); Yukle(Kullanici); TarihSecildiBildir(SeciliGun); };

            _lblOzet.Location = new Point(0, Olcek.Px(44));
            _lblOzet.Appearance.Font = Tema.Yazi(10.5f);
            _lblOzet.Appearance.ForeColor = Tema.SolukMetin;

            _kaloriCubugu.Location = new Point(0, Olcek.Px(72));
            _kaloriCubugu.Height = Olcek.Px(24);
            _kaloriCubugu.Properties.ShowTitle = true;
            _kaloriCubugu.Properties.PercentView = true;
            ust.Resize += (_, _) => _kaloriCubugu.Width = ust.ClientSize.Width;

            ust.Controls.AddRange(new Control[] { baslik, btnGeri, _dtGun, btnIleri, btnBugun, _lblOzet, _kaloriCubugu });
            return ust;
        }

        private void GridHazirla()
        {
            Tema.TabloBicimle(_gorunum);
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsBehavior.AutoPopulateColumns = false;
            _gorunum.OptionsView.ShowGroupPanel = false;
            _gorunum.OptionsView.ShowFooter = true;
            _gorunum.OptionsBehavior.AutoExpandAllGroups = true;

            var ogun = Sutun(nameof(OgunKaydi.OgunTuru), "Öğün", 110);
            ogun.ColumnEdit = EnumMetin.Repo<OgunTuru>();
            ogun.GroupIndex = 0; // öğünlere göre gruplu liste
            ogun.SortMode = DevExpress.XtraGrid.ColumnSortMode.Value; // Kahvaltı → Öğle → Akşam → Ara öğün
            Sutun("Besin.Ad", "Besin", 150);
            Sutun(nameof(OgunKaydi.MiktarGram), "Miktar (g)", 90, "0");
            var kalori = Sutun(nameof(OgunKaydi.Kalori), "Kalori (kcal)", 105, "0");
            var protein = Sutun(nameof(OgunKaydi.Protein), "Protein (g)", 95, "0.0");
            var kh = Sutun(nameof(OgunKaydi.Karbonhidrat), "Karbonhidrat (g)", 130, "0.0");
            var yag = Sutun(nameof(OgunKaydi.Yag), "Yağ (g)", 70, "0.0");

            // Alt satırda günlük toplamlar, grup satırlarında öğün toplamı
            kalori.Summary.Add(SummaryItemType.Sum, nameof(OgunKaydi.Kalori), "{0:0} kcal");
            protein.Summary.Add(SummaryItemType.Sum, nameof(OgunKaydi.Protein), "{0:0.0} g");
            kh.Summary.Add(SummaryItemType.Sum, nameof(OgunKaydi.Karbonhidrat), "{0:0.0} g");
            yag.Summary.Add(SummaryItemType.Sum, nameof(OgunKaydi.Yag), "{0:0.0} g");
            _gorunum.GroupSummary.Add(new GridGroupSummaryItem(SummaryItemType.Sum, nameof(OgunKaydi.Kalori), null, "— {0:0} kcal"));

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

        private void PastaHazirla()
        {
            _pasta.BackColor = Tema.Zemin;
            _pasta.BorderOptions.Visibility = DefaultBoolean.False;
            _pasta.Legend.Border.Visibility = DefaultBoolean.False;
            _pasta.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            _pasta.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            _pasta.Legend.Direction = LegendDirection.LeftToRight;

            var seri = new Series("Makrolar", ViewType.Pie);
            seri.LabelsVisibility = DefaultBoolean.True;
            seri.Label.TextPattern = "{VP:P0}";
            seri.LegendTextPattern = "{A}";
            _pasta.Series.Add(seri);
        }

        private Control FormHazirla()
        {
            EnumMetin.Doldur<OgunTuru>(_cmbOgun.Properties);

            _besinSecici.Properties.DisplayMember = nameof(Besin.Ad);
            _besinSecici.Properties.ValueMember = nameof(Besin.Id);
            _besinSecici.Properties.NullText = "Besin seçin veya arayın...";
            _besinSecici.Properties.PopupFormSize = new Size(420, 320);
            var secimGorunumu = _besinSecici.Properties.View;
            secimGorunumu.OptionsView.ShowColumnHeaders = true;
            secimGorunumu.Columns.AddVisible(nameof(Besin.Ad), "Besin").Width = 220;
            var kcal = secimGorunumu.Columns.AddVisible(nameof(Besin.Kalori100g), "kcal / 100 g");
            kcal.DisplayFormat.FormatType = FormatType.Numeric;
            kcal.DisplayFormat.FormatString = "0";

            _spnMiktar.Properties.MinValue = 1;
            _spnMiktar.Properties.MaxValue = 3000;
            _spnMiktar.Properties.Increment = 10;
            _spnMiktar.Properties.IsFloatValue = true;
            _spnMiktar.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spnMiktar.Properties.DisplayFormat.FormatString = "0";

            _lblOnizleme.Appearance.Font = Tema.Yazi(10f, FontStyle.Bold);
            _lblOnizleme.Appearance.ForeColor = Tema.Metin;
            _lblOnizleme.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            _besinSecici.EditValueChanged += (_, _) => OnizlemeGuncelle();
            _spnMiktar.EditValueChanged += (_, _) => OnizlemeGuncelle();

            var form = new FormKutusu("Öğün kaydı");
            form.Alan("Öğün", _cmbOgun);
            form.Alan("Besin", _besinSecici);
            form.Alan("Miktar (g)", _spnMiktar);
            _lblOnizleme.AutoSizeMode = LabelAutoSizeMode.None;
            _lblOnizleme.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            form.Alan("Hesaplanan", _lblOnizleme, 40);
            form.Dugmeler(_btnYeni, _btnKaydet, _btnSil);

            _btnYeni.Click += (_, _) => { if (_takip.VazgecilebilirMi()) FormuTemizle(); };
            _btnKaydet.Click += (_, _) => Kaydet();
            _btnSil.Click += (_, _) => Sil();
            return form;
        }

        // ---------- Veri ----------

        protected override void VeriYukle()
        {
            if (Kullanici == null) return;
            if (_yuklenenKullaniciId != Kullanici.Id)
            {
                _yuklenenKullaniciId = Kullanici.Id;
                _duzenlenenId = 0;
                _takip.Sifirla(); // önceki kişinin yarım kalan girişi yeni kişiye taşınmasın
            }

            _besinler = _besinServisi.Listele();
            _besinSecici.Properties.DataSource = _besinler;

            int odak = _duzenlenenId;
            var kayitlar = _servis.Gunluk(Kullanici.Id, SeciliGun);
            _grid.DataSource = kayitlar;
            _gorunum.ExpandAllGroups();

            OzetiGuncelle(kayitlar);
            if (_takip.DegisiklikVar) return; // yarım kalan giriş ekran değişince kaybolmasın

            int satir = _gorunum.LocateByValue(nameof(OgunKaydi.Id), odak);
            if (satir >= 0) { _gorunum.FocusedRowHandle = satir; SecileniFormaAktar(); }
            else FormuTemizle();
        }

        public override void TarihSec(DateTime tarih)
        {
            if (SeciliGun != tarih.Date) _dtGun.DateTime = tarih.Date;
        }

        /// <summary>Boş öğün formunu açar; öğün verilirse seçili gelir.</summary>
        public void YeniKayitBaslat(OgunTuru? tur)
        {
            if (Kullanici == null || !_takip.VazgecilebilirMi()) return;
            FormuTemizle();
            if (tur != null) _cmbOgun.EditValue = tur.Value;
            _takip.Sifirla();
            _besinSecici.Focus();
        }

        private void OzetiGuncelle(List<OgunKaydi> kayitlar)
        {
            var ozet = _analiz.GunlukOzet(Kullanici!, SeciliGun);

            string gun = SeciliGun == DateTime.Today ? "Bugün" : SeciliGun.ToString("dd MMMM yyyy, dddd");
            if (ozet.HedefKalori > 0)
            {
                _lblOzet.Text = ozet.KalanKalori >= 0
                    ? $"{gun}: {ozet.ToplamKalori:0} / {ozet.HedefKalori:0} kcal  •  {ozet.KalanKalori:0} kcal hakkınız kaldı"
                    : $"{gun}: {ozet.ToplamKalori:0} / {ozet.HedefKalori:0} kcal  •  hedef {-ozet.KalanKalori:0} kcal aşıldı";
                _kaloriCubugu.Properties.Maximum = (int)ozet.HedefKalori;
                _kaloriCubugu.Position = (int)Math.Min(ozet.ToplamKalori, ozet.HedefKalori);
            }
            else
            {
                _lblOzet.Text = $"{gun}: {ozet.ToplamKalori:0} kcal  •  hedef için önce ölçüm ekleyin";
                _kaloriCubugu.Position = 0;
            }

            // Pasta grafik: makroların kaloriye katkısı (protein ve karbonhidrat 4, yağ 9 kcal/g)
            var seri = _pasta.Series[0];
            seri.Points.Clear();
            if (kayitlar.Count > 0)
            {
                seri.Points.Add(new SeriesPoint("Protein", (double)(ozet.Protein * 4)) { Color = Tema.Mavi });
                seri.Points.Add(new SeriesPoint("Karbonhidrat", (double)(ozet.Karbonhidrat * 4)) { Color = Tema.Sari });
                seri.Points.Add(new SeriesPoint("Yağ", (double)(ozet.Yag * 9)) { Color = Tema.OrtaMavi });
            }
        }

        private void OnizlemeGuncelle()
        {
            var besin = _besinler.FirstOrDefault(b => b.Id == (_besinSecici.EditValue as int? ?? 0));
            if (besin == null) { _lblOnizleme.Text = "—"; return; }
            var onizleme = new OgunKaydi { MiktarGram = _spnMiktar.Value };
            onizleme.DegerleriAl(besin);

            // Düzenlenen öğünün besini değişmediyse kayıt anındaki değerler geçerlidir
            var kayit = (_grid.DataSource as List<OgunKaydi>)?.FirstOrDefault(o => o.Id == _duzenlenenId);
            if (kayit != null && kayit.BesinId == besin.Id)
                (onizleme.Kalori100g, onizleme.Protein100g, onizleme.Karbonhidrat100g, onizleme.Yag100g) =
                    (kayit.Kalori100g, kayit.Protein100g, kayit.Karbonhidrat100g, kayit.Yag100g);

            _lblOnizleme.Text = $"{onizleme.Kalori:0} kcal  (P {onizleme.Protein:0.0} / K {onizleme.Karbonhidrat:0.0} / Y {onizleme.Yag:0.0} g)";
        }

        private void SecileniFormaAktar()
        {
            if (_gorunum.GetFocusedRow() is not OgunKaydi o) return;
            _hataGosterici.ClearErrors();
            _duzenlenenId = o.Id;
            _cmbOgun.EditValue = o.OgunTuru;
            _besinSecici.EditValue = o.BesinId;
            _spnMiktar.Value = o.MiktarGram;
            OnizlemeGuncelle();
            _btnSil.Enabled = true;
            _takip.Sifirla();
        }

        private void FormuTemizle()
        {
            _hataGosterici.ClearErrors();
            _duzenlenenId = 0;
            _cmbOgun.EditValue = TahminiOgun();
            _besinSecici.EditValue = null;
            _spnMiktar.Value = 100;
            _btnSil.Enabled = false;
            _gorunum.FocusedRowHandle = GridControl.InvalidRowHandle;
            _takip.Sifirla();
        }

        // Saate göre öğün önerisi (bugün için)
        private OgunTuru TahminiOgun()
        {
            if (SeciliGun != DateTime.Today) return OgunTuru.Kahvalti;
            int saat = DateTime.Now.Hour;
            return saat < 11 ? OgunTuru.Kahvalti : saat < 16 ? OgunTuru.OgleYemegi : saat < 21 ? OgunTuru.AksamYemegi : OgunTuru.AraOgun;
        }

        private void Kaydet()
        {
            if (Kullanici == null) return;
            _hataGosterici.ClearErrors();
            var kayit = new OgunKaydi
            {
                Id = _duzenlenenId,
                KullaniciId = Kullanici.Id,
                Tarih = SeciliGun,
                OgunTuru = _cmbOgun.EditValue is OgunTuru t ? t : OgunTuru.AraOgun,
                BesinId = _besinSecici.EditValue as int? ?? 0,
                MiktarGram = _spnMiktar.Value
            };

            try
            {
                if (kayit.Id == 0) _servis.Ekle(kayit);
                else _servis.Guncelle(kayit);
                _duzenlenenId = 0; // kayıttan sonra yeni girişe hazır ol
                _takip.Sifirla();
                VeriYukle();
                VeriDegistiBildir();
            }
            catch (DogrulamaException ex)
            {
                BaseEdit? kontrol = ex.AlanAdi switch
                {
                    "Besin" => _besinSecici,
                    "Miktar (g)" => _spnMiktar,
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
            if (_gorunum.GetFocusedRow() is not OgunKaydi o) return;
            if (o.Id != _duzenlenenId)
            {
                Mesaj.Bilgi("Silmek için önce tablodan kaydı seçin.");
                return;
            }
            if (!Mesaj.Onay($"{o.Besin?.Ad} ({o.MiktarGram:0} g) kaydı silinecek. Emin misiniz?")) return;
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
    }
}
