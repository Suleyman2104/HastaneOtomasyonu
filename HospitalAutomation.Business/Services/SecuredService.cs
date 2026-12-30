using System.Runtime.CompilerServices;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Security;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

/// <summary>
/// Yetki gerektiren servislerin temel sınıfı. Yetki, işlemden önce burada denetlenir; bu nedenle
/// ekranda bir düğme yanlışlıkla açık kalsa bile yetkisiz işlem yapılamaz.
/// </summary>
public abstract class SecuredService : ServiceBase
{
    protected SecuredService(IUserSession session, ILogger logger) : base(logger)
    {
        Session = session;
    }

    protected IUserSession Session { get; }

    /// <param name="permission">Gereken yetki; <c>null</c> ise oturumun açık olması yeterlidir.</param>
    /// <param name="operation">Yetki varsa yapılacak işlem.</param>
    /// <param name="operationName">Hata günlüğüne yazılacak ad; derleyici doldurur.</param>
    protected Task<OperationResult<T>> ExecuteAsync<T>(
        Permission? permission, Func<Task<T>> operation, [CallerMemberName] string operationName = "") =>
        ExecuteAsync(
            () =>
            {
                EnsureAllowed(permission);
                return operation();
            },
            operationName);

    /// <inheritdoc cref="ExecuteAsync{T}(Permission?, Func{Task{T}}, string)"/>
    protected Task<OperationResult> ExecuteAsync(
        Permission? permission, Func<Task> operation, [CallerMemberName] string operationName = "") =>
        ExecuteAsync(
            () =>
            {
                EnsureAllowed(permission);
                return operation();
            },
            operationName);

    private void EnsureAllowed(Permission? permission)
    {
        if (permission is { } required)
        {
            Session.Demand(required);
        }
        else
        {
            Session.DemandSignedIn();
        }
    }
}
