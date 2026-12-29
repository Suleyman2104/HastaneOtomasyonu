using DevExpress.XtraBars.Localization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Localization;

namespace HospitalAutomation.UI.Common;

/// <summary>
/// DevExpress bileşenlerinin hazır Türkçe dil paketi olmadığı için kullanıcının gördüğü metinleri Türkçeleştirir.
/// Listede olmayan metinlerde bileşenin kendi metni kullanılır.
/// </summary>
public static class TurkishLocalization
{
    public static void Apply()
    {
        Localizer.Active = new EditorTexts();
        GridLocalizer.Active = new GridTexts();
        BarLocalizer.Active = new RibbonTexts();
        PreviewLocalizer.Active = new PreviewTexts();
    }

    private sealed class EditorTexts : Localizer
    {
        private static readonly Dictionary<StringId, string> Texts = new()
        {
            [StringId.OK] = "Tamam",
            [StringId.Cancel] = "Vazgeç",
            [StringId.CaptionError] = "Hata",
            [StringId.InvalidValueText] = "Geçersiz değer",
            [StringId.DateEditToday] = "Bugün",
            [StringId.DateEditClear] = "Temizle",
            [StringId.SearchControlNullValuePrompt] = "Aranacak metni yazınız...",
            [StringId.XtraMessageBoxOkButtonText] = "&Tamam",
            [StringId.XtraMessageBoxCancelButtonText] = "&Vazgeç",
            [StringId.XtraMessageBoxYesButtonText] = "&Evet",
            [StringId.XtraMessageBoxNoButtonText] = "&Hayır",
            [StringId.XtraMessageBoxRetryButtonText] = "&Yeniden Dene",
            [StringId.TextEditMenuUndo] = "&Geri Al",
            [StringId.TextEditMenuCut] = "Ke&s",
            [StringId.TextEditMenuCopy] = "&Kopyala",
            [StringId.TextEditMenuPaste] = "&Yapıştır",
            [StringId.TextEditMenuDelete] = "&Sil",
            [StringId.TextEditMenuSelectAll] = "&Tümünü Seç"
        };

        public override string Language => "Türkçe";

        public override string GetLocalizedString(StringId id) =>
            Texts.TryGetValue(id, out string? text) ? text : base.GetLocalizedString(id);
    }

    private sealed class GridTexts : GridLocalizer
    {
        private static readonly Dictionary<GridStringId, string> Texts = new()
        {
            [GridStringId.FindNullPrompt] = "Listede ara...",
            [GridStringId.FindControlFindButton] = "Bul",
            [GridStringId.FindControlClearButton] = "Temizle",
            [GridStringId.NoSearchResults] = "Aramanızla eşleşen kayıt yok.",
            [GridStringId.GridGroupPanelText] = "Gruplamak için bir sütun başlığını buraya sürükleyiniz",
            [GridStringId.FilterPanelCustomizeButton] = "Filtreyi Düzenle",
            [GridStringId.PopupFilterAll] = "(Tümü)",
            [GridStringId.PopupFilterCustom] = "(Özel)",
            [GridStringId.PopupFilterBlanks] = "(Boş)",
            [GridStringId.PopupFilterNonBlanks] = "(Dolu)",
            [GridStringId.MenuColumnSortAscending] = "Artan Sırala",
            [GridStringId.MenuColumnSortDescending] = "Azalan Sırala",
            [GridStringId.MenuColumnClearSorting] = "Sıralamayı Kaldır",
            [GridStringId.MenuColumnClearAllSorting] = "Tüm Sıralamaları Kaldır",
            [GridStringId.MenuColumnGroup] = "Bu Sütuna Göre Grupla",
            [GridStringId.MenuColumnUnGroup] = "Gruplamayı Kaldır",
            [GridStringId.MenuColumnGroupBox] = "Gruplama Alanı",
            [GridStringId.MenuColumnRemoveColumn] = "Bu Sütunu Gizle",
            [GridStringId.MenuColumnShowColumn] = "Bu Sütunu Göster",
            [GridStringId.MenuColumnColumnCustomization] = "Sütun Seçici",
            [GridStringId.MenuColumnBestFit] = "En Uygun Genişlik",
            [GridStringId.MenuColumnBestFitAllColumns] = "En Uygun Genişlik (tüm sütunlar)",
            [GridStringId.MenuColumnClearFilter] = "Filtreyi Kaldır",
            [GridStringId.MenuColumnFilterEditor] = "Filtre Düzenleyici...",
            [GridStringId.MenuColumnFindFilterHide] = "Arama Kutusunu Gizle",
            [GridStringId.MenuColumnFindFilterShow] = "Arama Kutusunu Göster",
            [GridStringId.MenuColumnAutoFilterRowHide] = "Filtre Satırını Gizle",
            [GridStringId.MenuColumnAutoFilterRowShow] = "Filtre Satırını Göster"
        };

        public override string Language => "Türkçe";

        public override string GetLocalizedString(GridStringId id) =>
            Texts.TryGetValue(id, out string? text) ? text : base.GetLocalizedString(id);
    }

