using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;

namespace HospitalAutomation.UI.Modules;

/// <summary>
/// Yapay zekâ asistanı: solda şikâyete göre bölüm ve aciliyet önerisi, sağda doktor notundan hasta özeti.
/// </summary>
public sealed class AiAssistantModule : ModuleControl
{
    private const string PrivacyNotice =
        "Yazdıklarınız Google Gemini servisine gönderilir. Ad, soyad gibi kimlik bilgisi yazmayınız.";

    private readonly MemoEdit _complaint = Editors.CreateMemo(
        EntityLimits.ComplaintMax, "Örnek: İki gündür başım ağrıyor, ışığa bakınca artıyor.");
    private readonly SpinEdit _age = new();
    private readonly ImageComboBoxEdit _gender = Editors.CreateEnum(Gender.Unspecified);
    private readonly LabelControl _suggestedDepartment = CreateResultLabel();
    private readonly LabelControl _urgency = CreateResultLabel();
    private readonly LabelControl _warning = CreateResultLabel();
    private readonly MemoEdit _reason = Editors.CreateReadOnlyMemo();
    private readonly MemoEdit _advice = Editors.CreateReadOnlyMemo();

    private readonly TextEdit _diagnosis = Editors.CreateText(EntityLimits.DiagnosisMax, "isteğe bağlı");
    private readonly MemoEdit _doctorNotes = Editors.CreateMemo(
        EntityLimits.DoctorNotesMax, "Doktorun tıbbi notunu buraya yazınız veya yapıştırınız.");
    private readonly MemoEdit _treatmentPlan = Editors.CreateMemo(EntityLimits.TreatmentPlanMax, "isteğe bağlı");
    private readonly MemoEdit _summary = Editors.CreateReadOnlyMemo();

    private DepartmentSuggestion? _suggestion;

