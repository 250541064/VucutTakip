using System.Drawing.Drawing2D;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;

namespace VucutTakip.UI.Yardimcilar
{
    /// <summary>"Günlük" tasarımının renkleri, yazıları ve ortak çizim yardımcıları tek yerde.</summary>
    public static class Tema
    {
        public static readonly Color Mavi = Color.FromArgb(35, 71, 213);
        public static readonly Color KoyuMavi = Color.FromArgb(28, 58, 180);
        public static readonly Color OrtaMavi = Color.FromArgb(150, 170, 240);
        public static readonly Color AcikMavi = Color.FromArgb(238, 241, 253);
        public static readonly Color Sari = Color.FromArgb(255, 211, 77);
        public static readonly Color Zemin = Color.White;
        public static readonly Color Metin = Color.FromArgb(20, 27, 58);
        public static readonly Color SolukMetin = Color.FromArgb(77, 86, 120);
        public static readonly Color MaviUstuMetin = Color.FromArgb(223, 229, 255);
        public static readonly Color Cizgi = Color.FromArgb(223, 227, 241);
        public static readonly Color MaviCizgi = Color.FromArgb(76, 105, 224); // mavi zemin üstündeki ayraçlar
        public static readonly Color HedefRengi = Color.FromArgb(138, 98, 0);

        private static readonly Dictionary<(float, FontStyle), Font> Yazilar = new();

        /// <summary>Aynı yazı tipi her çizimde yeniden oluşturulmasın diye saklanır.</summary>
        public static Font Yazi(float punto, FontStyle stil = FontStyle.Regular)
        {
            if (!Yazilar.TryGetValue((punto, stil), out var yazi))
                Yazilar[(punto, stil)] = yazi = new Font("Segoe UI", punto, stil);
            return yazi;
        }

        public static void YuvarlakDoldur(Graphics g, Rectangle alan, int yaricap, Color renk)
        {
            if (alan.Width <= 0 || alan.Height <= 0) return;
            using var yol = YuvarlakYol(alan, yaricap);
            using var firca = new SolidBrush(renk);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillPath(firca, yol);
        }

        public static void YuvarlakCiz(Graphics g, Rectangle alan, int yaricap, Color renk, float kalinlik)
        {
            if (alan.Width <= 0 || alan.Height <= 0) return;
            using var yol = YuvarlakYol(alan, yaricap);
            using var kalem = new Pen(renk, kalinlik);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawPath(kalem, yol);
        }

        private static GraphicsPath YuvarlakYol(Rectangle alan, int yaricap)
        {
            int cap = Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height));
            var yol = new GraphicsPath();
            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static SimpleButton Dugme(string metin, Color zemin, Color yazi, float punto = 10.5f)
        {
            var dugme = new SimpleButton { Text = metin };
            dugme.Appearance.BackColor = zemin;
            dugme.Appearance.ForeColor = yazi;
            dugme.Appearance.Font = Yazi(punto, FontStyle.Bold);
            return dugme;
        }

        /// <summary>Ekranın asıl işi (Kaydet, Gönder...): mavi dolgulu düğme.</summary>
        public static void Birincil(SimpleButton dugme)
        {
            dugme.Appearance.BackColor = Mavi;
            dugme.Appearance.ForeColor = Color.White;
            dugme.Appearance.Font = Yazi(10f, FontStyle.Bold);
            dugme.AppearanceHovered.BackColor = KoyuMavi;
            dugme.AppearanceHovered.ForeColor = Color.White;
        }

        /// <summary>Yardımcı işler: beyaz düğme, mavi yazı.</summary>
        public static void Ikincil(SimpleButton dugme)
        {
            dugme.Appearance.ForeColor = Mavi;
            dugme.Appearance.Font = Yazi(10f, FontStyle.Bold);
        }

        /// <summary>Bütün tabloların ortak görünümü: kenarlıksız, yalnızca yatay çizgili, açık mavi seçim.</summary>
        public static void TabloBicimle(GridView tablo)
        {
            tablo.BorderStyle = BorderStyles.NoBorder;
            tablo.FocusRectStyle = DrawFocusRectStyle.None;
            tablo.OptionsView.ShowIndicator = false;
            tablo.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            tablo.OptionsSelection.EnableAppearanceFocusedCell = false;
            tablo.RowHeight = Olcek.Px(32);
            tablo.ColumnPanelRowHeight = Olcek.Px(34);

            var gorunum = tablo.Appearance;
            gorunum.Empty.BackColor = Zemin;
            gorunum.HorzLine.BackColor = Cizgi;
            gorunum.Row.BackColor = Zemin;
            gorunum.Row.ForeColor = Metin;
            gorunum.Row.Font = Yazi(10f);
            gorunum.HeaderPanel.BackColor = Zemin;
            gorunum.HeaderPanel.ForeColor = SolukMetin;
            gorunum.HeaderPanel.Font = Yazi(9.5f, FontStyle.Bold);
            gorunum.GroupRow.BackColor = Zemin;
            gorunum.GroupRow.ForeColor = Mavi;
            gorunum.GroupRow.Font = Yazi(10f, FontStyle.Bold);
            gorunum.GroupPanel.BackColor = Zemin;
            gorunum.GroupPanel.ForeColor = SolukMetin;
            gorunum.FooterPanel.BackColor = Zemin;
            gorunum.FooterPanel.ForeColor = Metin;
            gorunum.FooterPanel.Font = Yazi(10f, FontStyle.Bold);
            foreach (var secim in new[] { gorunum.FocusedRow, gorunum.SelectedRow, gorunum.HideSelectionRow })
            {
                secim.BackColor = AcikMavi;
                secim.ForeColor = Metin;
            }
        }

        public static LabelControl Etiket(string metin, float punto, FontStyle stil = FontStyle.Regular, Color? renk = null)
        {
            var etiket = new LabelControl
            {
                Text = metin,
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.Vertical // genişliğe göre satır kırar, yüksekliği ayarlar
            };
            etiket.Appearance.Font = Yazi(punto, stil);
            etiket.Appearance.ForeColor = renk ?? Metin;
            etiket.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            return etiket;
        }
    }
}
