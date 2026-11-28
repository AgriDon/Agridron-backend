using Agridron.Backend.API.FlightOperations.Interfaces.ACL;

namespace Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;

/// <summary>
///     Outbound ACL adapter to read missions from Flight Operations without entity coupling.
/// </summary>
public interface IExternalFlightService
{
    Task<IReadOnlyList<MissionSnapshotDto>> FetchMissionsAsync(
        MissionSnapshotFilter filter,
        CancellationToken cancellationToken = default);

    Task<MissionSnapshotDto?> FetchMissionByIdAsync(
        long missionId,
        CancellationToken cancellationToken = default);
}
