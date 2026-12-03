using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;

/// <summary>
///     Phytosanitary service report of one mission, derived on demand from Flight Operations data.
/// </summary>
/// <param name="MissionId">Identifier of the mission the report belongs to.</param>
/// <param name="Code">Business code of the mission.</param>
/// <param name="FarmId">Identifier of the farm, if known.</param>
/// <param name="ParcelId">Identifier of the parcel, if known.</param>
/// <param name="ChemicalId">Identifier of the chemical applied, if any.</param>
/// <param name="FarmName">Label of the treated area recorded on the mission.</param>
/// <param name="ParcelName">Name of the parcel; falls back to the mission label when unknown.</param>
/// <param name="Crop">Crop treated.</param>
/// <param name="Date">Date the mission is scheduled for.</param>
/// <param name="Status">Report status.</param>
/// <param name="MissionStatus">Exact Flight Operations status name.</param>
/// <param name="AreaHectares">Treated area when completed; planned area otherwise.</param>
/// <param name="OperatorName">Responsible operator, if assigned.</param>
/// <param name="TreatmentType">Kind of treatment, if configured.</param>
/// <param name="Product">Applied product name, if assigned.</param>
/// <param name="DoseLitersPerHectare">Dose in liters per hectare, if assigned.</param>
/// <param name="AppliedVolumeLiters">Dose times treated area. Zero until the mission is completed.</param>
/// <param name="Progress">Execution progress between 0 and 100.</param>
/// <param name="Observations">Notes recorded on the mission.</param>
/// <param name="StartedAt">Moment the mission started, if it did.</param>
/// <param name="CompletedAt">Moment the mission finished, if it did.</param>
/// <param name="FlightHours">Hours between start and completion. Zero when either is missing.</param>
public sealed record MissionReport(
    long MissionId,
    string Code,
    long? FarmId,
    long? ParcelId,
    long? ChemicalId,
    string FarmName,
    string ParcelName,
    string Crop,
    DateTimeOffset Date,
    ReportStatus Status,
    string MissionStatus,
    decimal AreaHectares,
    string? OperatorName,
    string? TreatmentType,
    string? Product,
    decimal? DoseLitersPerHectare,
    decimal AppliedVolumeLiters,
    int Progress,
    string? Observations,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    decimal FlightHours);
