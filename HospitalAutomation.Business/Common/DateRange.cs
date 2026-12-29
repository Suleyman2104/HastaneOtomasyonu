using HospitalAutomation.Business.Exceptions;

namespace HospitalAutomation.Business.Common;

internal static class DateRange
{
    public static void EnsureValid(DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
        {
            throw new BusinessRuleException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
        }
    }
}
