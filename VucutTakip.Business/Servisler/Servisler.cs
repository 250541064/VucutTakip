using VucutTakip.Business.Exceptions;
using VucutTakip.Business.Hesaplayicilar;
using VucutTakip.DataAccess.Repositories;
using VucutTakip.Entities.Entities;
using VucutTakip.Entities.Enums;
using VucutTakip.Entities.Exceptions;

namespace VucutTakip.Business.Servisler
{
    // Her servis repository'sini dışarıdan alabilir (testlerde sahte repository verilir);
    // verilmezse gerçek veritabanını kullanır.

    public class KullaniciServisi : ServisBase<Kullanici>
    {
        public KullaniciServisi(IRepository<Kullanici>? repo = null) : base(repo ?? new KullaniciRepository()) { }
    }

    public class OlcumServisi : ServisBase<Olcum>
    {
        private readonly IOlcumRepository _repo;

        public OlcumServisi() : this(new OlcumRepository()) { }
        public OlcumServisi(IOlcumRepository repo) : base(repo) { _repo = repo; }

        public List<Olcum> KullaniciyaGore(int kullaniciId) => Calistir(() => _repo.KullaniciyaGore(kullaniciId));

        public Olcum? SonOlcum(int kullaniciId) => Calistir(() => _repo.SonOlcum(kullaniciId));

        public Olcum? GununOlcumu(int kullaniciId, DateTime tarih) =>
            Calistir(() => _repo.GununOlcumu(kullaniciId, tarih));

        protected override void EkKontrol(Olcum varlik, bool yeniKayit)
        {
            varlik.Tarih = varlik.Tarih.Date;
            var ayniGun = GununOlcumu(varlik.KullaniciId, varlik.Tarih);
            if (ayniGun != null && ayniGun.Id != varlik.Id)
                throw new DogrulamaException("Tarih",
                    $"{varlik.Tarih:dd.MM.yyyy} tarihinde zaten bir ölçüm var. Bir günde tek ölçüm tutulur.");
        }
    }

    public class BesinServisi : ServisBase<Besin>
    {
        private readonly IBesinRepository _repo;

        public BesinServisi() : this(new BesinRepository()) { }
        public BesinServisi(IBesinRepository repo) : base(repo) { _repo = repo; }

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
        private readonly IOgunKaydiRepository _repo;
        private readonly IRepository<Besin> _besinRepo;

        public OgunKaydiServisi() : this(new OgunKaydiRepository(), new BesinRepository()) { }
        public OgunKaydiServisi(IOgunKaydiRepository repo, IRepository<Besin> besinRepo) : base(repo)
        {
            _repo = repo;
            _besinRepo = besinRepo;
        }

        public List<OgunKaydi> Gunluk(int kullaniciId, DateTime tarih) =>
            Calistir(() => _repo.TarihAraligi(kullaniciId, tarih, tarih));

        public List<OgunKaydi> TarihAraligi(int kullaniciId, DateTime baslangic, DateTime bitis)
        {
            if (bitis < baslangic)
                throw new DogrulamaException("Tarih aralığı", "Bitiş tarihi başlangıçtan önce olamaz.");
            return Calistir(() => _repo.TarihAraligi(kullaniciId, baslangic, bitis));
        }

        // Besinin değerleri kayıt anında öğüne kopyalanır; yalnızca besin değişirse yenilenir
        protected override void EkKontrol(OgunKaydi varlik, bool yeniKayit)
        {
            var eski = yeniKayit ? null : Getir(varlik.Id);
            if (eski != null && eski.BesinId == varlik.BesinId)
            {
                varlik.Kalori100g = eski.Kalori100g;
                varlik.Protein100g = eski.Protein100g;
                varlik.Karbonhidrat100g = eski.Karbonhidrat100g;
                varlik.Yag100g = eski.Yag100g;
                return;
            }

            var besin = Calistir(() => _besinRepo.IdIleGetir(varlik.BesinId))
                ?? throw new DogrulamaException("Besin", "Seçilen besin katalogda bulunamadı.");
            varlik.DegerleriAl(besin);
        }
    }

    public class HedefServisi : ServisBase<Hedef>
    {
        /// <summary>Yetişkinlerde sağlıklı aralığın alt sınırı olan BKİ.</summary>
        public const decimal EnDusukHedefBki = 18.5m;

        private readonly IHedefRepository _repo;
        private readonly IOlcumRepository _olcumRepo;
        private readonly IRepository<Kullanici> _kullaniciRepo;

        public HedefServisi() : this(new HedefRepository(), new OlcumRepository(), new KullaniciRepository()) { }
        public HedefServisi(IHedefRepository repo, IOlcumRepository olcumRepo, IRepository<Kullanici> kullaniciRepo)
            : base(repo)
        {
            _repo = repo;
            _olcumRepo = olcumRepo;
            _kullaniciRepo = kullaniciRepo;
        }

