using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

public sealed class PatientDialog : PersonDialog<IPatientService, Patient, PatientInput>
{
    private readonly DateEdit _birthDate;
    private readonly ImageComboBoxEdit _gender;
    private readonly ImageComboBoxEdit _bloodType;
    private readonly MemoEdit _address = Editors.CreateMemo(EntityLimits.AddressMax);

    public PatientDialog(ServiceRunner services, Patient? patient)
        : base(services, ModuleTheme.Patients, "Hasta", patient, new Size(620, 400))
    {
        _birthDate = Editors.CreateDate(patient?.BirthDate);
        _birthDate.Properties.MaxValue = DateTime.Today;
        _gender = Editors.CreateEnum(patient?.Gender ?? Gender.Unspecified);
        _bloodType = Editors.CreateEnum(patient?.BloodType ?? BloodType.Unknown);
        _address.Text = patient?.Address;

        LayoutControlItem birthDate = AddEditor("Doğum tarihi", _birthDate, nameof(PatientInput.BirthDate));
        AddEditor("Cinsiyet", _gender, nameof(PatientInput.Gender), birthDate);
        AddEditor("Kan grubu", _bloodType, nameof(PatientInput.BloodType));
        AddEditor("Adres", _address, nameof(PatientInput.Address));
    }

    protected override PatientInput ReadDetails() => new()
    {
        BirthDate = _birthDate.EditValue as DateTime?,
        Gender = (Gender)_gender.EditValue,
        BloodType = (BloodType)_bloodType.EditValue,
        Address = _address.Text
    };
}
