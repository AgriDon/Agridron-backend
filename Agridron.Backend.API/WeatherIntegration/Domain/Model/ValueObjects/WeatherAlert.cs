namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

/// <summary>
///     A warning raised when the weather breaks one of the spraying rules.
/// </summary>
/// <param name="Severity">How serious the warning is.</param>
/// <param name="MessageKey">Translation key that the frontend resolves into a message.</param>
public readonly record struct WeatherAlert(AlertSeverity Severity, string MessageKey);
