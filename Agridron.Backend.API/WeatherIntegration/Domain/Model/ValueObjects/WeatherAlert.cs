namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

/// <summary>
///     Value object with a warning raised when the weather breaks one of the spraying rules.
/// </summary>
/// <remarks>
///     It has no empty constructor because it is never saved: it is evaluated from the stored values.
/// </remarks>
/// <param name="Severity">How serious the warning is.</param>
/// <param name="MessageKey">Translation key that the frontend resolves into a message.</param>
public record WeatherAlert(AlertSeverity Severity, string MessageKey);