    public AiAssistantModule(ServiceRunner services) : base(services)
    {
        _age.Properties.IsFloatValue = false;
        _age.Properties.MinValue = 0;
        _age.Properties.MaxValue = EntityLimits.MaxAge;
        _age.Properties.AllowNullInput = DefaultBoolean.True;
        _age.Properties.NullValuePrompt = "isteğe bağlı";
        // Boş değer, yukarıdaki izin verildikten sonra atanır; yoksa kutu 0 ile açılır ve modele "Yaş: 0" gider
        _age.EditValue = null;
        _warning.Text = PrivacyNotice;
        _suggestedDepartment.Appearance.FontSizeDelta = 5;

        var layout = new TablePanel { Dock = DockStyle.Fill };
        layout.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 100F));
        layout.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 50F));
        layout.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 50F));

        Control suggestionPanel = BuildSuggestionPanel();
        Control summaryPanel = BuildSummaryPanel();
        layout.Controls.Add(suggestionPanel);
        layout.Controls.Add(summaryPanel);
        layout.SetCell(suggestionPanel, 0, 0);
        layout.SetCell(summaryPanel, 0, 1);
        Controls.Add(layout);

        AddActions("Asistan",
            new ModuleAction("Öneriyle Randevu Ver", Icons.Appointment, CreateAppointmentAsync)
            {
                RequiredPermission = Permission.ManageAppointments,
                CanExecute = () => _suggestion is not null
            },
            new ModuleAction("Özeti Kopyala", Icons.Copy, CopySummaryAsync)
            {
                CanExecute = () => _summary.Text.Length > 0
            },
            new ModuleAction("Temizle", Icons.Delete, ClearAsync));
    }

    public override string Title => "Yapay Zekâ Asistanı";

    public override ModuleTheme Theme => ModuleTheme.Assistant;

    public override Permission? RequiredPermission => Permission.UseAiAssistant;

    public override string StatusText => "Yapay zekâ önerileri tanı yerine geçmez.";

    protected override string Description => "Şikâyete göre bölüm önerir, doktor notunu hastanın diline çevirir";

    public override Task RefreshAsync() => Task.CompletedTask;

    private static LabelControl CreateResultLabel()
    {
        var label = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Vertical, Text = " " };
        label.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        return label;
    }

    private static GroupControl CreatePanel(string title, out LayoutControl layout)
    {
        layout = new LayoutControl { Dock = DockStyle.Fill, AllowCustomization = false };
        layout.Root.GroupBordersVisible = false;
        layout.Root.EnableIndentsWithoutBorders = DefaultBoolean.True;
        layout.OptionsItemText.TextAlignMode = TextAlignMode.AutoSize;

        var panel = new GroupControl { Text = title, Dock = DockStyle.Fill };
        panel.Controls.Add(layout);
        return panel;
    }

    private static LayoutControlItem AddItem(LayoutControl layout, string caption, Control control)
    {
        LayoutControlItem item = layout.AddItem(caption, control);
        item.TextVisible = caption.Length > 0;
        return item;
    }

    /// <summary>Çok satırlı alan ekler. Panel büyüdükçe alan da büyür, ama verilen yüksekliğin altına inmez.</summary>
    private static void AddMemo(LayoutControl layout, string caption, MemoEdit memo, int minHeight)
    {
        LayoutControlItem item = AddItem(layout, caption, memo);
        item.TextLocation = Locations.Top;
        item.SizeConstraintsType = SizeConstraintsType.Custom;
        item.MinSize = new Size(200, minHeight);
        item.MaxSize = Size.Empty;
    }

    private GroupControl BuildSuggestionPanel()
    {
        GroupControl panel = CreatePanel("Akıllı Semptom ve Bölüm Yönlendirme", out LayoutControl layout);

        AddMemo(layout, "Hastanın şikâyeti", _complaint, 90);
        LayoutControlItem age = AddItem(layout, "Yaş", _age);
        layout.AddItem("Cinsiyet", _gender, age, InsertType.Right);
        AddItem(layout, string.Empty, new AiButton("Bölüm Öner", SuggestDepartmentAsync));
        AddItem(layout, string.Empty, _suggestedDepartment);
        AddItem(layout, string.Empty, _urgency);
        AddMemo(layout, "Gerekçe", _reason, 80);
        AddMemo(layout, "Öneri", _advice, 80);
        AddItem(layout, string.Empty, _warning);
        return panel;
    }

    private GroupControl BuildSummaryPanel()
    {
        GroupControl panel = CreatePanel("Hasta Dostu Muayene Özeti", out LayoutControl layout);

        AddItem(layout, "Tanı", _diagnosis);
        AddMemo(layout, "Doktor notları", _doctorNotes, 100);
        AddMemo(layout, "Tedavi planı", _treatmentPlan, 75);
        AddItem(layout, string.Empty, new AiButton("Hasta Özeti Hazırla", CreateSummaryAsync));
        AddMemo(layout, "Hastanın anlayacağı özet", _summary, 140);
        return panel;
    }

    private async Task SuggestDepartmentAsync(CancellationToken cancellationToken)
    {
        ShowSuggestion(null);

        var input = new SymptomInput
        {
            Complaint = _complaint.Text,
            Age = _age.EditValue is null ? null : (int)_age.Value,
            Gender = (Gender)_gender.EditValue
        };
        OperationResult<DepartmentSuggestion> result = await Services.RunAsync(
            (IAiAssistantService service) => service.SuggestDepartmentAsync(input, cancellationToken));

        if (IsDisposed || cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (result.IsSuccess)
        {
            ShowSuggestion(result.Value);
        }
        else
        {
            Messages.ShowError(this, result.ErrorMessage);
        }
    }

    private void ShowSuggestion(DepartmentSuggestion? suggestion)
    {
        _suggestion = suggestion;
        _suggestedDepartment.Text = suggestion?.DepartmentName ?? " ";
        _reason.Text = suggestion?.Reason;
        _advice.Text = suggestion?.Advice;

        if (suggestion is null)
        {
            // Önceki şikâyete ait uyarı (ör. 112) yeni şikâyetin yanında kalmamalıdır
            _urgency.Text = " ";
            _warning.Text = PrivacyNotice;
            _warning.Appearance.FontStyleDelta = FontStyle.Regular;
        }
        else
        {
            // Renkli işaret yanında aciliyet her zaman yazıyla da belirtilir
            _urgency.AllowHtmlString = true;
            string color = ColorTranslator.ToHtml(StatusColors.Get(suggestion.Urgency));
            _urgency.Text = $"<size=+5><color={color}>●</color></size> Aciliyet: <b>{suggestion.Urgency.GetDisplayName()}</b>";
            _warning.Text = suggestion.Warning;
            _warning.Appearance.FontStyleDelta =
                suggestion.Urgency == UrgencyLevel.Emergency ? FontStyle.Bold : FontStyle.Regular;
        }

        NotifyStateChanged();
    }

    private async Task CreateSummaryAsync(CancellationToken cancellationToken)
    {
        var input = new ExaminationInput
        {
            Diagnosis = _diagnosis.Text,
            DoctorNotes = _doctorNotes.Text,
            TreatmentPlan = _treatmentPlan.Text
        };
        OperationResult<string> result = await Services.RunAsync(
            (IAiAssistantService service) => service.CreatePatientSummaryAsync(input, cancellationToken));

        if (IsDisposed || cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (result.IsSuccess)
        {
            _summary.Text = result.Value;
            NotifyStateChanged();
        }
        else
        {
            Messages.ShowError(this, result.ErrorMessage);
        }
    }

    private Task CreateAppointmentAsync()
    {
        if (_suggestion is null)
        {
            return Task.CompletedTask;
        }

        using var dialog = new AppointmentDialog(Services, new AppointmentDraft
        {
            DepartmentId = _suggestion.DepartmentId,
            Complaint = _complaint.Text
        });
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            Messages.ShowInfo(this, "Randevu oluşturuldu.");
        }

        return Task.CompletedTask;
    }

    private Task CopySummaryAsync()
    {
        Clipboard.SetText(_summary.Text);
        return Task.CompletedTask;
    }

    private Task ClearAsync()
    {
        _complaint.Text = _diagnosis.Text = _doctorNotes.Text = _treatmentPlan.Text = _summary.Text = string.Empty;
        _age.EditValue = null;
        _gender.EditValue = Gender.Unspecified;
        ShowSuggestion(null);
        return Task.CompletedTask;
    }
}
