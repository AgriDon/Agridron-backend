using Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.ACL;

namespace Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;

/// <summary>
///     Outbound ACL adapter to read chemical stock from Inventory and Resource Management.
/// </summary>
public interface IExternalInventoryService
{
    Task<IReadOnlyList<ChemicalSnapshotDto>> FetchActiveChemicalsAsync(
        CancellationToken cancellationToken = default);
}
