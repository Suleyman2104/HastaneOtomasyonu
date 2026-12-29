using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;

namespace HospitalAutomation.Business.Abstract;

/// <summary>Yapay zekâ destekli özellikler.</summary>
public interface IAiAssistantService
{
    /// <summary>Akıllı semptom yönlendirme: şikâyete uygun bölümü ve aciliyet düzeyini önerir.</summary>
    Task<OperationResult<DepartmentSuggestion>> SuggestDepartmentAsync(
        SymptomInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Muayene özeti: doktorun notlarını hastanın anlayabileceği bir metne dönüştürür.
    /// Metin kaydedilmez; doktor kontrol ettikten sonra muayene kaydıyla birlikte kaydedilir.
    /// </summary>
    Task<OperationResult<string>> CreatePatientSummaryAsync(
        ExaminationInput examination, CancellationToken cancellationToken = default);
}
