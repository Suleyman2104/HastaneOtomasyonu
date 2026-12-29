using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.UI.Common;

/// <summary>
/// Listelerde ve grafiklerde kullanılan renkler. Aynı durum her ekranda aynı renktedir; renkler renk körlüğünde de
/// ayırt edilebilecek şekilde seçilmiştir ve her zaman bir metinle birlikte kullanılır.
/// </summary>
public static class StatusColors
{
    public static readonly Color Primary = ColorTranslator.FromHtml("#257de0");

    public static Color Get(AppointmentStatus status) => status switch
    {
        AppointmentStatus.Scheduled => Primary,
        AppointmentStatus.Completed => ColorTranslator.FromHtml("#00b894"),
        AppointmentStatus.Cancelled => ColorTranslator.FromHtml("#ec4647"),
        AppointmentStatus.NoShow => ColorTranslator.FromHtml("#f2a600"),
        _ => Color.Gray
    };

    public static Color Get(UrgencyLevel urgency) => urgency switch
    {
        UrgencyLevel.Low => ColorTranslator.FromHtml("#0aac23"),
        UrgencyLevel.Medium => ColorTranslator.FromHtml("#fbb315"),
        UrgencyLevel.High => ColorTranslator.FromHtml("#f18a59"),
        UrgencyLevel.Emergency => ColorTranslator.FromHtml("#dc3c3d"),
        _ => Color.Gray
    };
}
