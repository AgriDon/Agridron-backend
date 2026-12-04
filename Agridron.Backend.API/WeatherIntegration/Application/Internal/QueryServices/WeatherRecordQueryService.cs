using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.WeatherIntegration.Application.QueryServices;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Errors;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Queries;
using Agridron.Backend.API.WeatherIntegration.Domain.Repositories;

namespace Agridron.Backend.API.WeatherIntegration.Application.Internal.QueryServices;

/// <summary>
///     Read use cases for weather records.
/// </summary>
internal sealed class WeatherRecordQueryService(IWeatherRecordRepository weatherRecordRepository)
    : IWeatherRecordQueryService
{
    public async Task<Result<WeatherRecord>> Handle(
        GetWeatherRecordByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var weatherRecord = await weatherRecordRepository.FindByIdAsync(query.Id, cancellationToken);
        if (weatherRecord is null)
        {
            return Result<WeatherRecord>.Failure(WeatherIntegrationErrors.WeatherRecordNotFound(query.Id));
        }

        return Result<WeatherRecord>.Success(weatherRecord);
    }

    public async Task<Result<PagedResult<WeatherRecord>>> Handle(
        GetAllWeatherRecordsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        // rejects the request when both dates are sent and the start date is later than end date
        if (query.From.HasValue && query.To.HasValue && query.From.Value > query.To.Value)
        {
            return Result<PagedResult<WeatherRecord>>.Failure(WeatherIntegrationErrors.DateRangeInvalid);
        }

        var totalCount = await weatherRecordRepository.CountAsync(
            query.From,
            query.To,
            query.AlertLevel,
            cancellationToken);

        int? take = null;
        if (query.Pagination.IsPaged)
        {
            take = query.Pagination.Size;
        }

        var weatherRecords = await weatherRecordRepository.ListAsync(
            query.From,
            query.To,
            query.AlertLevel,
            query.Pagination.Skip,
            take,
            cancellationToken);

        var page = PagedResult<WeatherRecord>.Create(weatherRecords, totalCount, query.Pagination);

        return Result<PagedResult<WeatherRecord>>.Success(page);
    }
}
