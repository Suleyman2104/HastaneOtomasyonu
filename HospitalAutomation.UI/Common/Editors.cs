using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.UI.Common;

/// <summary>Açılır listelerdeki bir satır: seçilen kaydın kimliği, adı ve ayırt edici bilgisi.</summary>
public sealed record LookupItem(int Id, string Text, string? Detail = null);

/// <summary>Formlarda kullanılan DevExpress giriş kutularını ortak ayarlarla üretir.</summary>
public static class Editors
{
    public static TextEdit CreateText(int maxLength, string? prompt = null)
    {
        var editor = new TextEdit();
        editor.Properties.MaxLength = maxLength;
        editor.Properties.NullValuePrompt = prompt;
        return editor;
    }

    /// <summary>Yazılanı gizleyen parola kutusu.</summary>
    public static TextEdit CreatePassword()
    {
        TextEdit editor = CreateText(PasswordPolicy.MaxLength);
        editor.Properties.UseSystemPasswordChar = true;
        return editor;
    }

    /// <summary>Yalnızca rakam kabul eden metin kutusu.</summary>
    public static TextEdit CreateDigits(int maxLength, string? prompt = null)
    {
        TextEdit editor = CreateText(maxLength, prompt);
        editor.Properties.MaskSettings.Configure<MaskSettings.RegExp>(mask =>
        {
            mask.MaskExpression = $@"\d{{0,{maxLength}}}";
            mask.ShowPlaceholders = false;
        });
        return editor;
    }

    public static MemoEdit CreateMemo(int maxLength, string? prompt = null)
    {
        var editor = new MemoEdit();
        editor.Properties.MaxLength = maxLength;
        editor.Properties.NullValuePrompt = prompt;
        return editor;
    }

    public static MemoEdit CreateReadOnlyMemo()
    {
        var editor = new MemoEdit();
        editor.Properties.ReadOnly = true;
        return editor;
    }

    public static DateEdit CreateDate(DateTime? value = null) => new() { EditValue = value };

    /// <summary>Enum değerlerini Türkçe adlarıyla listeleyen açılır kutu.</summary>
    public static ImageComboBoxEdit CreateEnum<TEnum>(TEnum selected) where TEnum : struct, Enum
    {
        var editor = new ImageComboBoxEdit();
        foreach (TEnum value in Enum.GetValues<TEnum>())
        {
            editor.Properties.Items.Add(new ImageComboBoxItem(value.GetDisplayName(), value));
        }

        editor.Properties.AllowNullInput = DefaultBoolean.False;
        editor.EditValue = selected;
        return editor;
    }

    /// <summary>Yazdıkça hem ad hem ayrıntı sütununda arama yapan kayıt seçme kutusu.</summary>
    public static LookUpEdit CreateLookup(string prompt)
    {
        var editor = new LookUpEdit();
        editor.Properties.ValueMember = nameof(LookupItem.Id);
        editor.Properties.DisplayMember = nameof(LookupItem.Text);
        editor.Properties.Columns.Add(new LookUpColumnInfo(nameof(LookupItem.Text), string.Empty, 220));
        editor.Properties.Columns.Add(new LookUpColumnInfo(nameof(LookupItem.Detail), string.Empty, 200));
        editor.Properties.ShowHeader = false;
        editor.Properties.ShowFooter = false;
        editor.Properties.NullText = prompt;
        editor.Properties.SearchMode = SearchMode.AutoSearch;
        editor.Properties.PopupFilterMode = PopupFilterMode.Contains;
        editor.Properties.DropDownRows = 12;
        editor.Properties.UseDropDownRowsAsMaxCount = true;
        return editor;
    }

    public static void SetItems<TEntity>(
        this LookUpEdit editor, IEnumerable<TEntity> entities, Func<TEntity, string?>? detail = null)
        where TEntity : BaseEntity =>
        editor.Properties.DataSource =
            entities.Select(entity => new LookupItem(entity.Id, entity.DisplayName, detail?.Invoke(entity))).ToList();

    public static int? GetSelectedId(this LookUpEdit editor) => editor.EditValue as int?;
}
