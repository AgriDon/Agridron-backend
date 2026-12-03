using Agridron.Backend.API.WeatherIntegration.Domain.Model.Commands;
using Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Resources;

namespace Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Transform;

/// <summary>
///     Builds <see cref="CreateWeatherRecordCommand" /> from a request resource.
/// </summary>
/// <remarks>
///     The nullable values are already checked by the <c>[Required]</c> annotations of the
///     resource, so they always have a value here.
/// </remarks>
public static class CreateWeatherRecordCommandFromResourceAssembler
{
    public static CreateWeatherRecordCommand ToCommandFromResource(CreateWeatherRecordResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);

        return new CreateWeatherRecordCommand(
            resource.MissionId,
            resource.MissionCode,
            resource.ParcelId,
            resource.ParcelName,
            resource.Latitude!.Value,
            resource.Longitude!.Value,
            resource.Temperature!.Value,
            resource.Humidity!.Value,
            resource.WindSpeed!.Value,
            resource.Precipitation!.Value,
            resource.PrecipitationProbability!.Value,
            resource.ObservedAt!.Value);
    }
}
