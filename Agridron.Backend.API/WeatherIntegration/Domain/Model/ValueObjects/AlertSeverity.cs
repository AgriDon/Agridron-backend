namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

/// <summary>
///     How serious a single weather alert is for a fumigation flight.
/// </summary>
public enum AlertSeverity
{
    /// <summary>Worth knowing, the flight can go on.</summary>
    Low = 1,

    /// <summary>The flight can go on with precautions.</summary>
    Medium = 2,

    /// <summary>Spraying is not recommended.</summary>
    High = 3
}
