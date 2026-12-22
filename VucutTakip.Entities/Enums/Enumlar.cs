using System.ComponentModel.DataAnnotations;

namespace VucutTakip.Entities.Enums
{
    // Display(Name) değerleri arayüzde gösterilecek Türkçe metinlerdir.

    public enum Cinsiyet
    {
        [Display(Name = "Erkek")] Erkek = 1,
        [Display(Name = "Kadın")] Kadin = 2
    }

    /// <summary>Günlük enerji ihtiyacı hesabında kullanılan aktivite seviyesi.</summary>
    public enum AktiviteSeviyesi
    {
        [Display(Name = "Hareketsiz (masa başı)")] Hareketsiz = 1,
        [Display(Name = "Hafif aktif (haftada 1-3 gün)")] HafifAktif = 2,
        [Display(Name = "Orta aktif (haftada 3-5 gün)")] OrtaAktif = 3,
        [Display(Name = "Çok aktif (haftada 6-7 gün)")] CokAktif = 4,
        [Display(Name = "Aşırı aktif (ağır iş / günde 2 antrenman)")] AsiriAktif = 5
    }

    public enum OgunTuru
    {
        [Display(Name = "Kahvaltı")] Kahvalti = 1,
        [Display(Name = "Öğle yemeği")] OgleYemegi = 2,
        [Display(Name = "Akşam yemeği")] AksamYemegi = 3,
        [Display(Name = "Ara öğün")] AraOgun = 4
    }

    public enum HedefTuru
    {
        [Display(Name = "Kilo vermek")] KiloVer = 1,
        [Display(Name = "Kiloyu korumak")] KiloKoru = 2,
        [Display(Name = "Kilo almak")] KiloAl = 3
    }

    /// <summary>Hedefin yaşam döngüsü: aynı kullanıcının aynı anda tek Aktif hedefi olur.</summary>
    public enum HedefDurumu
    {
        [Display(Name = "Aktif")] Aktif = 1,
        [Display(Name = "Tamamlandı")] Tamamlandi = 2,
        [Display(Name = "İptal edildi")] IptalEdildi = 3
    }

    public enum BesinKategorisi
    {
        [Display(Name = "Tahıl")] Tahil = 1,
        [Display(Name = "Sebze / Meyve")] SebzeMeyve = 2,
        [Display(Name = "Et / Tavuk / Balık")] EtTavukBalik = 3,
        [Display(Name = "Süt ürünleri")] SutUrunleri = 4,
        [Display(Name = "Baklagil")] Baklagil = 5,
        [Display(Name = "Kuruyemiş")] Kuruyemis = 6,
        [Display(Name = "İçecek")] Icecek = 7,
        [Display(Name = "Diğer")] Diger = 8
    }
}
