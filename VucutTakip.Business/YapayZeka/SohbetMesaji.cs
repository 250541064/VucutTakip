namespace VucutTakip.Business.YapayZeka
{
    public enum MesajRolu { Kullanici, Asistan }

    /// <summary>Sohbet geçmişindeki tek bir mesaj.</summary>
    public class SohbetMesaji
    {
        public MesajRolu Rol { get; }
        public string Metin { get; }
        public DateTime Zaman { get; } = DateTime.Now;

        public SohbetMesaji(MesajRolu rol, string metin)
        {
            Rol = rol;
            Metin = metin;
        }
    }
}
