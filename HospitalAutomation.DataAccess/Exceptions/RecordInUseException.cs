namespace HospitalAutomation.DataAccess.Exceptions;

/// <summary>Başka kayıtların bağlı olduğu bir kayıt silinmek istendiğinde fırlatılır.</summary>
public sealed class RecordInUseException : DataAccessException
{
    public RecordInUseException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
