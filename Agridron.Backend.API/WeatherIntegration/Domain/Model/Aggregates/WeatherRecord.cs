using Agridron.Backend.API.Shared.Domain.Model;
using Agridron.Backend.API.Shared.Domain.Model.Aggregates;
using Agridron.Backend.API.Shared.Domain.Model.Exceptions;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Errors;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Services;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;

/// <summary>
///     The weather of a parcel at the moment its fumigation mission was started.
/// </summary>
/// <remarks>
///     The frontend reads the weather from the external provider and sends it here, so the
///     record is the evidence of the conditions under which the mission flew. A record never
///     changes after it is created. The mission code and the parcel name are kept as they were
///     at that moment, so the history does not depend on other bounded contexts.
/// </remarks>
public sealed class WeatherRecord : AggregateRoot<WeatherRecordId>
{
    /// <summary>Maximum length of the mission code.</summary>
    public const int MaxMissionCodeLength = 50;

    /// <summary>Maximum length of the parcel name.</summary>
    public const int MaxParcelNameLength = 120;

    /// <summary>
    ///     Parameterless constructor required by Entity Framework Core materialization.
    /// </summary>
    private WeatherRecord()
    {
    }

    /// <summary>
    ///     Creates a weather record and evaluates its alert level.
    /// </summary>
    /// <param name="missionId">The identifier of the started mission.</param>
    /// <param name="missionCode">The code of the mission.</param>
    /// <param name="parcelId">The identifier of the parcel where the mission flies.</param>
    /// <param name="parcelName">The name of the parcel.</param>
    /// <param name="latitude">Latitude of the center of the parcel.</param>
    /// <param name="longitude">Longitude of the center of the parcel.</param>
    /// <param name="temperature">Air temperature, in degrees Celsius.</param>
    /// <param name="humidity">Relative humidity, in percent.</param>
    /// <param name="windSpeed">Wind speed, in km/h.</param>
    /// <param name="precipitation">Precipitation, in millimeters.</param>
    /// <param name="precipitationProbability">Probability of precipitation, in percent.</param>
    /// <param name="observedAt">The instant the weather provider measured the values.</param>
    /// <exception cref="DomainException">When a value is missing or out of range.</exception>
    public WeatherRecord(
        long missionId,
        string missionCode,
        long parcelId,
        string parcelName,
        double latitude,
        double longitude,
        double temperature,
        int humidity,
        double windSpeed,
        double precipitation,
        int precipitationProbability,
        DateTimeOffset observedAt) : base(WeatherRecordId.Empty)
    {
        MissionId = RequirePositiveId(missionId, WeatherIntegrationErrors.MissionIdInvalid);
        MissionCode = RequireText(
            missionCode,
            MaxMissionCodeLength,
            WeatherIntegrationErrors.MissionCodeRequired,
            WeatherIntegrationErrors.MissionCodeTooLong);

        ParcelId = RequirePositiveId(parcelId, WeatherIntegrationErrors.ParcelIdInvalid);
        ParcelName = RequireText(
            parcelName,
            MaxParcelNameLength,
            WeatherIntegrationErrors.ParcelNameRequired,
            WeatherIntegrationErrors.ParcelNameTooLong);

        Latitude = RequireInRange(latitude, -90, 90, WeatherIntegrationErrors.LatitudeOutOfRange);
        Longitude = RequireInRange(longitude, -180, 180, WeatherIntegrationErrors.LongitudeOutOfRange);

        Temperature = temperature;
        Humidity = (int)RequireInRange(humidity, 0, 100, WeatherIntegrationErrors.HumidityOutOfRange);
        WindSpeed = RequireInRange(windSpeed, 0, double.MaxValue, WeatherIntegrationErrors.WindSpeedNegative);
        Precipitation = RequireInRange(
            precipitation,
            0,
            double.MaxValue,
            WeatherIntegrationErrors.PrecipitationNegative);
        PrecipitationProbability = (int)RequireInRange(
            precipitationProbability,
            0,
            100,
            WeatherIntegrationErrors.PrecipitationProbabilityOutOfRange);

        ObservedAt = observedAt.ToUniversalTime();
        RecordedAt = DateTimeOffset.UtcNow;

        AlertLevel = SprayingWeatherPolicy.DetermineLevel(Alerts);
    }

    /// <summary>The identifier of the started mission.</summary>
    public long MissionId { get; private set; }

    /// <summary>The code of the mission when it was started.</summary>
    public string MissionCode { get; private set; } = string.Empty;

    /// <summary>The identifier of the parcel where the mission flies.</summary>
    public long ParcelId { get; private set; }

    /// <summary>The name of the parcel when the mission was started.</summary>
    public string ParcelName { get; private set; } = string.Empty;

    /// <summary>Latitude of the center of the parcel, in decimal degrees.</summary>
    public double Latitude { get; private set; }

    /// <summary>Longitude of the center of the parcel, in decimal degrees.</summary>
    public double Longitude { get; private set; }

    /// <summary>Air temperature, in degrees Celsius.</summary>
    public double Temperature { get; private set; }

    /// <summary>Relative humidity, in percent.</summary>
    public int Humidity { get; private set; }

    /// <summary>Wind speed, in km/h.</summary>
    public double WindSpeed { get; private set; }

    /// <summary>Precipitation, in millimeters.</summary>
    public double Precipitation { get; private set; }

    /// <summary>Probability of precipitation, in percent.</summary>
    public int PrecipitationProbability { get; private set; }

    /// <summary>The UTC instant the weather provider measured the values.</summary>
    public DateTimeOffset ObservedAt { get; private set; }

    /// <summary>The UTC instant the record was saved, that is, when the mission was started.</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>The overall status, stored so the history can be filtered by it.</summary>
    public AlertLevel AlertLevel { get; private set; }

    /// <summary>The alerts raised by the stored values.</summary>
    public IReadOnlyList<WeatherAlert> Alerts
    {
        get
        {
            return SprayingWeatherPolicy.EvaluateAlerts(
                Temperature,
                Humidity,
                WindSpeed,
                Precipitation,
                PrecipitationProbability);
        }
    }

    private static long RequirePositiveId(long value, Error invalid)
    {
        if (value <= 0)
        {
            throw new DomainException(invalid);
        }

        return value;
    }

    private static string RequireText(string? value, int maxLength, Error missing, Error tooLong)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(missing);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainException(tooLong);
        }

        return trimmed;
    }

    private static double RequireInRange(double value, double minimum, double maximum, Error outOfRange)
    {
        if (double.IsNaN(value) || value < minimum || value > maximum)
        {
            throw new DomainException(outOfRange);
        }

        return value;
    }
}
