using Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Errors;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.Tests.AnalyticsReporting.Application.Fakes;

/// <summary>
///     In-memory fake of the mission report query service, used by the REST controller tests.
/// </summary>
public class FakeMissionReportQueryService : IMissionReportQueryService
{
    public Func<GetMissionReportsQuery, CancellationToken, Task<Result<PagedResult<MissionReport>>>>? GetMissionReportsHandler { get; set; }

    public Func<GetMissionReportByIdQuery, CancellationToken, Task<Result<MissionReport>>>? GetMissionReportByIdHandler { get; set; }

    public Func<GetMissionHistoryQuery, CancellationToken, Task<Result<PagedResult<MissionReport>>>>? GetMissionHistoryHandler { get; set; }

    public Task<Result<PagedResult<MissionReport>>> Handle(
        GetMissionReportsQuery query,
        CancellationToken cancellationToken = default)
        => GetMissionReportsHandler?.Invoke(query, cancellationToken)
            ?? Task.FromResult(Result<PagedResult<MissionReport>>.Success(PagedResult<MissionReport>.Empty(PaginationParameters.Unpaged)));

    public Task<Result<MissionReport>> Handle(
        GetMissionReportByIdQuery query,
        CancellationToken cancellationToken = default)
        => GetMissionReportByIdHandler?.Invoke(query, cancellationToken)
            ?? Task.FromResult(Result<MissionReport>.Failure(AnalyticsReportingErrors.MissionReportNotFound(query.MissionId)));

    public Task<Result<PagedResult<MissionReport>>> Handle(
        GetMissionHistoryQuery query,
        CancellationToken cancellationToken = default)
        => GetMissionHistoryHandler?.Invoke(query, cancellationToken)
            ?? Task.FromResult(Result<PagedResult<MissionReport>>.Success(PagedResult<MissionReport>.Empty(PaginationParameters.Unpaged)));
}

/// <summary>
///     In-memory fake of the metrics query service, used by the REST controller tests.
/// </summary>
public class FakeMetricsQueryService : IMetricsQueryService
{
    public Func<GetOperationalMetricsQuery, CancellationToken, Task<Result<OperationalMetrics>>>? GetOperationalMetricsHandler { get; set; }

    public Func<GetPerformanceIndicatorsQuery, CancellationToken, Task<Result<PerformanceIndicators>>>? GetPerformanceIndicatorsHandler { get; set; }

    public Task<Result<OperationalMetrics>> Handle(
        GetOperationalMetricsQuery query,
        CancellationToken cancellationToken = default)
        => GetOperationalMetricsHandler?.Invoke(query, cancellationToken)
            ?? Task.FromResult(Result<OperationalMetrics>.Failure(AnalyticsReportingErrors.MissionReportNotFound(0)));

    public Task<Result<PerformanceIndicators>> Handle(
        GetPerformanceIndicatorsQuery query,
        CancellationToken cancellationToken = default)
        => GetPerformanceIndicatorsHandler?.Invoke(query, cancellationToken)
            ?? Task.FromResult(Result<PerformanceIndicators>.Failure(AnalyticsReportingErrors.MissionReportNotFound(0)));
}
