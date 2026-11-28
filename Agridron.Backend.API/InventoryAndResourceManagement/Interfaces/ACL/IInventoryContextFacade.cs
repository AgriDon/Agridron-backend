namespace Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.ACL;

/// <summary>
///     Anti-Corruption Layer facade exposing Inventory and Resource Management data to other
///     bounded contexts.
/// </summary>
public interface IInventoryContextFacade
{
    /// <summary>
    ///     Fetches the active agrochemical products with their current stock.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The active chemicals. Empty when there are none.</returns>
    Task<IReadOnlyList<ChemicalSnapshotDto>> FetchActiveChemicalsAsync(
        CancellationToken cancellationToken = default);
}
