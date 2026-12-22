using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace VucutTakip.UI.Yardimcilar
{
    /// <summary>
    /// Kayıt formundaki kaydedilmemiş değişiklikleri izler. Tabloda başka bir satır seçilince
    /// formu sessizce değiştirmek yerine önce kullanıcıya sorar.
    /// </summary>
    public class FormTakipcisi
    {
        private readonly GridView _gorunum;
        private readonly Action _secileniAktar;

        public bool DegisiklikVar { get; private set; }

        public FormTakipcisi(GridView gorunum, Action secileniAktar, params BaseEdit[] alanlar)
        {
            _gorunum = gorunum;
            _secileniAktar = secileniAktar;

            foreach (var alan in alanlar)
                alan.EditValueChanged += (_, _) => DegisiklikVar = true;

            // Yalnızca kullanıcının kendi seçimi dinlenir; odak programla değişince form etkilenmez
            gorunum.RowClick += (_, e) => { if (e.Button == MouseButtons.Left) SatirSecildi(); };
            gorunum.KeyUp += (_, e) =>
            {
                if (e.KeyCode is Keys.Up or Keys.Down or Keys.PageUp or Keys.PageDown) SatirSecildi();
            };
        }

        /// <summary>Form doldurulduktan ya da kaydedildikten sonra çağrılır.</summary>
        public void Sifirla() => DegisiklikVar = false;

        /// <summary>Değişiklik yoksa ya da kullanıcı vazgeçmeyi onaylarsa true döner.</summary>
        public bool VazgecilebilirMi() =>
            !DegisiklikVar || Mesaj.Onay("Formda kaydedilmemiş değişiklikler var. Kaydetmeden devam edilsin mi?");

        private void SatirSecildi() => _gorunum.GridControl.BeginInvoke(() =>
        {
            if (_gorunum.IsDataRow(_gorunum.FocusedRowHandle) && VazgecilebilirMi()) _secileniAktar();
        });
    }
}
