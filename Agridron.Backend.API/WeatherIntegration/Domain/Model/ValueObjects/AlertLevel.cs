namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

/// <summary>
///     Overall weather status of a record, taken from its strongest alert.
/// </summary>
/// <remarks>
///     Low alerts are only informative, so a record whose strongest alert is low is still favorable.
/// </remarks>
public enum AlertLevel
{
    Favorable,
    Medium,
    High
}
