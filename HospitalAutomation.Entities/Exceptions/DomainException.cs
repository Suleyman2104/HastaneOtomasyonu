namespace HospitalAutomation.Entities.Exceptions;

/// <summary>
/// Hastane kurallarının ihlalinden doğan tüm hataların ortak tabanı.
/// Mesajları kullanıcıya doğrudan gösterilebilecek şekilde yazılır.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }
}
