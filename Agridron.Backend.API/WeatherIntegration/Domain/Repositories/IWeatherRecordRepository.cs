using Agridron.Backend.API.Shared.Domain.Repositories;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.WeatherIntegration.Domain.Repositories;

/// <summary>
///     Persistence contract for <see cref="WeatherRecord" /> aggregates.
/// </summary>
public interface IWeatherRecordRepository : IBaseRepository<WeatherRecord>
{
    /// <summary>
    ///     Checks whether a mission already has a weather record.
    /// </summary>
    /// <param name="missionId">The mission identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the mission already has a record.</returns>
    Task<bool> ExistsByMissionIdAsync(long missionId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Counts the records that match the filters.
    /// </summary>
    /// <param name="from">Only records saved at or after this instant.</param>
    /// <param name="to">Only records saved at or before this instant.</param>
    /// <param name="alertLevel">Only records with this overall level.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of matching records.</returns>
    Task<int> CountAsync(
        DateTimeOffset? from,
        DateTimeOffset? to,
        AlertLevel? alertLevel,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists the records that match the filters, newest first.
    /// </summary>
    /// <param name="from">Only records saved at or after this instant.</param>
    /// <param name="to">Only records saved at or before this instant.</param>
    /// <param name="alertLevel">Only records with this overall level.</param>
    /// <param name="skip">How many matching records to skip.</param>
    /// <param name="take">How many records to return. <c>null</c> returns all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching records ordered by save instant, descending.</returns>
    Task<IReadOnlyList<WeatherRecord>> ListAsync(
        DateTimeOffset? from,
        DateTimeOffset? to,
        AlertLevel? alertLevel,
        int skip,
        int? take,
        CancellationToken cancellationToken = default);
}