    private sealed class RibbonTexts : BarLocalizer
    {
        private static readonly Dictionary<BarString, string> Texts = new()
        {
            [BarString.RibbonToolbarMinimizeRibbon] = "Şeridi &Daralt",
            [BarString.MinimizeButton] = "Daralt",
            [BarString.RibbonMinimizedItemCaption] = "Sekmeleri Göster",
            [BarString.RibbonMinimizedMenuItemCaption] = "Yalnız sekmeleri göster"
        };

        public override string Language => "Türkçe";

        public override string GetLocalizedString(BarString id) =>
            Texts.TryGetValue(id, out string? text) ? text : base.GetLocalizedString(id);
    }

    private sealed class PreviewTexts : PreviewLocalizer
    {
        private static readonly Dictionary<PreviewStringId, string> Texts = new()
        {
            [PreviewStringId.PreviewForm_Caption] = "Baskı Önizleme",
            [PreviewStringId.WaitForm_Caption] = "Lütfen bekleyiniz",
            [PreviewStringId.Msg_CreatingDocument] = "Belge hazırlanıyor...",
            [PreviewStringId.SB_PageOfPages] = "Sayfa {0} / {1}",
            [PreviewStringId.SB_PageInfo] = "{0} / {1}",
            [PreviewStringId.RibbonPreview_PageText] = "Baskı Önizleme",
            [PreviewStringId.RibbonPreview_PageGroup_Print] = "Yazdır",
            [PreviewStringId.RibbonPreview_PageGroup_PageSetup] = "Sayfa Yapısı",
            [PreviewStringId.RibbonPreview_PageGroup_Navigation] = "Gezinme",
            [PreviewStringId.RibbonPreview_PageGroup_Zoom] = "Yakınlaştırma",
            [PreviewStringId.RibbonPreview_PageGroup_Background] = "Sayfa Arka Planı",
            [PreviewStringId.RibbonPreview_PageGroup_Export] = "Dışa Aktar",
            [PreviewStringId.RibbonPreview_PageGroup_Document] = "Belge",
            [PreviewStringId.RibbonPreview_PageGroup_Close] = "Kapat",
            [PreviewStringId.RibbonPreview_DocumentMap_Caption] = "Yer İmleri",
            [PreviewStringId.RibbonPreview_Parameters_Caption] = "Parametreler",
            [PreviewStringId.RibbonPreview_Thumbnails_Caption] = "Küçük Resimler",
            [PreviewStringId.RibbonPreview_HighlightEditingFields_Caption] = "Düzenleme Alanları",
            [PreviewStringId.RibbonPreview_Find_Caption] = "Bul",
            [PreviewStringId.RibbonPreview_Pointer_Caption] = "İşaretçi",
            [PreviewStringId.RibbonPreview_HandTool_Caption] = "El Aracı",
            [PreviewStringId.RibbonPreview_Magnifier_Caption] = "Büyüteç",
            [PreviewStringId.RibbonPreview_Customize_Caption] = "Seçenekler",
            [PreviewStringId.RibbonPreview_Print_Caption] = "Yazdır",
            [PreviewStringId.RibbonPreview_PrintDirect_Caption] = "Hızlı Yazdır",
            [PreviewStringId.RibbonPreview_PageSetup_Caption] = "Özel Kenar Boşlukları...",
            [PreviewStringId.RibbonPreview_EditPageHF_Caption] = "Üst/Alt Bilgi",
            [PreviewStringId.RibbonPreview_Scale_Caption] = "Ölçek",
            [PreviewStringId.RibbonPreview_PageOrientation_Caption] = "Yönlendirme",
            [PreviewStringId.RibbonPreview_PaperSize_Caption] = "Boyut",
            [PreviewStringId.RibbonPreview_PageMargins_Caption] = "Kenar Boşlukları",
            [PreviewStringId.RibbonPreview_Zoom_Caption] = "Yakınlaştır",
            [PreviewStringId.RibbonPreview_ZoomIn_Caption] = "Yakınlaştır",
            [PreviewStringId.RibbonPreview_ZoomOut_Caption] = "Uzaklaştır",
            [PreviewStringId.RibbonPreview_ShowFirstPage_Caption] = "İlk Sayfa",
            [PreviewStringId.RibbonPreview_ShowPrevPage_Caption] = "Önceki Sayfa",
            [PreviewStringId.RibbonPreview_ShowNextPage_Caption] = "Sonraki Sayfa",
            [PreviewStringId.RibbonPreview_ShowLastPage_Caption] = "Son Sayfa",
            [PreviewStringId.RibbonPreview_MultiplePages_Caption] = "Çoklu Sayfa",
            [PreviewStringId.RibbonPreview_FillBackground_Caption] = "Sayfa Rengi",
            [PreviewStringId.RibbonPreview_Watermark_Caption] = "Filigran",
            [PreviewStringId.RibbonPreview_ExportFile_Caption] = "Dışa Aktar",
            [PreviewStringId.RibbonPreview_SendFile_Caption] = "E-posta ile Gönder",
            [PreviewStringId.RibbonPreview_Save_Caption] = "Kaydet",
            [PreviewStringId.RibbonPreview_Open_Caption] = "Aç",
            [PreviewStringId.RibbonPreview_ClosePreview_Caption] = "Kapat"
        };

        public override string Language => "Türkçe";

        public override string GetLocalizedString(PreviewStringId id) =>
            Texts.TryGetValue(id, out string? text) ? text : base.GetLocalizedString(id);
    }
}
