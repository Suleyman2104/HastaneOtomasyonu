using System.Text.RegularExpressions;

namespace HospitalAutomation.Business.Ai;

/// <summary>Dış servise gönderilecek metindeki kimlik numarası, telefon ve e-posta bilgilerini gizler.</summary>
internal static class SensitiveDataMasker
{
    private static readonly (Regex Pattern, string Replacement)[] Rules =
    [
        (new Regex(@"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}"), "[e-posta]"),
        (new Regex(@"(?<!\d)[1-9]\d{10}(?!\d)"), "[kimlik no]"),
        (new Regex(@"(?<!\d)(?:(?:(?:\+|00)?90|0)[ (]*|\()?[2-5]\d{2}[ )\-.]*\d{3}[ \-.]*\d{2}[ \-.]*\d{2}(?!\d)"), "[telefon]")
    ];

    public static string Mask(string text) =>
        Rules.Aggregate(text, (current, rule) => rule.Pattern.Replace(current, rule.Replacement));
}
