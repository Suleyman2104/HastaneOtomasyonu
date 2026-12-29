namespace HospitalAutomation.Business.Common;

/// <summary>Polikliniklerin çalışma saatleri ve randevu aralıkları.</summary>
public static class AppointmentSchedule
{
    public static readonly TimeSpan SlotDuration = TimeSpan.FromMinutes(30);

    public static readonly TimeSpan OpeningTime = new(9, 0, 0);

    public static readonly TimeSpan ClosingTime = new(17, 0, 0);

    public static bool IsWorkingDay(DateTime date) =>
        date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);

    /// <summary>Verilen gündeki tüm randevu başlangıç saatleri; hafta sonu için boştur.</summary>
    public static IEnumerable<DateTime> GetSlots(DateTime date)
    {
        if (!IsWorkingDay(date))
        {
            yield break;
        }

        for (TimeSpan time = OpeningTime; time + SlotDuration <= ClosingTime; time += SlotDuration)
        {
            yield return date.Date + time;
        }
    }
}
