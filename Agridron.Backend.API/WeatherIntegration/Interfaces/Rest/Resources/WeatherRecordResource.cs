namespace Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Resources;

/// <summary>
///     A weather record as returned by the API.
/// </summary>
/// <remarks>
///     <c>AlertLevel</c> is FAVORABLE, MEDIUM or HIGH.
/// </remarks>
public sealed record WeatherRecordResource(
    long Id,
    long MissionId,
    string MissionCode,
    long ParcelId,
    string ParcelName,
    double Latitude,
    double Longitude,
    double Temperature,
    int Humidity,
    double WindSpeed,
    double Precipitation,
    int PrecipitationProbability,
    DateTimeOffset ObservedAt,
    DateTimeOffset RecordedAt,
    string AlertLevel,
    IReadOnlyList<WeatherAlertResource> Alerts);
