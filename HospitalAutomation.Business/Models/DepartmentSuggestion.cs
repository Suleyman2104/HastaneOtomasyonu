namespace HospitalAutomation.Business.Models;

/// <summary>Yapay zekânın şikâyete göre önerdiği bölüm ve aciliyet düzeyi.</summary>
/// <param name="DepartmentId">Önerilen bölümün kimliği; randevu formunda doğrudan seçilebilir.</param>
/// <param name="DepartmentName">Önerilen bölümün adı.</param>
/// <param name="Urgency">Aciliyet düzeyi.</param>
/// <param name="Reason">Önerinin gerekçesi.</param>
/// <param name="Advice">Hastaya yönelik kısa tavsiye.</param>
public sealed record DepartmentSuggestion(
    int DepartmentId, string DepartmentName, UrgencyLevel Urgency, string Reason, string Advice)
{
    /// <summary>Öneriyle birlikte gösterilmesi gereken uyarı.</summary>
    public string Warning => Urgency == UrgencyLevel.Emergency
        ? "ACİL DURUM OLABİLİR: Randevu beklemeyiniz, 112'yi arayınız veya en yakın acil servise başvurunuz."
        : "Bu öneri yapay zekâ tarafından üretilmiştir ve tanı yerine geçmez. Son kararı sağlık personeli verir.";
}
