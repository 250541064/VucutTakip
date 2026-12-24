using VucutTakip.UI.Yardimcilar;

namespace VucutTakip.UI.Kontroller
{
    /// <summary>Yedi günü yan yana gösterir; gün tıklayarak ya da sol/sağ ok tuşuyla seçilir.</summary>
    public class HaftaSeridi : CizimKontrolu
    {
        private const int GunSayisi = 7;

        private DateTime _secili = DateTime.Today;
        private HashSet<DateTime> _kayitliGunler = new();

        /// <summary>Kullanıcı başka bir gün seçtiğinde oluşur.</summary>
        public event EventHandler? GunSecildi;

        public HaftaSeridi()
        {
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Height = Olcek.Px(64);
            AccessibleName = "Gün seçimi";
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public DateTime Secili
        {
            get => _secili;
            set { _secili = value.Date; Invalidate(); }
        }

        /// <summary>Şeridin son günü: bugün; daha eski bir gün seçiliyse o gün.</summary>
        private DateTime SonGun => (DateTime.Today - _secili).Days < GunSayisi ? DateTime.Today : _secili;
        public DateTime IlkGun => SonGun.AddDays(1 - GunSayisi);

        /// <summary>Öğün girilmiş günlerin altında küçük bir nokta gösterilir.</summary>
        public void KayitliGunleriGoster(IEnumerable<DateTime> gunler)
        {
            _kayitliGunler = gunler.Select(g => g.Date).ToHashSet();
            Invalidate();
        }

        private Rectangle GunAlani(int sira)
        {
            int bosluk = Olcek.Px(5);
            float genislik = (Width - bosluk * (GunSayisi - 1)) / (float)GunSayisi;
            int sol = (int)Math.Round(sira * (genislik + bosluk));
            return new Rectangle(sol, 0, (int)genislik, Height - 1);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            for (int i = 0; i < GunSayisi; i++)
            {
                var gun = IlkGun.AddDays(i);
                bool secili = gun == _secili;
                var alan = GunAlani(i);
                var renk = secili ? Tema.Metin : Color.White;
                Tema.YuvarlakDoldur(e.Graphics, alan, Olcek.Px(11), secili ? Tema.Sari : Tema.KoyuMavi);

                const TextFormatFlags ortala = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding;
                TextRenderer.DrawText(e.Graphics, gun.ToString("ddd"), Tema.Yazi(9f),
                    new Rectangle(alan.X, Olcek.Px(8), alan.Width, Olcek.Px(18)), renk, ortala);
                TextRenderer.DrawText(e.Graphics, gun.Day.ToString(), Tema.Yazi(12f, FontStyle.Bold),
                    new Rectangle(alan.X, Olcek.Px(25), alan.Width, Olcek.Px(24)), renk, ortala);
                if (_kayitliGunler.Contains(gun))
                    Tema.YuvarlakDoldur(e.Graphics, new Rectangle(alan.X + alan.Width / 2 - Olcek.Px(2), Olcek.Px(53), Olcek.Px(5), Olcek.Px(5)),
                        Olcek.Px(3), secili ? Tema.Metin : Tema.Sari);
                if (secili && Focused && ShowFocusCues)
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(alan, -Olcek.Px(4), -Olcek.Px(4)), Tema.Metin, Tema.Sari);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            for (int i = 0; i < GunSayisi; i++)
                if (GunAlani(i).Contains(e.Location)) Sec(IlkGun.AddDays(i));
        }

        protected override bool IsInputKey(Keys tus) => tus is Keys.Left or Keys.Right || base.IsInputKey(tus);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left) Sec(_secili.AddDays(-1));
            else if (e.KeyCode == Keys.Right && _secili < DateTime.Today) Sec(_secili.AddDays(1));
        }

        private void Sec(DateTime gun)
        {
            if (gun == _secili) return;
            Secili = gun;
            GunSecildi?.Invoke(this, EventArgs.Empty);
        }
    }
}
