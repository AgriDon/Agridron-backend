namespace Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Resources;

/// <summary>
///     A weather alert as returned by the API.
/// </summary>
/// <param name="Severity">The severity in upper case: LOW, MEDIUM or HIGH.</param>
/// <param name="Message">Translation key of the alert message, for example <c>weather.alert.wind</c>.</param>
public sealed record WeatherAlertResource(string Severity, string Message);
