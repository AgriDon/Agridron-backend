using Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;
using Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Services;
using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.AnalyticsReporting.Application.Internal.QueryServices;

internal sealed class MetricsQueryService(
    IMissionReportQueryService missionReportQueryService,
    IExternalInventoryService inventoryService) : IMetricsQueryService
{
    public async Task<Result<OperationalMetrics>> Handle(
        GetOperationalMetricsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var reportsResult = await LoadReportsAsync(
            query.From,
            query.To,
            query.FarmId,
            query.ParcelId,
            cancellationToken);

        if (reportsResult.IsFailure)
        {
            return Result<OperationalMetrics>.Failure(reportsResult.Error!);
        }

        var chemicals = (await inventoryService.FetchActiveChemicalsAsync(cancellationToken))
            .Select(c => new ChemicalStock(
                c.ChemicalId,
                c.Name,
                c.Type,
                c.StockLiters,
                c.MinimumStockLiters,
                c.ExpirationDate))
            .ToList();

        var reports = reportsResult.Value!;
        var supplyUsage = SupplyUsageCalculator.Calculate(reports, chemicals);

        return Result<OperationalMetrics>.Success(OperationalMetricsCalculator.Calculate(reports, supplyUsage));
    }

    public async Task<Result<PerformanceIndicators>> Handle(
        GetPerformanceIndicatorsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var reportsResult = await LoadReportsAsync(
            query.From,
            query.To,
            query.FarmId,
            query.ParcelId,
            cancellationToken);

        return reportsResult.IsFailure
            ? Result<PerformanceIndicators>.Failure(reportsResult.Error!)
            : Result<PerformanceIndicators>.Success(PerformanceIndicatorsCalculator.Calculate(reportsResult.Value!));
    }

    private async Task<Result<IReadOnlyList<MissionReport>>> LoadReportsAsync(
        DateOnly? from,
        DateOnly? to,
        long? farmId,
        long? parcelId,
        CancellationToken cancellationToken)
    {
        var result = await missionReportQueryService.Handle(
            new GetMissionReportsQuery(from, to, null, farmId, parcelId, PaginationParameters.Unpaged),
            cancellationToken);

        return result.IsFailure
            ? Result<IReadOnlyList<MissionReport>>.Failure(result.Error!)
            : Result<IReadOnlyList<MissionReport>>.Success(result.Value!.Items);
    }
}
