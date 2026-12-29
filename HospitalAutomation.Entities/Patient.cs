using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Exceptions;
using HospitalAutomation.Entities.Validation;

namespace HospitalAutomation.Entities;

/// <summary>Hastaneye kayıtlı hasta.</summary>
public class Patient : Person
{
    private readonly List<Appointment> _appointments = [];
    private DateTime _birthDate;
    private Gender _gender = Gender.Unspecified;
    private BloodType _bloodType = BloodType.Unknown;
    private string? _address;

    private Patient()
    {
    }

    public Patient(
        string firstName,
        string lastName,
        string identityNumber,
        string phone,
        DateTime birthDate,
        Gender gender)
        : base(firstName, lastName, identityNumber, phone)
    {
        BirthDate = birthDate;
        Gender = gender;
    }

    public DateTime BirthDate
    {
        get => _birthDate;
        set => _birthDate = ValidateBirthDate(value.Date);
    }

    public Gender Gender
    {
        get => _gender;
        set => _gender = Guard.DefinedEnum(value, "Cinsiyet");
    }

    public BloodType BloodType
    {
        get => _bloodType;
        set => _bloodType = Guard.DefinedEnum(value, "Kan grubu");
    }

    public string? Address
    {
        get => _address;
        set => _address = Guard.OptionalText(value, "Adres", EntityLimits.AddressMax);
    }

    public int Age => CalculateAge(BirthDate, DateTime.Today);

    public IReadOnlyCollection<Appointment> Appointments => _appointments;

    private static DateTime ValidateBirthDate(DateTime birthDate)
    {
        if (birthDate > DateTime.Today)
        {
            throw new EntityValidationException(nameof(BirthDate), "Doğum tarihi gelecekte olamaz.");
        }

        if (CalculateAge(birthDate, DateTime.Today) > EntityLimits.MaxAge)
        {
            throw new EntityValidationException(nameof(BirthDate), "Geçerli bir doğum tarihi giriniz.");
        }

        return birthDate;
    }

    private static int CalculateAge(DateTime birthDate, DateTime today)
    {
        int age = today.Year - birthDate.Year;
        return birthDate > today.AddYears(-age) ? age - 1 : age;
    }
}
