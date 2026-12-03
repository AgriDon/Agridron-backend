using System.Globalization;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;

namespace Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Transform;

/// <summary>
///     Maps operational metrics and performance indicators to the REST layer.
/// </summary>
public static class MetricsAssembler
{
    private const string DateFormat = "yyyy-MM-dd";

    public static OperationalMetricsResource ToResourceFrom(OperationalMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(metrics);

        return new OperationalMetricsResource(
            metrics.TotalMissions,
            metrics.PlannedMissions,
            metrics.InProgressMissions,
            metrics.CompletedMissions,
            metrics.CancelledMissions,
            metrics.TreatedHectares,
            metrics.TotalFlightHours,
            metrics.SupplyUsage.Select(usage => ToResourceFrom(usage)).ToList());
    }

    public static SupplyUsageResource ToResourceFrom(SupplyUsage usage)
    {
        ArgumentNullException.ThrowIfNull(usage);

        return new SupplyUsageResource(
            usage.ChemicalId,
            usage.Name,
            usage.Type.ToLowerInvariant(),
            usage.AppliedLiters,
            usage.StockLiters,
            usage.MinimumStockLiters,
            usage.ExpirationDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            usage.IsLowStock);
    }

    public static PerformanceIndicatorsResource ToResourceFrom(PerformanceIndicators indicators)
    {
        ArgumentNullException.ThrowIfNull(indicators);

        return new PerformanceIndicatorsResource(
            indicators.TreatedHectares,
            indicators.TotalFlightHours,
            indicators.WaterSavedLiters,
            indicators.WaterSavingsPercent,
            indicators.ChemicalSavedLiters,
            indicators.ChemicalSavingsPercent,
            indicators.CostSavedUsd,
            indicators.AverageTimePerHectareMin,
            indicators.CompletedMissionsCount);
    }
}
