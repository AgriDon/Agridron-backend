namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.Commands;

/// <summary>
///     Command to save the weather of a parcel when its mission is started.
/// </summary>
public sealed record CreateWeatherRecordCommand(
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
    DateTimeOffset ObservedAt);
