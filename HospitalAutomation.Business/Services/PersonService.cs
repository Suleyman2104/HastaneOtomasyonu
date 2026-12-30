using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities.Common;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

/// <summary>Doktor ve hasta servislerinin ortak kuralları: kimlik numarası benzersizliği ve randevu denetimi.</summary>
public abstract class PersonService<TPerson, TInput> : CrudService<TPerson, TInput>
    where TPerson : Person
    where TInput : PersonInput
{
    protected PersonService(
        IRepository<TPerson> repository, IAppointmentRepository appointments, IUserSession session, ILogger logger)
        : base(repository, session, logger)
    {
        Appointments = appointments;
    }

    protected IAppointmentRepository Appointments { get; }

    protected override void ApplyChanges(TPerson entity, TInput input)
    {
        entity.FirstName = input.FirstName;
        entity.LastName = input.LastName;
        entity.IdentityNumber = input.IdentityNumber;
        entity.Phone = input.Phone;
        entity.Email = input.Email;
    }

    protected override async Task CheckRulesAsync(TPerson entity, CancellationToken cancellationToken)
    {
        IReadOnlyList<TPerson> others = await Repository.FindAsync(
            other => other.IdentityNumber == entity.IdentityNumber && other.Id != entity.Id, cancellationToken);

        if (others.Count > 0)
        {
            throw new BusinessRuleException(
                others[0].IsActive
                    ? "Bu T.C. kimlik numarasıyla başka bir kayıt zaten var."
                    : "Bu T.C. kimlik numarası pasif bir kayda ait. Yeni kayıt açmak yerine pasif kaydı etkinleştiriniz.",
                nameof(entity.IdentityNumber));
        }
    }

    protected override async Task EnsureCanDeleteAsync(TPerson entity, CancellationToken cancellationToken)
    {
        int openCount = await CountOpenAppointmentsAsync(entity.Id, cancellationToken);
        if (openCount > 0)
        {
            throw new BusinessRuleException(
                $"{RecordName}na bağlı {openCount} planlanmış randevu var. " +
                "Önce bu randevuları iptal ediniz veya sonuçlandırınız.");
        }
    }

    protected abstract Task<int> CountOpenAppointmentsAsync(int personId, CancellationToken cancellationToken);
}
