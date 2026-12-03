namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

/// <summary>
///     Overall weather status of a record, taken from its strongest alert.
/// </summary>
/// <remarks>
///     Low alerts are only informative, so a record whose strongest alert is low is still
///     favorable.
/// </remarks>
public enum AlertLevel
{
    /// <summary>No medium or high alert: the weather is favorable to spray.</summary>
    Favorable = 1,

    /// <summary>At least one medium alert and no high alert.</summary>
    Medium = 2,

    /// <summary>At least one high alert.</summary>
    High = 3
}
