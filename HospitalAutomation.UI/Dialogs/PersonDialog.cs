using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Doktor ve hasta pencerelerinde ortak olan kişi alanları.</summary>
public abstract class PersonDialog<TService, TEntity, TInput> : CrudDialog<TService, TEntity, TInput>
    where TService : class, ICrudService<TEntity, TInput>
    where TEntity : Person
    where TInput : PersonInput
{
    private readonly TextEdit _firstName = Editors.CreateText(EntityLimits.PersonNameMax);
    private readonly TextEdit _lastName = Editors.CreateText(EntityLimits.PersonNameMax);
    private readonly TextEdit _identityNumber = Editors.CreateDigits(EntityLimits.IdentityNumberLength, "11 haneli");
    private readonly TextEdit _phone = Editors.CreateDigits(EntityLimits.PhoneLength, "05xxxxxxxxx");
    private readonly TextEdit _email = Editors.CreateText(EntityLimits.EmailMax, "isteğe bağlı");

    protected PersonDialog(
        ServiceRunner services, ModuleTheme theme, string entityName, TEntity? person, Size size)
        : base(services, theme, entityName, person, size)
    {
        if (person is not null)
        {
            _firstName.Text = person.FirstName;
            _lastName.Text = person.LastName;
            _identityNumber.Text = person.IdentityNumber;
            _phone.Text = person.Phone;
            _email.Text = person.Email;
        }

        LayoutControlItem firstName = AddEditor("Ad", _firstName, nameof(PersonInput.FirstName));
        AddEditor("Soyad", _lastName, nameof(PersonInput.LastName), firstName);
        LayoutControlItem identityNumber =
            AddEditor("T.C. kimlik no", _identityNumber, nameof(PersonInput.IdentityNumber));
        AddEditor("Telefon", _phone, nameof(PersonInput.Phone), identityNumber);
        AddEditor("E-posta", _email, nameof(PersonInput.Email));
    }

    /// <summary>Doktora veya hastaya özgü alanları okur. Ortak alanları bu sınıf ekler.</summary>
    protected abstract TInput ReadDetails();

    protected sealed override TInput ReadInput() => ReadDetails() with
    {
        FirstName = _firstName.Text,
        LastName = _lastName.Text,
        IdentityNumber = _identityNumber.Text,
        Phone = _phone.Text,
        Email = _email.Text
    };
}
