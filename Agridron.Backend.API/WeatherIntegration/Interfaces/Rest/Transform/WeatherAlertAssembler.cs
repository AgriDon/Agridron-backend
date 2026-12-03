using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;
using Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Resources;

namespace Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Transform;

/// <summary>
///     Maps <see cref="WeatherAlert" /> value objects to API resources.
/// </summary>
internal static class WeatherAlertAssembler
{
    /// <summary>Builds the resources for a list of alerts, keeping their order.</summary>
    public static IReadOnlyList<WeatherAlertResource> ToResourcesFrom(IReadOnlyList<WeatherAlert> alerts)
    {
        ArgumentNullException.ThrowIfNull(alerts);

        var resources = new List<WeatherAlertResource>();
        foreach (var alert in alerts)
        {
            var severity = alert.Severity.ToString().ToUpperInvariant();
            resources.Add(new WeatherAlertResource(severity, alert.MessageKey));
        }

        return resources;
    }
}
