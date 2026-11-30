using VucutTakip.Entities.Entities;

namespace VucutTakip.Business.YapayZeka
{
    /// <summary>
    /// Uygulamanın yapay zeka asistanı sözleşmesi.
    /// Arayüz bu arayüzü kullanır; farklı bir sağlayıcıya (OpenAI, Ollama vb.) geçmek için yeni bir sınıf yazmak yeterlidir.
    /// </summary>
    public interface IYapayZekaServisi
    {
        string SaglayiciAdi { get; }

        /// <summary>API anahtarı tanımlı mı?</summary>
        bool YapilandirildiMi { get; }

        /// <summary>Kullanıcının ölçüm, hedef ve beslenme verilerine bakarak kişisel öneri üretir.</summary>
        Task<string> KisiselOneriAsync(Kullanici kullanici, CancellationToken iptal = default);

        /// <summary>Sohbet asistanı: önceki mesajları hatırlayarak soruya cevap verir.</summary>
        Task<string> SorAsync(Kullanici kullanici, string soru, CancellationToken iptal = default);

        /// <summary>Sohbet geçmişini temizler.</summary>
        void SohbetiSifirla();
    }
}
