using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Exceptions;
using HospitalAutomation.Entities.Validation;

namespace HospitalAutomation.Entities;

/// <summary>
/// Uygulamaya giriş yapabilen personel hesabı. Parolanın kendisi hiçbir yerde tutulmaz;
/// yalnızca geri çevrilemeyen özeti (hash) saklanır.
/// </summary>
public class User : BaseEntity
{
    private string _username = string.Empty;
    private string _fullName = string.Empty;
    private string _passwordHash = string.Empty;

    private User()
    {
    }

    public User(string username, string fullName, string passwordHash, UserRole role, int? doctorId = null)
    {
        Username = username;
        FullName = fullName;
        PasswordHash = passwordHash;
        AssignRole(role, doctorId);
    }

    /// <summary>Giriş adı; büyük harfle yazılsa da küçük harfle saklanır.</summary>
    public string Username
    {
        get => _username;
        set => _username = Guard.Username(value);
    }

    public string FullName
    {
        get => _fullName;
        set => _fullName = Guard.PersonName(value, "Ad soyad", EntityLimits.UserFullNameMax);
    }

    public string PasswordHash
    {
        get => _passwordHash;
        set => _passwordHash = Guard.RequiredText(value, "Parola", EntityLimits.PasswordHashMax);
    }

    public UserRole Role { get; private set; }

    /// <summary>Doktor hesaplarında, hesabın ait olduğu doktor kaydı; diğer rollerde boştur.</summary>
    public int? DoctorId { get; private set; }

    public Doctor? Doctor { get; private set; }

    /// <summary>Onaylanmamış hesapla giriş yapılamaz. Her hesap onaysız başlar.</summary>
    public bool IsApproved { get; private set; }

    public DateTime? LastLoginAt { get; private set; }

    public override string DisplayName => FullName;

    /// <summary>Rolü ve doktor bağlantısını birlikte değiştirir; böylece ikisi birbiriyle çelişemez.</summary>
    public void AssignRole(UserRole role, int? doctorId = null)
    {
        Guard.DefinedEnum(role, "Rol", nameof(Role));

        if (role == UserRole.Doctor && doctorId is not > 0)
        {
            throw new EntityValidationException(nameof(DoctorId), "Doktor hesabının hangi doktora ait olduğu seçilmelidir.");
        }

        Role = role;
        DoctorId = role == UserRole.Doctor ? doctorId : null;
    }

    public void Approve() => IsApproved = true;

    public void RecordLogin(DateTime time) => LastLoginAt = time;
}
