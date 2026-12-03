using Agridron.Backend.API.FieldManagement.Application.QueryServices;
using Agridron.Backend.API.FieldManagement.Domain.Model.Aggregates;
using Agridron.Backend.API.FieldManagement.Domain.Model.Errors;
using Agridron.Backend.API.FieldManagement.Domain.Model.Queries;
using Agridron.Backend.API.FieldManagement.Domain.Model.ValueObjects;
using Agridron.Backend.API.FieldManagement.Domain.Repositories;
using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.FieldManagement.Application.Internal.QueryServices;

/// <summary>
///     Read use cases for parcels.
/// </summary>
internal sealed class ParcelQueryService(IParcelRepository parcelRepository) : IParcelQueryService
{
    public async Task<Result<Parcel>> Handle(GetParcelByIdQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var parcel = await parcelRepository.FindByIdAsync(query.Id, cancellationToken);

        return parcel is null || (!query.IncludeInactive && !parcel.IsActive)
            ? Result<Parcel>.Failure(FieldManagementErrors.ParcelNotFound(query.Id))
            : Result<Parcel>.Success(parcel);
    }

    public async Task<Result<PagedResult<Parcel>>> Handle(
        GetParcelsByFarmIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.MinArea.HasValue && query.MaxArea.HasValue && query.MinArea.Value > query.MaxArea.Value)
        {
            return Result<PagedResult<Parcel>>.Failure(FieldManagementErrors.ParcelAreaRangeInvalid);
        }

        var onlyActive = query.Status == true || (!query.IncludeInactive && !query.Status.HasValue);
        IReadOnlyList<Parcel> parcels = query.FarmId.HasValue
            ? await parcelRepository.ListByFarmIdAsync(new FarmId(query.FarmId.Value), onlyActive, cancellationToken)
            : (await parcelRepository.ListAsync(cancellationToken))
                .Where(p => !onlyActive || p.IsActive)
                .OrderBy(parcel => parcel.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

        if (query.CropId.HasValue)
        {
            if (query.CropId.Value <= 0)
            {
                return Result<PagedResult<Parcel>>.Failure(FieldManagementErrors.ParcelCropInvalid);
            }

            var cropId = CropId.From(query.CropId.Value);
            parcels = parcels.Where(p => p.CropId == cropId).ToList();
        }

        if (query.Status.HasValue)
        {
            parcels = parcels.Where(p => p.IsActive == query.Status.Value).ToList();
        }

        if (query.MinArea.HasValue || query.MaxArea.HasValue)
        {
            parcels = parcels
                .Where(p => (!query.MinArea.HasValue || p.AreaHectares >= query.MinArea.Value)
                         && (!query.MaxArea.HasValue || p.AreaHectares <= query.MaxArea.Value))
                .ToList();
        }

        return Result<PagedResult<Parcel>>.Success(Paging.Apply(parcels, query.Pagination));
    }

    public Task<Result<Parcel>> GetByIdAsync(
        long id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default) =>
        Handle(new GetParcelByIdQuery(id, includeInactive), cancellationToken);

    public Task<Result<PagedResult<Parcel>>> ListAsync(
        long? farmId,
        PaginationParameters pagination,
        bool includeInactive = false,
        CancellationToken cancellationToken = default) =>
        Handle(new GetParcelsByFarmIdQuery(farmId, pagination, includeInactive), cancellationToken);
}
