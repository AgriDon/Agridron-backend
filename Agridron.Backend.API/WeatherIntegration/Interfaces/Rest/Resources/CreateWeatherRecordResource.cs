using System.ComponentModel.DataAnnotations;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;

namespace Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Resources;

/// <summary>
///     Payload the frontend sends when a mission is started, with the weather it read from the
///     external provider for the center of the parcel.
/// </summary>
public sealed class CreateWeatherRecordResource
{
    /// <summary>The identifier of the started mission.</summary>
    [Range(1, long.MaxValue)]
    public long MissionId { get; init; }

    /// <summary>The code of the mission.</summary>
    [Required]
    [MaxLength(WeatherRecord.MaxMissionCodeLength)]
    public string MissionCode { get; init; } = string.Empty;

    /// <summary>The identifier of the parcel where the mission flies.</summary>
    [Range(1, long.MaxValue)]
    public long ParcelId { get; init; }

    /// <summary>The name of the parcel.</summary>
    [Required]
    [MaxLength(WeatherRecord.MaxParcelNameLength)]
    public string ParcelName { get; init; } = string.Empty;

    /// <summary>Latitude of the center of the parcel, in decimal degrees.</summary>
    [Required]
    [Range(-90.0, 90.0)]
    public double? Latitude { get; init; }

    /// <summary>Longitude of the center of the parcel, in decimal degrees.</summary>
    [Required]
    [Range(-180.0, 180.0)]
    public double? Longitude { get; init; }

    /// <summary>Air temperature, in degrees Celsius.</summary>
    [Required]
    public double? Temperature { get; init; }

    /// <summary>Relative humidity, in percent.</summary>
    [Required]
    [Range(0, 100)]
    public int? Humidity { get; init; }

    /// <summary>Wind speed, in km/h.</summary>
    [Required]
    [Range(0.0, double.MaxValue)]
    public double? WindSpeed { get; init; }

    /// <summary>Precipitation, in millimeters.</summary>
    [Required]
    [Range(0.0, double.MaxValue)]
    public double? Precipitation { get; init; }

    /// <summary>Probability of precipitation, in percent.</summary>
    [Required]
    [Range(0, 100)]
    public int? PrecipitationProbability { get; init; }

    /// <summary>The instant the weather provider measured the values, in ISO 8601 with offset.</summary>
    [Required]
    public DateTimeOffset? ObservedAt { get; init; }
}
