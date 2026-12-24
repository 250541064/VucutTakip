using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using VucutTakip.Business.Exceptions;
using VucutTakip.Entities.Entities;

namespace VucutTakip.Business.YapayZeka
{
    /// <summary>
    /// Google Gemini API'yi HttpClient ile çağıran yapay zeka servisi.
    /// API anahtarı ve model adı appsettings.json dosyasındaki "Gemini" bölümünden okunur.
    /// </summary>
    public class GeminiServisi : IYapayZekaServisi
    {
        private const string TemelAdres = "https://generativelanguage.googleapis.com/v1beta/models/";
        private const string VarsayilanModel = "gemini-3.5-flash-lite";

        // Ücretsiz katmanda bir model yoğunken diğeri çalışabiliyor
        private static readonly string[] YedekModeller = { "gemini-3.5-flash-lite", "gemini-3.5-flash" };
        private static readonly TimeSpan YedekSuresi = TimeSpan.FromSeconds(10);
        private const int MaksimumGecmis = 20;

        // Uygulama boyunca tek HttpClient kullanılır (önerilen kullanım)
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };

        private readonly string? _apiAnahtari;
        private readonly string _model;
        private readonly KullaniciBaglami _baglam = new();
        private readonly List<SohbetMesaji> _gecmis = new();

        private const string SistemTalimati =
            "Sen 'Akıllı Vücut Gelişim ve Beslenme Takip Sistemi' uygulamasının Türkçe konuşan beslenme ve " +
            "vücut gelişimi asistanısın. Kullanıcının verdiği ölçüm, hedef ve beslenme verilerine dayanarak " +
            "kısa, anlaşılır ve uygulanabilir öneriler ver. Türk mutfağından örnekler kullan. " +
            "Tıbbi teşhis koyma, ilaç önerme; sağlık sorunu belirtisi görürsen doktora danışmasını öner. " +
            "Aşırı düşük kalorili diyet önerme. " +
            "Cevabı en fazla 250 kelimeyle ve şu biçimde yaz: Önce bir iki cümlelik giriş paragrafı. " +
            "Seçenek, öğün ya da adım varsa her biri için '## Kısa başlık' satırı ve altında '- ' ile başlayan kısa maddeler. " +
            "Maddede miktar varsa sonuna ' | miktar' ekle; örnek: '- Bulgur pilavı | 4-5 kaşık'. " +
            "Gerekirse en sonda başlıksız tek cümlelik bir ipucu. Selamlama, tablo, kalın yazı ve emoji kullanma.";

        public GeminiServisi()
        {
            _apiAnahtari = UygulamaBaslatici.AyarOku("Gemini:ApiKey");
            _model = UygulamaBaslatici.AyarOku("Gemini:Model") is { Length: > 0 } m ? m : VarsayilanModel;
        }

        public string SaglayiciAdi => $"Google Gemini ({_model})";

        public bool YapilandirildiMi =>
            !string.IsNullOrWhiteSpace(_apiAnahtari) && !_apiAnahtari.StartsWith("BURAYA_");

        public IReadOnlyList<SohbetMesaji> Gecmis => _gecmis.AsReadOnly();

        public async Task<string> KisiselOneriAsync(Kullanici kullanici, CancellationToken iptal = default)
        {
            string veri = _baglam.Olustur(kullanici);
            string istem = veri + "\n\nBu verilere göre kullanıcıya; (1) mevcut durumunun kısa bir " +
                           "değerlendirmesini, (2) beslenmesiyle ilgili 3-4 somut öneriyi, (3) hedefine ulaşması için " +
                           "haftalık bir eylem planını ver.";

            var icerik = new List<GeminiIcerik> { GeminiIcerik.Kullanici(istem) };
            return await GonderAsync(icerik, iptal);
        }

        public async Task<string> SorAsync(Kullanici kullanici, string soru, CancellationToken iptal = default)
        {
            if (string.IsNullOrWhiteSpace(soru))
                throw new IslemException("Lütfen bir soru yazın.");

            // İlk mesajda kullanıcı verileri bağlam olarak eklenir
            var icerik = new List<GeminiIcerik>
            {
                GeminiIcerik.Kullanici("Benim güncel verilerim şunlar:\n" + _baglam.Olustur(kullanici)),
                GeminiIcerik.Model("Teşekkürler, verilerini inceledim. Sorunu bekliyorum.")
            };
            icerik.AddRange(_gecmis.Select(m =>
                m.Rol == MesajRolu.Kullanici ? GeminiIcerik.Kullanici(m.Metin) : GeminiIcerik.Model(m.Metin)));
            icerik.Add(GeminiIcerik.Kullanici(soru.Trim()));

            string cevap = await GonderAsync(icerik, iptal);

            _gecmis.Add(new SohbetMesaji(MesajRolu.Kullanici, soru.Trim()));
            _gecmis.Add(new SohbetMesaji(MesajRolu.Asistan, cevap));
            if (_gecmis.Count > MaksimumGecmis)
                _gecmis.RemoveRange(0, _gecmis.Count - MaksimumGecmis);

            return cevap;
        }

        public void SohbetiSifirla() => _gecmis.Clear();

        private async Task<string> GonderAsync(List<GeminiIcerik> icerik, CancellationToken iptal)
        {
            if (!YapilandirildiMi)
                throw new IslemException("Gemini API anahtarı tanımlı değil. appsettings.json dosyasındaki Gemini:ApiKey alanını doldurun.");

            // Seçili model önce; gecikir ya da yoğunluk hatası verirse yedekler devreye girer, en sonda ilk model bir kez daha denenir
            var modeller = YedekModeller.Prepend(_model).Distinct().Append(_model).ToList();
            try
            {
                return await YedekliIstek.CalistirAsync(modeller, (model, durdur) => ModeleGonderAsync(model, icerik, durdur), YedekSuresi, iptal);
            }
            catch (GeciciServisHatasi ex)
            {
                throw new IslemException(ex.Message, ex);
            }
        }

