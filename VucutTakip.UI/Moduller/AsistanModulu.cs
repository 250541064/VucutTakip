using DevExpress.XtraEditors;
using VucutTakip.Business.Servisler;
using VucutTakip.Business.YapayZeka;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>
    /// Yapay zeka asistanı: açılışta hazır sorular, soru sorulunca cevap sayfası.
    /// Ekran yalnızca IYapayZekaServisi arayüzünü bilir; sağlayıcı değişse de bu sınıf değişmez.
    /// </summary>
    public class AsistanModulu : ModulBase
    {
        private record Konusma(string Soru, string HamCevap, List<CevapBolumu> Cevap);

        private const string OneriBasligi = "Kişisel öneri ve haftalık plan";
        private const string GizlilikNotu = "Ölçüm, hedef ve öğün verilerin ad-soyad olmadan yapay zekâ servisine gönderilir. Cevaplar tıbbi tavsiye değildir.";

        private static readonly int LabelPayi = Olcek.Px(3);

        private readonly IYapayZekaServisi _asistan = new GeminiServisi();
        private readonly HedefServisi _hedefServisi = new();
        private readonly AnalizServisi _analiz = new();

        // Açılış sayfası
        private readonly Panel _acilis = new() { Dock = DockStyle.Fill, BackColor = Tema.Mavi };
        private readonly BuyukYazi _selam = new(Color.White, Tema.Mavi, 54f, 40f);
        private readonly SoruKutusu _ilkSoru = new(76, 16f, Tema.Mavi);
        private readonly Label _hazirBaslik = MaviUstuYazi("Ya da bunlardan biriyle başla:", 11.5f);
        private readonly SoruSatiri _hedefSorusu = new("");
        private readonly SoruSatiri[] _satirlar;
        private readonly Label _acilisNotu = MaviUstuYazi("", 10f);

        // Cevap sayfası
        private readonly Panel _cevapSayfasi = new() { Dock = DockStyle.Fill, BackColor = Tema.Mavi, Visible = false };
        private readonly Panel _ust = new() { Dock = DockStyle.Top, BackColor = Tema.Mavi };
        private readonly BuyukYazi _soruBasligi = new(Tema.Sari, Tema.Mavi, 38f, 28f, 20f, 15f);
        private readonly YuvarlakDugme _btnYeni = new("Yeni sohbet", AsistanYazisi.Al(11f, FontStyle.Bold), Tema.Mavi, Color.White, Tema.OrtaMavi, 20);
        private readonly XtraScrollableControl _kaydirma = new() { Dock = DockStyle.Fill };
        private readonly CevapMetni _cevap = new();
        private readonly SoruKutusu _devamSorusu = new(62, 14f, Color.White, Tema.Mavi) { Dock = DockStyle.Bottom };
        private readonly YuvarlakDugme _btnOnceki = AltDugme("Önceki soru");
        private readonly YuvarlakDugme _btnSonraki = AltDugme("Sonraki soru");
        private readonly YuvarlakDugme _btnKopyala = AltDugme("Cevabı kopyala");

        private readonly System.Windows.Forms.Timer _beklemeSayaci = new() { Interval = 500 };
        private int _nokta;

        private readonly List<Konusma> _konusmalar = new();
        private int _gosterilen;
        private string _onerilenSoru = "";
        private CancellationTokenSource? _iptal;
        private int _sohbetKullaniciId;

        public override string Baslik => "Asistan";
        public override bool MaviZemin => true;

        public AsistanModulu()
        {
            Padding = new Padding(Olcek.Px(36), 0, Olcek.Px(36), 0);

            var oneriSatiri = new SoruSatiri("Kişisel öneri ve haftalık plan hazırla");
            _satirlar = new[] { _hedefSorusu, new SoruSatiri("Protein için hangi kahvaltı iyi olur?"), new SoruSatiri("Son 7 günüm nasıl geçti?"), oneriSatiri };
            foreach (var satir in _satirlar)
                satir.Click += async (_, _) =>
                {
                    if (satir == oneriSatiri) await Calistir(OneriBasligi, (k, iptal) => _asistan.KisiselOneriAsync(k, iptal));
                    else await SoruSor(satir.Text);
                };

            AcilisHazirla();
            CevapSayfasiHazirla();
            // İki sayfa tek panelde: ModulBase üst düzey kontrollerin hepsini birlikte gösterip gizliyor
            var govde = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Mavi };
            govde.Controls.Add(_acilis);
            govde.Controls.Add(_cevapSayfasi);
            Controls.Add(govde);

            _beklemeSayaci.Tick += (_, _) => BeklemeyiYaz();
        }

        // ---------- Arayüz kurulumu ----------

        private static Label MaviUstuYazi(string metin, float punto) => new()
        {
            Text = metin, Font = AsistanYazisi.Al(punto), ForeColor = Tema.MaviUstuMetin, BackColor = Tema.Mavi, AutoSize = false, UseMnemonic = false
        };

        private static YuvarlakDugme AltDugme(string metin) => new(metin, AsistanYazisi.Al(10f, FontStyle.Bold), Color.White, Tema.Mavi, yaricap: 8);

        private void AcilisHazirla()
        {
            _ilkSoru.Soruldu += async metin => await SoruSor(metin.Length > 0 ? metin : _onerilenSoru);
            _acilis.Controls.Add(_selam);
            _acilis.Controls.Add(_ilkSoru);
            _acilis.Controls.Add(_hazirBaslik);
            _acilis.Controls.AddRange(_satirlar);
            _acilis.Controls.Add(_acilisNotu);
            _acilis.Resize += (_, _) => AcilisiYerlestir();
        }

        /// <summary>Başlık, soru kutusu ve hazır soruları dikeyde ortalar; not en altta kalır.</summary>
        private void AcilisiYerlestir()
        {
            int en = _acilis.Width, notBoyu = Olcek.Px(26), satirBoyu = Olcek.Px(50);
            if (en <= 0) return;
            int selamBoyu = _selam.GerekenYukseklik(en);
            int toplam = selamBoyu + Olcek.Px(26) + _ilkSoru.Height + Olcek.Px(28) + Olcek.Px(34) + satirBoyu * _satirlar.Length;
            int bosYer = _acilis.Height - notBoyu - Olcek.Px(20) - toplam;
            int y = Math.Max(Olcek.Px(12), bosYer / 2);

            _selam.SetBounds(0, y, en, selamBoyu);
            y += selamBoyu + Olcek.Px(26);
            _ilkSoru.SetBounds(0, y, en, _ilkSoru.Height);
            y += _ilkSoru.Height + Olcek.Px(28);
            _hazirBaslik.SetBounds(-LabelPayi, y, en, Olcek.Px(34)); // Label yazıyı biraz içeriden başlatır
            y += Olcek.Px(34);
            foreach (var satir in _satirlar)
            {
                satir.SetBounds(0, y, en, satirBoyu);
                y += satirBoyu;
            }
            _acilisNotu.SetBounds(-LabelPayi, _acilis.Height - notBoyu - Olcek.Px(12), en, notBoyu);
        }

        private void CevapSayfasiHazirla()
        {
            _btnYeni.Click += (_, _) => SohbetiBaslat();
            _ust.Controls.Add(_soruBasligi);
            _ust.Controls.Add(_btnYeni);
            _ust.Resize += (_, _) => UstuYerlestir();

            var sayfa = new Kutu(Color.White, Tema.Mavi, altiDuz: true)
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(Olcek.Px(36), Olcek.Px(30), Olcek.Px(36), Olcek.Px(8))
            };

            _kaydirma.Appearance.BackColor = Color.White;
            _kaydirma.Controls.Add(_cevap);
            _kaydirma.Resize += (_, _) => _cevap.Width = Math.Max(0, _kaydirma.ClientSize.Width - Olcek.Px(18)); // kaydırma çubuğuna yer

            _devamSorusu.IpucuYaz("Bir şey daha sor");
            _devamSorusu.Soruldu += async metin => await SoruSor(metin);
            _devamSorusu.Durduruldu += (_, _) => _iptal?.Cancel();

            _btnOnceki.Click += (_, _) => KonusmayiGoster(_gosterilen - 1);
            _btnSonraki.Click += (_, _) => KonusmayiGoster(_gosterilen + 1);
            _btnKopyala.Click += (_, _) => { if (_konusmalar.Count > 0) Clipboard.SetText(_konusmalar[_gosterilen].HamCevap); };

            var altSatir = new Panel { Dock = DockStyle.Bottom, Height = Olcek.Px(40), BackColor = Color.White, Padding = new Padding(0, Olcek.Px(5), 0, Olcek.Px(3)) };
            altSatir.Controls.Add(new Label
            {
                Dock = DockStyle.Fill, Text = "Cevaplar tıbbi tavsiye değildir.", Font = AsistanYazisi.Al(9.5f),
                ForeColor = Tema.SolukMetin, TextAlign = ContentAlignment.MiddleLeft
            });
            // Sabit sütunlar: gizlenip gösterilen düğmelerde WinForms ekleme sırasını koruyamıyor
            var sirali = new[] { _btnOnceki, _btnSonraki, _btnKopyala };
            var dugmeler = new TableLayoutPanel { Dock = DockStyle.Right, ColumnCount = sirali.Length, RowCount = 1, BackColor = Color.White, Width = sirali.Sum(d => d.UygunGenislik) };
            dugmeler.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            for (int i = 0; i < sirali.Length; i++)
            {
                dugmeler.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, sirali[i].UygunGenislik));
                sirali[i].Dock = DockStyle.Fill;
                sirali[i].Margin = Padding.Empty;
                dugmeler.Controls.Add(sirali[i], i, 0);
            }
            altSatir.Controls.Add(dugmeler);

            sayfa.Controls.Add(_kaydirma);
            sayfa.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = Olcek.Px(14), BackColor = Color.White });
            sayfa.Controls.Add(_devamSorusu);
            sayfa.Controls.Add(altSatir);

            _cevapSayfasi.Controls.Add(sayfa);
            _cevapSayfasi.Controls.Add(_ust);
        }

        /// <summary>Başlık alanının yüksekliği sorunun uzunluğuna göre değişir.</summary>
        private void UstuYerlestir()
        {
            int en = _ust.Width, dugmeEni = _btnYeni.UygunGenislik, bosluk = Olcek.Px(26);
            if (en <= dugmeEni) return;
            int baslikEni = en - dugmeEni - Olcek.Px(24), boy = _soruBasligi.GerekenYukseklik(baslikEni), dugmeBoyu = Olcek.Px(40);
            int icBoy = Math.Max(boy, dugmeBoyu);

            _ust.Height = icBoy + 2 * bosluk;
            _soruBasligi.SetBounds(0, bosluk + (icBoy - boy) / 2, baslikEni, boy);
            _btnYeni.SetBounds(en - dugmeEni, bosluk + (icBoy - dugmeBoyu) / 2, dugmeEni, dugmeBoyu);
        }

        // ---------- Veri ----------

        protected override void VeriYukle()
        {
            if (Kullanici == null) return;

            HazirSorulariYaz(Kullanici);
            // Kullanıcı değişince önceki kişinin sohbeti yeni kişiye taşınmasın
            if (_sohbetKullaniciId != Kullanici.Id)
            {
                _iptal?.Cancel();
                _sohbetKullaniciId = Kullanici.Id;
                SohbetiBaslat();
            }
        }

        private void HazirSorulariYaz(Kullanici kullanici)
        {
            // Önerilen soru günün saatine, hedef sorusu kişinin aktif hedefine göre değişir
            (string selam, _onerilenSoru) = DateTime.Now.Hour switch
            {
                < 11 => ("Kahvaltıda\nne yiyelim?", "Bugün kahvaltıda ne yesem?"),
                < 16 => ("Öğlene\nne yiyelim?", "Bugün öğlen ne yesem?"),
                < 22 => ("Akşama\nne yiyelim?", "Bugün akşam ne yesem?"),
                _ => ("Yarın\nne yiyelim?", "Yarın için bana bir menü yazar mısın?")
            };
            _selam.Goster(selam);
            _ilkSoru.IpucuYaz(_onerilenSoru);

            var hedef = _hedefServisi.AktifHedef(kullanici.Id);
            _hedefSorusu.Text = hedef == null || hedef.SuresiDolduMu ? "Kendime nasıl bir hedef koymalıyım?"
                : hedef.HedefTuru == HedefTuru.KiloKoru ? "Kilomu nasıl korurum?"
                : $"{hedef.HedefKiloKg:0.#} kg hedefime {_analiz.IlerlemeHesapla(hedef).KalanGun} günde yetişir miyim?";

            _acilisNotu.Text = _asistan.YapilandirildiMi ? GizlilikNotu
                : "Asistan için ücretsiz Gemini API anahtarı gerekir (kurulum: README). Diğer ekranlar anahtar olmadan çalışır.";
            AcilisiYerlestir();
        }

        private void SohbetiBaslat()
        {
            _asistan.SohbetiSifirla();
            _konusmalar.Clear();
            _ilkSoru.MetniYaz("");
            _devamSorusu.MetniYaz("");
            SayfayiTazele();
        }

        // ---------- Sayfalar ----------

        /// <summary>Konuşma varsa sonuncusunu, yoksa açılış sayfasını gösterir.</summary>
        private void SayfayiTazele()
        {
            if (_konusmalar.Count > 0) KonusmayiGoster(_konusmalar.Count - 1);
            SayfaSec(cevap: _konusmalar.Count > 0);
        }

        private void SayfaSec(bool cevap)
        {
            _cevapSayfasi.Visible = cevap;
            _acilis.Visible = !cevap;
        }

        private void KonusmayiGoster(int sira)
        {
            _gosterilen = Math.Clamp(sira, 0, _konusmalar.Count - 1);
            var konusma = _konusmalar[_gosterilen];
            _soruBasligi.Goster(konusma.Soru);
            UstuYerlestir();
            _cevap.Goster(konusma.Cevap);
            _kaydirma.AutoScrollPosition = Point.Empty;

            _btnKopyala.Visible = true;
            _btnOnceki.Visible = _btnSonraki.Visible = _konusmalar.Count > 1;
            _btnOnceki.Enabled = _gosterilen > 0;
            _btnSonraki.Enabled = _gosterilen < _konusmalar.Count - 1;
        }

        private void BeklemeyiYaz() => _cevap.Beklet("Verilerine bakıyorum" + new string('.', _nokta++ % 4));

        private void Mesgul(bool mesgul, string soru = "")
        {
            _btnYeni.Enabled = !mesgul;
            _devamSorusu.Mesgul(mesgul);
            _beklemeSayaci.Enabled = mesgul;
            if (!mesgul) return;

            _nokta = 0;
            _soruBasligi.Goster(soru);
            UstuYerlestir();
            _btnKopyala.Visible = _btnOnceki.Visible = _btnSonraki.Visible = false;
            BeklemeyiYaz();
            SayfaSec(cevap: true);
        }

        // ---------- Soru-cevap ----------

        private async Task SoruSor(string soru)
        {
            if (_iptal != null || soru.Length == 0) return;

            int kullaniciId = _sohbetKullaniciId;
            _ilkSoru.MetniYaz("");
            _devamSorusu.MetniYaz("");
            bool tamam = await Calistir(soru, (k, iptal) => _asistan.SorAsync(k, soru, iptal));

            // Cevap alınamadıysa yazdığı soru kaybolmasın
            if (!tamam && kullaniciId == _sohbetKullaniciId) (_konusmalar.Count > 0 ? _devamSorusu : _ilkSoru).MetniYaz(soru);
        }

        /// <summary>İsteği arayüzü dondurmadan çalıştırır; hata ve iptal durumlarını tek yerde yönetir.</summary>
        private async Task<bool> Calistir(string soru, Func<Kullanici, CancellationToken, Task<string>> istek)
        {
            if (Kullanici is not { } kullanici || _iptal != null) return false;

            using var iptal = new CancellationTokenSource();
            _iptal = iptal;
            Mesgul(true, soru);
            Exception? hata = null;
            bool tamam = false;
            try
            {
                string cevap = await istek(kullanici, iptal.Token);
                iptal.Token.ThrowIfCancellationRequested();
                _konusmalar.Add(new Konusma(soru, cevap, CevapAyristirici.Ayristir(cevap)));
                tamam = true;
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { hata = ex; }

            _iptal = null;
            Mesgul(false);
            SayfayiTazele();
            if (hata != null) Mesaj.Hata(hata);
            return tamam;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _beklemeSayaci.Dispose();
            base.Dispose(disposing);
        }
    }
}
