using VucutTakip.Business.Exceptions;
using VucutTakip.DataAccess.Repositories;
using VucutTakip.Entities.Entities;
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
        private readonly HedefRepository _repo;

        public HedefServisi() : this(new HedefRepository()) { }
        private HedefServisi(HedefRepository repo) : base(repo) { _repo = repo; }

        public List<Hedef> KullaniciyaGore(int kullaniciId) =>
            Calistir(() => _repo.Filtrele(h => h.KullaniciId == kullaniciId)
                                .OrderByDescending(h => h.BaslangicTarihi).ToList());

        public Hedef? AktifHedef(int kullaniciId) => Calistir(() => _repo.AktifHedef(kullaniciId));

        // Aynı anda tek aktif hedef olsun
        protected override void EklemeSonrasi(Hedef varlik)
        {
            if (varlik.AktifMi)
                Calistir(() => _repo.DigerleriniPasifYap(varlik.KullaniciId, varlik.Id));
        }
    }
}
