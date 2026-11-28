using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;

public interface IMissionReportQueryService
{
    Task<Result<PagedResult<MissionReport>>> Handle(GetMissionReportsQuery query, CancellationToken cancellationToken = default);
    Task<Result<MissionReport>> Handle(GetMissionReportByIdQuery query, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<MissionReport>>> Handle(GetMissionHistoryQuery query, CancellationToken cancellationToken = default);
}
