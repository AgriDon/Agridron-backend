using Agridron.Backend.API.FieldManagement.Interfaces.ACL;

namespace Agridron.Backend.API.AnalyticsReporting.Application.Internal.OutboundServices.ACL;

/// <summary>
///     Outbound ACL adapter to read parcel information from Field Management.
/// </summary>
public interface IExternalFieldService
{
    Task<ParcelSnapshotDto?> FetchParcelSnapshotAsync(long parcelId, CancellationToken cancellationToken = default);
}
