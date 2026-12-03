namespace Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;

/// <summary>
///     Response of /api/v1/mission-reports. Field names follow the frontend report entity.
///     <c>Status</c> is "PLANNED" | "IN_PROGRESS" | "COMPLETED" | "CANCELLED"; <c>MissionStatus</c>
///     is the exact Flight Operations status.
/// </summary>
public sealed record MissionReportResource(
    long Id,
    string Code,
    long MissionId,
    long? FarmId,
    long? ParcelId,
    string FarmName,
    string ParcelName,
    string Crop,
    DateTimeOffset Date,
    string Status,
    string MissionStatus,
    decimal Area,
    string? Operator,
    string? TreatmentType,
    string? Product,
    decimal? Dose,
    decimal AppliedVolume,
    int Progress,
    string? Observations,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    decimal FlightHours);

/// <summary>
///     Response of /api/v1/mission-histories: a light row per mission, newest first.
/// </summary>
public sealed record MissionHistoryResource(
    long Id,
    string Code,
    DateTimeOffset Date,
    string Status,
    string FarmName,
    string ParcelName,
    string Crop,
    decimal Area,
    string? Operator,
    int Progress);
