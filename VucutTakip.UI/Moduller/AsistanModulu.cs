using System.Text;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VucutTakip.Business.YapayZeka;
using VucutTakip.Entities.Entities;
using VucutTakip.UI.Kontroller;
using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Moduller
{
    /// <summary>
    /// Yapay zeka asistanı: kişisel öneri ve soru-cevap.
    /// Ekran yalnızca IYapayZekaServisi arayüzünü bilir; sağlayıcı değişse de bu sınıf değişmez.
    /// </summary>
    public class AsistanModulu : ModulBase
    {
        private readonly IYapayZekaServisi _asistan = new GeminiServisi();

        private readonly MemoEdit _sohbet = new() { Dock = DockStyle.Fill };
        private readonly MemoEdit _txtSoru = new() { Dock = DockStyle.Fill };
        private readonly LabelControl _lblDurum = new();
        private readonly SimpleButton _btnOneri = new() { Text = "Kişisel öneri al" };
        private readonly SimpleButton _btnGonder = new() { Text = "Gönder" };
        private readonly SimpleButton _btnIptal = new() { Text = "İptal", Enabled = false };
        private readonly SimpleButton _btnTemizle = new() { Text = "Sohbeti temizle" };

        private readonly StringBuilder _metin = new();
        private CancellationTokenSource? _iptal;
        private int _sohbetKullaniciId;

        public override string Baslik => "Yapay Zeka Asistanı";

        public AsistanModulu()
        {
            _sohbet.Properties.ReadOnly = true;
            _sohbet.Properties.ScrollBars = ScrollBars.Vertical;
            _sohbet.Properties.BorderStyle = BorderStyles.NoBorder;
            foreach (var gorunum in new[] { _sohbet.Properties.Appearance, _sohbet.Properties.AppearanceReadOnly, _sohbet.Properties.AppearanceFocused })
            {
                gorunum.Font = Tema.Yazi(11f);
                gorunum.BackColor = Tema.AcikMavi;
                gorunum.ForeColor = Tema.Metin;
            }

            _txtSoru.Properties.NullValuePrompt = "Sorunuzu yazın (ör. Bugün akşam ne yesem?). Göndermek için Enter, yeni satır için Shift+Enter.";
            _txtSoru.Properties.MaxLength = 1000;
            _txtSoru.KeyDown += async (_, e) =>
            {
                if (e.KeyCode != Keys.Enter || e.Shift) return;
                e.SuppressKeyPress = true;
                await SoruSor();
            };

            _lblDurum.Dock = DockStyle.Top;
            _lblDurum.AutoSizeMode = LabelAutoSizeMode.None;
            _lblDurum.Height = Olcek.Px(30);
            _lblDurum.Appearance.Font = Tema.Yazi(10f);
            _lblDurum.Appearance.ForeColor = Tema.SolukMetin;
            _txtSoru.Properties.Appearance.Font = Tema.Yazi(11f);

            Tema.Birincil(_btnGonder);
            foreach (var dugme in new[] { _btnOneri, _btnIptal, _btnTemizle }) Tema.Ikincil(dugme);

            var alt = new Panel { Dock = DockStyle.Bottom, Height = Olcek.Px(148), BackColor = Tema.Zemin };
            alt.Controls.Add(_txtSoru);
            alt.Controls.Add(Aralik(DockStyle.Top, 14));
            alt.Controls.Add(Aralik(DockStyle.Bottom, 10));
            alt.Controls.Add(new DugmeCubugu(_btnOneri, _btnGonder, _btnIptal, _btnTemizle) { Dock = DockStyle.Bottom, Height = Olcek.Px(40) });

            var sohbetKutusu = new Kutu { Dock = DockStyle.Fill };
            sohbetKutusu.Controls.Add(_sohbet);

            Controls.Add(sohbetKutusu);
            Controls.Add(_lblDurum);
            Controls.Add(SayfaBasligi(Baslik));
            Controls.Add(alt);

            _btnOneri.Click += async (_, _) =>
                await Calistir("Kişisel öneri istendi.", (k, iptal) => _asistan.KisiselOneriAsync(k, iptal));
            _btnGonder.Click += async (_, _) => await SoruSor();
            _btnIptal.Click += (_, _) => _iptal?.Cancel();
            _btnTemizle.Click += (_, _) => SohbetiBaslat();
        }

        protected override void VeriYukle()
        {
            if (Kullanici == null) return;

            // Kullanıcı değişince önceki kişinin sohbeti yeni kişiye taşınmasın
            if (_sohbetKullaniciId != Kullanici.Id)
            {
                _iptal?.Cancel();
                _sohbetKullaniciId = Kullanici.Id;
                SohbetiBaslat();
            }
            if (_iptal == null) DurumuGoster();
        }

        private void SohbetiBaslat()
        {
            _asistan.SohbetiSifirla();
            _metin.Clear();
            Yaz("Asistan", "Merhaba! Ölçümlerine, hedefine ve son 7 günlük öğünlerine bakarak öneri verebilir, " +
                           "beslenmeyle ilgili sorularını yanıtlayabilirim. Verdiğim bilgiler tıbbi tavsiye değildir.");
        }

        private void DurumuGoster() => _lblDurum.Text = _asistan.YapilandirildiMi
            ? $"{_asistan.SaglayiciAdi}  •  Ölçüm, hedef ve öğün verileriniz ad-soyad olmadan gönderilir."
            : "Asistan için ücretsiz Gemini API anahtarı gerekir (kurulum: README). Diğer ekranlar anahtar olmadan çalışır.";

        private async Task SoruSor()
        {
            string soru = _txtSoru.Text.Trim();
            if (_iptal != null || soru.Length == 0) return;

            if (await Calistir(soru, (k, iptal) => _asistan.SorAsync(k, soru, iptal)))
                _txtSoru.Text = string.Empty;
        }

        /// <summary>İsteği arayüzü dondurmadan çalıştırır; hata ve iptal durumlarını tek yerde yönetir.</summary>
        private async Task<bool> Calistir(string kullaniciMetni, Func<Kullanici, CancellationToken, Task<string>> istek)
        {
            if (Kullanici is not { } kullanici || _iptal != null) return false;

            using var iptal = new CancellationTokenSource();
            _iptal = iptal;
            Mesgul(true);
            try
            {
                string cevap = await istek(kullanici, iptal.Token);
                iptal.Token.ThrowIfCancellationRequested();
                Yaz("Siz", kullaniciMetni);
                Yaz("Asistan", Sadelestir(cevap));
                return true;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
                return false;
            }
            finally
            {
                _iptal = null;
                Mesgul(false);
            }
        }

        private void Mesgul(bool mesgul)
        {
            _btnOneri.Enabled = _btnGonder.Enabled = _btnTemizle.Enabled = !mesgul;
            _txtSoru.Properties.ReadOnly = mesgul;
            _btnIptal.Enabled = mesgul;
            if (mesgul) _lblDurum.Text = "Asistan yanıt hazırlıyor...";
            else DurumuGoster();
        }

        private void Yaz(string kim, string metin)
        {
            if (_metin.Length > 0) _metin.AppendLine().AppendLine();
            _metin.AppendLine($"{kim}  ({DateTime.Now:HH:mm})");
            _metin.Append(metin.ReplaceLineEndings());
            _sohbet.Text = _metin.ToString();
            _sohbet.SelectionStart = _sohbet.Text.Length;
            _sohbet.ScrollToCaret();
        }

        /// <summary>Modelin Markdown işaretlerini düz metne çevirir.</summary>
        private static string Sadelestir(string metin)
        {
            metin = Regex.Replace(metin, @"^\s*#{1,6}\s*", "", RegexOptions.Multiline);
            metin = Regex.Replace(metin, @"^(\s*)[*-]\s+", "$1• ", RegexOptions.Multiline);
            return metin.Replace("**", "");
        }
    }
}
