using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.Services;

/// <summary>
///     Business rules that decide whether the weather allows a drone to spray.
/// </summary>
/// <remarks>
///     The thresholds and the message keys are the same ones the frontend widget uses, so the
///     frontend only has to translate the keys.
/// </remarks>
public static class SprayingWeatherPolicy
{
    /// <summary>Wind speed above which spraying is not recommended, in km/h.</summary>
    public const double MaxWindSpeed = 15;

    /// <summary>Wind speed above which spraying needs anti-drift nozzles, in km/h.</summary>
    public const double ModerateWindSpeed = 10;

    /// <summary>Wind speed below which a thermal inversion is possible, in km/h.</summary>
    public const double CalmWindSpeed = 3;

    /// <summary>Temperature above which the product evaporates faster, in degrees Celsius.</summary>
    public const double HeatTemperature = 30;

    /// <summary>Precipitation probability from which rain is likely, in percent.</summary>
    public const int LikelyRainProbability = 70;

    /// <summary>Precipitation probability from which rain is possible, in percent.</summary>
    public const int PossibleRainProbability = 40;

    /// <summary>Relative humidity below which droplets evaporate faster, in percent.</summary>
    public const int MinHumidity = 50;

    /// <summary>
    ///     Builds the alerts raised by a set of weather values.
    /// </summary>
    /// <param name="temperature">Air temperature, in degrees Celsius.</param>
    /// <param name="humidity">Relative humidity, in percent.</param>
    /// <param name="windSpeed">Wind speed, in km/h.</param>
    /// <param name="precipitation">Precipitation, in millimeters.</param>
    /// <param name="precipitationProbability">Probability of precipitation, in percent.</param>
    /// <returns>The alerts. Empty when no rule is broken.</returns>
    public static IReadOnlyList<WeatherAlert> EvaluateAlerts(
        double temperature,
        int humidity,
        double windSpeed,
        double precipitation,
        int precipitationProbability)
    {
        var alerts = new List<WeatherAlert>();

        if (windSpeed > MaxWindSpeed)
        {
            alerts.Add(new WeatherAlert(AlertSeverity.High, "weather.alert.wind"));
        }

        if (precipitation > 0)
        {
            alerts.Add(new WeatherAlert(AlertSeverity.High, "weather.alert.rain"));
        }

        if (windSpeed > ModerateWindSpeed && windSpeed <= MaxWindSpeed)
        {
            alerts.Add(new WeatherAlert(AlertSeverity.Medium, "weather.alert.moderateWind"));
        }

        if (windSpeed < CalmWindSpeed)
        {
            alerts.Add(new WeatherAlert(AlertSeverity.Low, "weather.alert.calmWind"));
        }

        if (precipitationProbability >= LikelyRainProbability)
        {
            alerts.Add(new WeatherAlert(AlertSeverity.Medium, "weather.alert.rainLikely"));
        }

        if (precipitationProbability >= PossibleRainProbability
            && precipitationProbability < LikelyRainProbability)
        {
            alerts.Add(new WeatherAlert(AlertSeverity.Low, "weather.alert.rainPossible"));
        }

        if (temperature > HeatTemperature)
        {
            alerts.Add(new WeatherAlert(AlertSeverity.Medium, "weather.alert.heat"));
        }

        if (humidity < MinHumidity)
        {
            alerts.Add(new WeatherAlert(AlertSeverity.Low, "weather.alert.lowHumidity"));
        }

        return alerts;
    }

    /// <summary>
    ///     Takes the overall level from the strongest alert.
    /// </summary>
    /// <param name="alerts">The alerts of a record.</param>
    /// <returns>High, medium, or favorable when there is no medium or high alert.</returns>
    public static AlertLevel DetermineLevel(IReadOnlyList<WeatherAlert> alerts)
    {
        ArgumentNullException.ThrowIfNull(alerts);

        var hasMediumAlert = false;

        foreach (var alert in alerts)
        {
            if (alert.Severity == AlertSeverity.High)
            {
                return AlertLevel.High;
            }
            //if it sees a medium alert, checks it on hasMediumAlert and keeps going
            if (alert.Severity == AlertSeverity.Medium)
            {
                hasMediumAlert = true;
            }
        }

        if (hasMediumAlert)
        {
            return AlertLevel.Medium;
        }

        return AlertLevel.Favorable;
    }
}
