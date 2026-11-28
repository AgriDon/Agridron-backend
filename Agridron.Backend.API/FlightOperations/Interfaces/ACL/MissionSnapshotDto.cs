namespace Agridron.Backend.API.FlightOperations.Interfaces.ACL;

/// <summary>
///     Read-only snapshot of a mission exposed to other bounded contexts.
/// </summary>
/// <param name="MissionId">Database identifier of the mission.</param>
/// <param name="Code">Business code of the mission.</param>
/// <param name="FarmId">Identifier of the farm, if known.</param>
/// <param name="ParcelId">Identifier of the parcel, if known.</param>
/// <param name="ChemicalId">Identifier of the chemical assigned to the mission, if any.</param>
/// <param name="FarmArea">Display name of the treated area.</param>
/// <param name="CropType">Crop being treated.</param>
/// <param name="OperatorName">Name of the responsible operator, if assigned.</param>
/// <param name="TreatmentType">Kind of treatment, if configured.</param>
/// <param name="ProductName">Name of the applied product, if assigned.</param>
/// <param name="ProductDose">Product dose in liters per hectare, if assigned.</param>
/// <param name="Notes">Free-form notes of the mission.</param>
/// <param name="Status">
///     Lifecycle status name: <c>Planned</c>, <c>Authorized</c>, <c>InProgress</c>, <c>Paused</c>,
///     <c>Completed</c> or <c>Cancelled</c>.
/// </param>
/// <param name="ScheduledAt">Date and time the mission is scheduled for.</param>
/// <param name="PlannedAreaHectares">Planned area in hectares.</param>
/// <param name="TreatedAreaHectares">Area actually treated in hectares. Zero until completion.</param>
/// <param name="Progress">Execution progress between 0 and 100.</param>
/// <param name="StartedAt">Moment the mission started, if it did.</param>
/// <param name="CompletedAt">Moment the mission finished, if it did.</param>
public sealed record MissionSnapshotDto(
    long MissionId,
    string Code,
    long? FarmId,
    long? ParcelId,
    long? ChemicalId,
    string FarmArea,
    string CropType,
    string? OperatorName,
    string? TreatmentType,
    string? ProductName,
    decimal? ProductDose,
    string? Notes,
    string Status,
    DateTimeOffset ScheduledAt,
    decimal PlannedAreaHectares,
    decimal TreatedAreaHectares,
    int Progress,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt);

/// <summary>
///     Criteria used by other bounded contexts to look up mission snapshots.
/// </summary>
/// <param name="FarmId">Only missions of this farm.</param>
/// <param name="ParcelId">Only missions of this parcel.</param>
/// <param name="Status">Only missions in this status. Accepts the status name, case-insensitive.</param>
/// <param name="From">Only missions scheduled at or after this moment.</param>
/// <param name="To">Only missions scheduled at or before this moment.</param>
public sealed record MissionSnapshotFilter(
    long? FarmId = null,
    long? ParcelId = null,
    string? Status = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null);
