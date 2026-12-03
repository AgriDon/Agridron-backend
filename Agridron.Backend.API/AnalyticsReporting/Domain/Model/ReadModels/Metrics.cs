namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;

/// <summary>
///     Operational summary of the reported missions.
/// </summary>
/// <param name="TotalMissions">Number of missions reported.</param>
/// <param name="PlannedMissions">Missions planned or authorized.</param>
/// <param name="InProgressMissions">Missions in progress or paused.</param>
/// <param name="CompletedMissions">Missions completed.</param>
/// <param name="CancelledMissions">Missions cancelled.</param>
/// <param name="TreatedHectares">Hectares treated by completed missions.</param>
/// <param name="TotalFlightHours">Flight hours of completed missions.</param>
/// <param name="SupplyUsage">Consumption per active chemical.</param>
public sealed record OperationalMetrics(
    int TotalMissions,
    int PlannedMissions,
    int InProgressMissions,
    int CompletedMissions,
    int CancelledMissions,
    decimal TreatedHectares,
    decimal TotalFlightHours,
    IReadOnlyList<SupplyUsage> SupplyUsage);

/// <summary>
///     Efficiency and estimated savings of the completed missions.
/// </summary>
/// <param name="TreatedHectares">Hectares treated by completed missions.</param>
/// <param name="TotalFlightHours">Flight hours of completed missions.</param>
/// <param name="WaterSavedLiters">Estimated water saved against manual spraying.</param>
/// <param name="WaterSavingsPercent">Estimated share of water saved.</param>
/// <param name="ChemicalSavedLiters">Estimated chemical product saved.</param>
/// <param name="ChemicalSavingsPercent">Estimated share of chemical product saved.</param>
/// <param name="CostSavedUsd">Estimated cost saved in US dollars.</param>
/// <param name="AverageTimePerHectareMin">Average minutes of flight per treated hectare.</param>
/// <param name="CompletedMissionsCount">Number of completed missions.</param>
public sealed record PerformanceIndicators(
    decimal TreatedHectares,
    decimal TotalFlightHours,
    decimal WaterSavedLiters,
    decimal WaterSavingsPercent,
    decimal ChemicalSavedLiters,
    decimal ChemicalSavingsPercent,
    decimal CostSavedUsd,
    decimal AverageTimePerHectareMin,
    int CompletedMissionsCount);
