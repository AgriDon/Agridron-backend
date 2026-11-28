using Agridron.Backend.API.InventoryAndResourceManagement.Application.QueryServices;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Aggregates;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Queries;
using Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.ACL;

namespace Agridron.Backend.API.InventoryAndResourceManagement.Application.ACL;

/// <summary>
///     Implementation of the Inventory and Resource Management ACL facade.
/// </summary>
public sealed class InventoryContextFacade(IChemicalQueryService chemicalQueryService) : IInventoryContextFacade
{
    public async Task<IReadOnlyList<ChemicalSnapshotDto>> FetchActiveChemicalsAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await chemicalQueryService.Handle(new GetAllChemicalsQuery(), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return [];
        }

        return result.Value.Select(ToSnapshot).ToList();
    }

    private static ChemicalSnapshotDto ToSnapshot(Chemical chemical) =>
        new(
            chemical.Id.Value,
            chemical.Name,
            chemical.Type.ToString(),
            chemical.StockLiters,
            chemical.MinimumStockLiters,
            chemical.ExpirationDate,
            chemical.IsLowStock());
}
