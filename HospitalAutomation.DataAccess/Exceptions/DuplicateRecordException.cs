namespace HospitalAutomation.DataAccess.Exceptions;

/// <summary>Benzersiz olması gereken bir değer ikinci kez kaydedilmek istendiğinde fırlatılır.</summary>
public sealed class DuplicateRecordException : DataAccessException
{
    public DuplicateRecordException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
