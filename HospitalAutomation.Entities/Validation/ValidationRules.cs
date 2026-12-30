using System.Text.RegularExpressions;

namespace HospitalAutomation.Entities.Validation;

/// <summary>Hata fırlatmadan "geçerli mi?" sorusunu yanıtlayan, her katmanda kullanılabilen kurallar.</summary>
public static class ValidationRules
{
    // Harf grupları; aralarında tek boşluk, tire, kesme işareti veya kısaltma noktası olabilir.
    private static readonly Regex PersonNamePattern =
        new(@"^\p{L}+(?:(?:\. ?|[ '’\-])\p{L}+)*\.?$", RegexOptions.CultureInvariant);

    private static readonly Regex EmailPattern =
        new(@"^[A-Za-z0-9_%+\-]+(?:\.[A-Za-z0-9_%+\-]+)*@(?:[A-Za-z0-9](?:[A-Za-z0-9\-]*[A-Za-z0-9])?\.)+[A-Za-z]{2,}$",
            RegexOptions.CultureInvariant);

    // Sabit hat (2, 3, 4), cep (5) ve 850'li numaralar; baştaki 0 hariç 10 hane.
    private static readonly Regex NationalPhonePattern =
        new(@"^(?:[2-5][0-9]{9}|850[0-9]{7})$", RegexOptions.CultureInvariant);

    // Harfle başlar; harf, rakam, nokta, tire ve alt çizgi içerebilir.
    private static readonly Regex UsernamePattern =
        new(@"^[a-z][a-z0-9._\-]*$", RegexOptions.CultureInvariant);

    /// <summary>Kullanıcı adını tek biçime getirir. Türkçe kültürde "I" harfi "ı" olacağından kültürden bağımsızdır.</summary>
    public static string NormalizeUsername(string? value) => value?.Trim().ToLowerInvariant() ?? string.Empty;

    public static bool IsValidUsername(string? value) =>
        value is { Length: >= EntityLimits.UsernameMin and <= EntityLimits.UsernameMax }
        && UsernamePattern.IsMatch(value);

    public static bool IsValidPersonName(string? value) =>
        value is not null && PersonNamePattern.IsMatch(value);

    public static bool IsValidEmail(string? value) =>
        value is not null && value.Length <= EntityLimits.EmailMax && EmailPattern.IsMatch(value);

    /// <summary>
    /// T.C. kimlik numarasını resmî algoritmaya göre denetler: 11 rakamdan oluşur, 0 ile başlamaz,
    /// 10. ve 11. haneler önceki hanelerden hesaplanan kontrol basamaklarıdır.
    /// </summary>
    public static bool IsValidIdentityNumber(string? value)
    {
        if (!HasIdentityNumberFormat(value))
        {
            return false;
        }

        int[] digits = value!.Select(c => c - '0').ToArray();
        int oddSum = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
        int evenSum = digits[1] + digits[3] + digits[5] + digits[7];

        int tenthDigit = ((oddSum * 7 - evenSum) % 10 + 10) % 10;
        int eleventhDigit = digits.Take(10).Sum() % 10;

        return digits[9] == tenthDigit && digits[10] == eleventhDigit;
    }

    /// <summary>Yalnızca biçimi denetler: 11 rakam ve ilk hane 0 değil.</summary>
    public static bool HasIdentityNumberFormat(string? value) =>
        value is { Length: EntityLimits.IdentityNumberLength }
        && value[0] != '0'
        && value.All(char.IsAsciiDigit);

    /// <summary>
    /// "+90 (532) 123 45 67" gibi yazımları tek biçime (05321234567) çevirir.
    /// Numara geçersizse <c>false</c> döner.
    /// </summary>
    public static bool TryNormalizePhone(string? value, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        string digits = string.Concat(value.Where(c => !" ()-.".Contains(c)));

        if (digits.StartsWith("+90", StringComparison.Ordinal))
        {
            digits = digits[3..];
        }
        else if (digits.StartsWith("0090", StringComparison.Ordinal))
        {
            digits = digits[4..];
        }
        else if (digits.Length == 12 && digits.StartsWith("90", StringComparison.Ordinal))
        {
            digits = digits[2..];
        }
        else if (digits.StartsWith('0'))
        {
            digits = digits[1..];
        }

        if (!NationalPhonePattern.IsMatch(digits))
        {
            return false;
        }

        normalized = "0" + digits;
        return true;
    }
}
