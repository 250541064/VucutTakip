using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace VucutTakip.UI.Yardimcilar
{
    /// <summary>DevExpress'in hazır metinlerini (mesaj düğmeleri, tarih seçici, metin menüsü) Türkçeleştirir.</summary>
    public class TurkceEditorMetinleri : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxYesButtonText => "&Evet",
            StringId.XtraMessageBoxNoButtonText => "&Hayır",
            StringId.XtraMessageBoxOkButtonText => "&Tamam",
            StringId.XtraMessageBoxCancelButtonText => "&İptal",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            StringId.TextEditMenuUndo => "&Geri al",
            StringId.TextEditMenuCut => "Ke&s",
            StringId.TextEditMenuCopy => "&Kopyala",
            StringId.TextEditMenuPaste => "&Yapıştır",
            StringId.TextEditMenuDelete => "Si&l",
            StringId.TextEditMenuSelectAll => "&Tümünü seç",
            StringId.InvalidValueText => "Geçersiz değer",
            _ => base.GetLocalizedString(id)
        };
    }

    /// <summary>Tablo (GridView) menülerini ve arama düğmelerini Türkçeleştirir.</summary>
    public class TurkceTabloMetinleri : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id) => id switch
        {
            GridStringId.FindControlFindButton => "Bul",
            GridStringId.FindControlClearButton => "Temizle",
            GridStringId.GridGroupPanelText => "Gruplamak için bir sütun başlığını buraya sürükleyin",
            GridStringId.MenuColumnSortAscending => "Artan sırala",
            GridStringId.MenuColumnSortDescending => "Azalan sırala",
            GridStringId.MenuColumnClearSorting => "Sıralamayı kaldır",
            GridStringId.MenuColumnClearAllSorting => "Tüm sıralamaları kaldır",
            GridStringId.MenuColumnGroup => "Bu sütuna göre grupla",
            GridStringId.MenuColumnUnGroup => "Gruplamayı kaldır",
            GridStringId.MenuColumnGroupBox => "Gruplama alanını göster/gizle",
            GridStringId.MenuGroupPanelShow => "Gruplama alanını göster",
            GridStringId.MenuGroupPanelHide => "Gruplama alanını gizle",
            GridStringId.MenuGroupPanelFullExpand => "Tüm grupları aç",
            GridStringId.MenuGroupPanelFullCollapse => "Tüm grupları kapat",
            GridStringId.MenuGroupPanelClearGrouping => "Gruplamayı temizle",
            GridStringId.MenuColumnRemoveColumn => "Bu sütunu gizle",
            GridStringId.MenuColumnColumnCustomization => "Sütun seçici",
            GridStringId.MenuColumnBestFit => "En uygun genişlik",
            GridStringId.MenuColumnBestFitAllColumns => "En uygun genişlik (tüm sütunlar)",
            GridStringId.MenuColumnFilterEditor => "Filtre düzenleyici...",
            GridStringId.MenuColumnClearFilter => "Filtreyi temizle",
            GridStringId.MenuColumnFindFilterShow => "Arama alanını göster",
            GridStringId.MenuColumnFindFilterHide => "Arama alanını gizle",
            GridStringId.MenuColumnAutoFilterRowShow => "Filtre satırını göster",
            GridStringId.MenuColumnAutoFilterRowHide => "Filtre satırını gizle",
            GridStringId.MenuColumnConditionalFormatting => "Koşullu biçimlendirme",
            GridStringId.FilterPanelCustomizeButton => "Filtreyi düzenle",
            GridStringId.PopupFilterAll => "(Tümü)",
            GridStringId.PopupFilterCustom => "(Özel)",
            GridStringId.PopupFilterBlanks => "(Boşlar)",
            GridStringId.PopupFilterNonBlanks => "(Dolular)",
            GridStringId.MenuFooterSum => "Toplam",
            GridStringId.MenuFooterAverage => "Ortalama",
            GridStringId.MenuFooterMin => "En küçük",
            GridStringId.MenuFooterMax => "En büyük",
            GridStringId.MenuFooterCount => "Sayı",
            GridStringId.MenuFooterNone => "Yok",
            _ => base.GetLocalizedString(id)
        };
    }

    public static class Turkce
    {
        public static void Uygula()
        {
            Localizer.Active = new TurkceEditorMetinleri();
            GridLocalizer.Active = new TurkceTabloMetinleri();
        }
    }
}
