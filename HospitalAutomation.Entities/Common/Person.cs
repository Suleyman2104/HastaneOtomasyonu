using HospitalAutomation.Entities.Validation;

namespace HospitalAutomation.Entities.Common;

/// <summary>
/// Doktor ve hastanın ortak kişisel bilgilerini tutan soyut sınıf.
/// Setter'lar geçersiz değerleri reddeder, bu nedenle hatalı bilgiyle kişi oluşturulamaz.
/// </summary>
public abstract class Person : BaseEntity
{
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _identityNumber = string.Empty;
    private string _phone = string.Empty;
    private string? _email;

    /// <summary>Entity Framework Core'un kayıtları okurken kullandığı kurucu.</summary>
    protected Person()
    {
    }

    protected Person(string firstName, string lastName, string identityNumber, string phone)
    {
        FirstName = firstName;
        LastName = lastName;
        IdentityNumber = identityNumber;
        Phone = phone;
    }

    public string FirstName
    {
        get => _firstName;
        set => _firstName = Guard.PersonName(value, "Ad");
    }

    public string LastName
    {
        get => _lastName;
        set => _lastName = Guard.PersonName(value, "Soyad");
    }

    /// <summary>T.C. kimlik numarası.</summary>
    public string IdentityNumber
    {
        get => _identityNumber;
        set => _identityNumber = Guard.IdentityNumber(value);
    }

    /// <summary>Telefon numarası; hangi biçimde girilirse girilsin 05321234567 olarak saklanır.</summary>
    public string Phone
    {
        get => _phone;
        set => _phone = Guard.Phone(value);
    }

    public string? Email
    {
        get => _email;
        set => _email = Guard.OptionalEmail(value);
    }

    public string FullName => $"{FirstName} {LastName}";

    public override string DisplayName => FullName;
}
