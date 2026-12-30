using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using HospitalAutomation.Business.Common;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>
/// Kaydet/Vazgeç düğmeli tüm pencerelerin temel sınıfı. Kurallar iş katmanında denetlenir; hatalı alanın yanında
/// iş katmanından gelen mesaj gösterilir. Kaydedilmemiş değişiklik varken pencere sorulmadan kapanmaz.
/// </summary>
public abstract class EditDialog : XtraForm
{
    private readonly DXErrorProvider _errors = new();
    private readonly Dictionary<string, BaseEdit> _editors = [];
    private readonly SimpleButton _saveButton = new() { Size = new Size(120, 32) };
    private readonly SimpleButton _cancelButton = new() { Size = new Size(110, 32) };
    private bool _isBusy;
    private bool _isDirty;

    /// <param name="services">Servis çağrılarını yapan yardımcı.</param>
    /// <param name="theme">Üstteki renkli başlığın teması; <c>null</c> ise başlık gösterilmez.</param>
    /// <param name="title">Pencere adı.</param>
    /// <param name="size">Başlık dışındaki içeriğin boyutu.</param>
    /// <param name="saveCaption">Ana düğmenin adı.</param>
    /// <param name="cancelCaption">Kapatma düğmesinin adı.</param>
    protected EditDialog(
        ServiceRunner services, ModuleTheme? theme, string title, Size size,
        string saveCaption = "Kaydet", string cancelCaption = "Vazgeç")
    {
        Services = services;
        _saveButton.Text = saveCaption;
        _cancelButton.Text = cancelCaption;

        AutoScaleMode = AutoScaleMode.None;
        Text = title;
        IconOptions.ShowIcon = false;
        ClientSize = size;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        FormLayout = new LayoutControl { Dock = DockStyle.Fill, AllowCustomization = false };
        FormLayout.Root.GroupBordersVisible = false;
        FormLayout.Root.EnableIndentsWithoutBorders = DefaultBoolean.True;

        var buttons = new StackPanel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            Padding = new System.Windows.Forms.Padding(10, 0, 10, 0),
            LayoutDirection = StackPanelLayoutDirection.RightToLeft
        };
        buttons.Controls.Add(_cancelButton);
        buttons.Controls.Add(_saveButton);

        Controls.Add(FormLayout);
        Controls.Add(buttons);

        if (theme is not null)
        {
            var banner = ModuleBanner.ForDialog(theme, title);
            ClientSize = new Size(size.Width, size.Height + banner.Height);
            Controls.Add(banner);
        }

        AcceptButton = _saveButton;
        CancelButton = _cancelButton;
        _cancelButton.DialogResult = DialogResult.Cancel;
        _saveButton.Click += async (_, _) => await SaveAndCloseAsync();
    }

    protected ServiceRunner Services { get; }

    protected LayoutControl FormLayout { get; }

    /// <summary>Değişiklik varken pencere kapatılırsa kullanıcıya sorulup sorulmayacağı.</summary>
    protected virtual bool ConfirmsUnsavedChanges => true;

    /// <summary>Kaydetme işini yapar. Başarısızlık nedeni sonuçla birlikte döner.</summary>
    protected abstract Task<OperationResult> SaveAsync();

    /// <summary>Açılır listeler gibi veritabanından gelen verileri yükler.</summary>
    protected virtual Task LoadDataAsync() => Task.CompletedTask;

    protected override async void OnLoad(EventArgs e)
    {
        this.ScaleToScreen();
        CenterToParent();
        base.OnLoad(e);
        SetBusy(true);
        try
        {
            await LoadDataAsync();
        }
        finally
        {
            SetBusy(false);
        }

        _isDirty = false;
        SelectNextControl(FormLayout, forward: true, tabStopOnly: true, nested: true, wrap: true);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_isBusy)
        {
            e.Cancel = true;
        }
        else if (DialogResult != DialogResult.OK && _isDirty && ConfirmsUnsavedChanges
                 && !Messages.Confirm(this, "Kaydedilmemiş değişiklikler var. Yine de kapatılsın mı?"))
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }

    /// <summary>Forma bir alan ekler. <paramref name="propertyName"/>, iş katmanından gelen hatanın hangi alana ait olduğunu bulmak içindir.</summary>
    protected LayoutControlItem AddEditor(
        string caption, BaseEdit editor, string? propertyName = null,
        BaseLayoutItem? relativeTo = null, InsertType position = InsertType.Right)
    {
        editor.EditValueChanged += (_, _) =>
        {
            _errors.SetError(editor, string.Empty);
            MarkDirty();
        };
        if (propertyName is not null)
        {
            _editors.Add(propertyName, editor);
        }

        return AddControl(caption, editor, relativeTo, position);
    }

    protected LayoutControlItem AddControl(
        string caption, Control control, BaseLayoutItem? relativeTo = null, InsertType position = InsertType.Right)
    {
        LayoutControlItem item = relativeTo is null
            ? FormLayout.AddItem(caption, control)
            : FormLayout.AddItem(caption, control, relativeTo, position);

        item.TextVisible = caption.Length > 0;
        if (control is MemoEdit)
        {
            item.TextLocation = Locations.Top;
        }

        return item;
    }

    protected void MarkDirty() => _isDirty = true;

    /// <summary>Pencere için gerekli veriyi yükler. Yüklenemezse nedenini gösterip pencereyi kapatır.</summary>
    protected async Task<T?> LoadOrCloseAsync<T>(Task<OperationResult<T>> operation) where T : class
    {
        OperationResult<T> result = await operation;
        if (result.IsSuccess)
        {
            return result.Value;
        }

        Messages.ShowError(this, result.ErrorMessage);
        BeginInvoke(Close);
        return null;
    }

    private async Task SaveAndCloseAsync()
    {
        if (_isBusy)
        {
            return;
        }

        _errors.ClearErrors();
        SetBusy(true);
        OperationResult result;
        try
        {
            result = await SaveAsync();
        }
        finally
        {
            SetBusy(false);
        }

        if (result.IsSuccess)
        {
            DialogResult = DialogResult.OK;
            return;
        }

        if (result.PropertyName is not null && _editors.TryGetValue(result.PropertyName, out BaseEdit? editor))
        {
            _errors.SetError(editor, result.ErrorMessage);
            editor.Focus();
        }

        Messages.ShowError(this, result.ErrorMessage);
    }

    private void SetBusy(bool isBusy)
    {
        _isBusy = isBusy;
        UseWaitCursor = isBusy;
        _saveButton.Enabled = !isBusy;
        _cancelButton.Enabled = !isBusy;
    }
}
