using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Resources;

namespace Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Transform;

/// <summary>
///     Maps <see cref="WeatherRecord" /> aggregates to API resources.
/// </summary>
internal static class WeatherRecordAssembler
{
    /// <summary>Builds the resource for a weather record.</summary>
    public static WeatherRecordResource ToResourceFrom(WeatherRecord weatherRecord)
    {
        ArgumentNullException.ThrowIfNull(weatherRecord);

        return new WeatherRecordResource(
            weatherRecord.Id.Value,
            weatherRecord.MissionId,
            weatherRecord.MissionCode,
            weatherRecord.ParcelId,
            weatherRecord.ParcelName,
            weatherRecord.Latitude,
            weatherRecord.Longitude,
            weatherRecord.Temperature,
            weatherRecord.Humidity,
            weatherRecord.WindSpeed,
            weatherRecord.Precipitation,
            weatherRecord.PrecipitationProbability,
            weatherRecord.ObservedAt,
            weatherRecord.RecordedAt,
            weatherRecord.AlertLevel.ToString().ToUpperInvariant(),
            WeatherAlertAssembler.ToResourcesFrom(weatherRecord.Alerts));
    }
}
