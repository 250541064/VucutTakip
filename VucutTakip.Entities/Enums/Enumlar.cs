namespace VucutTakip.Entities.Enums
{
    public enum Cinsiyet
    {
        Erkek = 1,
        Kadin = 2
    }

    /// <summary>Günlük enerji ihtiyacı hesabında kullanılan aktivite seviyesi.</summary>
    public enum AktiviteSeviyesi
    {
        Hareketsiz = 1,
        HafifAktif = 2,
        OrtaAktif = 3,
        CokAktif = 4,
        AsiriAktif = 5
    }

    public enum OgunTuru
    {
        Kahvalti = 1,
        OgleYemegi = 2,
        AksamYemegi = 3,
        AraOgun = 4
    }

    public enum HedefTuru
    {
        KiloVer = 1,
        KiloKoru = 2,
        KiloAl = 3
    }

    public enum BesinKategorisi
    {
        Tahil = 1,
        SebzeMeyve = 2,
        EtTavukBalik = 3,
        SutUrunleri = 4,
        Baklagil = 5,
        Kuruyemis = 6,
        Icecek = 7,
        Diger = 8
    }
}
