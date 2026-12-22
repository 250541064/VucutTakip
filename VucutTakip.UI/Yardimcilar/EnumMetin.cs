using System.ComponentModel.DataAnnotations;
using System.Reflection;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

namespace VucutTakip.UI.Yardimcilar
{
    /// <summary>Enum değerlerini [Display(Name)] niteliğindeki Türkçe metinle gösterir.</summary>
    public static class EnumMetin
    {
        public static string Ad(Enum deger)
        {
            var alan = deger.GetType().GetField(deger.ToString());
            return alan?.GetCustomAttribute<DisplayAttribute>()?.Name ?? deger.ToString();
        }

        /// <summary>Bir ImageComboBox'ı (editör ya da grid sütunu) enum değerleriyle doldurur.</summary>
        public static void Doldur<TEnum>(RepositoryItemImageComboBox repo) where TEnum : struct, Enum
        {
            repo.Items.Clear();
            foreach (TEnum deger in Enum.GetValues<TEnum>())
                repo.Items.Add(new ImageComboBoxItem(Ad(deger), deger));
        }

        public static RepositoryItemImageComboBox Repo<TEnum>() where TEnum : struct, Enum
        {
            var repo = new RepositoryItemImageComboBox();
            Doldur<TEnum>(repo);
            return repo;
        }
    }
}
