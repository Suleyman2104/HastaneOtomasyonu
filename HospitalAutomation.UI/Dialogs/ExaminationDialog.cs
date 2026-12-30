using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>
/// Muayene kaydı ve reçete. Doktor notlarından yapay zekâ ile hasta için sade bir özet de üretilebilir;
/// özet kaydedilmeden önce doktor tarafından düzeltilebilir.
/// </summary>
public sealed class ExaminationDialog : EditDialog
{
    private readonly Appointment _appointment;
    private readonly BindingList<PrescriptionLine> _prescriptions = [];
    private readonly GridView _prescriptionView;
    private readonly TextEdit _diagnosis = Editors.CreateText(EntityLimits.DiagnosisMax);
    private readonly MemoEdit _doctorNotes = Editors.CreateMemo(EntityLimits.DoctorNotesMax);
    private readonly MemoEdit _treatmentPlan = Editors.CreateMemo(EntityLimits.TreatmentPlanMax);
    private readonly MemoEdit _patientSummary = Editors.CreateMemo(
        EntityLimits.PatientSummaryMax, "Hastanın anlayacağı dilde özet. Kendiniz yazabilir veya yapay zekâya hazırlatabilirsiniz.");

    /// <param name="services">Servis çağrılarını yapan yardımcı.</param>
    /// <param name="appointment">Hasta, doktor ve varsa muayene kaydıyla birlikte yüklenmiş randevu.</param>
    public ExaminationDialog(ServiceRunner services, Appointment appointment)
        : base(services, ModuleTheme.Doctors, $"Muayene - {appointment.Patient?.FullName}", new Size(980, 680))
    {
        _appointment = appointment;

        if (appointment.MedicalRecord is { } record)
        {
            _diagnosis.Text = record.Diagnosis;
            _doctorNotes.Text = record.DoctorNotes;
            _treatmentPlan.Text = record.TreatmentPlan;
            _patientSummary.Text = record.PatientSummary;
            foreach (Prescription prescription in record.Prescriptions)
            {
                _prescriptions.Add(PrescriptionLine.From(prescription));
            }
        }

        FormLayout.OptionsItemText.TextAlignMode = TextAlignMode.AutoSize;
        AddControl(string.Empty, CreateHeader(appointment));
        AddEditor("Tanı", _diagnosis, nameof(ExaminationInput.Diagnosis));

        LayoutControlItem notes = AddEditor("Doktor notları", _doctorNotes, nameof(ExaminationInput.DoctorNotes));
        LayoutControlItem summary =
            AddEditor("Hasta için özet", _patientSummary, nameof(ExaminationInput.PatientSummary), notes);
        LayoutControlItem treatment = AddEditor(
            "Tedavi planı", _treatmentPlan, nameof(ExaminationInput.TreatmentPlan), notes, InsertType.Bottom);
        treatment.SizeConstraintsType = SizeConstraintsType.Custom;
        treatment.MinSize = new Size(200, 100);
        treatment.MaxSize = new Size(0, 100);
        AddControl(string.Empty, new AiButton("Yapay Zekâ ile Özet Hazırla", CreateSummaryAsync), summary, InsertType.Bottom);

        GridControl grid = CreatePrescriptionGrid(out _prescriptionView);
        LayoutControlItem prescriptions = AddControl("Reçete (ilaç eklemek için boş satıra yazınız)", grid);
        prescriptions.TextLocation = DevExpress.Utils.Locations.Top;
        prescriptions.SizeConstraintsType = SizeConstraintsType.Custom;
        prescriptions.MinSize = new Size(400, 190);
        prescriptions.MaxSize = new Size(0, 190);

        var removeButton = new SimpleButton { Text = "Seçili İlacı Çıkar" };
        removeButton.Click += (_, _) => _prescriptionView.DeleteSelectedRows();
        LayoutControlItem remove = AddControl(string.Empty, removeButton);
        remove.SizeConstraintsType = SizeConstraintsType.Custom;
        remove.MinSize = remove.MaxSize = new Size(160, 32);

        _prescriptions.ListChanged += (_, _) => MarkDirty();
    }

