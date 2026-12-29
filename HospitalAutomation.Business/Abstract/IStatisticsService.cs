using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;

namespace HospitalAutomation.Business.Abstract;

public interface IStatisticsService
{
    /// <summary>İstatistik ekranının verilerini hazırlar. Grafikler verilen gün aralığını (iki uç dahil) kapsar.</summary>
    Task<OperationResult<DashboardSummary>> GetDashboardAsync(
        DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
