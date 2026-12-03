using Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;
using Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.ACL;

namespace Agridron.Backend.API.AnalyticsReporting.Infrastructure.ACL;

/// <summary>
///     Concrete implementation of <see cref="IExternalInventoryService" /> delegating to
///     <see cref="IInventoryContextFacade" />.
/// </summary>
public sealed class ExternalInventoryService(IInventoryContextFacade inventoryContextFacade)
    : IExternalInventoryService
{
    public Task<IReadOnlyList<ChemicalSnapshotDto>> FetchActiveChemicalsAsync(
        CancellationToken cancellationToken = default) =>
        inventoryContextFacade.FetchActiveChemicalsAsync(cancellationToken);
}
