using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Aggregates;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.ValueObjects.ValueObjects;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Repositories;

namespace Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application.Fakes;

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
