using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.FieldManagement.Domain.Model.Queries;

/// <summary>
///     Query to list parcels optionally filtered by farm, crop, status, area and paginated.
/// </summary>
public sealed record GetParcelsByFarmIdQuery(
    long? FarmId,
    PaginationParameters Pagination,
    bool IncludeInactive = false,
    long? CropId = null,
    bool? Status = null,
    decimal? MinArea = null,
    decimal? MaxArea = null);
