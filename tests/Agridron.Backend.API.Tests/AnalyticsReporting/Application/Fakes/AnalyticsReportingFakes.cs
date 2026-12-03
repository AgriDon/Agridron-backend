using Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;
using Agridron.Backend.API.FieldManagement.Interfaces.ACL;
using Agridron.Backend.API.FlightOperations.Interfaces.ACL;
using Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.ACL;

namespace Agridron.Backend.API.Tests.AnalyticsReporting.Application.Fakes;

public class FakeExternalFlightService : IExternalFlightService
{
    public List<MissionSnapshotDto> Missions { get; } = [];
    public MissionSnapshotFilter? LastFilter { get; private set; }

    public Task<IReadOnlyList<MissionSnapshotDto>> FetchMissionsAsync(
        MissionSnapshotFilter filter,
        CancellationToken cancellationToken = default)
    {
        LastFilter = filter;

        var query = Missions.AsEnumerable();
        if (filter.FarmId.HasValue) query = query.Where(m => m.FarmId == filter.FarmId.Value);
        if (filter.ParcelId.HasValue) query = query.Where(m => m.ParcelId == filter.ParcelId.Value);
        if (filter.From.HasValue) query = query.Where(m => m.ScheduledAt >= filter.From.Value);
        if (filter.To.HasValue) query = query.Where(m => m.ScheduledAt <= filter.To.Value);

        return Task.FromResult<IReadOnlyList<MissionSnapshotDto>>(query.ToList());
    }

    public Task<MissionSnapshotDto?> FetchMissionByIdAsync(
        long missionId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Missions.FirstOrDefault(m => m.MissionId == missionId));
    }
}

public class FakeExternalFieldService : IExternalFieldService
{
    public Dictionary<long, ParcelSnapshotDto> Parcels { get; } = new();
    public List<long> FetchedParcelIds { get; } = [];

    public Task<ParcelSnapshotDto?> FetchParcelSnapshotAsync(
        long parcelId,
        CancellationToken cancellationToken = default)
    {
        FetchedParcelIds.Add(parcelId);
        Parcels.TryGetValue(parcelId, out var snapshot);
        return Task.FromResult(snapshot);
    }
}

public class FakeExternalInventoryService : IExternalInventoryService
{
    public List<ChemicalSnapshotDto> Chemicals { get; } = [];

    public Task<IReadOnlyList<ChemicalSnapshotDto>> FetchActiveChemicalsAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<ChemicalSnapshotDto>>(Chemicals.ToList());
    }
}

/// <summary>
///     Builds mission snapshots with sensible defaults so each test only states what matters.
/// </summary>
public static class SnapshotBuilder
{
    public static readonly DateTimeOffset Day = new(2026, 11, 10, 8, 0, 0, TimeSpan.Zero);

    public static MissionSnapshotDto Planned(
        long id,
        long? farmId = 1,
        long? parcelId = 1,
        DateTimeOffset? scheduledAt = null,
        string status = "Planned") =>
        new(
            id,
            $"MS-{id:000}",
            farmId,
            parcelId,
            null,
            "Parcela Norte",
            "Maiz",
            "Carlos Mendoza",
            "Fungicida",
            "Fungicida 48%",
            2m,
            "Nota",
            status,
            scheduledAt ?? Day,
            10m,
            0m,
            0,
            null,
            null);

    public static MissionSnapshotDto Completed(
        long id,
        decimal treatedHectares = 8m,
        decimal? dose = 2.5m,
        long? chemicalId = null,
        double flightHours = 2,
        long? farmId = 1,
        long? parcelId = 1,
        DateTimeOffset? scheduledAt = null)
    {
        var start = scheduledAt ?? Day;
        return Planned(id, farmId, parcelId, scheduledAt, "Completed") with
        {
            ChemicalId = chemicalId,
            ProductDose = dose,
            TreatedAreaHectares = treatedHectares,
            Progress = 100,
            StartedAt = start,
            CompletedAt = start.AddHours(flightHours)
        };
    }
}
