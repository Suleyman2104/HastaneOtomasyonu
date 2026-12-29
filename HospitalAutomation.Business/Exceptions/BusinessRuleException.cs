using HospitalAutomation.Entities.Exceptions;

namespace HospitalAutomation.Business.Exceptions;

/// <summary>Birden fazla kaydı ilgilendiren bir hastane kuralı ihlal edildiğinde fırlatılır.</summary>
public class BusinessRuleException : DomainException
{
    public BusinessRuleException(string message, string? propertyName = null) : base(message)
    {
        PropertyName = propertyName;
    }

    /// <summary>Hata belirli bir alandan kaynaklanıyorsa o alanın adı.</summary>
    public string? PropertyName { get; }
}
