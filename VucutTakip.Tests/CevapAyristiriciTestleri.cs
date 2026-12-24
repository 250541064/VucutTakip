using VucutTakip.Business.YapayZeka;
using Xunit;

namespace VucutTakip.Tests
{
    public class CevapAyristiriciTestleri
    {
        [Fact]
        public void IstenenBicim_BasliklaraVeMiktarlaraAyrilir()
        {
            var b = CevapAyristirici.Ayristir("Proteini artır.\n\n## Köfte\n- Köfte | 5-6 adet\n- Cacık | 1 kase\n\n## Balık\n- Levrek | 200 g\n\nYoğurt da ekleyebilirsin.");

            Assert.Equal(4, b.Count);
            Assert.Null(b[0].Baslik);
            Assert.Equal("Proteini artır.", b[0].Paragraflar[0]);
            Assert.Equal("Köfte", b[1].Baslik);
            Assert.Equal(new CevapMaddesi("Köfte", "5-6 adet"), b[1].Maddeler[0]);
            Assert.Equal("Balık", b[2].Baslik);
            Assert.Null(b[3].Baslik); // listeden sonraki ipucu, Balık bölümüne girmez
            Assert.Equal("Yoğurt da ekleyebilirsin.", b[3].Paragraflar[0]);
        }

        [Fact]
        public void KalinSatir_BaslikSayilir_IsaretlerTemizlenir()
        {
            var b = CevapAyristirici.Ayristir("**Kahvaltı:**\r\n* **Yumurta** haşla\r\n---\r\n");

            Assert.Single(b);
            Assert.Equal("Kahvaltı", b[0].Baslik);
            Assert.Equal(new CevapMaddesi("Yumurta haşla", null), b[0].Maddeler[0]);
        }

        [Fact]
        public void DuzMetin_ParagrafOlarakKalir()
        {
            var b = CevapAyristirici.Ayristir("İlk satır.\nİkinci satır.");

            Assert.Single(b);
            Assert.Equal("İlk satır.", b[0].Paragraflar[0]);
            Assert.Equal("İkinci satır.", b[0].Paragraflar[1]);
        }

        [Fact]
        public void NumaraVeUzunMiktar_Kaybolmaz()
        {
            var b = CevapAyristirici.Ayristir("1. Ölçüm al\n- Yürüyüş | haftada üç gün, akşam yemeğinden sonra");

            Assert.Equal("1. Ölçüm al", b[0].Maddeler[0].Metin);
            Assert.Equal(new CevapMaddesi("Yürüyüş: haftada üç gün, akşam yemeğinden sonra", null), b[0].Maddeler[1]);
        }

        [Fact]
        public void BosCevap_BosListeVerir() => Assert.Empty(CevapAyristirici.Ayristir("  \n "));
    }
}
