namespace Agridron.Backend.API.FlightOperations.Interfaces.ACL;

/// <summary>
///     Anti-Corruption Layer facade exposing Flight Operations data to other bounded contexts.
/// </summary>
public interface IFlightOperationsContextFacade
{
    /// <summary>
    ///     Fetches the active missions that match the given criteria.
    /// </summary>
    /// <param name="filter">Criteria to narrow the missions.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matching snapshots. Empty when there are none.</returns>
    Task<IReadOnlyList<MissionSnapshotDto>> FetchMissionsAsync(
        MissionSnapshotFilter filter,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Fetches a snapshot of a mission by its identifier.
    /// </summary>
    /// <param name="missionId">Database identifier of the mission.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The snapshot if the mission exists and is active; otherwise null.</returns>
    Task<MissionSnapshotDto?> FetchMissionByIdAsync(
        long missionId,
        CancellationToken cancellationToken = default);
}
