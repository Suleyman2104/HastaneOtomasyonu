using HospitalAutomation.DataAccess.Configurations;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HospitalAutomation.DataAccess.Exceptions;

/// <summary>SQL Server hata kodlarını anlamlı uygulama hatalarına çevirir.</summary>
internal static class SaveErrorTranslator
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;
    private const int ConstraintConflict = 547;

    private static readonly Dictionary<string, string> DuplicateMessages = new()
    {
        [IndexNames.DepartmentName] = "Bu adla kayıtlı bir bölüm zaten var.",
        [IndexNames.DoctorIdentityNumber] = "Bu T.C. kimlik numarasıyla kayıtlı bir doktor zaten var.",
        [IndexNames.PatientIdentityNumber] = "Bu T.C. kimlik numarasıyla kayıtlı bir hasta zaten var.",
        [IndexNames.DoctorAppointmentSlot] = "Doktorun bu tarih ve saatte başka bir randevusu var.",
        [IndexNames.Username] = "Bu kullanıcı adı başka bir hesapta kullanılıyor.",
        [IndexNames.UserDoctor] = "Bu doktorun zaten bir kullanıcı hesabı var."
    };

    public static DataAccessException Translate(DbUpdateException exception)
    {
        if (exception is DbUpdateConcurrencyException)
        {
            return new DataAccessException(
                "Kayıt bu sırada değiştirilmiş veya silinmiş. Lütfen listeyi yenileyip tekrar deneyiniz.", exception);
        }

        return (exception.InnerException as SqlException)?.Number switch
        {
            UniqueIndexViolation or UniqueConstraintViolation =>
                new DuplicateRecordException(FindDuplicateMessage(exception.InnerException!.Message), exception),
            ConstraintConflict when exception.Entries.Any(entry => entry.State == EntityState.Deleted) =>
                new RecordInUseException("Bu kayda bağlı başka kayıtlar olduğu için silinemez.", exception),
            ConstraintConflict =>
                new DataAccessException("Bilgiler veritabanı kurallarına uymuyor veya seçilen kayıt artık yok.", exception),
            _ => new DataAccessException("Kayıt sırasında bir veritabanı hatası oluştu.", exception)
        };
    }

    private static string FindDuplicateMessage(string sqlMessage) =>
        DuplicateMessages
            .Where(pair => sqlMessage.Contains(pair.Key, StringComparison.Ordinal))
            .Select(pair => pair.Value)
            .FirstOrDefault("Bu bilgilerle kayıtlı bir kayıt zaten var.");
}
