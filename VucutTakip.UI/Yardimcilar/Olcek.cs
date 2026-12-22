namespace VucutTakip.UI.Yardimcilar
{
    /// <summary>
    /// Kodda verilen piksel ölçülerini Windows ekran ölçeğine (%125, %150...) uyarlar.
    /// Yazılar ölçekle büyüdüğü için sabit bırakılan panellerde içerik kesiliyordu.
    /// </summary>
    public static class Olcek
    {
        private static readonly float Oran = EkranOrani();

        public static int Px(int deger) => (int)Math.Round(deger * Oran);
        public static Size Px(int genislik, int yukseklik) => new(Px(genislik), Px(yukseklik));

        private static float EkranOrani()
        {
            using var g = Graphics.FromHwnd(IntPtr.Zero);
            return g.DpiX / 96f;
        }
    }
}
