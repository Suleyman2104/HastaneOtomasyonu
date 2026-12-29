using System.Data.Common;
using System.Runtime.CompilerServices;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.DataAccess.Exceptions;
using HospitalAutomation.Entities.Exceptions;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

/// <summary>
/// Merkezî hata yönetimi. Tüm servis işlemleri <c>ExecuteAsync</c> içinde çalışır;
/// böylece her metotta ayrı ayrı try/catch yazılmaz ve hatalar tek yerden mesaja çevrilir.
/// </summary>
public abstract class ServiceBase
{
    private readonly ILogger _logger;

    protected ServiceBase(ILogger logger)
    {
        _logger = logger;
    }

    protected async Task<OperationResult<T>> ExecuteAsync<T>(
        Func<Task<T>> operation, [CallerMemberName] string operationName = "")
    {
        try
        {
            return OperationResult<T>.Success(await operation());
        }
        catch (Exception exception)
        {
            (string message, string? propertyName) = Describe(exception, operationName);
            return OperationResult<T>.Failure(message, propertyName);
        }
    }

    protected async Task<OperationResult> ExecuteAsync(
        Func<Task> operation, [CallerMemberName] string operationName = "")
    {
        try
        {
            await operation();
            return OperationResult.Success();
        }
        catch (Exception exception)
        {
            (string message, string? propertyName) = Describe(exception, operationName);
            return OperationResult.Failure(message, propertyName);
        }
    }

    /// <summary>
    /// Hatayı kullanıcı mesajına çevirir. Kullanıcı hataları günlüğe yazılmaz;
    /// altyapı hataları ve beklenmeyen hatalar ayrıntısıyla kaydedilir.
    /// </summary>
    private (string Message, string? PropertyName) Describe(Exception exception, string operationName)
    {
        switch (exception)
        {
            case EntityValidationException validation:
                return (validation.Message, validation.PropertyName);

            case BusinessRuleException rule:
                return (rule.Message, rule.PropertyName);

            case DomainException domain:
                return (domain.Message, null);

            case DuplicateRecordException or RecordInUseException:
                return (exception.Message, null);

            case OperationCanceledException:
                return ("İşlem iptal edildi.", null);

            case DataAccessException or AiServiceException:
                _logger.LogWarning(exception, "{Operation} tamamlanamadı.", operationName);
                return (exception.Message, null);

            case var _ when IsDatabaseFailure(exception):
                _logger.LogError(exception, "{Operation} sırasında veritabanına ulaşılamadı.", operationName);
                return ("Veritabanına ulaşılamıyor. Sunucunun çalıştığını kontrol edip tekrar deneyiniz.", null);

            default:
                _logger.LogError(exception, "{Operation} sırasında beklenmeyen hata oluştu.", operationName);
                return ("Beklenmeyen bir hata oluştu. İşlem tamamlanamadı.", null);
        }
    }

    // Entity Framework Core, bağlantı hatalarını başka bir hatanın içine sarabilir.
    private static bool IsDatabaseFailure(Exception? exception)
    {
        for (; exception is not null; exception = exception.InnerException)
        {
            if (exception is DbException)
            {
                return true;
            }
        }

        return false;
    }
}
