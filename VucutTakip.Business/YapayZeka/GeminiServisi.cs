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
        private const string VarsayilanModel = "gemini-3.5-flash";
        private const int MaksimumGecmis = 20;

        // Uygulama boyunca tek HttpClient kullanılır (önerilen kullanım)
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(60) };

        private readonly string? _apiAnahtari;
        private readonly string _model;
        private readonly KullaniciBaglami _baglam = new();
        private readonly List<SohbetMesaji> _gecmis = new();

        private const string SistemTalimati =
            "Sen 'Akıllı Vücut Gelişim ve Beslenme Takip Sistemi' uygulamasının Türkçe konuşan beslenme ve " +
            "vücut gelişimi asistanısın. Kullanıcının verdiği ölçüm, hedef ve beslenme verilerine dayanarak " +
            "kısa, anlaşılır ve uygulanabilir öneriler ver. Türk mutfağından örnekler kullan. " +
            "Tıbbi teşhis koyma, ilaç önerme; sağlık sorunu belirtisi görürsen doktora danışmasını öner. " +
            "Aşırı düşük kalorili diyet önerme. Cevaplarını madde işaretleriyle ve en fazla 250 kelimeyle yaz.";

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

            var istek = new GeminiIstek
            {
                SistemTalimati = new GeminiIcerik { Parcalar = { new GeminiParca { Metin = SistemTalimati } } },
                Icerikler = icerik,
                Ayarlar = new GeminiAyar { Sicaklik = 0.7, MaksimumToken = 8192 }
            };

            using var mesaj = new HttpRequestMessage(HttpMethod.Post, $"{TemelAdres}{_model}:generateContent")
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
                throw new IslemException("Yapay zeka servisi zamanında yanıt vermedi. Tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new IslemException("Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }

            using (yanit)
            {
                string govde = await yanit.Content.ReadAsStringAsync(iptal);

                if (!yanit.IsSuccessStatusCode)
                    throw new IslemException(HataMesaji(yanit.StatusCode, govde));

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
            [JsonPropertyName("temperature")] public double Sicaklik { get; set; }
            [JsonPropertyName("maxOutputTokens")] public int MaksimumToken { get; set; }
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
