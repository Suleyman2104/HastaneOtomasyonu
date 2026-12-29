namespace HospitalAutomation.Entities.Exceptions;

/// <summary>Bir property'ye geçersiz değer atanmak istendiğinde fırlatılır.</summary>
public sealed class EntityValidationException : DomainException
{
    public EntityValidationException(string propertyName, string message) : base(message)
    {
        PropertyName = propertyName;
    }

    /// <summary>Hatalı property'nin adı; arayüz, hatayı ilgili kutunun yanında gösterebilir.</summary>
    public string PropertyName { get; }
}
