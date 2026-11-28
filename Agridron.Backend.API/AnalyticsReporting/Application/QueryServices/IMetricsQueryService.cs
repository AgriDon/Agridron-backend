using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;

public interface IMetricsQueryService
{
    Task<Result<OperationalMetrics>> Handle(GetOperationalMetricsQuery query, CancellationToken cancellationToken = default);
    Task<Result<PerformanceIndicators>> Handle(GetPerformanceIndicatorsQuery query, CancellationToken cancellationToken = default);
}
