namespace HospitalAutomation.Business.Exceptions;

/// <summary>Yapay zekâ servisi kullanılamadığında veya beklenen yanıtı vermediğinde fırlatılır.</summary>
public sealed class AiServiceException : Exception
{
    public AiServiceException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}
