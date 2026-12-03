using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.AnalyticsReporting.Domain.Services;

/// <summary>
///     Calculates efficiency and estimated savings from completed missions.
/// </summary>
public static class PerformanceIndicatorsCalculator
{
    /// <summary>
    ///     Calculates the indicators. Savings are estimated with <see cref="SavingsBaseline" /> over
    ///     the hectares actually treated; with no completed missions every figure is zero.
    /// </summary>
    /// <param name="reports">Reports to account for. Only completed ones count.</param>
    /// <returns>The indicators.</returns>
    public static PerformanceIndicators Calculate(IReadOnlyList<MissionReport> reports)
    {
        ArgumentNullException.ThrowIfNull(reports);

        var completed = reports.Where(r => r.Status == ReportStatus.Completed).ToList();
        var hectares = completed.Sum(r => r.AreaHectares);
        var hours = completed.Sum(r => r.FlightHours);
        var averageMinutesPerHectare = hectares > 0m ? hours * 60m / hectares : 0m;

        return new PerformanceIndicators(
            Round(hectares),
            Round(hours),
            Round(hectares * SavingsBaseline.WaterSavedLitersPerHectare),
            completed.Count > 0 ? SavingsBaseline.WaterSavingsPercent : 0m,
            Round(hectares * SavingsBaseline.ChemicalSavedLitersPerHectare),
            completed.Count > 0 ? SavingsBaseline.ChemicalSavingsPercent : 0m,
            Round(hectares * SavingsBaseline.CostSavedUsdPerHectare),
            Round(averageMinutesPerHectare),
            completed.Count);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
