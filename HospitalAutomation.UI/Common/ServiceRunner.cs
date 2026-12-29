using Microsoft.Extensions.DependencyInjection;

namespace HospitalAutomation.UI.Common;

/// <summary>
/// Ekranların iş katmanını çağırdığı tek nokta. Her işlem için ayrı bir DI kapsamı açar; böylece veritabanı
/// bağlantısı yalnızca işlem süresince yaşar. İş arka planda yapılır, arayüz donmaz.
/// </summary>
public sealed class ServiceRunner(IServiceScopeFactory scopeFactory)
{
    public Task<TResult> RunAsync<TService, TResult>(Func<TService, Task<TResult>> operation)
        where TService : notnull =>
        Task.Run(async () =>
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            return await operation(scope.ServiceProvider.GetRequiredService<TService>());
        });
}
