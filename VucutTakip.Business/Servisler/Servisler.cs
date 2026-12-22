using VucutTakip.Business.Exceptions;
using VucutTakip.DataAccess.Repositories;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Business.Servisler
{
    public class KullaniciServisi : ServisBase<Kullanici>
    {
        public KullaniciServisi() : base(new KullaniciRepository()) { }
    }

    public class OlcumServisi : ServisBase<Olcum>
    {
        private readonly OlcumRepository _repo;

        public OlcumServisi() : this(new OlcumRepository()) { }
        private OlcumServisi(OlcumRepository repo) : base(repo) { _repo = repo; }

        public List<Olcum> KullaniciyaGore(int kullaniciId) => Calistir(() => _repo.KullaniciyaGore(kullaniciId));

        public Olcum? SonOlcum(int kullaniciId) => Calistir(() => _repo.SonOlcum(kullaniciId));
    }

    public class BesinServisi : ServisBase<Besin>
    {
        private readonly BesinRepository _repo;

        public BesinServisi() : this(new BesinRepository()) { }
        private BesinServisi(BesinRepository repo) : base(repo) { _repo = repo; }

        protected override void EkKontrol(Besin varlik, bool yeniKayit)
        {
            varlik.Ad = varlik.Ad.Trim();
            if (Calistir(() => _repo.AdVarMi(varlik.Ad, yeniKayit ? 0 : varlik.Id)))
                throw new DogrulamaException("Besin adı", $"'{varlik.Ad}' adında bir besin zaten var.");
        }

        protected override void SilmeKontrol(int id)
        {
            if (Calistir(() => _repo.KullanimdaMi(id)))
                throw new IslemException("Bu besin öğün kayıtlarında kullanıldığı için silinemez.");
        }
    }

    public class OgunKaydiServisi : ServisBase<OgunKaydi>
    {
        private readonly OgunKaydiRepository _repo;

        public OgunKaydiServisi() : this(new OgunKaydiRepository()) { }
        private OgunKaydiServisi(OgunKaydiRepository repo) : base(repo) { _repo = repo; }

        public List<OgunKaydi> Gunluk(int kullaniciId, DateTime tarih) =>
            Calistir(() => _repo.TarihAraligi(kullaniciId, tarih, tarih));

        public List<OgunKaydi> TarihAraligi(int kullaniciId, DateTime baslangic, DateTime bitis)
        {
            if (bitis < baslangic)
                throw new DogrulamaException("Tarih aralığı", "Bitiş tarihi başlangıçtan önce olamaz.");
            return Calistir(() => _repo.TarihAraligi(kullaniciId, baslangic, bitis));
        }
    }

    public class HedefServisi : ServisBase<Hedef>
    {
        /// <summary>Sağlıklı kabul edilen en yüksek haftalık kilo değişimi (kg).</summary>
        public const decimal MaksimumHaftalikDegisim = 1.0m;

        private readonly HedefRepository _repo;
        private readonly OlcumRepository _olcumRepo = new();

        public HedefServisi() : this(new HedefRepository()) { }
        private HedefServisi(HedefRepository repo) : base(repo) { _repo = repo; }

        public List<Hedef> KullaniciyaGore(int kullaniciId) =>
            Calistir(() => _repo.Filtrele(h => h.KullaniciId == kullaniciId)
                                .OrderByDescending(h => h.BaslangicTarihi).ToList());

        public Hedef? AktifHedef(int kullaniciId) => Calistir(() => _repo.AktifHedef(kullaniciId));

        protected override void EkKontrol(Hedef varlik, bool yeniKayit)
        {
            var son = Calistir(() => _olcumRepo.SonOlcum(varlik.KullaniciId));
            if (son == null)
                throw new DogrulamaException("Hedef kilo", "Hedef belirlemeden önce en az bir ölçüm ekleyin.");

            // Yön kontrolü: hedef türü ile hedef kilo birbiriyle tutarlı olmalı
            if (varlik.HedefTuru == HedefTuru.KiloVer && varlik.HedefKiloKg >= son.KiloKg)
                throw new DogrulamaException("Hedef kilo",
                    $"Kilo verme hedefinde hedef kilo, son ölçümdeki kilonuzdan ({son.KiloKg:0.0} kg) düşük olmalıdır.");
            if (varlik.HedefTuru == HedefTuru.KiloAl && varlik.HedefKiloKg <= son.KiloKg)
                throw new DogrulamaException("Hedef kilo",
                    $"Kilo alma hedefinde hedef kilo, son ölçümdeki kilonuzdan ({son.KiloKg:0.0} kg) yüksek olmalıdır.");

            // Sağlıklı hız kontrolü (yalnızca aktif ve henüz bitmemiş hedefler için)
            if (varlik.AktifMi && varlik.BitisTarihi > DateTime.Today && varlik.HedefTuru != HedefTuru.KiloKoru)
            {
                decimal hafta = (decimal)(varlik.BitisTarihi - DateTime.Today).TotalDays / 7m;
                decimal haftalik = Math.Abs(varlik.HedefKiloKg - son.KiloKg) / Math.Max(hafta, 0.1m);
                if (haftalik > MaksimumHaftalikDegisim)
                    throw new DogrulamaException("Bitiş tarihi",
                        $"Bu hedef haftada yaklaşık {haftalik:0.0} kg değişim gerektiriyor. Sağlıklı sınır haftada en fazla " +
                        $"{MaksimumHaftalikDegisim:0.0} kg'dır; bitiş tarihini ileri alın veya hedef kiloyu değiştirin.");
            }
        }

        // Aynı anda tek aktif hedef olsun
        protected override void EklemeSonrasi(Hedef varlik)
        {
            if (varlik.AktifMi)
                Calistir(() => _repo.DigerleriniPasifYap(varlik.KullaniciId, varlik.Id));
        }
    }
}
