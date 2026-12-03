using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Commands;

namespace Agridron.Backend.API.WeatherIntegration.Application.CommandServices;

/// <summary>
///     Use cases that change weather records.
/// </summary>
public interface IWeatherRecordCommandService
{
    /// <summary>Handles saving the weather of a parcel when its mission is started.</summary>
    Task<Result<WeatherRecord>> Handle(
        CreateWeatherRecordCommand command,
        CancellationToken cancellationToken = default);
}