        private async Task<string> ModeleGonderAsync(string model, List<GeminiIcerik> icerik, CancellationToken iptal)
        {
            var istek = new GeminiIstek
            {
                SistemTalimati = new GeminiIcerik { Parcalar = { new GeminiParca { Metin = SistemTalimati } } },
                Icerikler = icerik,
                Ayarlar = new GeminiAyar { MaksimumToken = 8192, Dusunme = DusunmeAyari(model) }
            };

            using var mesaj = new HttpRequestMessage(HttpMethod.Post, $"{TemelAdres}{model}:generateContent")
            {
                Content = JsonContent.Create(istek)
            };
            mesaj.Headers.Add("x-goog-api-key", _apiAnahtari);

            HttpResponseMessage yanit;
            try
            {
                yanit = await Http.SendAsync(mesaj, iptal);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new GeciciServisHatasi("Yapay zeka servisi zamanında yanıt vermedi. Tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new GeciciServisHatasi("Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }

            using (yanit)
            {
                string govde = await yanit.Content.ReadAsStringAsync(iptal);

                if (!yanit.IsSuccessStatusCode)
                {
                    string mesajMetni = HataMesaji(yanit.StatusCode, govde);
                    throw GeciciMi(yanit.StatusCode) ? new GeciciServisHatasi(mesajMetni) : new IslemException(mesajMetni);
                }

                try
                {
                    var sonuc = JsonSerializer.Deserialize<GeminiYanit>(govde);
                    var parcalar = sonuc?.Adaylar?.FirstOrDefault()?.Icerik?.Parcalar;
                    string metin = parcalar == null ? "" : string.Concat(parcalar.Select(p => p.Metin));

                    return string.IsNullOrWhiteSpace(metin)
                        ? throw new IslemException("Yapay zeka boş bir cevap döndürdü. Sorunuzu farklı şekilde yazmayı deneyin.")
                        : metin.Trim();
                }
                catch (JsonException ex)
                {
                    throw new IslemException("Yapay zeka cevabı okunamadı.", ex);
                }
            }
        }

        /// <summary>
        /// Beslenme sorularında uzun düşünme gerekmez; düşük düzey cevabı hızlandırır (lite modeller zaten en az düzeydedir).
        /// Ayar yalnızca Gemini 3 ailesinde geçerli, başka modele gönderilirse istek reddedilir.
        /// </summary>
        private static GeminiDusunme? DusunmeAyari(string model) => model.StartsWith("gemini-3") && !model.Contains("lite") ? new GeminiDusunme { Duzey = "LOW" } : null;

        /// <summary>Başka modelle ya da biraz sonra düzelebilecek yanıtlar (model bulunamadı, sınır doldu, sunucu yoğun).</summary>
        private static bool GeciciMi(HttpStatusCode kod) =>
            kod is HttpStatusCode.NotFound or HttpStatusCode.TooManyRequests || (int)kod >= 500;

        private static string HataMesaji(HttpStatusCode kod, string govde) => kod switch
        {
            HttpStatusCode.BadRequest when govde.Contains("API_KEY", StringComparison.OrdinalIgnoreCase)
                => "Gemini API anahtarı geçersiz. appsettings.json dosyasını kontrol edin.",
            HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized
                => "Gemini API anahtarı geçersiz ya da yetkisiz.",
            HttpStatusCode.NotFound
                => "Gemini model adı bulunamadı. appsettings.json içindeki Gemini:Model değerini kontrol edin.",
            HttpStatusCode.TooManyRequests
                => "Yapay zeka kullanım sınırına ulaşıldı. Bir dakika bekleyip tekrar deneyin.",
            HttpStatusCode.ServiceUnavailable
                => "Yapay zeka servisi şu an çok yoğun. Biraz sonra tekrar deneyin.",
            _ => $"Yapay zeka servisi hata döndürdü ({(int)kod})."
        };

        // ---- Gemini REST API veri sınıfları (JSON ↔ C#) ----
        private class GeminiIstek
        {
            [JsonPropertyName("systemInstruction")] public GeminiIcerik? SistemTalimati { get; set; }
            [JsonPropertyName("contents")] public List<GeminiIcerik> Icerikler { get; set; } = new();
            [JsonPropertyName("generationConfig")] public GeminiAyar? Ayarlar { get; set; }
        }

        private class GeminiIcerik
        {
            [JsonPropertyName("role")]
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public string? Rol { get; set; }

            [JsonPropertyName("parts")] public List<GeminiParca> Parcalar { get; set; } = new();

            public static GeminiIcerik Kullanici(string metin) => new() { Rol = "user", Parcalar = { new GeminiParca { Metin = metin } } };
            public static GeminiIcerik Model(string metin) => new() { Rol = "model", Parcalar = { new GeminiParca { Metin = metin } } };
        }

        private class GeminiParca
        {
            [JsonPropertyName("text")] public string? Metin { get; set; }
        }

        private class GeminiAyar
        {
            [JsonPropertyName("maxOutputTokens")] public int MaksimumToken { get; set; }

            [JsonPropertyName("thinkingConfig")]
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public GeminiDusunme? Dusunme { get; set; }
        }

        private class GeminiDusunme
        {
            [JsonPropertyName("thinkingLevel")] public string Duzey { get; set; } = "";
        }

        private class GeminiYanit
        {
            [JsonPropertyName("candidates")] public List<GeminiAday>? Adaylar { get; set; }
        }

        private class GeminiAday
        {
            [JsonPropertyName("content")] public GeminiIcerik? Icerik { get; set; }
        }
    }
}