        public List<Hedef> KullaniciyaGore(int kullaniciId) =>
            Calistir(() => _repo.Filtrele(h => h.KullaniciId == kullaniciId)
                                .OrderByDescending(h => h.BaslangicTarihi).ToList());

        public Hedef? AktifHedef(int kullaniciId) => Calistir(() => _repo.AktifHedef(kullaniciId));

        protected override void EkKontrol(Hedef varlik, bool yeniKayit)
        {
            var eski = yeniKayit ? null : Getir(varlik.Id);

            // Kapanış tarihi kullanıcıdan istenmez, durumla birlikte yönetilir
            varlik.KapanisTarihi = varlik.AktifMi ? null : eski?.KapanisTarihi ?? DateTime.Today;

            // Kapatılan ya da içeriği değişmeyen hedefe yeni hedef kuralları uygulanmaz;
            // böylece ulaşılmış veya süresi dolmuş hedef her zaman kapatılabilir.
            bool icerikAyni = eski is { AktifMi: true }
                && eski.HedefTuru == varlik.HedefTuru
                && eski.HedefKiloKg == varlik.HedefKiloKg
                && eski.BitisTarihi.Date == varlik.BitisTarihi.Date;
            if (varlik.AktifMi && !icerikAyni)
                AktifHedefKurallari(varlik);
        }

        private void AktifHedefKurallari(Hedef varlik)
        {
            var son = Calistir(() => _olcumRepo.SonOlcum(varlik.KullaniciId))
                ?? throw new DogrulamaException("Hedef kilo", "Hedef belirlemeden önce en az bir ölçüm ekleyin.");
            var kullanici = Calistir(() => _kullaniciRepo.IdIleGetir(varlik.KullaniciId))
                ?? throw new DogrulamaException("Kullanıcı", "Hedefin kullanıcısı bulunamadı.");

            if (varlik.BitisTarihi.Date <= DateTime.Today)
                throw new DogrulamaException("Bitiş tarihi", "Aktif hedefin bitiş tarihi bugünden sonra olmalıdır.");

            // Yön kontrolü: hedef türü ile hedef kilo birbiriyle tutarlı olmalı
            if (varlik.UlasildiMi(son.KiloKg))
                throw new DogrulamaException("Hedef kilo", varlik.HedefTuru == HedefTuru.KiloVer
                    ? $"Kilo verme hedefinde hedef kilo, son ölçümdeki kilonuzdan ({son.KiloKg:0.0} kg) düşük olmalıdır."
                    : $"Kilo alma hedefinde hedef kilo, son ölçümdeki kilonuzdan ({son.KiloKg:0.0} kg) yüksek olmalıdır.");

            // Hedef kilo, boya göre zayıf aralığına inmemeli
            decimal boyM = kullanici.BoyCm / 100m;
            decimal enAzKilo = Math.Ceiling(EnDusukHedefBki * boyM * boyM * 10m) / 10m;
            if (varlik.HedefTuru != HedefTuru.KiloAl && varlik.HedefKiloKg < enAzKilo)
                throw new DogrulamaException("Hedef kilo",
                    $"{kullanici.BoyCm:0.#} cm boy için hedef kilo en az {enAzKilo:0.0} kg olabilir (BKİ {EnDusukHedefBki:0.0}). " +
                    "Daha düşük bir hedef için hekime danışın.");

            if (varlik.HedefTuru == HedefTuru.KiloKoru) return;

            decimal hafta = (varlik.BitisTarihi.Date - DateTime.Today).Days / 7m;
            decimal haftalik = Math.Abs(varlik.HedefKiloKg - son.KiloKg) / hafta;
            decimal sinir = KaloriPlanlayici.HaftalikSinir(varlik.HedefTuru);
            if (haftalik > sinir)
                throw new DogrulamaException("Bitiş tarihi",
                    $"Bu hedef haftada yaklaşık {haftalik:0.00} kg değişim gerektiriyor; üst sınır haftada {sinir:0.0} kg. " +
                    "Bitiş tarihini ileri alın veya hedef kiloyu değiştirin.");
        }

        // Yeni aktif hedef yazılırken eskisi aynı işlemde kapanır; ulaşılmışsa "Tamamlandı" sayılır
        protected override void Yaz(Hedef varlik, bool yeniKayit)
        {
            var kapatilanlar = new List<Hedef>();
            if (varlik.AktifMi)
            {
                var son = _olcumRepo.SonOlcum(varlik.KullaniciId);
                kapatilanlar = _repo.Filtrele(h => h.KullaniciId == varlik.KullaniciId
                    && h.Id != varlik.Id && h.Durum == HedefDurumu.Aktif);
                foreach (var eski in kapatilanlar)
                {
                    eski.Durum = son != null && eski.UlasildiMi(son.KiloKg) ? HedefDurumu.Tamamlandi : HedefDurumu.IptalEdildi;
                    eski.KapanisTarihi = DateTime.Today;
                }
            }
            _repo.Kaydet(varlik, kapatilanlar);
        }
    }
}