    protected override async Task<OperationResult> SaveAsync()
    {
        ExaminationInput input = ReadInput();
        return await Services.RunAsync((IExaminationService service) => _appointment.MedicalRecord is null
            ? service.CompleteAsync(_appointment.Id, input)
            : service.UpdateAsync(_appointment.Id, input));
    }

    private static LabelControl CreateHeader(Appointment appointment)
    {
        Patient? patient = appointment.Patient;
        string complaint = string.IsNullOrWhiteSpace(appointment.Complaint) ? "belirtilmemiş" : appointment.Complaint;

        return new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Text = $"{patient?.FullName}, {patient?.Age} yaşında   •   {appointment.Doctor?.DisplayName}   •   " +
                   $"{appointment.AppointmentDate:dd MMMM yyyy HH:mm}{Environment.NewLine}Şikâyet: {complaint}"
        };
    }

    private GridControl CreatePrescriptionGrid(out GridView view)
    {
        var grid = new GridControl { DataSource = _prescriptions };
        view = new GridView(grid);
        grid.MainView = view;

        view.OptionsBehavior.AutoPopulateColumns = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom;
        view.OptionsCustomization.AllowFilter = false;
        view.OptionsMenu.EnableColumnMenu = false;

        AddTextColumn(view, "İlaç", nameof(PrescriptionLine.MedicationName), 200, EntityLimits.MedicationNameMax);
        AddTextColumn(view, "Doz", nameof(PrescriptionLine.Dosage), 90, EntityLimits.DosageMax);
        AddTextColumn(view, "Kullanım", nameof(PrescriptionLine.Frequency), 160, EntityLimits.FrequencyMax);

        var duration = new RepositoryItemSpinEdit
        {
            IsFloatValue = false,
            MinValue = EntityLimits.PrescriptionDaysMin,
            MaxValue = EntityLimits.PrescriptionDaysMax
        };
        AddColumn(view, "Süre (gün)", nameof(PrescriptionLine.DurationDays), 80, duration);
        AddTextColumn(view, "Açıklama", nameof(PrescriptionLine.Instructions), 260, EntityLimits.InstructionsMax);
        return grid;
    }

    private static void AddTextColumn(GridView view, string caption, string fieldName, int width, int maxLength) =>
        AddColumn(view, caption, fieldName, width, new RepositoryItemTextEdit { MaxLength = maxLength });

    private static void AddColumn(GridView view, string caption, string fieldName, int width, RepositoryItem editor)
    {
        view.GridControl.RepositoryItems.Add(editor);
        view.Columns.Add(new GridColumn
        {
            Caption = caption,
            FieldName = fieldName,
            Width = width,
            ColumnEdit = editor,
            Visible = true,
            VisibleIndex = view.Columns.Count
        });
    }

    private ExaminationInput ReadInput()
    {
        // Tabloda yazılmakta olan hücre de sonuca dahil edilir
        _prescriptionView.CloseEditor();
        _prescriptionView.UpdateCurrentRow();

        return new ExaminationInput
        {
            Diagnosis = _diagnosis.Text,
            DoctorNotes = _doctorNotes.Text,
            TreatmentPlan = _treatmentPlan.Text,
            PatientSummary = _patientSummary.Text,
            Prescriptions = _prescriptions.Where(line => !line.IsEmpty).Select(line => line.ToInput()).ToList()
        };
    }

    private async Task CreateSummaryAsync(CancellationToken cancellationToken)
    {
        if (_patientSummary.Text.Length > 0 && !Messages.Confirm(this, "Mevcut özetin yerine yenisi yazılsın mı?"))
        {
            return;
        }

        ExaminationInput input = ReadInput();
        OperationResult<string> result = await Services.RunAsync(
            (IAiAssistantService service) => service.CreatePatientSummaryAsync(input, cancellationToken));

        if (IsDisposed || cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (result.IsSuccess)
        {
            _patientSummary.Text = result.Value;
        }
        else
        {
            Messages.ShowError(this, result.ErrorMessage);
        }
    }
}
