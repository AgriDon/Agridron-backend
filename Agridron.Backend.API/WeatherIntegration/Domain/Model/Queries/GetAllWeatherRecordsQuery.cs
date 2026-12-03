using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.Queries;

/// <summary>
///     Query to list the weather records, newest first, with optional filters and pagination.
/// </summary>
/// <param name="From">Only records saved at or after this instant.</param>
/// <param name="To">Only records saved at or before this instant.</param>
/// <param name="AlertLevel">Only records with this overall level.</param>
/// <param name="Pagination">The requested page.</param>
public sealed record GetAllWeatherRecordsQuery(
    DateTimeOffset? From,
    DateTimeOffset? To,
    AlertLevel? AlertLevel,
    PaginationParameters Pagination);
