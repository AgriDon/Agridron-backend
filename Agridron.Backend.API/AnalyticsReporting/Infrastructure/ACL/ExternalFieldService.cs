using Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;
using Agridron.Backend.API.FieldManagement.Interfaces.ACL;

namespace Agridron.Backend.API.AnalyticsReporting.Infrastructure.ACL;

/// <summary>
///     Concrete implementation of <see cref="IExternalFieldService" /> delegating to
///     <see cref="IFieldManagementContextFacade" />.
/// </summary>
public sealed class ExternalFieldService(IFieldManagementContextFacade fieldManagementContextFacade)
    : IExternalFieldService
{
    public Task<ParcelSnapshotDto?> FetchParcelSnapshotAsync(
        long parcelId,
        CancellationToken cancellationToken = default) =>
        fieldManagementContextFacade.FetchParcelByIdAsync(parcelId, cancellationToken);
}
