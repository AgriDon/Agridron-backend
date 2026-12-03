using Agridron.Backend.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Agridron.Backend.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;
using Agridron.Backend.API.WeatherIntegration.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Agridron.Backend.API.WeatherIntegration.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Entity Framework Core implementation of <see cref="IWeatherRecordRepository" />.
/// </summary>
internal sealed class WeatherRecordRepository : BaseRepository<WeatherRecord>, IWeatherRecordRepository
{
    public WeatherRecordRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByMissionIdAsync(long missionId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<WeatherRecord>()
            .AnyAsync(r => r.MissionId == missionId, cancellationToken);
    }

    public async Task<int> CountAsync(
        DateTimeOffset? from,
        DateTimeOffset? to,
        AlertLevel? alertLevel,
        CancellationToken cancellationToken = default)
    {
        var query = BuildFilteredQuery(from, to, alertLevel);

        return await query.CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WeatherRecord>> ListAsync(
        DateTimeOffset? from,
        DateTimeOffset? to,
        AlertLevel? alertLevel,
        int skip,
        int? take,
        CancellationToken cancellationToken = default)
    {
        var query = BuildFilteredQuery(from, to, alertLevel)
            .OrderByDescending(r => r.RecordedAt)
            .Skip(skip);

        if (take.HasValue)
        {
            query = query.Take(take.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    private IQueryable<WeatherRecord> BuildFilteredQuery(
        DateTimeOffset? from,
        DateTimeOffset? to,
        AlertLevel? alertLevel)
    {
        IQueryable<WeatherRecord> query = Context.Set<WeatherRecord>();

        if (from.HasValue)
        {
            var fromUtc = from.Value.ToUniversalTime();
            query = query.Where(r => r.RecordedAt >= fromUtc);
        }

        if (to.HasValue)
        {
            var toUtc = to.Value.ToUniversalTime();
            query = query.Where(r => r.RecordedAt <= toUtc);
        }

        if (alertLevel.HasValue)
        {
            var level = alertLevel.Value;
            query = query.Where(r => r.AlertLevel == level);
        }

        return query;
    }
}
