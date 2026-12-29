namespace HospitalAutomation.DataAccess.Exceptions;

/// <summary>
/// Kaydetme sırasında veritabanından dönen hataların, kullanıcıya gösterilebilecek mesaj taşıyan karşılığı.
/// Üst katmanlar bu sayede Entity Framework Core'un kendi hata sınıflarına bağımlı kalmaz.
/// </summary>
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
