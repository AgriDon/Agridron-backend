using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Queries;

namespace Agridron.Backend.API.WeatherIntegration.Application.QueryServices;

/// <summary>
///     Read use cases for weather records.
/// </summary>
public interface IWeatherRecordQueryService
{
    /// <summary>Handles finding a weather record by its identifier.</summary>
    Task<Result<WeatherRecord>> Handle(
        GetWeatherRecordByIdQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Handles listing the weather records with filters and pagination.</summary>
    Task<Result<PagedResult<WeatherRecord>>> Handle(
        GetAllWeatherRecordsQuery query,
        CancellationToken cancellationToken = default);
}
