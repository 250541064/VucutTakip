using VucutTakip.Business.YapayZeka;
using Xunit;

namespace VucutTakip.Tests
{
    public class YedekliIstekTestleri
    {
        private static readonly string[] Modeller = { "hizli", "yedek" };

        [Fact]
        public async Task IlkSecenekCevapVerirse_YedekCagrilmaz()
        {
            var cagrilan = new List<string>();
            string cevap = await YedekliIstek.CalistirAsync(Modeller, (m, _) => { cagrilan.Add(m); return Task.FromResult(m); }, TimeSpan.FromSeconds(5));

            Assert.Equal("hizli", cevap);
            Assert.Single(cagrilan);
        }

        [Fact]
        public async Task GeciciHatada_BeklemedenYedegeGecilir()
        {
            string cevap = await YedekliIstek.CalistirAsync(Modeller,
                (m, _) => m == "hizli" ? Task.FromException<string>(new GeciciServisHatasi("yoğun")) : Task.FromResult(m), TimeSpan.FromSeconds(30));

            Assert.Equal("yedek", cevap);
        }

        [Fact]
        public async Task IlkSecenekGecikirse_YedekBaslarVeIlkIptalEdilir()
        {
            bool iptalEdildi = false;
            string cevap = await YedekliIstek.CalistirAsync(Modeller, async (m, iptal) =>
            {
                if (m == "yedek") return m;
                try { await Task.Delay(Timeout.Infinite, iptal); }
                catch (OperationCanceledException) { iptalEdildi = true; throw; }
                return m;
            }, TimeSpan.FromMilliseconds(50));

            await Task.Delay(100);
            Assert.Equal("yedek", cevap);
            Assert.True(iptalEdildi);
        }

        [Fact]
        public async Task HepsiGeciciHataVerirse_SonHataBildirilir()
        {
            await Assert.ThrowsAsync<GeciciServisHatasi>(() => YedekliIstek.CalistirAsync(Modeller,
                (m, _) => Task.FromException<string>(new GeciciServisHatasi(m)), TimeSpan.FromSeconds(30)));
        }

        [Fact]
        public async Task KaliciHatada_YedekDenenmez()
        {
            int sayi = 0;
            await Assert.ThrowsAsync<InvalidOperationException>(() => YedekliIstek.CalistirAsync(Modeller,
                (_, _) => { sayi++; return Task.FromException<string>(new InvalidOperationException("anahtar geçersiz")); }, TimeSpan.FromSeconds(30)));

            Assert.Equal(1, sayi);
        }
    }
}
