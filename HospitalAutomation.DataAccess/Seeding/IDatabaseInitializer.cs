namespace HospitalAutomation.DataAccess.Seeding;

public interface IDatabaseInitializer
{
    /// <summary>
    /// Veritabanı yoksa oluşturur, eksik migration'ları uygular ve tablolar boşsa örnek kayıtları ekler.
    /// Her açılışta güvenle çağrılabilir.
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
