using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.AnalyticsReporting.Domain.Services;

/// <summary>
///     Calculates the operational summary of a set of mission reports.
/// </summary>
public static class OperationalMetricsCalculator
{
    /// <summary>
    ///     Counts missions per status and totals the work of completed ones.
    /// </summary>
    /// <param name="reports">Reports to summarize.</param>
    /// <param name="supplyUsage">Consumption per chemical, already calculated.</param>
    /// <returns>The summary.</returns>
    public static OperationalMetrics Calculate(
        IReadOnlyList<MissionReport> reports,
        IReadOnlyList<SupplyUsage> supplyUsage)
    {
        ArgumentNullException.ThrowIfNull(reports);
        ArgumentNullException.ThrowIfNull(supplyUsage);

        var completed = reports.Where(r => r.Status == ReportStatus.Completed).ToList();

        return new OperationalMetrics(
            reports.Count,
            reports.Count(r => r.Status == ReportStatus.Planned),
            reports.Count(r => r.Status == ReportStatus.InProgress),
            completed.Count,
            reports.Count(r => r.Status == ReportStatus.Cancelled),
            Math.Round(completed.Sum(r => r.AreaHectares), 2, MidpointRounding.AwayFromZero),
            Math.Round(completed.Sum(r => r.FlightHours), 2, MidpointRounding.AwayFromZero),
            supplyUsage);
    }
}
