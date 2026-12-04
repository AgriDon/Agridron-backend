using Agridron.Backend.API.Shared.Domain.Model.Exceptions;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Services;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.Tests.WeatherIntegration.Domain;

public class SprayingWeatherPolicyAndWeatherRecordTests
{
    [Fact]
    public void EvaluateAlerts_ShouldReturnNoAlertsAndFavorable_WhenConditionsAreOptimal()
    {
        var alerts = SprayingWeatherPolicy.EvaluateAlerts(
            temperature: 22,
            humidity: 65,
            windSpeed: 6,
            precipitation: 0,
            precipitationProbability: 10);

        alerts.Should().BeEmpty();
        SprayingWeatherPolicy.DetermineLevel(alerts).Should().Be(AlertLevel.Favorable);
    }

    [Fact]
    public void EvaluateAlerts_ShouldReturnHighAlert_WhenWindExceedsMaxOrRainIsActive()
    {
        var alerts = SprayingWeatherPolicy.EvaluateAlerts(
            temperature: 25,
            humidity: 70,
            windSpeed: 18,
            precipitation: 1.5,
            precipitationProbability: 80);

        alerts.Should().Contain(a => a.Severity == AlertSeverity.High && a.MessageKey == "weather.alert.wind");
        alerts.Should().Contain(a => a.Severity == AlertSeverity.High && a.MessageKey == "weather.alert.rain");
        SprayingWeatherPolicy.DetermineLevel(alerts).Should().Be(AlertLevel.High);
    }

    [Fact]
    public void DetermineLevel_ShouldReturnMedium_WhenModerateWindHeatOrLikelyRainOccursWithoutHighAlerts()
    {
        var alerts = SprayingWeatherPolicy.EvaluateAlerts(
            temperature: 32,
            humidity: 60,
            windSpeed: 12,
            precipitation: 0,
            precipitationProbability: 75);

        alerts.Should().Contain(a => a.Severity == AlertSeverity.Medium && a.MessageKey == "weather.alert.moderateWind");
        alerts.Should().Contain(a => a.Severity == AlertSeverity.Medium && a.MessageKey == "weather.alert.heat");
        alerts.Should().Contain(a => a.Severity == AlertSeverity.Medium && a.MessageKey == "weather.alert.rainLikely");
        SprayingWeatherPolicy.DetermineLevel(alerts).Should().Be(AlertLevel.Medium);
    }

    [Fact]
    public void DetermineLevel_ShouldRemainFavorable_WhenOnlyLowAlertsExist()
    {
        var alerts = SprayingWeatherPolicy.EvaluateAlerts(
            temperature: 24,
            humidity: 40,
            windSpeed: 2,
            precipitation: 0,
            precipitationProbability: 50);

        alerts.Should().NotBeEmpty();
        alerts.Should().OnlyContain(a => a.Severity == AlertSeverity.Low);
        SprayingWeatherPolicy.DetermineLevel(alerts).Should().Be(AlertLevel.Favorable);
    }

    [Fact]
    public void WeatherRecordConstructor_ShouldTrimTextConvertToUtcAndEvaluateAlertLevel()
    {
        var observedAt = new DateTimeOffset(2026, 12, 4, 10, 0, 0, TimeSpan.FromHours(-5));

        var record = new WeatherRecord(
            missionId: 12,
            missionCode: "  MIS-012  ",
            parcelId: 3,
            parcelName: "  Lote Norte  ",
            latitude: -14.07,
            longitude: -75.73,
            temperature: 25,
            humidity: 60,
            windSpeed: 12,
            precipitation: 0,
            precipitationProbability: 10,
            observedAt: observedAt);

        record.MissionCode.Should().Be("MIS-012");
        record.ParcelName.Should().Be("Lote Norte");
        record.ObservedAt.Offset.Should().Be(TimeSpan.Zero);
        record.AlertLevel.Should().Be(AlertLevel.Medium);
    }

    [Theory]
    [InlineData(0, "MIS-01", 1, "Lote", -14.0, -75.0, 60, 5.0, "MissionIdInvalid")]
    [InlineData(1, "   ", 1, "Lote", -14.0, -75.0, 60, 5.0, "MissionCodeRequired")]
    [InlineData(1, "MIS-01", 1, "Lote", 95.0, -75.0, 60, 5.0, "LatitudeOutOfRange")]
    [InlineData(1, "MIS-01", 1, "Lote", -14.0, -75.0, 105, 5.0, "HumidityOutOfRange")]
    [InlineData(1, "MIS-01", 1, "Lote", -14.0, -75.0, 60, -1.0, "WindSpeedNegative")]
    public void WeatherRecordConstructor_ShouldThrowDomainException_WhenInputIsInvalid(
        long missionId,
        string missionCode,
        long parcelId,
        string parcelName,
        double latitude,
        double longitude,
        int humidity,
        double windSpeed,
        string expectedErrorCode)
    {
        var act = () => new WeatherRecord(
            missionId,
            missionCode,
            parcelId,
            parcelName,
            latitude,
            longitude,
            temperature: 24,
            humidity,
            windSpeed,
            precipitation: 0,
            precipitationProbability: 10,
            observedAt: DateTimeOffset.UtcNow);

        var exception = act.Should().Throw<DomainException>().Which;
        exception.Error.Code.Should().Be(expectedErrorCode);
    }
}
