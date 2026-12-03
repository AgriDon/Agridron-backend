using Agridron.Backend.API.FlightOperations.Application.QueryServices;
using Agridron.Backend.API.FlightOperations.Domain.Model.Aggregates;
using Agridron.Backend.API.FlightOperations.Domain.Model.Queries;
using Agridron.Backend.API.FlightOperations.Interfaces.ACL;
using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.FlightOperations.Application.ACL;

/// <summary>
///     Implementation of the Flight Operations ACL facade.
/// </summary>
public sealed class FlightOperationsContextFacade(IMissionQueryService missionQueryService)
    : IFlightOperationsContextFacade
{
    public async Task<IReadOnlyList<MissionSnapshotDto>> FetchMissionsAsync(
        MissionSnapshotFilter filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var query = new GetMissionsFilteredQuery(
            filter.FarmId,
            filter.ParcelId,
            null,
            filter.Status,
            filter.From,
            filter.To,
            PaginationParameters.Unpaged);

        var result = await missionQueryService.Handle(query, cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return [];
        }

        return result.Value.Items.Select(ToSnapshot).ToList();
    }

    public async Task<MissionSnapshotDto?> FetchMissionByIdAsync(
        long missionId,
        CancellationToken cancellationToken = default)
    {
        var result = await missionQueryService.Handle(new GetMissionByIdQuery(missionId), cancellationToken);
        return result.IsSuccess && result.Value is not null ? ToSnapshot(result.Value) : null;
    }

    private static MissionSnapshotDto ToSnapshot(Mission mission) =>
        new(
            mission.Id.Value,
            mission.Code,
            mission.FarmId,
            mission.ParcelId,
            mission.ChemicalId,
            mission.FarmArea,
            mission.CropType,
            mission.OperatorName,
            mission.TreatmentType,
            mission.ProductName,
            mission.ProductDose,
            mission.Notes,
            mission.Status.ToString(),
            mission.ScheduledAt,
            mission.PlannedAreaHectares,
            mission.TreatedAreaHectares,
            mission.Progress,
            mission.StartedAt,
            mission.CompletedAt);
}
