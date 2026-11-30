using System.Globalization;
using System.Text;
using VucutTakip.Business.Servisler;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;

namespace VucutTakip.Business.YapayZeka
{
    /// <summary>
    /// Yapay zekaya gönderilecek kullanıcı özetini veritabanındaki verilerden hazırlar.
    /// Ad-soyad gibi kimlik bilgileri gönderilmez; yalnızca öneri için gereken sayısal bilgiler gider.
    /// </summary>
    public class KullaniciBaglami
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        private readonly AnalizServisi _analiz = new();
        private readonly OlcumServisi _olcum = new();
        private readonly OgunKaydiServisi _ogun = new();
        private readonly HedefServisi _hedef = new();

        private static readonly Dictionary<HedefTuru, string> HedefAdlari = new()
        {
            [HedefTuru.KiloVer] = "kilo vermek",
            [HedefTuru.KiloKoru] = "kilosunu korumak",
            [HedefTuru.KiloAl] = "kilo almak"
        };

        public string Olustur(Kullanici k, int gunSayisi = 7)
        {
            var sb = new StringBuilder();
            sb.AppendLine("KULLANICI BİLGİLERİ");
            sb.AppendLine($"- Yaş: {k.Yas}, Cinsiyet: {(k.Cinsiyet == Cinsiyet.Erkek ? "Erkek" : "Kadın")}, Boy: {k.BoyCm.ToString(Tr)} cm");
            sb.AppendLine($"- Aktivite seviyesi: {k.AktiviteSeviyesi}");

            var durum = _analiz.DurumGetir(k);
            if (durum.OlcumVar)
            {
                sb.AppendLine($"- Son kilo: {durum.SonKilo.ToString(Tr)} kg ({durum.SonOlcumTarihi:dd.MM.yyyy})");
                sb.AppendLine($"- BKİ: {durum.Bki.ToString(Tr)} ({durum.BkiSinifi})");
                sb.AppendLine($"- BMR ({durum.BmrFormulu}): {durum.Bmr:0} kcal, günlük ihtiyaç: {durum.GunlukIhtiyac:0} kcal, hedef kalori: {durum.HedefKalori:0} kcal");
            }
            else
            {
                sb.AppendLine("- Henüz ölçüm girilmemiş.");
            }

            var hedef = _hedef.AktifHedef(k.Id);
            if (hedef != null)
                sb.AppendLine($"- Hedef: {HedefAdlari[hedef.HedefTuru]}, hedef kilo {hedef.HedefKiloKg.ToString(Tr)} kg, bitiş {hedef.BitisTarihi:dd.MM.yyyy}");

            // Kilo değişimi (son 5 ölçüm)
            var olcumler = _olcum.KullaniciyaGore(k.Id);
            if (olcumler.Count > 1)
            {
                sb.AppendLine();
                sb.AppendLine("SON ÖLÇÜMLER");
                foreach (var o in olcumler.TakeLast(5))
                {
                    sb.Append($"- {o.Tarih:dd.MM.yyyy}: {o.KiloKg.ToString(Tr)} kg");
                    if (o.BelCm.HasValue) sb.Append($", bel {o.BelCm.Value.ToString(Tr)} cm");
                    if (o.YagOrani.HasValue) sb.Append($", yağ %{o.YagOrani.Value.ToString(Tr)}");
                    sb.AppendLine();
                }
            }

            // Son günlerin beslenmesi
            var bitis = DateTime.Today;
            var baslangic = bitis.AddDays(-(gunSayisi - 1));
            var kayitlar = _ogun.TarihAraligi(k.Id, baslangic, bitis);
            sb.AppendLine();
            sb.AppendLine($"SON {gunSayisi} GÜNÜN BESLENMESİ");
            if (kayitlar.Count == 0)
            {
                sb.AppendLine("- Öğün kaydı yok.");
            }
            else
            {
                foreach (var gun in kayitlar.GroupBy(x => x.Tarih.Date))
                {
                    sb.AppendLine($"- {gun.Key:dd.MM.yyyy}: {gun.Sum(x => x.Kalori):0} kcal " +
                                  $"(P {gun.Sum(x => x.Protein):0} g, K {gun.Sum(x => x.Karbonhidrat):0} g, Y {gun.Sum(x => x.Yag):0} g) — " +
                                  string.Join(", ", gun.Select(x => $"{x.Besin?.Ad} {x.MiktarGram:0} g")));
                }
            }

            return sb.ToString();
        }
    }
}
