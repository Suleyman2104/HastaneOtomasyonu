namespace HospitalAutomation.Business.Exceptions;

/// <summary>Oturumu açık kullanıcının rolü istenen işleme izin vermediğinde fırlatılır.</summary>
public sealed class AccessDeniedException : BusinessRuleException
{
    public AccessDeniedException(string message) : base(message)
    {
    }
}
