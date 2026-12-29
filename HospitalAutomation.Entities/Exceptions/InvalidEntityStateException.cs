namespace HospitalAutomation.Entities.Exceptions;

/// <summary>
/// Nesnenin o anki durumu istenen işleme izin vermediğinde fırlatılır
/// (ör. iptal edilmiş bir randevunun tamamlanmaya çalışılması).
/// </summary>
public sealed class InvalidEntityStateException : DomainException
{
    public InvalidEntityStateException(string message) : base(message)
    {
    }
}
