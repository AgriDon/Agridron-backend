using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Aggregates;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.ValueObjects.ValueObjects;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Repositories;
using Agridron.Backend.API.Shared.Domain.Repositories;

namespace Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application.Fakes;

public sealed class FakeInventoryUnitOfWork : IUnitOfWork
{
    public int CompletedCalls { get; private set; }

    public Task CompleteAsync(CancellationToken cancellationToken = default)
    {
        CompletedCalls++;
        return Task.CompletedTask;
    }
}

public class FakeChemicalRepository : IChemicalRepository
{
    private readonly List<Chemical> _chemicals = [];
    private long _idCounter = 1;

    public Task AddAsync(Chemical entity, CancellationToken cancellationToken = default)
    {
        if (entity.Id.Value == 0)
        {
            var prop = typeof(Chemical).BaseType!.GetProperty("Id")!;
            prop.SetValue(entity, new ChemicalId(_idCounter++));
        }

        _chemicals.Add(entity);
        return Task.CompletedTask;
    }

    public Task<Chemical?> FindByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_chemicals.FirstOrDefault(c => c.Id.Value == id));
    }

    public void Update(Chemical entity)
    {
    }

    public void Remove(Chemical entity)
    {
        _chemicals.Remove(entity);
    }

    public Task<IEnumerable<Chemical>> ListAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IEnumerable<Chemical>>(_chemicals);
    }

    public Task<IReadOnlyList<Chemical>> ListActiveAsync(ChemicalType? type = null, CancellationToken cancellationToken = default)
    {
        var query = _chemicals.Where(c => c.IsActive);
        if (type.HasValue) query = query.Where(c => c.Type == type.Value);
        return Task.FromResult<IReadOnlyList<Chemical>>(query.ToList());
    }
}

public class FakeNozzleRepository : INozzleRepository
{
    private readonly List<Nozzle> _nozzles = [];
    private long _idCounter = 1;

    public Task AddAsync(Nozzle entity, CancellationToken cancellationToken = default)
    {
        if (entity.Id.Value == 0)
        {
            var prop = typeof(Nozzle).BaseType!.GetProperty("Id")!;
            prop.SetValue(entity, new NozzleId(_idCounter++));
        }

        _nozzles.Add(entity);
        return Task.CompletedTask;
    }

    public Task<Nozzle?> FindByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_nozzles.FirstOrDefault(n => n.Id.Value == id));
    }

    public void Update(Nozzle entity)
    {
    }

    public void Remove(Nozzle entity)
    {
        _nozzles.Remove(entity);
    }

    public Task<IEnumerable<Nozzle>> ListAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IEnumerable<Nozzle>>(_nozzles);
    }

    public Task<IReadOnlyList<Nozzle>> ListActiveAsync(NozzleStatus? status = null, CancellationToken cancellationToken = default)
    {
        var query = _nozzles.Where(n => n.IsActive);
        if (status.HasValue) query = query.Where(n => n.Status == status.Value);
        return Task.FromResult<IReadOnlyList<Nozzle>>(query.ToList());
    }
}
