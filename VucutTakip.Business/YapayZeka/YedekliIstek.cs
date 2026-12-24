namespace VucutTakip.Business.YapayZeka
{
    /// <summary>Sunucu yoğunluğu gibi geçici sorunlar; başka modelle yeniden denenebilir.</summary>
    public class GeciciServisHatasi : Exception
    {
        public GeciciServisHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }

    /// <summary>
    /// Aynı isteği yedekleriyle birlikte yürütür: ilk seçenek gecikirse ya da geçici hata verirse sıradaki de başlatılır,
    /// ilk gelen başarılı cevap kullanılır ve kalanlar iptal edilir. Kalıcı hatalar (ör. geçersiz anahtar) hemen bildirilir.
    /// </summary>
    public static class YedekliIstek
    {
        public static async Task<TSonuc> CalistirAsync<TSecenek, TSonuc>(
            IReadOnlyList<TSecenek> secenekler, Func<TSecenek, CancellationToken, Task<TSonuc>> istek,
            TimeSpan yedekSuresi, CancellationToken iptal = default)
        {
            using var kalanlar = CancellationTokenSource.CreateLinkedTokenSource(iptal);
            var suren = new List<Task<TSonuc>>();
            int sira = 0;
            try
            {
                suren.Add(istek(secenekler[sira++], kalanlar.Token));
                while (true)
                {
                    var bekle = sira < secenekler.Count ? Task.Delay(yedekSuresi, kalanlar.Token) : Task.Delay(Timeout.Infinite, kalanlar.Token);
                    var biten = await Task.WhenAny(suren.Cast<Task>().Append(bekle));
                    iptal.ThrowIfCancellationRequested();

                    if (biten is Task<TSonuc> cevap)
                    {
                        suren.Remove(cevap);
                        try
                        {
                            return await cevap;
                        }
                        catch (GeciciServisHatasi) when (suren.Count > 0 || sira < secenekler.Count)
                        {
                            // Diğer seçenekler sürüyor ya da sırada bekleyen var
                        }
                    }
                    if (sira < secenekler.Count) suren.Add(istek(secenekler[sira++], kalanlar.Token));
                }
            }
            finally
            {
                kalanlar.Cancel();
                // İptal edilen isteklerin hatası gözlenmiş sayılsın
                foreach (var gorev in suren) _ = gorev.ContinueWith(g => g.Exception, TaskContinuationOptions.OnlyOnFaulted);
            }
        }
    }
}
