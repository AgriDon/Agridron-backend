using Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;
using Agridron.Backend.API.FlightOperations.Interfaces.ACL;

namespace Agridron.Backend.API.AnalyticsReporting.Infrastructure.ACL;

/// <summary>
///     Concrete implementation of <see cref="IExternalFlightService" /> delegating to
///     <see cref="IFlightOperationsContextFacade" />.
/// </summary>
public sealed class ExternalFlightService(IFlightOperationsContextFacade flightOperationsContextFacade)
    : IExternalFlightService
{
    public Task<IReadOnlyList<MissionSnapshotDto>> FetchMissionsAsync(
        MissionSnapshotFilter filter,
        CancellationToken cancellationToken = default) =>
        flightOperationsContextFacade.FetchMissionsAsync(filter, cancellationToken);

    public Task<MissionSnapshotDto?> FetchMissionByIdAsync(
        long missionId,
        CancellationToken cancellationToken = default) =>
        flightOperationsContextFacade.FetchMissionByIdAsync(missionId, cancellationToken);
}
