using Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;
using Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Errors;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;
using Agridron.Backend.API.FieldManagement.Interfaces.ACL;
using Agridron.Backend.API.FlightOperations.Interfaces.ACL;
using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.AnalyticsReporting.Application.Internal.QueryServices;

internal sealed class MissionReportQueryService(
    IExternalFlightService flightService,
    IExternalFieldService fieldService) : IMissionReportQueryService
{
    public Task<Result<PagedResult<MissionReport>>> Handle(
        GetMissionReportsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return ListAsync(
            query.From,
            query.To,
            query.Status,
            query.FarmId,
            query.ParcelId,
            query.Pagination,
            cancellationToken);
    }

    public Task<Result<PagedResult<MissionReport>>> Handle(
        GetMissionHistoryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return ListAsync(
            query.From,
            query.To,
            query.Status,
            query.FarmId,
            query.ParcelId,
            query.Pagination,
            cancellationToken);
    }

    public async Task<Result<MissionReport>> Handle(
        GetMissionReportByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var mission = await flightService.FetchMissionByIdAsync(query.MissionId, cancellationToken);
        if (mission is null)
        {
            return Result<MissionReport>.Failure(AnalyticsReportingErrors.MissionReportNotFound(query.MissionId));
        }

        ParcelSnapshotDto? parcel = mission.ParcelId.HasValue
            ? await fieldService.FetchParcelSnapshotAsync(mission.ParcelId.Value, cancellationToken)
            : null;

        return Result<MissionReport>.Success(MissionReportFactory.Create(mission, parcel));
    }

    private async Task<Result<PagedResult<MissionReport>>> ListAsync(
        DateOnly? from,
        DateOnly? to,
        string? status,
        long? farmId,
        long? parcelId,
        PaginationParameters pagination,
        CancellationToken cancellationToken)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            return Result<PagedResult<MissionReport>>.Failure(AnalyticsReportingErrors.InvalidDateRange);
        }

        ReportStatus? statusFilter = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!ReportStatusExtensions.TryParse(status, out var parsed))
            {
                return Result<PagedResult<MissionReport>>.Failure(
                    AnalyticsReportingErrors.InvalidStatusFilter(status.Trim()));
            }

            statusFilter = parsed;
        }

        // The report status groups several mission statuses, so it is applied here and not by
        // Flight Operations, which only filters by one exact status.
        var filter = new MissionSnapshotFilter(
            farmId,
            parcelId,
            null,
            ReportDateRange.Start(from),
            ReportDateRange.End(to));

        var missions = await flightService.FetchMissionsAsync(filter, cancellationToken);
        var parcels = await FetchParcelsAsync(missions, cancellationToken);

        var reports = missions
            .Select(m => MissionReportFactory.Create(
                m,
                m.ParcelId.HasValue && parcels.TryGetValue(m.ParcelId.Value, out var parcel) ? parcel : null))
            .Where(r => statusFilter is null || r.Status == statusFilter)
            .OrderByDescending(r => r.Date)
            .ThenByDescending(r => r.MissionId)
            .ToList();

        return Result<PagedResult<MissionReport>>.Success(Paging.Apply(reports, pagination));
    }

    // Sequential on purpose: every lookup goes through the same scoped DbContext, which does not
    // support concurrent operations. Each distinct parcel is fetched once.
    private async Task<Dictionary<long, ParcelSnapshotDto>> FetchParcelsAsync(
        IReadOnlyList<MissionSnapshotDto> missions,
        CancellationToken cancellationToken)
    {
        var parcels = new Dictionary<long, ParcelSnapshotDto>();
        var parcelIds = missions
            .Where(m => m.ParcelId.HasValue)
            .Select(m => m.ParcelId!.Value)
            .Distinct();

        foreach (var parcelId in parcelIds)
        {
            var parcel = await fieldService.FetchParcelSnapshotAsync(parcelId, cancellationToken);
            if (parcel is not null)
            {
                parcels[parcelId] = parcel;
            }
        }

        return parcels;
    }
}
