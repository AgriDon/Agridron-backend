namespace Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;

/// <summary>
///     Response of /api/v1/operational-metrics.
/// </summary>
public sealed record OperationalMetricsResource(
    int TotalMissions,
    int PlannedMissions,
    int InProgressMissions,
    int CompletedMissions,
    int CancelledMissions,
    decimal TreatedHectares,
    decimal TotalFlightHours,
    IReadOnlyList<SupplyUsageResource> SupplyUsage);

/// <summary>
///     Consumption of one chemical. Field names follow the frontend supply usage entity;
///     <c>Type</c> is lowercase and <c>ExpirationDate</c> is "yyyy-MM-dd", like /api/v1/chemicals.
/// </summary>
public sealed record SupplyUsageResource(
    long Id,
    string Name,
    string Type,
    decimal AppliedTotal,
    decimal StockLiters,
    decimal MinimumStockLiters,
    string ExpirationDate,
    bool IsLowStock);

/// <summary>
///     Response of /api/v1/performance-indicators. Field names follow the frontend savings metric
///     entity.
/// </summary>
public sealed record PerformanceIndicatorsResource(
    decimal TreatedHectares,
    decimal TotalFlightHours,
    decimal WaterSavedLiters,
    decimal WaterSavingsPercent,
    decimal ChemicalSavedLiters,
    decimal ChemicalSavingsPercent,
    decimal CostSavedUsd,
    decimal AverageTimePerHectareMin,
    int CompletedMissionsCount);
