using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.AnalyticsReporting.Domain.Services;

/// <summary>
///     Calculates how much of each chemical the completed missions consumed.
/// </summary>
public static class SupplyUsageCalculator
{
    /// <summary>
    ///     Joins the consumption of completed missions with the stock of each active chemical.
    /// </summary>
    /// <param name="reports">Reports to account for. Only completed ones count.</param>
    /// <param name="chemicals">Active chemicals with their stock.</param>
    /// <returns>One entry per chemical, ordered by name. Chemicals never applied report zero.</returns>
    public static IReadOnlyList<SupplyUsage> Calculate(
        IReadOnlyList<MissionReport> reports,
        IReadOnlyList<ChemicalStock> chemicals)
    {
        ArgumentNullException.ThrowIfNull(reports);
        ArgumentNullException.ThrowIfNull(chemicals);

        var appliedByChemical = reports
            .Where(r => r.Status == ReportStatus.Completed && r.ChemicalId.HasValue)
            .GroupBy(r => r.ChemicalId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.AppliedVolumeLiters));

        return chemicals
            .Select(c => new SupplyUsage(
                c.ChemicalId,
                c.Name,
                c.Type,
                appliedByChemical.GetValueOrDefault(c.ChemicalId),
                c.StockLiters,
                c.MinimumStockLiters,
                c.ExpirationDate,
                c.StockLiters <= c.MinimumStockLiters))
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
