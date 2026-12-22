namespace VucutTakip.Business.Hesaplayicilar
{
    /// <summary>Uygulama genelinde geçerli hesap tercihleri; bütün ekranlar aynı formülü kullanır.</summary>
    public static class HesapAyarlari
    {
        public static IBmrHesaplayici BmrHesaplayici { get; set; } = new MifflinStJeorHesaplayici();
    }
}
