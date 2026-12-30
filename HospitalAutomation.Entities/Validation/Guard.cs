using System.Runtime.CompilerServices;
using HospitalAutomation.Entities.Exceptions;

namespace HospitalAutomation.Entities.Validation;

/// <summary>
/// Property setter'larının kullandığı koruma metotları. Değer geçerliyse temizlenmiş hâlini döndürür,
/// değilse <see cref="EntityValidationException"/> fırlatır. Property adı derleyici tarafından doldurulur.
/// </summary>
internal static class Guard
{
    public static string RequiredText(
        string? value, string label, int maxLength, [CallerMemberName] string propertyName = "")
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new EntityValidationException(propertyName, $"{label} alanı boş bırakılamaz.");
        }

        return WithinLength(value.Trim(), label, maxLength, propertyName);
    }

    /// <summary>Boş bırakılabilen metin; boşluklardan ibaret değerler <c>null</c> olarak saklanır.</summary>
    public static string? OptionalText(
        string? value, string label, int maxLength, [CallerMemberName] string propertyName = "") =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : WithinLength(value.Trim(), label, maxLength, propertyName);

    public static string PersonName(string? value, string label, [CallerMemberName] string propertyName = "") =>
        PersonName(value, label, EntityLimits.PersonNameMax, propertyName);

    public static string PersonName(
        string? value, string label, int maxLength, [CallerMemberName] string propertyName = "")
    {
        string name = RequiredText(value, label, maxLength, propertyName).Normalize();
        name = string.Join(' ', name.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        if (name.Length < EntityLimits.PersonNameMin)
        {
            throw new EntityValidationException(
                propertyName, $"{label} en az {EntityLimits.PersonNameMin} karakter olmalıdır.");
        }

        if (!ValidationRules.IsValidPersonName(name))
        {
            throw new EntityValidationException(
                propertyName, $"{label} yalnızca harflerden oluşmalıdır; rakam veya özel karakter içeremez.");
        }

        return name;
    }

    public static string Username(string? value, [CallerMemberName] string propertyName = "")
    {
        string username = ValidationRules.NormalizeUsername(value);

        if (!ValidationRules.IsValidUsername(username))
        {
            throw new EntityValidationException(
                propertyName,
                $"Kullanıcı adı {EntityLimits.UsernameMin}-{EntityLimits.UsernameMax} karakter olmalı; " +
                "Türkçe karakter ve boşluk içermemelidir. Örnek: ayse.yilmaz");
        }

        return username;
    }

    public static string IdentityNumber(string? value, [CallerMemberName] string propertyName = "")
    {
        string number = value?.Trim() ?? string.Empty;

        if (!ValidationRules.HasIdentityNumberFormat(number))
        {
            throw new EntityValidationException(
                propertyName, "T.C. kimlik numarası 11 rakamdan oluşmalı ve 0 ile başlamamalıdır.");
        }

        if (!ValidationRules.IsValidIdentityNumber(number))
        {
            throw new EntityValidationException(
                propertyName, "T.C. kimlik numarası geçersiz. Lütfen rakamları kontrol ediniz.");
        }

        return number;
    }

    public static string Phone(string? value, [CallerMemberName] string propertyName = "")
    {
        if (!ValidationRules.TryNormalizePhone(value, out string normalized))
        {
            throw new EntityValidationException(
                propertyName, "Telefon numarası geçersiz. Örnek: 0532 123 45 67");
        }

        return normalized;
    }

    public static string? OptionalEmail(string? value, [CallerMemberName] string propertyName = "")
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        string email = value.Trim();
        if (!ValidationRules.IsValidEmail(email))
        {
            throw new EntityValidationException(
                propertyName, "E-posta adresi geçersiz. Örnek: ad.soyad@ornek.com");
        }

        // Türkçe kültürde "I" harfi "ı" olacağından kültürden bağımsız dönüşüm kullanılır.
        return email.ToLowerInvariant();
    }

    public static int Range(
        int value, string label, int min, int max, [CallerMemberName] string propertyName = "")
    {
        if (value < min || value > max)
        {
            throw new EntityValidationException(
                propertyName, $"{label} {min} ile {max} arasında olmalıdır.");
        }

        return value;
    }

    /// <summary>İlişkili kaydın gerçekten seçildiğini (kimliğinin pozitif olduğunu) doğrular.</summary>
    public static int RequiredReference(
        int value, string label, [CallerMemberName] string propertyName = "")
    {
        if (value <= 0)
        {
            throw new EntityValidationException(propertyName, $"{label} seçilmelidir.");
        }

        return value;
    }

    public static TEnum DefinedEnum<TEnum>(
        TEnum value, string label, [CallerMemberName] string propertyName = "")
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new EntityValidationException(propertyName, $"{label} için geçerli bir seçim yapılmalıdır.");
        }

        return value;
    }

    private static string WithinLength(string value, string label, int maxLength, string propertyName)
    {
        if (value.Length > maxLength)
        {
            throw new EntityValidationException(
                propertyName, $"{label} en fazla {maxLength} karakter olabilir.");
        }

        return value;
    }
}
